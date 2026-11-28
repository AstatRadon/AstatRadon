using System.Security.Cryptography;
using System.Threading.RateLimiting;
using AstatRadon.Core.Models;
using AstatRadon.Core.Validation;
using AstatRadon.Server.Security;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using MimeKit;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;
builder.WebHost.UseUrls(cfg["urls"] ?? "https://localhost:7043");
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
var app = builder.Build();
var connection = cfg.GetConnectionString("Accounts");
await using var db = string.IsNullOrWhiteSpace(connection) ? null : NpgsqlDataSource.Create(connection);
var configuredOwnerId = Guid.TryParse(cfg["OwnerBootstrap:AccountId"], out var parsedOwnerId)
    ? parsedOwnerId
    : (Guid?)null;
var hasher = new PasswordHasher<string>();
using var throttle = PartitionedRateLimiter.Create<HttpContext,string>(ctx =>
    RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1) }));
if (args.Contains("--migrate"))
{
    if (db is null) throw new InvalidOperationException("Configure ConnectionStrings__Accounts.");
    await using var migration = db.CreateCommand("""
        CREATE SCHEMA IF NOT EXISTS astatradon;
        CREATE TABLE IF NOT EXISTS astatradon.accounts (
            id uuid PRIMARY KEY, name text NOT NULL, email text NOT NULL,
            password_hash text NOT NULL, confirmed boolean NOT NULL DEFAULT false,
            confirmation bytea, valid_until timestamptz, sent_at timestamptz,
            created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS code_hash bytea, ADD COLUMN IF NOT EXISTS attempts integer NOT NULL DEFAULT 0;
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS role text NOT NULL DEFAULT 'Member'
            CHECK (role IN ('Owner','Admin','Moderator','Analyst','Member','Guest'));
        CREATE SEQUENCE IF NOT EXISTS astatradon.public_id_seq
            AS bigint START WITH 1 INCREMENT BY 1 MINVALUE 1 MAXVALUE 100000000000000 NO CYCLE;
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS public_id bigint;
        ALTER TABLE astatradon.accounts ALTER COLUMN public_id
            SET DEFAULT nextval('astatradon.public_id_seq');
        WITH missing_ids AS (
            SELECT id, nextval('astatradon.public_id_seq') AS public_id
            FROM astatradon.accounts WHERE public_id IS NULL ORDER BY created_at, id
        )
        UPDATE astatradon.accounts AS account
        SET public_id = missing_ids.public_id
        FROM missing_ids WHERE account.id = missing_ids.id;
        SELECT setval('astatradon.public_id_seq',
            GREATEST(COALESCE((SELECT max(public_id) FROM astatradon.accounts), 0), 1),
            EXISTS (SELECT 1 FROM astatradon.accounts));
        ALTER TABLE astatradon.accounts ALTER COLUMN public_id SET NOT NULL;
        CREATE UNIQUE INDEX IF NOT EXISTS accounts_public_id ON astatradon.accounts(public_id);
        CREATE UNIQUE INDEX IF NOT EXISTS accounts_one_owner ON astatradon.accounts(role) WHERE role='Owner';
        CREATE UNIQUE INDEX IF NOT EXISTS accounts_email ON astatradon.accounts(lower(email));
        CREATE UNIQUE INDEX IF NOT EXISTS accounts_name ON astatradon.accounts(lower(name));
        CREATE TABLE IF NOT EXISTS astatradon.sessions (
            access bytea PRIMARY KEY, refresh bytea UNIQUE NOT NULL,
            account uuid REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            expires timestamptz NOT NULL, refresh_until timestamptz NOT NULL);
        CREATE TABLE IF NOT EXISTS astatradon.role_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            target uuid NOT NULL REFERENCES astatradon.accounts(id),
            action text NOT NULL,
            reason text NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS role_audit_target_created
            ON astatradon.role_audit(target, created_at DESC);
        """);
    await migration.ExecuteNonQueryAsync();
    if (configuredOwnerId is Guid ownerId)
    {
        await using var assignOwner = db.CreateCommand("""
            UPDATE astatradon.accounts
            SET role = 'Owner'
            WHERE id = $1 AND confirmed
              AND NOT EXISTS (SELECT 1 FROM astatradon.accounts WHERE role = 'Owner' AND id <> $1)
            """);
        assignOwner.Parameters.AddWithValue(ownerId);
        if (await assignOwner.ExecuteNonQueryAsync() != 1)
            throw new InvalidOperationException("The configured Owner must be a confirmed account, and only one Owner is allowed.");
    }
    return;
}
app.Use(async (ctx, next) =>
{
    if (!ctx.Request.IsHttps) {ctx.Response.StatusCode = 400; return;}
    using var lease = throttle.AttemptAcquire(ctx);
    if (!lease.IsAcquired) {ctx.Response.StatusCode = 429; return;}
    try { await next(); }
    catch (NpgsqlException) {ctx.Response.StatusCode = 503;}
});
using var assemblyStream = File.OpenRead(typeof(Program).Assembly.Location);
var buildHash = Convert.ToHexString(SHA256.HashData(assemblyStream));
assemblyStream.Close();
app.MapGet("/health", async () =>
{
    if (db is null) return Results.StatusCode(503);
    await using var command = db.CreateCommand("SELECT count(*) FROM astatradon.accounts WHERE false");
    await command.ExecuteScalarAsync();
    return Results.Ok(new { status = "ready", buildHash });
});
app.MapPost("/auth/register", async (RegisterRequest r, CancellationToken ct) =>
{
    if (!r.AcceptedTerms || r.Email is null || r.UserName is null || r.Password is null) return Results.BadRequest();
    try { AccountValidation.ValidateEmail(r.Email); AccountValidation.ValidateUserName(r.UserName); AccountValidation.ValidateNewPassword(r.Password); }
    catch (ArgumentException) {return Results.BadRequest();}
    if (db is null) return Results.StatusCode(503);
    var id = Guid.NewGuid();
    var token = Token();
    var code = NewCode();
    await using var conn = await db.OpenConnectionAsync(ct);
    await using var tx = await conn.BeginTransactionAsync(ct);
    await using var insert = new NpgsqlCommand("""
        INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmation,code_hash,valid_until,sent_at)
        VALUES ($1,$2,$3,$4,$5,$6,now()+interval '10 minutes',now()) ON CONFLICT DO NOTHING
        """,conn,tx);
    Add(insert,id,r.UserName,r.Email.Trim(),hasher.HashPassword(r.Email,r.Password),Digest(token),Digest(token+code));
    if (await insert.ExecuteNonQueryAsync(ct) == 0) return Results.Accepted();
    if (!await SendConfirmation(r.Email.Trim(),token,code,ct)) return Results.StatusCode(503);
    await tx.CommitAsync(ct);
    return Results.Accepted();
});
app.MapGet("/confirm", (HttpContext ctx) => {
    ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    return Results.Content("""
        <!doctype html><html lang="ru"><meta charset="utf-8"><title>AstatRadon</title>
        <h1>Подтверждение почты AstatRadon</h1><label>Код из письма <input id="code" inputmode="numeric" autocomplete="one-time-code" maxlength="6"></label><button>Подтвердить адрес</button><p></p>
        <script>const token=location.hash.slice(1);history.replaceState(null,"",location.pathname);
        document.querySelector("button").onclick=async()=>{const r=await fetch("/auth/confirm",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify({token,code:document.getElementById("code").value})});document.querySelector("p").textContent=r.ok?"Почта подтверждена. Вернитесь в приложение.":"Ссылка недействительна или истекла.";};</script></html>
        ""","text/html; charset=utf-8");
});
app.MapPost("/auth/confirm", async (Confirmation r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (r.Token?.Length != 43) return Results.BadRequest();
    await using var cmd=db.CreateCommand("""
        UPDATE astatradon.accounts SET
          attempts=attempts+1,
          confirmed=(code_hash IS NULL OR code_hash=$2),
          confirmation=CASE WHEN code_hash IS NULL OR code_hash=$2 THEN NULL ELSE confirmation END,
          code_hash=CASE WHEN code_hash=$2 THEN NULL ELSE code_hash END
        WHERE confirmation=$1 AND valid_until>now() AND attempts<5 AND NOT confirmed
        RETURNING confirmed
        """);
    Add(cmd,Digest(r.Token),Digest(r.Token+(r.Code?.Length==6?r.Code:"")));
    return await cmd.ExecuteScalarAsync(ct) is true ? Results.NoContent() : Results.BadRequest();
});
app.MapPost("/auth/resend", async (EmailRequest r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (string.IsNullOrWhiteSpace(r.Email)) return Results.BadRequest();
    var token=Token();
    var code=NewCode();
    await using var conn=await db.OpenConnectionAsync(ct);
    await using var tx=await conn.BeginTransactionAsync(ct);
    await using var cmd=new NpgsqlCommand("""
        UPDATE astatradon.accounts SET confirmation=$1,code_hash=$2,attempts=0,
          valid_until=now()+interval '10 minutes',sent_at=now()
        WHERE lower(email)=lower($3) AND NOT confirmed AND sent_at<now()-interval '1 minute'
        RETURNING email
        """,conn,tx);
    Add(cmd,Digest(token),Digest(token+code),r.Email.Trim());
    if (await cmd.ExecuteScalarAsync(ct) is string address && !await SendConfirmation(address,token,code,ct))
        return Results.StatusCode(503);
    await tx.CommitAsync(ct);
    return Results.Accepted();
});
app.MapPost("/auth/login", async (LoginRequest r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (string.IsNullOrEmpty(r.Email) || string.IsNullOrEmpty(r.Password) || r.Password.Length>256) return Results.Unauthorized();
    await using var cmd=db.CreateCommand("SELECT id,password_hash FROM astatradon.accounts WHERE lower(email)=lower($1) AND confirmed");
    Add(cmd,r.Email.Trim());
    await using var reader=await cmd.ExecuteReaderAsync(ct);
    if (!await reader.ReadAsync(ct) || hasher.VerifyHashedPassword(r.Email,reader.GetString(1),r.Password)==PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    var id=reader.GetGuid(0);
    await reader.DisposeAsync();
    var session=new SessionResponse(Token(),Token(),DateTimeOffset.UtcNow.AddMinutes(15));
    await using var save=db.CreateCommand("INSERT INTO astatradon.sessions VALUES ($1,$2,$3,$4,now()+interval '30 days')");
    Add(save,Digest(session.AccessToken),Digest(session.RefreshToken),id,session.ExpiresAt);
    await save.ExecuteNonQueryAsync(ct);
    return Results.Ok(session);
});
app.MapPost("/auth/refresh", async (TokenRequest r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (r.Token?.Length!=43) return Results.Unauthorized();
    var session=new SessionResponse(Token(),Token(),DateTimeOffset.UtcNow.AddMinutes(15));
    await using var cmd=db.CreateCommand("UPDATE astatradon.sessions SET access=$1,refresh=$2,expires=$3 WHERE refresh=$4 AND refresh_until>now()");
    Add(cmd,Digest(session.AccessToken),Digest(session.RefreshToken),session.ExpiresAt,Digest(r.Token));
    return await cmd.ExecuteNonQueryAsync(ct)==1 ? Results.Ok(session) : Results.Unauthorized();
});
app.MapPost("/auth/logout", async (TokenRequest r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (r.Token?.Length!=43) return Results.BadRequest();
    await using var cmd=db.CreateCommand("DELETE FROM astatradon.sessions WHERE refresh=$1");
    Add(cmd,Digest(r.Token));
    await cmd.ExecuteNonQueryAsync(ct);
    return Results.NoContent();
});
app.MapGet("/account/profile", async (HttpContext ctx,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var auth=ctx.Request.Headers.Authorization.ToString();
    if (!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase) || auth.Length!=50) return Results.Unauthorized();
    await using var cmd=db.CreateCommand("SELECT a.id,a.name,a.email,a.created_at,a.role,a.public_id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed");
    Add(cmd,Digest(auth[7..]));
    await using var reader=await cmd.ExecuteReaderAsync(ct);
    if (!await reader.ReadAsync(ct)) return Results.Unauthorized();
    return Results.Ok(new ProfileResponse(reader.GetGuid(0).ToString(),reader.GetString(1),reader.GetString(2),true,"BASIC",reader.GetDateTime(3),[reader.GetString(4)],AstatId:reader.GetInt64(5)));
});
app.MapPost("/account/admin/roles", async (HttpContext ctx, AssignRoleRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 32 ||
        string.IsNullOrWhiteSpace(request.Role)) return Results.BadRequest();

    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    Guid actorId;
    string actorRole;
    await using (var actor = new NpgsqlCommand("""
        SELECT a.id, a.role
        FROM astatradon.accounts a
        JOIN astatradon.sessions s ON s.account = a.id
        WHERE s.access = $1 AND s.expires > now() AND a.confirmed
        FOR UPDATE OF a
        """, connection, transaction))
    {
        Add(actor, Digest(authorization[7..]));
        await using var reader = await actor.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.Unauthorized();
        actorId = reader.GetGuid(0);
        actorRole = reader.GetString(1);
    }

    Guid targetId;
    string targetRole;
    await using (var target = new NpgsqlCommand("""
        SELECT id, role FROM astatradon.accounts
        WHERE lower(name) = lower($1) AND confirmed
        FOR UPDATE
        """, connection, transaction))
    {
        Add(target, request.UserName.Trim());
        await using var reader = await target.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        targetId = reader.GetGuid(0);
        targetRole = reader.GetString(1);
    }

    if (actorId == targetId || !RoleHierarchy.CanAssign(actorRole, targetRole, request.Role))
        return Results.Forbid();

    await using (var update = new NpgsqlCommand(
        "UPDATE astatradon.accounts SET role = $1 WHERE id = $2", connection, transaction))
    {
        Add(update, request.Role, targetId);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.role_audit(actor, target, action, reason)
        VALUES ($1, $2, 'role_changed', 'Role changed through account administration API')
        """, connection, transaction))
    {
        Add(audit, actorId, targetId);
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});
await app.RunAsync();

static string NewCode() => RandomNumberGenerator.GetInt32(1_000_000).ToString("D6",System.Globalization.CultureInfo.InvariantCulture);
static string Token() => WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
static byte[] Digest(string token) => SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));
static void Add(NpgsqlCommand cmd,params object[] values)
{
    foreach (var value in values) cmd.Parameters.Add(new NpgsqlParameter {Value=value});
}
async Task<bool> SendConfirmation(string address,string token,string code,CancellationToken ct)
{
    var host=cfg["Smtp:Host"];
    if (string.IsNullOrWhiteSpace(host) || !Uri.TryCreate(cfg["PublicOrigin"],UriKind.Absolute,out var origin) || origin.Scheme!="https" ||
        !MailboxAddress.TryParse(cfg["Smtp:From"],out var from)) return false;
    var message=new MimeMessage();
    message.From.Add(from);
    message.To.Add(MailboxAddress.Parse(address));
    message.Subject="Подтвердите почту AstatRadon";
    message.Body=new TextPart("plain"){Text="Ваш одноразовый код: "+code+"\nВведите его в течение 10 минут на странице: "+new Uri(origin,"/confirm#"+token)};
    try {
        using var smtp=new SmtpClient {Timeout=10000};
        var local=app.Environment.IsDevelopment() && host is "127.0.0.1" or "localhost" or "::1";
        var port=cfg.GetValue("Smtp:Port",587);
        await smtp.ConnectAsync(host,port,local?SecureSocketOptions.None:port==465?SecureSocketOptions.SslOnConnect:SecureSocketOptions.StartTls,ct);
        if (cfg["Smtp:Username"] is { Length: > 0 } user) await smtp.AuthenticateAsync(user,cfg["Smtp:Password"] ?? "",ct);
        await smtp.SendAsync(message,ct);
        return true;
    } catch (Exception ex) when (ex is not OperationCanceledException) {return false;}
}
record Confirmation(string Token,string? Code);

public partial class Program { }




