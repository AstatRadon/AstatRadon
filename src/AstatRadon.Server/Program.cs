using System.Security.Cryptography;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;
using AstatRadon.Core.Models;
using AstatRadon.Core.Validation;
using AstatRadon.Server.Security;
using AstatRadon.Server;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.WebUtilities;
using MimeKit;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;
const long MaxRequestBodyBytes = 3 * 1024 * 1024;
builder.WebHost.UseUrls(cfg["urls"] ?? "https://localhost:7043");
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = MaxRequestBodyBytes);
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
builder.Services.Configure<ForwardedHeadersOptions>(LoopbackForwardedHeaders.Configure);
builder.Services.AddSingleton<IntelResponseCache>();
builder.Services.AddSingleton<CommunityEventBroker>();
builder.Services.AddHttpClient("PublicStatusCheck",client=>{client.Timeout=TimeSpan.FromSeconds(5);client.DefaultRequestHeaders.UserAgent.ParseAdd("AstatRadon-Status/1.0");}).ConfigurePrimaryHttpMessageHandler(()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false});
var publicIntelUserAgent=$"AstatRadon/{System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3)??"dev"} public-intelligence-client";
builder.Services.AddHttpClient("NvdIntel",client=>{client.Timeout=TimeSpan.FromSeconds(12);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);}).ConfigurePrimaryHttpMessageHandler(()=>PublicIntelHttpHandler.CreateHandler());
builder.Services.AddHttpClient("CisaKev",client=>{client.Timeout=TimeSpan.FromSeconds(12);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);}).ConfigurePrimaryHttpMessageHandler(()=>PublicIntelHttpHandler.CreateHandler());
builder.Services.AddHttpClient("FirstEpss",client=>{client.Timeout=TimeSpan.FromSeconds(10);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);}).ConfigurePrimaryHttpMessageHandler(()=>PublicIntelHttpHandler.CreateHandler());
builder.Services.AddHttpClient("CertTransparency",client=>{client.Timeout=TimeSpan.FromSeconds(12);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);}).ConfigurePrimaryHttpMessageHandler(()=>PublicIntelHttpHandler.CreateHandler());
builder.Services.AddHttpClient("AbuseCh",client=>{client.Timeout=TimeSpan.FromSeconds(12);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);}).ConfigurePrimaryHttpMessageHandler(()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false});
builder.Services.AddHttpClient("VirusTotal",client=>{client.Timeout=TimeSpan.FromSeconds(12);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);client.DefaultRequestHeaders.Accept.ParseAdd("application/json");}).ConfigurePrimaryHttpMessageHandler(()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false});
builder.Services.AddHttpClient("IanaRdapBootstrap",client=>{client.Timeout=TimeSpan.FromSeconds(8);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);}).ConfigurePrimaryHttpMessageHandler(()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false});
builder.Services.AddHttpClient("RdapRegistry",client=>{client.Timeout=TimeSpan.FromSeconds(8);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);client.DefaultRequestHeaders.Accept.ParseAdd("application/rdap+json");client.DefaultRequestHeaders.Accept.ParseAdd("application/json");}).ConfigurePrimaryHttpMessageHandler(()=>PublicRdapHttpHandler.CreateHandler());
builder.Services.AddHttpClient("PublicDns",client=>{client.Timeout=TimeSpan.FromSeconds(6);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);client.DefaultRequestHeaders.Accept.ParseAdd("application/dns-json");}).ConfigurePrimaryHttpMessageHandler(()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false});
builder.Services.AddHttpClient("RipeStat",client=>{client.Timeout=TimeSpan.FromSeconds(10);client.DefaultRequestHeaders.UserAgent.ParseAdd(publicIntelUserAgent);client.DefaultRequestHeaders.Accept.ParseAdd("application/json");}).ConfigurePrimaryHttpMessageHandler(()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false});
var connection = cfg.GetConnectionString("Accounts");
await using var db = string.IsNullOrWhiteSpace(connection)
    ? null
    : NpgsqlDataSource.Create(DatabaseConnectionPolicy.Configure(connection, cfg["Database:MaxPoolSize"]));
if (db is not null) builder.Services.AddSingleton(db);
builder.Services.AddHostedService<ShadowMonitorWorker>();
var app = builder.Build();
static async Task<byte[]?> ReadBoundedResponseAsync(HttpContent content, int maxBytes, CancellationToken ct)
{
    if (content.Headers.ContentLength is long length && length > maxBytes) return null;
    await using var source = await content.ReadAsStreamAsync(ct);
    using var buffer = new MemoryStream(Math.Min(maxBytes, content.Headers.ContentLength is long size ? checked((int)size) : 32 * 1024));
    var chunk = new byte[32 * 1024];
    while (true)
    {
        var read = await source.ReadAsync(chunk.AsMemory(), ct);
        if (read == 0) return buffer.ToArray();
        if (buffer.Length + read > maxBytes) return null;
        await buffer.WriteAsync(chunk.AsMemory(0, read), ct);
    }
}
static bool IsPublicIocHost(string host)
{
    var normalized=host.Trim('[',']').TrimEnd('.').ToLowerInvariant();
    if(normalized is "localhost" or "local"||new[]{".localhost",".local",".internal",".test",".invalid",".example"}.Any(suffix=>normalized.EndsWith(suffix,StringComparison.Ordinal))||!normalized.Contains('.'))return false;
    return IPAddress.TryParse(normalized,out var address)
        ? IsPublicRdapAddress(address)
        : Uri.CheckHostName(normalized)==UriHostNameType.Dns;
}
static bool AddressInPrefix(IPAddress address, string cidr, out int prefixLength)
{
    prefixLength = -1;
    var slash = cidr.IndexOf('/');
    if (slash <= 0 || !IPAddress.TryParse(cidr[..slash], out var network) || !int.TryParse(cidr[(slash + 1)..], out prefixLength)) return false;
    if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
    if (network.IsIPv4MappedToIPv6) network = network.MapToIPv4();
    var candidate = address.GetAddressBytes();
    var range = network.GetAddressBytes();
    if (candidate.Length != range.Length || prefixLength < 0 || prefixLength > candidate.Length * 8) return false;
    var wholeBytes = prefixLength / 8;
    for (var i = 0; i < wholeBytes; i++) if (candidate[i] != range[i]) return false;
    var remainingBits = prefixLength % 8;
    if (remainingBits == 0) return true;
    var mask = (byte)(0xFF << (8 - remainingBits));
    return (candidate[wholeBytes] & mask) == (range[wholeBytes] & mask);
}
static bool IsPublicRdapAddress(IPAddress address)
    => PublicRdapHttpHandler.IsPublicAddress(address);
var configuredOwnerId = Guid.TryParse(cfg["OwnerBootstrap:AccountId"], out var parsedOwnerId)
    ? parsedOwnerId
    : (Guid?)null;
Guid? ownerAccountId = null;
if (db is not null && !args.Contains("--migrate"))
{
    var databaseBootstrapReady = await DatabaseReadiness.IsReadyAsync(async ct =>
    {
        await using var ownerLookup = db.CreateCommand("SELECT id FROM astatradon.accounts WHERE role='Owner' AND confirmed AND deleted_at IS NULL LIMIT 1");
        ownerLookup.CommandTimeout = 3;
        var currentOwner = await ownerLookup.ExecuteScalarAsync(ct);
        if (currentOwner is Guid id) ownerAccountId = id;
        await using var roleLookup = db.CreateCommand("SELECT role_key,priority FROM astatradon.platform_roles WHERE NOT is_system");
        roleLookup.CommandTimeout = 3;
        await using var roleReader = await roleLookup.ExecuteReaderAsync(ct);
        while (await roleReader.ReadAsync(ct)) RoleHierarchy.SetCustomPriority(roleReader.GetString(0), roleReader.GetInt32(1));
    }, CancellationToken.None);
    if (!databaseBootstrapReady)
        Console.Error.WriteLine("AstatRadon database bootstrap read failed or timed out; API is starting in database-degraded mode.");
}
ownerAccountId ??= configuredOwnerId;
var hasher = new PasswordHasher<string>();
var dummyLoginHash = hasher.HashPassword("invalid-login", Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
string NormalizeRateLimitPath(string? path) => (path ?? "").TrimEnd('/').ToLowerInvariant();
var throttle = new BoundedWindowRateLimiter();
var requestsPerMinute = builder.Configuration.GetValue("RateLimit:RequestsPerMinute", 120);
var authenticationThrottlePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "/auth/register", "/auth/confirm", "/auth/resend", "/auth/forgot", "/auth/login", "/auth/reset",
    "/auth/device/challenge", "/auth/device/login", "/auth/moderation-appeals",
    "/account/device-trust/challenges/enroll", "/account/device-trust/enroll",
    "/account/mfa/enroll", "/account/mfa/confirm", "/account/mfa/disable", "/account/delete"
};
var authenticationThrottle = new BoundedWindowRateLimiter();
var authenticationRequestsPerMinute = builder.Configuration.GetValue("AuthenticationRateLimit:RequestsPerMinute", 10);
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
        ALTER TABLE astatradon.accounts
            ADD COLUMN IF NOT EXISTS terms_accepted_at timestamptz,
            ADD COLUMN IF NOT EXISTS terms_version text,
            ADD COLUMN IF NOT EXISTS privacy_accepted_at timestamptz,
            ADD COLUMN IF NOT EXISTS privacy_version text;
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS code_hash bytea, ADD COLUMN IF NOT EXISTS attempts integer NOT NULL DEFAULT 0;
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS role text NOT NULL DEFAULT 'Member'
            CHECK (role IN ('Owner','Admin','Moderator','Analyst','Member','Guest'));
        CREATE TABLE IF NOT EXISTS astatradon.platform_roles (
            role_key text PRIMARY KEY CHECK (role_key ~ '^[A-Za-z][A-Za-z0-9_]{1,39}$'),
            title text NOT NULL CHECK (length(title) BETWEEN 1 AND 80),
            description text NOT NULL CHECK (length(description) <= 500),
            color text NOT NULL CHECK (color ~ '^#[0-9A-Fa-f]{6}$'),
            icon text NOT NULL CHECK (length(icon) BETWEEN 1 AND 40),
            priority integer NOT NULL CHECK (priority BETWEEN 0 AND 1000),
            permissions text[] NOT NULL DEFAULT '{}',
            is_system boolean NOT NULL DEFAULT false,
            assignable boolean NOT NULL DEFAULT true,
            updated_at timestamptz NOT NULL DEFAULT now());
        INSERT INTO astatradon.platform_roles(role_key,title,description,color,icon,priority,permissions,is_system,assignable) VALUES
            ('Owner','Владелец платформы','Полный доступ владельца; защищённая системная роль.','#FF4B36','shield-star',600,ARRAY['ModerateCommunity','ManageUsers','ManageAccounts','ManageRoles','ManageCommunitySettings','ViewAuditLogs','ManagePlatform','PublishNews'],true,false),
            ('CoOwner','Co-Owner','Совладелец с делегированными административными разрешениями.','#FB7185','shield-star',590,ARRAY['ModerateCommunity','ManageUsers','ManageAccounts','ManageRoles','ManageCommunitySettings','ViewAuditLogs','ManageSupport','ManageContent','ManageAcademy','ManageSecurity','ManageProfessionalStatuses'],true,true),
            ('SuperAdministrator','Super Administrator','Главный администратор платформы.','#F97316','shield-check',550,ARRAY['ModerateCommunity','ManageUsers','ManageAccounts','ManageRoles','ManageCommunitySettings','ViewAuditLogs','ManageSupport','ManageContent','ManageAcademy','ManageProfessionalStatuses'],true,true),
            ('Admin','Legacy Administrator','Совместимость с существующими назначениями администратора.','#F97316','shield-check',500,ARRAY['ModerateCommunity','ManageUsers','ManageAccounts','ManageRoles','ManageCommunitySettings','ViewAuditLogs','ManageSupport'],true,true),
            ('Administrator','Administrator','Администрирование пользователей, ролей и настроек сообщества.','#F97316','shield-check',490,ARRAY['ModerateCommunity','ManageUsers','ManageAccounts','ManageRoles','ManageCommunitySettings','ViewAuditLogs','ManageSupport'],true,true),
            ('SecurityOfficer','Security Officer','Работа с безопасностью и журналами аудита.','#FB7185','shield',470,ARRAY['ManageSecurity','ViewAuditLogs'],true,true),
            ('SeniorModerator','Senior Moderator','Старший модератор сообщества.','#EAB308','shield',430,ARRAY['ModerateCommunity','ManageUsers'],true,true),
            ('Moderator','Moderator','Модерация сообщества.','#EAB308','shield',400,ARRAY['ModerateCommunity','ManageUsers','ManageSupport'],true,true),
            ('SupportLead','Support Lead','Руководитель поддержки пользователей.','#22D3EE','life-buoy',380,ARRAY['ManageSupport','ManageUsers'],true,true),
            ('CommunityManager','Community Manager','Управление настройками сообщества и его публикациями.','#34D399','users',360,ARRAY['ManageCommunitySettings','ModerateCommunity'],true,true),
            ('ContentManager','Content Manager','Управление материалами платформы.','#A78BFA','file-text',340,ARRAY['ManageContent'],true,true),
            ('AcademyManager','Academy Manager','Управление учебными материалами и каталогом академии.','#60A5FA','graduation-cap',320,ARRAY['ManageAcademy'],true,true),
            ('Auditor','Auditor','Чтение журналов аудита.','#94A3B8','clipboard-list',300,ARRAY['ViewAuditLogs'],true,true),
            ('SupportAgent','Support Agent','Работа с обращениями поддержки.','#22D3EE','life-buoy',280,ARRAY['ManageSupport'],true,true),
            ('Instructor','Instructor','Преподаватель академии.','#60A5FA','book-open',260,ARRAY['ManageAcademy'],true,true),
            ('JuniorModerator','Junior Moderator','Ограниченные права модерации сообщества.','#FBBF24','shield',240,ARRAY['ModerateCommunity'],true,true),
            ('Analyst','Legacy Analyst','Совместимость; профессиональные статусы хранятся отдельно.','#38BDF8','search',220,ARRAY[]::text[],true,false),
            ('Member','Member','Стандартная роль доступа аккаунта.','#A78BFA','user',200,ARRAY[]::text[],true,true),
            ('Guest','Guest','Базовая гостевая роль доступа аккаунта.','#94A3B8','user-round',100,ARRAY[]::text[],true,true)
        ON CONFLICT(role_key) DO UPDATE SET title=EXCLUDED.title,description=EXCLUDED.description,color=EXCLUDED.color,
            icon=EXCLUDED.icon,priority=EXCLUDED.priority,permissions=EXCLUDED.permissions,
            is_system=EXCLUDED.is_system,assignable=EXCLUDED.assignable,updated_at=now()
            WHERE astatradon.platform_roles.is_system;
        ALTER TABLE astatradon.accounts DROP CONSTRAINT IF EXISTS accounts_role_check;
        CREATE TABLE IF NOT EXISTS astatradon.professional_statuses (
            status_key text PRIMARY KEY CHECK (status_key ~ '^[A-Za-z][A-Za-z0-9_]{1,39}$'),
            title text NOT NULL CHECK (length(title) BETWEEN 1 AND 80),
            description text NOT NULL CHECK (length(description) <= 500),
            color text NOT NULL CHECK (color ~ '^#[0-9A-Fa-f]{6}$'),
            icon text NOT NULL CHECK (length(icon) BETWEEN 1 AND 40),
            display_priority integer NOT NULL CHECK (display_priority BETWEEN 0 AND 1000),
            is_system boolean NOT NULL DEFAULT true,
            updated_at timestamptz NOT NULL DEFAULT now());
        INSERT INTO astatradon.professional_statuses(status_key,title,description,color,icon,display_priority) VALUES
            ('Developer','Developer','Разработчик платформы или инструментов.','#38BDF8','code',120),
            ('SecurityResearcher','Security Researcher','Исследователь безопасности.','#FB7185','shield-search',110),
            ('OSINTInvestigator','OSINT Investigator','Профессиональный статус; не предоставляет административных полномочий.','#22D3EE','search',109),
            ('PenetrationTester','Penetration Tester','Профессиональный статус; не предоставляет административных полномочий.','#F97316','target',108),
            ('DigitalForensicsAnalyst','Digital Forensics Analyst','Профессиональный статус; не предоставляет административных полномочий.','#A78BFA','fingerprint',107),
            ('MalwareAnalyst','Malware Analyst','Профессиональный статус; не предоставляет административных полномочий.','#EF4444','bug',106),
            ('ReverseEngineer','Reverse Engineer','Профессиональный статус; не предоставляет административных полномочий.','#F59E0B','binary',105),
            ('NetworkEngineer','Network Engineer','Профессиональный статус; не предоставляет административных полномочий.','#38BDF8','network',104),
            ('RedTeam','Red Team','Профессиональный статус; не предоставляет административных полномочий.','#F43F5E','shield-alert',103),
            ('BlueTeam','Blue Team','Профессиональный статус; не предоставляет административных полномочий.','#3B82F6','shield-check',102),
            ('PurpleTeam','Purple Team','Профессиональный статус; не предоставляет административных полномочий.','#A855F7','users',101),
            ('BugBountyHunter','Bug Bounty Hunter','Профессиональный статус; не предоставляет административных полномочий.','#22C55E','bug-play',99),
            ('Instructor','Instructor','Профессиональный статус; не предоставляет административных полномочий.','#EAB308','graduation-cap',98),
            ('VerifiedExpert','Verified Expert','Профессиональный статус; не предоставляет административных полномочий.','#F472B6','badge-check',97),
            ('VerifiedResearcher','Verified Researcher','Подтверждённый исследователь.','#F472B6','badge-check',100),
            ('Analyst','Analyst','Аналитик; статус не предоставляет административных полномочий.','#38BDF8','search',90),
            ('Mentor','Mentor','Наставник сообщества.','#A78BFA','graduation-cap',80),
            ('Contributor','Contributor','Участник развития платформы.','#34D399','git-commit',70),
            ('Partner','Partner','Партнёр платформы.','#FBBF24','handshake',60),
            ('BetaTester','Beta Tester','Участник тестирования.','#60A5FA','flask-conical',50),
            ('VerifiedMember','Verified Member','Подтверждённый участник.','#2DD4BF','badge-check',40),
            ('Member','Member','Участник платформы.','#A78BFA','user',30),
            ('Newcomer','Newcomer','Новый участник платформы.','#94A3B8','user-plus',20),
            ('Guest','Guest','Гостевой профессиональный статус.','#64748B','user-round',10)
        ON CONFLICT(status_key) DO UPDATE SET title=EXCLUDED.title,description=EXCLUDED.description,color=EXCLUDED.color,
            icon=EXCLUDED.icon,display_priority=EXCLUDED.display_priority,updated_at=now()
            WHERE astatradon.professional_statuses.is_system;
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS professional_status text NOT NULL DEFAULT 'Member';
        CREATE TABLE IF NOT EXISTS astatradon.professional_status_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            account_id uuid NOT NULL,
            actor uuid,
            old_status text NOT NULL,
            new_status text NOT NULL,
            reason text NOT NULL CHECK(length(reason) BETWEEN 1 AND 500),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE TABLE IF NOT EXISTS astatradon.professional_status_catalog_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            actor uuid NOT NULL,
            status_key text NOT NULL,
            action text NOT NULL CHECK (action IN ('created','updated','deleted')),
            snapshot jsonb NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS professional_status_catalog_audit_key_created
            ON astatradon.professional_status_catalog_audit(status_key,created_at DESC);
        CREATE INDEX IF NOT EXISTS professional_status_audit_account_created
            ON astatradon.professional_status_audit(account_id,created_at DESC);
        DO $$ BEGIN
            IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname='accounts_professional_status_fk' AND conrelid='astatradon.accounts'::regclass) THEN
                ALTER TABLE astatradon.accounts ADD CONSTRAINT accounts_professional_status_fk
                    FOREIGN KEY (professional_status) REFERENCES astatradon.professional_statuses(status_key) NOT VALID;
            END IF;
        END $$;
        INSERT INTO astatradon.professional_status_audit(account_id,actor,old_status,new_status,reason)
            SELECT id,NULL,'Member','Analyst','Migrated from legacy Analyst account role'
            FROM astatradon.accounts WHERE role='Analyst';
        UPDATE astatradon.accounts SET professional_status='Analyst',role='Member' WHERE role='Analyst';
        ALTER TABLE astatradon.accounts VALIDATE CONSTRAINT accounts_professional_status_fk;
        ALTER TABLE astatradon.accounts DROP CONSTRAINT IF EXISTS accounts_role_check;
        DO $$ BEGIN
            IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname='accounts_role_fk' AND conrelid='astatradon.accounts'::regclass) THEN
                ALTER TABLE astatradon.accounts ADD CONSTRAINT accounts_role_fk
                    FOREIGN KEY (role) REFERENCES astatradon.platform_roles(role_key) NOT VALID;
            END IF;
        END $$;
        ALTER TABLE astatradon.accounts VALIDATE CONSTRAINT accounts_role_fk;
        CREATE TABLE IF NOT EXISTS astatradon.platform_role_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            actor uuid NOT NULL,
            role_key text NOT NULL,
            action text NOT NULL CHECK(action IN ('created','updated','deleted')),
            snapshot jsonb,
            created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.platform_role_audit DROP CONSTRAINT IF EXISTS platform_role_audit_actor_fkey;
        CREATE INDEX IF NOT EXISTS platform_role_audit_role_created
            ON astatradon.platform_role_audit(role_key,created_at DESC);
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS xp bigint NOT NULL DEFAULT 0 CHECK(xp>=0);
        ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS deleted_at timestamptz;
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
        ALTER TABLE astatradon.sessions ADD COLUMN IF NOT EXISTS family uuid;
        UPDATE astatradon.sessions SET family=gen_random_uuid() WHERE family IS NULL;
        ALTER TABLE astatradon.sessions ALTER COLUMN family SET DEFAULT gen_random_uuid();
        ALTER TABLE astatradon.sessions ALTER COLUMN family SET NOT NULL;
        ALTER TABLE astatradon.sessions ADD COLUMN IF NOT EXISTS device_hash bytea;
        ALTER TABLE astatradon.sessions ADD COLUMN IF NOT EXISTS device_name text NOT NULL DEFAULT 'Неизвестное устройство';
        ALTER TABLE astatradon.sessions ADD COLUMN IF NOT EXISTS last_ip inet;
        ALTER TABLE astatradon.sessions ADD COLUMN IF NOT EXISTS created_at timestamptz NOT NULL DEFAULT now();
        ALTER TABLE astatradon.sessions ADD COLUMN IF NOT EXISTS last_seen_at timestamptz NOT NULL DEFAULT now();
        CREATE UNIQUE INDEX IF NOT EXISTS sessions_family ON astatradon.sessions(family);
        CREATE INDEX IF NOT EXISTS sessions_account_created ON astatradon.sessions(account,created_at DESC);
        CREATE INDEX IF NOT EXISTS sessions_refresh_until ON astatradon.sessions(refresh_until);
        CREATE TABLE IF NOT EXISTS astatradon.account_login_history (
            id bigserial PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            session_family uuid NOT NULL,
            login_type text NOT NULL CHECK(login_type IN ('password','trusted_device')),
            device_name text NOT NULL,
            operating_system text NOT NULL,
            app_version text NOT NULL,
            ip_address inet,
            created_at timestamptz NOT NULL DEFAULT now(),
            read_at timestamptz);
        CREATE INDEX IF NOT EXISTS account_login_history_account_time ON astatradon.account_login_history(account,created_at DESC);
        CREATE INDEX IF NOT EXISTS account_login_history_unread ON astatradon.account_login_history(account,created_at DESC) WHERE read_at IS NULL;
        CREATE TABLE IF NOT EXISTS astatradon.session_refresh_history (
            token_hash bytea PRIMARY KEY,
            family uuid NOT NULL,
            used_at timestamptz,
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS session_refresh_history_family ON astatradon.session_refresh_history(family);
        CREATE TABLE IF NOT EXISTS astatradon.account_mfa (
            account uuid PRIMARY KEY REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            pending_secret bytea,
            pending_expires timestamptz,
            secret bytea,
            enabled_at timestamptz,
            last_totp_step bigint);
        CREATE TABLE IF NOT EXISTS astatradon.device_trust_challenges (
            id uuid PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            challenge bytea NOT NULL,
            purpose text NOT NULL CHECK (purpose IN ('enroll','login')),
            device uuid,
            expires_at timestamptz NOT NULL,
            consumed_at timestamptz,
            created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.device_trust_challenges ADD COLUMN IF NOT EXISTS device uuid;
        CREATE INDEX IF NOT EXISTS device_trust_challenges_expiry ON astatradon.device_trust_challenges(expires_at);
        CREATE TABLE IF NOT EXISTS astatradon.trusted_devices (
            id uuid PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            name text NOT NULL,
            os text NOT NULL,
            app_version text NOT NULL,
            public_key bytea NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now(),
            last_used_at timestamptz,
            last_ip inet,
            expires_at timestamptz NOT NULL,
            trust_token_hash bytea,
            installation_id_hash bytea,
            sid_pseudonym_hash bytea,
            strict_ip boolean NOT NULL DEFAULT false,
            revoked_at timestamptz);
        ALTER TABLE astatradon.trusted_devices ADD COLUMN IF NOT EXISTS trust_token_hash bytea, ADD COLUMN IF NOT EXISTS installation_id_hash bytea, ADD COLUMN IF NOT EXISTS sid_pseudonym_hash bytea, ADD COLUMN IF NOT EXISTS strict_ip boolean NOT NULL DEFAULT false, ADD COLUMN IF NOT EXISTS bound_ip inet;
        CREATE TABLE IF NOT EXISTS astatradon.device_trust_token_history (
            token_hash bytea PRIMARY KEY,
            device uuid NOT NULL REFERENCES astatradon.trusted_devices(id) ON DELETE CASCADE,
            replaced_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS trusted_devices_account ON astatradon.trusted_devices(account,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.mfa_recovery_codes (
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            code_hash bytea NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now(),
            PRIMARY KEY(account,code_hash));
        CREATE INDEX IF NOT EXISTS mfa_recovery_account ON astatradon.mfa_recovery_codes(account);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_roles (
            role_key text PRIMARY KEY CHECK(role_key='BlackOperationsSpecialist'),
            title text NOT NULL CHECK(length(title) BETWEEN 1 AND 80),
            title_en text NOT NULL CHECK(length(title_en) BETWEEN 1 AND 80),
            abbreviation text NOT NULL CHECK(length(abbreviation) BETWEEN 2 AND 8),
            color text NOT NULL CHECK(color ~ '^#[0-9A-Fa-f]{6}$'),
            icon text NOT NULL CHECK(length(icon) BETWEEN 1 AND 40),
            permissions text[] NOT NULL DEFAULT '{}',
            is_system boolean NOT NULL DEFAULT true CHECK(is_system),
            assignable boolean NOT NULL DEFAULT false CHECK(NOT assignable),
            updated_at timestamptz NOT NULL DEFAULT now());
        INSERT INTO astatradon.black_ops_roles(role_key,title,title_en,abbreviation,color,icon,permissions,is_system,assignable)
        VALUES('BlackOperationsSpecialist','Специалист BLACK OPS','Black Operations Specialist','BOS','#C1121F','black-ops-insignia',ARRAY['AccessBlackOperations'],true,false)
        ON CONFLICT(role_key) DO UPDATE SET title=EXCLUDED.title,title_en=EXCLUDED.title_en,
            abbreviation=EXCLUDED.abbreviation,color=EXCLUDED.color,icon=EXCLUDED.icon,
            permissions=EXCLUDED.permissions,is_system=true,assignable=false,updated_at=now();
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_access (
            account uuid PRIMARY KEY REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            role_key text NOT NULL DEFAULT 'BlackOperationsSpecialist' REFERENCES astatradon.black_ops_roles(role_key),
            enabled boolean NOT NULL DEFAULT true,
            granted_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            granted_at timestamptz NOT NULL DEFAULT now(),
            changed_at timestamptz NOT NULL DEFAULT now(),
            reason text NOT NULL CHECK (length(reason) BETWEEN 8 AND 500));
        ALTER TABLE astatradon.black_ops_access ADD COLUMN IF NOT EXISTS role_key text NOT NULL DEFAULT 'BlackOperationsSpecialist';
        ALTER TABLE astatradon.black_ops_access ADD COLUMN IF NOT EXISTS permissions text[] NOT NULL DEFAULT '{}';
        DO $$ BEGIN
            IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname='black_ops_access_role_fk' AND conrelid='astatradon.black_ops_access'::regclass) THEN
                ALTER TABLE astatradon.black_ops_access ADD CONSTRAINT black_ops_access_role_fk
                    FOREIGN KEY(role_key) REFERENCES astatradon.black_ops_roles(role_key) NOT VALID;
            END IF;
        END $$;
        ALTER TABLE astatradon.black_ops_access VALIDATE CONSTRAINT black_ops_access_role_fk;
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_access_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id),
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            enabled boolean NOT NULL,
            reason text NOT NULL CHECK (length(reason) BETWEEN 8 AND 500),
            revoked_sessions integer NOT NULL CHECK (revoked_sessions >= 0),
            created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.black_ops_access_audit ADD COLUMN IF NOT EXISTS role_key text NOT NULL DEFAULT 'BlackOperationsSpecialist';
        ALTER TABLE astatradon.black_ops_access_audit ADD COLUMN IF NOT EXISTS permissions_before text[] NOT NULL DEFAULT '{}';
        ALTER TABLE astatradon.black_ops_access_audit ADD COLUMN IF NOT EXISTS permissions_after text[] NOT NULL DEFAULT '{}';
        DO $$ BEGIN
            IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname='black_ops_access_audit_role_fk' AND conrelid='astatradon.black_ops_access_audit'::regclass) THEN
                ALTER TABLE astatradon.black_ops_access_audit ADD CONSTRAINT black_ops_access_audit_role_fk
                    FOREIGN KEY(role_key) REFERENCES astatradon.black_ops_roles(role_key) NOT VALID;
            END IF;
        END $$;
        ALTER TABLE astatradon.black_ops_access_audit VALIDATE CONSTRAINT black_ops_access_audit_role_fk;
        CREATE INDEX IF NOT EXISTS black_ops_access_audit_account_created
            ON astatradon.black_ops_access_audit(account,created_at DESC,id DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operations (
            id uuid PRIMARY KEY,
            title text NOT NULL CHECK (length(title) BETWEEN 3 AND 160),
            objective text NOT NULL CHECK (length(objective) BETWEEN 10 AND 4000),
            authorized_scope text NOT NULL CHECK (length(authorized_scope) BETWEEN 10 AND 4000),
            authorization_basis text NOT NULL CHECK (length(authorization_basis) BETWEEN 8 AND 2000),
            priority smallint NOT NULL DEFAULT 2 CHECK (priority BETWEEN 1 AND 3),
            status text NOT NULL DEFAULT 'draft' CHECK (status IN ('draft','active','paused','closed')),
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now(),
            updated_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_operations_updated_id
            ON astatradon.black_ops_operations(updated_at DESC,id ASC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_members (
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            member_role text NOT NULL DEFAULT 'lead' CHECK (member_role IN ('lead','analyst','specialist')),
            added_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now(),
            PRIMARY KEY(operation,account));
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_messages (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            author uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            room text NOT NULL DEFAULT 'general' CHECK(room IN ('general','intelligence','coordination','reporting')),
            body text NOT NULL CHECK(length(body) BETWEEN 1 AND 4000),
            created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.black_ops_operation_messages ADD COLUMN IF NOT EXISTS room text NOT NULL DEFAULT 'general' CHECK(room IN ('general','intelligence','coordination','reporting'));
        CREATE INDEX IF NOT EXISTS black_ops_operation_messages_room_list
            ON astatradon.black_ops_operation_messages(operation,room,id DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_approvals (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            status text NOT NULL DEFAULT 'requested' CHECK(status IN ('requested','approved','rejected')),
            request_reason text NOT NULL CHECK(length(request_reason) BETWEEN 8 AND 1000),
            requested_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            requested_at timestamptz NOT NULL DEFAULT now(),
            decision_reason text,
            decided_by uuid REFERENCES astatradon.accounts(id),
            decided_at timestamptz,
            CHECK ((status='requested' AND decided_by IS NULL AND decided_at IS NULL) OR
                   (status<>'requested' AND decided_by IS NOT NULL AND decided_at IS NOT NULL)));
        ALTER TABLE astatradon.black_ops_operation_approvals ADD COLUMN IF NOT EXISTS invalidated_at timestamptz;
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_draft_revisions (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            previous_values jsonb NOT NULL,
            reason text NOT NULL CHECK(length(reason) BETWEEN 8 AND 500),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_operation_approvals_list
            ON astatradon.black_ops_operation_approvals(operation,requested_at DESC);
        CREATE INDEX IF NOT EXISTS black_ops_operation_members_account
            ON astatradon.black_ops_operation_members(account,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_tasks (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            title text NOT NULL CHECK (length(title) BETWEEN 3 AND 160),
            description text NOT NULL CHECK (length(description) BETWEEN 8 AND 2000),
            priority smallint NOT NULL DEFAULT 2 CHECK (priority BETWEEN 1 AND 3),
            status text NOT NULL DEFAULT 'open' CHECK (status IN ('open','in_progress','done','cancelled')),
            assigned_to uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            due_at timestamptz,
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now(),
            updated_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_operation_tasks_list
            ON astatradon.black_ops_operation_tasks(operation,status,priority,created_at DESC);
        ALTER TABLE astatradon.black_ops_operation_tasks ADD COLUMN IF NOT EXISTS due_at timestamptz;
        ALTER TABLE astatradon.black_ops_operation_tasks ADD COLUMN IF NOT EXISTS requires_independent_review boolean NOT NULL DEFAULT false;
        ALTER TABLE astatradon.black_ops_operation_tasks ADD COLUMN IF NOT EXISTS review_decision text
            CHECK (review_decision IN ('approved','rejected'));

        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_task_dependencies (
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            task uuid NOT NULL REFERENCES astatradon.black_ops_operation_tasks(id) ON DELETE CASCADE,
            depends_on uuid NOT NULL REFERENCES astatradon.black_ops_operation_tasks(id) ON DELETE CASCADE,
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now(),
            PRIMARY KEY(operation,task,depends_on),
            CHECK(task<>depends_on));
        ALTER TABLE astatradon.black_ops_operation_task_dependencies ADD COLUMN IF NOT EXISTS template_protected boolean NOT NULL DEFAULT false;
        -- Composite references enforce operation isolation even for direct database writes.
        CREATE UNIQUE INDEX IF NOT EXISTS black_ops_tasks_operation_id_unique
            ON astatradon.black_ops_operation_tasks(operation,id);
        DO $$ BEGIN
            IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid='astatradon.black_ops_operation_task_dependencies'::regclass AND conname='black_ops_dependency_task_scope_fk') THEN
                ALTER TABLE astatradon.black_ops_operation_task_dependencies
                    ADD CONSTRAINT black_ops_dependency_task_scope_fk FOREIGN KEY(operation,task)
                    REFERENCES astatradon.black_ops_operation_tasks(operation,id) ON DELETE CASCADE NOT VALID;
            END IF;
            IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid='astatradon.black_ops_operation_task_dependencies'::regclass AND conname='black_ops_dependency_parent_scope_fk') THEN
                ALTER TABLE astatradon.black_ops_operation_task_dependencies
                    ADD CONSTRAINT black_ops_dependency_parent_scope_fk FOREIGN KEY(operation,depends_on)
                    REFERENCES astatradon.black_ops_operation_tasks(operation,id) ON DELETE CASCADE NOT VALID;
            END IF;
        END $$;
        ALTER TABLE astatradon.black_ops_operation_task_dependencies VALIDATE CONSTRAINT black_ops_dependency_task_scope_fk;
        ALTER TABLE astatradon.black_ops_operation_task_dependencies VALIDATE CONSTRAINT black_ops_dependency_parent_scope_fk;
        CREATE INDEX IF NOT EXISTS black_ops_task_dependencies_prerequisite ON astatradon.black_ops_operation_task_dependencies(operation,depends_on,task);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_report_versions (
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            version integer NOT NULL CHECK(version>0),
            content text NOT NULL CHECK(length(content) BETWEEN 1 AND 250000),
            sha256 text NOT NULL CHECK(sha256 ~ '^[0-9A-F]{64}$'),
            reason text NOT NULL CHECK(length(reason) BETWEEN 8 AND 500),
            created_by uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            created_at timestamptz NOT NULL DEFAULT now(),
            PRIMARY KEY(operation,version));
        CREATE INDEX IF NOT EXISTS black_ops_operation_report_versions_history
            ON astatradon.black_ops_operation_report_versions(operation,version DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_materials (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            title text NOT NULL CHECK(length(title) BETWEEN 3 AND 160),
            source_label text NOT NULL CHECK(length(source_label) BETWEEN 3 AND 200),
            source_reference text NOT NULL DEFAULT '' CHECK(length(source_reference)<=500),
            summary text NOT NULL CHECK(length(summary) BETWEEN 10 AND 4000),
            confidence smallint NOT NULL CHECK(confidence BETWEEN 1 AND 5),
            classification text NOT NULL CHECK(classification IN ('fact','hypothesis','lead')),
            sha256 text CHECK(sha256 IS NULL OR sha256 ~ '^[0-9A-Fa-f]{64}$'),
            review_status text NOT NULL DEFAULT 'pending' CHECK(review_status IN ('pending','accepted','rejected')),
            submitted_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            submitted_at timestamptz NOT NULL DEFAULT now(),
            review_reason text,
            reviewed_by uuid REFERENCES astatradon.accounts(id),
            reviewed_at timestamptz,
            CHECK ((review_status='pending' AND reviewed_by IS NULL AND reviewed_at IS NULL) OR
                   (review_status<>'pending' AND reviewed_by IS NOT NULL AND reviewed_at IS NOT NULL)));
        ALTER TABLE astatradon.black_ops_operation_messages ADD COLUMN IF NOT EXISTS material_id uuid REFERENCES astatradon.black_ops_operation_materials(id) ON DELETE SET NULL;
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_material_transfers (
            destination_material uuid PRIMARY KEY REFERENCES astatradon.black_ops_operation_materials(id),
            source_material uuid NOT NULL REFERENCES astatradon.black_ops_operation_materials(id),
            source_operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id),
            destination_operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id),
            transferred_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            reason text NOT NULL CHECK(length(reason) BETWEEN 8 AND 500),
            created_at timestamptz NOT NULL DEFAULT now(),
            UNIQUE(source_material,destination_operation));
        CREATE INDEX IF NOT EXISTS black_ops_operation_materials_list
            ON astatradon.black_ops_operation_materials(operation,review_status,submitted_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_material_retention (
            material uuid PRIMARY KEY REFERENCES astatradon.black_ops_operation_materials(id) ON DELETE CASCADE,
            review_due_at timestamptz NOT NULL,
            legal_hold boolean NOT NULL,
            reason text NOT NULL CHECK(length(reason) BETWEEN 8 AND 800),
            updated_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            updated_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_material_retention_due
            ON astatradon.black_ops_material_retention(review_due_at) WHERE NOT legal_hold;
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_material_comments (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            material uuid NOT NULL REFERENCES astatradon.black_ops_operation_materials(id) ON DELETE CASCADE,
            author uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            body text NOT NULL CHECK(length(body) BETWEEN 1 AND 3000),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_material_comments_history
            ON astatradon.black_ops_material_comments(operation,material,created_at,id);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_material_files (
            material uuid PRIMARY KEY REFERENCES astatradon.black_ops_operation_materials(id) ON DELETE CASCADE,
            format_version smallint NOT NULL CHECK(format_version=1),
            key_id text NOT NULL DEFAULT 'legacy-v1' CHECK(key_id ~ '^[A-Za-z0-9_-]{1,32}$'),
            filename_nonce bytea NOT NULL CHECK(octet_length(filename_nonce)=12),
            filename_ciphertext bytea NOT NULL CHECK(octet_length(filename_ciphertext) BETWEEN 1 AND 1024),
            filename_tag bytea NOT NULL CHECK(octet_length(filename_tag)=16),
            content_nonce bytea NOT NULL CHECK(octet_length(content_nonce)=12),
            content_ciphertext bytea NOT NULL CHECK(octet_length(content_ciphertext) BETWEEN 1 AND 1572864),
            content_tag bytea NOT NULL CHECK(octet_length(content_tag)=16),
            plaintext_sha256 text NOT NULL CHECK(plaintext_sha256 ~ '^[0-9A-F]{64}$'),
            plaintext_bytes integer NOT NULL CHECK(plaintext_bytes BETWEEN 1 AND 1572864),
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.black_ops_material_files
            ADD COLUMN IF NOT EXISTS key_id text NOT NULL DEFAULT 'legacy-v1'
            CHECK(key_id ~ '^[A-Za-z0-9_-]{1,32}$');
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_material_custody (
            material uuid NOT NULL REFERENCES astatradon.black_ops_operation_materials(id) ON DELETE CASCADE,
            sequence_no integer NOT NULL CHECK(sequence_no>0),
            action text NOT NULL CONSTRAINT black_ops_material_custody_action_check CHECK(action IN ('submitted','accepted','rejected','file_attached','file_downloaded','file_rekeyed','retention_updated')),
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            detail text NOT NULL CHECK(length(detail) BETWEEN 1 AND 1000),
            occurred_at timestamptz NOT NULL,
            previous_hash text NOT NULL CHECK(previous_hash ~ '^[0-9A-F]{64}$'),
            event_hash text NOT NULL CHECK(event_hash ~ '^[0-9A-F]{64}$'),
            PRIMARY KEY(material,sequence_no));
        CREATE INDEX IF NOT EXISTS black_ops_material_custody_history
            ON astatradon.black_ops_material_custody(material,sequence_no);
        DO $$ BEGIN
            IF NOT EXISTS (
                SELECT 1 FROM pg_constraint
                WHERE conrelid='astatradon.black_ops_material_custody'::regclass
                  AND conname='black_ops_material_custody_action_check'
                  AND pg_get_constraintdef(oid) LIKE '%file_attached%'
                  AND pg_get_constraintdef(oid) LIKE '%file_downloaded%'
                  AND pg_get_constraintdef(oid) LIKE '%file_rekeyed%'
                  AND pg_get_constraintdef(oid) LIKE '%retention_updated%'
            ) THEN
                ALTER TABLE astatradon.black_ops_material_custody
                    DROP CONSTRAINT IF EXISTS black_ops_material_custody_action_check;
                ALTER TABLE astatradon.black_ops_material_custody
                    ADD CONSTRAINT black_ops_material_custody_action_check
                    CHECK(action IN ('submitted','accepted','rejected','file_attached','file_downloaded','file_rekeyed','retention_updated'));
            END IF;
        END $$;
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_entities (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            label text NOT NULL CHECK(length(label) BETWEEN 2 AND 180),
            kind text NOT NULL CHECK(kind IN ('domain','ip','url','email','hash','account','other')),
            summary text NOT NULL CHECK(length(summary) BETWEEN 10 AND 2000),
            classification text NOT NULL CHECK(classification IN ('fact','hypothesis','lead')),
            confidence smallint NOT NULL CHECK(confidence BETWEEN 1 AND 5),
            source_reference text NOT NULL DEFAULT '' CHECK(length(source_reference)<=500),
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now(),
            UNIQUE(operation,id));
        ALTER TABLE astatradon.black_ops_operation_entities ADD COLUMN IF NOT EXISTS review_status text NOT NULL DEFAULT 'pending' CHECK(review_status IN ('pending','accepted','rejected'));
        ALTER TABLE astatradon.black_ops_operation_entities ADD COLUMN IF NOT EXISTS review_reason text NOT NULL DEFAULT '' CHECK(length(review_reason)<=1000);
        ALTER TABLE astatradon.black_ops_operation_entities ADD COLUMN IF NOT EXISTS reviewed_by uuid REFERENCES astatradon.accounts(id);
        ALTER TABLE astatradon.black_ops_operation_entities ADD COLUMN IF NOT EXISTS reviewed_at timestamptz;
        DO $$ BEGIN
            IF NOT EXISTS(SELECT 1 FROM pg_constraint WHERE conrelid='astatradon.black_ops_operation_entities'::regclass AND conname='black_ops_matrix_entity_review_state_check') THEN
                ALTER TABLE astatradon.black_ops_operation_entities ADD CONSTRAINT black_ops_matrix_entity_review_state_check
                CHECK((review_status='pending' AND reviewed_by IS NULL AND reviewed_at IS NULL) OR (review_status<>'pending' AND reviewed_by IS NOT NULL AND reviewed_at IS NOT NULL AND length(review_reason)>=8));
            END IF;
        END $$;
        CREATE INDEX IF NOT EXISTS black_ops_operation_entities_list
            ON astatradon.black_ops_operation_entities(operation,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_entity_links (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            from_entity uuid NOT NULL,
            to_entity uuid NOT NULL,
            relation text NOT NULL CHECK(length(relation) BETWEEN 3 AND 120),
            explanation text NOT NULL CHECK(length(explanation) BETWEEN 10 AND 1000),
            classification text NOT NULL CHECK(classification IN ('fact','hypothesis','lead')),
            confidence smallint NOT NULL CHECK(confidence BETWEEN 1 AND 5),
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now(),
            CHECK(from_entity<>to_entity),
            FOREIGN KEY(operation,from_entity) REFERENCES astatradon.black_ops_operation_entities(operation,id) ON DELETE CASCADE,
            FOREIGN KEY(operation,to_entity) REFERENCES astatradon.black_ops_operation_entities(operation,id) ON DELETE CASCADE);
        ALTER TABLE astatradon.black_ops_operation_entity_links ADD COLUMN IF NOT EXISTS review_status text NOT NULL DEFAULT 'pending' CHECK(review_status IN ('pending','accepted','rejected'));
        ALTER TABLE astatradon.black_ops_operation_entity_links ADD COLUMN IF NOT EXISTS review_reason text NOT NULL DEFAULT '' CHECK(length(review_reason)<=1000);
        ALTER TABLE astatradon.black_ops_operation_entity_links ADD COLUMN IF NOT EXISTS reviewed_by uuid REFERENCES astatradon.accounts(id);
        ALTER TABLE astatradon.black_ops_operation_entity_links ADD COLUMN IF NOT EXISTS reviewed_at timestamptz;
        DO $$ BEGIN
            IF NOT EXISTS(SELECT 1 FROM pg_constraint WHERE conrelid='astatradon.black_ops_operation_entity_links'::regclass AND conname='black_ops_matrix_link_review_state_check') THEN
                ALTER TABLE astatradon.black_ops_operation_entity_links ADD CONSTRAINT black_ops_matrix_link_review_state_check
                CHECK((review_status='pending' AND reviewed_by IS NULL AND reviewed_at IS NULL) OR (review_status<>'pending' AND reviewed_by IS NOT NULL AND reviewed_at IS NOT NULL AND length(review_reason)>=8));
            END IF;
        END $$;
        CREATE INDEX IF NOT EXISTS black_ops_operation_entity_links_list
            ON astatradon.black_ops_operation_entity_links(operation,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_surface_assets (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            asset_type text NOT NULL CHECK(asset_type IN ('domain','technology','service','certificate','configuration')),
            identifier text NOT NULL CHECK(length(identifier) BETWEEN 2 AND 240),
            details text NOT NULL CHECK(length(details) BETWEEN 10 AND 2000),
            scope_reference text NOT NULL CHECK(length(scope_reference) BETWEEN 2 AND 500),
            classification text NOT NULL CHECK(classification IN ('fact','hypothesis','lead')),
            confidence smallint NOT NULL CHECK(confidence BETWEEN 1 AND 5),
            source_reference text NOT NULL DEFAULT '' CHECK(length(source_reference)<=500),
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_material_assets (
            material uuid PRIMARY KEY REFERENCES astatradon.black_ops_operation_materials(id) ON DELETE CASCADE,
            asset uuid NOT NULL REFERENCES astatradon.black_ops_surface_assets(id) ON DELETE CASCADE);
        CREATE INDEX IF NOT EXISTS black_ops_material_assets_asset ON astatradon.black_ops_material_assets(asset);
        CREATE INDEX IF NOT EXISTS black_ops_surface_assets_list
            ON astatradon.black_ops_surface_assets(operation,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_surface_asset_revisions (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            asset uuid NOT NULL REFERENCES astatradon.black_ops_surface_assets(id) ON DELETE CASCADE,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            previous_details text NOT NULL CHECK(length(previous_details) BETWEEN 10 AND 2000),
            previous_classification text NOT NULL CHECK(previous_classification IN ('fact','hypothesis','lead')),
            previous_confidence smallint NOT NULL CHECK(previous_confidence BETWEEN 1 AND 5),
            previous_source_reference text NOT NULL CHECK(length(previous_source_reference)<=500),
            details text NOT NULL CHECK(length(details) BETWEEN 10 AND 2000),
            classification text NOT NULL CHECK(classification IN ('fact','hypothesis','lead')),
            confidence smallint NOT NULL CHECK(confidence BETWEEN 1 AND 5),
            source_reference text NOT NULL CHECK(length(source_reference)<=500),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_surface_asset_revisions_list
            ON astatradon.black_ops_surface_asset_revisions(operation,asset,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_dns_targets (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            domain text NOT NULL CHECK(length(domain) BETWEEN 3 AND 253),
            record_type text NOT NULL CHECK(record_type IN ('A','AAAA','CNAME','MX','NS','TXT')),
            current_hash char(64),
            current_records text[] NOT NULL DEFAULT ARRAY[]::text[],
            last_observed_at timestamptz,
            UNIQUE(operation,domain,record_type));
        CREATE INDEX IF NOT EXISTS black_ops_shadow_dns_targets_recent
            ON astatradon.black_ops_shadow_dns_targets(operation,last_observed_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_dns_observations (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            target uuid NOT NULL REFERENCES astatradon.black_ops_shadow_dns_targets(id) ON DELETE CASCADE,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            previous_hash char(64),
            content_hash char(64) NOT NULL CHECK(content_hash ~ '^[0-9A-F]{64}$'),
            records text[] NOT NULL,
            change_kind text NOT NULL CHECK(change_kind IN ('baseline','unchanged','changed')),
            observed_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.black_ops_shadow_dns_observations ADD COLUMN IF NOT EXISTS dns_status integer;
        CREATE INDEX IF NOT EXISTS black_ops_shadow_dns_observations_history
            ON astatradon.black_ops_shadow_dns_observations(operation,observed_at DESC,id DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_ct_targets (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            domain text NOT NULL CHECK(length(domain) BETWEEN 3 AND 253),
            current_hash char(64),
            current_records jsonb NOT NULL DEFAULT '[]'::jsonb,
            last_observed_at timestamptz,
            UNIQUE(operation,domain));
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_ct_observations (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            target uuid NOT NULL REFERENCES astatradon.black_ops_shadow_ct_targets(id) ON DELETE CASCADE,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            previous_hash char(64),
            content_hash char(64) NOT NULL CHECK(content_hash ~ '^[0-9A-F]{64}$'),
            records jsonb NOT NULL,
            change_kind text NOT NULL CHECK(change_kind IN ('baseline','unchanged','changed')),
            observed_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_shadow_ct_observations_history
            ON astatradon.black_ops_shadow_ct_observations(operation,observed_at DESC,id DESC);
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_schedules (
            id uuid PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            domain text NOT NULL CHECK(length(domain) BETWEEN 3 AND 253),
            record_type text NOT NULL CHECK(record_type IN ('A','AAAA','CNAME','MX','NS','TXT','CT')),
            interval_minutes integer NOT NULL CHECK(interval_minutes BETWEEN 15 AND 1440),
            consent_at timestamptz NOT NULL DEFAULT now(),
            expires_at timestamptz NOT NULL,
            next_at timestamptz NOT NULL DEFAULT now(),
            enabled boolean NOT NULL DEFAULT true,
            failures integer NOT NULL DEFAULT 0 CHECK(failures BETWEEN 0 AND 100),
            lease_id uuid,
            lease_until timestamptz,
            CHECK(expires_at > consent_at AND expires_at <= consent_at + interval '30 days'),
            CHECK((lease_id IS NULL) = (lease_until IS NULL)),
            UNIQUE(operation,domain,record_type));
        CREATE INDEX IF NOT EXISTS black_ops_shadow_schedules_due
            ON astatradon.black_ops_shadow_schedules(next_at) WHERE enabled;
        ALTER TABLE astatradon.black_ops_shadow_schedules DROP CONSTRAINT IF EXISTS black_ops_shadow_schedules_record_type_check;
        ALTER TABLE astatradon.black_ops_shadow_schedules ADD CONSTRAINT black_ops_shadow_schedules_record_type_check
            CHECK(record_type IN ('A','AAAA','CNAME','MX','NS','TXT','CT'));
        ALTER TABLE astatradon.black_ops_shadow_schedules ADD COLUMN IF NOT EXISTS last_result text;
        ALTER TABLE astatradon.black_ops_shadow_schedules ADD COLUMN IF NOT EXISTS last_checked_at timestamptz;
        CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            operation uuid NOT NULL REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            action text NOT NULL CHECK (length(action) BETWEEN 3 AND 80),
            detail text NOT NULL CHECK (length(detail) BETWEEN 1 AND 2000),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS black_ops_operation_audit_history
            ON astatradon.black_ops_operation_audit(operation,created_at DESC,id DESC);
        UPDATE astatradon.black_ops_operation_task_dependencies d
        SET template_protected=true
        WHERE NOT d.template_protected AND EXISTS (
            SELECT 1 FROM astatradon.black_ops_operation_audit a
            WHERE a.operation=d.operation AND a.action='task_dependency_added'
              AND a.detail LIKE 'Template %'
              AND right(a.detail,length(' · task ' || d.task::text || ' depends on ' || d.depends_on::text))
                  = ' · task ' || d.task::text || ' depends on ' || d.depends_on::text
        );
        CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_operation_audit_row_mutation() RETURNS trigger
        LANGUAGE plpgsql AS $$
        BEGIN
            IF TG_OP='UPDATE' THEN
                RAISE EXCEPTION 'BLACK OPS operation audit rows are immutable.' USING ERRCODE='55000';
            END IF;
            IF TG_OP='DELETE' THEN
                -- Permit only the existing FK cascade when the parent operation is being deleted.
                IF EXISTS(SELECT 1 FROM astatradon.black_ops_operations WHERE id=OLD.operation) THEN
                    RAISE EXCEPTION 'BLACK OPS operation audit rows are immutable.' USING ERRCODE='55000';
                END IF;
                RETURN OLD;
            END IF;
            RAISE EXCEPTION 'BLACK OPS operation audit rows are immutable.' USING ERRCODE='55000';
        END $$;
        CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_operation_audit_truncate() RETURNS trigger
        LANGUAGE plpgsql AS $$
        BEGIN
            RAISE EXCEPTION 'BLACK OPS operation audit rows are immutable.' USING ERRCODE='55000';
        END $$;
        DO $$ BEGIN
            IF NOT EXISTS(SELECT 1 FROM pg_trigger WHERE tgrelid='astatradon.black_ops_operation_audit'::regclass AND tgname='black_ops_operation_audit_immutable_rows' AND NOT tgisinternal) THEN
                EXECUTE 'CREATE TRIGGER black_ops_operation_audit_immutable_rows BEFORE UPDATE OR DELETE ON astatradon.black_ops_operation_audit FOR EACH ROW EXECUTE FUNCTION astatradon.reject_black_ops_operation_audit_row_mutation()';
            END IF;
            IF NOT EXISTS(SELECT 1 FROM pg_trigger WHERE tgrelid='astatradon.black_ops_operation_audit'::regclass AND tgname='black_ops_operation_audit_immutable_truncate' AND NOT tgisinternal) THEN
                EXECUTE 'CREATE TRIGGER black_ops_operation_audit_immutable_truncate BEFORE TRUNCATE ON astatradon.black_ops_operation_audit FOR EACH STATEMENT EXECUTE FUNCTION astatradon.reject_black_ops_operation_audit_truncate()';
            END IF;
        END $$;
        CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_material_custody_row_mutation() RETURNS trigger
        LANGUAGE plpgsql AS $$
        BEGIN
            IF TG_OP='DELETE' AND NOT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_materials WHERE id=OLD.material) THEN
                RETURN OLD;
            END IF;
            RAISE EXCEPTION 'Black Vault custody events are immutable.' USING ERRCODE='55000';
        END $$;
        CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_material_custody_truncate() RETURNS trigger
        LANGUAGE plpgsql AS $$
        BEGIN
            RAISE EXCEPTION 'Black Vault custody events are immutable.' USING ERRCODE='55000';
        END $$;
        DO $$ BEGIN
            IF NOT EXISTS(SELECT 1 FROM pg_trigger WHERE tgrelid='astatradon.black_ops_material_custody'::regclass AND tgname='black_ops_material_custody_immutable_rows' AND NOT tgisinternal) THEN
                EXECUTE 'CREATE TRIGGER black_ops_material_custody_immutable_rows BEFORE UPDATE OR DELETE ON astatradon.black_ops_material_custody FOR EACH ROW EXECUTE FUNCTION astatradon.reject_black_ops_material_custody_row_mutation()';
            END IF;
            IF NOT EXISTS(SELECT 1 FROM pg_trigger WHERE tgrelid='astatradon.black_ops_material_custody'::regclass AND tgname='black_ops_material_custody_immutable_truncate' AND NOT tgisinternal) THEN
                EXECUTE 'CREATE TRIGGER black_ops_material_custody_immutable_truncate BEFORE TRUNCATE ON astatradon.black_ops_material_custody FOR EACH STATEMENT EXECUTE FUNCTION astatradon.reject_black_ops_material_custody_truncate()';
            END IF;
        END $$;
        CREATE TABLE IF NOT EXISTS astatradon.role_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            target uuid NOT NULL REFERENCES astatradon.accounts(id),
            action text NOT NULL,
            reason text NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.role_audit ADD COLUMN IF NOT EXISTS old_role text;
        ALTER TABLE astatradon.role_audit ADD COLUMN IF NOT EXISTS new_role text;
        CREATE INDEX IF NOT EXISTS role_audit_target_created
            ON astatradon.role_audit(target, created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.admin_audit (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            actor uuid NOT NULL REFERENCES astatradon.accounts(id),
            target uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            action text NOT NULL,
            reason text NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS admin_audit_target_created
            ON astatradon.admin_audit(target, created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.admin_user_notes (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            author uuid NOT NULL REFERENCES astatradon.accounts(id),
            note text NOT NULL CHECK (length(note) BETWEEN 3 AND 2000),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS admin_user_notes_account_created
            ON astatradon.admin_user_notes(account, created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.moderation_state (
            account uuid PRIMARY KEY REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            blocked boolean NOT NULL DEFAULT false,
            block_reason text,
            suspended_until timestamptz,
            muted_until timestamptz,
            review_required boolean NOT NULL DEFAULT false,
            review_reason text);
        CREATE TABLE IF NOT EXISTS astatradon.moderation_appeals (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            sanction_event bigint NOT NULL REFERENCES astatradon.admin_audit(id) ON DELETE RESTRICT,
            message text NOT NULL CHECK (length(message) BETWEEN 20 AND 2000),
            status text NOT NULL DEFAULT 'pending' CHECK (status IN ('pending','accepted','declined')),
            response text,
            submitted_at timestamptz NOT NULL DEFAULT now(),
            reviewed_by uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            reviewed_at timestamptz);
        CREATE UNIQUE INDEX IF NOT EXISTS moderation_appeals_one_pending
            ON astatradon.moderation_appeals(account,sanction_event) WHERE status='pending';
        CREATE INDEX IF NOT EXISTS moderation_appeals_queue
            ON astatradon.moderation_appeals(submitted_at,id) WHERE status='pending';
        CREATE TABLE IF NOT EXISTS astatradon.password_resets (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            token_hash bytea NOT NULL UNIQUE,
            code_hash bytea NOT NULL,
            attempts integer NOT NULL DEFAULT 0,
            expires timestamptz NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE TABLE IF NOT EXISTS astatradon.platform_settings (
            singleton boolean PRIMARY KEY DEFAULT true CHECK (singleton),
            support_email text,
            official_github_url text,
            official_website_url text,
            platform_name text,
            updated_by uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            updated_at timestamptz NOT NULL DEFAULT now());
        INSERT INTO astatradon.platform_settings(singleton) VALUES (true) ON CONFLICT(singleton) DO NOTHING;
        CREATE TABLE IF NOT EXISTS astatradon.profiles (
            account uuid PRIMARY KEY REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            display_name text, about text, specialization text, skills jsonb NOT NULL DEFAULT '[]',
            languages jsonb NOT NULL DEFAULT '[]', operating_systems jsonb NOT NULL DEFAULT '[]',
            interests jsonb NOT NULL DEFAULT '[]', github_url text, experience text, avatar_data text, banner_data text,
            visibility jsonb NOT NULL DEFAULT '{"displayName":true,"about":true,"specialization":true,"skills":true,"languages":true,"operatingSystems":true,"interests":true,"github":true,"experience":true,"avatar":true,"banner":true}'::jsonb,
            updated_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.profiles ADD COLUMN IF NOT EXISTS banner_data text;
        ALTER TABLE astatradon.profiles ADD COLUMN IF NOT EXISTS featured_achievements jsonb NOT NULL DEFAULT '[]'::jsonb;
        ALTER TABLE astatradon.profiles ADD COLUMN IF NOT EXISTS custom_links jsonb NOT NULL DEFAULT '[]'::jsonb;
        ALTER TABLE astatradon.profiles ALTER COLUMN visibility SET DEFAULT '{"displayName":true,"about":true,"specialization":true,"skills":true,"languages":true,"operatingSystems":true,"interests":true,"github":true,"experience":true,"avatar":true,"banner":true,"achievements":true}'::jsonb;
        UPDATE astatradon.profiles SET visibility=visibility || '{"achievements":true}'::jsonb WHERE NOT (visibility ? 'achievements');
        UPDATE astatradon.profiles SET visibility=visibility || '{"displayName":true}'::jsonb WHERE NOT (visibility ? 'displayName');
        CREATE TABLE IF NOT EXISTS astatradon.chat_channels (
            slug text PRIMARY KEY, title text NOT NULL, access_role text NOT NULL DEFAULT 'Member',
            post_mode text NOT NULL DEFAULT 'Everyone' CHECK (post_mode IN ('Everyone','Admin','Moderator','Selected')),
            allowed_roles text[] NOT NULL DEFAULT ARRAY[]::text[],
            is_closed boolean NOT NULL DEFAULT false, created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.chat_channels ADD COLUMN IF NOT EXISTS allowed_roles text[] NOT NULL DEFAULT ARRAY[]::text[];
        ALTER TABLE astatradon.chat_channels ADD COLUMN IF NOT EXISTS is_closed boolean NOT NULL DEFAULT false;
        CREATE TABLE IF NOT EXISTS astatradon.chat_channel_members (
            channel text NOT NULL REFERENCES astatradon.chat_channels(slug) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            granted_by uuid NOT NULL REFERENCES astatradon.accounts(id),
            granted_at timestamptz NOT NULL DEFAULT now(),
            PRIMARY KEY(channel,account));
        CREATE INDEX IF NOT EXISTS chat_channel_members_account ON astatradon.chat_channel_members(account,channel);
        INSERT INTO astatradon.chat_channels(slug,title,access_role,post_mode) VALUES
            ('general','General','Member','Everyone'),('osint','OSINT','Member','Everyone'),
            ('cybersecurity','Cybersecurity','Member','Everyone'),('development','Development','Member','Everyone'),
            ('help-desk','Help Desk','Member','Everyone'),('staff','Staff','Moderator','Moderator')
            ON CONFLICT(slug) DO NOTHING;
        CREATE TABLE IF NOT EXISTS astatradon.chat_messages (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, channel text NOT NULL REFERENCES astatradon.chat_channels(slug),
            author uuid NOT NULL REFERENCES astatradon.accounts(id), reply_to bigint REFERENCES astatradon.chat_messages(id) ON DELETE SET NULL,
            body text NOT NULL CHECK (length(body) BETWEEN 1 AND 4000), created_at timestamptz NOT NULL DEFAULT now(),
            edited_at timestamptz, deleted_at timestamptz, pinned boolean NOT NULL DEFAULT false);
        CREATE INDEX IF NOT EXISTS chat_messages_channel_created ON astatradon.chat_messages(channel,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.chat_message_reactions (
            message bigint NOT NULL REFERENCES astatradon.chat_messages(id) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            emoji text NOT NULL CHECK (emoji IN ('👍','❤️','😂','🎉','👀','🙏')),
            created_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(message,account,emoji));
        CREATE INDEX IF NOT EXISTS chat_message_reactions_message ON astatradon.chat_message_reactions(message);
        CREATE TABLE IF NOT EXISTS astatradon.chat_user_blocks (
            blocker uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            blocked uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            created_at timestamptz NOT NULL DEFAULT now(),
            PRIMARY KEY(blocker,blocked), CHECK(blocker<>blocked));
        CREATE INDEX IF NOT EXISTS chat_user_blocks_blocked ON astatradon.chat_user_blocks(blocked,blocker);
        CREATE TABLE IF NOT EXISTS astatradon.community_dialogs (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            participant_low uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            participant_high uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            created_at timestamptz NOT NULL DEFAULT now(),
            CHECK (participant_low < participant_high),
            UNIQUE (participant_low, participant_high));
        CREATE INDEX IF NOT EXISTS community_dialogs_participant_high
            ON astatradon.community_dialogs(participant_high,id DESC);
        CREATE TABLE IF NOT EXISTS astatradon.community_direct_messages (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            dialog bigint NOT NULL REFERENCES astatradon.community_dialogs(id) ON DELETE CASCADE,
            author uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            body text NOT NULL CHECK (length(body) BETWEEN 1 AND 4000),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS community_direct_messages_history
            ON astatradon.community_direct_messages(dialog, id DESC);
        CREATE TABLE IF NOT EXISTS astatradon.chat_reports (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, message bigint NOT NULL REFERENCES astatradon.chat_messages(id) ON DELETE CASCADE,
            reporter uuid NOT NULL REFERENCES astatradon.accounts(id), reason text NOT NULL, created_at timestamptz NOT NULL DEFAULT now(),
            UNIQUE(message,reporter));
        ALTER TABLE astatradon.chat_reports ADD COLUMN IF NOT EXISTS resolved_by uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL;
        ALTER TABLE astatradon.chat_reports ADD COLUMN IF NOT EXISTS resolved_at timestamptz;
        ALTER TABLE astatradon.chat_reports ADD COLUMN IF NOT EXISTS resolution text CHECK(resolution IS NULL OR length(resolution) BETWEEN 3 AND 500);
        CREATE TABLE IF NOT EXISTS astatradon.news (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, title text NOT NULL CHECK(length(title) BETWEEN 1 AND 180),
            summary text NOT NULL CHECK(length(summary) BETWEEN 1 AND 500), body text NOT NULL CHECK(length(body) BETWEEN 1 AND 20000),
            category text NOT NULL CHECK(category IN ('Platform Update','Security Advisory','Announcement','New Tools','Maintenance','Research')),
            image_url text, app_version text, author uuid NOT NULL REFERENCES astatradon.accounts(id), pinned boolean NOT NULL DEFAULT false,
            created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now(), deleted_at timestamptz);
        CREATE INDEX IF NOT EXISTS news_created ON astatradon.news(created_at DESC) WHERE deleted_at IS NULL;
        CREATE TABLE IF NOT EXISTS astatradon.news_reads (
            news bigint NOT NULL REFERENCES astatradon.news(id) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            read_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(news,account));
        CREATE TABLE IF NOT EXISTS astatradon.support_tickets (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            owner uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            category text NOT NULL CHECK(category IN ('Technical','Account','Security','Suggestion','Report','Appeal')),
            subject text NOT NULL CHECK(length(subject) BETWEEN 3 AND 140),
            status text NOT NULL DEFAULT 'Open' CHECK(status IN ('Open','In Progress','Waiting for User','Resolved','Closed')),
            priority text NOT NULL DEFAULT 'Normal' CHECK(priority IN ('Low','Normal','High','Urgent')),
            assignee uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.support_tickets ADD COLUMN IF NOT EXISTS rating smallint CHECK(rating IS NULL OR rating BETWEEN 1 AND 5);
        CREATE INDEX IF NOT EXISTS support_tickets_owner_updated ON astatradon.support_tickets(owner,updated_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.support_messages (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            ticket bigint NOT NULL REFERENCES astatradon.support_tickets(id) ON DELETE CASCADE,
            sender uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            body text NOT NULL CHECK(length(body) BETWEEN 1 AND 8000),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE INDEX IF NOT EXISTS support_messages_ticket_created ON astatradon.support_messages(ticket,created_at);
        CREATE TABLE IF NOT EXISTS astatradon.support_attachments (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            message bigint NOT NULL UNIQUE REFERENCES astatradon.support_messages(id) ON DELETE CASCADE,
            file_name text NOT NULL CHECK(length(file_name) BETWEEN 1 AND 100),
            sha256 bytea NOT NULL CHECK(octet_length(sha256)=32),
            content bytea NOT NULL CHECK(octet_length(content) BETWEEN 1 AND 131072),
            created_at timestamptz NOT NULL DEFAULT now());
        CREATE TABLE IF NOT EXISTS astatradon.support_notifications (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            ticket bigint NOT NULL REFERENCES astatradon.support_tickets(id) ON DELETE CASCADE,
            event_key text NOT NULL CHECK(length(event_key) BETWEEN 1 AND 120),
            summary text NOT NULL CHECK(length(summary) BETWEEN 1 AND 500),
            created_at timestamptz NOT NULL DEFAULT now(), read_at timestamptz,
            UNIQUE(account,event_key));
        ALTER TABLE astatradon.support_notifications ALTER COLUMN ticket DROP NOT NULL;
        ALTER TABLE astatradon.support_notifications ADD COLUMN IF NOT EXISTS operation uuid REFERENCES astatradon.black_ops_operations(id) ON DELETE CASCADE;
        CREATE INDEX IF NOT EXISTS support_notifications_unread ON astatradon.support_notifications(account,created_at DESC) WHERE read_at IS NULL;
        CREATE TABLE IF NOT EXISTS astatradon.forum_topics (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, author uuid NOT NULL REFERENCES astatradon.accounts(id),
            category text NOT NULL CHECK(category IN ('Research','Questions','Tools','Security','Community')),
            title text NOT NULL CHECK(length(title) BETWEEN 4 AND 140), body text NOT NULL CHECK(length(body) BETWEEN 1 AND 12000),
            pinned boolean NOT NULL DEFAULT false, locked boolean NOT NULL DEFAULT false, deleted_at timestamptz,
            created_at timestamptz NOT NULL DEFAULT now(), updated_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.forum_topics DROP CONSTRAINT IF EXISTS forum_topics_category_check;
        ALTER TABLE astatradon.forum_topics ADD CONSTRAINT forum_topics_category_check CHECK(category IN ('General','OSINT Research','Red Team','Blue Team','Digital Forensics','Programming','Tool Requests','Bug Reports','Showcase','Research','Questions','Tools','Security','Community'));
        ALTER TABLE astatradon.forum_topics ADD COLUMN IF NOT EXISTS tags text[] NOT NULL DEFAULT '{}';
        CREATE TABLE IF NOT EXISTS astatradon.forum_posts (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, topic bigint NOT NULL REFERENCES astatradon.forum_topics(id) ON DELETE CASCADE,
            author uuid NOT NULL REFERENCES astatradon.accounts(id), body text NOT NULL CHECK(length(body) BETWEEN 1 AND 8000),
            deleted_at timestamptz, created_at timestamptz NOT NULL DEFAULT now(), edited_at timestamptz);
        CREATE INDEX IF NOT EXISTS forum_topics_updated_idx ON astatradon.forum_topics(pinned DESC,updated_at DESC) WHERE deleted_at IS NULL;
        CREATE INDEX IF NOT EXISTS forum_posts_topic_idx ON astatradon.forum_posts(topic,created_at) WHERE deleted_at IS NULL;
        CREATE TABLE IF NOT EXISTS astatradon.forum_subscriptions (
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            topic bigint NOT NULL REFERENCES astatradon.forum_topics(id) ON DELETE CASCADE, created_at timestamptz NOT NULL DEFAULT now(),
            PRIMARY KEY(account,topic));
        CREATE TABLE IF NOT EXISTS astatradon.forum_reports (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, reporter uuid NOT NULL REFERENCES astatradon.accounts(id),
            topic bigint NOT NULL REFERENCES astatradon.forum_topics(id) ON DELETE CASCADE, reason text NOT NULL CHECK(length(reason) BETWEEN 3 AND 500),
            created_at timestamptz NOT NULL DEFAULT now(), resolved_by uuid REFERENCES astatradon.accounts(id), resolved_at timestamptz);
        CREATE TABLE IF NOT EXISTS astatradon.forum_votes (
            topic bigint NOT NULL REFERENCES astatradon.forum_topics(id) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            helpful boolean NOT NULL, created_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(topic,account));
        CREATE TABLE IF NOT EXISTS astatradon.forum_bookmarks (
            topic bigint NOT NULL REFERENCES astatradon.forum_topics(id) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            created_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(topic,account));
        CREATE TABLE IF NOT EXISTS astatradon.forum_topic_views (
            topic bigint NOT NULL REFERENCES astatradon.forum_topics(id) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            first_viewed_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(topic,account));
        CREATE TABLE IF NOT EXISTS astatradon.forum_topic_reactions (
            topic bigint NOT NULL REFERENCES astatradon.forum_topics(id) ON DELETE CASCADE,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            emoji text NOT NULL CHECK(emoji IN ('👍','❤️','😂','🎉','👀','🙏')),
            created_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(topic,account,emoji));
        CREATE TABLE IF NOT EXISTS astatradon.roadmap_items (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, title text NOT NULL CHECK(length(title) BETWEEN 3 AND 140),
            description text NOT NULL CHECK(length(description) BETWEEN 1 AND 2000), category text NOT NULL CHECK(length(category) BETWEEN 2 AND 50),
            status text NOT NULL CHECK(status IN ('Planned','In Development','Testing','Released')), priority text NOT NULL CHECK(priority IN ('Low','Normal','High')),
            updated_by uuid REFERENCES astatradon.accounts(id), updated_at timestamptz NOT NULL DEFAULT now(), deleted_at timestamptz);
        CREATE TABLE IF NOT EXISTS astatradon.releases (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, version text NOT NULL UNIQUE CHECK(length(version) BETWEEN 1 AND 40),
            channel text NOT NULL CHECK(channel IN ('Stable','Beta','Alpha','Experimental')), title text NOT NULL CHECK(length(title) BETWEEN 3 AND 140),
            notes text NOT NULL CHECK(length(notes) BETWEEN 1 AND 8000), download_url text NOT NULL CHECK(length(download_url) BETWEEN 1 AND 500),
            sha256 text NOT NULL CHECK(sha256 ~ '^[A-Fa-f0-9]{64}$'), size_bytes bigint NOT NULL CHECK(size_bytes BETWEEN 1 AND 4294967296),
            min_os text NOT NULL CHECK(length(min_os) BETWEEN 1 AND 80), published_at timestamptz, withdrawn_at timestamptz,
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id), created_at timestamptz NOT NULL DEFAULT now());
        ALTER TABLE astatradon.releases DROP CONSTRAINT IF EXISTS releases_channel_check;
        ALTER TABLE astatradon.releases ADD CONSTRAINT releases_channel_check CHECK(channel IN ('Stable','Beta','Alpha','Experimental'));
        CREATE TABLE IF NOT EXISTS astatradon.status_incidents (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, component text NOT NULL CHECK(component IN ('Website','Authentication','API','Community','Database','Email Service','Downloads','Platform')),
            status text NOT NULL CHECK(status IN ('Operational','Degraded','Maintenance','Outage')),
            title text NOT NULL CHECK(length(title) BETWEEN 3 AND 140), message text NOT NULL CHECK(length(message) BETWEEN 1 AND 2000),
            starts_at timestamptz NOT NULL DEFAULT now(), ends_at timestamptz,
            created_by uuid NOT NULL REFERENCES astatradon.accounts(id), created_at timestamptz NOT NULL DEFAULT now(),
            resolved_by uuid REFERENCES astatradon.accounts(id), resolved_at timestamptz);
        CREATE INDEX IF NOT EXISTS status_incidents_created ON astatradon.status_incidents(created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.status_health_history (
            bucket_start timestamptz NOT NULL,
            component text NOT NULL,
            status text NOT NULL CHECK(status IN ('Operational','Degraded','Maintenance','Outage','Unknown')),
            PRIMARY KEY(bucket_start,component));
        CREATE INDEX IF NOT EXISTS status_health_history_bucket ON astatradon.status_health_history(bucket_start DESC);
        CREATE TABLE IF NOT EXISTS astatradon.academy_completions (
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            course text NOT NULL, score integer NOT NULL CHECK(score BETWEEN 0 AND 100),
            completed_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(account,course));
        CREATE INDEX IF NOT EXISTS academy_completions_account ON astatradon.academy_completions(account,completed_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.academy_catalog (
            singleton boolean PRIMARY KEY DEFAULT true CHECK(singleton),
            content jsonb NOT NULL CHECK(jsonb_typeof(content)='array'),
            updated_by uuid REFERENCES astatradon.accounts(id),
            updated_at timestamptz NOT NULL DEFAULT now());
        CREATE TABLE IF NOT EXISTS astatradon.academy_ctf_completions (
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            challenge text NOT NULL CHECK(length(challenge) BETWEEN 1 AND 80),
            difficulty text NOT NULL,
            score integer NOT NULL,
            CONSTRAINT academy_ctf_completions_tier_score_check CHECK((difficulty,score) IN (('Beginner',50),('Easy',100),('Medium',250),('Hard',500),('Expert',750))),
            completed_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(account,challenge));
        CREATE INDEX IF NOT EXISTS academy_ctf_account ON astatradon.academy_ctf_completions(account,completed_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.achievements (
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            code text NOT NULL, actor uuid REFERENCES astatradon.accounts(id) ON DELETE SET NULL,
            reason text NOT NULL, earned_at timestamptz NOT NULL DEFAULT now(), PRIMARY KEY(account,code));
        CREATE INDEX IF NOT EXISTS achievements_account ON astatradon.achievements(account,earned_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.xp_events (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            account uuid NOT NULL REFERENCES astatradon.accounts(id) ON DELETE CASCADE,
            event_key text NOT NULL CHECK(length(event_key) BETWEEN 1 AND 120),
            source text NOT NULL CHECK(length(source) BETWEEN 1 AND 40),
            amount integer NOT NULL CHECK(amount BETWEEN 1 AND 10000),
            created_at timestamptz NOT NULL DEFAULT now(), UNIQUE(account,event_key));
        CREATE INDEX IF NOT EXISTS xp_events_account_created ON astatradon.xp_events(account,created_at DESC);
        CREATE TABLE IF NOT EXISTS astatradon.schema_migrations (
            version text PRIMARY KEY, applied_at timestamptz NOT NULL DEFAULT now());
        WITH applied AS (
            INSERT INTO astatradon.schema_migrations(version) VALUES('rank-xp-100-v1')
            ON CONFLICT(version) DO NOTHING RETURNING 1),
        adjusted AS (
            UPDATE astatradon.accounts a SET xp=GREATEST(0,a.xp-25*(SELECT count(*) FROM astatradon.academy_completions c WHERE c.account=a.id))
            WHERE EXISTS(SELECT 1 FROM applied) RETURNING a.id)
        INSERT INTO astatradon.xp_events(account,event_key,source,amount)
        SELECT c.account,'academy:'||c.course,'academy_course',75 FROM astatradon.academy_completions c
        WHERE EXISTS(SELECT 1 FROM applied) ON CONFLICT(account,event_key) DO NOTHING;
        """);
    await migration.ExecuteNonQueryAsync();
    await using (var ctfMigrationConnection = await db.OpenConnectionAsync())
    await using (var ctfMigrationTransaction = await ctfMigrationConnection.BeginTransactionAsync())
    {
        await using var marker = new NpgsqlCommand("INSERT INTO astatradon.schema_migrations(version) VALUES('ctf-five-tiers-v1') ON CONFLICT(version) DO NOTHING", ctfMigrationConnection, ctfMigrationTransaction);
        if (await marker.ExecuteNonQueryAsync() == 1)
        {
            await using var constraints = new NpgsqlCommand("""
                ALTER TABLE astatradon.academy_ctf_completions DROP CONSTRAINT IF EXISTS academy_ctf_completions_difficulty_check;
                ALTER TABLE astatradon.academy_ctf_completions DROP CONSTRAINT IF EXISTS academy_ctf_completions_score_check;
                ALTER TABLE astatradon.academy_ctf_completions DROP CONSTRAINT IF EXISTS academy_ctf_completions_tier_score_check;
                ALTER TABLE astatradon.academy_ctf_completions ADD CONSTRAINT academy_ctf_completions_tier_score_check CHECK((difficulty,score) IN (('Beginner',50),('Easy',100),('Medium',250),('Hard',500),('Expert',750)));
                """, ctfMigrationConnection, ctfMigrationTransaction);
            await constraints.ExecuteNonQueryAsync();
        }
        await ctfMigrationTransaction.CommitAsync();
    }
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
app.UseForwardedHeaders();
app.Use(async (ctx, next) =>
{
    var hasBearerToken = ctx.Request.Headers.Authorization.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase);
    var hasSessionCookie = ctx.Request.Cookies.ContainsKey("access_token") || ctx.Request.Cookies.ContainsKey("refresh_token");
    if (hasBearerToken || hasSessionCookie ||
        ctx.Request.Path.StartsWithSegments("/account", StringComparison.OrdinalIgnoreCase) ||
        ctx.Request.Path.StartsWithSegments("/auth", StringComparison.OrdinalIgnoreCase))
        ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    ctx.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    ctx.Response.Headers["Content-Security-Policy"] = "default-src 'self'; base-uri 'self'; object-src 'none'; frame-ancestors 'none'; form-action 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; font-src 'self' data:; connect-src 'self'; worker-src 'self' blob:; upgrade-insecure-requests";
    var requestHost = ctx.Request.Host.Host;
    var isLocalHost = requestHost.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                      IPAddress.TryParse(requestHost, out var hostAddress) && IPAddress.IsLoopback(hostAddress);
    if (ctx.Request.IsHttps && !app.Environment.IsDevelopment() && !isLocalHost)
        ctx.Response.Headers.StrictTransportSecurity = "max-age=31536000";
    if (!ctx.Request.IsHttps) {ctx.Response.StatusCode = 400; return;}
    if (ctx.Request.ContentLength is long requestLength && requestLength > MaxRequestBodyBytes)
    {
        ctx.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
        await ctx.Response.WriteAsJsonAsync(new { code = "payload_too_large", message = "Request body exceeds the 3 MiB limit." }, ctx.RequestAborted);
        return;
    }
    try { await next(); }
    catch (NpgsqlException) {ctx.Response.StatusCode = 503;}
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.Use(async (ctx, next) =>
{
    if (authenticationThrottlePaths.Contains(NormalizeRateLimitPath(ctx.Request.Path.Value)))
    {
        var authenticationIdentity = $"{ctx.Connection.RemoteIpAddress?.ToString() ?? "local"}:{NormalizeRateLimitPath(ctx.Request.Path.Value)}";
        if (!authenticationThrottle.TryAcquire(authenticationIdentity, authenticationRequestsPerMinute, TimeSpan.FromMinutes(1)))
        {
            ctx.Response.Headers.RetryAfter = "60";
            ctx.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            return;
        }
    }
    if (!throttle.TryAcquire(ctx.Connection.RemoteIpAddress?.ToString() ?? "local", requestsPerMinute, TimeSpan.FromMinutes(1)))
    {
        ctx.Response.Headers.RetryAfter = "60";
        ctx.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        return;
    }
    await next();
});
CommunityEndpoints.Map(app, db, ownerAccountId, hasher, cfg["Security:TotpEncryptionKey"]);
app.MapGet("/intel/providers", () => Results.Ok(new
{
    updatedAt = DateTimeOffset.UtcNow,
    providers = new[]
    {
        new { id = "ThreatFox", state = string.IsNullOrWhiteSpace(cfg["ThreatFeeds:ThreatFoxAuthKey"]) ? "api_required" : "ready" },
        new { id = "URLhaus", state = string.IsNullOrWhiteSpace(cfg["ThreatFeeds:UrlhausAuthKey"]) ? "api_required" : "ready" },
        new { id = "VirusTotal", state = string.IsNullOrWhiteSpace(cfg["ThreatFeeds:VirusTotalAuthKey"]) ? "api_required" : "ready" }
    }
}));
static async Task<JsonElement?> ReadIntelLookupBodyAsync(HttpContext context, CancellationToken ct)
{
    if (context.Request.ContentLength is > 4096) return null;
    try
    {
        await using var buffer = new MemoryStream();
        var chunk = new byte[1024];
        while (true)
        {
            var read = await context.Request.Body.ReadAsync(chunk, ct);
            if (read == 0) break;
            if (buffer.Length + read > 4096) return null;
            await buffer.WriteAsync(chunk.AsMemory(0, read), ct);
        }
        using var document = JsonDocument.Parse(buffer.ToArray(), new JsonDocumentOptions { MaxDepth = 4 });
        return document.RootElement.ValueKind == JsonValueKind.Object ? document.RootElement.Clone() : null;
    }
    catch (JsonException) { return null; }
}
static string? ReadIntelLookupString(JsonElement? body, string property) =>
    body is { ValueKind: JsonValueKind.Object } value && value.TryGetProperty(property, out var node) && node.ValueKind == JsonValueKind.String
        ? node.GetString()
        : null;

app.MapMethods("/intel/dns", ["GET", "POST"], async (HttpContext context, IntelResponseCache cache, IHttpClientFactory clients, CancellationToken ct) =>
{
    JsonElement? lookupBody = null;
    if (HttpMethods.IsPost(context.Request.Method))
    {
        lookupBody = await ReadIntelLookupBodyAsync(context, ct);
        if (lookupBody is null) return Results.BadRequest(new { message = "Тело JSON-запроса некорректно или превышает 4 КиБ." });
    }
    var domain = HttpMethods.IsPost(context.Request.Method) ? ReadIntelLookupString(lookupBody, "domain") : context.Request.Query["domain"].ToString();
    var types = HttpMethods.IsPost(context.Request.Method) ? ReadIntelLookupString(lookupBody, "types") : context.Request.Query["types"].ToString();
    var host=(domain??"").Trim().TrimEnd('.').ToLowerInvariant();
    if(host.Length>253||!host.Contains('.')||host.Split('.').Last().Length<2||Regex.IsMatch(host,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||host.Split('.').Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))return Results.BadRequest(new{message="Укажите корректный публичный домен."});
    var allowedTypes=new HashSet<string>(["A","AAAA","CNAME","MX","NS","TXT"],StringComparer.OrdinalIgnoreCase);
    var requestedTypes=string.IsNullOrWhiteSpace(types)?["A","AAAA","CNAME","MX","NS","TXT"]:types.Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries).Select(x=>x.ToUpperInvariant()).Distinct(StringComparer.Ordinal).ToArray();
    if(requestedTypes.Length is <1 or >6||requestedTypes.Any(x=>!allowedTypes.Contains(x)))return Results.BadRequest(new{message="DNS record types must be selected from A, AAAA, CNAME, MX, NS and TXT."});
    Array.Sort(requestedTypes,StringComparer.Ordinal);
    var key="public-dns:"+host+":"+string.Join(',',requestedTypes);if(cache.TryGetValue<JsonElement>(key,out var cached))return Results.Ok(cached);
    try
    {
        var records=await Task.WhenAll(requestedTypes.Select(async type=>
        {
            using var response=await clients.CreateClient("PublicDns").GetAsync("https://cloudflare-dns.com/dns-query?name="+Uri.EscapeDataString(host)+"&type="+type,HttpCompletionOption.ResponseHeadersRead,ct);
            if(!response.IsSuccessStatusCode)throw new HttpRequestException("Cloudflare DNS query failed",null,response.StatusCode);
            var bytes=await ReadBoundedResponseAsync(response.Content,256_000,ct);if(bytes is null)throw new InvalidDataException("DNS response exceeded the size limit.");
            using var json=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});var root=json.RootElement;
            var status=root.TryGetProperty("Status",out var statusNode)&&statusNode.TryGetInt32(out var statusValue)?statusValue:(int?)null;
            var answers=root.TryGetProperty("Answer",out var answerNodes)&&answerNodes.ValueKind==JsonValueKind.Array?answerNodes.EnumerateArray().Take(50).Select(item=>(object)new{data=item.TryGetProperty("data",out var dataNode)&&dataNode.ValueKind==JsonValueKind.String?(dataNode.GetString() is {Length:>1024} value?value[..1024]:dataNode.GetString()):null,ttl=item.TryGetProperty("TTL",out var ttlNode)&&ttlNode.TryGetInt32(out var ttlValue)?ttlValue:(int?)null}).ToArray():Array.Empty<object>();
            return new{type,status,answers};
        }));
        var payload=JsonSerializer.SerializeToElement(new{source="Cloudflare 1.1.1.1 DNS-over-HTTPS",domain=host,updatedAt=DateTimeOffset.UtcNow,records});cache.Set(key,payload,TimeSpan.FromMinutes(5));return Results.Ok(payload);
    }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException ex){return Results.StatusCode(ex.StatusCode==HttpStatusCode.TooManyRequests?429:503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});
app.MapMethods("/intel/ripe/ip",["GET","POST"],async(HttpContext context,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    JsonElement? lookupBody=null;if(HttpMethods.IsPost(context.Request.Method)){lookupBody=await ReadIntelLookupBodyAsync(context,ct);if(lookupBody is null)return Results.BadRequest(new{message="Тело JSON-запроса некорректно или превышает 4 КиБ."});}var address=HttpMethods.IsPost(context.Request.Method)?ReadIntelLookupString(lookupBody,"address"):context.Request.Query["address"].ToString();
    var text=(address??"").Trim();if(text.Length>64||!IPAddress.TryParse(text.Trim('[',']'),out var ip)||!IsPublicRdapAddress(ip))return Results.BadRequest(new{message="Укажите публичный маршрутизируемый IPv4 или IPv6 адрес."});if(ip.IsIPv4MappedToIPv6)ip=ip.MapToIPv4();text=ip.ToString();
    var key="ripe-ip:"+text;if(cache.TryGetValue<JsonElement>(key,out var cached))return Results.Ok(cached);
    try{var url="https://stat.ripe.net/data/network-info/data.json?resource="+Uri.EscapeDataString(text)+"&sourceapp=astatradon-intelligence";using var response=await clients.CreateClient("RipeStat").GetAsync(url,HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);var bytes=await ReadBoundedResponseAsync(response.Content,512_000,ct);if(bytes is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});var root=json.RootElement;if(!root.TryGetProperty("status",out var state)||state.GetString()!="ok"||!root.TryGetProperty("data",out var data)||data.ValueKind!=JsonValueKind.Object)return Results.Json(new{source="RIPEstat",state="unavailable",message="Для этого адреса не найден опубликованный сетевой маршрут."},statusCode:503);var asns=data.TryGetProperty("asns",out var nodes)&&nodes.ValueKind==JsonValueKind.Array?nodes.EnumerateArray().Take(16).Select(x=>(object)new{number=x.ValueKind==JsonValueKind.Object&&x.TryGetProperty("asn",out var n)?n.ToString():x.ToString(),holder=x.ValueKind==JsonValueKind.Object&&x.TryGetProperty("holder",out var h)&&h.ValueKind==JsonValueKind.String?(h.GetString() is {Length:>160} name?name[..160]:h.GetString()):null}).ToArray():Array.Empty<object>();var payload=JsonSerializer.SerializeToElement(new{source="RIPEstat / RIPE RIS",state="ready",queriedIp=text,asOf=root.TryGetProperty("time",out var time)?time.GetString():null,prefix=data.TryGetProperty("prefix",out var p)&&p.ValueKind==JsonValueKind.String?p.GetString():null,announcingAsns=asns,note="Маршрут описывает сетевую инфраструктуру; это не геолокация и не атрибуция."});cache.Set(key,payload,TimeSpan.FromMinutes(10));return Results.Ok(payload);}catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});
app.MapMethods("/intel/ripe/asn",["GET","POST"],async(HttpContext context,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    JsonElement? lookupBody=null;if(HttpMethods.IsPost(context.Request.Method)){lookupBody=await ReadIntelLookupBodyAsync(context,ct);if(lookupBody is null)return Results.BadRequest(new{message="Тело JSON-запроса некорректно или превышает 4 КиБ."});}var asn=HttpMethods.IsPost(context.Request.Method)?ReadIntelLookupString(lookupBody,"asn"):context.Request.Query["asn"].ToString();
    var raw=(asn??"").Trim();if(raw.StartsWith("AS",StringComparison.OrdinalIgnoreCase))raw=raw[2..];if(!uint.TryParse(raw,out var number)||number is 0 or >4294967294)return Results.BadRequest(new{message="Укажите ASN от AS1 до AS4294967294."});
    var key="ripe-asn:"+number;if(cache.TryGetValue<JsonElement>(key,out var cached))return Results.Ok(cached);
    try{var url="https://stat.ripe.net/data/as-overview/data.json?resource=AS"+number.ToString(System.Globalization.CultureInfo.InvariantCulture)+"&sourceapp=astatradon-intelligence";using var response=await clients.CreateClient("RipeStat").GetAsync(url,HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);var bytes=await ReadBoundedResponseAsync(response.Content,512_000,ct);if(bytes is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});var root=json.RootElement;if(!root.TryGetProperty("status",out var state)||state.GetString()!="ok"||!root.TryGetProperty("data",out var data)||data.ValueKind!=JsonValueKind.Object)return Results.StatusCode(503);var announcedValue=data.TryGetProperty("announced",out var announced)&&announced.ValueKind is JsonValueKind.True or JsonValueKind.False?announced.GetBoolean():(bool?)null;var payload=JsonSerializer.SerializeToElement(new{source="RIPEstat AS Overview",state="ready",queriedAt=root.TryGetProperty("time",out var time)?time.GetString():null,resource="AS"+(data.TryGetProperty("resource",out var resource)?resource.ToString():number.ToString(System.Globalization.CultureInfo.InvariantCulture)).Replace("AS","",StringComparison.OrdinalIgnoreCase),holder=data.TryGetProperty("holder",out var holder)?holder.GetString():null,announced=announcedValue,note="Публичные сведения об ASN и видимости маршрутов; не устанавливают владельца отдельного IP."});cache.Set(key,payload,TimeSpan.FromMinutes(15));return Results.Ok(payload);}catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});
app.MapMethods("/intel/rdap/domain",["GET","POST"],async(HttpContext context,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    JsonElement? lookupBody=null;if(HttpMethods.IsPost(context.Request.Method)){lookupBody=await ReadIntelLookupBodyAsync(context,ct);if(lookupBody is null)return Results.BadRequest(new{message="Тело JSON-запроса некорректно или превышает 4 КиБ."});}var domain=HttpMethods.IsPost(context.Request.Method)?ReadIntelLookupString(lookupBody,"domain"):context.Request.Query["domain"].ToString();
    var host=(domain??"").Trim().TrimEnd('.').ToLowerInvariant();var labels=host.Split('.');if(host.Length>253||labels.Length<2||labels.Last().Length<2||Regex.IsMatch(host,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||labels.Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))return Results.BadRequest(new{message="Укажите корректный публичный домен."});
    var key="rdap-domain:"+host;if(cache.TryGetValue<JsonElement>(key,out var cached))return Results.Ok(cached);
    try
    {
        const string bootstrapKey="rdap-domain-bootstrap";var services=cache.Get<List<(string[] Domains,string[] Urls)>>(bootstrapKey);
        if(services is null){using var boot=await clients.CreateClient("IanaRdapBootstrap").GetAsync("https://data.iana.org/rdap/dns.json",HttpCompletionOption.ResponseHeadersRead,ct);if(!boot.IsSuccessStatusCode)return Results.StatusCode(503);var bytes=await ReadBoundedResponseAsync(boot.Content,1_000_000,ct);if(bytes is null)return Results.StatusCode(502);using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});services=[];if(document.RootElement.TryGetProperty("services",out var entries)&&entries.ValueKind==JsonValueKind.Array)foreach(var entry in entries.EnumerateArray()){if(entry.ValueKind!=JsonValueKind.Array||entry.GetArrayLength()!=2||entry[0].ValueKind!=JsonValueKind.Array||entry[1].ValueKind!=JsonValueKind.Array)continue;var domains=entry[0].EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()!.TrimStart('.').ToLowerInvariant()).Where(x=>x.Length<=253).ToArray();var urls=entry[1].EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()!).Where(x=>Uri.TryCreate(x,UriKind.Absolute,out var uri)&&uri.Scheme==Uri.UriSchemeHttps&&string.IsNullOrEmpty(uri.UserInfo)&&string.IsNullOrEmpty(uri.Query)&&string.IsNullOrEmpty(uri.Fragment)&&uri.Port==443).ToArray();if(domains.Length>0&&urls.Length>0)services.Add((domains,urls));}if(services.Count==0)return Results.StatusCode(502);cache.Set(bootstrapKey,services,TimeSpan.FromHours(24),services.Sum(x=>x.Domains.Sum(y=>Encoding.UTF8.GetByteCount(y))+x.Urls.Sum(y=>Encoding.UTF8.GetByteCount(y)))+512L);}
        var match=services.Where(x=>x.Domains.Any(suffix=>host==suffix||host.EndsWith("."+suffix,StringComparison.Ordinal))).OrderByDescending(x=>x.Domains.Max(suffix=>suffix.Length)).FirstOrDefault();if(match.Urls is null)return Results.StatusCode(503);var baseUrl=match.Urls.FirstOrDefault();if(baseUrl is null)return Results.StatusCode(503);var endpoint=new Uri(baseUrl.TrimEnd('/')+"/domain/"+Uri.EscapeDataString(host));using var response=await clients.CreateClient("RdapRegistry").GetAsync(endpoint,HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);var rdap=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(rdap is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(rdap,new JsonDocumentOptions{MaxDepth=24});var root=json.RootElement;static string? Read(JsonElement node,string name)=>node.TryGetProperty(name,out var value)&&value.ValueKind==JsonValueKind.String?(value.GetString() is {Length:>512} text?text[..512]:value.GetString()):null;var statuses=root.TryGetProperty("status",out var statusNodes)&&statusNodes.ValueKind==JsonValueKind.Array?statusNodes.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()).Take(20).ToArray():Array.Empty<string?>();var names=root.TryGetProperty("nameservers",out var ns)&&ns.ValueKind==JsonValueKind.Array?ns.EnumerateArray().Select(x=>Read(x,"ldhName")).Where(x=>!string.IsNullOrWhiteSpace(x)).Take(32).ToArray():Array.Empty<string?>();var events=root.TryGetProperty("events",out var eventNodes)&&eventNodes.ValueKind==JsonValueKind.Array?eventNodes.EnumerateArray().Where(x=>Read(x,"eventAction") is "registration" or "expiration" or "last changed").Take(20).Select(x=>new{action=Read(x,"eventAction"),date=Read(x,"eventDate")}).ToArray():Array.Empty<object>();var payload=JsonSerializer.SerializeToElement(new{source="IANA bootstrap · RDAP registry",state="ready",domain=Read(root,"ldhName")??host,handle=Read(root,"handle"),status=statuses,nameservers=names,events,updatedAt=DateTimeOffset.UtcNow,note="Контактные сведения и vCard не включены."});cache.Set(key,payload,TimeSpan.FromMinutes(30));return Results.Ok(payload);
    }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});
app.MapPost("/intel/threatfox", async (JsonElement input, IntelResponseCache cache, IHttpClientFactory clients, CancellationToken ct) =>
{
    var value = input.TryGetProperty("ioc", out var node) && node.ValueKind == JsonValueKind.String ? node.GetString()?.Trim() ?? "" : "";
    if (value.Length is < 3 or > 255 || value.Any(char.IsControl) || value.Contains(' ')) return Results.BadRequest(new { message = "Укажите один IOC длиной 3–255 символов." });
    var authKey = cfg["ThreatFeeds:ThreatFoxAuthKey"];
    if (string.IsNullOrWhiteSpace(authKey)) return Results.Json(new { source = "ThreatFox", state = "api_required", message = "API Required · настройте ThreatFeeds:ThreatFoxAuthKey на сервере." }, statusCode: 503);
    var cacheKey = "threatfox:" + Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value.ToLowerInvariant())));
    if (cache.TryGetValue<JsonElement>(cacheKey, out var cached)) return Results.Ok(cached);
    try
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://threatfox-api.abuse.ch/api/v1/") { Content = JsonContent.Create(new { query = "search_ioc", search_term = value, exact_match = true }) };
        request.Headers.TryAddWithoutValidation("Auth-Key", authKey);
        using var response = await clients.CreateClient("AbuseCh").SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        if (!response.IsSuccessStatusCode) return Results.StatusCode(response.StatusCode == HttpStatusCode.TooManyRequests ? 429 : 503);
        var body = await ReadBoundedResponseAsync(response.Content, 2_000_000, ct); if (body is null) return Results.StatusCode(502);
        using var json = JsonDocument.Parse(body, new JsonDocumentOptions { MaxDepth = 32 });
        var rows = new List<object>();
        if (json.RootElement.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
            foreach (var item in data.EnumerateArray().Take(30))
            {
                string? Read(string name) => item.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() is { Length: > 500 } s ? s[..500] : v.GetString()) : null;
                rows.Add(new { ioc = Read("ioc"), iocType = Read("ioc_type"), malware = Read("malware"), threatType = Read("threat_type"), confidence = item.TryGetProperty("confidence_level", out var confidence) && confidence.TryGetInt32(out var c) ? c : (int?)null, firstSeen = Read("first_seen_utc"), lastSeen = Read("last_seen_utc"), reference = Read("reference"), tags = item.TryGetProperty("tags", out var tags) && tags.ValueKind == JsonValueKind.Array ? tags.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()).Take(20).ToArray() : Array.Empty<string?>() });
            }
        var payload = JsonSerializer.SerializeToElement(new { source = "ThreatFox", state = "ready", query = value, updatedAt = DateTimeOffset.UtcNow, results = rows });
        cache.Set(cacheKey, payload, TimeSpan.FromMinutes(5)); return Results.Ok(payload);
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Results.StatusCode(504); }
    catch (HttpRequestException) { return Results.StatusCode(503); }
    catch (JsonException) { return Results.StatusCode(502); }
});
app.MapPost("/intel/urlhaus", async (JsonElement input, IntelResponseCache cache, IHttpClientFactory clients, CancellationToken ct) =>
{
    var value = input.TryGetProperty("ioc", out var node) && node.ValueKind == JsonValueKind.String ? node.GetString()?.Trim() ?? "" : "";
    if (value.Length is < 3 or > 2048 || value.Any(char.IsControl)) return Results.BadRequest(new { message = "Укажите один URL или SHA-256." });
    var isHash = Regex.IsMatch(value, "^[a-fA-F0-9]{64}$", RegexOptions.CultureInvariant);
    string endpoint; HttpContent content;
    if (isHash) { endpoint = "https://urlhaus-api.abuse.ch/v1/payload/"; content = new FormUrlEncodedContent(new Dictionary<string, string> { ["sha256_hash"] = value.ToLowerInvariant() }); }
    else
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var target) || target.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(target.UserInfo) || !string.IsNullOrEmpty(target.Fragment) || !IsPublicIocHost(target.Host)) return Results.BadRequest(new { message = "Укажите публичный HTTP(S) URL без учётных данных и fragment." });
        endpoint = "https://urlhaus-api.abuse.ch/v1/url/"; content = new FormUrlEncodedContent(new Dictionary<string, string> { ["url"] = target.AbsoluteUri });
    }
    var authKey = cfg["ThreatFeeds:UrlhausAuthKey"];
    if (string.IsNullOrWhiteSpace(authKey)) { content.Dispose(); return Results.Json(new { source = "URLhaus", state = "api_required", message = "API Required · настройте ThreatFeeds:UrlhausAuthKey на сервере." }, statusCode: 503); }
    var cacheKey = "urlhaus:" + Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value.ToLowerInvariant())));
    if (cache.TryGetValue<JsonElement>(cacheKey, out var cached)) { content.Dispose(); return Results.Ok(cached); }
    try
    {
        using (content)
        using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = content })
        {
            request.Headers.TryAddWithoutValidation("Auth-Key", authKey);
            using var response = await clients.CreateClient("AbuseCh").SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!response.IsSuccessStatusCode) return Results.StatusCode(response.StatusCode == HttpStatusCode.TooManyRequests ? 429 : 503);
            var body = await ReadBoundedResponseAsync(response.Content, 2_000_000, ct); if (body is null) return Results.StatusCode(502);
            using var json = JsonDocument.Parse(body, new JsonDocumentOptions { MaxDepth = 32 }); var root = json.RootElement;
            string? Read(string name) => root.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() is { Length: > 500 } s ? s[..500] : v.GetString()) : null;
            var payload = JsonSerializer.SerializeToElement(new { source = "URLhaus", state = "ready", query = value, queryStatus = Read("query_status"), url = Read("url"), urlStatus = Read("url_status"), host = Read("host"), dateAdded = Read("date_added"), threat = Read("threat"), tags = root.TryGetProperty("tags", out var tags) && tags.ValueKind == JsonValueKind.Array ? tags.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()).Take(20).ToArray() : Array.Empty<string?>(), payloadHash = root.TryGetProperty("payload", out var payloadNode) && payloadNode.ValueKind == JsonValueKind.Object && payloadNode.TryGetProperty("response", out var hashNode) ? hashNode.GetString() : null, updatedAt = DateTimeOffset.UtcNow });
            cache.Set(cacheKey, payload, TimeSpan.FromMinutes(5)); return Results.Ok(payload);
        }
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Results.StatusCode(504); }
    catch (HttpRequestException) { return Results.StatusCode(503); }
    catch (JsonException) { return Results.StatusCode(502); }
});
app.MapPost("/intel/registration-country", async (HttpContext context, JsonElement input, IntelResponseCache cache, IHttpClientFactory clients, CancellationToken ct) =>
{
    var value = input.TryGetProperty("address", out var node) && node.ValueKind == JsonValueKind.String ? node.GetString()?.Trim() ?? "" : "";
    if (value.Length > 64 || !IPAddress.TryParse(value.Trim('[', ']'), out var address) || !IsPublicRdapAddress(address))
        return Results.BadRequest(new { state = "invalid", message = "Укажите публичный глобально маршрутизируемый IPv4 или IPv6 адрес. Домены и специальные диапазоны не принимаются." });
    if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
    value = address.ToString();
    if (!throttle.TryAcquire(context.Connection.RemoteIpAddress?.ToString() ?? "local", requestsPerMinute, TimeSpan.FromMinutes(1)))
        return Results.Json(new { state = "rate_limited", message = "Лимит запросов к реестру исчерпан; повторите позже." }, statusCode: 429);
    var cacheKey = "rdap-country:" + Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));
    if (cache.TryGetValue<JsonElement>(cacheKey, out var saved)) return Results.Ok(saved);
    var family = address.AddressFamily == AddressFamily.InterNetwork ? "ipv4" : "ipv6";
    var bootstrapKey = "rdap-bootstrap:" + family;
    List<(string[] Prefixes, string[] Urls)>? services = cache.Get<List<(string[] Prefixes, string[] Urls)>>(bootstrapKey);
    if (services is null)
    {
        try
        {
            using var bootstrapResponse = await clients.CreateClient("IanaRdapBootstrap").GetAsync($"https://data.iana.org/rdap/{family}.json", HttpCompletionOption.ResponseHeadersRead, ct);
            if (!bootstrapResponse.IsSuccessStatusCode) return Results.Json(new { state = "unavailable", message = "Реестр IANA временно недоступен." }, statusCode: 503);
            var bootstrapBytes = await ReadBoundedResponseAsync(bootstrapResponse.Content, 1_000_000, ct);
            if (bootstrapBytes is null) return Results.Json(new { state = "unavailable", message = "Ответ IANA превысил допустимый размер." }, statusCode: 502);
            using var bootstrap = JsonDocument.Parse(bootstrapBytes, new JsonDocumentOptions { MaxDepth = 16 });
            services = [];
            if (bootstrap.RootElement.TryGetProperty("services", out var serviceNodes) && serviceNodes.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in serviceNodes.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Array || item.GetArrayLength() != 2 || item[0].ValueKind != JsonValueKind.Array || item[1].ValueKind != JsonValueKind.Array) continue;
                    var prefixes = item[0].EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!).Where(x => x.Length <= 64).ToArray();
                    var urls = item[1].EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!).Where(x => Uri.TryCreate(x, UriKind.Absolute, out var endpoint) && endpoint.Scheme == Uri.UriSchemeHttps && endpoint.Port == 443 && string.IsNullOrEmpty(endpoint.UserInfo) && string.IsNullOrEmpty(endpoint.Query) && string.IsNullOrEmpty(endpoint.Fragment)).ToArray();
                    if (prefixes.Length > 0 && urls.Length > 0) services.Add((prefixes, urls));
                }
            }
            if (services.Count == 0) return Results.Json(new { state = "unavailable", message = "В ответе IANA не найдено RDAP-служб для этого адресного семейства." }, statusCode: 502);
            cache.Set(bootstrapKey, services, TimeSpan.FromHours(24), services.Sum(x => x.Prefixes.Sum(y => Encoding.UTF8.GetByteCount(y)) + x.Urls.Sum(y => Encoding.UTF8.GetByteCount(y))) + 512L);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Results.Json(new { state = "unavailable", message = "Истёк срок ожидания ответа IANA." }, statusCode: 504); }
        catch (HttpRequestException) { return Results.Json(new { state = "unavailable", message = "Реестр IANA временно недоступен." }, statusCode: 503); }
        catch (JsonException) { return Results.Json(new { state = "unavailable", message = "Реестр IANA вернул некорректные данные." }, statusCode: 502); }
    }
    string[]? selectedUrls = null;
    var bestPrefix = -1;
    foreach (var service in services)
        foreach (var prefix in service.Prefixes)
            if (AddressInPrefix(address, prefix, out var bits) && bits > bestPrefix) { bestPrefix = bits; selectedUrls = service.Urls; }
    if (selectedUrls is null) return Results.Json(new { state = "unavailable", message = "IANA не указала RDAP-сервер для этого адреса." }, statusCode: 503);
    var allowedHosts = selectedUrls.Select(x => new Uri(x).IdnHost).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var baseUrl = selectedUrls.FirstOrDefault(x => new Uri(x).IdnHost.Length <= 253);
    if (baseUrl is null) return Results.Json(new { state = "unavailable", message = "Для адреса не найден допустимый HTTPS RDAP-сервер." }, statusCode: 503);
    var current = new Uri(baseUrl.TrimEnd('/') + "/ip/" + Uri.EscapeDataString(value), UriKind.Absolute);
    try
    {
        for (var redirect = 0; redirect <= 2; redirect++)
        {
            if (current.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(current.UserInfo) || !allowedHosts.Contains(current.IdnHost)) return Results.Json(new { state = "unavailable", message = "RDAP перенаправил запрос на непроверенный сервер." }, statusCode: 502);
            using var request = new HttpRequestMessage(HttpMethod.Get, current);
            using var response = await clients.CreateClient("RdapRegistry").SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            if ((int)response.StatusCode is >= 300 and < 400)
            {
                if (response.Headers.Location is null || redirect == 2) return Results.Json(new { state = "unavailable", message = "RDAP вернул некорректное перенаправление." }, statusCode: 502);
                current = response.Headers.Location.IsAbsoluteUri ? response.Headers.Location : new Uri(current, response.Headers.Location);
                continue;
            }
            if (!response.IsSuccessStatusCode) return Results.Json(new { state = "unavailable", message = "Авторитетный RDAP-реестр временно не вернул данные." }, statusCode: response.StatusCode == HttpStatusCode.TooManyRequests ? 429 : 503);
            var body = await ReadBoundedResponseAsync(response.Content, 512_000, ct);
            if (body is null) return Results.Json(new { state = "unavailable", message = "Ответ RDAP превысил допустимый размер." }, statusCode: 502);
            using var registration = JsonDocument.Parse(body, new JsonDocumentOptions { MaxDepth = 32 });
            var country = registration.RootElement.TryGetProperty("country", out var countryNode) && countryNode.ValueKind == JsonValueKind.String ? countryNode.GetString()?.Trim().ToUpperInvariant() : null;
            if (country is null || !Regex.IsMatch(country, "^[A-Z]{2}$", RegexOptions.CultureInvariant))
                return Results.Ok(JsonSerializer.SerializeToElement(new { state = "unknown", address = value, message = "Реестр не опубликовал ISO-код страны регистрации для этого диапазона." }));
            var result = JsonSerializer.SerializeToElement(new { state = "ready", address = value, countryCode = country, source = "Authoritative RIR RDAP registration record", sourceUrl = current.AbsoluteUri });
            cache.Set(cacheKey, result, TimeSpan.FromHours(12));
            return Results.Ok(result);
        }
        return Results.Json(new { state = "unavailable", message = "Не удалось получить ответ от RDAP." }, statusCode: 502);
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Results.Json(new { state = "unavailable", message = "Истёк срок ожидания ответа RDAP." }, statusCode: 504); }
    catch (HttpRequestException) { return Results.Json(new { state = "unavailable", message = "Авторитетный RDAP-реестр временно недоступен." }, statusCode: 503); }
    catch (JsonException) { return Results.Json(new { state = "unavailable", message = "Авторитетный RDAP-реестр вернул некорректные данные." }, statusCode: 502); }
});
app.MapGet("/intel/cve",async(string? q,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    var query=(q??"").Trim();if(query.Length>120||query.Any(char.IsControl))return Results.BadRequest(new{message="CVE query must be at most 120 characters."});
    var key="nvd:"+(query.Length==0?"latest":query.ToUpperInvariant());if(cache.TryGetValue<JsonElement>(key,out var cached))return Results.Ok(cached);
    var isCveId=Regex.IsMatch(query,"^CVE-\\d{4}-\\d{4,}$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
    var pageSize=query.Length==0?12:isCveId?1:8;
    var parameter=query.Length==0?$"resultsPerPage={pageSize}":isCveId?$"cveId={Uri.EscapeDataString(query.ToUpperInvariant())}&resultsPerPage={pageSize}":$"keywordSearch={Uri.EscapeDataString(query)}&resultsPerPage={pageSize}";
    try
    {
        using var response=await clients.CreateClient("NvdIntel").GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?"+parameter,HttpCompletionOption.ResponseHeadersRead,ct);
        if((int)response.StatusCode==429)return Results.StatusCode(429);if(!response.IsSuccessStatusCode)return Results.StatusCode(503);
        var body=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(body is null)return Results.StatusCode(502);using var firstPage=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=48});
        if(!NvdResultWindow.TryReadTotalResults(firstPage.RootElement,out var totalResults))return Results.StatusCode(502);
        var latestPageStart=NvdResultWindow.StartIndex(totalResults,pageSize);
        JsonDocument page=firstPage;
        if(latestPageStart>0)
        {
            using var latestResponse=await clients.CreateClient("NvdIntel").GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?"+parameter+"&startIndex="+latestPageStart,HttpCompletionOption.ResponseHeadersRead,ct);
            if((int)latestResponse.StatusCode==429)return Results.StatusCode(429);if(!latestResponse.IsSuccessStatusCode)return Results.StatusCode(503);
            var latestBody=await ReadBoundedResponseAsync(latestResponse.Content,2_000_000,ct);if(latestBody is null)return Results.StatusCode(502);
            page=JsonDocument.Parse(latestBody,new JsonDocumentOptions{MaxDepth=48});
        }
        var results=new List<object>();if(page.RootElement.TryGetProperty("vulnerabilities",out var vulnerabilities))foreach(var item in vulnerabilities.EnumerateArray().Reverse().Take(pageSize))
        {
            if(!item.TryGetProperty("cve",out var cve))continue;var id=cve.TryGetProperty("id",out var idNode)?idNode.GetString():null;
            string? description=null;if(cve.TryGetProperty("descriptions",out var descriptions)&&descriptions.ValueKind==JsonValueKind.Array){var values=descriptions.EnumerateArray().ToArray();var selected=values.FirstOrDefault(x=>x.TryGetProperty("lang",out var lang)&&lang.GetString()=="en");if(selected.ValueKind!=JsonValueKind.Object)selected=values.FirstOrDefault(x=>x.ValueKind==JsonValueKind.Object);if(selected.ValueKind==JsonValueKind.Object&&selected.TryGetProperty("value",out var value))description=value.GetString();}
            var (score, severity) = NvdCvss.Read(cve);
            results.Add(new{id,published=cve.TryGetProperty("published",out var published)?published.GetString():null,description,score,severity,url=id is null?null:"https://nvd.nist.gov/vuln/detail/"+id});
        }
        if(!ReferenceEquals(page,firstPage))page.Dispose();
        var payload=JsonSerializer.SerializeToElement(new{source="NIST NVD",query,totalResults,updatedAt=DateTimeOffset.UtcNow,results});cache.Set(key,payload,TimeSpan.FromMinutes(10));return Results.Ok(payload);
    }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});
app.MapGet("/intel/cpe-vulnerabilities",async(string? cpe,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    if(!NvdCpeName.TryNormalize(cpe,out var normalizedCpe))return Results.BadRequest(new{message="Укажите точный CPE 2.3 с product и version; wildcard в этих полях не допускается."});
    var cacheKey="nvd-cpe:"+normalizedCpe;if(cache.TryGetValue<JsonElement>(cacheKey,out var cached))return Results.Ok(cached);
    const int pageSize=20;var parameter="cpeName="+Uri.EscapeDataString(normalizedCpe)+"&isVulnerable&resultsPerPage="+pageSize;
    try
    {
        using var response=await clients.CreateClient("NvdIntel").GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?"+parameter,HttpCompletionOption.ResponseHeadersRead,ct);
        if((int)response.StatusCode==429)return Results.StatusCode(429);if(!response.IsSuccessStatusCode)return Results.StatusCode(503);
        var body=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(body is null)return Results.StatusCode(502);using var firstPage=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=48});
        if(!NvdResultWindow.TryReadTotalResults(firstPage.RootElement,out var totalResults))return Results.StatusCode(502);
        var latestPageStart=NvdResultWindow.StartIndex(totalResults,pageSize);JsonDocument page=firstPage;
        if(latestPageStart>0)
        {
            using var latestResponse=await clients.CreateClient("NvdIntel").GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?"+parameter+"&startIndex="+latestPageStart,HttpCompletionOption.ResponseHeadersRead,ct);
            if((int)latestResponse.StatusCode==429)return Results.StatusCode(429);if(!latestResponse.IsSuccessStatusCode)return Results.StatusCode(503);
            var latestBody=await ReadBoundedResponseAsync(latestResponse.Content,2_000_000,ct);if(latestBody is null)return Results.StatusCode(502);page=JsonDocument.Parse(latestBody,new JsonDocumentOptions{MaxDepth=48});
        }
        var results=new List<object>();if(page.RootElement.TryGetProperty("vulnerabilities",out var vulnerabilities))foreach(var item in vulnerabilities.EnumerateArray().Reverse().Take(pageSize))
        {
            if(!item.TryGetProperty("cve",out var cve))continue;var id=cve.TryGetProperty("id",out var idNode)?idNode.GetString():null;
            string? description=null;if(cve.TryGetProperty("descriptions",out var descriptions)&&descriptions.ValueKind==JsonValueKind.Array){var values=descriptions.EnumerateArray().ToArray();var selected=values.FirstOrDefault(x=>x.TryGetProperty("lang",out var lang)&&lang.GetString()=="en");if(selected.ValueKind!=JsonValueKind.Object)selected=values.FirstOrDefault(x=>x.ValueKind==JsonValueKind.Object);if(selected.ValueKind==JsonValueKind.Object&&selected.TryGetProperty("value",out var value))description=value.GetString();}
            var (score, severity) = NvdCvss.Read(cve);
            results.Add(new{id,published=cve.TryGetProperty("published",out var published)?published.GetString():null,description,score,severity,url=id is null?null:"https://nvd.nist.gov/vuln/detail/"+id});
        }
        if(!ReferenceEquals(page,firstPage))page.Dispose();var payload=JsonSerializer.SerializeToElement(new{source="NIST NVD",cpe=normalizedCpe,matchBasis="NVD CPE applicability statement with isVulnerable=true",totalResults,updatedAt=DateTimeOffset.UtcNow,results});cache.Set(cacheKey,payload,TimeSpan.FromMinutes(10));return Results.Ok(payload);
    }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});
app.MapGet("/intel/epss",async(string? cve,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    var ids=(cve??"").Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(x=>x.ToUpperInvariant()).Distinct(StringComparer.Ordinal).ToArray();
    if(ids.Length is <1 or >20||ids.Any(x=>!Regex.IsMatch(x,@"^CVE-\d{4}-\d{4,}$",RegexOptions.CultureInvariant)))return Results.BadRequest(new{message="Укажите от 1 до 20 корректных CVE ID через запятую."});
    var key="epss:"+string.Join(',',ids.Order(StringComparer.Ordinal));if(cache.TryGetValue<JsonElement>(key,out var cached))return Results.Ok(cached);
    try
    {
        using var response=await clients.CreateClient("FirstEpss").GetAsync("https://api.first.org/data/v1/epss?cve="+Uri.EscapeDataString(string.Join(',',ids)),HttpCompletionOption.ResponseHeadersRead,ct);
        if((int)response.StatusCode==429)return Results.StatusCode(429);if(!response.IsSuccessStatusCode)return Results.StatusCode(503);
        var body=await ReadBoundedResponseAsync(response.Content,256_000,ct);if(body is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=12});
        if(!json.RootElement.TryGetProperty("data",out var records)||records.ValueKind!=JsonValueKind.Array)return Results.StatusCode(502);
        var data=records.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.Object&&x.TryGetProperty("cve",out var idNode)&&idNode.ValueKind==JsonValueKind.String&&ids.Contains(idNode.GetString(),StringComparer.Ordinal)).Select(x=>new{cve=x.GetProperty("cve").GetString(),epss=x.TryGetProperty("epss",out var score)?score.GetString():null,percentile=x.TryGetProperty("percentile",out var percentile)?percentile.GetString():null,date=x.TryGetProperty("date",out var date)?date.GetString():null}).ToArray();
        var payload=JsonSerializer.SerializeToElement(new{source="FIRST EPSS",updatedAt=DateTimeOffset.UtcNow,results=data});cache.Set(key,payload,TimeSpan.FromHours(1));return Results.Ok(payload);
    }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});
app.MapGet("/intel/kev",async(string? q,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    var query=(q??"").Trim();if(query.Length>120||query.Any(char.IsControl))return Results.BadRequest(new{message="Search query must be at most 120 characters."});
    try
    {
        const string catalogKey="cisa:kev:catalog:v1";
        if(!cache.TryGetValue<JsonElement>(catalogKey,out var catalog))
        {
            using var response=await clients.CreateClient("CisaKev").GetAsync("https://www.cisa.gov/sites/default/files/feeds/known_exploited_vulnerabilities.json",HttpCompletionOption.ResponseHeadersRead,ct);
            if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==System.Net.HttpStatusCode.TooManyRequests?429:503);
            var body=await ReadBoundedResponseAsync(response.Content,5_000_000,ct);if(body is null)return Results.StatusCode(502);
            using var json=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=32});
            if(!json.RootElement.TryGetProperty("vulnerabilities",out var records)||records.ValueKind!=JsonValueKind.Array)return Results.StatusCode(502);
            catalog=KnownExploitedVulnerabilities.NormalizeCatalog(json.RootElement);cache.Set(catalogKey,catalog,TimeSpan.FromMinutes(15));
        }
        return Results.Ok(KnownExploitedVulnerabilities.Filter(catalog,query,DateTimeOffset.UtcNow));
    }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});app.MapMethods("/intel/certificates",["GET","POST"],async(HttpContext context,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>
{
    JsonElement? lookupBody=null;
    if(HttpMethods.IsPost(context.Request.Method)){lookupBody=await ReadIntelLookupBodyAsync(context,ct);if(lookupBody is null)return Results.BadRequest(new{message="Тело JSON-запроса некорректно или превышает 4 КиБ."});}
    var domain=HttpMethods.IsPost(context.Request.Method)?ReadIntelLookupString(lookupBody,"domain"):context.Request.Query["domain"].ToString();
    var host=(domain??"").Trim().TrimEnd('.').ToLowerInvariant();
    if(host.Length>253||!host.Contains('.')||host.Split('.').Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant))||host.Split('.').Last().Length<2||Regex.IsMatch(host,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant))return Results.BadRequest(new{message="Укажите корректный публичный домен DNS."});
    var key="ct:"+host;if(cache.TryGetValue<JsonElement>(key,out var cached))return Results.Ok(cached);
    try
    {
        var query=Uri.EscapeDataString("%."+host);using var response=await clients.CreateClient("CertTransparency").GetAsync("https://crt.sh/?q="+query+"&output=json",HttpCompletionOption.ResponseHeadersRead,ct);
        if(response.StatusCode==System.Net.HttpStatusCode.TooManyRequests)return Results.StatusCode(429);if(!response.IsSuccessStatusCode)return Results.StatusCode(503);
        var body=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(body is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=24});if(json.RootElement.ValueKind!=JsonValueKind.Array)return Results.StatusCode(502);
        var rows=json.RootElement.EnumerateArray().Select(item=>
        {
            static string? Read(JsonElement row,string name)=>AstatRadon.Core.Tools.CertificateTransparencyFields.Read(row,name);
            var names=(Read(item,"name_value")??"").Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(x=>x.TrimStart('*', '.').TrimEnd('.').ToLowerInvariant()).Where(name=>name.Length<=253&&(name==host||name.EndsWith("."+host,StringComparison.Ordinal))&&name.Split('.').All(label=>label.Length is >0 and <=63&&Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant))).Distinct().Take(20).ToArray();
            return new{id=Read(item,"id"),issuer=Read(item,"issuer_name") is {Length:>240} issuer?issuer[..240]:Read(item,"issuer_name"),loggedAt=Read(item,"entry_timestamp"),notBefore=Read(item,"not_before"),notAfter=Read(item,"not_after"),names};
        }).Where(x=>x.names.Length>0).OrderByDescending(x=>x.loggedAt).Take(50).ToArray();
        var payload=JsonSerializer.SerializeToElement(new{source="Certificate Transparency · crt.sh",domain=host,updatedAt=DateTimeOffset.UtcNow,total=rows.Length,results=rows});cache.Set(key,payload,TimeSpan.FromMinutes(30));return Results.Ok(payload);
    }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}
});using var assemblyStream = File.OpenRead(typeof(Program).Assembly.Location);
var buildHash = Convert.ToHexString(SHA256.HashData(assemblyStream));
assemblyStream.Close();
async Task<bool> IsDatabaseReadyAsync(CancellationToken requestToken)
{
    if (db is null) return false;
    return await DatabaseReadiness.IsReadyAsync(async ct =>
    {
        await using var command = db.CreateCommand("SELECT count(*) FROM astatradon.accounts WHERE false");
        command.CommandTimeout = 3;
        await command.ExecuteScalarAsync(ct);
    }, requestToken);
}
app.MapGet("/health", async (CancellationToken ct) =>
{
    if (!await IsDatabaseReadyAsync(ct)) return Results.StatusCode(503);
    return Results.Ok(new { status = "ready", buildHash });
});
app.MapGet("/api/health", async (CancellationToken ct) =>
{
    if (!await IsDatabaseReadyAsync(ct)) return Results.StatusCode(503);
    return Results.Ok(new { status = "ready" });
});
var smtpHealthLock = new SemaphoreSlim(1, 1);
var smtpHealthUpdatedAt = DateTimeOffset.MinValue;
var smtpHealthState = "Unknown";
var routeHealthLock = new SemaphoreSlim(1, 1);
var routeHealthUpdatedAt = DateTimeOffset.MinValue;
var routeHealthSnapshot = new (string Name, string Status, string Message)[]
{
    ("Website", "Unknown", "Проверка сайта ещё не выполнялась."),
    ("Downloads", "Unknown", "Проверка манифеста выпуска ещё не выполнялась.")
};
async Task<(string Name, string Status, string Message)[]> GetPublicRouteHealthAsync(CancellationToken ct)
{
    if (DateTimeOffset.UtcNow - routeHealthUpdatedAt < TimeSpan.FromMinutes(1)) return routeHealthSnapshot;
    await routeHealthLock.WaitAsync(ct);
    try
    {
        if (DateTimeOffset.UtcNow - routeHealthUpdatedAt < TimeSpan.FromMinutes(1)) return routeHealthSnapshot;
        var website = (Name: "Website", Status: "Degraded", Message: "Публичный сайт не прошёл проверку.");
        var downloads = (Name: "Downloads", Status: "Degraded", Message: "Манифест выпуска не прошёл проверку.");
        if (Uri.TryCreate(cfg["PublicOrigin"], UriKind.Absolute, out var origin) && origin.Scheme == Uri.UriSchemeHttps &&
            string.IsNullOrEmpty(origin.UserInfo) && string.IsNullOrEmpty(origin.Query) && string.IsNullOrEmpty(origin.Fragment))
        {
            var client = app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("PublicStatusCheck");
            try
            {
                using var response = await client.GetAsync(new Uri(origin, "/"), HttpCompletionOption.ResponseHeadersRead, ct);
                website = response.IsSuccessStatusCode
                    ? ("Website", "Operational", "Публичная главная страница отвечает по HTTPS.")
                    : ("Website", (int)response.StatusCode >= 500 ? "Outage" : "Degraded", "Публичная главная страница вернула ошибку.");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch { website = ("Website", "Outage", "Публичная главная страница не отвечает."); }
            try
            {
                using var response = await client.GetAsync(new Uri(origin, "/download/release.json"), HttpCompletionOption.ResponseHeadersRead, ct);
                if (response.IsSuccessStatusCode)
                {
                    var bytes = await ReadBoundedResponseAsync(response.Content, 256 * 1024, ct);
                    if (bytes is not null)
                    {
                        using var manifest = JsonDocument.Parse(bytes);
                        var root = manifest.RootElement;
                        var versionName = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("version", out var version) && version.ValueKind == JsonValueKind.String ? version.GetString() : null;
                        var valid = !string.IsNullOrWhiteSpace(versionName) && root.TryGetProperty("parts", out var parts) && parts.ValueKind == JsonValueKind.Array && parts.GetArrayLength() > 0;
                        downloads = valid
                            ? ("Downloads", "Operational", $"Манифест выпуска {versionName} доступен.")
                            : ("Downloads", "Degraded", "Манифест выпуска имеет неверный формат.");
                    }
                }
                else downloads = ("Downloads", (int)response.StatusCode >= 500 ? "Outage" : "Degraded", "Манифест выпуска недоступен.");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch { downloads = ("Downloads", "Outage", "Манифест выпуска не отвечает или имеет неверный формат."); }
        }
        routeHealthSnapshot = [website, downloads];
        routeHealthUpdatedAt = DateTimeOffset.UtcNow;
        return routeHealthSnapshot;
    }
    finally { routeHealthLock.Release(); }
}
async Task<(string State, string Message)> GetSmtpHealthAsync(CancellationToken ct)
{
    if (DateTimeOffset.UtcNow - smtpHealthUpdatedAt < TimeSpan.FromMinutes(1))
        return (smtpHealthState, smtpHealthState == "Operational" ? "Почтовое соединение и аутентификация доступны." : "Почтовый транспорт временно недоступен или не настроен.");
    await smtpHealthLock.WaitAsync(ct);
    try
    {
        if (DateTimeOffset.UtcNow - smtpHealthUpdatedAt < TimeSpan.FromMinutes(1))
            return (smtpHealthState, smtpHealthState == "Operational" ? "Почтовое соединение и аутентификация доступны." : "Почтовый транспорт временно недоступен или не настроен.");
        var host = cfg["Smtp:Host"];
        var port = cfg.GetValue("Smtp:Port", 587);
        var username = cfg["Smtp:Username"];
        var password = cfg["Smtp:Password"];
        if (string.IsNullOrWhiteSpace(host) || !Uri.TryCreate(cfg["PublicOrigin"], UriKind.Absolute, out var origin) || origin.Scheme != "https" ||
            !MailboxAddress.TryParse(cfg["Smtp:From"], out _) || (!string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password)))
        {
            smtpHealthState = "Degraded";
        }
        else
        {
            smtpHealthState = "Operational";
            try
            {
                using var smtp = new SmtpClient { Timeout = 4000 };
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeout.CancelAfter(TimeSpan.FromSeconds(4));
                var local = app.Environment.IsDevelopment() && host is "127.0.0.1" or "localhost" or "::1";
                await smtp.ConnectAsync(host, port, local ? SecureSocketOptions.None : port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, timeout.Token);
                if (!string.IsNullOrWhiteSpace(username))
                {
                    try { await smtp.AuthenticateAsync(username, password!, timeout.Token); }
                    catch (MailKit.Security.AuthenticationException) { smtpHealthState = "Degraded"; }
                }
                if (smtpHealthState != "Degraded") smtpHealthState = "Operational";
                if (smtp.IsConnected) await smtp.DisconnectAsync(true, CancellationToken.None);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch { smtpHealthState = "Outage"; }
        }
        smtpHealthUpdatedAt = DateTimeOffset.UtcNow;
        return (smtpHealthState, smtpHealthState == "Operational" ? "Почтовое соединение и аутентификация доступны." : "Почтовый транспорт временно недоступен или не настроен.");
    }
    finally { smtpHealthLock.Release(); }
}
async Task<(string Name, string Status, string Message)[]> CollectPublicHealthAsync(CancellationToken ct)
{
    var apiState = "Operational";
    var databaseState = db is null ? "Outage" : "Operational";
    var authState = db is null ? "Outage" : "Operational";
    var communityState = db is null ? "Outage" : "Operational";
    if (db is not null)
    {
        try
        {
            await using var command = db.CreateCommand("SELECT 1");
            await command.ExecuteScalarAsync(ct);
            await using var schema = db.CreateCommand("SELECT to_regclass('astatradon.accounts') IS NOT NULL AND to_regclass('astatradon.sessions') IS NOT NULL, to_regclass('astatradon.chat_channels') IS NOT NULL AND to_regclass('astatradon.chat_messages') IS NOT NULL AND to_regclass('astatradon.chat_channel_members') IS NOT NULL");
            await using var reader = await schema.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
            {
                authState = reader.GetBoolean(0) ? "Operational" : "Degraded";
                communityState = reader.GetBoolean(1) ? "Operational" : "Degraded";
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { databaseState = "Outage"; authState = "Outage"; communityState = "Outage"; }
    }
    var email = await GetSmtpHealthAsync(ct);
    var routes = await GetPublicRouteHealthAsync(ct);
    var components = new (string Name, string Status, string Message)[]
    {
        routes[0],
        ("API", apiState, "Публичная проверка API доступна."),
        ("Authentication", authState, authState == "Operational" ? "Хранилища аккаунтов и сессий доступны." : "Служба авторизации требует внимания."),
        ("Community", communityState, communityState == "Operational" ? "Хранилища Community доступны." : "Служба Community требует внимания."),
        ("Database", databaseState, databaseState == "Operational" ? "Проверка соединения с базой завершилась успешно." : "База данных временно недоступна."),
        ("Email Service", email.State, email.Message),
        routes[1]
    };
    if (db is not null)
    {
        try
        {
            var scheduled = new Dictionary<string, string>(StringComparer.Ordinal);
            await using var maintenance = db.CreateCommand("SELECT component,title FROM astatradon.status_incidents WHERE status='Maintenance' AND starts_at<=now() AND (ends_at IS NULL OR ends_at>now()) AND resolved_at IS NULL ORDER BY starts_at DESC LIMIT 100");
            await using var reader = await maintenance.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct)) if (!scheduled.ContainsKey(reader.GetString(0))) scheduled[reader.GetString(0)] = reader.GetString(1);
            components = components.Select(component =>
            {
                if (!scheduled.TryGetValue(component.Name, out var title)) return component;
                var detail = $"Плановые работы: {title}.";
                return component.Status == "Outage"
                    ? (component.Name, component.Status, component.Message + " " + detail)
                    : (component.Name, "Maintenance", detail);
            }).ToArray();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { /* Health checks remain available if the optional incident schema is absent. */ }
    }
    return components;
}
async Task StorePublicHealthAsync((string Name, string Status, string Message)[] components, CancellationToken ct)
{
    if (db is null) return;
    try
    {
        foreach (var component in components)
        {
            await using var sample = db.CreateCommand("INSERT INTO astatradon.status_health_history(bucket_start,component,status) VALUES(date_bin('5 minutes',now(),'2000-01-01 00:00:00+00'::timestamptz),$1,$2) ON CONFLICT(bucket_start,component) DO UPDATE SET status=excluded.status");
            sample.Parameters.AddWithValue(component.Name);
            sample.Parameters.AddWithValue(component.Status);
            await sample.ExecuteNonQueryAsync(ct);
        }
        await using var cleanup = db.CreateCommand("DELETE FROM astatradon.status_health_history WHERE bucket_start < now()-interval '30 days'");
        await cleanup.ExecuteNonQueryAsync(ct);
    }
    catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
    catch { /* Status reporting must remain available if history storage is unavailable. */ }
}
var publicHealthLock = new SemaphoreSlim(1, 1);
var publicHealthUpdatedAt = DateTimeOffset.MinValue;
(string Name, string Status, string Message)[]? publicHealthSnapshot = null;
async Task<((string Name, string Status, string Message)[] Components, DateTimeOffset CheckedAt)> GetPublicHealthSnapshotAsync(CancellationToken ct)
{
    if (publicHealthSnapshot is not null && DateTimeOffset.UtcNow - publicHealthUpdatedAt < TimeSpan.FromSeconds(30))
        return (publicHealthSnapshot, publicHealthUpdatedAt);
    await publicHealthLock.WaitAsync(ct);
    try
    {
        if (publicHealthSnapshot is not null && DateTimeOffset.UtcNow - publicHealthUpdatedAt < TimeSpan.FromSeconds(30))
            return (publicHealthSnapshot, publicHealthUpdatedAt);
        var components = await CollectPublicHealthAsync(ct);
        var checkedAt = DateTimeOffset.UtcNow;
        await StorePublicHealthAsync(components, ct);
        publicHealthSnapshot = components;
        publicHealthUpdatedAt = checkedAt;
        return (components, checkedAt);
    }
    finally { publicHealthLock.Release(); }
}
app.MapGet("/status/health", async (CancellationToken ct) =>
{
    var snapshot = await GetPublicHealthSnapshotAsync(ct);
    return Results.Ok(new { checkedAt = snapshot.CheckedAt, components = snapshot.Components.Select(x => new { name = x.Name, status = x.Status, message = x.Message }) });
});
app.MapGet("/status/health/history", async (int? days, CancellationToken ct) =>
{
    if (db is null) return Results.StatusCode(503);
    var range = Math.Clamp(days ?? 30, 1, 30);
    await using var command = db.CreateCommand("SELECT component,status,bucket_start FROM astatradon.status_health_history WHERE bucket_start >= now()-($1*interval '1 day') ORDER BY bucket_start DESC,component LIMIT 50000");
    command.Parameters.AddWithValue(range);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var rows = new List<object>();
    while (await reader.ReadAsync(ct)) rows.Add(new { component = reader.GetString(0), status = reader.GetString(1), checkedAt = reader.GetFieldValue<DateTimeOffset>(2) });
    return Results.Ok(new { days = range, samples = rows });
});
app.MapPost("/auth/register", async (RegisterRequest r, CancellationToken ct) =>
{
    if (!r.AcceptedTerms || !r.AcceptedPrivacy || r.TermsVersion != LegalDocumentVersions.Terms ||
        r.PrivacyVersion != LegalDocumentVersions.Privacy || r.Email is null || r.UserName is null || r.Password is null)
        return Results.BadRequest();
    try { AccountValidation.ValidateEmail(r.Email); AccountValidation.ValidateUserName(r.UserName); AccountValidation.ValidateNewPassword(r.Password); }
    catch (ArgumentException) {return Results.BadRequest();}
    if (db is null) return Results.StatusCode(503);
    var id = Guid.NewGuid();
    var token = Token();
    var code = NewCode();
    await using var conn = await db.OpenConnectionAsync(ct);
    await using var tx = await conn.BeginTransactionAsync(ct);
    await using var insert = new NpgsqlCommand("""
        INSERT INTO astatradon.accounts(id,name,email,password_hash,confirmation,code_hash,valid_until,sent_at,
            terms_accepted_at,terms_version,privacy_accepted_at,privacy_version)
        VALUES ($1,$2,$3,$4,$5,$6,now()+interval '10 minutes',now(),now(),$7,now(),$8) ON CONFLICT DO NOTHING
        """,conn,tx);
    Add(insert,id,r.UserName,r.Email.Trim(),hasher.HashPassword(r.Email,r.Password),Digest(token),Digest(token+code),
        LegalDocumentVersions.Terms, LegalDocumentVersions.Privacy);
    if (await insert.ExecuteNonQueryAsync(ct) == 0) return Results.Accepted();
    if (!await SendConfirmation(r.Email.Trim(),token,code,ct)) return Results.Accepted();
    await tx.CommitAsync(ct);
    return Results.Accepted();
});
app.MapGet("/confirm", (HttpContext ctx) => {
    ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    return Results.Content("""
        <!doctype html><html lang="ru"><meta charset="utf-8"><title>AstatRadon</title>
        <h1>Подтверждение почты AstatRadon</h1><label>Код из письма <input id="code" inputmode="numeric" autocomplete="one-time-code" maxlength="6"></label><button>Подтвердить адрес</button><p></p>
        <script src="/confirm.js" defer></script></html>
        ""","text/html; charset=utf-8");
});
app.MapGet("/confirm.js", () => Results.Content(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"wwwroot","confirm.js")),"text/javascript; charset=utf-8"));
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
        return Results.Accepted();
    await tx.CommitAsync(ct);
    return Results.Accepted();
});
app.MapPost("/auth/forgot", async (EmailRequest request,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (string.IsNullOrWhiteSpace(request.Email) || request.Email.Length > 254) return Results.BadRequest();
    Guid? accountId=null; string? address=null; string? token=null; string? code=null;
    await using (var connection=await db.OpenConnectionAsync(ct))
    await using (var transaction=await connection.BeginTransactionAsync(ct))
    {
        await using (var find=new NpgsqlCommand("SELECT id,email FROM astatradon.accounts WHERE lower(email)=lower($1) AND confirmed AND deleted_at IS NULL",connection,transaction))
        {
            Add(find,request.Email.Trim()); await using var reader=await find.ExecuteReaderAsync(ct);
            if(await reader.ReadAsync(ct)){accountId=reader.GetGuid(0);address=reader.GetString(1);}
        }
        if(accountId is Guid id)
        {
            await using var cooling=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.password_resets WHERE account=$1 AND created_at>now()-interval '1 minute')",connection,transaction);
            Add(cooling,id);
            if((bool)(await cooling.ExecuteScalarAsync(ct)??false)){await transaction.CommitAsync(ct);return Results.Accepted();}
            token=Token();code=NewCode();
            await using(var clear=new NpgsqlCommand("DELETE FROM astatradon.password_resets WHERE account=$1",connection,transaction)){Add(clear,id);await clear.ExecuteNonQueryAsync(ct);}
            await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.password_resets(account,token_hash,code_hash,expires) VALUES($1,$2,$3,now()+interval '10 minutes')",connection,transaction)){Add(insert,id,Digest(token),Digest(token+code));await insert.ExecuteNonQueryAsync(ct);}
        }
        await transaction.CommitAsync(ct);
    }
    if(accountId is not null && !await SendPasswordReset(address!,token!,code!,ct) && token is not null)
    {
        await using var cleanup=db.CreateCommand("DELETE FROM astatradon.password_resets WHERE token_hash=$1");
        Add(cleanup,Digest(token));await cleanup.ExecuteNonQueryAsync(ct);
    }
    return Results.Accepted();
});
app.MapPost("/auth/login", async (HttpContext ctx,LoginRequest r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (string.IsNullOrEmpty(r.Email) || r.Email.Length>254 || string.IsNullOrEmpty(r.Password) || r.Password.Length>256) return Results.Unauthorized();
    if(r.DeviceName?.Length>512)return Results.BadRequest();
    var deviceName=string.IsNullOrWhiteSpace(r.DeviceName)?"Неизвестное устройство":new string(r.DeviceName.Where(c=>!char.IsControl(c)).Take(80).ToArray()).Trim();
    if(string.IsNullOrWhiteSpace(deviceName))deviceName="Неизвестное устройство";
    string ClientLabel(string? value,string fallback,int max) => string.IsNullOrWhiteSpace(value)?fallback:new string(value.Where(c=>!char.IsControl(c)).Take(max).ToArray()).Trim() is {Length:>0} clean?clean:fallback;
    var operatingSystem=ClientLabel(r.OperatingSystem,"Неизвестная ОС",120);
    var appVersion=ClientLabel(r.AppVersion,"Неизвестная версия",40);
    var deviceHash=Guid.TryParseExact(r.DeviceId,"N",out var parsedDeviceId)?Digest(parsedDeviceId.ToString("N")):(byte[]?)null;
    await using var connection=await db.OpenConnectionAsync(ct);
    await using var transaction=await connection.BeginTransactionAsync(ct);
    await using var cmd=new NpgsqlCommand("""
        SELECT a.id,a.email,a.password_hash,m.secret FROM astatradon.accounts a
        LEFT JOIN astatradon.account_mfa m ON m.account=a.id AND m.enabled_at IS NOT NULL
        WHERE lower(a.email)=lower($1) AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS (SELECT 1 FROM astatradon.moderation_state m
                          WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """,connection,transaction);
    Add(cmd,r.Email.Trim());
    await using var reader=await cmd.ExecuteReaderAsync(ct);
    if (!await reader.ReadAsync(ct))
    {
        hasher.VerifyHashedPassword("invalid-login",dummyLoginHash,r.Password);
        return Results.Unauthorized();
    }
    if(hasher.VerifyHashedPassword(reader.GetString(1),reader.GetString(2),r.Password)==PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    var id=reader.GetGuid(0);
    var protectedTotp=reader.IsDBNull(3)?null:(byte[])reader[3];
    await reader.DisposeAsync();
    if(protectedTotp is not null)
    {
        if(string.IsNullOrWhiteSpace(r.TotpCode))return Results.Json(new{code="totp_required",message="Введите код двухфакторной аутентификации или резервный код."},statusCode:StatusCodes.Status401Unauthorized);
        byte[] totpSecret;
        try{totpSecret=TotpService.Unprotect(protectedTotp,cfg["Security:TotpEncryptionKey"]);}
        catch(Exception ex) when(ex is InvalidOperationException or CryptographicException){return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);}
        try
        {
            var matchedStep=TotpService.FindMatchingStep(totpSecret,r.TotpCode,DateTimeOffset.UtcNow);
            if(matchedStep is long step)
            {
                await using var consumeTotp=new NpgsqlCommand("UPDATE astatradon.account_mfa SET last_totp_step=$1 WHERE account=$2 AND enabled_at IS NOT NULL AND (last_totp_step IS NULL OR last_totp_step<$1)",connection,transaction);
                Add(consumeTotp,step,id);
                if(await consumeTotp.ExecuteNonQueryAsync(ct)!=1)return Results.Unauthorized();
            }
            else
            {
                var recovery=NormalizeRecoveryCode(r.TotpCode);
                if(recovery is null)return Results.Unauthorized();
                await using var consumeRecovery=new NpgsqlCommand("DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1 AND code_hash=$2",connection,transaction);
                Add(consumeRecovery,id,Digest(recovery));
                if(await consumeRecovery.ExecuteNonQueryAsync(ct)!=1)return Results.Unauthorized();
            }
        }
        finally{CryptographicOperations.ZeroMemory(totpSecret);}
    }
    var session=new SessionResponse(Token(),Token(),DateTimeOffset.UtcNow.AddMinutes(15));
    await using var save=new NpgsqlCommand("INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,device_hash,device_name,last_ip) VALUES($1,$2,$3,$4,now()+interval '30 days',$5,$6,$7::inet) RETURNING family",connection,transaction);
    Add(save,Digest(session.AccessToken),Digest(session.RefreshToken),id,session.ExpiresAt,(object?)deviceHash??DBNull.Value,deviceName,(object?)ctx.Connection.RemoteIpAddress??DBNull.Value);
    var family=(Guid)(await save.ExecuteScalarAsync(ct))!;
    await using(var history=new NpgsqlCommand("INSERT INTO astatradon.session_refresh_history(token_hash,family) VALUES($1,$2)",connection,transaction)){Add(history,Digest(session.RefreshToken),family);await history.ExecuteNonQueryAsync(ct);}
    await using(var loginEvent=new NpgsqlCommand("INSERT INTO astatradon.account_login_history(account,session_family,login_type,device_name,operating_system,app_version,ip_address) VALUES($1,$2,'password',$3,$4,$5,$6::inet)",connection,transaction)){Add(loginEvent,id,family,deviceName,operatingSystem,appVersion,(object?)ctx.Connection.RemoteIpAddress??DBNull.Value);await loginEvent.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);
    return Results.Ok(session);
});
app.MapPost("/auth/refresh", async (HttpContext ctx,TokenRequest r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (r.Token?.Length!=43) return Results.Unauthorized();
    var session=new SessionResponse(Token(),Token(),DateTimeOffset.UtcNow.AddMinutes(15));
    var tokenHash=Digest(r.Token);
    await using var connection=await db.OpenConnectionAsync(ct);
    await using var transaction=await connection.BeginTransactionAsync(ct);
    Guid? family=null;
    await using(var find=new NpgsqlCommand("""
        SELECT s.family FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account
        WHERE s.refresh=$1 AND s.refresh_until>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        FOR UPDATE OF s
        """,connection,transaction)){Add(find,tokenHash);var value=await find.ExecuteScalarAsync(ct);if(value is Guid found)family=found;}
    if(family is null)
    {
        // A previously consumed refresh token is proof of token reuse. Revoke its active family.
        await using(var reused=new NpgsqlCommand("SELECT family FROM astatradon.session_refresh_history WHERE token_hash=$1 AND used_at IS NOT NULL",connection,transaction))
        {Add(reused,tokenHash);if(await reused.ExecuteScalarAsync(ct) is Guid reusedFamily)
            await using(var revoke=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE family=$1",connection,transaction)){Add(revoke,reusedFamily);await revoke.ExecuteNonQueryAsync(ct);}}
        await transaction.CommitAsync(ct);
        return Results.Unauthorized();
    }
    await using(var rotate=new NpgsqlCommand("""
        UPDATE astatradon.sessions SET access=$1,refresh=$2,expires=$3,last_seen_at=now(),last_ip=COALESCE($5::inet,last_ip)
        WHERE family=$6 AND refresh=$4 AND refresh_until>now()
        """,connection,transaction)){Add(rotate,Digest(session.AccessToken),Digest(session.RefreshToken),session.ExpiresAt,tokenHash,(object?)ctx.Connection.RemoteIpAddress??DBNull.Value,family.Value);if(await rotate.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.Unauthorized();}}
    // Backfill the consumed credential too, so sessions created before this migration gain replay detection on first rotation.
    await using(var consume=new NpgsqlCommand("INSERT INTO astatradon.session_refresh_history(token_hash,family,used_at) VALUES($1,$2,now()) ON CONFLICT(token_hash) DO UPDATE SET used_at=COALESCE(astatradon.session_refresh_history.used_at,EXCLUDED.used_at)",connection,transaction)){Add(consume,tokenHash,family.Value);await consume.ExecuteNonQueryAsync(ct);}
    await using(var next=new NpgsqlCommand("INSERT INTO astatradon.session_refresh_history(token_hash,family) VALUES($1,$2)",connection,transaction)){Add(next,Digest(session.RefreshToken),family.Value);await next.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);
    return Results.Ok(session);
});
app.MapPost("/auth/logout", async (TokenRequest r,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (r.Token?.Length!=43) return Results.BadRequest();
    await using var cmd=db.CreateCommand("DELETE FROM astatradon.sessions WHERE refresh=$1");
    Add(cmd,Digest(r.Token));
    await cmd.ExecuteNonQueryAsync(ct);
    return Results.NoContent();
});
app.MapGet("/account/mfa/status",async(HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    await using var cmd=db.CreateCommand("SELECT (m.enabled_at IS NOT NULL), (SELECT count(*) FROM astatradon.mfa_recovery_codes r WHERE r.account=m.account) FROM astatradon.account_mfa m WHERE m.account=$1");
    Add(cmd,account.Value);
    await using var reader=await cmd.ExecuteReaderAsync(ct);
    if(!await reader.ReadAsync(ct))return Results.Ok(new{enabled=false,recoveryCodesRemaining=0});
    return Results.Ok(new{enabled=reader.GetBoolean(0),recoveryCodesRemaining=reader.GetInt64(1)});
});
app.MapPost("/account/mfa/enroll",async(HttpContext ctx,MfaEnrollRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    if(string.IsNullOrWhiteSpace(request.Password))return Results.BadRequest(new{message="Для настройки двухфакторной аутентификации повторно введите пароль."});
    await using(var verify=db.CreateCommand("SELECT email,password_hash FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL"))
    {
        Add(verify,account.Value);
        await using var reader=await verify.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct))return Results.Unauthorized();
        var email=reader.GetString(0);var passwordHash=reader.GetString(1);
        if(hasher.VerifyHashedPassword(email,passwordHash,request.Password)==PasswordVerificationResult.Failed)return Results.Unauthorized();
    }
    var secret=TotpService.CreateSecret();byte[] protectedSecret;
    try{protectedSecret=TotpService.Protect(secret,cfg["Security:TotpEncryptionKey"]);}
    catch(InvalidOperationException){CryptographicOperations.ZeroMemory(secret);return Results.Json(new{message="Серверная защита MFA не настроена."},statusCode:503);}
    try
    {
        string email;
        await using(var find=db.CreateCommand("SELECT email FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL")){Add(find,account.Value);email=(string?)await find.ExecuteScalarAsync(ct)??"";}
        if(email.Length==0)return Results.Unauthorized();
        await using var save=db.CreateCommand("INSERT INTO astatradon.account_mfa(account,pending_secret,pending_expires) VALUES($1,$2,now()+interval '10 minutes') ON CONFLICT(account) DO UPDATE SET pending_secret=EXCLUDED.pending_secret,pending_expires=EXCLUDED.pending_expires WHERE astatradon.account_mfa.enabled_at IS NULL RETURNING account");
        Add(save,account.Value,protectedSecret);
        if(await save.ExecuteScalarAsync(ct) is null)return Results.Conflict(new{message="Сначала отключите текущую двухфакторную аутентификацию."});
        var encoded=TotpService.ToBase32(secret);var uri="otpauth://totp/AstatRadon:"+Uri.EscapeDataString(email)+"?secret="+encoded+"&issuer=AstatRadon&algorithm=SHA1&digits=6&period=30";
        return Results.Ok(new{secret=encoded,otpauthUri=uri,expiresInSeconds=600});
    }
    finally{CryptographicOperations.ZeroMemory(secret);CryptographicOperations.ZeroMemory(protectedSecret);}
});
app.MapPost("/account/mfa/confirm",async(HttpContext ctx,MfaCodeRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
    byte[]? protectedSecret=null;
    await using(var find=new NpgsqlCommand("SELECT pending_secret FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NULL AND pending_expires>now() FOR UPDATE",connection,tx))
    {Add(find,account.Value);var value=await find.ExecuteScalarAsync(ct);if(value is byte[] bytes)protectedSecret=bytes;}
    if(protectedSecret is null)return Results.BadRequest(new{message="Сначала начните привязку authenticator приложения заново."});
    byte[] secret;
    try{secret=TotpService.Unprotect(protectedSecret,cfg["Security:TotpEncryptionKey"]);}
    catch(Exception ex) when(ex is InvalidOperationException or CryptographicException){return Results.StatusCode(503);}
    try
    {
        var step=TotpService.FindMatchingStep(secret,request.Code,DateTimeOffset.UtcNow);
        if(step is null)return Results.BadRequest(new{message="Код не совпал. Проверьте время на устройстве и попробуйте снова."});
        var recoveryCodes=Enumerable.Range(0,10).Select(_=>TotpService.CreateRecoveryCode()).ToArray();
        await using(var update=new NpgsqlCommand("UPDATE astatradon.account_mfa SET secret=pending_secret,pending_secret=NULL,pending_expires=NULL,enabled_at=now(),last_totp_step=$1 WHERE account=$2 AND enabled_at IS NULL",connection,tx))
        {Add(update,step.Value,account.Value);if(await update.ExecuteNonQueryAsync(ct)!=1)return Results.Conflict();}
        await using(var clear=new NpgsqlCommand("DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1",connection,tx)){Add(clear,account.Value);await clear.ExecuteNonQueryAsync(ct);}
        foreach(var code in recoveryCodes)
        {await using var insert=new NpgsqlCommand("INSERT INTO astatradon.mfa_recovery_codes(account,code_hash) VALUES($1,$2)",connection,tx);Add(insert,account.Value,Digest(code));await insert.ExecuteNonQueryAsync(ct);}
        await tx.CommitAsync(ct);
        return Results.Ok(new{enabled=true,recoveryCodes});
    }
    finally{CryptographicOperations.ZeroMemory(secret);CryptographicOperations.ZeroMemory(protectedSecret);}
});
app.MapPost("/account/mfa/disable",async(HttpContext ctx,MfaDisableRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    if(string.IsNullOrWhiteSpace(request.Password)||string.IsNullOrWhiteSpace(request.Code))return Results.BadRequest();
    var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    string email,passwordHash;byte[]? protectedSecret;
    await using(var find=db.CreateCommand("SELECT a.email,a.password_hash,m.secret FROM astatradon.accounts a JOIN astatradon.account_mfa m ON m.account=a.id AND m.enabled_at IS NOT NULL WHERE a.id=$1"))
    {Add(find,account.Value);await using var reader=await find.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.NotFound();email=reader.GetString(0);passwordHash=reader.GetString(1);protectedSecret=reader.IsDBNull(2)?null:(byte[])reader[2];}
    if(hasher.VerifyHashedPassword(email,passwordHash,request.Password)==PasswordVerificationResult.Failed)return Results.Unauthorized();
    if(protectedSecret is null)return Results.NotFound();
    byte[] secret;try{secret=TotpService.Unprotect(protectedSecret,cfg["Security:TotpEncryptionKey"]);}catch(Exception ex) when(ex is InvalidOperationException or CryptographicException){return Results.StatusCode(503);}
    try
    {
        var step=TotpService.FindMatchingStep(secret,request.Code,DateTimeOffset.UtcNow);
        await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
        if(step is long matched)
        {await using var consume=new NpgsqlCommand("UPDATE astatradon.account_mfa SET last_totp_step=$1 WHERE account=$2 AND (last_totp_step IS NULL OR last_totp_step<$1)",connection,tx);Add(consume,matched,account.Value);if(await consume.ExecuteNonQueryAsync(ct)!=1)return Results.Unauthorized();}
        else
        {var recovery=NormalizeRecoveryCode(request.Code);if(recovery is null)return Results.Unauthorized();await using var consume=new NpgsqlCommand("DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1 AND code_hash=$2",connection,tx);Add(consume,account.Value,Digest(recovery));if(await consume.ExecuteNonQueryAsync(ct)!=1)return Results.Unauthorized();}
        await using(var delete=new NpgsqlCommand("DELETE FROM astatradon.account_mfa WHERE account=$1",connection,tx)){Add(delete,account.Value);await delete.ExecuteNonQueryAsync(ct);}
        await using(var sessions=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE account=$1",connection,tx)){Add(sessions,account.Value);await sessions.ExecuteNonQueryAsync(ct);}
        await tx.CommitAsync(ct);return Results.NoContent();
    }
    finally{CryptographicOperations.ZeroMemory(secret);CryptographicOperations.ZeroMemory(protectedSecret);}
});
app.MapGet("/account/sessions",async(HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var auth=ctx.Request.Headers.Authorization.ToString();
    if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    var currentAccess=Digest(auth[7..]);
    await using var cmd=db.CreateCommand("""
        WITH actor AS (
            SELECT a.id FROM astatradon.accounts a
            JOIN astatradon.sessions current ON current.account=a.id
            WHERE current.access=$1 AND current.expires>now() AND a.confirmed AND a.deleted_at IS NULL
              AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        )
        SELECT s.family,s.refresh_until,(s.access=$1),s.device_name,host(s.last_ip),s.created_at
        FROM astatradon.sessions s JOIN actor ON actor.id=s.account
        WHERE s.refresh_until>now() ORDER BY s.created_at DESC
        """);
    Add(cmd,currentAccess);
    await using var reader=await cmd.ExecuteReaderAsync(ct);
    var sessions=new List<SessionInfo>();
    while(await reader.ReadAsync(ct))sessions.Add(new SessionInfo(reader.GetGuid(0),reader.GetDateTime(1),reader.GetBoolean(2),reader.GetString(3),reader.IsDBNull(4)?null:reader.GetString(4),reader.GetDateTime(5)));
    if(sessions.Count==0)return Results.Unauthorized();
    return Results.Ok(sessions);
});
app.MapGet("/account/security/login-history",async(HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var auth=ctx.Request.Headers.Authorization.ToString();
    if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    Guid? accountId=null;
    await using(var actor=db.CreateCommand("SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))"))
    {Add(actor,Digest(auth[7..]));var value=await actor.ExecuteScalarAsync(ct);if(value is Guid id)accountId=id;}
    if(accountId is null)return Results.Unauthorized();
    int unreadCount;
    await using(var unread=db.CreateCommand("SELECT count(*) FROM astatradon.account_login_history WHERE account=$1 AND read_at IS NULL")){Add(unread,accountId.Value);unreadCount=Convert.ToInt32(await unread.ExecuteScalarAsync(ct),System.Globalization.CultureInfo.InvariantCulture);}
    await using var cmd=db.CreateCommand("SELECT id,session_family,login_type,device_name,operating_system,app_version,host(ip_address),created_at,read_at FROM astatradon.account_login_history WHERE account=$1 ORDER BY created_at DESC,id DESC LIMIT 50");
    Add(cmd,accountId.Value);await using var reader=await cmd.ExecuteReaderAsync(ct);var items=new List<object>();
    while(await reader.ReadAsync(ct))items.Add(new{id=reader.GetInt64(0),sessionFamily=reader.GetGuid(1),loginType=reader.GetString(2),deviceName=reader.GetString(3),operatingSystem=reader.GetString(4),appVersion=reader.GetString(5),ipAddress=reader.IsDBNull(6)?null:reader.GetString(6),createdAt=reader.GetDateTime(7),readAt=reader.IsDBNull(8)?(DateTime?)null:reader.GetDateTime(8)});
    return Results.Ok(new{unreadCount,items});
});
app.MapPut("/account/security/login-history/{id:long}/read",async(HttpContext ctx,long id,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var auth=ctx.Request.Headers.Authorization.ToString();
    if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    await using var cmd=db.CreateCommand("WITH actor AS (SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))) UPDATE astatradon.account_login_history h SET read_at=COALESCE(h.read_at,now()) FROM actor WHERE h.id=$2 AND h.account=actor.id");
    Add(cmd,Digest(auth[7..]),id);return await cmd.ExecuteNonQueryAsync(ct)>0?Results.NoContent():Results.NotFound();
});
app.MapPost("/account/revoke-session",async(HttpContext ctx,RevokeSessionRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var auth=ctx.Request.Headers.Authorization.ToString();
    if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    if(request.Family==Guid.Empty)return Results.BadRequest();
    await using var cmd=db.CreateCommand("""
        WITH actor AS (
            SELECT a.id FROM astatradon.accounts a
            JOIN astatradon.sessions current ON current.account=a.id
            WHERE current.access=$1 AND current.expires>now() AND a.confirmed AND a.deleted_at IS NULL
              AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        )
        DELETE FROM astatradon.sessions target USING actor
        WHERE target.account=actor.id AND target.family=$2
        """);
    Add(cmd,Digest(auth[7..]),request.Family);
    if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.Unauthorized();
    return Results.NoContent();
});
app.MapPost("/account/device-trust/challenges/enroll",async(HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    var id=Guid.NewGuid();var challenge=RandomNumberGenerator.GetBytes(32);
    await using var cmd=db.CreateCommand("INSERT INTO astatradon.device_trust_challenges(id,account,challenge,purpose,expires_at) VALUES($1,$2,$3,'enroll',now()+interval '3 minutes')");
    Add(cmd,id,account.Value,challenge);await cmd.ExecuteNonQueryAsync(ct);
    return Results.Ok(new { challengeId=id, challenge=WebEncoders.Base64UrlEncode(challenge), expiresInSeconds=180 });
});
app.MapPost("/account/device-trust/enroll",async(HttpContext ctx,DeviceTrustEnrollRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    if(string.IsNullOrWhiteSpace(request.Password)||request.Password.Length>256||request.TotpCode?.Length>64||request.ChallengeId==Guid.Empty||string.IsNullOrWhiteSpace(request.PublicKeySpki)||request.PublicKeySpki.Length>4096||string.IsNullOrWhiteSpace(request.Signature)||request.Signature.Length>1024||request.SidPseudonym is {Length: not 43}||!Guid.TryParseExact(request.InstallationId,"N",out _))return Results.BadRequest();
    string email,passwordHash;
    await using(var find=db.CreateCommand("SELECT email,password_hash FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL")){Add(find,account.Value);await using var reader=await find.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.Unauthorized();email=reader.GetString(0);passwordHash=reader.GetString(1);}
    if(hasher.VerifyHashedPassword(email,passwordHash,request.Password)==PasswordVerificationResult.Failed)return Results.Unauthorized();
    byte[] key,signature,challenge;try{key=Convert.FromBase64String(request.PublicKeySpki!);signature=Convert.FromBase64String(request.Signature!);}catch(FormatException){return Results.BadRequest();}
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var read=new NpgsqlCommand("SELECT challenge FROM astatradon.device_trust_challenges WHERE id=$1 AND account=$2 AND purpose='enroll' AND expires_at>now() AND consumed_at IS NULL FOR UPDATE",connection,transaction)){Add(read,request.ChallengeId,account.Value);var value=await read.ExecuteScalarAsync(ct);if(value is not byte[] bytes){await transaction.RollbackAsync(ct);return Results.Unauthorized();}challenge=bytes;}
    if(!DeviceTrustSignatureVerifier.VerifyP256(key,challenge,signature)){await transaction.RollbackAsync(ct);return Results.Unauthorized();}
    byte[]? protectedTotp;
    await using(var mfa=new NpgsqlCommand("SELECT secret FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NOT NULL",connection,transaction)){Add(mfa,account.Value);protectedTotp=(byte[]?)await mfa.ExecuteScalarAsync(ct);}
    if(protectedTotp is not null)
    {
        if(string.IsNullOrWhiteSpace(request.TotpCode)){await transaction.RollbackAsync(ct);return Results.Json(new{code="totp_required",message="Введите код двухфакторной аутентификации или резервный код."},statusCode:StatusCodes.Status401Unauthorized);}
        byte[] secret;
        try{secret=TotpService.Unprotect(protectedTotp,cfg["Security:TotpEncryptionKey"]);}
        catch(Exception ex) when(ex is InvalidOperationException or CryptographicException){await transaction.RollbackAsync(ct);return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);}
        try
        {
            var matchedStep=TotpService.FindMatchingStep(secret,request.TotpCode,DateTimeOffset.UtcNow);
            if(matchedStep is long step)
            {
                await using var consume=new NpgsqlCommand("UPDATE astatradon.account_mfa SET last_totp_step=$1 WHERE account=$2 AND enabled_at IS NOT NULL AND (last_totp_step IS NULL OR last_totp_step<$1)",connection,transaction);
                Add(consume,step,account.Value);
                if(await consume.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.Unauthorized();}
            }
            else
            {
                var recovery=NormalizeRecoveryCode(request.TotpCode);
                if(recovery is null){await transaction.RollbackAsync(ct);return Results.Unauthorized();}
                await using var consume=new NpgsqlCommand("DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1 AND code_hash=$2",connection,transaction);
                Add(consume,account.Value,Digest(recovery));
                if(await consume.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.Unauthorized();}
            }
        }
        finally{CryptographicOperations.ZeroMemory(secret);}
    }
    var deviceId=Guid.NewGuid();var trustToken=Token();var name=CleanDeviceLabel(request.Name,80);var os=CleanDeviceLabel(request.OperatingSystem,64);var version=CleanDeviceLabel(request.AppVersion,32);
    await using(var save=new NpgsqlCommand("INSERT INTO astatradon.trusted_devices(id,account,name,os,app_version,public_key,expires_at,last_ip,trust_token_hash,installation_id_hash,strict_ip,bound_ip,sid_pseudonym_hash) VALUES($1,$2,$3,$4,$5,$6,now()+interval '90 days',$7::inet,$8,$9,$10,$7::inet,$11)",connection,transaction)){Add(save,deviceId,account.Value,name,os,version,key,(object?)ctx.Connection.RemoteIpAddress??DBNull.Value,Digest(trustToken),Digest(request.InstallationId!),request.StrictIp,request.SidPseudonym is null?(object)DBNull.Value:Digest(request.SidPseudonym));await save.ExecuteNonQueryAsync(ct);}
    await using(var consume=new NpgsqlCommand("UPDATE astatradon.device_trust_challenges SET consumed_at=now() WHERE id=$1 AND consumed_at IS NULL",connection,transaction)){Add(consume,request.ChallengeId);await consume.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);return Results.Created("/account/device-trust",new{deviceId,trustToken,expiresInDays=90,strictIp=request.StrictIp});
});
app.MapGet("/account/device-trust",async(HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    await using var cmd=db.CreateCommand("SELECT id,name,os,app_version,created_at,last_used_at,last_ip::text,bound_ip::text,strict_ip,expires_at,revoked_at FROM astatradon.trusted_devices WHERE account=$1 ORDER BY created_at DESC");Add(cmd,account.Value);
    await using var reader=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await reader.ReadAsync(ct))rows.Add(new{deviceId=reader.GetGuid(0),name=reader.GetString(1),operatingSystem=reader.GetString(2),appVersion=reader.GetString(3),createdAt=reader.GetDateTime(4),lastUsedAt=reader.IsDBNull(5)?(DateTime?)null:reader.GetDateTime(5),lastIp=reader.IsDBNull(6)?null:reader.GetString(6),boundIp=reader.IsDBNull(7)?null:reader.GetString(7),strictIp=reader.GetBoolean(8),expiresAt=reader.GetDateTime(9),revoked= !reader.IsDBNull(10)});return Results.Ok(rows);
});
app.MapPost("/account/device-trust/revoke",async(HttpContext ctx,DeviceTrustRevokeRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();if(request.DeviceId==Guid.Empty)return Results.BadRequest();
    if(string.IsNullOrWhiteSpace(request.Password)||request.Password.Length>256)return Results.BadRequest();
    await using(var verify=db.CreateCommand("SELECT email,password_hash FROM astatradon.accounts WHERE id=$1")){Add(verify,account.Value);await using var reader=await verify.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct)||hasher.VerifyHashedPassword(reader.GetString(0),reader.GetString(1),request.Password)==PasswordVerificationResult.Failed)return Results.Unauthorized();}
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var cmd=new NpgsqlCommand("UPDATE astatradon.trusted_devices SET revoked_at=COALESCE(revoked_at,now()),trust_token_hash=NULL WHERE id=$1 AND account=$2",connection,transaction)){Add(cmd,request.DeviceId,account.Value);if(await cmd.ExecuteNonQueryAsync(ct)==0){await transaction.RollbackAsync(ct);return Results.NotFound();}}
    await using(var sessions=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE device_hash=$1",connection,transaction)){Add(sessions,Digest(request.DeviceId.ToString("N")));await sessions.ExecuteNonQueryAsync(ct);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$1,'trusted_device_revoked','Account owner revoked a trusted device after password re-authentication')",connection,transaction)){Add(audit,account.Value);await audit.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);return Results.NoContent();
});
app.MapPost("/account/device-trust/revoke-all",async(HttpContext ctx,DeviceTrustRevokeAllRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var account=await SignedInAccountId(db,ctx,ct);if(account is null)return Results.Unauthorized();
    if(string.IsNullOrWhiteSpace(request.Password)||request.Password.Length>256)return Results.BadRequest();
    await using(var verify=db.CreateCommand("SELECT email,password_hash FROM astatradon.accounts WHERE id=$1")){Add(verify,account.Value);await using var reader=await verify.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct)||hasher.VerifyHashedPassword(reader.GetString(0),reader.GetString(1),request.Password)==PasswordVerificationResult.Failed)return Results.Unauthorized();}
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var devices=new NpgsqlCommand("UPDATE astatradon.trusted_devices SET revoked_at=COALESCE(revoked_at,now()),trust_token_hash=NULL WHERE account=$1 AND revoked_at IS NULL RETURNING id",connection,transaction)){
        Add(devices,account.Value);var revokedIds=new List<Guid>();await using var reader=await devices.ExecuteReaderAsync(ct);while(await reader.ReadAsync(ct))revokedIds.Add(reader.GetGuid(0));await reader.DisposeAsync();
        foreach(var deviceId in revokedIds){await using var sessions=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE device_hash=$1",connection,transaction);Add(sessions,Digest(deviceId.ToString("N")));await sessions.ExecuteNonQueryAsync(ct);}
        if(revokedIds.Count>0){await using var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$1,'trusted_devices_revoked_all','Account owner revoked all trusted devices after password re-authentication')",connection,transaction);Add(audit,account.Value);await audit.ExecuteNonQueryAsync(ct);}
    }
    await transaction.CommitAsync(ct);return Results.NoContent();
});
app.MapPost("/auth/device/challenge",async(HttpContext ctx,DeviceTrustChallengeRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    if(request.DeviceId==Guid.Empty||request.TrustToken?.Length!=43)return Results.Unauthorized();
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    Guid? account=null;byte[]? currentHash=null;byte[]? sidHash=null;byte[]? installHash=null;bool revoked=true,strict=false;string? boundIp=null;
    await using(var find=new NpgsqlCommand("SELECT account,trust_token_hash,revoked_at IS NOT NULL OR expires_at<=now(),strict_ip,host(bound_ip),sid_pseudonym_hash,installation_id_hash FROM astatradon.trusted_devices WHERE id=$1 FOR UPDATE",connection,transaction)){
        Add(find,request.DeviceId);await using var reader=await find.ExecuteReaderAsync(ct);if(await reader.ReadAsync(ct)){account=reader.GetGuid(0);currentHash=reader.IsDBNull(1)?null:(byte[])reader[1];revoked=reader.GetBoolean(2);strict=reader.GetBoolean(3);boundIp=reader.IsDBNull(4)?null:reader.GetString(4);sidHash=reader.IsDBNull(5)?null:(byte[])reader[5];installHash=reader.IsDBNull(6)?null:(byte[])reader[6];}}
    var providedHash=Digest(request.TrustToken);
    if(account is null){await transaction.RollbackAsync(ct);return Results.Unauthorized();}
    if(currentHash is null||!CryptographicOperations.FixedTimeEquals(currentHash,providedHash)||revoked){
        await using var replay=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.device_trust_token_history WHERE token_hash=$1 AND device=$2)",connection,transaction);Add(replay,providedHash,request.DeviceId);
        if((bool)(await replay.ExecuteScalarAsync(ct)??false)){
            await using(var invalidate=new NpgsqlCommand("UPDATE astatradon.trusted_devices SET revoked_at=COALESCE(revoked_at,now()),trust_token_hash=NULL WHERE id=$1",connection,transaction)){Add(invalidate,request.DeviceId);await invalidate.ExecuteNonQueryAsync(ct);}
            await using(var sessions=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE device_hash=$1",connection,transaction)){Add(sessions,Digest(request.DeviceId.ToString("N")));await sessions.ExecuteNonQueryAsync(ct);}
            await transaction.CommitAsync(ct);
        }else await transaction.RollbackAsync(ct);
        return Results.Unauthorized();
    }
    var remoteIp=ctx.Connection.RemoteIpAddress?.ToString();
    if(strict&&!TrustedDeviceIp.SameIp(boundIp,remoteIp)){await transaction.RollbackAsync(ct);return Results.Json(new{code="trusted_ip_changed",message="Требуется обычный вход: адрес сети изменился."},statusCode:401);}
    if(installHash is null||!Guid.TryParseExact(request.InstallationId,"N",out _)||!CryptographicOperations.FixedTimeEquals(installHash,Digest(request.InstallationId!))){await transaction.RollbackAsync(ct);return Results.Json(new{code="installation_changed",message="Установка изменилась. Выполните обычный вход."},statusCode:401);}
    if(sidHash is not null&&(request.SidPseudonym?.Length!=43||!CryptographicOperations.FixedTimeEquals(sidHash,Digest(request.SidPseudonym)))){await transaction.RollbackAsync(ct);return Results.Json(new{code="device_context_changed",message="Системный профиль изменился. Выполните обычный вход."},statusCode:401);}
    var challengeId=Guid.NewGuid();var nonce=RandomNumberGenerator.GetBytes(32);
    await using(var save=new NpgsqlCommand("INSERT INTO astatradon.device_trust_challenges(id,account,challenge,purpose,device,expires_at) VALUES($1,$2,$3,'login',$4,now()+interval '2 minutes')",connection,transaction)){Add(save,challengeId,account.Value,nonce,request.DeviceId);await save.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);return Results.Ok(new{challengeId,challenge=WebEncoders.Base64UrlEncode(nonce),expiresInSeconds=120});
});
app.MapPost("/auth/device/login",async(HttpContext ctx,DeviceTrustLoginRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    if(request.DeviceId==Guid.Empty||request.TrustToken?.Length!=43||string.IsNullOrWhiteSpace(request.Signature)||request.Signature.Length>1024)return Results.Unauthorized();
    byte[] signature;try{signature=Convert.FromBase64String(request.Signature!);}catch(FormatException){return Results.BadRequest();}
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    Guid? account=null;byte[]? currentHash=null;byte[]? publicKey=null;byte[]? sidHash=null;byte[]? installHash=null;bool revoked=true,strict=false;string? boundIp=null;string email="",role="Member",deviceName="Unknown device",operatingSystem="Unknown OS",appVersion="Unknown version";
    await using(var find=new NpgsqlCommand("SELECT d.account,d.trust_token_hash,d.public_key,d.revoked_at IS NOT NULL OR d.expires_at<=now(),d.strict_ip,host(d.bound_ip),a.email,a.role,d.sid_pseudonym_hash,d.installation_id_hash,d.name,d.os,d.app_version FROM astatradon.trusted_devices d JOIN astatradon.accounts a ON a.id=d.account WHERE d.id=$1 AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now())) FOR UPDATE OF d",connection,transaction)){
        Add(find,request.DeviceId);await using var reader=await find.ExecuteReaderAsync(ct);if(await reader.ReadAsync(ct)){account=reader.GetGuid(0);currentHash=reader.IsDBNull(1)?null:(byte[])reader[1];publicKey=(byte[])reader[2];revoked=reader.GetBoolean(3);strict=reader.GetBoolean(4);boundIp=reader.IsDBNull(5)?null:reader.GetString(5);email=reader.GetString(6);role=reader.GetString(7);sidHash=reader.IsDBNull(8)?null:(byte[])reader[8];installHash=reader.IsDBNull(9)?null:(byte[])reader[9];deviceName=reader.GetString(10);operatingSystem=reader.GetString(11);appVersion=reader.GetString(12);}}
    if(account is null){await transaction.RollbackAsync(ct);return Results.Unauthorized();}
    var tokenHash=Digest(request.TrustToken);
    if(currentHash is null||!CryptographicOperations.FixedTimeEquals(currentHash,tokenHash)||revoked){
        await using var replay=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.device_trust_token_history WHERE token_hash=$1 AND device=$2)",connection,transaction);Add(replay,tokenHash,request.DeviceId);
        if((bool)(await replay.ExecuteScalarAsync(ct)??false)){
            await using(var invalidate=new NpgsqlCommand("UPDATE astatradon.trusted_devices SET revoked_at=COALESCE(revoked_at,now()),trust_token_hash=NULL WHERE id=$1",connection,transaction)){Add(invalidate,request.DeviceId);await invalidate.ExecuteNonQueryAsync(ct);}
            await using(var sessions=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE device_hash=$1",connection,transaction)){Add(sessions,Digest(request.DeviceId.ToString("N")));await sessions.ExecuteNonQueryAsync(ct);}
            await transaction.CommitAsync(ct);
        }else await transaction.RollbackAsync(ct);
        return Results.Unauthorized();
    }
    var remoteIp=ctx.Connection.RemoteIpAddress?.ToString();if(strict&&!TrustedDeviceIp.SameIp(boundIp,remoteIp)){await transaction.RollbackAsync(ct);return Results.Json(new{code="trusted_ip_changed",message="Требуется обычный вход: адрес сети изменился."},statusCode:401);}
    if(installHash is null||!Guid.TryParseExact(request.InstallationId,"N",out _)||!CryptographicOperations.FixedTimeEquals(installHash,Digest(request.InstallationId!))){await transaction.RollbackAsync(ct);return Results.Json(new{code="installation_changed",message="Установка изменилась. Выполните обычный вход."},statusCode:401);}
    if(sidHash is not null&&(request.SidPseudonym?.Length!=43||!CryptographicOperations.FixedTimeEquals(sidHash,Digest(request.SidPseudonym)))){await transaction.RollbackAsync(ct);return Results.Json(new{code="device_context_changed",message="Системный профиль изменился. Выполните обычный вход."},statusCode:401);}
    byte[] nonce;await using(var read=new NpgsqlCommand("SELECT challenge FROM astatradon.device_trust_challenges WHERE id=$1 AND account=$2 AND device=$3 AND purpose='login' AND expires_at>now() AND consumed_at IS NULL FOR UPDATE",connection,transaction)){Add(read,request.ChallengeId,account.Value,request.DeviceId);var value=await read.ExecuteScalarAsync(ct);if(value is not byte[] bytes){await transaction.RollbackAsync(ct);return Results.Unauthorized();}nonce=bytes;}
    var signedPayload=Encoding.UTF8.GetBytes(request.ChallengeId.ToString("N")+":"+WebEncoders.Base64UrlEncode(nonce));
    if(!DeviceTrustSignatureVerifier.VerifyP256(publicKey!,signedPayload,signature)){await transaction.RollbackAsync(ct);return Results.Unauthorized();}
    // Trusted key possession satisfies the device factor; accounts with TOTP still need a fresh TOTP proof.
    byte[]? protectedTotp=null;await using(var mfa=new NpgsqlCommand("SELECT secret FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NOT NULL",connection,transaction)){Add(mfa,account.Value);var value=await mfa.ExecuteScalarAsync(ct);if(value is byte[] bytes)protectedTotp=bytes;}
    if(protectedTotp is not null){
        if(string.IsNullOrWhiteSpace(request.TotpCode)){await transaction.RollbackAsync(ct);return Results.Json(new{code="totp_required",message="Введите код двухфакторной аутентификации."},statusCode:401);}
        byte[] secret;try{secret=TotpService.Unprotect(protectedTotp,cfg["Security:TotpEncryptionKey"]);}catch(Exception ex) when(ex is InvalidOperationException or CryptographicException){await transaction.RollbackAsync(ct);return Results.StatusCode(503);}
        try{var step=TotpService.FindMatchingStep(secret,request.TotpCode,DateTimeOffset.UtcNow);if(step is long validStep){await using var consume=new NpgsqlCommand("UPDATE astatradon.account_mfa SET last_totp_step=$1 WHERE account=$2 AND (last_totp_step IS NULL OR last_totp_step<$1)",connection,transaction);Add(consume,validStep,account.Value);if(await consume.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.Unauthorized();}}else{var recovery=NormalizeRecoveryCode(request.TotpCode);if(recovery is null){await transaction.RollbackAsync(ct);return Results.Unauthorized();}await using var consumeRecovery=new NpgsqlCommand("DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1 AND code_hash=$2",connection,transaction);Add(consumeRecovery,account.Value,Digest(recovery));if(await consumeRecovery.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.Unauthorized();}}}
        finally{CryptographicOperations.ZeroMemory(secret);}
    }
    var rotatedTrustToken=Token();var session=new SessionResponse(Token(),Token(),DateTimeOffset.UtcNow.AddMinutes(15));var family=Guid.NewGuid();
    await using(var consumeChallenge=new NpgsqlCommand("UPDATE astatradon.device_trust_challenges SET consumed_at=now() WHERE id=$1 AND consumed_at IS NULL",connection,transaction)){Add(consumeChallenge,request.ChallengeId);if(await consumeChallenge.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.Unauthorized();}}
    await using(var history=new NpgsqlCommand("INSERT INTO astatradon.device_trust_token_history(token_hash,device) VALUES($1,$2)",connection,transaction)){Add(history,currentHash!,request.DeviceId);await history.ExecuteNonQueryAsync(ct);}
    await using(var rotate=new NpgsqlCommand("UPDATE astatradon.trusted_devices SET trust_token_hash=$1,last_used_at=now(),last_ip=$2::inet,expires_at=now()+interval '90 days' WHERE id=$3 AND trust_token_hash=$4",connection,transaction)){Add(rotate,Digest(rotatedTrustToken),(object?)ctx.Connection.RemoteIpAddress??DBNull.Value,request.DeviceId,currentHash!);if(await rotate.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.Unauthorized();}}
    await using(var save=new NpgsqlCommand("INSERT INTO astatradon.sessions(access,refresh,account,expires,refresh_until,family,device_hash,device_name,last_ip) VALUES($1,$2,$3,$4,now()+interval '30 days',$5,$6,$7,$8::inet)",connection,transaction)){Add(save,Digest(session.AccessToken),Digest(session.RefreshToken),account.Value,session.ExpiresAt,family,Digest(request.DeviceId.ToString("N")),"Trusted device",(object?)ctx.Connection.RemoteIpAddress??DBNull.Value);await save.ExecuteNonQueryAsync(ct);}
    await using(var refreshHistory=new NpgsqlCommand("INSERT INTO astatradon.session_refresh_history(token_hash,family) VALUES($1,$2)",connection,transaction)){Add(refreshHistory,Digest(session.RefreshToken),family);await refreshHistory.ExecuteNonQueryAsync(ct);}
    await using(var loginEvent=new NpgsqlCommand("INSERT INTO astatradon.account_login_history(account,session_family,login_type,device_name,operating_system,app_version,ip_address) VALUES($1,$2,'trusted_device',$3,$4,$5,$6::inet)",connection,transaction)){Add(loginEvent,account.Value,family,deviceName,operatingSystem,appVersion,(object?)ctx.Connection.RemoteIpAddress??DBNull.Value);await loginEvent.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);return Results.Ok(new{session.AccessToken,session.RefreshToken,session.ExpiresAt,trustToken=rotatedTrustToken,account=new{email,role},deviceId=request.DeviceId});
});
app.MapPost("/account/delete", async (HttpContext ctx, DeleteAccountRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    if (string.IsNullOrEmpty(request.Password) || request.Password.Length > 256 ||
        string.IsNullOrEmpty(request.Confirmation) || request.Confirmation.Length > 32)
        return Results.BadRequest();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    // The platform owner must transfer ownership through the administrative process.
    if (actor.Value.Id == ownerAccountId || actor.Value.Role == "Owner") return Results.StatusCode(403);
    if (!string.Equals(actor.Value.Name, request.Confirmation, StringComparison.Ordinal)) return Results.BadRequest();
    var verification = await AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id,
        request.Password, request.TotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(verification) is IResult failure) return failure;
    var id = actor.Value.Id;
    foreach (var statement in new[]
    {
        "DELETE FROM astatradon.session_refresh_history WHERE family IN (SELECT family FROM astatradon.sessions WHERE account=$1)",
        "DELETE FROM astatradon.sessions WHERE account=$1",
        "DELETE FROM astatradon.account_mfa WHERE account=$1",
        "DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1",
        "DELETE FROM astatradon.trusted_devices WHERE account=$1",
        "DELETE FROM astatradon.device_trust_challenges WHERE account=$1",
        "DELETE FROM astatradon.password_resets WHERE account=$1",
        "DELETE FROM astatradon.account_login_history WHERE account=$1",
        "DELETE FROM astatradon.profiles WHERE account=$1"
    })
    {
        await using var cleanup = new NpgsqlCommand(statement, connection, transaction);
        Add(cleanup, id);
        await cleanup.ExecuteNonQueryAsync(ct);
    }
    var name = "deleted-" + id.ToString("N");
    var email = $"deleted+{id:N}@invalid.astatradon.local";
    await using (var update = new NpgsqlCommand("""
        UPDATE astatradon.accounts SET name=$1,email=$2,password_hash=$3,confirmed=false,
          confirmation=NULL,code_hash=NULL,valid_until=NULL,sent_at=NULL,deleted_at=now()
        WHERE id=$4 AND deleted_at IS NULL
        """, connection, transaction))
    {
        Add(update, name, email, hasher.HashPassword(email, Token()), id);
        if (await update.ExecuteNonQueryAsync(ct) != 1) return Results.Conflict();
    }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});
app.MapPost("/account/revoke-all",async(HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var auth=ctx.Request.Headers.Authorization.ToString();
    if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    await using var cmd=db.CreateCommand("""
        WITH actor AS (
            SELECT a.id FROM astatradon.accounts a
            JOIN astatradon.sessions current ON current.account=a.id
            WHERE current.access=$1 AND current.expires>now() AND a.confirmed AND a.deleted_at IS NULL
              AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        )
        DELETE FROM astatradon.sessions target USING actor WHERE target.account=actor.id
        """);
    Add(cmd,Digest(auth[7..]));
    if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.Unauthorized();
    return Results.NoContent();
});
app.MapGet("/account/profile", async (HttpContext ctx,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var auth=ctx.Request.Headers.Authorization.ToString();
    if (!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase) || auth.Length!=50) return Results.Unauthorized();
    await using var cmd=db.CreateCommand("SELECT a.id,a.name,a.email,a.created_at,a.role,a.public_id,a.professional_status FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS (SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))");
    Add(cmd,Digest(auth[7..]));
    await using var reader=await cmd.ExecuteReaderAsync(ct);
    if (!await reader.ReadAsync(ct)) return Results.Unauthorized();
    var accountId = reader.GetGuid(0);
    var role = reader.GetString(4);
    var isOwner = role == "Owner" && ownerAccountId == accountId;
    var accountName = reader.GetString(1);
    var email = reader.GetString(2);
    var createdAt = reader.GetDateTime(3);
    var publicId = reader.GetInt64(5);
    var professionalStatus = reader.GetString(6);
    await reader.DisposeAsync();
    var capabilities = new AccountCapabilities(
        CanModerateCommunity: await RolePermissions.HasAsync(db, role, PlatformPermission.ModerateCommunity, isOwner, ct),
        CanManageUsers: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageUsers, isOwner, ct),
        CanManageRoles: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageRoles, isOwner, ct),
        CanViewAuditLogs: await RolePermissions.HasAsync(db, role, PlatformPermission.ViewAuditLogs, isOwner, ct),
        CanManagePlatform: await RolePermissions.HasAsync(db, role, PlatformPermission.ManagePlatform, isOwner, ct),
        CanPublishNews: await RolePermissions.HasAsync(db, role, PlatformPermission.PublishNews, isOwner, ct),
        CanManageSupport: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageSupport, isOwner, ct),
        CanManageProfessionalStatuses: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageProfessionalStatuses, isOwner, ct),
        IsOwner: isOwner,
        CanManageAcademy: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageAcademy, isOwner, ct),
        CanManageAccounts: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageAccounts, isOwner, ct),
        CanManageCommunitySettings: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageCommunitySettings, isOwner, ct),
        CanManageSecurity: await RolePermissions.HasAsync(db, role, PlatformPermission.ManageSecurity, isOwner, ct));
    return Results.Ok(new ProfileResponse(accountId.ToString(),accountName,email,true,"BASIC",createdAt,[role],AstatId:publicId,Capabilities:capabilities,ProfessionalStatus:professionalStatus));
});
app.MapGet("/account/admin/role-catalog", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageRoles, ownerAccountId == actor.Value.Id, ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command = db.CreateCommand("SELECT role_key,title,description,color,icon,priority,permissions,is_system,assignable FROM astatradon.platform_roles ORDER BY priority DESC,role_key");
    await using var reader = await command.ExecuteReaderAsync(ct);
    var roles = new List<object>();
    while (await reader.ReadAsync(ct)) {
        var roleKey = reader.GetString(0);
        var permissions = reader.GetFieldValue<string[]>(6);
        if (roleKey != "Owner") permissions = permissions.Where(permission => permission is not (nameof(PlatformPermission.ManagePlatform) or nameof(PlatformPermission.PublishNews))).ToArray();
        roles.Add(new {
            key = roleKey, title = reader.GetString(1), description = reader.GetString(2),
            color = reader.GetString(3), icon = reader.GetString(4), priority = reader.GetInt32(5),
            permissions, isSystem = reader.GetBoolean(7), assignable = reader.GetBoolean(8)
        });
    }
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(roles);
});

app.MapGet("/account/admin/security-policies", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageSecurity, ownerAccountId == actor.Value.Id, ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new AdminSecurityPolicySnapshot(
        Math.Clamp(requestsPerMinute, 1, 10000),
        Math.Clamp(authenticationRequestsPerMinute, 1, 10000),
        !string.IsNullOrWhiteSpace(cfg["Security:TotpEncryptionKey"]),
        ownerAccountId.HasValue,
        authenticationThrottlePaths.Order(StringComparer.Ordinal).ToArray()));
});

app.MapGet("/account/admin/role-hierarchy", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var isOwner = ownerAccountId == actor.Value.Id;
    var canManageUsers = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageUsers, isOwner, ct);
    var canModerate = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ModerateCommunity, isOwner, ct);
    if (!canManageUsers && !canModerate) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command = db.CreateCommand("SELECT role_key,priority FROM astatradon.platform_roles ORDER BY priority DESC,role_key");
    await using var reader = await command.ExecuteReaderAsync(ct);
    var roles = new List<object>();
    while (await reader.ReadAsync(ct)) roles.Add(new { key = reader.GetString(0), priority = reader.GetInt32(1) });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(roles);
});

app.MapGet("/account/admin/professional-statuses", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageProfessionalStatuses,
            ownerAccountId == actor.Value.Id, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command = db.CreateCommand("SELECT status_key,title,description,color,icon,display_priority,is_system FROM astatradon.professional_statuses ORDER BY display_priority DESC,status_key");
    await using var reader = await command.ExecuteReaderAsync(ct);
    var statuses = new List<object>();
    while (await reader.ReadAsync(ct)) statuses.Add(new {
        key = reader.GetString(0), title = reader.GetString(1), description = reader.GetString(2),
        color = reader.GetString(3), icon = reader.GetString(4), displayPriority = reader.GetInt32(5), isSystem = reader.GetBoolean(6)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(statuses);
});

app.MapGet("/account/admin/professional-statuses/{statusKey}/history", async (string statusKey, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageProfessionalStatuses,
            ownerAccountId == actor.Value.Id, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command = db.CreateCommand("""
        SELECT h.action,h.snapshot,h.created_at,COALESCE(a.name,h.actor::text)
        FROM astatradon.professional_status_catalog_audit h LEFT JOIN astatradon.accounts a ON a.id=h.actor
        WHERE h.status_key=$1 ORDER BY h.created_at DESC,h.id DESC LIMIT 100
        """);
    Add(command, statusKey);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var history = new List<object>();
    while (await reader.ReadAsync(ct)) history.Add(new { action=reader.GetString(0), snapshot=reader.GetString(1), createdAt=reader.GetDateTime(2), actor=reader.GetString(3) });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(history);
});

app.MapPost("/account/admin/professional-statuses", async (HttpContext ctx, ProfessionalStatusDefinitionRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (!IsValidProfessionalStatusDefinition(request, creating: true)) return Results.BadRequest(new { error = "invalid_professional_status" });
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageProfessionalStatuses))) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var key = request.Key!.Trim();
    var snapshot = JsonSerializer.Serialize(new { key, title = request.Title!.Trim(), description = request.Description!.Trim(),
        color = request.Color!.ToUpperInvariant(), icon = request.Icon!.Trim(), request.DisplayPriority, isSystem = false });
    await using (var insert = new NpgsqlCommand("""
        INSERT INTO astatradon.professional_statuses(status_key,title,description,color,icon,display_priority,is_system)
        VALUES($1,$2,$3,$4,$5,$6,false)
        """, connection, transaction)) {
        Add(insert, key, request.Title.Trim(), request.Description.Trim(), request.Color.ToUpperInvariant(), request.Icon.Trim(), request.DisplayPriority);
        try { await insert.ExecuteNonQueryAsync(ct); }
        catch (PostgresException ex) when (ex.SqlState == "23505") { return Results.Conflict(new { error = "professional_status_key_exists" }); }
    }
    await WriteProfessionalStatusCatalogAudit(connection, transaction, actor.Value.Id, key, "created", snapshot, ct);
    await transaction.CommitAsync(ct);
    return Results.Created($"/account/admin/professional-statuses/{key}", new { key });
});

app.MapPut("/account/admin/professional-statuses/{statusKey}", async (string statusKey, HttpContext ctx, ProfessionalStatusDefinitionRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (!IsValidCustomProfessionalStatusKey(statusKey) || !IsValidProfessionalStatusDefinition(request, creating: false))
        return Results.BadRequest(new { error = "invalid_professional_status" });
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageProfessionalStatuses))) return Results.StatusCode(StatusCodes.Status403Forbidden);
    string? before;
    await using (var current = new NpgsqlCommand("""
        SELECT jsonb_build_object('key',status_key,'title',title,'description',description,'color',color,'icon',icon,
          'displayPriority',display_priority,'isSystem',is_system)::text
        FROM astatradon.professional_statuses WHERE status_key=$1 AND NOT is_system FOR UPDATE
        """, connection, transaction)) {
        Add(current, statusKey); before = await current.ExecuteScalarAsync(ct) as string;
    }
    if (before is null) return Results.NotFound();
    var after = JsonSerializer.Serialize(new { key = statusKey, title = request.Title!.Trim(), description = request.Description!.Trim(),
        color = request.Color!.ToUpperInvariant(), icon = request.Icon!.Trim(), request.DisplayPriority, isSystem = false });
    await using (var update = new NpgsqlCommand("""
        UPDATE astatradon.professional_statuses SET title=$2,description=$3,color=$4,icon=$5,display_priority=$6,updated_at=now()
        WHERE status_key=$1 AND NOT is_system
        """, connection, transaction)) {
        Add(update, statusKey, request.Title.Trim(), request.Description.Trim(), request.Color.ToUpperInvariant(), request.Icon.Trim(), request.DisplayPriority);
        await update.ExecuteNonQueryAsync(ct);
    }
    await WriteProfessionalStatusCatalogAudit(connection, transaction, actor.Value.Id, statusKey, "updated", $"{{\"before\":{before},\"after\":{after}}}", ct);
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});

app.MapDelete("/account/admin/professional-statuses/{statusKey}", async (string statusKey, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (!IsValidCustomProfessionalStatusKey(statusKey)) return Results.BadRequest(new { error = "system_status_immutable" });
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageProfessionalStatuses))) return Results.StatusCode(StatusCodes.Status403Forbidden);
    string? snapshot;
    await using (var current = new NpgsqlCommand("""
        SELECT jsonb_build_object('key',status_key,'title',title,'description',description,'color',color,'icon',icon,
          'displayPriority',display_priority,'isSystem',is_system)::text
        FROM astatradon.professional_statuses WHERE status_key=$1 AND NOT is_system FOR UPDATE
        """, connection, transaction)) { Add(current, statusKey); snapshot = await current.ExecuteScalarAsync(ct) as string; }
    if (snapshot is null) return Results.NotFound();
    await using (var assigned = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.accounts WHERE professional_status=$1)", connection, transaction)) {
        Add(assigned, statusKey);
        if ((bool)(await assigned.ExecuteScalarAsync(ct) ?? true)) return Results.Conflict(new { error = "professional_status_is_assigned" });
    }
    await using (var delete = new NpgsqlCommand("DELETE FROM astatradon.professional_statuses WHERE status_key=$1 AND NOT is_system", connection, transaction)) {
        Add(delete, statusKey);
        try { await delete.ExecuteNonQueryAsync(ct); }
        catch (PostgresException ex) when (ex.SqlState == "23503") { return Results.Conflict(new { error = "professional_status_is_assigned" }); }
    }
    await WriteProfessionalStatusCatalogAudit(connection, transaction, actor.Value.Id, statusKey, "deleted", snapshot, ct);
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});

app.MapGet("/account/admin/professional-statuses/users", async (HttpContext ctx, string? query, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageProfessionalStatuses,
            ownerAccountId == actor.Value.Id, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var term = query?.Trim();
    if (string.IsNullOrWhiteSpace(term) || term.Length > 128) return Results.BadRequest();
    var astatIdTerm = term.TrimStart('#').TrimStart('0');
    if (astatIdTerm.Length == 0) astatIdTerm = "0";
    await using var command = db.CreateCommand("""
        SELECT id,public_id,name,role,professional_status FROM astatradon.accounts
        WHERE deleted_at IS NULL AND (position(lower($1) in lower(name)) > 0 OR public_id::text=$2 OR id::text=$1)
        ORDER BY created_at DESC LIMIT 50
        """);
    Add(command, term, astatIdTerm);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var users = new List<object>();
    while (await reader.ReadAsync(ct)) users.Add(new {
        accountId = reader.GetGuid(0), astatId = reader.GetInt64(1), userName = reader.GetString(2),
        role = reader.GetString(3), professionalStatus = reader.GetString(4)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(users);
});

app.MapPut("/account/admin/users/{accountId:guid}/professional-status", async (Guid accountId, HttpContext ctx,
    ProfessionalStatusRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var key = request.Status?.Trim();
    var reason = request.Reason?.Trim();
    if (string.IsNullOrWhiteSpace(key) || reason is null || reason.Length is < 3 or > 500) return Results.BadRequest();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    string oldStatus;
    await using (var read = new NpgsqlCommand("SELECT a.professional_status FROM astatradon.accounts a JOIN astatradon.professional_statuses s ON s.status_key=$2 WHERE a.id=$1 AND a.deleted_at IS NULL FOR UPDATE OF a", connection, transaction)) {
        Add(read, accountId, key);
        var old = await read.ExecuteScalarAsync(ct);
        if (old is not string value) return Results.NotFound();
        oldStatus = value;
    }
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageProfessionalStatuses))) return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (oldStatus == key) return Results.NoContent();
    await using (var update = new NpgsqlCommand("UPDATE astatradon.accounts SET professional_status=$2 WHERE id=$1", connection, transaction)) {
        Add(update, accountId, key);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("INSERT INTO astatradon.professional_status_audit(account_id,actor,old_status,new_status,reason) VALUES($1,$2,$3,$4,$5)", connection, transaction)) {
        Add(audit, accountId, actor.Value.Id, oldStatus, key, reason);
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});

app.MapGet("/account/admin/users/{accountId:guid}/professional-status-history", async (Guid accountId, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageProfessionalStatuses,
            ownerAccountId == actor.Value.Id, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command = db.CreateCommand("SELECT h.id,a.name,h.old_status,h.new_status,h.reason,h.created_at FROM astatradon.professional_status_audit h LEFT JOIN astatradon.accounts a ON a.id=h.actor WHERE h.account_id=$1 ORDER BY h.created_at DESC,h.id DESC LIMIT 100");
    Add(command, accountId);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var history = new List<object>();
    while (await reader.ReadAsync(ct)) history.Add(new {
        id = reader.GetInt64(0), actor = reader.IsDBNull(1) ? "Удалённый аккаунт" : reader.GetString(1),
        oldStatus = reader.GetString(2), newStatus = reader.GetString(3), reason = reader.GetString(4), createdAt = reader.GetDateTime(5)
    });
    return Results.Ok(history);
});

app.MapPost("/account/admin/role-definitions", async (HttpContext ctx, RoleDefinitionRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (!IsValidRoleDefinition(request, creating: true) || request.Permissions is null ||
        request.Permissions.Length > Enum.GetNames<PlatformPermission>().Length) return Results.BadRequest(new { error = "invalid_role_definition" });
    var permissions = request.Permissions.Distinct(StringComparer.Ordinal).ToArray();

    var key = request.Key!.Trim();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageRoles)))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (permissions.Any(permission => !Enum.TryParse<PlatformPermission>(permission, false, out _) ||
                                      permission is nameof(PlatformPermission.ManagePlatform) or nameof(PlatformPermission.PublishNews) ||
                                      !authority.ActorPermissions.Contains(permission)))
        return Results.BadRequest(new { error = "role_permissions_exceed_actor" });
    if (request.Priority >= authority.ActorPriority) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id,
        request.ReauthPassword, request.ReauthTotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure) return reauthenticationFailure;
    var snapshot = JsonSerializer.Serialize(new { key, request.Title, request.Description, request.Color, request.Icon,
        request.Priority, permissions, request.Assignable, isSystem = false });
    await using (var insert = new NpgsqlCommand("""
        INSERT INTO astatradon.platform_roles(role_key,title,description,color,icon,priority,permissions,is_system,assignable)
        VALUES($1,$2,$3,$4,$5,$6,$7,false,$8)
        """, connection, transaction)) {
        Add(insert, key, request.Title!.Trim(), request.Description!.Trim(), request.Color!.ToUpperInvariant(), request.Icon!.Trim(),
            request.Priority, permissions, request.Assignable);
        try { await insert.ExecuteNonQueryAsync(ct); }
        catch (PostgresException ex) when (ex.SqlState == "23505") { return Results.Conflict(new { error = "role_key_exists" }); }
        catch (PostgresException ex) when (ex.SqlState == "23514" || ex.SqlState == "23503") { return Results.BadRequest(new { error = "invalid_role_definition" }); }
    }
    await WriteRoleDefinitionAudit(connection, transaction, actor.Value.Id, key, "created", snapshot, ct);
    await transaction.CommitAsync(ct);
    RoleHierarchy.SetCustomPriority(key, request.Priority);
    return Results.Created($"/account/admin/role-definitions/{key}", new { key });
});

app.MapPut("/account/admin/role-definitions/{roleKey}", async (string roleKey, HttpContext ctx, RoleDefinitionRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (!roleKey.StartsWith("custom_", StringComparison.Ordinal) || !IsValidRoleDefinition(request, creating: false) ||
        request.Permissions is null || request.Permissions.Length > Enum.GetNames<PlatformPermission>().Length)
        return Results.BadRequest(new { error = "invalid_role_definition" });
    var permissions = request.Permissions!.Distinct(StringComparer.Ordinal).ToArray();

    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageRoles)))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (permissions.Any(permission => !Enum.TryParse<PlatformPermission>(permission, false, out _) ||
                                      permission is nameof(PlatformPermission.ManagePlatform) or nameof(PlatformPermission.PublishNews) ||
                                      !authority.ActorPermissions.Contains(permission)))
        return Results.BadRequest(new { error = "role_permissions_exceed_actor" });
    if (request.Priority >= authority.ActorPriority) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id,
        request.ReauthPassword, request.ReauthTotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure) return reauthenticationFailure;
    string? oldSnapshot;
    int oldPriority;
    await using (var current = new NpgsqlCommand("""
        SELECT jsonb_build_object('key',role_key,'title',title,'description',description,'color',color,'icon',icon,
          'priority',priority,'permissions',permissions,'assignable',assignable)::text,priority
        FROM astatradon.platform_roles WHERE role_key=$1 AND NOT is_system FOR UPDATE
        """, connection, transaction)) {
        Add(current, roleKey);
        await using var reader = await current.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        oldSnapshot = reader.GetString(0); oldPriority = reader.GetInt32(1);
    }
    if (request.Priority > oldPriority) return Results.BadRequest(new { error = "role_priority_cannot_increase" });
    var after = JsonSerializer.Serialize(new { key = roleKey, request.Title, request.Description, request.Color, request.Icon,
        request.Priority, permissions, request.Assignable, isSystem = false });
    var snapshot = $"{{\"before\":{oldSnapshot},\"after\":{after}}}";
    await using (var update = new NpgsqlCommand("""
        UPDATE astatradon.platform_roles SET title=$2,description=$3,color=$4,icon=$5,priority=$6,permissions=$7,assignable=$8,updated_at=now()
        WHERE role_key=$1
        """, connection, transaction)) {
        Add(update, roleKey, request.Title!.Trim(), request.Description!.Trim(), request.Color!.ToUpperInvariant(), request.Icon!.Trim(),
            request.Priority, permissions, request.Assignable);
        await update.ExecuteNonQueryAsync(ct);
    }
    await WriteRoleDefinitionAudit(connection, transaction, actor.Value.Id, roleKey, "updated", snapshot, ct);
    await transaction.CommitAsync(ct);
    RoleHierarchy.SetCustomPriority(roleKey, request.Priority);
    return Results.NoContent();
});

app.MapPost("/account/admin/role-definitions/{roleKey}/delete", async (string roleKey, HttpContext ctx, AdminReauthenticationRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (!roleKey.StartsWith("custom_", StringComparison.Ordinal)) return Results.BadRequest(new { error = "system_role_immutable" });
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageRoles)))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id,
        request.ReauthPassword, request.ReauthTotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure) return reauthenticationFailure;
    string? snapshot;
    int rolePriority;
    await using (var current = new NpgsqlCommand("""
        SELECT jsonb_build_object('key',role_key,'title',title,'description',description,'color',color,'icon',icon,
          'priority',priority,'permissions',permissions,'assignable',assignable)::text,priority
        FROM astatradon.platform_roles WHERE role_key=$1 AND NOT is_system FOR UPDATE
        """, connection, transaction)) {
        Add(current, roleKey);
        await using var reader = await current.ExecuteReaderAsync(ct);
        snapshot = await reader.ReadAsync(ct) ? reader.GetString(0) : null;
        rolePriority = snapshot is null ? 0 : reader.GetInt32(1);
    }
    if (snapshot is null) return Results.NotFound();
    if (rolePriority >= authority.ActorPriority) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using (var assigned = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.accounts WHERE role=$1)", connection, transaction)) {
        Add(assigned, roleKey);
        if ((bool)(await assigned.ExecuteScalarAsync(ct) ?? true)) return Results.Conflict(new { error = "role_is_assigned" });
    }
    await using (var delete = new NpgsqlCommand("DELETE FROM astatradon.platform_roles WHERE role_key=$1", connection, transaction)) {
        Add(delete, roleKey); await delete.ExecuteNonQueryAsync(ct);
    }
    await WriteRoleDefinitionAudit(connection, transaction, actor.Value.Id, roleKey, "deleted", snapshot, ct);
    await transaction.CommitAsync(ct);
    RoleHierarchy.RemoveCustomPriority(roleKey);
    return Results.NoContent();
});

app.MapGet("/account/admin/role-definitions/{roleKey}/history", async (string roleKey, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageRoles, ownerAccountId == actor.Value.Id, ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command = db.CreateCommand("""
        SELECT h.action,h.snapshot,h.created_at,COALESCE(a.name,h.actor::text) FROM astatradon.platform_role_audit h
        LEFT JOIN astatradon.accounts a ON a.id=h.actor WHERE h.role_key=$1 ORDER BY h.created_at DESC LIMIT 100
        """);
    Add(command, roleKey);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var history = new List<object>();
    while (await reader.ReadAsync(ct)) history.Add(new { action=reader.GetString(0), snapshot=reader.IsDBNull(1)?null:reader.GetString(1), createdAt=reader.GetDateTime(2), actor=reader.GetString(3) });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(history);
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
        WHERE s.access = $1 AND s.expires > now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS (SELECT 1 FROM astatradon.moderation_state m
                          WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        FOR UPDATE OF a
        """, connection, transaction))
    {
        Add(actor, Digest(authorization[7..]));
        await using var reader = await actor.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.Unauthorized();
        actorId = reader.GetGuid(0);
        actorRole = reader.GetString(1);
    }
    if (!await RolePermissions.HasAsync(db, actorRole, PlatformPermission.ManageRoles, ownerAccountId == actorId, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);

    Guid targetId;
    string targetRole;
    await using (var target = new NpgsqlCommand("""
        SELECT id, role FROM astatradon.accounts
        WHERE lower(name) = lower($1) AND confirmed AND deleted_at IS NULL
        FOR UPDATE
        """, connection, transaction))
    {
        Add(target, request.UserName.Trim());
        await using var reader = await target.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        targetId = reader.GetGuid(0);
        targetRole = reader.GetString(1);
    }

    var assignment = await RolePermissions.ReadAssignmentSnapshotAsync(
        connection, transaction, actorRole, targetRole, request.Role, ownerAccountId == actorId, ct);
    if (!assignment.ActorPermissions.Contains(nameof(PlatformPermission.ManageRoles)))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    var targetPriority = assignment.TargetPriority;
    var requestedPriority = assignment.RequestedPriority;
    var actorPriority = assignment.ActorPriority;
    if (actorId == targetId || targetRole == "Owner" || request.Role == "Owner" ||
        requestedPriority == 0 || targetPriority == 0 || actorPriority <= targetPriority || requestedPriority >= actorPriority ||
        !assignment.RequestedExists || !assignment.RequestedAssignable)
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    if (assignment.RequestedPermissions.Any(permission => !assignment.ActorPermissions.Contains(permission)))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actorId,
        request.ReauthPassword, request.ReauthTotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure) return reauthenticationFailure;

    await using (var update = new NpgsqlCommand(
        "UPDATE astatradon.accounts SET role = $1 WHERE id = $2", connection, transaction))
    {
        Add(update, request.Role, targetId);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var roleAudit = new NpgsqlCommand("""
        INSERT INTO astatradon.role_audit(actor,target,action,reason,old_role,new_role)
        VALUES ($1,$2,'role_changed',$3,$4,$5)
        """, connection, transaction))
    {
        var reason = string.IsNullOrWhiteSpace(request.Reason)
            ? "Role changed through account administration API"
            : request.Reason.Trim();
        if (reason.Length > 500) reason = reason[..500];
        Add(roleAudit, actorId, targetId, reason, targetRole, request.Role);
        await roleAudit.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.admin_audit(actor, target, action, reason)
        VALUES ($1, $2, 'role_changed', $3)
        """, connection, transaction))
    {
        var reason = string.IsNullOrWhiteSpace(request.Reason)
            ? "Role changed through account administration API"
            : request.Reason.Trim();
        if (reason.Length > 500) reason = reason[..500];
        Add(audit, actorId, targetId, reason);
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});
app.MapGet("/account/black-ops/access", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    await using var command = db.CreateCommand("""
        SELECT COALESCE(x.enabled AND x.role_key='BlackOperationsSpecialist' AND r.is_system AND NOT r.assignable
                   AND r.permissions @> ARRAY['AccessBlackOperations'],false)
                   AND COALESCE(m.enabled_at IS NOT NULL,false),
               COALESCE(m.enabled_at IS NOT NULL,false),x.role_key,r.title,r.title_en,r.abbreviation,r.color,r.icon,r.permissions
        FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        LEFT JOIN astatradon.black_ops_access x ON x.account=a.id
        LEFT JOIN astatradon.black_ops_roles r ON r.role_key=x.role_key
        LEFT JOIN astatradon.account_mfa m ON m.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS (SELECT 1 FROM astatradon.moderation_state z WHERE z.account=a.id AND (z.blocked OR z.suspended_until>now()))
        """);
    Add(command, Digest(authorization[7..]));
    await using var reader = await command.ExecuteReaderAsync(ct);
    if (!await reader.ReadAsync(ct)) return Results.Unauthorized();
    var enabled = reader.GetBoolean(0);
    var mfaEnabled = reader.GetBoolean(1);
    var roleKey = enabled && !reader.IsDBNull(2) ? reader.GetString(2) : null;
    var roleMetadata = roleKey is null ? null : new {
        title = reader.GetString(3), titleEn = reader.GetString(4), abbreviation = reader.GetString(5),
        color = reader.GetString(6), icon = reader.GetString(7), permissions = reader.GetFieldValue<string[]>(8)
    };
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { role = roleKey, roleMetadata, enabled, mfaEnabled });
});

app.MapPost("/account/admin/black-ops/access", async (HttpContext ctx, BlackOperationsAccessRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var reason = request.Reason?.Trim();
    if (request.AccountId == Guid.Empty || string.IsNullOrWhiteSpace(reason) || reason.Length is < 8 or > 500)
        return Results.BadRequest(new { error = "invalid_black_ops_access_request" });

    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (actor.Value.Role != "Owner" || ownerAccountId != actor.Value.Id)
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (request.AccountId == actor.Value.Id)
        return Results.BadRequest(new { error = "owner_cannot_self_assign_black_ops" });

    await using (var ownerMfa = new NpgsqlCommand(
        "SELECT EXISTS(SELECT 1 FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NOT NULL)", connection, transaction)) {
        Add(ownerMfa, actor.Value.Id);
        if (await ownerMfa.ExecuteScalarAsync(ct) is not true)
            return Results.Conflict(new { error = "owner_mfa_required_for_black_ops_administration" });
    }

    var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id,
        request.ReauthPassword, request.ReauthTotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure)
        return reauthenticationFailure;

    bool targetExists;
    bool targetMfaEnabled;
    bool targetIsOwner;
    await using (var target = new NpgsqlCommand("""
        SELECT a.deleted_at IS NULL AND a.confirmed,a.role='Owner'
        FROM astatradon.accounts a WHERE a.id=$1 FOR UPDATE
        """, connection, transaction)) {
        Add(target, request.AccountId);
        await using var reader = await target.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        targetExists = reader.GetBoolean(0);
        targetIsOwner = reader.GetBoolean(1);
    }
    if (!targetExists || targetIsOwner) return Results.NotFound();
    await using (var targetMfa = new NpgsqlCommand(
        "SELECT account FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NOT NULL FOR SHARE", connection, transaction)) {
        Add(targetMfa, request.AccountId);
        targetMfaEnabled = await targetMfa.ExecuteScalarAsync(ct) is Guid;
    }
    if (request.Enabled && !targetMfaEnabled)
        return Results.Conflict(new { error = "black_ops_member_mfa_required" });

    bool? currentAccess = null;
    string[] currentPermissions = [];
    await using (var current = new NpgsqlCommand(
        "SELECT enabled,permissions FROM astatradon.black_ops_access WHERE account=$1 FOR UPDATE", connection, transaction)) {
        Add(current, request.AccountId);
        await using var reader = await current.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct)) { currentAccess = reader.GetBoolean(0); currentPermissions = reader.GetFieldValue<string[]>(1); }
    }
    if (currentAccess == request.Enabled)
        return Results.Conflict(new { error = "black_ops_access_unchanged" });

    int revokedSessions;
    await using (var revoke = new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE account=$1", connection, transaction)) {
        Add(revoke, request.AccountId);
        revokedSessions = await revoke.ExecuteNonQueryAsync(ct);
    }
    await using (var current = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_access(account,role_key,enabled,granted_by,granted_at,changed_at,reason,permissions)
        VALUES($1,'BlackOperationsSpecialist',$2,$3,now(),now(),$4,'{}')
        ON CONFLICT(account) DO UPDATE SET role_key=EXCLUDED.role_key,enabled=EXCLUDED.enabled,
            permissions='{}',
            granted_by=CASE WHEN EXCLUDED.enabled THEN EXCLUDED.granted_by ELSE astatradon.black_ops_access.granted_by END,
            granted_at=CASE WHEN EXCLUDED.enabled THEN now() ELSE astatradon.black_ops_access.granted_at END,
            changed_at=now(),reason=EXCLUDED.reason
        """, connection, transaction)) {
        Add(current, request.AccountId, request.Enabled, actor.Value.Id, reason);
        await current.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_access_audit(account,actor,role_key,enabled,reason,revoked_sessions,permissions_before,permissions_after)
        VALUES($1,$2,'BlackOperationsSpecialist',$3,$4,$5,$6,$7)
        """, connection, transaction)) {
        Add(audit, request.AccountId, actor.Value.Id, request.Enabled, reason, revokedSessions, currentPermissions, Array.Empty<string>());
        await audit.ExecuteNonQueryAsync(ct);
    }
    await using (var adminAudit = new NpgsqlCommand("""
        INSERT INTO astatradon.admin_audit(actor,target,action,reason)
        VALUES($1,$2,$3,$4)
        """, connection, transaction)) {
        Add(adminAudit, actor.Value.Id, request.AccountId,
            request.Enabled ? "black_ops_access_granted" : "black_ops_access_revoked", reason);
        await adminAudit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    return Results.Ok(new { role = request.Enabled ? "BlackOperationsSpecialist" : null, enabled = request.Enabled, revokedSessions });
});

app.MapGet("/account/admin/black-ops/access", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (actor.Value.Role != "Owner" || ownerAccountId != actor.Value.Id)
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command = db.CreateCommand("""
        SELECT access.account,a.name,access.role_key,role.title,role.title_en,role.abbreviation,role.color,role.icon,role.permissions,access.enabled,
               EXISTS(SELECT 1 FROM astatradon.account_mfa m WHERE m.account=a.id AND m.enabled_at IS NOT NULL),
               access.granted_at,access.changed_at,access.reason,access.permissions
        FROM astatradon.black_ops_access access JOIN astatradon.accounts a ON a.id=access.account
        JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key
        WHERE a.deleted_at IS NULL ORDER BY access.changed_at DESC,access.account LIMIT 500
        """);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var entries = new List<object>();
    while (await reader.ReadAsync(ct)) entries.Add(new {
        accountId = reader.GetGuid(0), userName = reader.GetString(1), role = new {
            key = reader.GetString(2), title = reader.GetString(3), titleEn = reader.GetString(4),
            abbreviation = reader.GetString(5), color = reader.GetString(6), icon = reader.GetString(7),
            permissions = reader.GetFieldValue<string[]>(8)
        }, enabled = reader.GetBoolean(9), mfaEnabled = reader.GetBoolean(10),
        grantedAt = reader.GetDateTime(11), changedAt = reader.GetDateTime(12), reason = reader.GetString(13),
        permissions = reader.GetFieldValue<string[]>(14)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(entries);
});

app.MapPost("/account/admin/black-ops/permissions", async (HttpContext ctx, BlackOperationsPermissionsRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var reason=request.Reason?.Trim();
    if(request.AccountId==Guid.Empty || reason is null || reason.Length is <8 or >500 || request.Permissions is null || request.Permissions.Length>32)
        return Results.BadRequest(new { error="invalid_black_ops_permissions_request" });
    if(!BlackOperationsPermissions.IsValidSet(request.Permissions)) return Results.BadRequest(new { error="unknown_black_ops_permission" });
    await using var connection=await db.OpenConnectionAsync(ct); await using var tx=await connection.BeginTransactionAsync(ct);
    var actor=await ReadLockedActor(connection,tx,ctx,ct);
    if(actor is null)return Results.Unauthorized();
    if(actor.Value.Role!="Owner" || ownerAccountId!=actor.Value.Id)return Results.StatusCode(403);
    if(request.AccountId==actor.Value.Id)return Results.BadRequest(new { error="owner_cannot_self_assign_black_ops_permissions" });
    await using(var mfa=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NOT NULL)",connection,tx)) {
        Add(mfa,actor.Value.Id); if(await mfa.ExecuteScalarAsync(ct) is not true)return Results.Conflict(new { error="owner_mfa_required_for_black_ops_administration" });
    }
    var reauth=await AdminReauthentication.VerifyAsync(connection,tx,actor.Value.Id,request.ReauthPassword,request.ReauthTotpCode,hasher,cfg["Security:TotpEncryptionKey"],ct);
    if(AdminReauthentication.FailureResult(reauth) is IResult failure)return failure;
    // Match the access grant lock order: account before access.
    await using(var accountLock=new NpgsqlCommand("SELECT id FROM astatradon.accounts WHERE id=$1 FOR SHARE",connection,tx)) {
        Add(accountLock,request.AccountId);
        if(await accountLock.ExecuteScalarAsync(ct) is not Guid)return Results.NotFound();
    }
    await using(var targetMfa=new NpgsqlCommand("SELECT account FROM astatradon.account_mfa WHERE account=$1 AND enabled_at IS NOT NULL FOR SHARE",connection,tx)) {
        Add(targetMfa,request.AccountId);
        if(await targetMfa.ExecuteScalarAsync(ct) is not Guid)return Results.Conflict(new { error="black_ops_member_not_eligible" });
    }
    string[] before; bool enabled;
    await using(var current=new NpgsqlCommand("SELECT enabled,permissions FROM astatradon.black_ops_access WHERE account=$1 FOR UPDATE",connection,tx)) {
        Add(current,request.AccountId); await using var reader=await current.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct))return Results.NotFound(); enabled=reader.GetBoolean(0);before=reader.GetFieldValue<string[]>(1);
    }
    if(!enabled)return Results.Conflict(new { error="black_ops_membership_disabled" });
    bool eligible;
    await using(var target=new NpgsqlCommand("SELECT a.confirmed AND a.deleted_at IS NULL AND EXISTS(SELECT 1 FROM astatradon.account_mfa m WHERE m.account=a.id AND m.enabled_at IS NOT NULL) AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state s WHERE s.account=a.id AND (s.blocked OR s.suspended_until>now())) FROM astatradon.accounts a WHERE a.id=$1",connection,tx)) {
        Add(target,request.AccountId); eligible=await target.ExecuteScalarAsync(ct) is true;
    }
    if(!eligible)return Results.Conflict(new { error="black_ops_member_not_eligible" });
    var after=request.Permissions.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
    if(before.SequenceEqual(after,StringComparer.Ordinal))return Results.Conflict(new { error="black_ops_permissions_unchanged" });
    await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_access SET permissions=$2,changed_at=now(),reason=$3 WHERE account=$1",connection,tx)){Add(update,request.AccountId,after,reason);await update.ExecuteNonQueryAsync(ct);}
    int revoked; await using(var sessions=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE account=$1",connection,tx)){Add(sessions,request.AccountId);revoked=await sessions.ExecuteNonQueryAsync(ct);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_access_audit(account,actor,role_key,enabled,reason,revoked_sessions,permissions_before,permissions_after) VALUES($1,$2,'BlackOperationsSpecialist',true,$3,$4,$5,$6)",connection,tx)){Add(audit,request.AccountId,actor.Value.Id,reason,revoked,before,after);await audit.ExecuteNonQueryAsync(ct);}
    await using(var adminAudit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,'black_ops_permissions_changed',$3)",connection,tx)){Add(adminAudit,actor.Value.Id,request.AccountId,reason);await adminAudit.ExecuteNonQueryAsync(ct);}
    await tx.CommitAsync(ct);return Results.Ok(new { accountId=request.AccountId,permissions=after,revokedSessions=revoked });
});

app.MapGet("/account/admin/black-ops/access-history/{accountId:guid}", async (Guid accountId, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (actor.Value.Role != "Owner" || ownerAccountId != actor.Value.Id)
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    long? beforeId = null;
    if (ctx.Request.Query.TryGetValue("beforeId", out var cursor))
    {
        if (cursor.Count != 1 || !long.TryParse(cursor, out var parsed) || parsed <= 0)
            return Results.BadRequest(new { error = "invalid_access_history_cursor" });
        beforeId = parsed;
    }
    await using var command = db.CreateCommand("""
        SELECT h.role_key,h.enabled,h.reason,h.revoked_sessions,h.created_at,a.name,h.permissions_before,h.permissions_after,h.id
        FROM astatradon.black_ops_access_audit h JOIN astatradon.accounts a ON a.id=h.actor
        WHERE h.account=$1 AND ($2::bigint IS NULL OR h.id<$2) ORDER BY h.id DESC LIMIT 100
        """);
    Add(command, accountId);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Bigint, Value=(object?)beforeId ?? DBNull.Value });
    await using var reader = await command.ExecuteReaderAsync(ct);
    var entries = new List<object>();
    while (await reader.ReadAsync(ct)) entries.Add(new {
        role = reader.GetString(0), enabled = reader.GetBoolean(1), reason = reader.GetString(2),
        revokedSessions = reader.GetInt32(3), createdAt = reader.GetDateTime(4), actor = reader.GetString(5),
        permissionsBefore = reader.GetFieldValue<string[]>(6), permissionsAfter = reader.GetFieldValue<string[]>(7), id = reader.GetInt64(8)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(entries);
});
app.MapGet("/black-ops/operations", async (HttpContext ctx, CancellationToken ct) => {
    DateTimeOffset? beforeTime = null;
    Guid? beforeId = null;
    if (ctx.Request.Query.ContainsKey("beforeTime") || ctx.Request.Query.ContainsKey("beforeId")) {
        if (!DateTimeOffset.TryParseExact(ctx.Request.Query["beforeTime"], "O", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var time) ||
            !Guid.TryParse(ctx.Request.Query["beforeId"], out var id) || id == Guid.Empty)
            return Results.BadRequest(new { error = "invalid_operation_cursor" });
        beforeTime = time.ToUniversalTime();
        beforeId = id;
    }

    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ViewOperations", ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    await using var command = db.CreateCommand("""
        SELECT o.id,o.title,o.objective,o.authorized_scope,o.authorization_basis,o.priority,o.status,
               o.created_by,creator.name,o.created_at,o.updated_at,member.member_role
        FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members member ON member.operation=o.id AND member.account=$1
        JOIN astatradon.accounts creator ON creator.id=o.created_by
        WHERE ($2::timestamptz IS NULL OR o.updated_at < $2 OR (o.updated_at = $2 AND o.id > $3::uuid))
        ORDER BY o.updated_at DESC,o.id LIMIT 100
        """);
    Add(command, accountId.Value);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.TimestampTz, Value = (object?)beforeTime?.UtcDateTime ?? DBNull.Value });
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Uuid, Value = (object?)beforeId ?? DBNull.Value });
    await using var reader = await command.ExecuteReaderAsync(ct);
    var operations = new List<object>();
    while (await reader.ReadAsync(ct)) operations.Add(new {
        id = reader.GetGuid(0), title = reader.GetString(1), objective = reader.GetString(2),
        authorizedScope = reader.GetString(3), authorizationBasis = reader.GetString(4),
        priority = reader.GetInt16(5), status = reader.GetString(6), createdBy = reader.GetGuid(7),
        creator = reader.GetString(8), createdAt = reader.GetDateTime(9), updatedAt = reader.GetDateTime(10),
        memberRole = reader.GetString(11)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(operations);
});

app.MapGet("/black-ops/operations/{operationId:guid}/messages/{room?}", async (Guid operationId,string? room,long? before,HttpContext ctx,CancellationToken ct)=>{
    if(before is <= 0)return Results.BadRequest(new{error="invalid_message_cursor"});
    if(db is null)return Results.StatusCode(503);var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    room=string.IsNullOrWhiteSpace(room)?"general":room.Trim().ToLowerInvariant();if(room is not ("general" or "intelligence" or "coordination" or "reporting"))return Results.BadRequest(new{error="invalid_black_ops_room"});
    if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"Communicate",ct))return Results.StatusCode(403);
    await using(var memberCheck=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(memberCheck,operationId,actor.Value);if(await memberCheck.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var command=db.CreateCommand("SELECT msg.id,msg.body,msg.created_at,COALESCE(a.name,'Удалённый аккаунт'),msg.material_id FROM astatradon.black_ops_operation_messages msg JOIN astatradon.black_ops_operation_members member ON member.operation=msg.operation AND member.account=$3 LEFT JOIN astatradon.accounts a ON a.id=msg.author WHERE msg.operation=$1 AND msg.room=$2 AND ($4::bigint IS NULL OR msg.id<$4) ORDER BY msg.id DESC LIMIT 100");
    var canReadMaterials=await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReadMaterials",ct);Add(command,operationId,room,actor.Value);command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Bigint, Value=(object?)before??DBNull.Value });await using var reader=await command.ExecuteReaderAsync(ct);var rows=new List<object>();while(await reader.ReadAsync(ct))rows.Add(new{id=reader.GetInt64(0),body=reader.GetString(1),createdAt=reader.GetDateTime(2),author=reader.GetString(3),materialId=canReadMaterials&&!reader.IsDBNull(4)?reader.GetGuid(4):(Guid?)null});rows.Reverse();ctx.Response.Headers.CacheControl="no-store";return Results.Ok(rows);
});
app.MapGet("/black-ops/operations/{operationId:guid}/messages/{room}/events",async(Guid operationId,string room,HttpContext ctx,CommunityEventBroker events,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    room=room.Trim().ToLowerInvariant();
    if(room is not ("general" or "intelligence" or "coordination" or "reporting"))return Results.BadRequest();
    if(await SignedInAccountId(db,ctx,ct) is null)return Results.Unauthorized();
    var sessionDigest = Digest(ctx.Request.Headers.Authorization.ToString()[7..]);
    async Task<bool> CanListen(){
        return await BlackOperationsPermissions.HasOperationStreamAccessAsync(db,sessionDigest,operationId,"Communicate",ct);
    }
    if(!await CanListen())return Results.StatusCode(403);
    using var subscription=events.Subscribe($"blackops:{operationId:D}:{room}");
    async Task<long> LatestMessage(){
        await using var query=db.CreateCommand("SELECT COALESCE(max(id),0) FROM astatradon.black_ops_operation_messages WHERE operation=$1 AND room=$2");
        Add(query,operationId,room);
        return (long)(await query.ExecuteScalarAsync(ct)??0L);
    }
    long lastMessage=await LatestMessage();
    ctx.Response.ContentType="text/event-stream; charset=utf-8";
    ctx.Response.Headers.CacheControl="no-store";
    ctx.Response.Headers["X-Accel-Buffering"]="no";
    await ctx.Response.WriteAsync("retry: 5000\n\n",ct);
    await ctx.Response.Body.FlushAsync(ct);
    while(!ct.IsCancellationRequested){
        using var wait=CancellationTokenSource.CreateLinkedTokenSource(ct);
        wait.CancelAfter(TimeSpan.FromSeconds(15));
        long? id=null;
        try{id=await subscription.Reader.ReadAsync(wait.Token);}
        catch(OperationCanceledException) when(!ct.IsCancellationRequested){}
        if(!await CanListen())break;
        // A different API instance may have committed the message. The database
        // is authoritative when no local notification arrives.
        if(!id.HasValue) {
            var latest=await LatestMessage();
            if(latest>lastMessage)id=latest;
        }
        if(id.HasValue && id.Value<=lastMessage)id=null;
        if(id.HasValue)lastMessage=id.Value;
        await ctx.Response.WriteAsync(id.HasValue?$"event: message\ndata: {id.Value}\n\n":": keepalive\n\n",ct);
        await ctx.Response.Body.FlushAsync(ct);
    }
    return Results.Empty;
});
app.MapPost("/black-ops/operations/{operationId:guid}/messages/{room?}",async(Guid operationId,string? room,HttpContext ctx,BlackOperationsMessageRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var body=request.Body?.Trim();if(string.IsNullOrWhiteSpace(body)||body.Length>4000||body.Contains('\0'))return Results.BadRequest(new{error="invalid_black_ops_message"});
    room=string.IsNullOrWhiteSpace(room)?"general":room.Trim().ToLowerInvariant();if(room is not ("general" or "intelligence" or "coordination" or "reporting"))return Results.BadRequest(new{error="invalid_black_ops_room"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"Communicate",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var allowed=new NpgsqlCommand("SELECT o.id FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status<>'closed' FOR UPDATE OF o",connection,transaction)){Add(allowed,operationId,actor.Value);if(await allowed.ExecuteScalarAsync(ct) is not Guid)return Results.StatusCode(403);}
    if(request.MaterialId is Guid materialId){
        if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReadMaterials",ct))return Results.StatusCode(403);
        await using var materialCheck=new NpgsqlCommand("SELECT id FROM astatradon.black_ops_operation_materials WHERE id=$1 AND operation=$2 AND review_status='accepted' FOR SHARE",connection,transaction);
        Add(materialCheck,materialId,operationId);
        if(await materialCheck.ExecuteScalarAsync(ct) is not Guid)return Results.BadRequest(new{error="invalid_black_ops_material_reference"});
    }
    long id;DateTime createdAt;await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_messages(operation,author,room,body,material_id) VALUES($1,$2,$3,$4,$5) RETURNING id,created_at",connection,transaction)){Add(insert,operationId,actor.Value,room,body);insert.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Uuid, Value=(object?)request.MaterialId??DBNull.Value });await using var reader=await insert.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.StatusCode(500);id=reader.GetInt64(0);createdAt=reader.GetDateTime(1);}
    await using(var notify=new NpgsqlCommand("""
        INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary)
        SELECT member.account,NULL,operation.id,'blackops:'||operation.id::text||':'||$2||':'||$3::text,
            'Новое сообщение в комнате «'||CASE $2 WHEN 'general' THEN 'Общая' WHEN 'intelligence' THEN 'Разведка' WHEN 'coordination' THEN 'Координация' ELSE 'Отчёты' END||'» операции «'||operation.title||'».'
        FROM astatradon.black_ops_operations operation
        JOIN astatradon.black_ops_operation_members member ON member.operation=operation.id AND member.account<>$4
        JOIN astatradon.accounts account ON account.id=member.account AND account.confirmed AND account.deleted_at IS NULL
        JOIN astatradon.black_ops_access access ON access.account=member.account AND access.enabled AND access.role_key='BlackOperationsSpecialist' AND access.permissions @> ARRAY['Communicate']::text[]
        JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable AND role.permissions @> ARRAY['AccessBlackOperations']::text[]
        JOIN astatradon.account_mfa mfa ON mfa.account=member.account AND mfa.enabled_at IS NOT NULL
        WHERE operation.id=$1
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state moderation WHERE moderation.account=member.account AND (moderation.blocked OR moderation.suspended_until>now()))
        ON CONFLICT(account,event_key) DO NOTHING
        """,connection,transaction)){Add(notify,operationId,room,id,actor.Value);await notify.ExecuteNonQueryAsync(ct);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'message_sent',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"Room {room} · message {id} · {body.Length} characters");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);app.Services.GetRequiredService<CommunityEventBroker>().Publish($"blackops:{operationId:D}:{room}",id);ctx.Response.Headers.CacheControl="no-store";return Results.Created($"/black-ops/operations/{operationId:D}/messages/{room}",new{id,room,createdAt});
});

app.MapGet("/black-ops/operations/{operationId:guid}/members", async (Guid operationId, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ViewOperations", ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using (var membership = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")) {
        Add(membership, operationId, accountId.Value);
        if (await membership.ExecuteScalarAsync(ct) is not true)
            return Results.StatusCode(StatusCodes.Status403Forbidden);
    }
    await using var command = db.CreateCommand("""
        SELECT member.account,account.public_id,account.name,member.member_role,member.created_at,adder.name
        FROM astatradon.black_ops_operation_members member
        JOIN astatradon.black_ops_operation_members viewer ON viewer.operation=member.operation AND viewer.account=$2
        JOIN astatradon.accounts account ON account.id=member.account
        JOIN astatradon.accounts adder ON adder.id=member.added_by
        WHERE member.operation=$1
        ORDER BY CASE member.member_role WHEN 'lead' THEN 0 ELSE 1 END,account.name,member.account
        """);
    Add(command, operationId, accountId.Value);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var members = new List<object>();
    while (await reader.ReadAsync(ct)) members.Add(new {
        accountId = reader.GetGuid(0), astatId = reader.GetInt64(1), userName = reader.GetString(2), role = reader.GetString(3),
        addedAt = reader.GetDateTime(4), addedBy = reader.GetString(5)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(members);
});

app.MapPost("/black-ops/operations/{operationId:guid}/members", async (Guid operationId, HttpContext ctx, BlackOperationsMemberRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    var role = request.Role?.Trim().ToLowerInvariant();
    var reason = request.Reason?.Trim();
    var accountIdentifier = request.AccountIdentifier?.Trim();
    if (string.IsNullOrWhiteSpace(accountIdentifier) || accountIdentifier.Length > 80 || role is not ("analyst" or "specialist") || reason is null || reason.Length is < 8 or > 500)
        return Results.BadRequest(new { error = "invalid_black_ops_member_assignment" });
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageMembers", ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    Guid? operationOwner = null;
    await using (var lead = new NpgsqlCommand("""
        SELECT o.created_by FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members member ON member.operation=o.id AND member.account=$2 AND member.member_role='lead'
        WHERE o.id=$1 AND o.status<>'closed' FOR UPDATE OF o
        """, connection, transaction)) {
        Add(lead, operationId, accountId.Value);
        var value = await lead.ExecuteScalarAsync(ct);
        if (value is Guid id) operationOwner = id;
    }
    if (operationOwner is null) return Results.StatusCode(StatusCodes.Status403Forbidden);
    Guid? resolvedAccountId = null;
    await using (var target = new NpgsqlCommand("""
        SELECT account.id FROM astatradon.accounts account
        JOIN astatradon.black_ops_access access ON access.account=account.id AND access.enabled AND access.role_key='BlackOperationsSpecialist'
        JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable AND role.permissions @> ARRAY['AccessBlackOperations']
        JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL
        WHERE (lower(account.id::text)=lower($1) OR account.public_id::text=ltrim($1,'#'))
          AND account.confirmed AND account.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state state WHERE state.account=account.id AND (state.blocked OR state.suspended_until>now()))
        FOR SHARE OF account,access,mfa
        """, connection, transaction)) {
        Add(target, accountIdentifier);
        var targetValue = await target.ExecuteScalarAsync(ct);
        if (targetValue is Guid targetAccountId) resolvedAccountId = targetAccountId;
    }
    if (resolvedAccountId is null) return Results.BadRequest(new { error = "black_ops_member_access_required" });
    await using (var member = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_members(operation,account,member_role,added_by)
        VALUES($1,$2,$3,$4) ON CONFLICT(operation,account) DO NOTHING
        """, connection, transaction)) {
        Add(member, operationId, resolvedAccountId.Value, role, accountId.Value);
        if (await member.ExecuteNonQueryAsync(ct) == 0)
            return Results.Conflict(new { error = "black_ops_member_already_assigned" });
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'member_assigned',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Assigned {resolvedAccountId.Value:D} as {role}: {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Created($"/black-ops/operations/{operationId:D}/members", new { accountId = resolvedAccountId.Value, role });
});

app.MapGet("/black-ops/operations/{operationId:guid}/materials", async (Guid operationId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var auth=ctx.Request.Headers.Authorization.ToString();if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    Guid? actorId=null;await using(var actor=db.CreateCommand("SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))")){Add(actor,Digest(auth[7..]));var value=await actor.ExecuteScalarAsync(ct);if(value is Guid parsedActorId)actorId=parsedActorId;}
    if(actorId is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,"ReadMaterials",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(member,operationId,actorId.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    Guid? assetFilter=null;
    if(ctx.Request.Query.ContainsKey("assetId"))
    {
        if(!Guid.TryParse(ctx.Request.Query["assetId"],out var parsed)||parsed==Guid.Empty)return Results.BadRequest(new{error="invalid_asset_filter"});
        assetFilter=parsed;
        await using var assetCheck=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_surface_assets WHERE id=$1 AND operation=$2)");
        Add(assetCheck,parsed,operationId);if(await assetCheck.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);
    }
    int offset=0;
    if(ctx.Request.Query.ContainsKey("offset") && (!int.TryParse(ctx.Request.Query["offset"],out offset)||offset<0||offset>1000000))
        return Results.BadRequest(new{error="invalid_material_offset"});
    DateTime? beforeTime=null; Guid? beforeId=null;
    if(ctx.Request.Query.ContainsKey("beforeTime") || ctx.Request.Query.ContainsKey("beforeId"))
    {
        if(offset!=0 || !DateTime.TryParse(ctx.Request.Query["beforeTime"],System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.RoundtripKind,out var time) || time.Kind!=DateTimeKind.Utc ||
            !Guid.TryParse(ctx.Request.Query["beforeId"],out var id) || id==Guid.Empty)
            return Results.BadRequest(new{error="invalid_material_cursor"});
        beforeTime=time; beforeId=id;
    }
    await using var command=db.CreateCommand("""
        SELECT material.id,material.title,material.source_label,material.source_reference,material.summary,material.confidence,material.classification,material.sha256,material.review_status,material.submitted_at,COALESCE(submitter.name,material.submitted_by::text),material.review_reason,material.reviewed_at,COALESCE(reviewer.name,material.reviewed_by::text),
          (material.review_status='pending' AND EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members lead WHERE lead.operation=material.operation AND lead.account=$2 AND lead.member_role='lead' AND lead.account<>material.submitted_by)),
          EXISTS(SELECT 1 FROM astatradon.black_ops_material_files attached WHERE attached.material=material.id),
          (SELECT attached.key_id FROM astatradon.black_ops_material_files attached WHERE attached.material=material.id),
          EXISTS(SELECT 1 FROM astatradon.black_ops_material_transfers t WHERE t.destination_material=material.id),
          (SELECT jsonb_build_object('operationId',t.source_operation,'materialId',t.source_material,'reason',t.reason)::text
           FROM astatradon.black_ops_material_transfers t
           JOIN astatradon.black_ops_operation_members source_member ON source_member.operation=t.source_operation AND source_member.account=$2
           WHERE t.destination_material=material.id),
          (SELECT link.asset FROM astatradon.black_ops_material_assets link
           JOIN astatradon.black_ops_surface_assets asset ON asset.id=link.asset AND asset.operation=material.operation
           WHERE link.material=material.id)
        FROM astatradon.black_ops_operation_materials material JOIN astatradon.black_ops_operation_members viewer ON viewer.operation=material.operation AND viewer.account=$2 LEFT JOIN astatradon.accounts submitter ON submitter.id=material.submitted_by LEFT JOIN astatradon.accounts reviewer ON reviewer.id=material.reviewed_by
        WHERE material.operation=$1 AND ($3::uuid IS NULL OR EXISTS(
          SELECT 1 FROM astatradon.black_ops_material_assets filter_link WHERE filter_link.material=material.id AND filter_link.asset=$3))
        AND ($5::timestamptz IS NULL OR material.submitted_at<$5 OR (material.submitted_at=$5 AND material.id>$6))
        ORDER BY material.submitted_at DESC,material.id LIMIT 200 OFFSET $4
        """);Add(command,operationId,actorId.Value,(object?)assetFilter??DBNull.Value,offset,(object?)beforeTime??DBNull.Value,(object?)beforeId??DBNull.Value);await using var reader=await command.ExecuteReaderAsync(ct);var rows=new List<object>();
    while(await reader.ReadAsync(ct))rows.Add(new{id=reader.GetGuid(0),title=reader.GetString(1),sourceLabel=reader.GetString(2),sourceReference=reader.GetString(3),summary=reader.GetString(4),confidence=reader.GetInt16(5),classification=reader.GetString(6),sha256=reader.IsDBNull(7)?null:reader.GetString(7),reviewStatus=reader.GetString(8),submittedAt=reader.GetDateTime(9),submittedBy=reader.GetString(10),reviewReason=reader.IsDBNull(11)?null:reader.GetString(11),reviewedAt=reader.IsDBNull(12)?(DateTime?)null:reader.GetDateTime(12),reviewer=reader.IsDBNull(13)?null:reader.GetString(13),canReview=reader.GetBoolean(14),hasFile=reader.GetBoolean(15),fileEncryptionKeyId=reader.IsDBNull(16)?null:reader.GetString(16),transferred=reader.GetBoolean(17),sourceTransfer=reader.IsDBNull(18)?null:reader.GetString(18),surfaceAssetId=reader.IsDBNull(19)?(Guid?)null:reader.GetGuid(19)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(rows);
});

app.MapGet("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/comments",async(Guid operationId,Guid materialId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ReadMaterials",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var command=db.CreateCommand("""
        SELECT c.id,COALESCE(a.name,c.author::text,'Former member'),c.body,c.created_at
        FROM astatradon.black_ops_material_comments c
        JOIN astatradon.black_ops_operation_members viewer ON viewer.operation=c.operation AND viewer.account=$3
        LEFT JOIN astatradon.accounts a ON a.id=c.author
        WHERE c.operation=$1 AND c.material=$2
        ORDER BY c.created_at,c.id LIMIT 200
        """);Add(command,operationId,materialId,actor.Value);await using var reader=await command.ExecuteReaderAsync(ct);var rows=new List<object>();
    while(await reader.ReadAsync(ct))rows.Add(new{id=reader.GetGuid(0),author=reader.GetString(1),body=reader.GetString(2),createdAt=reader.GetDateTime(3)});
    await reader.DisposeAsync();await using(var check=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_materials m JOIN astatradon.black_ops_operation_members viewer ON viewer.operation=m.operation AND viewer.account=$3 WHERE m.operation=$1 AND m.id=$2)")){Add(check,operationId,materialId,actor.Value);if(await check.ExecuteScalarAsync(ct) is not true)return Results.NotFound();}
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(rows);
});

app.MapPost("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/comments",async(Guid operationId,Guid materialId,HttpContext ctx,BlackOperationsMaterialCommentRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"SubmitMaterials",ct))return Results.StatusCode(403);
    var body=request.Body?.Trim();if(string.IsNullOrWhiteSpace(body)||body.Length>3000)return Results.BadRequest(new{error="Comment must contain 1 to 3000 characters."});
    var commentId=Guid.NewGuid();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var lockOperation=new NpgsqlCommand("SELECT id FROM astatradon.black_ops_operations WHERE id=$1 FOR UPDATE",connection,transaction)){Add(lockOperation,operationId);if(await lockOperation.ExecuteScalarAsync(ct) is not Guid)return Results.NotFound();}
    await using(var insert=new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_material_comments(id,operation,material,author,body)
        SELECT $1,$2,x.id,$3,$4 FROM astatradon.black_ops_operation_materials x
        JOIN astatradon.black_ops_operation_members m ON m.operation=x.operation AND m.account=$3
        JOIN astatradon.black_ops_operations o ON o.id=x.operation AND o.status<>'closed'
        WHERE x.operation=$2 AND x.id=$5
        """,connection,transaction)){Add(insert,commentId,operationId,actor.Value,body,materialId);if(await insert.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(403);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'material_comment_added',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{materialId:D} · comment {commentId:D}");await audit.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.Created($"/black-ops/operations/{operationId:D}/materials/{materialId:D}/comments",new{id=commentId,author=actor.Value,body,createdAt=DateTimeOffset.UtcNow});
});

app.MapGet("/black-ops/operations/{operationId:guid}/retention-reviews",async(Guid operationId,DateTimeOffset? afterTime,Guid? afterId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReadMaterials",ct))return Results.StatusCode(403);
    if(afterTime.HasValue!=afterId.HasValue || afterId==Guid.Empty)return Results.BadRequest(new{error="invalid_retention_cursor"});
    await using var connection=await db.OpenConnectionAsync(ct);
    await using var snapshot=await connection.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
    await using(var member=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)",connection,snapshot)){
        Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);
    }
    await using var query=new NpgsqlCommand("""
        SELECT m.id,m.title,r.review_due_at,r.reason
        FROM astatradon.black_ops_material_retention r
        JOIN astatradon.black_ops_operation_materials m ON m.id=r.material
        JOIN astatradon.black_ops_operation_members member ON member.operation=m.operation AND member.account=$2
        WHERE m.operation=$1 AND NOT r.legal_hold AND r.review_due_at<=now()
          AND ($3::timestamptz IS NULL OR (r.review_due_at,m.id)>($3::timestamptz,$4::uuid))
        ORDER BY r.review_due_at,m.id LIMIT 301
        """,connection,snapshot);
    Add(query,operationId,actor.Value,(object?)afterTime?.ToUniversalTime()??DBNull.Value,(object?)afterId??DBNull.Value);await using var reader=await query.ExecuteReaderAsync(ct);
    var items=new List<object>();while(await reader.ReadAsync(ct))items.Add(new{materialId=reader.GetGuid(0),title=reader.GetString(1),reviewDueAt=reader.GetFieldValue<DateTimeOffset>(2),reason=reader.GetString(3)});
    await reader.DisposeAsync();
    await using var missing=new NpgsqlCommand("""
        SELECT count(*) FILTER (WHERE r.material IS NULL),
               count(*) FILTER (WHERE r.legal_hold),
               count(*) FILTER (WHERE NOT r.legal_hold AND r.review_due_at<=now()),
               count(*) FILTER (WHERE NOT r.legal_hold AND r.review_due_at>now())
        FROM astatradon.black_ops_operation_materials m
        JOIN astatradon.black_ops_operation_members member ON member.operation=m.operation AND member.account=$2
        LEFT JOIN astatradon.black_ops_material_retention r ON r.material=m.id
        WHERE m.operation=$1
        """,connection,snapshot);
    Add(missing,operationId,actor.Value);
    await using var counts=await missing.ExecuteReaderAsync(ct);
    await counts.ReadAsync(ct);
    var unconfigured=counts.GetInt64(0);var held=counts.GetInt64(1);
    var due=counts.GetInt64(2);var scheduled=counts.GetInt64(3);
    await counts.DisposeAsync();
    await snapshot.CommitAsync(ct);
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{items=items.Take(300),truncated=items.Count>300,unconfigured,held,due,scheduled});
});
app.MapGet("/black-ops/operations/{operationId:guid}/retention-unconfigured",async(Guid operationId,Guid? afterId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReadMaterials",ct))return Results.StatusCode(403);
    if(afterId==Guid.Empty)return Results.BadRequest(new{error="invalid_retention_cursor"});
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){
        Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);
    }
    await using var query=db.CreateCommand("""
        SELECT m.id,m.title FROM astatradon.black_ops_operation_materials m
        JOIN astatradon.black_ops_operation_members member ON member.operation=m.operation AND member.account=$2
        LEFT JOIN astatradon.black_ops_material_retention r ON r.material=m.id
        WHERE m.operation=$1 AND r.material IS NULL AND ($3::uuid IS NULL OR m.id>$3::uuid)
        ORDER BY m.id LIMIT 301
        """);
    Add(query,operationId,actor.Value,(object?)afterId??DBNull.Value);
    await using var reader=await query.ExecuteReaderAsync(ct);
    var items=new List<object>();while(await reader.ReadAsync(ct))items.Add(new{materialId=reader.GetGuid(0),title=reader.GetString(1)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{items=items.Take(300),truncated=items.Count>300});
});
app.MapGet("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/retention",async(Guid operationId,Guid materialId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReadMaterials",ct))return Results.StatusCode(403);
    await using var query=db.CreateCommand("""
        SELECT r.review_due_at,r.legal_hold,r.reason,r.updated_at,r.updated_by
        FROM astatradon.black_ops_operation_materials m
        JOIN astatradon.black_ops_operation_members member ON member.operation=m.operation AND member.account=$3
        LEFT JOIN astatradon.black_ops_material_retention r ON r.material=m.id
        WHERE m.operation=$1 AND m.id=$2
        """);
    Add(query,operationId,materialId,actor.Value);
    await using var reader=await query.ExecuteReaderAsync(ct);
    if(!await reader.ReadAsync(ct))return Results.StatusCode(403);
    ctx.Response.Headers.CacheControl="no-store";
    if(reader.IsDBNull(0))return Results.Ok(new{configured=false});
    var due=reader.GetFieldValue<DateTimeOffset>(0);var hold=reader.GetBoolean(1);
    return Results.Ok(new{configured=true,reviewDueAt=due,legalHold=hold,reason=reader.GetString(2),updatedAt=reader.GetFieldValue<DateTimeOffset>(3),updatedBy=reader.GetGuid(4),reviewDue=!hold&&due<=DateTimeOffset.UtcNow});
});

app.MapPut("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/retention",async(Guid operationId,Guid materialId,HttpContext ctx,BlackOperationsRetentionRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReviewMaterials",ct))return Results.StatusCode(403);
    var reason=request.Reason?.Trim();
    if(reason is null||reason.Length is <8 or >800||request.ReviewDueAt==default)
        return Results.BadRequest(new{error="invalid_retention_review"});
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var check=new NpgsqlCommand("""
        SELECT m.id FROM astatradon.black_ops_operation_materials m
        JOIN astatradon.black_ops_operations o ON o.id=m.operation
        JOIN astatradon.black_ops_operation_members member ON member.operation=o.id AND member.account=$3 AND member.member_role='lead'
        WHERE m.operation=$1 AND m.id=$2 FOR UPDATE OF m,o
        """,connection,transaction)){
        Add(check,operationId,materialId,actor.Value);
        if(await check.ExecuteScalarAsync(ct) is not Guid)return Results.StatusCode(403);
    }
    await using(var currentHold=new NpgsqlCommand("SELECT legal_hold,updated_at FROM astatradon.black_ops_material_retention WHERE material=$1",connection,transaction)){
        Add(currentHold,materialId);
        await using var holdReader=await currentHold.ExecuteReaderAsync(ct);
        if(await holdReader.ReadAsync(ct))
        {
            if(holdReader.GetBoolean(0) && !request.LegalHold && !request.ConfirmHoldRelease)
                return Results.Conflict(new{error="legal_hold_release_confirmation_required"});
            if(request.ExpectedUpdatedAt is null || request.ExpectedUpdatedAt.Value.UtcDateTime!=holdReader.GetDateTime(1))
                return Results.Conflict(new{error="retention_changed_reload_required"});
        }
        else if(request.ExpectedUpdatedAt is not null)
            return Results.Conflict(new{error="retention_changed_reload_required"});
    }
    DateTimeOffset retentionUpdatedAt;
    await using(var update=new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_material_retention(material,review_due_at,legal_hold,reason,updated_by)
        VALUES($1,$2,$3,$4,$5) ON CONFLICT(material) DO UPDATE SET
        review_due_at=EXCLUDED.review_due_at,legal_hold=EXCLUDED.legal_hold,reason=EXCLUDED.reason,updated_by=EXCLUDED.updated_by,
        updated_at=greatest(clock_timestamp(),astatradon.black_ops_material_retention.updated_at+interval '1 microsecond')
        RETURNING updated_at
        """,connection,transaction)){
        Add(update,materialId,request.ReviewDueAt.ToUniversalTime(),request.LegalHold,reason,actor.Value);
        retentionUpdatedAt=new DateTimeOffset((DateTime)(await update.ExecuteScalarAsync(ct) ?? throw new InvalidOperationException("Missing retention version.")));
    }
    await BlackVaultCustody.AppendAsync(connection,transaction,materialId,"retention_updated",actor.Value,
        $"review {request.ReviewDueAt.ToUniversalTime():O} · hold {request.LegalHold} · {reason}",DateTimeOffset.UtcNow,ct);
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'material_retention_updated',$3)",connection,transaction)){
        Add(audit,operationId,actor.Value,$"{materialId:D} · review {request.ReviewDueAt:O} · hold {request.LegalHold} · {reason}");await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";
    return Results.Ok(new{materialId,reviewDueAt=request.ReviewDueAt,legalHold=request.LegalHold,updatedAt=retentionUpdatedAt});
});
app.MapGet("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/custody",async(Guid operationId,Guid materialId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ReadMaterials",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var command=db.CreateCommand("SELECT custody.sequence_no,custody.action,custody.actor,custody.detail,custody.occurred_at,custody.previous_hash,custody.event_hash FROM astatradon.black_ops_material_custody custody JOIN astatradon.black_ops_operation_materials material ON material.id=custody.material JOIN astatradon.black_ops_operation_members viewer ON viewer.operation=material.operation AND viewer.account=$3 WHERE material.operation=$1 AND material.id=$2 ORDER BY custody.sequence_no LIMIT 10001");Add(command,operationId,materialId,actor.Value);await using var reader=await command.ExecuteReaderAsync(ct);var events=new List<BlackVaultCustody.CustodyEvent>();while(await reader.ReadAsync(ct))events.Add(new(reader.GetInt32(0),reader.GetString(1),reader.GetGuid(2),reader.GetString(3),reader.GetFieldValue<DateTimeOffset>(4),reader.GetString(5),reader.GetString(6)));
    if(events.Count>10000)return Results.StatusCode(413);if(events.Count==0)return Results.NotFound();ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{materialId,verified=BlackVaultCustody.Verify(materialId,events),events=events.Select(item=>new{item.Sequence,item.Action,item.ActorId,item.Detail,item.OccurredAt,item.PreviousHash,item.EventHash})});
});

app.MapGet("/black-ops/vault/key-usage",async(HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ManageOperations",ct))return Results.StatusCode(403);
    if(!BlackVaultKeyRing.TryLoad(cfg,out var loadedKeyRing)||loadedKeyRing is null)return Results.StatusCode(503);
    using var keyRing=loadedKeyRing;
    var counts=new Dictionary<string,int>(StringComparer.Ordinal);
    await using(var query=db.CreateCommand("SELECT key_id,count(*)::int FROM astatradon.black_ops_material_files GROUP BY key_id"))
    await using(var reader=await query.ExecuteReaderAsync(ct))while(await reader.ReadAsync(ct))counts[reader.GetString(0)]=reader.GetInt32(1);
    var keyIds=keyRing.KeyIds.Concat(counts.Keys).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).Select(keyId=>new{keyId,configured=keyRing.TryGetKey(keyId,out _),active=string.Equals(keyId,keyRing.ActiveKeyId,StringComparison.Ordinal),fileCount=counts.GetValueOrDefault(keyId)}).ToArray();
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{activeKeyId=keyRing.ActiveKeyId,keys=keyIds});
});

app.MapPost("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/file",async(Guid operationId,Guid materialId,HttpContext ctx,BlackOperationsMaterialFileRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"SubmitMaterials",ct))return Results.StatusCode(403);
    if(!BlackVaultKeyRing.TryLoad(cfg,out var loadedKeyRing)||loadedKeyRing is null)return Results.StatusCode(503);
    using var keyRing=loadedKeyRing;
    var fileName=request.FileName?.Trim();
    if(!AstatRadon.Core.Tools.EvidenceFileName.IsValid(fileName)||string.IsNullOrWhiteSpace(request.ContentBase64)||request.ContentBase64.Length>2_097_152)return Results.BadRequest(new{error="invalid_black_vault_file"});
    byte[] plaintext;try{plaintext=Convert.FromBase64String(request.ContentBase64);}catch(FormatException){return Results.BadRequest(new{error="invalid_black_vault_file"});}
    if(plaintext.Length is <1 or >1_572_864){CryptographicOperations.ZeroMemory(plaintext);return Results.BadRequest(new{error="black_vault_file_size_limit"});}
    var digest=Convert.ToHexString(SHA256.HashData(plaintext));
    if(string.IsNullOrWhiteSpace(request.Sha256)||!string.Equals(request.Sha256.Trim(),digest,StringComparison.OrdinalIgnoreCase)){CryptographicOperations.ZeroMemory(plaintext);return Results.BadRequest(new{error="black_vault_sha256_mismatch"});}
    BlackVaultEncryption.EncryptedPayload encryptedName,encryptedContent;
    var nameBytes=Encoding.UTF8.GetBytes(fileName!);
    try{
        encryptedName=BlackVaultEncryption.Encrypt(nameBytes,keyRing.ActiveKey.Span,materialId,"filename");
        encryptedContent=BlackVaultEncryption.Encrypt(plaintext,keyRing.ActiveKey.Span,materialId,"content");
    }finally{CryptographicOperations.ZeroMemory(plaintext);CryptographicOperations.ZeroMemory(nameBytes);}
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var operationLock=new NpgsqlCommand("SELECT id FROM astatradon.black_ops_operations WHERE id=$1 AND status<>'closed' FOR UPDATE",connection,transaction)){
        Add(operationLock,operationId);
        if(await operationLock.ExecuteScalarAsync(ct) is not Guid)return Results.StatusCode(409);
    }
    await using(var store=new NpgsqlCommand(""" INSERT INTO astatradon.black_ops_material_files(material,format_version,key_id,filename_nonce,filename_ciphertext,filename_tag,content_nonce,content_ciphertext,content_tag,plaintext_sha256,plaintext_bytes,created_by) SELECT item.id,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$2 FROM astatradon.black_ops_operation_materials item JOIN astatradon.black_ops_operations operation ON operation.id=item.operation AND operation.status<>'closed' JOIN astatradon.black_ops_operation_members member ON member.operation=item.operation AND member.account=$2 WHERE item.id=$1 AND item.operation=$3 AND (item.sha256 IS NULL OR lower(item.sha256)=lower($14)) ON CONFLICT(material) DO NOTHING""",connection,transaction)){
        Add(store,materialId,actor.Value,operationId,BlackVaultEncryption.FormatVersion,keyRing.ActiveKeyId,encryptedName.Nonce,encryptedName.Ciphertext,encryptedName.Tag,encryptedContent.Nonce,encryptedContent.Ciphertext,encryptedContent.Tag,digest,plaintext.Length,digest);
        if(await store.ExecuteNonQueryAsync(ct)!=1){await transaction.RollbackAsync(ct);return Results.StatusCode(409);}
    }
    await BlackVaultCustody.AppendAsync(connection,transaction,materialId,"file_attached",actor.Value,$"key {keyRing.ActiveKeyId} · SHA-256 {digest} · {plaintext.Length} bytes",DateTimeOffset.UtcNow,ct);
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'material_file_attached',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{materialId:D} · key {keyRing.ActiveKeyId} · SHA-256 {digest} · {plaintext.Length} bytes");await audit.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.Created($"/black-ops/operations/{operationId:D}/materials/{materialId:D}/file",new{materialId,sha256=digest,bytes=plaintext.Length,encryptionKeyId=keyRing.ActiveKeyId,encryptedAtRest=true});
});

app.MapGet("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/file",async(Guid operationId,Guid materialId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ReadMaterials",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    byte version;string keyId;byte[] nameNonce,nameCiphertext,nameTag,contentNonce,contentCiphertext,contentTag;string expectedHash;int expectedBytes;
    await using(var query=db.CreateCommand("SELECT file.format_version,file.key_id,file.filename_nonce,file.filename_ciphertext,file.filename_tag,file.content_nonce,file.content_ciphertext,file.content_tag,file.plaintext_sha256,file.plaintext_bytes FROM astatradon.black_ops_material_files file JOIN astatradon.black_ops_operation_materials item ON item.id=file.material WHERE item.operation=$1 AND item.id=$2")){
        Add(query,operationId,materialId);await using var reader=await query.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.NotFound();version=checked((byte)reader.GetInt16(0));keyId=reader.GetString(1);nameNonce=reader.GetFieldValue<byte[]>(2);nameCiphertext=reader.GetFieldValue<byte[]>(3);nameTag=reader.GetFieldValue<byte[]>(4);contentNonce=reader.GetFieldValue<byte[]>(5);contentCiphertext=reader.GetFieldValue<byte[]>(6);contentTag=reader.GetFieldValue<byte[]>(7);expectedHash=reader.GetString(8);expectedBytes=reader.GetInt32(9);
    }
    if(!BlackVaultKeyRing.TryLoad(cfg,out var loadedKeyRing)||loadedKeyRing is null)return Results.StatusCode(503);
    using var keyRing=loadedKeyRing;
    if(!keyRing.TryGetKey(keyId,out var vaultKey))return Results.StatusCode(503);
    byte[] plainName=[];byte[] plainContent=[];
    try{
        plainName=BlackVaultEncryption.Decrypt(new(version,"filename",nameNonce,nameCiphertext,nameTag),vaultKey.Span,materialId,"filename");
        plainContent=BlackVaultEncryption.Decrypt(new(version,"content",contentNonce,contentCiphertext,contentTag),vaultKey.Span,materialId,"content");
        var actualHash=Convert.ToHexString(SHA256.HashData(plainContent));
        if(plainContent.Length!=expectedBytes||!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(actualHash),Encoding.ASCII.GetBytes(expectedHash)))return Results.StatusCode(503);
        await using(var auditConnection=await db.OpenConnectionAsync(ct))
        await using(var auditTransaction=await auditConnection.BeginTransactionAsync(ct)){
            await BlackVaultCustody.AppendAsync(auditConnection,auditTransaction,materialId,"file_downloaded",actor.Value,$"key {keyId} · SHA-256 {actualHash} · {plainContent.Length} bytes",DateTimeOffset.UtcNow,ct);
            await using var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'material_file_downloaded',$3)",auditConnection,auditTransaction);
            Add(audit,operationId,actor.Value,$"{materialId:D} · SHA-256 {actualHash} · {plainContent.Length} bytes");await audit.ExecuteNonQueryAsync(ct);
            await auditTransaction.CommitAsync(ct);
        }
        ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{materialId,fileName=Encoding.UTF8.GetString(plainName),contentBase64=Convert.ToBase64String(plainContent),sha256=actualHash,bytes=plainContent.Length});
    }catch(CryptographicException){return Results.StatusCode(503);}
    finally{CryptographicOperations.ZeroMemory(plainName);CryptographicOperations.ZeroMemory(plainContent);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/file/rekey",async(Guid operationId,Guid materialId,HttpContext ctx,BlackOperationsMaterialFileRekeyRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var reason=request.Reason?.Trim();if(reason is null||reason.Length is <8 or >800)return Results.BadRequest(new{error="invalid_black_vault_rekey_reason"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ReviewMaterials",ct))return Results.StatusCode(403);
    if(!BlackVaultKeyRing.TryLoad(cfg,out var loadedKeyRing)||loadedKeyRing is null)return Results.StatusCode(503);
    using var keyRing=loadedKeyRing;
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    byte version;string previousKeyId;byte[] nameNonce,nameCiphertext,nameTag,contentNonce,contentCiphertext,contentTag;string expectedHash;int expectedBytes;
    await using(var query=new NpgsqlCommand(""" SELECT file.format_version,file.key_id,file.filename_nonce,file.filename_ciphertext,file.filename_tag,file.content_nonce,file.content_ciphertext,file.content_tag,file.plaintext_sha256,file.plaintext_bytes FROM astatradon.black_ops_material_files file JOIN astatradon.black_ops_operation_materials item ON item.id=file.material JOIN astatradon.black_ops_operations operation ON operation.id=item.operation AND operation.status<>'closed' JOIN astatradon.black_ops_operation_members member ON member.operation=item.operation AND member.account=$3 AND member.member_role='lead' WHERE item.operation=$1 AND item.id=$2 FOR UPDATE OF item,operation,file """,connection,transaction)){
        Add(query,operationId,materialId,actor.Value);await using var reader=await query.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.StatusCode(403);version=checked((byte)reader.GetInt16(0));previousKeyId=reader.GetString(1);nameNonce=reader.GetFieldValue<byte[]>(2);nameCiphertext=reader.GetFieldValue<byte[]>(3);nameTag=reader.GetFieldValue<byte[]>(4);contentNonce=reader.GetFieldValue<byte[]>(5);contentCiphertext=reader.GetFieldValue<byte[]>(6);contentTag=reader.GetFieldValue<byte[]>(7);expectedHash=reader.GetString(8);expectedBytes=reader.GetInt32(9);
    }
    if(!keyRing.TryGetKey(previousKeyId,out var previousKey))return Results.StatusCode(503);
    byte[] plainName=[];byte[] plainContent=[];BlackVaultEncryption.EncryptedPayload encryptedName,encryptedContent;
    try{
        plainName=BlackVaultEncryption.Decrypt(new(version,"filename",nameNonce,nameCiphertext,nameTag),previousKey.Span,materialId,"filename");
        plainContent=BlackVaultEncryption.Decrypt(new(version,"content",contentNonce,contentCiphertext,contentTag),previousKey.Span,materialId,"content");
        var digest=Convert.ToHexString(SHA256.HashData(plainContent));
        if(plainContent.Length!=expectedBytes||!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(digest),Encoding.ASCII.GetBytes(expectedHash)))return Results.StatusCode(503);
        encryptedName=BlackVaultEncryption.Encrypt(plainName,keyRing.ActiveKey.Span,materialId,"filename");
        encryptedContent=BlackVaultEncryption.Encrypt(plainContent,keyRing.ActiveKey.Span,materialId,"content");
        await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_material_files SET format_version=$2,key_id=$3,filename_nonce=$4,filename_ciphertext=$5,filename_tag=$6,content_nonce=$7,content_ciphertext=$8,content_tag=$9 WHERE material=$1",connection,transaction)){Add(update,materialId,BlackVaultEncryption.FormatVersion,keyRing.ActiveKeyId,encryptedName.Nonce,encryptedName.Ciphertext,encryptedName.Tag,encryptedContent.Nonce,encryptedContent.Ciphertext,encryptedContent.Tag);await update.ExecuteNonQueryAsync(ct);}
        var detail=$"key {previousKeyId} → {keyRing.ActiveKeyId} · SHA-256 {digest} · {plainContent.Length} bytes · {reason}";
        await BlackVaultCustody.AppendAsync(connection,transaction,materialId,"file_rekeyed",actor.Value,detail,DateTimeOffset.UtcNow,ct);
        await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'material_file_rekeyed',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{materialId:D} · {detail}");await audit.ExecuteNonQueryAsync(ct);}
        await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{materialId,previousKeyId,encryptionKeyId=keyRing.ActiveKeyId,sha256=expectedHash,bytes=expectedBytes});
    }catch(CryptographicException){await transaction.RollbackAsync(ct);return Results.StatusCode(503);}
    finally{CryptographicOperations.ZeroMemory(plainName);CryptographicOperations.ZeroMemory(plainContent);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/materials",async(Guid operationId,HttpContext ctx,BlackOperationsMaterialRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var auth=ctx.Request.Headers.Authorization.ToString();if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    var title=request.Title?.Trim();var source=request.SourceLabel?.Trim();var reference=request.SourceReference?.Trim()??"";var summary=request.Summary?.Trim();var classification=request.Classification?.Trim().ToLowerInvariant();var hash=request.Sha256?.Trim();
    if(title is null||title.Length is <3 or >160||source is null||source.Length is <3 or >200||reference.Length>500||summary is null||summary.Length is <10 or >4000||request.Confidence is <1 or >5||classification is not("fact" or "hypothesis" or "lead")||(hash is not null&&(hash.Length!=64||!hash.All(Uri.IsHexDigit))))return Results.BadRequest(new{error="invalid_black_ops_material"});
    Guid? actorId=null;await using(var actor=db.CreateCommand("SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))")){Add(actor,Digest(auth[7..]));var value=await actor.ExecuteScalarAsync(ct);if(value is Guid id)actorId=id;}
    if(actorId is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,"SubmitMaterials",ct))return Results.StatusCode(403);
    var newMaterialId=Guid.NewGuid();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var insert=new NpgsqlCommand(""" INSERT INTO astatradon.black_ops_operation_materials(id,operation,title,source_label,source_reference,summary,confidence,classification,sha256,submitted_by) SELECT $1,o.id,$3,$4,$5,$6,$7,$8,$9,$2 FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$10 AND o.status<>'closed' """,connection,transaction)){Add(insert,newMaterialId,actorId.Value,title,source,reference,summary,request.Confidence,classification,(object?)hash??DBNull.Value,operationId);if(await insert.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(403);}
    if(request.SurfaceAssetId is Guid assetId)
    {
        await using var link=new NpgsqlCommand("""
            INSERT INTO astatradon.black_ops_material_assets(material,asset)
            SELECT $1,a.id FROM astatradon.black_ops_surface_assets a
            JOIN astatradon.black_ops_operations o ON o.id=a.operation AND o.status='active'
            WHERE a.id=$2 AND a.operation=$3
            AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,E'[,;\n]+') AS scopes(entry)
                       WHERE lower(trim(entry))=lower(a.scope_reference))
            FOR SHARE OF a,o
            """,connection,transaction);
        Add(link,newMaterialId,assetId,operationId);
        if(await link.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(403);
    }
    var submittedAt=DateTimeOffset.UtcNow;var custodyDetail=$"{classification} · confidence {request.Confidence} · source {source} · supplied sha256 {hash?.ToUpperInvariant()??"none"}";await BlackVaultCustody.AppendAsync(connection,transaction,newMaterialId,"submitted",actorId.Value,custodyDetail,submittedAt,ct);
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'material_submitted',$3)",connection,transaction)){Add(audit,operationId,actorId.Value,$"{newMaterialId:D} · {classification} · confidence {request.Confidence} · source {source}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Created($"/black-ops/operations/{operationId:D}/materials",new{id=newMaterialId,reviewStatus="pending",custody="recorded"});
});

app.MapGet("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/transfers", async (
    Guid operationId, Guid materialId, HttpContext ctx, CancellationToken ct) =>
{
    if (db is null) return Results.StatusCode(503);
    int offset = 0;
    if (ctx.Request.Query.ContainsKey("offset") && (!int.TryParse(ctx.Request.Query["offset"], out offset) || offset < 0 || offset > 1000000))
        return Results.BadRequest(new { error = "invalid_transfer_offset" });
    bool cursorPaging = ctx.Request.Query["cursor"] == "true";
    Guid? afterId = null;
    if (cursorPaging && ctx.Request.Query.ContainsKey("offset")) return Results.BadRequest(new { error = "invalid_transfer_cursor" });
    if (ctx.Request.Query.TryGetValue("afterId", out var cursor))
    {
        if (!cursorPaging || cursor.Count != 1 || !Guid.TryParse(cursor, out var parsed) || parsed == Guid.Empty)
            return Results.BadRequest(new { error = "invalid_transfer_cursor" });
        afterId = parsed;
    }
    var actor = await SignedInAccountId(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, actor.Value, "ReadMaterials", ct)) return Results.StatusCode(403);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    await using (var membership = new NpgsqlCommand("""
        SELECT material.id FROM astatradon.black_ops_operation_materials material
        JOIN astatradon.black_ops_operation_members member ON member.operation=material.operation AND member.account=$3
        WHERE material.operation=$1 AND material.id=$2 FOR SHARE OF material,member
        """, connection, transaction))
    {
        Add(membership, operationId, materialId, actor.Value);
        if (await membership.ExecuteScalarAsync(ct) is null) return Results.StatusCode(403);
    }
    if (afterId is Guid anchor)
    {
        await using var check = new NpgsqlCommand("""
            SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_material_transfers t
            JOIN astatradon.black_ops_operation_members member ON member.operation=t.destination_operation AND member.account=$3
            WHERE t.source_operation=$1 AND t.source_material=$2 AND t.destination_material=$4)
            """, connection, transaction);
        Add(check, operationId, materialId, actor.Value, anchor);
        if (await check.ExecuteScalarAsync(ct) is not true) return Results.Conflict(new { error = "transfer_cursor_expired" });
    }
    await using var command = new NpgsqlCommand("""
        SELECT t.destination_operation,t.destination_material,t.reason,t.created_at,m.review_status,m.review_reason,m.reviewed_at
        FROM astatradon.black_ops_material_transfers t
        JOIN astatradon.black_ops_operation_members member ON member.operation=t.destination_operation AND member.account=$3
        JOIN astatradon.black_ops_operation_materials m ON m.id=t.destination_material AND m.operation=t.destination_operation
        WHERE t.source_operation=$1 AND t.source_material=$2 AND ($5::uuid IS NULL OR (t.created_at,t.destination_material) <
          (SELECT anchor.created_at,anchor.destination_material FROM astatradon.black_ops_material_transfers anchor
           WHERE anchor.source_operation=$1 AND anchor.source_material=$2 AND anchor.destination_material=$5))
        ORDER BY t.created_at DESC,t.destination_material DESC LIMIT 200 OFFSET $4
        """, connection, transaction);
    Add(command, operationId, materialId, actor.Value, offset);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Uuid, Value=(object?)afterId ?? DBNull.Value });
    var rows = new List<object>();
    await using (var reader = await command.ExecuteReaderAsync(ct))
        while (await reader.ReadAsync(ct))
            rows.Add(new { destinationOperation = reader.GetGuid(0), destinationMaterial = reader.GetGuid(1),
                reason = reader.GetString(2), createdAt = reader.GetDateTime(3), reviewStatus = reader.GetString(4),
                reviewReason = reader.IsDBNull(5) ? null : reader.GetString(5),
                reviewedAt = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6) });
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(rows);
});

app.MapPost("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/transfer", async (
    Guid operationId, Guid materialId, HttpContext ctx, BlackOperationsTransferRequest request, CancellationToken ct) =>
{
    if (db is null) return Results.StatusCode(503);
    var reason = request.Reason?.Trim();
    if (request.DestinationOperation == Guid.Empty || request.DestinationOperation == operationId ||
        reason is null || reason.Length is < 8 or > 500 || reason.Any(char.IsControl)) return Results.BadRequest(new { error = "invalid_transfer" });
    var actor = await SignedInAccountId(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, actor.Value, "ReadMaterials", ct) ||
        !await BlackOperationsPermissions.HasAsync(db, ctx, actor.Value, "SubmitMaterials", ct)) return Results.StatusCode(403);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    // Lock operations in a stable order to serialize transfers with lifecycle changes.
    // Attachment transfer is explicitly requested and re-encrypted for the destination material ID.
    using var transferKeys = request.IncludeAttachment && BlackVaultKeyRing.TryLoad(cfg, out var loadedTransferKeys) ? loadedTransferKeys : null;
    if (request.IncludeAttachment && transferKeys is null) return Results.StatusCode(503);
    await using (var membership = new NpgsqlCommand("""
        SELECT o.id,o.status FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$3
        WHERE o.id IN ($1,$2) ORDER BY o.id FOR SHARE OF o,m
        """, connection, transaction)) {
        Add(membership, operationId, request.DestinationOperation, actor.Value);
        await using var reader = await membership.ExecuteReaderAsync(ct);
        var count = 0; var destinationOpen = false;
        while (await reader.ReadAsync(ct)) {
            count++;
            if (reader.GetGuid(0) == request.DestinationOperation) destinationOpen = reader.GetString(1) != "closed";
        }
        if (count != 2 || !destinationOpen) return Results.StatusCode(403);
    }
    if (!await BlackVaultCustody.VerifyExistingAsync(connection, transaction, materialId, operationId, ct))
        return Results.Conflict(new { error = "source_custody_invalid" });
    var destination = Guid.NewGuid();
    await using (var insert = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_materials
            (id,operation,title,source_label,source_reference,summary,confidence,classification,sha256,submitted_by)
        SELECT $1,$2,title,source_label,source_reference,summary,confidence,classification,sha256,$3
        FROM astatradon.black_ops_operation_materials
        WHERE id=$4 AND operation=$5 AND review_status='accepted'
        ON CONFLICT DO NOTHING
        """, connection, transaction)) {
        Add(insert, destination, request.DestinationOperation, actor.Value, materialId, operationId);
        if (await insert.ExecuteNonQueryAsync(ct) != 1) return Results.Conflict(new { error = "accepted_source_required" });
    }
    await using (var link = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_material_transfers
          (destination_material,source_material,source_operation,destination_operation,transferred_by,reason)
        VALUES($1,$2,$3,$4,$5,$6) ON CONFLICT(source_material,destination_operation) DO NOTHING
        """, connection, transaction)) {
        Add(link, destination, materialId, operationId, request.DestinationOperation, actor.Value, reason);
        if (await link.ExecuteNonQueryAsync(ct) != 1) return Results.Conflict(new { error = "transfer_already_exists" });
    }
    await BlackVaultCustody.AppendAsync(connection, transaction, destination, "submitted", actor.Value,
        $"Transferred from operation {operationId:D}, material {materialId:D}; {reason}", DateTimeOffset.UtcNow, ct);
    if (request.IncludeAttachment)
    {
        byte[] nameNonce, nameCipher, nameTag, contentNonce, contentCipher, contentTag;
        string keyId, expectedHash;
        int version, expectedBytes;
        await using (var file = new NpgsqlCommand("""
            SELECT format_version,key_id,filename_nonce,filename_ciphertext,filename_tag,
                   content_nonce,content_ciphertext,content_tag,plaintext_sha256,plaintext_bytes
            FROM astatradon.black_ops_material_files WHERE material=$1 FOR SHARE
            """, connection, transaction))
        {
            Add(file, materialId);
            await using var reader = await file.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return Results.Conflict(new { error = "source_attachment_required" });
            version = reader.GetInt16(0); keyId = reader.GetString(1);
            nameNonce = reader.GetFieldValue<byte[]>(2); nameCipher = reader.GetFieldValue<byte[]>(3); nameTag = reader.GetFieldValue<byte[]>(4);
            contentNonce = reader.GetFieldValue<byte[]>(5); contentCipher = reader.GetFieldValue<byte[]>(6); contentTag = reader.GetFieldValue<byte[]>(7);
            expectedHash = reader.GetString(8); expectedBytes = reader.GetInt32(9);
        }
        if (!transferKeys!.TryGetKey(keyId, out var oldKey)) return Results.StatusCode(503);
        byte[] name = [], content = [];
        try
        {
            name = BlackVaultEncryption.Decrypt(new(version, "filename", nameNonce, nameCipher, nameTag), oldKey.Span, materialId, "filename");
            content = BlackVaultEncryption.Decrypt(new(version, "content", contentNonce, contentCipher, contentTag), oldKey.Span, materialId, "content");
            var digest = Convert.ToHexString(SHA256.HashData(content));
            if (content.Length != expectedBytes || !string.Equals(digest, expectedHash, StringComparison.Ordinal))
                return Results.StatusCode(503);
            var encryptedName = BlackVaultEncryption.Encrypt(name, transferKeys.ActiveKey.Span, destination, "filename");
            var encryptedContent = BlackVaultEncryption.Encrypt(content, transferKeys.ActiveKey.Span, destination, "content");
            await using var save = new NpgsqlCommand("""
                INSERT INTO astatradon.black_ops_material_files
                (material,format_version,key_id,filename_nonce,filename_ciphertext,filename_tag,content_nonce,content_ciphertext,content_tag,plaintext_sha256,plaintext_bytes,created_by)
                VALUES($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12)
                """, connection, transaction);
            Add(save, destination, BlackVaultEncryption.FormatVersion, transferKeys.ActiveKeyId, encryptedName.Nonce,
                encryptedName.Ciphertext, encryptedName.Tag, encryptedContent.Nonce, encryptedContent.Ciphertext,
                encryptedContent.Tag, digest, content.Length, actor.Value);
            await save.ExecuteNonQueryAsync(ct);
            await BlackVaultCustody.AppendAsync(connection, transaction, destination, "file_attached", actor.Value,
                $"Transferred attachment · SHA-256 {digest} · {content.Length} bytes", DateTimeOffset.UtcNow, ct);
        }
        catch (CryptographicException) { return Results.StatusCode(503); }
        finally { CryptographicOperations.ZeroMemory(name); CryptographicOperations.ZeroMemory(content); }
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$3,'material_transferred',$4),($2,$3,'material_received',$4)
        """, connection, transaction)) {
        Add(audit, operationId, request.DestinationOperation, actor.Value, $"{materialId:D} -> {destination:D} · {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Created($"/black-ops/operations/{request.DestinationOperation:D}/materials", new { id=destination, reviewStatus="pending" });
});

app.MapPost("/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/review",async(Guid operationId,Guid materialId,HttpContext ctx,BlackOperationsMaterialReviewRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var auth=ctx.Request.Headers.Authorization.ToString();if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();var decision=request.Decision?.Trim().ToLowerInvariant();var reason=request.Reason?.Trim();if(decision is not("accepted" or "rejected")||reason is null||reason.Length is <8 or >1000)return Results.BadRequest(new{error="invalid_material_review"});
    Guid? actorId=null;await using(var actor=db.CreateCommand("SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))")){Add(actor,Digest(auth[7..]));var value=await actor.ExecuteScalarAsync(ct);if(value is Guid id)actorId=id;}
    if(actorId is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,"ReviewMaterials",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);Guid submitter;
    await using(var check=new NpgsqlCommand(""" SELECT item.submitted_by FROM astatradon.black_ops_operation_materials item JOIN astatradon.black_ops_operations o ON o.id=item.operation AND o.status<>'closed' JOIN astatradon.black_ops_operation_members m ON m.operation=item.operation AND m.account=$3 AND m.member_role='lead' WHERE item.id=$1 AND item.operation=$2 AND item.review_status='pending' AND item.submitted_by<>$3 FOR UPDATE OF item,o """,connection,transaction)){Add(check,materialId,operationId,actorId.Value);var value=await check.ExecuteScalarAsync(ct);if(value is not Guid id)return Results.StatusCode(403);submitter=id;}
    await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_operation_materials SET review_status=$2,review_reason=$3,reviewed_by=$4,reviewed_at=now() WHERE id=$1",connection,transaction)){Add(update,materialId,decision,reason,actorId.Value);await update.ExecuteNonQueryAsync(ct);}
    var reviewedAt=DateTimeOffset.UtcNow;await BlackVaultCustody.AppendAsync(connection,transaction,materialId,decision,actorId.Value,$"submitted by {submitter:D} · {reason}",reviewedAt,ct);
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'material_reviewed',$3)",connection,transaction)){Add(audit,operationId,actorId.Value,$"{materialId:D} · {decision} · submitted by {submitter:D} · {reason}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Ok(new{id=materialId,reviewStatus=decision,custody="recorded"});
});

app.MapGet("/black-ops/operations/{operationId:guid}/matrix",async(Guid operationId,HttpContext ctx,CancellationToken ct)=>{
    int? pageOffset=null;
    if(ctx.Request.Query.ContainsKey("offset")){if(!int.TryParse(ctx.Request.Query["offset"],out var parsed)||parsed<0||parsed>1000000)return Results.BadRequest(new{error="invalid_matrix_offset"});pageOffset=parsed;}
    if(db is null)return Results.StatusCode(503);var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ReadMatrix",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var entityCommand=db.CreateCommand("SELECT id,label,kind,summary,classification,confidence,source_reference,created_at,review_status,review_reason,reviewed_by,reviewed_at FROM astatradon.black_ops_operation_entities WHERE operation=$1 ORDER BY created_at DESC,id LIMIT $2 OFFSET $3");Add(entityCommand,operationId);
    entityCommand.Parameters.Add(new Npgsql.NpgsqlParameter{NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Integer,Value=pageOffset.HasValue?(object)200:300});
    Add(entityCommand,pageOffset??0);await using var er=await entityCommand.ExecuteReaderAsync(ct);var entities=new List<object>();while(await er.ReadAsync(ct))entities.Add(new{id=er.GetGuid(0),label=er.GetString(1),kind=er.GetString(2),summary=er.GetString(3),classification=er.GetString(4),confidence=er.GetInt16(5),sourceReference=er.GetString(6),createdAt=er.GetDateTime(7),reviewStatus=er.GetString(8),reviewReason=er.GetString(9),reviewedBy=er.IsDBNull(10)?(Guid?)null:er.GetGuid(10),reviewedAt=er.IsDBNull(11)?(DateTime?)null:er.GetDateTime(11)});await er.CloseAsync();
    await using var linkCommand=db.CreateCommand("SELECT id,from_entity,to_entity,relation,explanation,classification,confidence,created_at,review_status,review_reason,reviewed_by,reviewed_at FROM astatradon.black_ops_operation_entity_links WHERE operation=$1 ORDER BY created_at DESC,id LIMIT $2 OFFSET $3");Add(linkCommand,operationId);
    linkCommand.Parameters.Add(new Npgsql.NpgsqlParameter{NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Integer,Value=pageOffset.HasValue?(object)200:500});
    Add(linkCommand,pageOffset??0);await using var lr=await linkCommand.ExecuteReaderAsync(ct);var links=new List<object>();while(await lr.ReadAsync(ct))links.Add(new{id=lr.GetGuid(0),fromEntity=lr.GetGuid(1),toEntity=lr.GetGuid(2),relation=lr.GetString(3),explanation=lr.GetString(4),classification=lr.GetString(5),confidence=lr.GetInt16(6),createdAt=lr.GetDateTime(7),reviewStatus=lr.GetString(8),reviewReason=lr.GetString(9),reviewedBy=lr.IsDBNull(10)?(Guid?)null:lr.GetGuid(10),reviewedAt=lr.IsDBNull(11)?(DateTime?)null:lr.GetDateTime(11)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{entities,links});
});

app.MapPost("/black-ops/operations/{operationId:guid}/matrix/entities",async(Guid operationId,HttpContext ctx,BlackOperationsEntityRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var label=request.Label?.Trim();var kind=request.Kind?.Trim().ToLowerInvariant();var summary=request.Summary?.Trim();var classification=request.Classification?.Trim().ToLowerInvariant();var source=request.SourceReference?.Trim()??"";if(label is null||label.Length is <2 or >180||kind is not("domain" or "ip" or "url" or "email" or "hash" or "account" or "other")||summary is null||summary.Length is <10 or >2000||classification is not("fact" or "hypothesis" or "lead")||request.Confidence is <1 or >5||source.Length>500)return Results.BadRequest(new{error="invalid_black_ops_entity"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"EditMatrix",ct))return Results.StatusCode(403);var id=Guid.NewGuid();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_entities(id,operation,label,kind,summary,classification,confidence,source_reference,created_by) SELECT $1,o.id,$3,$4,$5,$6,$7,$8,$2 FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$9 AND o.status<>'closed'",connection,transaction)){Add(insert,id,actor.Value,label,kind,summary,classification,request.Confidence,source,operationId);if(await insert.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(403);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'matrix_entity_added',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{id:D} · {kind} · {classification}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Created($"/black-ops/operations/{operationId:D}/matrix",new{id});
});

app.MapPost("/black-ops/operations/{operationId:guid}/matrix/entities/{entityId:guid}/review",async(Guid operationId,Guid entityId,HttpContext ctx,BlackOperationsEntityReviewRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var decision=request.Decision?.Trim().ToLowerInvariant();var reason=request.Reason?.Trim();if(decision is not("accepted" or "rejected")||reason is null||reason.Length is <8 or >1000)return Results.BadRequest(new{error="invalid_matrix_entity_review"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReviewMatrix",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);Guid submitter;
    await using(var check=new NpgsqlCommand("SELECT e.created_by FROM astatradon.black_ops_operation_entities e JOIN astatradon.black_ops_operations o ON o.id=e.operation AND o.status<>'closed' JOIN astatradon.black_ops_operation_members m ON m.operation=e.operation AND m.account=$3 WHERE e.id=$1 AND e.operation=$2 AND e.review_status='pending' AND e.created_by<>$3 FOR UPDATE OF e,o",connection,transaction)){Add(check,entityId,operationId,actor.Value);var value=await check.ExecuteScalarAsync(ct);if(value is not Guid id)return Results.StatusCode(403);submitter=id;}
    await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_operation_entities SET review_status=$2,review_reason=$3,reviewed_by=$4,reviewed_at=now() WHERE id=$1 AND operation=$5 AND review_status='pending'",connection,transaction)){Add(update,entityId,decision,reason,actor.Value,operationId);if(await update.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(409);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'matrix_entity_reviewed',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{entityId:D} · {decision} · submitted by {submitter:D} · {reason}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Ok(new{id=entityId,reviewStatus=decision});
});

app.MapPost("/black-ops/operations/{operationId:guid}/matrix/links",async(Guid operationId,HttpContext ctx,BlackOperationsEntityLinkRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var relation=request.Relation?.Trim();var explanation=request.Explanation?.Trim();var classification=request.Classification?.Trim().ToLowerInvariant();if(request.FromEntity==Guid.Empty||request.ToEntity==Guid.Empty||request.FromEntity==request.ToEntity||relation is null||relation.Length is <3 or >120||explanation is null||explanation.Length is <10 or >1000||classification is not("fact" or "hypothesis" or "lead")||request.Confidence is <1 or >5)return Results.BadRequest(new{error="invalid_black_ops_link"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"EditMatrix",ct))return Results.StatusCode(403);var id=Guid.NewGuid();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_entity_links(id,operation,from_entity,to_entity,relation,explanation,classification,confidence,created_by) SELECT $1,o.id,$3,$4,$5,$6,$7,$8,$2 FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$9 AND o.status<>'closed' AND EXISTS(SELECT 1 FROM astatradon.black_ops_operation_entities e WHERE e.operation=o.id AND e.id=$3) AND EXISTS(SELECT 1 FROM astatradon.black_ops_operation_entities e WHERE e.operation=o.id AND e.id=$4)",connection,transaction)){Add(insert,id,actor.Value,request.FromEntity,request.ToEntity,relation,explanation,classification,request.Confidence,operationId);if(await insert.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(403);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'matrix_link_added',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{request.FromEntity:D} → {request.ToEntity:D} · {relation} · {classification}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Created($"/black-ops/operations/{operationId:D}/matrix",new{id});
});

app.MapPost("/black-ops/operations/{operationId:guid}/matrix/links/{linkId:guid}/review",async(Guid operationId,Guid linkId,HttpContext ctx,BlackOperationsEntityReviewRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var decision=request.Decision?.Trim().ToLowerInvariant();var reason=request.Reason?.Trim();if(decision is not("accepted" or "rejected")||reason is null||reason.Length is <8 or >1000)return Results.BadRequest(new{error="invalid_matrix_link_review"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReviewMatrix",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);Guid submitter;
    await using(var check=new NpgsqlCommand("SELECT l.created_by FROM astatradon.black_ops_operation_entity_links l JOIN astatradon.black_ops_operations o ON o.id=l.operation AND o.status<>'closed' JOIN astatradon.black_ops_operation_members m ON m.operation=l.operation AND m.account=$3 WHERE l.id=$1 AND l.operation=$2 AND l.review_status='pending' AND l.created_by<>$3 FOR UPDATE OF l,o",connection,transaction)){Add(check,linkId,operationId,actor.Value);var value=await check.ExecuteScalarAsync(ct);if(value is not Guid id)return Results.StatusCode(403);submitter=id;}
    await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_operation_entity_links SET review_status=$2,review_reason=$3,reviewed_by=$4,reviewed_at=now() WHERE id=$1 AND operation=$5 AND review_status='pending'",connection,transaction)){Add(update,linkId,decision,reason,actor.Value,operationId);if(await update.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(409);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'matrix_link_reviewed',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{linkId:D} · {decision} · submitted by {submitter:D} · {reason}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Ok(new{id=linkId,reviewStatus=decision});
});

app.MapGet("/black-ops/operations/{operationId:guid}/surface",async(Guid operationId,HttpContext ctx,CancellationToken ct)=>{
    int? pageOffset=null;
    if(ctx.Request.Query.ContainsKey("offset")){if(!int.TryParse(ctx.Request.Query["offset"],out var parsed)||parsed<0||parsed>1000000)return Results.BadRequest(new{error="invalid_surface_offset"});pageOffset=parsed;}
    if(db is null)return Results.StatusCode(503);var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ReadSurface",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var command=db.CreateCommand("SELECT a.id,a.asset_type,a.identifier,a.details,a.scope_reference,a.classification,a.confidence,a.source_reference,a.created_at FROM astatradon.black_ops_surface_assets a JOIN astatradon.black_ops_operation_members viewer ON viewer.operation=a.operation AND viewer.account=$2 WHERE a.operation=$1 ORDER BY a.created_at DESC,a.id LIMIT $3 OFFSET $4");Add(command,operationId,actor.Value);command.Parameters.Add(new Npgsql.NpgsqlParameter{NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Integer,Value=pageOffset.HasValue?(object)200:500});command.Parameters.Add(new Npgsql.NpgsqlParameter{NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Integer,Value=pageOffset??0});await using var reader=await command.ExecuteReaderAsync(ct);var assets=new List<object>();while(await reader.ReadAsync(ct))assets.Add(new{id=reader.GetGuid(0),assetType=reader.GetString(1),identifier=reader.GetString(2),details=reader.GetString(3),scopeReference=reader.GetString(4),classification=reader.GetString(5),confidence=reader.GetInt16(6),sourceReference=reader.GetString(7),createdAt=reader.GetDateTime(8)});ctx.Response.Headers.CacheControl="no-store";return Results.Ok(assets);
});

app.MapPost("/black-ops/operations/{operationId:guid}/surface",async(Guid operationId,HttpContext ctx,BlackOperationsSurfaceAssetRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var assetType=request.AssetType?.Trim().ToLowerInvariant();var identifier=request.Identifier?.Trim();var details=request.Details?.Trim();var scope=request.ScopeReference?.Trim();var classification=request.Classification?.Trim().ToLowerInvariant();var source=request.SourceReference?.Trim()??"";
    if(assetType is not("domain" or "technology" or "service" or "certificate" or "configuration")||identifier is null||identifier.Length is <2 or >240||details is null||details.Length is <10 or >2000||scope is null||scope.Length is <2 or >500||classification is not("fact" or "hypothesis" or "lead")||request.Confidence is <1 or >5||source.Length>500)return Results.BadRequest(new{error="invalid_black_ops_surface_asset"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"EditSurface",ct))return Results.StatusCode(403);var id=Guid.NewGuid();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_surface_assets(id,operation,asset_type,identifier,details,scope_reference,classification,confidence,source_reference,created_by) SELECT $1,o.id,$3,$4,$5,$6,$7,$8,$9,$2 FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$10 AND o.status='active' AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,E'[,;\\n]+') AS scope_entries(scope_entry) WHERE lower(trim(scope_entry))=lower($6))",connection,transaction)){Add(insert,id,actor.Value,assetType,identifier,details,scope,classification,request.Confidence,source,operationId);if(await insert.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(403);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'surface_asset_added',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{id:D} · {assetType} · {classification} · declared scope {scope}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Created($"/black-ops/operations/{operationId:D}/surface",new{id});
});

app.MapMethods("/black-ops/operations/{operationId:guid}/surface/{assetId:guid}",["PATCH"],async(Guid operationId,Guid assetId,HttpContext ctx,BlackOperationsSurfaceAssetRevisionRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var details=request.Details?.Trim();var classification=request.Classification?.Trim().ToLowerInvariant();var source=request.SourceReference?.Trim()??"";
    if(details is null||details.Length is <10 or >2000||classification is not("fact" or "hypothesis" or "lead")||request.Confidence is <1 or >5||source.Length>500)return Results.BadRequest(new{error="invalid_black_ops_surface_revision"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"EditSurface",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    string previousDetails="",previousClassification="",previousSource="";short previousConfidence=0;
    await using(var current=new NpgsqlCommand("SELECT a.details,a.classification,a.confidence,a.source_reference FROM astatradon.black_ops_surface_assets a JOIN astatradon.black_ops_operations o ON o.id=a.operation AND o.status='active' JOIN astatradon.black_ops_operation_members m ON m.operation=a.operation AND m.account=$3 WHERE a.id=$1 AND a.operation=$2 AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,E'[,;\\n]+') AS scope_entries(scope_entry) WHERE lower(trim(scope_entry))=lower(a.scope_reference)) FOR UPDATE OF a,o",connection,transaction)){
        Add(current,assetId,operationId,actor.Value);await using var reader=await current.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.StatusCode(403);previousDetails=reader.GetString(0);previousClassification=reader.GetString(1);previousConfidence=reader.GetInt16(2);previousSource=reader.GetString(3);
    }
    await using(var revision=new NpgsqlCommand("INSERT INTO astatradon.black_ops_surface_asset_revisions(asset,operation,actor,previous_details,previous_classification,previous_confidence,previous_source_reference,details,classification,confidence,source_reference) VALUES($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11)",connection,transaction)){Add(revision,assetId,operationId,actor.Value,previousDetails,previousClassification,previousConfidence,previousSource,details,classification,request.Confidence,source);await revision.ExecuteNonQueryAsync(ct);}
    await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_surface_assets SET details=$2,classification=$3,confidence=$4,source_reference=$5 WHERE id=$1 AND operation=$6",connection,transaction)){Add(update,assetId,details,classification,request.Confidence,source,operationId);if(await update.ExecuteNonQueryAsync(ct)!=1)return Results.StatusCode(409);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'surface_asset_revised',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{assetId:D} · {previousClassification}/{previousConfidence} → {classification}/{request.Confidence} · revision saved");await audit.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);return Results.Ok(new{id=assetId,classification,confidence=request.Confidence});
});

app.MapGet("/black-ops/operations/{operationId:guid}/surface/{assetId:guid}/revisions",async(Guid operationId,Guid assetId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReadSurface",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_surface_assets a JOIN astatradon.black_ops_operation_members m ON m.operation=a.operation AND m.account=$3 WHERE a.id=$1 AND a.operation=$2)")){Add(member,assetId,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var command=db.CreateCommand("SELECT r.id,r.actor,r.previous_details,r.previous_classification,r.previous_confidence,r.previous_source_reference,r.details,r.classification,r.confidence,r.source_reference,r.created_at FROM astatradon.black_ops_surface_asset_revisions r JOIN astatradon.black_ops_operation_members viewer ON viewer.operation=r.operation AND viewer.account=$3 WHERE r.operation=$1 AND r.asset=$2 ORDER BY r.created_at,r.id LIMIT 200");Add(command,operationId,assetId,actor.Value);await using var reader=await command.ExecuteReaderAsync(ct);var revisions=new List<object>();while(await reader.ReadAsync(ct))revisions.Add(new{id=reader.GetInt64(0),actor=reader.GetGuid(1),previousDetails=reader.GetString(2),previousClassification=reader.GetString(3),previousConfidence=reader.GetInt16(4),previousSourceReference=reader.GetString(5),details=reader.GetString(6),classification=reader.GetString(7),confidence=reader.GetInt16(8),sourceReference=reader.GetString(9),createdAt=reader.GetDateTime(10)});ctx.Response.Headers.CacheControl="no-store";return Results.Ok(revisions);
});

app.MapPost("/black-ops/operations/{operationId:guid}/terminal-authorizations", async (Guid operationId, HttpContext ctx, BlackOperationsTerminalAuthorizationRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var requestedFingerprint = request.ScopeFingerprint;
    if (request.CommandKey is not ("help" or "pwd" or "ls" or "cat" or "sha256") || requestedFingerprint is null ||
        !Regex.IsMatch(requestedFingerprint, "^[A-Fa-f0-9]{64}$", RegexOptions.CultureInvariant))
        return Results.BadRequest(new { error = "invalid_local_terminal_authorization" });
    var actor = await SignedInAccountId(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, actor.Value, "UseTools", ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var fingerprint = requestedFingerprint.ToUpperInvariant();
    var declaredLocalScope = $"local-folder-sha256:{fingerprint}";
    await using (var membership = new NpgsqlCommand("SELECT o.id FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active' AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,E'[,;\\n]+') AS scope_entries(scope_entry) WHERE lower(trim(scope_entry))=lower($3)) FOR SHARE OF o,m", connection, transaction))
    {
        Add(membership, operationId, actor.Value, declaredLocalScope);
        if (await membership.ExecuteScalarAsync(ct) is not Guid)
            return Results.StatusCode(StatusCodes.Status403Forbidden);
    }
    var commandKey = request.CommandKey;
    await using (var audit = new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'terminal_command_authorized',$3)", connection, transaction))
    {
        Add(audit, operationId, actor.Value, $"Local read-only command {commandKey}; approved scope token {declaredLocalScope}. Server authorized the attempt; execution and results remain local.");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Created($"/black-ops/operations/{operationId:D}/terminal-authorizations", new { authorized = true, commandKey, scopeFingerprint = fingerprint });
});

app.MapPost("/black-ops/operations/{operationId:guid}/surface/{assetId:guid}/cpe-vulnerabilities",async(Guid operationId,Guid assetId,HttpContext ctx,BlackOperationsScopedCpeRequest request,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);if(!request.ConfirmedExternalLookup)return Results.BadRequest(new{error="external_lookup_confirmation_required"});
    string? cpe=null;await using(var asset=db.CreateCommand("SELECT a.identifier FROM astatradon.black_ops_surface_assets a JOIN astatradon.black_ops_operations o ON o.id=a.operation AND o.status='active' JOIN astatradon.black_ops_operation_members m ON m.operation=a.operation AND m.account=$3 WHERE a.id=$1 AND a.operation=$2 AND a.asset_type='technology' AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,E'[,;\\n]+') AS scope_entries(scope_entry) WHERE lower(trim(scope_entry))=lower(a.scope_reference))")){Add(asset,assetId,operationId,actor.Value);var value=await asset.ExecuteScalarAsync(ct);if(value is string storedCpe)cpe=storedCpe;}
    if(cpe is null)return Results.StatusCode(403);if(!NvdCpeName.TryNormalize(cpe,out var normalizedCpe))return Results.BadRequest(new{error="surface_asset_requires_exact_cpe"});
    if(!NvdCpeName.TryNormalize(request.ExpectedCpe,out var expectedCpe))return Results.BadRequest(new{error="expected_exact_cpe_required"});
    if(!string.Equals(normalizedCpe,expectedCpe,StringComparison.OrdinalIgnoreCase))return Results.Conflict(new{error="surface_asset_cpe_changed"}); if(!NvdResultWindow.IsValidRequestedIndex(request.StartIndex))return Results.BadRequest(new{error="invalid_nvd_start_index"});
    try{
        JsonElement payload;var cacheKey="scoped-nvd-cpe:"+normalizedCpe+":"+(request.StartIndex?.ToString(System.Globalization.CultureInfo.InvariantCulture)??"latest");
        if(!cache.TryGetValue<JsonElement>(cacheKey,out payload)){
            const int pageSize=20;var parameter="cpeName="+Uri.EscapeDataString(normalizedCpe)+"&isVulnerable&resultsPerPage="+pageSize;
            using var response=await clients.CreateClient("NvdIntel").GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?"+parameter,HttpCompletionOption.ResponseHeadersRead,ct);
            if((int)response.StatusCode==429)return Results.StatusCode(429);if(!response.IsSuccessStatusCode)return Results.StatusCode(503);
            var body=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(body is null)return Results.StatusCode(502);using var firstDocument=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=48});if(!NvdResultWindow.TryReadTotalResults(firstDocument.RootElement,out var totalResults))return Results.StatusCode(502);
            var latestPageStart=request.StartIndex??NvdResultWindow.StartIndex(totalResults,pageSize); if(latestPageStart>0 && latestPageStart>=totalResults)return Results.BadRequest(new{error="nvd_page_out_of_range"});JsonDocument page=firstDocument;
            if(latestPageStart>0){using var latestResponse=await clients.CreateClient("NvdIntel").GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?"+parameter+"&startIndex="+latestPageStart,HttpCompletionOption.ResponseHeadersRead,ct);if((int)latestResponse.StatusCode==429)return Results.StatusCode(429);if(!latestResponse.IsSuccessStatusCode)return Results.StatusCode(503);var latestBody=await ReadBoundedResponseAsync(latestResponse.Content,2_000_000,ct);if(latestBody is null)return Results.StatusCode(502);page=JsonDocument.Parse(latestBody,new JsonDocumentOptions{MaxDepth=48});}
            var records=new List<(string? Id,string? Published,string? Description,double? Score,string? Severity,NvdCvss.Assessment Assessment)>();var cveIds=new List<string>();if(page.RootElement.TryGetProperty("vulnerabilities",out var vulnerabilities))foreach(var item in vulnerabilities.EnumerateArray().Reverse().Take(pageSize)){
                if(!item.TryGetProperty("cve",out var cve))continue;var id=cve.TryGetProperty("id",out var idNode)?idNode.GetString():null;string? description=null;
                if(cve.TryGetProperty("descriptions",out var descriptions)&&descriptions.ValueKind==JsonValueKind.Array){var values=descriptions.EnumerateArray().ToArray();var selected=values.FirstOrDefault(x=>x.TryGetProperty("lang",out var lang)&&lang.GetString()=="en");if(selected.ValueKind!=JsonValueKind.Object)selected=values.FirstOrDefault(x=>x.ValueKind==JsonValueKind.Object);if(selected.ValueKind==JsonValueKind.Object&&selected.TryGetProperty("value",out var value))description=value.GetString();}
                var assessment = NvdCvss.ReadAssessment(cve); var score = assessment.Score; var severity = assessment.Severity;
                if(id is not null&&Regex.IsMatch(id,@"^CVE-\d{4}-\d{4,}$",RegexOptions.CultureInvariant))cveIds.Add(id);
                records.Add((id,cve.TryGetProperty("published",out var published)?published.GetString():null,description,score,severity,assessment));
            }
            if(!ReferenceEquals(page,firstDocument))page.Dispose();
            var epssByCve=new Dictionary<string,(double Score,double Percentile,string? Date)>(StringComparer.Ordinal);var epssStatus=cveIds.Count==0?"not_applicable":"unavailable";
            if(cveIds.Count>0)try{
                using var epssResponse=await clients.CreateClient("FirstEpss").GetAsync("https://api.first.org/data/v1/epss?cve="+Uri.EscapeDataString(string.Join(',',cveIds.Distinct(StringComparer.Ordinal).Take(20))),HttpCompletionOption.ResponseHeadersRead,ct);
                if(epssResponse.IsSuccessStatusCode){var epssBody=await ReadBoundedResponseAsync(epssResponse.Content,256_000,ct);if(epssBody is not null){using var epssDocument=JsonDocument.Parse(epssBody,new JsonDocumentOptions{MaxDepth=12});if(epssDocument.RootElement.TryGetProperty("data",out var epssRecords)&&epssRecords.ValueKind==JsonValueKind.Array){
                    foreach(var item in epssRecords.EnumerateArray().Take(20)){if(!item.TryGetProperty("cve",out var cveNode)||cveNode.ValueKind!=JsonValueKind.String||!cveIds.Contains(cveNode.GetString(),StringComparer.Ordinal))continue;var cveId=cveNode.GetString()!;
                        if(!item.TryGetProperty("epss",out var scoreNode)||!AstatRadon.Core.Tools.ProbabilityValue.TryRead(scoreNode,out var probability))continue;
                        if(!item.TryGetProperty("percentile",out var percentileNode)||!AstatRadon.Core.Tools.ProbabilityValue.TryRead(percentileNode,out var percentile))continue;
                        epssByCve[cveId]=(probability,percentile,item.TryGetProperty("date",out var dateNode)&&dateNode.ValueKind==JsonValueKind.String?dateNode.GetString():null);
                    }epssStatus="ready";
                }}}
            }catch(OperationCanceledException) when(!ct.IsCancellationRequested){}catch(HttpRequestException){}catch(JsonException){}catch(InvalidDataException){}
            var kevByCve=new Dictionary<string,(string? DateAdded,string? DueDate,string? RansomwareUse)>(StringComparer.Ordinal);var kevStatus=cveIds.Count==0?"not_applicable":"unavailable";
            if(cveIds.Count>0)try{
                const string catalogKey="cisa:kev:catalog:v1";JsonElement catalog;
                if(!cache.TryGetValue<JsonElement>(catalogKey,out catalog)){
                    using var kevResponse=await clients.CreateClient("CisaKev").GetAsync("https://www.cisa.gov/sites/default/files/feeds/known_exploited_vulnerabilities.json",HttpCompletionOption.ResponseHeadersRead,ct);
                    if(kevResponse.IsSuccessStatusCode){var kevBody=await ReadBoundedResponseAsync(kevResponse.Content,5_000_000,ct);if(kevBody is not null){using var kevDocument=JsonDocument.Parse(kevBody,new JsonDocumentOptions{MaxDepth=32});catalog=KnownExploitedVulnerabilities.NormalizeCatalog(kevDocument.RootElement);cache.Set(catalogKey,catalog,TimeSpan.FromMinutes(15));}else catalog=default;}
                    else catalog=default;
                }
                if(catalog.ValueKind==JsonValueKind.Object){var matches=KnownExploitedVulnerabilities.MatchCveIds(catalog,cveIds);foreach(var item in matches.EnumerateArray()){if(!item.TryGetProperty("id",out var idNode)||idNode.ValueKind!=JsonValueKind.String)continue;var id=idNode.GetString();if(id is null)continue;kevByCve[id]=(item.TryGetProperty("dateAdded",out var added)&&added.ValueKind==JsonValueKind.String?added.GetString():null,item.TryGetProperty("dueDate",out var due)&&due.ValueKind==JsonValueKind.String?due.GetString():null,item.TryGetProperty("ransomwareUse",out var ransomware)&&ransomware.ValueKind==JsonValueKind.String?ransomware.GetString():null);}kevStatus="ready";}
            }catch(OperationCanceledException) when(!ct.IsCancellationRequested){}catch(HttpRequestException){}catch(JsonException){}catch(InvalidDataException){}
            var results=records.Select(record=>{var kev=(DateAdded:(string?)null,DueDate:(string?)null,RansomwareUse:(string?)null);var hasKev=record.Id is not null&&kevByCve.TryGetValue(record.Id,out kev);(double Score,double Percentile,string? Date) foundRisk=default;var hasEpss=record.Id is not null&&epssByCve.TryGetValue(record.Id,out foundRisk);return new{id=record.Id,published=record.Published,description=record.Description,score=record.Score,severity=record.Severity,cvssVersion=record.Assessment.Version,cvssVector=record.Assessment.Vector,cvssSource=record.Assessment.Source,url=record.Id is null?null:"https://nvd.nist.gov/vuln/detail/"+record.Id,epss=hasEpss?(double?)foundRisk.Score:null,epssPercentile=hasEpss?(double?)foundRisk.Percentile:null,epssDate=hasEpss?foundRisk.Date:null,isKnownExploited=kevStatus=="ready"?(bool?)hasKev:null,cisaKevDateAdded=hasKev?kev.DateAdded:null,cisaKevDueDate=hasKev?kev.DueDate:null,cisaKevRansomwareUse=hasKev?kev.RansomwareUse:null};}).ToArray();
            payload=JsonSerializer.SerializeToElement(new{source="NIST NVD",cpe=normalizedCpe,matchBasis="NVD CPE applicability statement with isVulnerable=true",epssSource="FIRST EPSS",epssStatus,cisaKevSource="CISA Known Exploited Vulnerabilities Catalog",cisaKevStatus=kevStatus,totalResults,startIndex=latestPageStart,pageSize,updatedAt=DateTimeOffset.UtcNow,results});cache.Set(cacheKey,payload,TimeSpan.FromMinutes(10));
        }
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_nvd_cpe_lookup',$3)")){Add(audit,operationId,actor.Value,$"surface asset {assetId:D} · {normalizedCpe} · NIST NVD, FIRST EPSS, CISA KEV");await audit.ExecuteNonQueryAsync(ct);}
        ctx.Response.Headers.CacheControl="no-store";return Results.Ok(payload);
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapGet("/black-ops/operations/{operationId:guid}/shadow/history",async(Guid operationId,string? domain,string? type,int? offset,DateTimeOffset? beforeTime,long? beforeId,string? beforeType,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    if(offset is < 0 or > 100000)return Results.BadRequest(new{error="invalid_shadow_history_offset"});
    if((beforeTime.HasValue || beforeId.HasValue || beforeType is not null) &&
       (!beforeTime.HasValue || beforeId is null or <= 0 || beforeType is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT" or "CT") || offset.HasValue))
        return Results.BadRequest(new{error="invalid_shadow_history_cursor"});
    domain=string.IsNullOrWhiteSpace(domain)?null:domain.Trim().TrimEnd('.').ToLowerInvariant();
    type=string.IsNullOrWhiteSpace(type)?null:type.Trim().ToUpperInvariant();
    if(domain is not null && (domain.Length>253 || !domain.Contains('.') || domain.Split('.').Any(label=>label.Length is 0 or >63 || !Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))) return Results.BadRequest(new{error="invalid_shadow_history_domain"});
    if(type is not null && type is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT" or "CT")) return Results.BadRequest(new{error="invalid_shadow_history_type"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"ReadSurface",ct))return Results.StatusCode(403);
    await using(var member=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(member,operationId,actor.Value);if(await member.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var command=db.CreateCommand("SELECT * FROM (SELECT observation.id,target.domain,target.record_type,observation.previous_hash,observation.content_hash,observation.records,observation.change_kind,observation.observed_at,observation.dns_status FROM astatradon.black_ops_shadow_dns_observations observation JOIN astatradon.black_ops_shadow_dns_targets target ON target.id=observation.target AND target.operation=observation.operation WHERE observation.operation=$1 AND ($2::text IS NULL OR target.domain=$2) AND ($3::text IS NULL OR target.record_type=$3) UNION ALL SELECT observation.id,target.domain,'CT',observation.previous_hash,observation.content_hash,ARRAY(SELECT item::text FROM jsonb_array_elements(observation.records) WITH ORDINALITY AS entries(item,position) ORDER BY position),observation.change_kind,observation.observed_at,NULL::integer FROM astatradon.black_ops_shadow_ct_observations observation JOIN astatradon.black_ops_shadow_ct_targets target ON target.id=observation.target AND target.operation=observation.operation WHERE observation.operation=$1 AND ($2::text IS NULL OR target.domain=$2) AND ($3::text IS NULL OR $3='CT')  ) AS history WHERE ($5::timestamptz IS NULL OR observed_at<$5 OR (observed_at=$5 AND (id<$6 OR (id=$6 AND record_type>$7)))) ORDER BY observed_at DESC,id DESC,record_type ASC LIMIT 100 OFFSET $4");
    Add(command,operationId);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Text,Value=(object?)domain??DBNull.Value });
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Text,Value=(object?)type??DBNull.Value });
    Add(command,offset??0);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.TimestampTz,Value=(object?)beforeTime?.ToUniversalTime()??DBNull.Value });
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Bigint,Value=(object?)beforeId??DBNull.Value });
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Text,Value=(object?)beforeType??DBNull.Value });
    await using var reader=await command.ExecuteReaderAsync(ct);var history=new List<object>();while(await reader.ReadAsync(ct))history.Add(new{id=reader.GetInt64(0),domain=reader.GetString(1),type=reader.GetString(2),previousHash=reader.IsDBNull(3)?null:reader.GetString(3).Trim(),contentHash=reader.GetString(4).Trim(),records=reader.GetFieldValue<string[]>(5),changeKind=reader.GetString(6),observedAt=reader.GetDateTime(7),dnsStatus=reader.IsDBNull(8)?(int?)null:reader.GetInt32(8)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(history);
});

static async Task<bool> LockShadowScopeAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,Guid operation,Guid actor,string domain,CancellationToken ct)
{
    await using var command=new NpgsqlCommand("""
        SELECT o.id FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2
        WHERE o.id=$1 AND o.status='active'
          AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,'[,;' || chr(10) || chr(13) || ']+') AS entries(scope_entry)
                     WHERE lower(trim(scope_entry))=lower($3))
        FOR SHARE OF o,m
        """,connection,transaction);
    command.Parameters.AddWithValue(operation);
    command.Parameters.AddWithValue(actor);
    command.Parameters.AddWithValue(domain);
    return await command.ExecuteScalarAsync(ct) is Guid;
}

app.MapPost("/black-ops/operations/{operationId:guid}/shadow/schedules",async(Guid operationId,HttpContext ctx,BlackOperationsShadowScheduleRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var domain=request.Domain?.Trim().TrimEnd('.').ToLowerInvariant()??"";
    var type=request.Type?.Trim().ToUpperInvariant()??"";
    if(!request.ConfirmedExternalLookup || domain.Length is <3 or >253 || !domain.Contains('.') ||
       domain.Split('.').Any(label=>label.Length is 0 or >63 || !Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)) ||
       Regex.IsMatch(domain,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant) ||
       type is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT" or "CT") ||
       request.IntervalMinutes is <15 or >1440 ||
       !AstatRadon.Core.Tools.ShadowMonitorSchedule.IsValidConsent(DateTimeOffset.UtcNow,request.ExpiresAt,TimeSpan.FromMinutes(request.IntervalMinutes)))
        return Results.BadRequest(new{error="invalid_shadow_schedule"});
    var actor=await SignedInAccountId(db,ctx,ct);
    if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);
    await using var tx=await connection.BeginTransactionAsync(ct);
    if(!await LockShadowScopeAsync(connection,tx,operationId,actor.Value,domain,ct))return Results.StatusCode(403);
    var id=Guid.NewGuid();
    await using(var insert=new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_shadow_schedules(id,operation,actor,domain,record_type,interval_minutes,expires_at)
        VALUES($1,$2,$3,$4,$5,$6,$7)
        ON CONFLICT(operation,domain,record_type) DO UPDATE SET actor=EXCLUDED.actor,interval_minutes=EXCLUDED.interval_minutes,
        consent_at=now(),expires_at=EXCLUDED.expires_at,next_at=now(),enabled=true,failures=0,lease_id=NULL,lease_until=NULL,last_result=NULL,last_checked_at=NULL
        RETURNING id
        """,connection,tx)){
        Add(insert,id,operationId,actor.Value,domain,type,request.IntervalMinutes,request.ExpiresAt.ToUniversalTime());
        id=(Guid)(await insert.ExecuteScalarAsync(ct)??throw new InvalidOperationException());
    }
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'shadow_schedule_enabled',$3)",connection,tx)){
        Add(audit,operationId,actor.Value,$"{domain} · {type} · {request.IntervalMinutes} min · until {request.ExpiresAt:O}");await audit.ExecuteNonQueryAsync(ct);
    }
    await tx.CommitAsync(ct);return Results.Ok(new{id});
});

app.MapGet("/black-ops/operations/{operationId:guid}/shadow/schedules",async(Guid operationId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    await using var command=db.CreateCommand("""
        SELECT s.id,s.domain,s.record_type,s.interval_minutes,s.expires_at,s.next_at,s.enabled,s.failures,s.last_result,s.last_checked_at
        FROM astatradon.black_ops_shadow_schedules s
        JOIN astatradon.black_ops_operation_members m ON m.operation=s.operation AND m.account=$2
        WHERE s.operation=$1 ORDER BY s.domain,s.record_type
        """);
    Add(command,operationId,actor.Value);
    await using var reader=await command.ExecuteReaderAsync(ct);
    var rows=new List<object>();
    while(await reader.ReadAsync(ct))rows.Add(new{id=reader.GetGuid(0),domain=reader.GetString(1),type=reader.GetString(2),
        intervalMinutes=reader.GetInt32(3),expiresAt=reader.GetDateTime(4),nextAt=reader.GetDateTime(5),enabled=reader.GetBoolean(6),failures=reader.GetInt32(7),
        lastResult=reader.IsDBNull(8)?null:reader.GetString(8),lastCheckedAt=reader.IsDBNull(9)?(DateTime?)null:reader.GetDateTime(9)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(rows);
});

app.MapDelete("/black-ops/operations/{operationId:guid}/shadow/schedules/{scheduleId:guid}",async(Guid operationId,Guid scheduleId,HttpContext ctx,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
    await using(var stop=new NpgsqlCommand("""
        UPDATE astatradon.black_ops_shadow_schedules s SET enabled=false,lease_id=NULL,lease_until=NULL,last_result='stopped'
        WHERE s.id=$1 AND s.operation=$2 AND EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members m WHERE m.operation=$2 AND m.account=$3)
        """,connection,tx)){
        Add(stop,scheduleId,operationId,actor.Value);if(await stop.ExecuteNonQueryAsync(ct)==0)return Results.StatusCode(404);
    }
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'shadow_schedule_stopped',$3)",connection,tx)){
        Add(audit,operationId,actor.Value,scheduleId.ToString());await audit.ExecuteNonQueryAsync(ct);
    }
    await tx.CommitAsync(ct);return Results.NoContent();
});

app.MapPost("/black-ops/operations/{operationId:guid}/shadow/dns-snapshots",async(Guid operationId,HttpContext ctx,BlackOperationsShadowDnsRequest request,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var domain=request.Domain?.Trim().TrimEnd('.').ToLowerInvariant()??"";var type=request.Type?.Trim().ToUpperInvariant()??"";
    if(domain.Length is <3 or >253||!domain.Contains('.')||domain.Split('.').Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant))||Regex.IsMatch(domain,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||type is not("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT"))return Results.BadRequest(new{error="invalid_shadow_dns_target"});
    if(!request.ConfirmedExternalLookup)return Results.BadRequest(new{error="external_lookup_confirmation_required"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';',(char)10,(char)13],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(domain,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    try{
        using var response=await clients.CreateClient("PublicDns").GetAsync("https://cloudflare-dns.com/dns-query?name="+Uri.EscapeDataString(domain)+"&type="+type,HttpCompletionOption.ResponseHeadersRead,ct);
        if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);
        var bytes=await ReadBoundedResponseAsync(response.Content,256_000,ct);if(bytes is null)return Results.StatusCode(502);
        using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});var root=document.RootElement;
        if(!AstatRadon.Server.ShadowDnsQuestion.Matches(root,domain,type))return Results.StatusCode(502);
        if(!AstatRadon.Server.ShadowDnsQuestion.TryGetObservableStatus(root,out var dnsStatus))return Results.StatusCode(502);
        if(!AstatRadon.Server.ShadowDnsQuestion.TryReadRecords(root,dnsStatus,out var records))return Results.StatusCode(502);
        var canonical=Encoding.UTF8.GetBytes(dnsStatus.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n"+string.Join("\n",records));var contentHash=Convert.ToHexString(SHA256.HashData(canonical));var observedAt=DateTimeOffset.UtcNow;
        await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
        if(!await LockShadowScopeAsync(connection,transaction,operationId,actor.Value,domain,ct))return Results.StatusCode(403);
        var targetId=Guid.NewGuid();await using(var ensure=new NpgsqlCommand("INSERT INTO astatradon.black_ops_shadow_dns_targets(id,operation,domain,record_type) VALUES($1,$2,$3,$4) ON CONFLICT(operation,domain,record_type) DO NOTHING",connection,transaction)){Add(ensure,targetId,operationId,domain,type);await ensure.ExecuteNonQueryAsync(ct);}
        string? previousHash=null;long? observationId=null;string changeKind;
        await using(var target=new NpgsqlCommand("SELECT id,current_hash FROM astatradon.black_ops_shadow_dns_targets WHERE operation=$1 AND domain=$2 AND record_type=$3 FOR UPDATE",connection,transaction)){Add(target,operationId,domain,type);await using var targetReader=await target.ExecuteReaderAsync(ct);if(!await targetReader.ReadAsync(ct))return Results.StatusCode(500);targetId=targetReader.GetGuid(0);previousHash=targetReader.IsDBNull(1)?null:targetReader.GetString(1).Trim();}
        changeKind=previousHash is null?"baseline":string.Equals(previousHash,contentHash,StringComparison.Ordinal)?"unchanged":"changed";
        await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_shadow_dns_observations(target,operation,actor,previous_hash,content_hash,records,change_kind,observed_at,dns_status) VALUES($1,$2,$3,$4,$5,$6,$7,$8,$9) RETURNING id",connection,transaction)){Add(insert,targetId,operationId,actor.Value,previousHash is null?DBNull.Value:previousHash,contentHash,records,changeKind,observedAt,dnsStatus);observationId=(long?)await insert.ExecuteScalarAsync(ct);}
        await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_shadow_dns_targets SET current_hash=$2,current_records=$3,last_observed_at=$4 WHERE id=$1",connection,transaction)){Add(update,targetId,contentHash,records,observedAt);await update.ExecuteNonQueryAsync(ct);}
        await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'shadow_dns_snapshot',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{domain} · {type} · {changeKind} · SHA-256 {contentHash}");await audit.ExecuteNonQueryAsync(ct);}
        var notificationsCreated=false;
        if(changeKind=="changed"){
            await using(var notify=new NpgsqlCommand("INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary) SELECT member.account,NULL,$1,'blackops:shadow:'||$1::text||':'||$2::text,'ASTAT SHADOW обнаружил изменение публичной DNS-записи '||$3||' ('||$4||'). Проверьте источник и время наблюдения.' FROM astatradon.black_ops_operation_members member JOIN astatradon.accounts account ON account.id=member.account AND account.confirmed AND account.deleted_at IS NULL JOIN astatradon.black_ops_access access ON access.account=member.account AND access.enabled AND access.role_key='BlackOperationsSpecialist' AND access.permissions @> ARRAY['UseTools']::text[] JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable AND role.permissions @> ARRAY['AccessBlackOperations']::text[] JOIN astatradon.account_mfa mfa ON mfa.account=member.account AND mfa.enabled_at IS NOT NULL WHERE member.operation=$1 AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state moderation WHERE moderation.account=member.account AND (moderation.blocked OR moderation.suspended_until>now())) ON CONFLICT(account,event_key) DO NOTHING",connection,transaction)){Add(notify,operationId,observationId!.Value,domain,type);notificationsCreated=await notify.ExecuteNonQueryAsync(ct)>0;}
            await using(var changeAudit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'shadow_dns_change_detected',$3)",connection,transaction)){Add(changeAudit,operationId,actor.Value,$"{domain} · {type} · prior SHA-256 {previousHash} · current SHA-256 {contentHash}");await changeAudit.ExecuteNonQueryAsync(ct);}
        }
        await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{domain,type,source="Cloudflare 1.1.1.1 DNS-over-HTTPS",observedAt,dnsStatus,records,previousHash,contentHash,changeKind,notificationCreated=notificationsCreated});
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/shadow/certificate-snapshots",async(Guid operationId,HttpContext ctx,BlackOperationsShadowCertificateRequest request,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var domain=request.Domain?.Trim().TrimEnd('.').ToLowerInvariant()??"";var labels=domain.Split('.');
    if(domain.Length>253||labels.Length<2||labels.Last().Length<2||Regex.IsMatch(domain,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||labels.Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))return Results.BadRequest(new{error="invalid_shadow_certificate_target"});
    if(!request.ConfirmedExternalLookup)return Results.BadRequest(new{error="external_lookup_confirmation_required"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';',(char)10,(char)13],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(domain,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    try{
        using var response=await clients.CreateClient("CertTransparency").GetAsync("https://crt.sh/?q="+Uri.EscapeDataString("%."+domain)+"&output=json",HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);
        var body=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(body is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=24});if(json.RootElement.ValueKind!=JsonValueKind.Array)return Results.StatusCode(502);
        if(!ShadowCertificateResponse.TryRead(json.RootElement,domain,out var records))return Results.StatusCode(502);
        var recordsJson=JsonSerializer.Serialize(records);var canonical=Encoding.UTF8.GetBytes(recordsJson);var contentHash=Convert.ToHexString(SHA256.HashData(canonical));var observedAt=DateTimeOffset.UtcNow;
        await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
        if(!await LockShadowScopeAsync(connection,transaction,operationId,actor.Value,domain,ct))return Results.StatusCode(403);
        var targetId=Guid.NewGuid();
        await using(var ensure=new NpgsqlCommand("INSERT INTO astatradon.black_ops_shadow_ct_targets(id,operation,domain) VALUES($1,$2,$3) ON CONFLICT(operation,domain) DO NOTHING",connection,transaction)){Add(ensure,targetId,operationId,domain);await ensure.ExecuteNonQueryAsync(ct);}
        string? previousHash=null;long observationId;await using(var target=new NpgsqlCommand("SELECT id,current_hash FROM astatradon.black_ops_shadow_ct_targets WHERE operation=$1 AND domain=$2 FOR UPDATE",connection,transaction)){Add(target,operationId,domain);await using var targetReader=await target.ExecuteReaderAsync(ct);if(!await targetReader.ReadAsync(ct))return Results.StatusCode(500);targetId=targetReader.GetGuid(0);previousHash=targetReader.IsDBNull(1)?null:targetReader.GetString(1).Trim();}
        var changeKind=previousHash is null?"baseline":string.Equals(previousHash,contentHash,StringComparison.Ordinal)?"unchanged":"changed";
        await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_shadow_ct_observations(target,operation,actor,previous_hash,content_hash,records,change_kind,observed_at) VALUES($1,$2,$3,$4,$5,$6::jsonb,$7,$8) RETURNING id",connection,transaction)){Add(insert,targetId,operationId,actor.Value,previousHash is null?DBNull.Value:previousHash,contentHash,recordsJson,changeKind,observedAt);observationId=(long)(await insert.ExecuteScalarAsync(ct)??0L);}
        await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_shadow_ct_targets SET current_hash=$2,current_records=$3::jsonb,last_observed_at=$4 WHERE id=$1",connection,transaction)){Add(update,targetId,contentHash,recordsJson,observedAt);await update.ExecuteNonQueryAsync(ct);}
        await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'shadow_certificate_snapshot',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"{domain} · crt.sh · {changeKind} · SHA-256 {contentHash}");await audit.ExecuteNonQueryAsync(ct);}
        var notificationCreated=false;if(changeKind=="changed"){
            await using(var notify=new NpgsqlCommand("INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary) SELECT member.account,NULL,$1,'blackops:shadow:ct:'||$1::text||':'||$2::text,'ASTAT SHADOW обнаружил изменение публичных записей Certificate Transparency для '||$3||'. Проверьте первоисточник и время наблюдения.' FROM astatradon.black_ops_operation_members member JOIN astatradon.accounts account ON account.id=member.account AND account.confirmed AND account.deleted_at IS NULL JOIN astatradon.black_ops_access access ON access.account=member.account AND access.enabled AND access.role_key='BlackOperationsSpecialist' AND access.permissions @> ARRAY['UseTools']::text[] JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable AND role.permissions @> ARRAY['AccessBlackOperations']::text[] JOIN astatradon.account_mfa mfa ON mfa.account=member.account AND mfa.enabled_at IS NOT NULL WHERE member.operation=$1 AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state moderation WHERE moderation.account=member.account AND (moderation.blocked OR moderation.suspended_until>now())) ON CONFLICT(account,event_key) DO NOTHING",connection,transaction)){Add(notify,operationId,observationId,domain);notificationCreated=await notify.ExecuteNonQueryAsync(ct)>0;}
            await using(var changeAudit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'shadow_certificate_change_detected',$3)",connection,transaction)){Add(changeAudit,operationId,actor.Value,$"{domain} · prior SHA-256 {previousHash} · current SHA-256 {contentHash}");await changeAudit.ExecuteNonQueryAsync(ct);}
        }
        await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{domain,source="Certificate Transparency · crt.sh",observedAt,results=records,total=records.Length,previousHash,contentHash,changeKind,notificationCreated,note="Публичная запись CT не подтверждает текущую доступность, владение доменом или личность оператора. Снимок выполняется только по запросу; фонового мониторинга нет."});
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/recon/dns",async(Guid operationId,HttpContext ctx,BlackOperationsReconDnsRequest request,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var domain=request.Domain?.Trim().TrimEnd('.').ToLowerInvariant()??"";
    var type=request.Type?.Trim().ToUpperInvariant()??"";
    if(domain.Length is <3 or >253||!domain.Contains('.')||domain.Split('.').Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant))||Regex.IsMatch(domain,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||type is not("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT"))return Results.BadRequest(new{error="invalid_scoped_dns_query"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    string? authorizedScope=null;
    await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';','\n','\r'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(domain,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    try{
        using var response=await clients.CreateClient("PublicDns").GetAsync("https://cloudflare-dns.com/dns-query?name="+Uri.EscapeDataString(domain)+"&type="+type,HttpCompletionOption.ResponseHeadersRead,ct);
        if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);
        var bytes=await ReadBoundedResponseAsync(response.Content,256_000,ct);if(bytes is null)return Results.StatusCode(502);
        using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});var root=document.RootElement;
        var answers=root.TryGetProperty("Answer",out var answerNodes)&&answerNodes.ValueKind==JsonValueKind.Array?answerNodes.EnumerateArray().Take(50).Select(item=>new{data=item.TryGetProperty("data",out var dataNode)&&dataNode.ValueKind==JsonValueKind.String?(dataNode.GetString() is {Length:>1024} value?value[..1024]:dataNode.GetString()):null,ttl=item.TryGetProperty("TTL",out var ttlNode)&&ttlNode.TryGetInt32(out var ttlValue)?ttlValue:(int?)null}).ToArray():Array.Empty<object>();
        var updatedAt=DateTimeOffset.UtcNow;
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_dns_lookup',$3)")){Add(audit,operationId,actor.Value,$"{domain} · {type} · {answers.Length} answers · Cloudflare DNS-over-HTTPS · {updatedAt:O}");await audit.ExecuteNonQueryAsync(ct);}
        ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{domain,type,source="Cloudflare 1.1.1.1 DNS-over-HTTPS",updatedAt,answers});
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/ioc/threatfox",async(Guid operationId,HttpContext ctx,BlackOperationsScopedIocRequest request,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var ioc=request.Ioc?.Trim()??"";
    if(ioc.Length is <3 or >255||ioc.Any(char.IsControl)||ioc.Contains(' '))return Results.BadRequest(new{error="invalid_scoped_ioc"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);if(!request.ConfirmedExternalLookup)return Results.BadRequest(new{error="external_lookup_confirmation_required"});
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';',(char)10,(char)13],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(ioc,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    var authKey=cfg["ThreatFeeds:ThreatFoxAuthKey"];if(string.IsNullOrWhiteSpace(authKey))return Results.Json(new{source="ThreatFox",state="api_required",message="ThreatFox API key is not configured on the server."},statusCode:503);
    var updatedAt=DateTimeOffset.UtcNow;var cacheKey="black-ops-threatfox:"+operationId.ToString("N")+":"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ioc)));
    if(cache.TryGetValue<JsonElement>(cacheKey,out var cached)){await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ioc_lookup',$3)")){Add(audit,operationId,actor.Value,$"ThreatFox · {ioc} · cached result · {updatedAt:O}");await audit.ExecuteNonQueryAsync(ct);}ctx.Response.Headers.CacheControl="no-store";return Results.Ok(cached);}
    try{
        using var outbound=new HttpRequestMessage(HttpMethod.Post,"https://threatfox-api.abuse.ch/api/v1/"){Content=JsonContent.Create(new{query="search_ioc",search_term=ioc,exact_match=true})};outbound.Headers.TryAddWithoutValidation("Auth-Key",authKey);
        using var response=await clients.CreateClient("AbuseCh").SendAsync(outbound,HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);
        var bytes=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(bytes is null)return Results.StatusCode(502);using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=32});
        var mapped=ThreatFoxReport.TryMap(document.RootElement,ioc,updatedAt);
        if(mapped is null)return Results.StatusCode(502);
        var payload=mapped.Value;
        var rows=payload.GetProperty("results").GetArrayLength();
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ioc_lookup',$3)")){Add(audit,operationId,actor.Value,$"ThreatFox · {ioc} · {rows} results · {updatedAt:O}");await audit.ExecuteNonQueryAsync(ct);}cache.Set(cacheKey,payload,TimeSpan.FromMinutes(5));ctx.Response.Headers.CacheControl="no-store";return Results.Ok(payload);
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/ioc/urlhaus",async(Guid operationId,HttpContext ctx,BlackOperationsScopedIocRequest request,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var ioc=request.Ioc?.Trim()??"";if(ioc.Length is <3 or >2048||ioc.Any(char.IsControl))return Results.BadRequest(new{error="invalid_scoped_ioc"});
    var isHash=Regex.IsMatch(ioc,"^[a-fA-F0-9]{64}$",RegexOptions.CultureInvariant);Uri? target=null;
    if(!isHash&&(!Uri.TryCreate(ioc,UriKind.Absolute,out target)||target.Scheme is not("http" or "https")||!string.IsNullOrEmpty(target.UserInfo)||!string.IsNullOrEmpty(target.Fragment)||!IsPublicIocHost(target.Host)))return Results.BadRequest(new{error="invalid_public_urlhaus_ioc"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);if(!request.ConfirmedExternalLookup)return Results.BadRequest(new{error="external_lookup_confirmation_required"});
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';',(char)10,(char)13],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(ioc,isHash?StringComparer.OrdinalIgnoreCase:StringComparer.Ordinal))return Results.StatusCode(403);
    var authKey=cfg["ThreatFeeds:UrlhausAuthKey"];if(string.IsNullOrWhiteSpace(authKey))return Results.Json(new{source="URLhaus",state="api_required",message="URLhaus API key is not configured on the server."},statusCode:503);
    var updatedAt=DateTimeOffset.UtcNow;var cacheKey="black-ops-urlhaus:"+operationId.ToString("N")+":"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ioc)));
    if(cache.TryGetValue<JsonElement>(cacheKey,out var cached)){await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ioc_lookup',$3)")){Add(audit,operationId,actor.Value,$"URLhaus · {ioc} · cached result · {updatedAt:O}");await audit.ExecuteNonQueryAsync(ct);}ctx.Response.Headers.CacheControl="no-store";return Results.Ok(cached);}
    try{
        using var content=new FormUrlEncodedContent(isHash?new Dictionary<string,string>{{"sha256_hash",ioc.ToLowerInvariant()}}:new Dictionary<string,string>{{"url",target!.AbsoluteUri}});using var outbound=new HttpRequestMessage(HttpMethod.Post,isHash?"https://urlhaus-api.abuse.ch/v1/payload/":"https://urlhaus-api.abuse.ch/v1/url/"){Content=content};outbound.Headers.TryAddWithoutValidation("Auth-Key",authKey);
        using var response=await clients.CreateClient("AbuseCh").SendAsync(outbound,HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);var bytes=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(bytes is null)return Results.StatusCode(502);using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=32});var root=document.RootElement;
        var mapped=UrlhausReport.TryMap(root,isHash?ioc.ToLowerInvariant():target!.AbsoluteUri,isHash,updatedAt);
        if(mapped is null)return Results.StatusCode(502);
        var result=mapped.Value;
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ioc_lookup',$3)")){Add(audit,operationId,actor.Value,$"URLhaus · {ioc} · {result.GetProperty("queryStatus").GetString()} · {updatedAt:O}");await audit.ExecuteNonQueryAsync(ct);}cache.Set(cacheKey,result,TimeSpan.FromMinutes(5));ctx.Response.Headers.CacheControl="no-store";return Results.Ok(result);
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/ioc/virustotal",async(Guid operationId,HttpContext ctx,BlackOperationsScopedIocRequest request,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var hash=request.Ioc?.Trim()??"";
    if(!Regex.IsMatch(hash,"^[a-fA-F0-9]{64}$",RegexOptions.CultureInvariant))return Results.BadRequest(new{error="invalid_virustotal_sha256"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    if(!request.ConfirmedExternalLookup)return Results.BadRequest(new{error="external_lookup_confirmation_required"});
    string? authorizedScope=null;
    await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';',(char)10,(char)13],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(hash,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    ctx.Response.Headers.CacheControl="no-store";
    var apiKey=cfg["ThreatFeeds:VirusTotalAuthKey"];
    if(string.IsNullOrWhiteSpace(apiKey))return Results.Json(new{source="VirusTotal",state="api_required",message="VirusTotal API key is not configured on the server."},statusCode:503);
    var normalized=hash.ToLowerInvariant();var observedAt=DateTimeOffset.UtcNow;
    var cacheKey="black-ops-virustotal:"+operationId.ToString("N")+":"+normalized;
    if(cache.TryGetValue<JsonElement>(cacheKey,out var cached)){
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ioc_lookup',$3)")){Add(audit,operationId,actor.Value,$"VirusTotal SHA-256 · {normalized} · cached result · {observedAt:O}");await audit.ExecuteNonQueryAsync(ct);}
        ctx.Response.Headers.CacheControl="no-store";return Results.Ok(cached);
    }
    try{
        using var outbound=new HttpRequestMessage(HttpMethod.Get,"https://www.virustotal.com/api/v3/files/"+normalized);
        outbound.Headers.TryAddWithoutValidation("x-apikey",apiKey);
        using var response=await clients.CreateClient("VirusTotal").SendAsync(outbound,HttpCompletionOption.ResponseHeadersRead,ct);
        if(response.StatusCode==HttpStatusCode.NotFound)return Results.NotFound(new{source="VirusTotal",state="not_found",query=normalized});
        if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);
        var body=await ReadBoundedResponseAsync(response.Content,1_000_000,ct);if(body is null)return Results.StatusCode(502);
        using var json=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=20});
        var result=VirusTotalFileReport.TryMap(json.RootElement,normalized,observedAt);
        if(result is null)return Results.StatusCode(502);
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ioc_lookup',$3)")){Add(audit,operationId,actor.Value,$"VirusTotal SHA-256 · {normalized} · response · {observedAt:O}");await audit.ExecuteNonQueryAsync(ct);}
        cache.Set(cacheKey,result.Value,TimeSpan.FromMinutes(5));ctx.Response.Headers.CacheControl="no-store";return Results.Ok(result.Value);
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/recon/rdap/domain",async(Guid operationId,HttpContext ctx,BlackOperationsReconDomainRequest request,IntelResponseCache cache,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var domain=request.Domain?.Trim().TrimEnd('.').ToLowerInvariant()??"";var labels=domain.Split('.');
    if(domain.Length>253||labels.Length<2||labels.Last().Length<2||Regex.IsMatch(domain,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||labels.Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))return Results.BadRequest(new{error="invalid_scoped_rdap_domain"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';','\n','\r'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(domain,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    try{
        const string bootstrapKey="black-ops-rdap-domain-bootstrap";var services=cache.Get<List<(string[] Domains,string[] Urls)>>(bootstrapKey);
        if(services is null){using var boot=await clients.CreateClient("IanaRdapBootstrap").GetAsync("https://data.iana.org/rdap/dns.json",HttpCompletionOption.ResponseHeadersRead,ct);if(!boot.IsSuccessStatusCode)return Results.StatusCode(503);var bytes=await ReadBoundedResponseAsync(boot.Content,1_000_000,ct);if(bytes is null)return Results.StatusCode(502);using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});services=[];if(document.RootElement.TryGetProperty("services",out var entries)&&entries.ValueKind==JsonValueKind.Array)foreach(var entry in entries.EnumerateArray()){if(entry.ValueKind!=JsonValueKind.Array||entry.GetArrayLength()!=2||entry[0].ValueKind!=JsonValueKind.Array||entry[1].ValueKind!=JsonValueKind.Array)continue;var domains=entry[0].EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()!.TrimStart('.').ToLowerInvariant()).Where(x=>x.Length<=253).ToArray();var urls=entry[1].EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()!).Where(x=>Uri.TryCreate(x,UriKind.Absolute,out var uri)&&uri.Scheme==Uri.UriSchemeHttps&&uri.Port==443&&string.IsNullOrEmpty(uri.UserInfo)&&string.IsNullOrEmpty(uri.Query)&&string.IsNullOrEmpty(uri.Fragment)).ToArray();if(domains.Length>0&&urls.Length>0)services.Add((domains,urls));}if(services.Count==0)return Results.StatusCode(502);cache.Set(bootstrapKey,services,TimeSpan.FromHours(24),services.Sum(x=>x.Domains.Sum(y=>Encoding.UTF8.GetByteCount(y))+x.Urls.Sum(y=>Encoding.UTF8.GetByteCount(y)))+512L);}
        var match=services.Where(x=>x.Domains.Any(suffix=>domain==suffix||domain.EndsWith("."+suffix,StringComparison.Ordinal))).OrderByDescending(x=>x.Domains.Max(suffix=>suffix.Length)).FirstOrDefault();var baseUrl=match.Urls?.FirstOrDefault();if(baseUrl is null)return Results.StatusCode(503);
        using var response=await clients.CreateClient("RdapRegistry").GetAsync(new Uri(baseUrl.TrimEnd('/')+"/domain/"+Uri.EscapeDataString(domain)),HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);var body=await ReadBoundedResponseAsync(response.Content,1_000_000,ct);if(body is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=24});var root=json.RootElement;
        static string? ReadScopedRdapString(JsonElement node,string name)=>node.TryGetProperty(name,out var value)&&value.ValueKind==JsonValueKind.String?(value.GetString() is {Length:>256} text?text[..256]:value.GetString()):null;
        var statuses=root.TryGetProperty("status",out var statusNodes)&&statusNodes.ValueKind==JsonValueKind.Array?statusNodes.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()).Take(20).ToArray():Array.Empty<string?>();var nameservers=root.TryGetProperty("nameservers",out var ns)&&ns.ValueKind==JsonValueKind.Array?ns.EnumerateArray().Select(x=>ReadScopedRdapString(x,"ldhName")).Where(x=>!string.IsNullOrWhiteSpace(x)).Take(32).ToArray():Array.Empty<string?>();var events=root.TryGetProperty("events",out var eventNodes)&&eventNodes.ValueKind==JsonValueKind.Array?eventNodes.EnumerateArray().Where(x=>ReadScopedRdapString(x,"eventAction") is "registration" or "expiration" or "last changed").Take(20).Select(x=>new{action=ReadScopedRdapString(x,"eventAction"),date=ReadScopedRdapString(x,"eventDate")}).ToArray():Array.Empty<object>();var updatedAt=DateTimeOffset.UtcNow;
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_rdap_domain_lookup',$3)")){Add(audit,operationId,actor.Value,$"{domain} · IANA bootstrap / RDAP registry · {updatedAt:O}");await audit.ExecuteNonQueryAsync(ct);}ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{domain=ReadScopedRdapString(root,"ldhName")??domain,handle=ReadScopedRdapString(root,"handle"),status=statuses,nameservers,events,source="IANA DNS bootstrap · RDAP registry",updatedAt,note="Контактные данные и vCard не включены; регистрационные сведения не устанавливают личность оператора."});
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/recon/certificates",async(Guid operationId,HttpContext ctx,BlackOperationsReconDomainRequest request,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var domain=request.Domain?.Trim().TrimEnd('.').ToLowerInvariant()??"";var labels=domain.Split('.');
    if(domain.Length>253||labels.Length<2||labels.Last().Length<2||Regex.IsMatch(domain,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||labels.Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))return Results.BadRequest(new{error="invalid_scoped_certificate_domain"});
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';','\n','\r'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(domain,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    try{
        using var response=await clients.CreateClient("CertTransparency").GetAsync("https://crt.sh/?q="+Uri.EscapeDataString("%."+domain)+"&output=json",HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);
        var body=await ReadBoundedResponseAsync(response.Content,2_000_000,ct);if(body is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(body,new JsonDocumentOptions{MaxDepth=24});if(json.RootElement.ValueKind!=JsonValueKind.Array)return Results.StatusCode(502);
        static string? Read(JsonElement row,string name)=>AstatRadon.Core.Tools.CertificateTransparencyFields.Read(row,name);
        var results=json.RootElement.EnumerateArray().Select(item=>{var names=(Read(item,"name_value")??"").Split("\n",StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(x=>x.TrimStart('*','.').TrimEnd('.').ToLowerInvariant()).Where(name=>name.Length<=253&&(name==domain||name.EndsWith("."+domain,StringComparison.Ordinal))&&name.Split('.').All(label=>label.Length is >0 and <=63&&Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant))).Distinct().Take(20).ToArray();return new{id=Read(item,"id"),issuer=Read(item,"issuer_name") is {Length:>240} issuer?issuer[..240]:Read(item,"issuer_name"),loggedAt=Read(item,"entry_timestamp"),notBefore=Read(item,"not_before"),notAfter=Read(item,"not_after"),names};}).Where(x=>x.names.Length>0).OrderByDescending(x=>x.loggedAt).Take(50).ToArray();var observedAt=DateTimeOffset.UtcNow;
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_certificate_transparency_lookup',$3)")){Add(audit,operationId,actor.Value,$"{domain} · crt.sh · {results.Length} rows · {observedAt:O}");await audit.ExecuteNonQueryAsync(ct);}ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{domain,source="Certificate Transparency · crt.sh",observedAt,total=results.Length,results,note="Записи CT показывают публикации сертификатов, а не текущую доступность, владение доменом или личность оператора."});
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});
app.MapPost("/black-ops/operations/{operationId:guid}/recon/ripe/ip",async(Guid operationId,HttpContext ctx,BlackOperationsReconIpRequest request,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var raw=request.Address?.Trim()??"";if(raw.Length>64||!IPAddress.TryParse(raw.Trim('[',']'),out var address)||!IsPublicRdapAddress(address))return Results.BadRequest(new{error="invalid_scoped_public_ip"});if(address.IsIPv4MappedToIPv6)address=address.MapToIPv4();var ip=address.ToString();
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';','\n','\r'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(ip,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    try{
        var url="https://stat.ripe.net/data/network-info/data.json?resource="+Uri.EscapeDataString(ip)+"&sourceapp=astatradon-intelligence";using var response=await clients.CreateClient("RipeStat").GetAsync(url,HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);var bytes=await ReadBoundedResponseAsync(response.Content,512_000,ct);if(bytes is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});var root=json.RootElement;if(!root.TryGetProperty("status",out var state)||state.GetString()!="ok"||!root.TryGetProperty("data",out var data)||data.ValueKind!=JsonValueKind.Object)return Results.Json(new{state="unavailable",message="RIPEstat не вернул опубликованный сетевой маршрут."},statusCode:503);
        var asns=data.TryGetProperty("asns",out var nodes)&&nodes.ValueKind==JsonValueKind.Array?nodes.EnumerateArray().Take(16).Select(x=>(object)new{number=x.ValueKind==JsonValueKind.Object&&x.TryGetProperty("asn",out var n)?n.ToString():x.ToString(),holder=x.ValueKind==JsonValueKind.Object&&x.TryGetProperty("holder",out var h)&&h.ValueKind==JsonValueKind.String?(h.GetString() is {Length:>160} name?name[..160]:h.GetString()):null}).ToArray():Array.Empty<object>();var observedAt=DateTimeOffset.UtcNow;
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ripe_ip_lookup',$3)")){Add(audit,operationId,actor.Value,$"{ip} · RIPEstat network-info · {observedAt:O}");await audit.ExecuteNonQueryAsync(ct);}ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{queriedIp=ip,prefix=data.TryGetProperty("prefix",out var prefix)&&prefix.ValueKind==JsonValueKind.String?prefix.GetString():null,announcingAsns=asns,source="RIPEstat / RIPE RIS",observedAt,note="Маршрут описывает сетевую инфраструктуру; это не геолокация и не атрибуция."});
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapPost("/black-ops/operations/{operationId:guid}/recon/ptr",async(Guid operationId,HttpContext ctx,BlackOperationsReconIpRequest request,IHttpClientFactory clients,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);
    var raw=request.Address?.Trim()??"";if(raw.Length>64||!IPAddress.TryParse(raw.Trim('[',']'),out var address)||!IsPublicRdapAddress(address))return Results.BadRequest(new{error="invalid_scoped_public_ip"});if(address.IsIPv4MappedToIPv6)address=address.MapToIPv4();var ip=address.ToString();
    var actor=await SignedInAccountId(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,"UseTools",ct))return Results.StatusCode(403);
    string? authorizedScope=null;await using(var allowed=db.CreateCommand("SELECT o.authorized_scope FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 WHERE o.id=$1 AND o.status='active'")){Add(allowed,operationId,actor.Value);var value=await allowed.ExecuteScalarAsync(ct);if(value is string scope)authorizedScope=scope;}
    if(authorizedScope is null||!authorizedScope.Split([',',';','\n','\r'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Contains(ip,StringComparer.OrdinalIgnoreCase))return Results.StatusCode(403);
    var ptrName=PublicReverseDns.GetQueryName(address);
    try{
        using var response=await clients.CreateClient("PublicDns").GetAsync("https://cloudflare-dns.com/dns-query?name="+Uri.EscapeDataString(ptrName)+"&type=PTR",HttpCompletionOption.ResponseHeadersRead,ct);if(!response.IsSuccessStatusCode)return Results.StatusCode(response.StatusCode==HttpStatusCode.TooManyRequests?429:503);var payload=await ReadBoundedResponseAsync(response.Content,256_000,ct);if(payload is null)return Results.StatusCode(502);using var json=JsonDocument.Parse(payload,new JsonDocumentOptions{MaxDepth=12});var answers=json.RootElement.TryGetProperty("Answer",out var nodes)&&nodes.ValueKind==JsonValueKind.Array?nodes.EnumerateArray().Take(16).Select(item=>{var name=item.TryGetProperty("data",out var data)&&data.ValueKind==JsonValueKind.String?data.GetString()?.TrimEnd('.'):null;return new{name=name is {Length:>0 and <=253}?name:null,ttl=item.TryGetProperty("TTL",out var ttl)&&ttl.TryGetInt32(out var seconds)?seconds:(int?)null};}).Where(item=>item.name is not null).ToArray():Array.Empty<object>();var observedAt=DateTimeOffset.UtcNow;
        await using(var audit=db.CreateCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'scoped_ptr_lookup',$3)")){Add(audit,operationId,actor.Value,$"{ip} · Cloudflare DNS PTR · {observedAt:O}");await audit.ExecuteNonQueryAsync(ct);}ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{queriedIp=ip,ptrName,answers,source="Cloudflare DNS over HTTPS · PTR",observedAt,note="PTR — публичная DNS-ассоциация обратного поиска; она не подтверждает текущий сервис, владельца или личность оператора."});
    }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.StatusCode(504);}catch(HttpRequestException){return Results.StatusCode(503);}catch(JsonException){return Results.StatusCode(502);}catch(InvalidDataException){return Results.StatusCode(502);}
});

app.MapGet("/black-ops/operations/{operationId:guid}/tasks", async (Guid operationId, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    int? pageOffset = null;
    if (ctx.Request.Query.ContainsKey("offset"))
    {
        if (!int.TryParse(ctx.Request.Query["offset"], out var parsedOffset) || parsedOffset < 0 || parsedOffset > 1000000)
            return Results.BadRequest(new { error = "invalid_task_offset" });
        pageOffset = parsedOffset;
    }
    bool cursorPaging = ctx.Request.Query["cursor"] == "true";
    if (cursorPaging && pageOffset.HasValue) return Results.BadRequest(new { error = "invalid_task_cursor" });
    Guid? afterId = null;
    if (ctx.Request.Query.TryGetValue("afterId", out var cursor))
    {
        if (!cursorPaging || cursor.Count != 1 || !Guid.TryParse(cursor, out var parsedId) || parsedId == Guid.Empty)
            return Results.BadRequest(new { error = "invalid_task_cursor" });
        afterId = parsedId;
    }
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50) return Results.Unauthorized();
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        if (await actor.ExecuteScalarAsync(ct) is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ReadTasks", ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using (var membership = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)"))
    {
        Add(membership, operationId, accountId.Value);
        if (await membership.ExecuteScalarAsync(ct) is not true) return Results.StatusCode(StatusCodes.Status403Forbidden);
    }
    if (afterId is Guid cursorId)
    {
        await using var cursorCheck = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND id=$2)");
        Add(cursorCheck, operationId, cursorId);
        if (await cursorCheck.ExecuteScalarAsync(ct) is not true) return Results.Conflict(new { error = "task_cursor_expired" });
    }
    await using var command = db.CreateCommand("""
        SELECT t.id,t.title,t.description,t.priority,t.status,t.assigned_to,COALESCE(a.name,''),t.created_by,t.created_at,t.updated_at,t.due_at,
               COALESCE((SELECT array_agg(d.depends_on ORDER BY d.created_at) FROM astatradon.black_ops_operation_task_dependencies d WHERE d.operation=t.operation AND d.task=t.id),ARRAY[]::uuid[]),
               COALESCE((o.status<>'closed' AND CASE WHEN t.requires_independent_review
                 THEN member.member_role<>'lead' AND t.assigned_to=$2
                 ELSE member.member_role='lead' OR t.assigned_to=$2 END),false),
               (member.member_role='lead' AND o.status<>'closed' AND
                 (NOT t.requires_independent_review OR t.status NOT IN ('done','cancelled'))),t.requires_independent_review,t.review_decision,
               COALESCE((SELECT array_agg(d.depends_on ORDER BY d.created_at)
                 FROM astatradon.black_ops_operation_task_dependencies d
                 WHERE d.operation=t.operation AND d.task=t.id AND d.template_protected),ARRAY[]::uuid[])
        FROM astatradon.black_ops_operation_tasks t
        JOIN astatradon.black_ops_operations o ON o.id=t.operation
        JOIN astatradon.black_ops_operation_members member ON member.operation=t.operation AND member.account=$2
        LEFT JOIN astatradon.accounts a ON a.id=t.assigned_to
        WHERE t.operation=$1 AND ($5::uuid IS NULL OR (t.created_at,t.id) >
          (SELECT anchor.created_at,anchor.id FROM astatradon.black_ops_operation_tasks anchor WHERE anchor.operation=$1 AND anchor.id=$5))
        ORDER BY CASE WHEN NOT $6 THEN t.priority END, CASE WHEN NOT $6 THEN t.created_at END DESC,
                 t.created_at,t.id LIMIT $3 OFFSET $4
        """);
    Add(command, operationId, accountId.Value);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Integer, Value=(pageOffset.HasValue || cursorPaging) ? (object)200 : DBNull.Value });
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Integer, Value=pageOffset ?? 0 });
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Uuid, Value=(object?)afterId ?? DBNull.Value });
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Boolean, Value=cursorPaging });
    await using var reader = await command.ExecuteReaderAsync(ct);
    var tasks = new List<object>();
    while (await reader.ReadAsync(ct)) tasks.Add(new {
        id = reader.GetGuid(0), title = reader.GetString(1), description = reader.GetString(2), priority = reader.GetInt16(3),
        status = reader.GetString(4), assignedTo = reader.IsDBNull(5) ? (Guid?)null : reader.GetGuid(5),
        assignee = reader.GetString(6), createdBy = reader.GetGuid(7), createdAt = reader.GetDateTime(8), updatedAt = reader.GetDateTime(9),
        dueAt = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
        dependsOn = reader.GetFieldValue<Guid[]>(11),
        canUpdateStatus = reader.GetBoolean(12), canAssign = reader.GetBoolean(13), requiresIndependentReview = reader.GetBoolean(14), reviewDecision = reader.IsDBNull(15) ? null : reader.GetString(15), protectedDependencies = reader.GetFieldValue<Guid[]>(16)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(tasks);
});

app.MapPost("/black-ops/operations/{operationId:guid}/tasks", async (Guid operationId, HttpContext ctx, BlackOperationsTaskRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50) return Results.Unauthorized();
    var title = request.Title?.Trim();
    var description = request.Description?.Trim();
    if (title is null || title.Length is < 3 or > 160 || description is null || description.Length is < 8 or > 2000 || request.Priority is < 1 or > 3)
        return Results.BadRequest(new { error = "invalid_black_ops_task" });
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        if (await actor.ExecuteScalarAsync(ct) is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageTasks", ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var taskId = Guid.NewGuid();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    string? operationStatus;
    await using (var operation = new NpgsqlCommand("""
        SELECT o.status FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead'
        WHERE o.id=$1 FOR UPDATE OF o
        """, connection, transaction)) {
        Add(operation, operationId, accountId.Value);
        operationStatus = await operation.ExecuteScalarAsync(ct) as string;
    }
    if (operationStatus is null) return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (operationStatus == "closed") return Results.Conflict(new { error = "black_ops_operation_closed" });
    if (request.AssignedTo is Guid assignee) {
        await using var member = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)", connection, transaction);
        Add(member, operationId, assignee);
        if (await member.ExecuteScalarAsync(ct) is not true) return Results.BadRequest(new { error = "black_ops_task_assignee_must_be_member" });
    }
    await using (var insert = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_tasks(id,operation,title,description,priority,assigned_to,due_at,created_by)
        VALUES($1,$2,$3,$4,$5,$6,$7,$8)
        """, connection, transaction)) {
        Add(insert, taskId, operationId, title, description, request.Priority, (object?)request.AssignedTo ?? DBNull.Value,
            (object?)(request.DueAt?.UtcDateTime) ?? DBNull.Value, accountId.Value);
        await insert.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'task_created',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Task {taskId:D} created: {title}; priority {request.Priority}; due {(request.DueAt?.ToString("O") ?? "not set")}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    if (request.AssignedTo is Guid recipient && recipient != accountId.Value)
    {
        await using var notification = new NpgsqlCommand("""
            INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary)
            SELECT member.account,NULL,operation.id,$3,'Вам назначена задача «'||task.title||'» операции «'||operation.title||'».'
            FROM astatradon.black_ops_operations operation
            JOIN astatradon.black_ops_operation_tasks task ON task.operation=operation.id AND task.id=$4
            JOIN astatradon.black_ops_operation_members member ON member.operation=operation.id AND member.account=$2
            JOIN astatradon.accounts account ON account.id=member.account AND account.confirmed AND account.deleted_at IS NULL
            JOIN astatradon.black_ops_access access ON access.account=member.account AND access.enabled AND access.role_key='BlackOperationsSpecialist' AND access.permissions @> ARRAY['ManageTasks']::text[]
            JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable AND role.permissions @> ARRAY['AccessBlackOperations']::text[]
            JOIN astatradon.account_mfa mfa ON mfa.account=member.account AND mfa.enabled_at IS NOT NULL
            WHERE operation.id=$1 AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state moderation
              WHERE moderation.account=member.account AND (moderation.blocked OR moderation.suspended_until>now()))
            ON CONFLICT(account,event_key) DO NOTHING
            """, connection, transaction);
        Add(notification, operationId, recipient, "blackops:task:" + Guid.NewGuid().ToString("N"), taskId);
        await notification.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Created($"/black-ops/operations/{operationId:D}/tasks", new {
        id = taskId, operationId, title, description, priority = request.Priority, status = "open", assignedTo = request.AssignedTo, dueAt = request.DueAt
    });
});

app.MapPost("/black-ops/operations/{operationId:guid}/task-templates", async (Guid operationId, HttpContext ctx, BlackOperationsTaskTemplateRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50) return Results.Unauthorized();
    bool custom = request.TemplateId == "custom_v1";
    if (!custom && request.Steps is { Length: > 0 })
        return Results.BadRequest(new { error = "unexpected_custom_workflow_steps" });
    if (custom && !AstatRadon.Core.Tools.CustomWorkflowDefinition.IsValid(request.Steps))
        return Results.BadRequest(new { error = "invalid_custom_workflow" });
    var steps = request.TemplateId switch
    {
        "division_handoff_v1" => new (string Title, string Description, int Priority)[] {
            ("INTELLIGENCE · зарегистрировать источники", "Записать происхождение, время, ограничения и исходную гипотезу. Передавать только необходимые материалы.", 1),
            ("TRANSFER · передать материал специалисту", "Указать получателя, идентификаторы материалов и контрольные суммы. Проверить разрешения получателя на операцию.", 1),
            ("REVIEW · проверить основание и область", "Независимо проверить источники, достоверность и правовое основание. Зафиксировать решение и точные границы разрешённых проверок.", 1),
            ("BLACK OPS · провести разрешённый анализ", "Выполнять только одобренные проверки в пределах области. Записать методы, результаты, ограничения и ссылки на материалы.", 1),
            ("FORENSICS · проверить доказательства", "Сверить оригиналы, копии, SHA-256 и цепочку хранения. Записать расхождения и ограничения проверки.", 1),
            ("RESPONSE · согласовать дальнейшие действия", "Ответственный оценивает варианты для управляемых активов, влияние и откат. Записать отдельное решение и исполнителя.", 2),
            ("REPORT · оформить итоговую передачу", "Подготовить отчёт со ссылками на источники, фактами, гипотезами, ограничениями и решением ответственного. Внешняя отправка выполняется отдельно.", 2)
        },
        "evidence_intake_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить основание и разрешённую область", "Сверить основание операции и точные scope-элементы до внешних запросов.", 1),
            ("Зафиксировать происхождение материала", "Записать источник, время получения и контекст передачи без изменения оригинала.", 1),
            ("Проверить копию и контрольную сумму", "Сверить размер и SHA-256 копии, записать результат и обнаруженные расхождения.", 2),
            ("Провести независимую проверку и оформить вывод", "Отделить подтверждённые факты от гипотез и сохранить обоснование проверки.", 2)
        },
        "vulnerability_triage_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить актив и точную область разрешения", "Сверить технологический актив и его scope-reference с точной записью в разрешённой области операции.", 1),
            ("Зафиксировать точный CPE и источник версии", "Записать полный CPE 2.3, источник наблюдения и время; wildcard версии не использовать.", 1),
            ("Проверить условия применимости CVE", "Сопоставить NVD applicability match с продуктом, версией и конфигурацией; совпадение CPE само по себе не подтверждает наличие уязвимости.", 1),
            ("Сверить CVSS, CISA KEV и FIRST EPSS", "Зафиксировать источники и время проверки; CVSS — оценка серьёзности, KEV — известная эксплуатация, EPSS — вероятность наблюдения эксплуатации, ни один показатель не доказывает применимость.", 2),
            ("Провести независимую оценку и назначить дальнейший шаг", "Ответственный аналитик документирует подтверждённые факты, гипотезы, ограничения и решение без запуска эксплойта.", 2)
        },
        "dns_observation_triage_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить точное DNS-наблюдение и разрешённую область", "Сверить точное имя, тип запроса, источник и запись области активной операции; DNS-наблюдение не подтверждает владение доменом или разрешение на активную проверку.", 1),
            ("Зафиксировать ответ, источник и время наблюдения", "Сохранить ограниченный исходный ответ, источник и время получения; классифицировать запись только как зацепку без вывода о текущем хосте или сервисе.", 1),
            ("Сопоставить с инвентарём операции и пассивным контекстом", "Проверить существующие записи и пассивный контекст CT; не выполнять активное разрешение, сканирование или проверку доступности.", 2),
            ("Провести независимый разбор и записать решение", "Ответственный участник документирует подтверждённые факты, ограничения и причину сохранения, обновления или отклонения зацепки.", 2)
        },
        "incident_response_planning_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить полномочия и границы реагирования", "Указать затронутые собственные активы, ответственное лицо, основание и конкретные разрешённые действия. Подозрение само по себе не даёт разрешения на доступ к чужим системам.", 1),
            ("Сохранить доступные сведения и происхождение", "Зафиксировать источник, время, контекст и контрольные суммы уже полученных материалов; не изменять оригиналы и не собирать данные за пределами полномочий.", 1),
            ("Подготовить варианты сдерживания и восстановления", "Документировать предлагаемые действия для собственных или управляемых систем, ожидаемое влияние, риски, владельца решения и способ отката. Этот шаблон ничего не изолирует и не блокирует автоматически.", 1),
            ("Получить независимое одобрение и оформить передачу", "Записать решение ответственного лица, ограничения, уведомления компетентным внутренним специалистам или провайдерам и критерии завершения. Не выполнять ответные атаки.", 2)
        },
        "nemesis_response_coordination_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить полномочия, затронутый актив и руководителя реагирования", "Указать точный собственный или управляемый актив, основание, ответственного владельца и предел разрешённых действий. Не расширять область по одному подозрению.", 1),
            ("Собрать проверяемые признаки инцидента и сохранить состояние", "Записать источники, время, SHA-256 доступных материалов и неопределённости; сохранить оригиналы. Этот шаблон не собирает данные с устройства.", 1),
            ("Подготовить варианты сдерживания и восстановления", "Для каждого варианта описать ожидаемый защитный эффект, риск, влияние на пользователей, ответственного, критерий успеха и обратимый способ восстановления. Ничего не изолировать и не блокировать автоматически.", 1),
            ("Получить отдельное одобрение и координировать разрешённые действия", "Зафиксировать одобрившего, точный актив, срок, выбранное действие и исполнителя. Любая изоляция или блокировка выполняется ответственным оператором отдельно в принадлежащей или управляемой инфраструктуре.", 2),
            ("Проверить восстановление, уведомления и итоговый отчёт", "Записать ручное подтверждение восстановления, оставшиеся риски, внутренние уведомления или подготовку внешней передачи и ограничения итогов. Не выполнять ответные атаки и не отправлять данные автоматически.", 2)
        },
        "forensic_acquisition_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить полномочия, объект и цель сбора", "Зафиксировать законное основание, владельца или ответственное лицо, точный объект, разрешённый метод и границы. Не получать данные за пределами предоставленных полномочий.", 1),
            ("Зафиксировать исходное состояние и контекст", "Записать идентификатор объекта, источник, время и часовой пояс, состояние при получении, оператора и применённое оборудование или версию инструмента; не изменять оригинал.", 1),
            ("Создать рабочую копию и проверить целостность", "Сохранить оригинал отдельно, вычислить SHA-256 оригинала и копии, сравнить значения и описать ошибки чтения или ограничения. Хеш подтверждает совпадение байтов, но не происхождение и не время.", 1),
            ("Оформить передачу и непрерывность хранения", "Для каждой передачи записать отправителя, получателя, время, цель, упаковку или место хранения и контрольную сумму; отметить все разрывы или неизвестные промежутки.", 2),
            ("Провести независимую проверку и определить ограничения", "Второй специалист сверяет записи и хеши, отделяет подтверждённое от заявленного и документирует ограничения. Этот шаблон не выполняет сбор с устройств и не подтверждает юридическую допустимость.", 2)
        },
        "malware_static_triage_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить полномочия, источник и границы анализа", "Зафиксировать основание, источник и точную копию образца. Не запускать файл и не передавать его внешним сервисам без отдельного разрешения.", 1),
            ("Зафиксировать размер и SHA-256 образца", "Записать путь в защищённом хранилище, размер и локально рассчитанный SHA-256; сохранить оригинал неизменным и ограничить доступ.", 1),
            ("Провести только согласованный статический осмотр", "Документировать инструмент и версию, строки, формат, метаданные и результаты доступных локальных проверок. Этот шаг не исполняет образец и сам по себе не подтверждает вредоносность.", 1),
            ("Разобрать сигнатурные и репутационные совпадения", "Записать точную версию набора правил или источник, время, необработанный статус и ограничения. Совпадение или отсутствие совпадений не является окончательным выводом.", 2),
            ("Получить независимую оценку и оформить решение", "Второй участник проверяет происхождение и результаты, разделяет наблюдения и гипотезы и документирует ограничения. Изоляция, очистка и запуск файла этим шаблоном не выполняются.", 2)
        },
        "responsible_handoff_v1" => new (string Title, string Description, int Priority)[] {
            ("Подтвердить полномочия, получателя и цель передачи", "Зафиксировать ответственное лицо, основание и конкретно выбранную организацию или контакт. Подозрение не подтверждает полномочия; шаблон сам никому ничего не отправляет.", 1),
            ("Собрать проверяемую хронологию и происхождение", "Указать время и часовой пояс, источники, цепочку получения и SHA-256 приложенных материалов. Не менять оригиналы и не превращать порядок записи в доказательство точного времени события.", 1),
            ("Разделить факты, гипотезы и неизвестное", "Для каждого вывода указать источник и ограничения; явно оставить неизвестное неизвестным. Не приписывать действия лицам без независимых подтверждений.", 1),
            ("Минимизировать данные и проверить вложения", "Удалить из копии ненужные персональные данные, учётные данные, токены и секреты; сохранить неизменный оригинал отдельно. Проверить, что каждый файл нужен выбранному получателю.", 2),
            ("Получить независимую проверку перед передачей", "Другой ответственный специалист проверяет основание, область, адресата, факты, гипотезы, ограничения и состав вложений. Экспорт и внешняя отправка выполняются отдельно вне этого шаблона.", 2)
        },
        "custom_v1" => request.Steps!.Select(step => (Title: step.Title!.Trim(), Description: step.Description!.Trim(), Priority: step.Priority)).ToArray(),
        _ => Array.Empty<(string Title, string Description, int Priority)>()
    };
    if (steps.Length == 0) return Results.BadRequest(new { error = "invalid_black_ops_task_template" });
    var accountId = await SignedInAccountId(db, ctx, ct);
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageTasks", ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);

    var taskIds = steps.Select(_ => Guid.NewGuid()).ToArray();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    string? operationStatus;
    await using (var operation = new NpgsqlCommand("SELECT o.status FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead' WHERE o.id=$1 FOR UPDATE OF o", connection, transaction)) {
        Add(operation, operationId, accountId.Value);
        operationStatus = await operation.ExecuteScalarAsync(ct) as string;
    }
    if (operationStatus is null) return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (operationStatus == "closed") return Results.Conflict(new { error = "black_ops_operation_closed" });

    for (var index = 0; index < steps.Length; index++) {
        var step = steps[index];
        await using (var insert = new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_tasks(id,operation,title,description,priority,created_by,requires_independent_review) VALUES($1,$2,$3,$4,$5,$6,$7)", connection, transaction)) {
            Add(insert, taskIds[index], operationId, step.Title, step.Description, step.Priority, accountId.Value,
                custom ? request.Steps![index].RequiresIndependentReview :
                AstatRadon.Core.Tools.WorkflowTemplateReview.Required(request.TemplateId, index, steps.Length));
            await insert.ExecuteNonQueryAsync(ct);
        }
        await using (var audit = new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'task_created',$3)", connection, transaction)) {
            Add(audit, operationId, accountId.Value, $"Template {request.TemplateId} · task {taskIds[index]:D} · step {index + 1}/{steps.Length} · {step.Title}");
            await audit.ExecuteNonQueryAsync(ct);
        }
        var parents = custom ? request.Steps![index].DependsOn! : index == 0 ? Array.Empty<int>() : new[] { index - 1 };
        foreach (var parent in parents)
        {
            await using (var dependency = new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_task_dependencies(operation,task,depends_on,created_by,template_protected) VALUES($1,$2,$3,$4,true)", connection, transaction))
            {
                Add(dependency, operationId, taskIds[index], taskIds[parent], accountId.Value);
                await dependency.ExecuteNonQueryAsync(ct);
            }
            await using var audit = new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'task_dependency_added',$3)", connection, transaction);
            Add(audit, operationId, accountId.Value, $"Template {request.TemplateId} · task {taskIds[index]:D} depends on {taskIds[parent]:D}");
            await audit.ExecuteNonQueryAsync(ct);
        }
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Created($"/black-ops/operations/{operationId:D}/tasks", new {
        templateId = request.TemplateId,
        tasks = steps.Select((step, index) => new { id = taskIds[index], title = step.Title, description = step.Description, priority = step.Priority,
            requiresIndependentReview = custom ? request.Steps![index].RequiresIndependentReview :
                AstatRadon.Core.Tools.WorkflowTemplateReview.Required(request.TemplateId, index, steps.Length),
            dependsOn = custom ? request.Steps![index].DependsOn!.Select(parent => taskIds[parent]).ToArray() : index == 0 ? Array.Empty<Guid>() : new[] { taskIds[index - 1] } }).ToArray()
    });
});

app.MapPost("/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/dependencies", async (Guid operationId, Guid taskId, HttpContext ctx, BlackOperationsTaskDependencyRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var auth=ctx.Request.Headers.Authorization.ToString(); if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    var reason=request.Reason?.Trim(); if(request.DependsOn==Guid.Empty||reason is null||reason.Length is <8 or >500)return Results.BadRequest(new{error="invalid_black_ops_task_dependency"});
    var actor=await SignedInAccountId(db,ctx,ct); if(actor is null)return Results.Unauthorized(); if(!await BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,"ManageTasks",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct); await using var transaction=await connection.BeginTransactionAsync(ct);
    string? operationStatus;
    await using(var lockOperation=new NpgsqlCommand("SELECT o.status FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead' WHERE o.id=$1 FOR UPDATE OF o",connection,transaction)){Add(lockOperation,operationId,actor.Value);operationStatus=await lockOperation.ExecuteScalarAsync(ct) as string;}
    if(operationStatus is null)return Results.StatusCode(403); if(operationStatus=="closed")return Results.Conflict(new{error="black_ops_operation_closed"});
    await using(var validate=new NpgsqlCommand("SELECT status FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND id=$2 FOR UPDATE",connection,transaction)){Add(validate,operationId,taskId);if(await validate.ExecuteScalarAsync(ct) as string!="open")return Results.Conflict(new{error="black_ops_task_dependency_target_must_be_open"});}
    await using(var cycle=new NpgsqlCommand(""" WITH RECURSIVE prerequisites(id) AS (SELECT $3::uuid UNION SELECT d.depends_on FROM astatradon.black_ops_operation_task_dependencies d JOIN prerequisites p ON d.task=p.id WHERE d.operation=$1) SELECT EXISTS(SELECT 1 FROM prerequisites WHERE id=$2) """,connection,transaction)){Add(cycle,operationId,taskId,request.DependsOn);if(await cycle.ExecuteScalarAsync(ct) is true)return Results.Conflict(new{error="black_ops_task_dependency_cycle"});}
    await using(var existing=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_task_dependencies WHERE operation=$1 AND task=$2 AND depends_on=$3)",connection,transaction)){Add(existing,operationId,taskId,request.DependsOn);if(await existing.ExecuteScalarAsync(ct) is true)return Results.Conflict(new{error="black_ops_task_dependency_exists"});}
    await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_task_dependencies(operation,task,depends_on,created_by) SELECT $1,$2,$3,$4 WHERE EXISTS(SELECT 1 FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND id=$2) AND EXISTS(SELECT 1 FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND id=$3) ON CONFLICT DO NOTHING",connection,transaction)){Add(insert,operationId,taskId,request.DependsOn,actor.Value);if(await insert.ExecuteNonQueryAsync(ct)!=1)return Results.BadRequest(new{error="black_ops_task_dependency_must_be_distinct_member_of_operation"});}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'task_dependency_added',$3)",connection,transaction)){Add(audit,operationId,actor.Value,$"Task {taskId:D} depends on task {request.DependsOn:D}: {reason}");await audit.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.Created($"/black-ops/operations/{operationId:D}/tasks/{taskId:D}/dependencies",new{taskId,dependsOn=request.DependsOn});
});

app.MapPost("/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/dependencies/{dependsOn:guid}/remove", async (
    Guid operationId, Guid taskId, Guid dependsOn, HttpContext ctx, BlackOperationsTaskDependencyRequest request, CancellationToken ct) =>
{
    if (db is null) return Results.StatusCode(503);
    var reason = request.Reason?.Trim();
    if (dependsOn == Guid.Empty || dependsOn != request.DependsOn || reason is null || reason.Length is < 8 or > 500)
        return Results.BadRequest(new { error = "invalid_dependency_removal" });
    var actor = await SignedInAccountId(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, actor.Value, "ManageTasks", ct)) return Results.StatusCode(403);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    await using (var operation = new NpgsqlCommand("""
        SELECT o.status FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead'
        WHERE o.id=$1 FOR UPDATE OF o
        """, connection, transaction)) {
        Add(operation, operationId, actor.Value);
        var state = await operation.ExecuteScalarAsync(ct) as string;
        if (state is null) return Results.StatusCode(403);
        if (state == "closed") return Results.Conflict(new { error = "black_ops_operation_closed" });
    }
    await using (var target = new NpgsqlCommand("""
        SELECT status, EXISTS(
            SELECT 1 FROM astatradon.black_ops_operation_tasks prerequisite
            WHERE prerequisite.operation=$1 AND prerequisite.id=$3 AND prerequisite.requires_independent_review)
        FROM astatradon.black_ops_operation_tasks
        WHERE operation=$1 AND id=$2 AND NOT requires_independent_review FOR UPDATE
        """, connection, transaction)) {
        Add(target, operationId, taskId, dependsOn);
        await using var reader = await target.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct) || reader.GetString(0) != "open")
            return Results.Conflict(new { error = "black_ops_task_dependency_target_must_be_open" });
        if (reader.GetBoolean(1))
            return Results.Conflict(new { error = "black_ops_independent_review_dependency_required" });
    }
    await using (var protection = new NpgsqlCommand("""
        SELECT template_protected FROM astatradon.black_ops_operation_task_dependencies
        WHERE operation=$1 AND task=$2 AND depends_on=$3
        """, connection, transaction)) {
        Add(protection, operationId, taskId, dependsOn);
        var protectedEdge = await protection.ExecuteScalarAsync(ct);
        if (protectedEdge is null) return Results.NotFound();
        if (protectedEdge is true) return Results.Conflict(new { error = "black_ops_template_dependency_required" });
    }
    await using (var remove = new NpgsqlCommand("""
        DELETE FROM astatradon.black_ops_operation_task_dependencies
        WHERE operation=$1 AND task=$2 AND depends_on=$3
        """, connection, transaction)) {
        Add(remove, operationId, taskId, dependsOn);
        if (await remove.ExecuteNonQueryAsync(ct) != 1) return Results.NotFound();
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'task_dependency_removed',$3)
        """, connection, transaction)) {
        Add(audit, operationId, actor.Value, $"Task {taskId:D} no longer depends on {dependsOn:D}: {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { taskId, dependsOn });
});

app.MapPost("/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/status", async (Guid operationId, Guid taskId, HttpContext ctx, BlackOperationsTaskStatusRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50) return Results.Unauthorized();
    var nextStatus = request.Status?.Trim().ToLowerInvariant();
    var reason = request.Reason?.Trim();
    if (nextStatus is not ("open" or "in_progress" or "done" or "cancelled") || reason is null || reason.Length is < 8 or > 500)
        return Results.BadRequest(new { error = "invalid_black_ops_task_status" });
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        if (await actor.ExecuteScalarAsync(ct) is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "UpdateAssignedTasks", ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    string? currentStatus;
    Guid? assignedTo;
    string? memberRole;
    string? operationStatus;
    bool requiresIndependentReview;
    DateTime taskUpdatedAt;
    await using (var current = new NpgsqlCommand("""
        SELECT t.status,t.assigned_to,m.member_role,o.status,t.requires_independent_review,t.updated_at
        FROM astatradon.black_ops_operation_tasks t
        JOIN astatradon.black_ops_operations o ON o.id=t.operation
        JOIN astatradon.black_ops_operation_members m ON m.operation=t.operation AND m.account=$3
        WHERE t.operation=$1 AND t.id=$2 FOR UPDATE OF t,o
        """, connection, transaction)) {
        Add(current, operationId, taskId, accountId.Value);
        await using var reader = await current.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
        currentStatus = reader.GetString(0);
        assignedTo = reader.IsDBNull(1) ? null : reader.GetGuid(1);
        memberRole = reader.GetString(2);
        operationStatus = reader.GetString(3);
        requiresIndependentReview = reader.GetBoolean(4);
        taskUpdatedAt = reader.GetDateTime(5);
    }
    if (memberRole != "lead" && assignedTo != accountId) return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (operationStatus == "closed") return Results.Conflict(new { error = "black_ops_operation_closed" });
    if (request.ExpectedUpdatedAt is not null && request.ExpectedUpdatedAt.Value.UtcDateTime != taskUpdatedAt)
        return Results.Conflict(new { error = "black_ops_task_changed_reload_required" });
    var reviewDecision = request.ReviewDecision?.Trim().ToLowerInvariant();
    if (requiresIndependentReview && nextStatus == "done" && reviewDecision is not ("approved" or "rejected"))
        return Results.BadRequest(new { error = "black_ops_review_decision_required" });
    if (reviewDecision is not null && (!requiresIndependentReview || nextStatus != "done"))
        return Results.BadRequest(new { error = "unexpected_black_ops_review_decision" });
    if (requiresIndependentReview && nextStatus == "in_progress" && (memberRole == "lead" || assignedTo != accountId))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (requiresIndependentReview && nextStatus == "cancelled")
        return Results.Conflict(new { error = "black_ops_independent_review_cannot_be_cancelled" });
    if (requiresIndependentReview && nextStatus == "done" && (memberRole == "lead" || assignedTo != accountId))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    if(nextStatus=="in_progress"){
        await using var prerequisites=new NpgsqlCommand("SELECT count(*) FROM astatradon.black_ops_operation_task_dependencies d JOIN astatradon.black_ops_operation_tasks prerequisite ON prerequisite.operation=d.operation AND prerequisite.id=d.depends_on WHERE d.operation=$1 AND d.task=$2 AND (prerequisite.status<>'done' OR (prerequisite.requires_independent_review AND prerequisite.review_decision IS DISTINCT FROM 'approved'))",connection,transaction);
        Add(prerequisites,operationId,taskId);var blockedCount=Convert.ToInt32(await prerequisites.ExecuteScalarAsync(ct),System.Globalization.CultureInfo.InvariantCulture);
        if(blockedCount>0)return Results.Conflict(new{error="black_ops_task_prerequisites_unresolved",unresolvedPrerequisiteCount=blockedCount});
    }
    if (!requiresIndependentReview && currentStatus == "cancelled" && nextStatus == "open" && memberRole != "lead")
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (requiresIndependentReview && nextStatus == "open" && (memberRole == "lead" || assignedTo != accountId))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (requiresIndependentReview && currentStatus == "done" && nextStatus == "open") {
        await using var downstream = new NpgsqlCommand("""
            WITH RECURSIVE dependents(id) AS (
                SELECT task FROM astatradon.black_ops_operation_task_dependencies
                WHERE operation=$1 AND depends_on=$2
                UNION
                SELECT d.task FROM astatradon.black_ops_operation_task_dependencies d
                JOIN dependents p ON d.depends_on=p.id WHERE d.operation=$1
            )
            SELECT EXISTS(SELECT 1 FROM dependents d
                JOIN astatradon.black_ops_operation_tasks t ON t.id=d.id AND t.operation=$1
                WHERE t.status IN ('in_progress','done'))
            """, connection, transaction);
        Add(downstream, operationId, taskId);
        if (await downstream.ExecuteScalarAsync(ct) is true)
            return Results.Conflict(new { error = "black_ops_review_has_started_dependents" });
    }
    var allowedTransition = (requiresIndependentReview && currentStatus == "done" && nextStatus == "open") || (!requiresIndependentReview && currentStatus == "cancelled" && nextStatus == "open") || (currentStatus, nextStatus) is
        ("open", "in_progress") or ("open", "cancelled") or
        ("in_progress", "open") or ("in_progress", "done") or ("in_progress", "cancelled");
    if (!allowedTransition) return Results.Conflict(new { error = "invalid_black_ops_task_status_transition", currentStatus });
    await using (var update = new NpgsqlCommand("UPDATE astatradon.black_ops_operation_tasks SET status=$2,review_decision=$3,updated_at=GREATEST(clock_timestamp(),updated_at+interval '1 microsecond') WHERE id=$1", connection, transaction)) {
        Add(update, taskId, nextStatus, (object?)reviewDecision ?? DBNull.Value);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'task_status_changed',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Task {taskId:D}: {currentStatus} -> {nextStatus}{(reviewDecision is null ? "" : " · review=" + reviewDecision)}: {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { id = taskId, operationId, previousStatus = currentStatus, status = nextStatus });
});

app.MapPost("/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/assignee", async (Guid operationId, Guid taskId, HttpContext ctx, BlackOperationsTaskAssigneeRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50) return Results.Unauthorized();
    var reason = request.Reason?.Trim();
    if (reason is null || reason.Length is < 8 or > 500) return Results.BadRequest(new { error = "invalid_black_ops_task_assignee" });
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        if (await actor.ExecuteScalarAsync(ct) is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageTasks", ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    string? operationStatus;
    Guid? currentAssignee;
    bool requiresIndependentReview;
    string taskStatus;
    DateTime updatedAt;
    await using (var current = new NpgsqlCommand("""
        SELECT o.status,t.assigned_to,t.requires_independent_review,t.status,t.updated_at FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_tasks t ON t.operation=o.id
        JOIN astatradon.black_ops_operation_members lead ON lead.operation=o.id AND lead.account=$3 AND lead.member_role='lead'
        WHERE o.id=$1 AND t.id=$2 FOR UPDATE OF o,t
        """, connection, transaction)) {
        Add(current, operationId, taskId, accountId.Value);
        await using var reader = await current.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
        operationStatus = reader.GetString(0);
        currentAssignee = reader.IsDBNull(1) ? null : reader.GetGuid(1);
        requiresIndependentReview = reader.GetBoolean(2);
        taskStatus = reader.GetString(3);
        updatedAt = reader.GetDateTime(4);
    }
    if (operationStatus == "closed") return Results.Conflict(new { error = "black_ops_operation_closed" });
    if (requiresIndependentReview && taskStatus != "open")
        return Results.Conflict(new { error = "black_ops_review_task_resolved" });
    if (requiresIndependentReview && request.AssignedTo == accountId)
        return Results.BadRequest(new { error = "black_ops_review_requires_non_lead" });
    if (request.AssignedTo is Guid nextAssignee) {
        await using var member = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2 AND (NOT $3 OR member_role<>'lead'))", connection, transaction);
        Add(member, operationId, nextAssignee, requiresIndependentReview);
        if (await member.ExecuteScalarAsync(ct) is not true) return Results.BadRequest(new { error = "black_ops_task_assignee_must_be_member" });
    }
    if (request.ExpectedUpdatedAt is null || request.ExpectedUpdatedAt.Value.UtcDateTime != updatedAt)
        return Results.Conflict(new { error = "black_ops_task_changed_reload_required" });
    if (currentAssignee == request.AssignedTo) return Results.Conflict(new { error = "black_ops_task_assignee_unchanged" });
    await using (var update = new NpgsqlCommand("UPDATE astatradon.black_ops_operation_tasks SET assigned_to=$2,updated_at=GREATEST(clock_timestamp(),updated_at+interval '1 microsecond') WHERE id=$1", connection, transaction)) {
        Add(update, taskId, (object?)request.AssignedTo ?? DBNull.Value);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'task_assigned',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Task {taskId:D}: {currentAssignee?.ToString("D") ?? "unassigned"} -> {request.AssignedTo?.ToString("D") ?? "unassigned"}: {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    if (request.AssignedTo is Guid recipient && recipient != accountId.Value)
    {
        await using var notification = new NpgsqlCommand("""
            INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary)
            SELECT member.account,NULL,operation.id,$3,'Вам назначена задача «'||task.title||'» операции «'||operation.title||'».'
            FROM astatradon.black_ops_operations operation
            JOIN astatradon.black_ops_operation_tasks task ON task.operation=operation.id AND task.id=$4
            JOIN astatradon.black_ops_operation_members member ON member.operation=operation.id AND member.account=$2
            JOIN astatradon.accounts account ON account.id=member.account AND account.confirmed AND account.deleted_at IS NULL
            JOIN astatradon.black_ops_access access ON access.account=member.account AND access.enabled AND access.role_key='BlackOperationsSpecialist' AND access.permissions @> ARRAY['ManageTasks']::text[]
            JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable AND role.permissions @> ARRAY['AccessBlackOperations']::text[]
            JOIN astatradon.account_mfa mfa ON mfa.account=member.account AND mfa.enabled_at IS NOT NULL
            WHERE operation.id=$1 AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state moderation
              WHERE moderation.account=member.account AND (moderation.blocked OR moderation.suspended_until>now()))
            ON CONFLICT(account,event_key) DO NOTHING
            """, connection, transaction);
        Add(notification, operationId, recipient, "blackops:task:" + Guid.NewGuid().ToString("N"), taskId);
        await notification.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { id = taskId, operationId, assignedTo = request.AssignedTo });
});

app.MapPost("/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/due-date", async (Guid operationId, Guid taskId, HttpContext ctx, BlackOperationsTaskDueDateRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50) return Results.Unauthorized();
    var reason = request.Reason?.Trim();
    if (reason is null || reason.Length is < 8 or > 500) return Results.BadRequest(new { error = "invalid_black_ops_task_due_date" });
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        if (await actor.ExecuteScalarAsync(ct) is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageTasks", ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    DateTime? previousDueAt;
    DateTime updatedAt;
    string? operationStatus;
    await using (var check = new NpgsqlCommand("""
        SELECT o.status,t.due_at,t.updated_at FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead'
        JOIN astatradon.black_ops_operation_tasks t ON t.operation=o.id AND t.id=$3
        WHERE o.id=$1 FOR UPDATE OF o,t
        """, connection, transaction)) {
        Add(check, operationId, accountId.Value, taskId);
        await using var reader = await check.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
        operationStatus = reader.GetString(0);
        previousDueAt = reader.IsDBNull(1) ? null : reader.GetDateTime(1);
        updatedAt = reader.GetDateTime(2);
    }
    if (operationStatus == "closed") return Results.Conflict(new { error = "black_ops_operation_closed" });
    if (request.ExpectedUpdatedAt is null || request.ExpectedUpdatedAt.Value.UtcDateTime != updatedAt)
        return Results.Conflict(new { error = "black_ops_task_changed_reload_required" });
    var nextDueAt = request.DueAt?.UtcDateTime;
    if (previousDueAt == nextDueAt) return Results.BadRequest(new { error = "black_ops_task_due_date_unchanged" });
    await using (var update = new NpgsqlCommand("UPDATE astatradon.black_ops_operation_tasks SET due_at=$2,updated_at=GREATEST(clock_timestamp(),updated_at+interval '1 microsecond') WHERE id=$1", connection, transaction)) {
        Add(update, taskId, (object?)nextDueAt ?? DBNull.Value);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'task_due_date_changed',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Task {taskId:D} deadline changed from {(previousDueAt?.ToString("O") ?? "not set")} to {(nextDueAt?.ToString("O") ?? "not set")}: {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { taskId, dueAt = request.DueAt });
});

app.MapPost("/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/priority", async (Guid operationId, Guid taskId, HttpContext ctx, BlackOperationsTaskPriorityRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50) return Results.Unauthorized();
    var reason = request.Reason?.Trim();
    if (reason is null || reason.Length is < 8 or > 500) return Results.BadRequest(new { error = "invalid_black_ops_task_priority" });
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        if (await actor.ExecuteScalarAsync(ct) is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageTasks", ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    short previousPriority;
    DateTime updatedAt;
    string? operationStatus;
    await using (var check = new NpgsqlCommand("""
        SELECT o.status,t.priority,t.updated_at FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead'
        JOIN astatradon.black_ops_operation_tasks t ON t.operation=o.id AND t.id=$3
        WHERE o.id=$1 FOR UPDATE OF o,t
        """, connection, transaction)) {
        Add(check, operationId, accountId.Value, taskId);
        await using var reader = await check.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
        operationStatus = reader.GetString(0);
        previousPriority = reader.GetInt16(1);
        updatedAt = reader.GetDateTime(2);
    }
    if (operationStatus == "closed") return Results.Conflict(new { error = "black_ops_operation_closed" });
    if (request.ExpectedUpdatedAt is null || request.ExpectedUpdatedAt.Value.UtcDateTime != updatedAt)
        return Results.Conflict(new { error = "black_ops_task_changed_reload_required" });
    if (request.Priority is < 1 or > 3) return Results.BadRequest(new { error = "invalid_black_ops_task_priority" });
    if (previousPriority == request.Priority) return Results.BadRequest(new { error = "black_ops_task_priority_unchanged" });
    await using (var update = new NpgsqlCommand("UPDATE astatradon.black_ops_operation_tasks SET priority=$2,updated_at=GREATEST(clock_timestamp(),updated_at+interval '1 microsecond') WHERE id=$1", connection, transaction)) {
        Add(update, taskId, (short)request.Priority);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'task_priority_changed',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Task {taskId:D} priority changed from {previousPriority} to {request.Priority}: {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { taskId, priority = request.Priority });
});

app.MapPost("/black-ops/operations", async (HttpContext ctx, BlackOperationsCreateRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    var title = request.Title?.Trim();
    var objective = request.Objective?.Trim();
    var scope = request.AuthorizedScope?.Trim();
    var basis = request.AuthorizationBasis?.Trim();
    if (title is null || title.Length is < 3 or > 160 || objective is null || objective.Length is < 10 or > 4000 ||
        scope is null || scope.Length is < 10 or > 4000 || basis is null || basis.Length is < 8 or > 2000 ||
        request.Priority is < 1 or > 3)
        return Results.BadRequest(new { error = "invalid_black_ops_operation" });

    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageOperations", ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    var operationId = Guid.NewGuid();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    await using (var operation = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operations(id,title,objective,authorized_scope,authorization_basis,priority,created_by)
        VALUES($1,$2,$3,$4,$5,$6,$7)
        """, connection, transaction)) {
        Add(operation, operationId, title, objective, scope, basis, (short)request.Priority, accountId.Value);
        await operation.ExecuteNonQueryAsync(ct);
    }
    await using (var member = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_members(operation,account,member_role,added_by)
        VALUES($1,$2,'lead',$2)
        """, connection, transaction)) {
        Add(member, operationId, accountId.Value);
        await member.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'operation_created',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Draft created; priority={request.Priority}.");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Created("/black-ops/operations", new {
        id = operationId, title, objective, authorizedScope = scope, authorizationBasis = basis,
        priority = request.Priority, status = "draft", createdBy = accountId.Value
    });
});
app.MapGet("/black-ops/operations/{operationId:guid}/draft-revisions", async (Guid operationId, HttpContext ctx, CancellationToken ct) =>
{
    if (db is null) return Results.StatusCode(503);
    var auth = ctx.Request.Headers.Authorization.ToString();
    if (!auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || auth.Length != 50) return Results.Unauthorized();
    Guid? actorId = null;
    await using (var actor = db.CreateCommand("""
        SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(auth[7..])); var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) actorId = id;
    }
    if (actorId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, actorId.Value, "ViewOperations", ct)) return Results.StatusCode(403);
    await using (var member = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")) {
        Add(member, operationId, actorId.Value);
        if (await member.ExecuteScalarAsync(ct) is not true) return Results.StatusCode(403);
    }
    await using var query = db.CreateCommand("""
        SELECT r.id,r.previous_values::text,r.reason,r.created_at,a.name
        FROM astatradon.black_ops_operation_draft_revisions r JOIN astatradon.accounts a ON a.id=r.actor
        WHERE r.operation=$1 ORDER BY r.id DESC LIMIT 100
        """);
    Add(query, operationId);
    await using var reader = await query.ExecuteReaderAsync(ct);
    var rows = new List<object>();
    while (await reader.ReadAsync(ct)) {
        using var previous = System.Text.Json.JsonDocument.Parse(reader.GetString(1));
        rows.Add(new { id=reader.GetInt64(0), previous=previous.RootElement.Clone(), reason=reader.GetString(2),
            createdAt=reader.GetDateTime(3), actor=reader.GetString(4) });
    }
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(rows);
});

app.MapPut("/black-ops/operations/{operationId:guid}", async (Guid operationId, HttpContext ctx, BlackOperationsEditRequest request, CancellationToken ct) =>
{
    if (db is null) return Results.StatusCode(503);
    var auth = ctx.Request.Headers.Authorization.ToString();
    if (!auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || auth.Length != 50) return Results.Unauthorized();
    var title = request.Title?.Trim(); var objective = request.Objective?.Trim();
    var scope = request.AuthorizedScope?.Trim(); var basis = request.AuthorizationBasis?.Trim();
    var reason = request.Reason?.Trim();
    if (title is null || title.Length is < 3 or > 160 || objective is null || objective.Length is < 10 or > 4000 ||
        scope is null || scope.Length is < 10 or > 4000 || basis is null || basis.Length is < 8 or > 2000 ||
        reason is null || reason.Length is < 8 or > 500 || request.Priority is < 1 or > 3)
        return Results.BadRequest(new { error = "invalid_black_ops_operation_edit" });
    Guid? actorId = null;
    await using (var actor = db.CreateCommand("""
        SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(auth[7..])); var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) actorId = id;
    }
    if (actorId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, actorId.Value, "ManageOperations", ct)) return Results.StatusCode(403);
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    await using (var locked = new NpgsqlCommand("""
        SELECT o.status,o.updated_at FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead'
        WHERE o.id=$1 FOR UPDATE OF o
        """, connection, transaction)) {
        Add(locked, operationId, actorId.Value);
        await using var reader = await locked.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.StatusCode(403);
        if (reader.GetString(0) != "draft") return Results.Conflict(new { error = "draft_required" });
        if (request.ExpectedUpdatedAt is not { } expected)
            return Results.BadRequest(new { error = "expected_draft_version_required" });
        if (expected.UtcDateTime != reader.GetDateTime(1).ToUniversalTime())
            return Results.Conflict(new { error = "draft_changed_reload_required" });
    }
    await using (var revision = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_draft_revisions(operation,actor,previous_values,reason)
        SELECT id,$2,jsonb_build_object('title',title,'objective',objective,'authorizedScope',authorized_scope,
          'authorizationBasis',authorization_basis,'priority',priority),$3
        FROM astatradon.black_ops_operations WHERE id=$1
        """, connection, transaction)) {
        Add(revision, operationId, actorId.Value, reason); await revision.ExecuteNonQueryAsync(ct);
    }
    await using (var update = new NpgsqlCommand("""
        UPDATE astatradon.black_ops_operations SET title=$2,objective=$3,authorized_scope=$4,
          authorization_basis=$5,priority=$6,updated_at=greatest(clock_timestamp(),updated_at+interval '1 microsecond') WHERE id=$1
        """, connection, transaction)) {
        Add(update, operationId, title, objective, scope, basis, (short)request.Priority);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var invalidate = new NpgsqlCommand("""
        UPDATE astatradon.black_ops_operation_approvals SET invalidated_at=now()
        WHERE operation=$1 AND invalidated_at IS NULL
        """, connection, transaction)) {
        Add(invalidate, operationId); await invalidate.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'draft_edited',$3)
        """, connection, transaction)) {
        Add(audit, operationId, actorId.Value, reason); await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { id=operationId, status="draft" });
});

app.MapGet("/black-ops/operations/{operationId:guid}/history", async (Guid operationId, long? before, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    if (before is <= 0) return Results.BadRequest(new { error = "invalid_history_cursor" });
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ViewOperations", ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using (var membership = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")) {
        Add(membership, operationId, accountId.Value);
        if (await membership.ExecuteScalarAsync(ct) is not true)
            return Results.StatusCode(StatusCodes.Status403Forbidden);
    }
    await using var command = db.CreateCommand("""
        SELECT h.id,h.action,h.detail,h.created_at,COALESCE(a.name,h.actor::text)
        FROM astatradon.black_ops_operation_audit h
        JOIN astatradon.black_ops_operation_members member ON member.operation=h.operation AND member.account=$2
        LEFT JOIN astatradon.accounts a ON a.id=h.actor
        WHERE h.operation=$1 AND ($3::bigint IS NULL OR h.id<$3) ORDER BY h.id DESC LIMIT 200
        """);
    Add(command, operationId, accountId.Value);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Bigint, Value = (object?)before ?? DBNull.Value });
    await using var reader = await command.ExecuteReaderAsync(ct);
    var history = new List<object>();
    while (await reader.ReadAsync(ct)) history.Add(new {
        id = reader.GetInt64(0), action = reader.GetString(1), detail = reader.GetString(2), createdAt = reader.GetDateTime(3), actor = reader.GetString(4)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(history);
});

app.MapGet("/black-ops/operations/{operationId:guid}/report-versions", async (Guid operationId, int? before, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    if (before is <= 0) return Results.BadRequest(new { error = "invalid_report_version_cursor" });
    var accountId = await SignedInAccountId(db, ctx, ct);
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ViewOperations", ct)) return Results.StatusCode(403);
    await using (var membership = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")) {
        Add(membership, operationId, accountId.Value);
        if (await membership.ExecuteScalarAsync(ct) is not true) return Results.StatusCode(403);
    }
    await using var command = db.CreateCommand("""
        SELECT v.version,v.content,v.sha256,v.reason,v.created_at,COALESCE(a.name,'Удалённый аккаунт')
        FROM astatradon.black_ops_operation_report_versions v
        JOIN astatradon.black_ops_operation_members m ON m.operation=v.operation AND m.account=$2
        LEFT JOIN astatradon.accounts a ON a.id=v.created_by
        WHERE v.operation=$1 AND ($3::integer IS NULL OR v.version < $3) ORDER BY v.version DESC LIMIT 20
        """);
    Add(command, operationId, accountId.Value);
    command.Parameters.Add(new Npgsql.NpgsqlParameter { NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Integer, Value = (object?)before ?? DBNull.Value });
    await using var reader = await command.ExecuteReaderAsync(ct);
    var versions = new List<object>();
    var integrityFailure = false;
    var reportReferences = new HashSet<string>(StringComparer.Ordinal);
    while (await reader.ReadAsync(ct)) {
        var content = reader.GetString(1);
        var recordedHash = reader.GetString(2);
        if (!AstatRadon.Core.Diagnostics.ReportContentIntegrity.Verify(content, recordedHash)) {
            integrityFailure = true;
            continue;
        }
        try {
            if (!AstatRadon.Core.Diagnostics.ReportPreflight.Inspect(content).CanSave)
                return Results.Conflict(new { error = "black_ops_report_reference_check_failed" });
            reportReferences.UnionWith(AstatRadon.Core.Diagnostics.ReportCitationValidator.ExtractReferences(content));
        } catch (ArgumentException) {
            return Results.Conflict(new { error = "black_ops_report_reference_check_failed" });
        }
        versions.Add(new {
            version = reader.GetInt32(0), content, sha256 = recordedHash, integrityVerified = true,
            reason = reader.GetString(3), createdAt = reader.GetDateTime(4), createdBy = reader.GetString(5)
        });
    }
    await reader.DisposeAsync();
    ctx.Response.Headers.CacheControl = "no-store";
    if (integrityFailure) return Results.Conflict(new { error = "black_ops_report_integrity_check_failed" });
    if (!await ReportCitationPermissions.AllowedAsync(db, ctx, accountId.Value, reportReferences, ct))
        return Results.StatusCode(403);
    return Results.Ok(versions);
});

app.MapGet("/black-ops/operations/{operationId:guid}/report-versions/compare", async (
    Guid operationId, int before, int after, HttpContext ctx, CancellationToken ct) =>
{
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    if (before < 1 || after <= before) return Results.BadRequest(new { error = "invalid_report_comparison_versions" });
    var accountId = await SignedInAccountId(db, ctx, ct);
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ViewOperations", ct))
        return Results.StatusCode(403);
    await using (var membership = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)"))
    {
        Add(membership, operationId, accountId.Value);
        if (await membership.ExecuteScalarAsync(ct) is not true) return Results.StatusCode(403);
    }
    await using var command = db.CreateCommand("""
        SELECT v.version,v.content,v.sha256 FROM astatradon.black_ops_operation_report_versions v
        JOIN astatradon.black_ops_operation_members m ON m.operation=v.operation AND m.account=$2
        WHERE v.operation=$1 AND v.version IN ($3,$4)
        """);
    Add(command, operationId, accountId.Value, before, after);
    var versions = new Dictionary<int, (string Content, string Hash)>();
    await using (var reader = await command.ExecuteReaderAsync(ct))
    {
        while (await reader.ReadAsync(ct))
        {
            var content = reader.GetString(1);
            var hash = reader.GetString(2);
            if (!AstatRadon.Core.Diagnostics.ReportContentIntegrity.Verify(content, hash))
                return Results.Conflict(new { error = "black_ops_report_integrity_check_failed" });
            versions.Add(reader.GetInt32(0), (content, hash));
        }
    }
    if (!versions.TryGetValue(before, out var first) || !versions.TryGetValue(after, out var last))
        return Results.NotFound(new { error = "report_version_not_found" });
    string[] comparisonReferences;
    try {
        if (!AstatRadon.Core.Diagnostics.ReportPreflight.Inspect(first.Content).CanSave ||
            !AstatRadon.Core.Diagnostics.ReportPreflight.Inspect(last.Content).CanSave)
            return Results.Conflict(new { error = "black_ops_report_reference_check_failed" });
        comparisonReferences = AstatRadon.Core.Diagnostics.ReportCitationValidator.ExtractReferences(first.Content)
            .Concat(AstatRadon.Core.Diagnostics.ReportCitationValidator.ExtractReferences(last.Content)).ToArray();
    } catch (ArgumentException) {
        return Results.Conflict(new { error = "black_ops_report_reference_check_failed" });
    }
    if (!await ReportCitationPermissions.AllowedAsync(db, ctx, accountId.Value, comparisonReferences, ct))
        return Results.StatusCode(403);
    var comparison = AstatRadon.Core.Diagnostics.ReportVersionComparison.CompareChanges(first.Content, last.Content);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { operationId, before = new { version = before, sha256 = first.Hash },
        after = new { version = after, sha256 = last.Hash }, comparison });
});

app.MapPost("/black-ops/operations/{operationId:guid}/report-versions", async (Guid operationId, HttpContext ctx, BlackOperationsReportVersionRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var content = request.Content;
    var reason = request.Reason?.Trim();
    if (content is null || !AstatRadon.Core.Diagnostics.ReportPreflight.IsValidReason(reason))
        return Results.BadRequest(new { error = "invalid_black_ops_report_version" });
    if (string.IsNullOrWhiteSpace(content) || content.Length > AstatRadon.Core.Diagnostics.ReportPreflight.MaximumCharacters || content.Contains('\0'))
        return Results.BadRequest(new { error = "invalid_black_ops_report_version" });
    var accountId = await SignedInAccountId(db, ctx, ct);
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageOperations", ct)) return Results.StatusCode(403);
    var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    await using (var operationLock = new NpgsqlCommand("""
        SELECT o.id FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead'
        WHERE o.id=$1 AND o.status<>'closed' FOR UPDATE OF o
        """, connection, transaction)) {
        Add(operationLock, operationId, accountId.Value);
        if (await operationLock.ExecuteScalarAsync(ct) is not Guid) return Results.StatusCode(403);
    }
    var preflight = AstatRadon.Core.Diagnostics.ReportPreflight.Inspect(content);
    if (preflight.HasUnsafeControls)
        return Results.BadRequest(new { error = "unsafe_report_controls" });
    if (preflight.TooManyReferences)
        return Results.BadRequest(new { error = "too_many_report_references" });
    if (preflight.MalformedReferences > 0)
        return Results.BadRequest(new { error = "malformed_black_ops_report_reference" });
    IReadOnlyList<string> references;
    try { references = AstatRadon.Core.Diagnostics.ReportCitationValidator.ExtractReferences(content); }
    catch (ArgumentException) { return Results.BadRequest(new { error = "too_many_report_references" }); }
    if (!await ReportCitationPermissions.AllowedAsync(db, ctx, accountId.Value, references, ct))
        return Results.StatusCode(403);
    if (references.Count > 0) {
        await using var known = new NpgsqlCommand("""
            SELECT 'MATERIAL|' || id::text FROM astatradon.black_ops_operation_materials WHERE operation=$1 AND lower('MATERIAL|' || id::text)=ANY($2)
            UNION ALL SELECT 'TASK|' || id::text FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND lower('TASK|' || id::text)=ANY($2)
            UNION ALL SELECT 'ENTITY|' || id::text FROM astatradon.black_ops_operation_entities WHERE operation=$1 AND lower('ENTITY|' || id::text)=ANY($2)
            UNION ALL SELECT 'LINK|' || id::text FROM astatradon.black_ops_operation_entity_links WHERE operation=$1 AND lower('LINK|' || id::text)=ANY($2)
            UNION ALL SELECT 'ASSET|' || id::text FROM astatradon.black_ops_surface_assets WHERE operation=$1 AND lower('ASSET|' || id::text)=ANY($2)
            UNION ALL SELECT 'APPROVAL|' || id::text FROM astatradon.black_ops_operation_approvals WHERE operation=$1 AND lower('APPROVAL|' || id::text)=ANY($2)
            UNION ALL SELECT 'EVENT|' || id::text FROM astatradon.black_ops_operation_audit WHERE operation=$1 AND lower('EVENT|' || id::text)=ANY($2)
            UNION ALL SELECT 'MESSAGE|' || id::text FROM astatradon.black_ops_operation_messages WHERE operation=$1 AND lower('MESSAGE|' || id::text)=ANY($2)
            """, connection, transaction);
        Add(known, operationId, references.Select(reference => reference.ToLowerInvariant()).ToArray());
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using (var reader = await known.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct)) found.Add(reader.GetString(0));
        if (references.Any(reference => !found.Contains(reference)))
            return Results.BadRequest(new { error = "unknown_black_ops_report_reference" });
    }
    int version;
    await using (var nextVersion = new NpgsqlCommand("SELECT COALESCE(max(version),0)+1 FROM astatradon.black_ops_operation_report_versions WHERE operation=$1", connection, transaction)) {
        Add(nextVersion, operationId);
        version = Convert.ToInt32(await nextVersion.ExecuteScalarAsync(ct), System.Globalization.CultureInfo.InvariantCulture);
    }
    if (request.ExpectedVersion is not { } expectedVersion || expectedVersion < 0)
        return Results.BadRequest(new { error = "expected_report_version_required" });
    if (expectedVersion != version - 1)
        return Results.Conflict(new { error = "black_ops_report_changed_reload_required", currentVersion = version - 1 });
    await using (var insert = new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_report_versions(operation,version,content,sha256,reason,created_by) VALUES($1,$2,$3,$4,$5,$6)", connection, transaction)) {
        Add(insert, operationId, version, content, hash, reason!, accountId.Value);
        await insert.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'report_version_created',$3)", connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"Version {version}; SHA-256 {hash}; {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Created($"/black-ops/operations/{operationId:D}/report-versions", new { version, sha256 = hash });
});

app.MapGet("/black-ops/operations/{operationId:guid}/approvals", async (Guid operationId, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    int? pageOffset=null;
    if(ctx.Request.Query.ContainsKey("offset")){if(!int.TryParse(ctx.Request.Query["offset"],out var parsed)||parsed<0||parsed>1000000)return Results.BadRequest(new{error="invalid_approval_offset"});pageOffset=parsed;}
    var auth=ctx.Request.Headers.Authorization.ToString();
    if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    Guid? actorId=null;
    await using(var actor=db.CreateCommand("SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))")) { Add(actor,Digest(auth[7..])); var value=await actor.ExecuteScalarAsync(ct); if(value is Guid id)actorId=id; }
    if(actorId is null)return Results.Unauthorized();
    if(!await BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,"ViewOperations",ct))return Results.StatusCode(403);
    await using(var memberCheck=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)")){Add(memberCheck,operationId,actorId.Value);if(await memberCheck.ExecuteScalarAsync(ct) is not true)return Results.StatusCode(403);}
    await using var command=db.CreateCommand("""
        SELECT a.id,CASE WHEN a.invalidated_at IS NULL THEN a.status ELSE 'invalidated' END,a.request_reason,a.requested_at,COALESCE(requester.name,a.requested_by::text),a.decision_reason,a.decided_at,COALESCE(decider.name,a.decided_by::text),
          EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members m WHERE m.operation=a.operation AND m.account=$2 AND m.member_role<>'lead' AND m.account<>a.requested_by AND a.invalidated_at IS NULL)
        FROM astatradon.black_ops_operation_approvals a JOIN astatradon.black_ops_operation_members mine ON mine.operation=a.operation AND mine.account=$2
        LEFT JOIN astatradon.accounts requester ON requester.id=a.requested_by LEFT JOIN astatradon.accounts decider ON decider.id=a.decided_by
        WHERE a.operation=$1 ORDER BY a.requested_at DESC,a.id LIMIT $3 OFFSET $4
        """); Add(command,operationId,actorId.Value);
    command.Parameters.Add(new Npgsql.NpgsqlParameter{NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Integer,Value=pageOffset.HasValue?(object)200:DBNull.Value});
    Add(command,pageOffset??0); await using var reader=await command.ExecuteReaderAsync(ct); var rows=new List<object>();
    while(await reader.ReadAsync(ct)) rows.Add(new {id=reader.GetGuid(0),status=reader.GetString(1),requestReason=reader.GetString(2),requestedAt=reader.GetDateTime(3),requestedBy=reader.GetString(4),decisionReason=reader.IsDBNull(5)?null:reader.GetString(5),decidedAt=reader.IsDBNull(6)?(DateTime?)null:reader.GetDateTime(6),decidedBy=reader.IsDBNull(7)?null:reader.GetString(7),canDecide=reader.GetBoolean(8)});
    ctx.Response.Headers.CacheControl="no-store"; return Results.Ok(rows);
});

app.MapPost("/black-ops/operations/{operationId:guid}/approvals", async (Guid operationId,HttpContext ctx,BlackOperationsApprovalRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503); var auth=ctx.Request.Headers.Authorization.ToString(); if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    var reason=request.Reason?.Trim(); if(reason is null||reason.Length is <8 or >1000)return Results.BadRequest(new{error="invalid_approval_reason"});
    Guid? actorId=null; await using(var actor=db.CreateCommand("SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))")){Add(actor,Digest(auth[7..]));var value=await actor.ExecuteScalarAsync(ct);if(value is Guid id)actorId=id;}
    if(actorId is null)return Results.Unauthorized(); if(!await BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,"ManageApprovals",ct))return Results.StatusCode(403);
    var approvalId=Guid.NewGuid(); await using var connection=await db.OpenConnectionAsync(ct); await using var transaction=await connection.BeginTransactionAsync(ct);
    await using(var operationLock=new NpgsqlCommand(""" SELECT o.id FROM astatradon.black_ops_operations o JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead' WHERE o.id=$1 AND o.status IN ('draft','paused') FOR UPDATE OF o """,connection,transaction)){Add(operationLock,operationId,actorId.Value);if(await operationLock.ExecuteScalarAsync(ct) is not Guid)return Results.StatusCode(403);}
    await using(var obsolete=new NpgsqlCommand("""
        UPDATE astatradon.black_ops_operation_approvals a SET invalidated_at=now()
        WHERE a.operation=$1 AND a.status='requested' AND a.invalidated_at IS NULL
          AND EXISTS(SELECT 1 FROM astatradon.black_ops_access access
            WHERE access.account=a.requested_by AND (NOT access.enabled OR access.changed_at>a.requested_at))
        """,connection,transaction)){Add(obsolete,operationId);await obsolete.ExecuteNonQueryAsync(ct);}
    await using(var pending=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_approvals WHERE operation=$1 AND status='requested' AND invalidated_at IS NULL)",connection,transaction)){Add(pending,operationId);if(await pending.ExecuteScalarAsync(ct) is true)return Results.Conflict(new{error="approval_already_pending"});}
    await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_approvals(id,operation,request_reason,requested_by) VALUES($1,$2,$3,$4)",connection,transaction)){Add(insert,approvalId,operationId,reason,actorId.Value);await insert.ExecuteNonQueryAsync(ct);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'approval_requested',$3)",connection,transaction)){Add(audit,operationId,actorId.Value,reason);await audit.ExecuteNonQueryAsync(ct);} await transaction.CommitAsync(ct); return Results.Created($"/black-ops/operations/{operationId:D}/approvals",new{id=approvalId,status="requested"});
});

app.MapPost("/black-ops/operations/{operationId:guid}/approvals/{approvalId:guid}/decision",async(Guid operationId,Guid approvalId,HttpContext ctx,BlackOperationsApprovalDecisionRequest request,CancellationToken ct)=>{
    if(db is null)return Results.StatusCode(503);var auth=ctx.Request.Headers.Authorization.ToString();if(!auth.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||auth.Length!=50)return Results.Unauthorized();
    var decision=request.Decision?.Trim().ToLowerInvariant();var reason=request.Reason?.Trim();if(decision is not("approved" or "rejected")||reason is null||reason.Length is <8 or >1000)return Results.BadRequest(new{error="invalid_approval_decision"});
    Guid? actorId=null;await using(var actor=db.CreateCommand("SELECT s.account FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))")){Add(actor,Digest(auth[7..]));var value=await actor.ExecuteScalarAsync(ct);if(value is Guid id)actorId=id;}
    if(actorId is null)return Results.Unauthorized();if(!await BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,"ManageApprovals",ct))return Results.StatusCode(403);
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);Guid requester;
    await using(var check=new NpgsqlCommand("""
        SELECT a.requested_by FROM astatradon.black_ops_operation_approvals a
        JOIN astatradon.black_ops_operations o ON o.id=a.operation AND o.status IN ('draft','paused')
        JOIN astatradon.black_ops_operation_members m ON m.operation=a.operation AND m.account=$3 AND m.member_role<>'lead'
        JOIN astatradon.black_ops_operation_members requester_member ON requester_member.operation=a.operation
          AND requester_member.account=a.requested_by AND requester_member.member_role='lead'
        JOIN astatradon.black_ops_access requester_access ON requester_access.account=a.requested_by
          AND requester_access.enabled AND requester_access.role_key='BlackOperationsSpecialist'
          AND requester_access.permissions @> ARRAY['ManageApprovals']::text[]
          AND requester_access.changed_at<=a.requested_at
        JOIN astatradon.accounts requester ON requester.id=a.requested_by
          AND requester.confirmed AND requester.deleted_at IS NULL
        JOIN astatradon.account_mfa requester_mfa ON requester_mfa.account=requester.id AND requester_mfa.enabled_at IS NOT NULL
        WHERE a.id=$1 AND a.operation=$2 AND a.status='requested' AND a.invalidated_at IS NULL AND a.requested_by<>$3
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state s WHERE s.account=requester.id AND (s.blocked OR s.suspended_until>now()))
        FOR UPDATE OF a,o FOR SHARE OF requester_access,requester,requester_mfa,requester_member
        """,connection,transaction)){Add(check,approvalId,operationId,actorId.Value);var value=await check.ExecuteScalarAsync(ct);if(value is not Guid id)return Results.StatusCode(403);requester=id;}
    await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_operation_approvals SET status=$2,decision_reason=$3,decided_by=$4,decided_at=now() WHERE id=$1",connection,transaction)){Add(update,approvalId,decision,reason,actorId.Value);await update.ExecuteNonQueryAsync(ct);}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'approval_decided',$3)",connection,transaction)){Add(audit,operationId,actorId.Value,$"{decision} by a separate reviewer for request {requester}: {reason}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Ok(new{id=approvalId,status=decision});
});

app.MapPost("/black-ops/operations/{operationId:guid}/status", async (Guid operationId, HttpContext ctx, BlackOperationsStatusRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    var authorization = ctx.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return Results.Unauthorized();
    var nextStatus = request.Status?.Trim().ToLowerInvariant();
    var reason = request.Reason?.Trim();
    if (nextStatus is not ("active" or "paused" or "closed") || reason is null || reason.Length is < 8 or > 500)
        return Results.BadRequest(new { error = "invalid_black_ops_status_change" });
    Guid? accountId = null;
    await using (var actor = db.CreateCommand("""
        SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """)) {
        Add(actor, Digest(authorization[7..]));
        var value = await actor.ExecuteScalarAsync(ct);
        if (value is Guid id) accountId = id;
    }
    if (accountId is null) return Results.Unauthorized();
    if (!await BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, "ManageOperations", ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    string? currentStatus;
    DateTime? currentUpdatedAt;
    await using (var current = new NpgsqlCommand("""
        SELECT o.status,o.updated_at FROM astatradon.black_ops_operations o
        JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=$2 AND m.member_role='lead'
        WHERE o.id=$1 FOR UPDATE OF o
        """, connection, transaction)) {
        Add(current, operationId, accountId.Value);
        await using var reader = await current.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.StatusCode(403);
        currentStatus = reader.GetString(0);
        currentUpdatedAt = reader.GetDateTime(1).ToUniversalTime();
    }
    if (currentStatus is null) return Results.StatusCode(StatusCodes.Status403Forbidden);
    if (request.ExpectedUpdatedAt is not { } expected)
        return Results.BadRequest(new { error = "expected_operation_version_required" });
    if (expected.UtcDateTime != currentUpdatedAt)
        return Results.Conflict(new { error = "operation_changed_reload_required" });
    var allowedTransition = (currentStatus, nextStatus) is
        ("draft", "active") or ("draft", "closed") or
        ("active", "paused") or ("active", "closed") or
        ("paused", "active") or ("paused", "closed");
    if (!allowedTransition) return Results.Conflict(new { error = "invalid_black_ops_status_transition", currentStatus });
    if (nextStatus == "closed") {
        await using var unfinished = new NpgsqlCommand("SELECT count(*) FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND status NOT IN ('done','cancelled')", connection, transaction);
        await using var missingReview = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND requires_independent_review AND (status<>'done' OR review_decision IS DISTINCT FROM 'approved'))", connection, transaction);
        Add(missingReview, operationId);
        if (await missingReview.ExecuteScalarAsync(ct) is true)
            return Results.Conflict(new { error = "black_ops_independent_review_required" });
        Add(unfinished, operationId);
        var unfinishedCount = Convert.ToInt32(await unfinished.ExecuteScalarAsync(ct), System.Globalization.CultureInfo.InvariantCulture);
        if (unfinishedCount > 0) return Results.Conflict(new { error = "black_ops_tasks_not_resolved", unfinishedTaskCount = unfinishedCount });
        if (currentStatus is "active" or "paused")
        {
            await using var finalReport = new NpgsqlCommand("""
                SELECT content,sha256 FROM astatradon.black_ops_operation_report_versions
                WHERE operation=$1 ORDER BY version DESC LIMIT 1
                """, connection, transaction);
            Add(finalReport, operationId);
            await using var reportReader = await finalReport.ExecuteReaderAsync(ct);
            if (!await reportReader.ReadAsync(ct))
                return Results.Conflict(new { error = "black_ops_final_report_required" });
            var reportContent = reportReader.GetString(0);
            if (!AstatRadon.Core.Diagnostics.ReportContentIntegrity.Verify(reportContent, reportReader.GetString(1)))
                return Results.Conflict(new { error = "black_ops_report_integrity_check_failed" });
            if (!AstatRadon.Core.Diagnostics.ReportPreflight.Inspect(reportContent).CanSave)
                return Results.Conflict(new { error = "black_ops_report_reference_check_failed" });
            var finalReferences = AstatRadon.Core.Diagnostics.ReportCitationValidator.ExtractReferences(reportContent);
            await reportReader.DisposeAsync();
            if (!await ReportCitationPermissions.AllowedAsync(db, ctx, accountId.Value, finalReferences, ct))
                return Results.StatusCode(403);
            if (finalReferences.Count > 0)
            {
                await using var known = new NpgsqlCommand("""
                    SELECT 'MATERIAL|' || id::text FROM astatradon.black_ops_operation_materials WHERE operation=$1 AND lower('MATERIAL|' || id::text)=ANY($2)
                    UNION ALL SELECT 'TASK|' || id::text FROM astatradon.black_ops_operation_tasks WHERE operation=$1 AND lower('TASK|' || id::text)=ANY($2)
                    UNION ALL SELECT 'ENTITY|' || id::text FROM astatradon.black_ops_operation_entities WHERE operation=$1 AND lower('ENTITY|' || id::text)=ANY($2)
                    UNION ALL SELECT 'LINK|' || id::text FROM astatradon.black_ops_operation_entity_links WHERE operation=$1 AND lower('LINK|' || id::text)=ANY($2)
                    UNION ALL SELECT 'ASSET|' || id::text FROM astatradon.black_ops_surface_assets WHERE operation=$1 AND lower('ASSET|' || id::text)=ANY($2)
                    UNION ALL SELECT 'APPROVAL|' || id::text FROM astatradon.black_ops_operation_approvals WHERE operation=$1 AND lower('APPROVAL|' || id::text)=ANY($2)
                    UNION ALL SELECT 'EVENT|' || id::text FROM astatradon.black_ops_operation_audit WHERE operation=$1 AND lower('EVENT|' || id::text)=ANY($2)
                    UNION ALL SELECT 'MESSAGE|' || id::text FROM astatradon.black_ops_operation_messages WHERE operation=$1 AND lower('MESSAGE|' || id::text)=ANY($2)
                    """, connection, transaction);
                Add(known, operationId, finalReferences.Select(reference => reference.ToLowerInvariant()).ToArray());
                var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                await using var knownReader = await known.ExecuteReaderAsync(ct);
                while (await knownReader.ReadAsync(ct)) found.Add(knownReader.GetString(0));
                if (finalReferences.Any(reference => !found.Contains(reference)))
                    return Results.Conflict(new { error = "black_ops_report_reference_check_failed" });
            }
        }
    }
    if(currentStatus is ("draft" or "paused") && nextStatus=="active"){
        // The latest decision must still belong to an eligible independent reviewer.
        // Lock their access and MFA rows until activation commits.
        await using var approval=new NpgsqlCommand("""
            SELECT a.id FROM astatradon.black_ops_operation_approvals a
            JOIN astatradon.black_ops_operation_members member
              ON member.operation=a.operation AND member.account=a.decided_by
            JOIN astatradon.black_ops_access access ON access.account=a.decided_by
            JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key
              AND role.is_system AND NOT role.assignable
              AND role.permissions @> ARRAY['AccessBlackOperations']::text[]
            JOIN astatradon.accounts account ON account.id=access.account
            JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL
            WHERE a.operation=$1 AND a.id=(
              SELECT id FROM astatradon.black_ops_operation_approvals
              WHERE operation=$1 AND invalidated_at IS NULL ORDER BY requested_at DESC,id DESC LIMIT 1)
              AND a.status='approved' AND member.member_role<>'lead'
              AND a.decided_by<>a.requested_by AND access.enabled
              AND a.decided_at>=access.changed_at
              AND EXISTS(
                SELECT 1 FROM astatradon.black_ops_access requester_access
                JOIN astatradon.accounts requester ON requester.id=requester_access.account
                JOIN astatradon.account_mfa requester_mfa ON requester_mfa.account=requester.id
                  AND requester_mfa.enabled_at IS NOT NULL
                JOIN astatradon.black_ops_operation_members requester_member
                  ON requester_member.operation=a.operation AND requester_member.account=requester.id
                WHERE requester.id=a.requested_by AND requester_member.member_role='lead'
                  AND requester_access.enabled AND requester_access.role_key='BlackOperationsSpecialist'
                  AND requester_access.permissions @> ARRAY['ManageApprovals']::text[]
                  AND requester_access.changed_at<=a.requested_at
                  AND requester.confirmed AND requester.deleted_at IS NULL
                  AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state s
                    WHERE s.account=requester.id AND (s.blocked OR s.suspended_until>now()))
                FOR SHARE OF requester_access, requester, requester_mfa, requester_member
              )
              AND access.role_key='BlackOperationsSpecialist'
              AND access.permissions @> ARRAY['ManageApprovals']::text[]
              AND account.confirmed AND account.deleted_at IS NULL
              AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state s
                WHERE s.account=account.id AND (s.blocked OR s.suspended_until>now()))
            FOR SHARE OF access, account, mfa, member
            """,connection,transaction);
        Add(approval,operationId); if(await approval.ExecuteScalarAsync(ct) is not Guid)return Results.Conflict(new{error="approval_required"});
    }
    await using (var update = new NpgsqlCommand("""
        UPDATE astatradon.black_ops_operations SET status=$2,updated_at=greatest(clock_timestamp(),updated_at+interval '1 microsecond') WHERE id=$1
        """, connection, transaction)) {
        Add(update, operationId, nextStatus);
        await update.ExecuteNonQueryAsync(ct);
    }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
        VALUES($1,$2,'status_changed',$3)
        """, connection, transaction)) {
        Add(audit, operationId, accountId.Value, $"{currentStatus} -> {nextStatus}: {reason}");
        await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new { id = operationId, previousStatus = currentStatus, status = nextStatus });
});
app.MapPost("/auth/moderation-appeals",async(HttpContext ctx,ModerationAppealAccessRequest request,CancellationToken ct)=>
{
    if(db is null)return Results.StatusCode(503);
    var mode=request.Mode?.Trim().ToLowerInvariant();var email=request.Email?.Trim();var message=request.Message?.Trim();
    if(mode is not ("status" or "submit")||string.IsNullOrWhiteSpace(email)||email.Length>254||
       string.IsNullOrEmpty(request.Password)||request.Password.Length>256||
       mode=="submit"&&(message is null||message.Length<20||message.Length>2000))return Results.BadRequest();
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    Guid accountId;string passwordHash;byte[]? protectedTotp;
    await using(var account=new NpgsqlCommand("SELECT a.id,a.password_hash,m.secret FROM astatradon.accounts a LEFT JOIN astatradon.account_mfa m ON m.account=a.id AND m.enabled_at IS NOT NULL WHERE lower(a.email)=lower($1) AND a.confirmed AND a.deleted_at IS NULL FOR UPDATE OF a",connection,transaction))
    {
        Add(account,email);await using var reader=await account.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct)){hasher.VerifyHashedPassword("invalid-login",dummyLoginHash,request.Password);return Results.Unauthorized();}
        accountId=reader.GetGuid(0);passwordHash=reader.GetString(1);protectedTotp=reader.IsDBNull(2)?null:(byte[])reader[2];
    }
    if(hasher.VerifyHashedPassword(email,passwordHash,request.Password)==PasswordVerificationResult.Failed)return Results.Unauthorized();
    if(protectedTotp is not null)
    {
        if(string.IsNullOrWhiteSpace(request.TotpCode))return Results.Json(new{code="totp_required",message="Введите код двухфакторной аутентификации или резервный код."},statusCode:StatusCodes.Status401Unauthorized);
        byte[] secret;try{secret=TotpService.Unprotect(protectedTotp,cfg["Security:TotpEncryptionKey"]);}catch(Exception ex) when(ex is InvalidOperationException or CryptographicException){return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);}
        try
        {
            var step=TotpService.FindMatchingStep(secret,request.TotpCode,DateTimeOffset.UtcNow);
            if(step is long validStep){await using var consume=new NpgsqlCommand("UPDATE astatradon.account_mfa SET last_totp_step=$1 WHERE account=$2 AND enabled_at IS NOT NULL AND (last_totp_step IS NULL OR last_totp_step<$1)",connection,transaction);Add(consume,validStep,accountId);if(await consume.ExecuteNonQueryAsync(ct)!=1)return Results.Unauthorized();}
            else{var recovery=NormalizeRecoveryCode(request.TotpCode);if(recovery is null)return Results.Unauthorized();await using var consume=new NpgsqlCommand("DELETE FROM astatradon.mfa_recovery_codes WHERE account=$1 AND code_hash=$2",connection,transaction);Add(consume,accountId,Digest(recovery));if(await consume.ExecuteNonQueryAsync(ct)!=1)return Results.Unauthorized();}
        }
        finally{CryptographicOperations.ZeroMemory(secret);}
    }
    if(mode=="submit")
    {
        long sanctionEvent;string sanctionAction;
        await using(var sanction=new NpgsqlCommand("""
            SELECT au.id,au.action FROM astatradon.moderation_state m
            JOIN LATERAL (SELECT id,action FROM astatradon.admin_audit WHERE target=m.account AND action=CASE WHEN m.blocked THEN 'block' WHEN m.suspended_until>now() THEN 'suspend' ELSE 'mute' END ORDER BY created_at DESC,id DESC LIMIT 1) au ON true
            WHERE m.account=$1 AND (m.blocked OR m.suspended_until>now() OR m.muted_until>now())
            """,connection,transaction))
        {Add(sanction,accountId);await using var reader=await sanction.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.Conflict(new{message="Активное ограничение для апелляции не найдено."});sanctionEvent=reader.GetInt64(0);sanctionAction=reader.GetString(1);}
        long appealId;
        await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.moderation_appeals(account,sanction_event,message) VALUES($1,$2,$3) ON CONFLICT(account,sanction_event) WHERE status='pending' DO UPDATE SET message=EXCLUDED.message RETURNING id",connection,transaction))
        {Add(insert,accountId,sanctionEvent,message!);appealId=Convert.ToInt64(await insert.ExecuteScalarAsync(ct),System.Globalization.CultureInfo.InvariantCulture);}
        await transaction.CommitAsync(ct);return Results.Accepted("/auth/moderation-appeals",new{id=appealId,status="pending",sanction=sanctionAction});
    }
    await using var list=new NpgsqlCommand("""
        SELECT p.id,p.status,p.message,p.response,p.submitted_at,p.reviewed_at,au.action,au.reason
        FROM astatradon.moderation_appeals p JOIN astatradon.admin_audit au ON au.id=p.sanction_event
        WHERE p.account=$1 ORDER BY p.submitted_at DESC,p.id DESC LIMIT 50
        """,connection,transaction);Add(list,accountId);await using var rows=await list.ExecuteReaderAsync(ct);var appeals=new List<object>();
    while(await rows.ReadAsync(ct))appeals.Add(new{id=rows.GetInt64(0),status=rows.GetString(1),message=rows.GetString(2),response=rows.IsDBNull(3)?null:rows.GetString(3),submittedAt=rows.GetDateTime(4),reviewedAt=rows.IsDBNull(5)?(DateTime?)null:rows.GetDateTime(5),sanction=rows.GetString(6),sanctionReason=rows.GetString(7)});
    await rows.DisposeAsync();object? activeSanction=null;
    await using(var state=new NpgsqlCommand("SELECT CASE WHEN m.blocked THEN 'block' WHEN m.suspended_until>now() THEN 'suspend' WHEN m.muted_until>now() THEN 'mute' END,CASE WHEN m.blocked THEN m.block_reason WHEN m.suspended_until>now() THEN (SELECT reason FROM astatradon.admin_audit WHERE target=m.account AND action='suspend' ORDER BY created_at DESC,id DESC LIMIT 1) WHEN m.muted_until>now() THEN (SELECT reason FROM astatradon.admin_audit WHERE target=m.account AND action='mute' ORDER BY created_at DESC,id DESC LIMIT 1) END,CASE WHEN m.suspended_until>now() THEN m.suspended_until WHEN m.muted_until>now() THEN m.muted_until END FROM astatradon.moderation_state m WHERE m.account=$1 AND (m.blocked OR m.suspended_until>now() OR m.muted_until>now())",connection,transaction))
    {Add(state,accountId);await using var current=await state.ExecuteReaderAsync(ct);if(await current.ReadAsync(ct))activeSanction=new{action=current.GetString(0),reason=current.IsDBNull(1)?null:current.GetString(1),expiresAt=current.IsDBNull(2)?(DateTime?)null:current.GetDateTime(2)};}
    await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{activeSanction,appeals});
});
app.MapGet("/account/admin/moderation/appeals",async(HttpContext ctx,CancellationToken ct)=>
{
    if(db is null)return Results.StatusCode(503);var actor=await ReadAdminActor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await RolePermissions.HasAsync(db,actor.Value.Role,PlatformPermission.ModerateCommunity,ownerAccountId==actor.Value.Id,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command=db.CreateCommand("""
        SELECT p.id,p.account,a.name,a.public_id,p.message,p.submitted_at,au.action,au.reason
        FROM astatradon.moderation_appeals p JOIN astatradon.accounts a ON a.id=p.account
        JOIN astatradon.admin_audit au ON au.id=p.sanction_event
        WHERE p.status='pending' AND a.deleted_at IS NULL ORDER BY p.submitted_at,p.id LIMIT 100
        """);await using var reader=await command.ExecuteReaderAsync(ct);var items=new List<object>();
    while(await reader.ReadAsync(ct))items.Add(new{id=reader.GetInt64(0),accountId=reader.GetGuid(1),userName=reader.GetString(2),astatId=reader.GetInt64(3),message=reader.GetString(4),submittedAt=reader.GetDateTime(5),sanction=reader.GetString(6),sanctionReason=reader.GetString(7)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(items);
});
app.MapPost("/account/admin/moderation/appeals/{id:long}/review",async(HttpContext ctx,long id,ModerationAppealReviewRequest request,CancellationToken ct)=>
{
    if(db is null)return Results.StatusCode(503);var decision=request.Decision?.Trim().ToLowerInvariant();var response=request.Response?.Trim();
    if(id<=0||decision is not ("accepted" or "declined")||string.IsNullOrWhiteSpace(response)||response.Length<3||response.Length>1000)return Results.BadRequest();
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    var actor=await ReadLockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();
    var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,transaction,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
    if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ModerateCommunity)))return Results.StatusCode(StatusCodes.Status403Forbidden);
    var reauthentication=await AdminReauthentication.VerifyAsync(connection,transaction,actor.Value.Id,request.ReauthPassword,request.ReauthTotpCode,hasher,cfg["Security:TotpEncryptionKey"],ct);
    if(AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure)return reauthenticationFailure;
    Guid accountId;string targetRole;long sanctionEvent;string sanctionAction;
    await using(var find=new NpgsqlCommand("SELECT p.account,a.role,p.sanction_event,au.action FROM astatradon.moderation_appeals p JOIN astatradon.accounts a ON a.id=p.account JOIN astatradon.admin_audit au ON au.id=p.sanction_event WHERE p.id=$1 AND p.status='pending' AND a.deleted_at IS NULL FOR UPDATE OF p,a",connection,transaction))
    {Add(find,id);await using var reader=await find.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.NotFound();accountId=reader.GetGuid(0);targetRole=reader.GetString(1);sanctionEvent=reader.GetInt64(2);sanctionAction=reader.GetString(3);}
    var assignmentAuthority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,transaction,actor.Value.Role,targetRole,targetRole,ownerAccountId==actor.Value.Id,ct);
    if(accountId==actor.Value.Id||targetRole=="Owner"||assignmentAuthority.TargetPriority>assignmentAuthority.ActorPriority)return Results.StatusCode(StatusCodes.Status403Forbidden);
    if(decision=="accepted")
    {
        await using var clear=new NpgsqlCommand("""
            UPDATE astatradon.moderation_state m SET
              blocked=CASE WHEN $2='block' THEN false ELSE m.blocked END,
              block_reason=CASE WHEN $2='block' THEN NULL ELSE m.block_reason END,
              suspended_until=CASE WHEN $2='suspend' THEN NULL ELSE m.suspended_until END,
              muted_until=CASE WHEN $2='mute' THEN NULL ELSE m.muted_until END
            WHERE m.account=$1 AND
              (($2='block' AND m.blocked AND (SELECT id FROM astatradon.admin_audit WHERE target=$1 AND action='block' ORDER BY created_at DESC,id DESC LIMIT 1)=$3) OR
               ($2='suspend' AND m.suspended_until>now() AND (SELECT id FROM astatradon.admin_audit WHERE target=$1 AND action='suspend' ORDER BY created_at DESC,id DESC LIMIT 1)=$3) OR
               ($2='mute' AND m.muted_until>now() AND (SELECT id FROM astatradon.admin_audit WHERE target=$1 AND action='mute' ORDER BY created_at DESC,id DESC LIMIT 1)=$3))
            """,connection,transaction);Add(clear,accountId,sanctionAction,sanctionEvent);await clear.ExecuteNonQueryAsync(ct);
    }
    await using(var update=new NpgsqlCommand("UPDATE astatradon.moderation_appeals SET status=$2,response=$3,reviewed_by=$4,reviewed_at=now() WHERE id=$1 AND status='pending'",connection,transaction))
    {Add(update,id,decision,response,actor.Value.Id);if(await update.ExecuteNonQueryAsync(ct)!=1)return Results.Conflict();}
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,$3,$4)",connection,transaction))
    {Add(audit,actor.Value.Id,accountId,$"moderation.appeal.{decision}",$"Апелляция #{id}: {response}");await audit.ExecuteNonQueryAsync(ct);}
    await transaction.CommitAsync(ct);return Results.NoContent();
});
app.MapGet("/account/admin/moderation/queue",async(HttpContext ctx,CancellationToken ct)=>
{
    if(db is null)return Results.StatusCode(503);
    var actor=await ReadAdminActor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await RolePermissions.HasAsync(db,actor.Value.Role,PlatformPermission.ModerateCommunity,ownerAccountId==actor.Value.Id,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command=db.CreateCommand("""
        SELECT a.name,a.public_id,a.role,COALESCE(m.blocked,false),
               CASE WHEN m.suspended_until>now() THEN m.suspended_until END,
               CASE WHEN m.muted_until>now() THEN m.muted_until END,
               COALESCE(m.review_required,false),m.review_reason,COALESCE(w.warning_count,0),w.latest_warning
        FROM astatradon.accounts a
        LEFT JOIN astatradon.moderation_state m ON m.account=a.id
        LEFT JOIN LATERAL (
            SELECT count(*)::int AS warning_count,
                   (SELECT au2.reason FROM astatradon.admin_audit au2 WHERE au2.target=a.id AND au2.action='warn' ORDER BY au2.created_at DESC LIMIT 1) AS latest_warning
            FROM astatradon.admin_audit au WHERE au.target=a.id AND au.action='warn'
        ) w ON true
        WHERE a.confirmed AND a.deleted_at IS NULL
          AND (COALESCE(m.blocked,false) OR m.suspended_until>now() OR m.muted_until>now() OR COALESCE(m.review_required,false) OR COALESCE(w.warning_count,0)>0)
        ORDER BY COALESCE(m.blocked,false) DESC,(m.suspended_until>now()) DESC,(m.muted_until>now()) DESC,COALESCE(w.warning_count,0) DESC,a.name
        LIMIT 100
        """);
    await using var reader=await command.ExecuteReaderAsync(ct);var items=new List<object>();
    while(await reader.ReadAsync(ct))items.Add(new{name=reader.GetString(0),astatId=reader.GetInt64(1),role=reader.GetString(2),blocked=reader.GetBoolean(3),suspendedUntil=reader.IsDBNull(4)?(DateTimeOffset?)null:reader.GetFieldValue<DateTimeOffset>(4),mutedUntil=reader.IsDBNull(5)?(DateTimeOffset?)null:reader.GetFieldValue<DateTimeOffset>(5),reviewRequired=reader.GetBoolean(6),reviewReason=reader.IsDBNull(7)?null:reader.GetString(7),warningCount=reader.GetInt32(8),latestWarning=reader.IsDBNull(9)?null:reader.GetString(9)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(items);
});
app.MapPost("/account/admin/moderation", async (HttpContext ctx, ModerationRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var action = request.Action?.Trim().ToLowerInvariant();
    var reason = request.Reason?.Trim();
    var allowedActions = new HashSet<string>(StringComparer.Ordinal) { "warn", "block", "unblock", "suspend", "mute", "unmute", "revoke_sessions" };
    if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 32 ||
        string.IsNullOrWhiteSpace(reason) || reason.Length > 500 || action is null || !allowedActions.Contains(action))
        return Results.BadRequest();
    if (action is "suspend" or "mute" && (request.DurationMinutes is null || request.DurationMinutes < 1 ||
        request.DurationMinutes > (action == "mute" ? 43200 : 525600))) return Results.BadRequest();

    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    Guid actorId;
    string actorRole;
    await using (var actor = new NpgsqlCommand("""
        SELECT a.id, a.role FROM astatradon.accounts a
        JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS (SELECT 1 FROM astatradon.moderation_state m
                          WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        FOR UPDATE OF a
        """, connection, transaction))
    {
        var authorization = ctx.Request.Headers.Authorization.ToString();
        if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
            return Results.Unauthorized();
        Add(actor, Digest(authorization[7..]));
        await using var reader = await actor.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.Unauthorized();
        actorId = reader.GetGuid(0); actorRole = reader.GetString(1);
    }
    Guid targetId;
    string targetRole;
    await using (var target = new NpgsqlCommand("""
        SELECT id, role FROM astatradon.accounts WHERE lower(name)=lower($1) AND deleted_at IS NULL FOR UPDATE
        """, connection, transaction))
    {
        Add(target, request.UserName.Trim());
        await using var reader = await target.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        targetId = reader.GetGuid(0); targetRole = reader.GetString(1);
    }
    var authority = await RolePermissions.ReadModerationSnapshotAsync(
        connection, transaction, actorRole, targetRole, ownerAccountId == actorId, ct);
    var targetPriorityForModeration = authority.TargetPriority;
    var moderator = authority.ActorPermissions.Contains(nameof(PlatformPermission.ModerateCommunity)) &&
                    targetPriorityForModeration > 0 && authority.MemberPriority > 0 && targetPriorityForModeration <= authority.MemberPriority;
    var administrator = authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts)) &&
                        targetPriorityForModeration > 0 && authority.ActorPriority > targetPriorityForModeration;
    if (actorId == targetId || targetRole == "Owner" || !(moderator || administrator)) return Results.StatusCode(StatusCodes.Status403Forbidden);

    if (action is "block" or "unblock" or "revoke_sessions")
    {
        var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actorId,
            request.ReauthPassword, request.ReauthTotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
        if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure) return reauthenticationFailure;
    }

    if (action == "block")
    {
        await using var command = new NpgsqlCommand("""
            INSERT INTO astatradon.moderation_state(account,blocked,block_reason)
            VALUES ($1,true,$2) ON CONFLICT(account) DO UPDATE SET blocked=true,block_reason=EXCLUDED.block_reason
            """, connection, transaction);
        Add(command, targetId, reason); await command.ExecuteNonQueryAsync(ct);
    }
    else if (action == "unblock")
    {
        await using var command = new NpgsqlCommand("""
            INSERT INTO astatradon.moderation_state(account,blocked)
            VALUES ($1,false) ON CONFLICT(account) DO UPDATE SET blocked=false,block_reason=NULL
            """, connection, transaction);
        Add(command, targetId); await command.ExecuteNonQueryAsync(ct);
    }
    else if (action == "suspend")
    {
        await using var command = new NpgsqlCommand("""
            INSERT INTO astatradon.moderation_state(account,suspended_until)
            VALUES ($1,now()+($2 * interval '1 minute'))
            ON CONFLICT(account) DO UPDATE SET suspended_until=EXCLUDED.suspended_until
            """, connection, transaction);
        Add(command, targetId, request.DurationMinutes!.Value); await command.ExecuteNonQueryAsync(ct);
    }
    else if (action == "mute")
    {
        await using var command = new NpgsqlCommand("""
            INSERT INTO astatradon.moderation_state(account,muted_until)
            VALUES ($1,now()+($2 * interval '1 minute'))
            ON CONFLICT(account) DO UPDATE SET muted_until=EXCLUDED.muted_until
            """, connection, transaction);
        Add(command, targetId, request.DurationMinutes!.Value); await command.ExecuteNonQueryAsync(ct);
    }
    else if (action == "unmute")
    {
        await using var command = new NpgsqlCommand("""
            INSERT INTO astatradon.moderation_state(account,muted_until)
            VALUES ($1,NULL) ON CONFLICT(account) DO UPDATE SET muted_until=NULL
            """, connection, transaction);
        Add(command, targetId); await command.ExecuteNonQueryAsync(ct);
    }
    else if (action == "revoke_sessions")
    {
        await using var command = new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE account=$1", connection, transaction);
        Add(command, targetId); await command.ExecuteNonQueryAsync(ct);
    }

    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES ($1,$2,$3,$4)
        """, connection, transaction))
    {
        Add(audit, actorId, targetId, action, reason); await audit.ExecuteNonQueryAsync(ct);
    }
    var notificationSummary = action switch
    {
        "warn" => $"На аккаунт вынесено предупреждение. Основание: {reason}",
        "block" => $"Аккаунт заблокирован. Основание: {reason}",
        "unblock" => "Блокировка аккаунта снята.",
        "suspend" => $"Вход временно ограничен на {request.DurationMinutes} мин. Основание: {reason}",
        "mute" => $"Отправка сообщений временно ограничена на {request.DurationMinutes} мин. Основание: {reason}",
        "unmute" => "Ограничение на отправку сообщений снято.",
        "revoke_sessions" => "Администратор завершил активные сеансы аккаунта.",
        _ => $"Выполнено действие модерации: {action}. Основание: {reason}"
    };
    if (notificationSummary.Length > 500) notificationSummary = notificationSummary[..500];
    await using (var notification = new NpgsqlCommand("""
        INSERT INTO astatradon.support_notifications(account,ticket,event_key,summary)
        VALUES ($1,NULL,$2,$3) ON CONFLICT(account,event_key) DO NOTHING
        """, connection, transaction))
    {
        Add(notification, targetId, $"moderation:{Guid.NewGuid():N}", notificationSummary);
        await notification.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});
app.MapPost("/account/admin/reset", async (HttpContext ctx, AdminResetRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var reason = request.Reason?.Trim();
    if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 32 ||
        string.IsNullOrWhiteSpace(reason) || reason.Length > 500 || string.IsNullOrEmpty(request.Password) || request.Password.Length > 256) return Results.BadRequest();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts))) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id,
        request.Password, request.TotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure) return reauthenticationFailure;
    Guid targetId; string email; string targetRole;
    await using (var target = new NpgsqlCommand("""
        SELECT id,email,role FROM astatradon.accounts
        WHERE lower(name)=lower($1) AND confirmed AND deleted_at IS NULL FOR UPDATE
        """, connection, transaction))
    {
        Add(target, request.UserName.Trim());
        await using var reader = await target.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        targetId=reader.GetGuid(0); email=reader.GetString(1); targetRole=reader.GetString(2);
    }
    var targetAuthority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, targetRole,
        targetRole, ownerAccountId == actor.Value.Id, ct);
    if (actor.Value.Id == targetId || targetRole == "Owner" || targetAuthority.ActorPriority <= targetAuthority.TargetPriority) return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using (var rateCheck = new NpgsqlCommand("""
        SELECT count(*) FROM astatradon.admin_audit
        WHERE target=$1 AND action='password_reset_started' AND created_at>now()-interval '1 hour'
        """,connection,transaction))
    {
        Add(rateCheck,targetId);
        if (Convert.ToInt64(await rateCheck.ExecuteScalarAsync(ct),System.Globalization.CultureInfo.InvariantCulture) >= 3)
            return Results.StatusCode(429);
    }
    var token = Token(); var code = NewCode();
    await using (var clear = new NpgsqlCommand("DELETE FROM astatradon.password_resets WHERE account=$1", connection, transaction))
    { Add(clear,targetId); await clear.ExecuteNonQueryAsync(ct); }
    await using (var reset = new NpgsqlCommand("""
        INSERT INTO astatradon.password_resets(account,token_hash,code_hash,expires)
        VALUES ($1,$2,$3,now()+interval '10 minutes')
        """, connection, transaction))
    { Add(reset,targetId,Digest(token),Digest(token+code)); await reset.ExecuteNonQueryAsync(ct); }
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES ($1,$2,'password_reset_started',$3)
        """, connection, transaction))
    { Add(audit,actor.Value.Id,targetId,reason); await audit.ExecuteNonQueryAsync(ct); }
    await transaction.CommitAsync(ct);
    if (!await SendPasswordReset(email,token,code,ct))
    {
        await using var cleanup = db.CreateCommand("DELETE FROM astatradon.password_resets WHERE token_hash=$1");
        Add(cleanup,Digest(token)); await cleanup.ExecuteNonQueryAsync(ct);
        return Results.StatusCode(503);
    }
    return Results.Accepted();
});
app.MapPost("/account/admin/delete", async (HttpContext ctx, AdminDeleteRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var reason = request.Reason?.Trim();
    if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 32 ||
        !string.Equals(request.UserName,request.Confirmation,StringComparison.Ordinal) ||
        string.IsNullOrWhiteSpace(reason) || reason.Length > 500 || string.IsNullOrEmpty(request.Password) || request.Password.Length > 256) return Results.BadRequest();
    await using var connection = await db.OpenConnectionAsync(ct);
    await using var transaction = await connection.BeginTransactionAsync(ct);
    var actor = await ReadLockedActor(connection, transaction, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, actor.Value.Role,
        actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
    if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts))) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var reauthentication = await AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id,
        request.Password, request.TotpCode, hasher, cfg["Security:TotpEncryptionKey"], ct);
    if (AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure) return reauthenticationFailure;
    Guid targetId; string targetRole;
    await using (var target = new NpgsqlCommand("""
        SELECT id,role FROM astatradon.accounts
        WHERE lower(name)=lower($1) AND deleted_at IS NULL FOR UPDATE
        """, connection, transaction))
    {
        Add(target,request.UserName.Trim());
        await using var reader=await target.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        targetId=reader.GetGuid(0); targetRole=reader.GetString(1);
    }
    var targetAuthority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, transaction, actor.Value.Role, targetRole,
        targetRole, ownerAccountId == actor.Value.Id, ct);
    if (actor.Value.Id==targetId || targetRole=="Owner" || targetAuthority.ActorPriority<=targetAuthority.TargetPriority) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var anonymizedName="deleted-"+targetId.ToString("N");
    var anonymizedEmail=$"deleted+{targetId:N}@invalid.astatradon.local";
    await using (var audit = new NpgsqlCommand("""
        INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES ($1,$2,'account_deleted',$3)
        """,connection,transaction))
    { Add(audit,actor.Value.Id,targetId,reason); await audit.ExecuteNonQueryAsync(ct); }
    await using (var update = new NpgsqlCommand("""
        UPDATE astatradon.accounts SET name=$1,email=$2,password_hash=$3,confirmed=false,
          confirmation=NULL,code_hash=NULL,deleted_at=now() WHERE id=$4
        """,connection,transaction))
    { Add(update,anonymizedName,anonymizedEmail,hasher.HashPassword(anonymizedEmail,Token()),targetId); await update.ExecuteNonQueryAsync(ct); }
    await using (var sessions = new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE account=$1",connection,transaction))
    { Add(sessions,targetId); await sessions.ExecuteNonQueryAsync(ct); }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});
app.MapPost("/auth/reset", async (ResetPasswordRequest request,CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    if (request.Token?.Length!=43 || request.Code?.Length!=6 || string.IsNullOrEmpty(request.Password) || request.Password.Length>256)
        return Results.BadRequest();
    try { AccountValidation.ValidateNewPassword(request.Password); }
    catch (ArgumentException) { return Results.BadRequest(); }
    await using var connection=await db.OpenConnectionAsync(ct);
    await using var transaction=await connection.BeginTransactionAsync(ct);
    long resetId; Guid accountId; byte[] codeHash; string email;
    await using (var read=new NpgsqlCommand("""
        SELECT r.id,r.account,r.code_hash,a.email,r.attempts FROM astatradon.password_resets r
        JOIN astatradon.accounts a ON a.id=r.account
        WHERE r.token_hash=$1 AND r.expires>now() AND r.attempts<5 AND a.deleted_at IS NULL
        FOR UPDATE OF r
        """,connection,transaction))
    {
        Add(read,Digest(request.Token)); await using var reader=await read.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.BadRequest();
        resetId=reader.GetInt64(0); accountId=reader.GetGuid(1); codeHash=(byte[])reader[2]; email=reader.GetString(3);
    }
    if (!CryptographicOperations.FixedTimeEquals(codeHash,Digest(request.Token+request.Code)))
    {
        await using var fail=new NpgsqlCommand("UPDATE astatradon.password_resets SET attempts=attempts+1 WHERE id=$1",connection,transaction);
        Add(fail,resetId); await fail.ExecuteNonQueryAsync(ct); await transaction.CommitAsync(ct); return Results.BadRequest();
    }
    await using (var update=new NpgsqlCommand("UPDATE astatradon.accounts SET password_hash=$1 WHERE id=$2",connection,transaction))
    { Add(update,hasher.HashPassword(email,request.Password),accountId); await update.ExecuteNonQueryAsync(ct); }
    await using (var devices=new NpgsqlCommand("UPDATE astatradon.trusted_devices SET revoked_at=COALESCE(revoked_at,now()),trust_token_hash=NULL WHERE account=$1 AND revoked_at IS NULL",connection,transaction))
    { Add(devices,accountId); await devices.ExecuteNonQueryAsync(ct); }
    await using (var sessions=new NpgsqlCommand("DELETE FROM astatradon.sessions WHERE account=$1",connection,transaction))
    { Add(sessions,accountId); await sessions.ExecuteNonQueryAsync(ct); }
    await using (var consume=new NpgsqlCommand("DELETE FROM astatradon.password_resets WHERE id=$1",connection,transaction))
    { Add(consume,resetId); await consume.ExecuteNonQueryAsync(ct); }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});
app.MapGet("/account/admin/history", async (HttpContext ctx, string userName, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageUsers, ownerAccountId == actor.Value.Id, ct) || string.IsNullOrWhiteSpace(userName)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var moderatorView = actor.Value.Role == "Moderator";
    await using var command = db.CreateCommand(moderatorView ? """
        SELECT action, reason, created_at FROM astatradon.admin_audit
        WHERE target=(SELECT id FROM astatradon.accounts WHERE lower(name)=lower($1) AND deleted_at IS NULL)
          AND action IN ('warn','block','unblock','suspend','mute','unmute')
        ORDER BY created_at DESC LIMIT 100
        """ : """
        SELECT action, reason, created_at FROM astatradon.admin_audit
        WHERE target=(SELECT id FROM astatradon.accounts WHERE lower(name)=lower($1) AND deleted_at IS NULL)
        UNION ALL
        SELECT action, reason, created_at FROM astatradon.role_audit
        WHERE target=(SELECT id FROM astatradon.accounts WHERE lower(name)=lower($1) AND deleted_at IS NULL)
        ORDER BY created_at DESC LIMIT 100
        """);
    Add(command, userName.Trim());
    await using var reader = await command.ExecuteReaderAsync(ct);
    var entries = new List<object>();
    while (await reader.ReadAsync(ct)) entries.Add(new { action=reader.GetString(0), reason=reader.GetString(1), createdAt=reader.GetDateTime(2) });
    return Results.Ok(entries);
});
app.MapGet("/account/admin/overview", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageUsers, ownerAccountId == actor.Value.Id, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var isOwner = ownerAccountId == actor.Value.Id;
    var canModerate = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ModerateCommunity, isOwner, ct);
    var canManageSupport = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageSupport, isOwner, ct);
    var canViewAudit = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ViewAuditLogs, isOwner, ct);
    await using var command = db.CreateCommand("""
        SELECT count(*)::bigint,
               count(*) FILTER (WHERE confirmed)::bigint,
               count(*) FILTER (WHERE created_at >= now() - interval '7 days')::bigint,
               (SELECT count(*)::bigint FROM astatradon.sessions s JOIN astatradon.accounts a ON a.id=s.account
                WHERE s.expires > now() AND a.deleted_at IS NULL),
               CASE WHEN $1::boolean THEN (SELECT count(*)::bigint FROM astatradon.chat_reports WHERE resolved_at IS NULL) +
                                           (SELECT count(*)::bigint FROM astatradon.forum_reports WHERE resolved_at IS NULL) END,
               CASE WHEN $2::boolean THEN (SELECT count(*)::bigint FROM astatradon.support_tickets WHERE status IN ('Open','In Progress','Waiting for User')) END,
               CASE WHEN $1::boolean THEN (SELECT count(*)::bigint FROM astatradon.moderation_state
                    WHERE blocked OR review_required OR suspended_until > now() OR muted_until > now()) END,
               CASE WHEN $1::boolean THEN (SELECT count(*)::bigint FROM astatradon.admin_audit
                    WHERE action='warn' AND created_at >= now() - interval '30 days') END
        FROM astatradon.accounts WHERE deleted_at IS NULL
        """);
    Add(command, canModerate, canManageSupport);
    await using var reader = await command.ExecuteReaderAsync(ct);
    await reader.ReadAsync(ct);
    var totalUsers = reader.GetInt64(0);
    var confirmedUsers = reader.GetInt64(1);
    var newUsersLast7Days = reader.GetInt64(2);
    var activeSessions = reader.GetInt64(3);
    var openReports = reader.IsDBNull(4) ? (long?)null : reader.GetInt64(4);
    var openSupportTickets = reader.IsDBNull(5) ? (long?)null : reader.GetInt64(5);
    var activeModerationCases = reader.IsDBNull(6) ? (long?)null : reader.GetInt64(6);
    var recentWarningsLast30Days = reader.IsDBNull(7) ? (long?)null : reader.GetInt64(7);
    await reader.DisposeAsync();
    List<object>? recentEvents = null;
    if (canViewAudit)
    {
        recentEvents = [];
        await using var audit = db.CreateCommand("""
            SELECT event.id, actor.name, target.name, event.action, event.reason, event.created_at
            FROM (
                SELECT id, actor, target, action, reason, created_at FROM astatradon.admin_audit
                UNION ALL
                SELECT id, actor, target, action, reason, created_at FROM astatradon.role_audit
            ) event
            JOIN astatradon.accounts actor ON actor.id=event.actor
            LEFT JOIN astatradon.accounts target ON target.id=event.target
            ORDER BY event.created_at DESC, event.id DESC
            LIMIT 8
            """);
        await using var auditReader = await audit.ExecuteReaderAsync(ct);
        while (await auditReader.ReadAsync(ct)) recentEvents.Add(new {
            id = auditReader.GetInt64(0), actor = auditReader.GetString(1),
            target = auditReader.IsDBNull(2) ? "Удалённый аккаунт" : auditReader.GetString(2),
            action = auditReader.GetString(3), reason = auditReader.GetString(4), createdAt = auditReader.GetDateTime(5)
        });
    }
    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new {
        totalUsers, confirmedUsers, newUsersLast7Days, activeSessions,
        openReports, openSupportTickets, activeModerationCases, recentWarningsLast30Days,
        recentAdminEvents = recentEvents,
        currentUser = actor.Value.Name, currentRole = actor.Value.Role, buildHash,
        serverTime = DateTimeOffset.UtcNow
    });
});
app.MapGet("/account/admin/users", async (HttpContext ctx, string? query, int? page, int? pageSize, string? state, string? sort, string? direction, string? role, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageUsers, ownerAccountId == actor.Value.Id, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var term = query?.Trim();
    if (string.IsNullOrEmpty(term) || term.Length > 128) return Results.BadRequest();
    var roleFilter = role?.Trim() ?? "";
    if (roleFilter.Length > 64) return Results.BadRequest();
    var status = string.IsNullOrWhiteSpace(state) ? "all" : state.Trim().ToLowerInvariant();
    if (status is not ("all" or "active" or "blocked" or "suspended" or "muted" or "review" or "unconfirmed")) return Results.BadRequest();
    var sortKey = string.IsNullOrWhiteSpace(sort) ? "created" : sort.Trim().ToLowerInvariant();
    if (sortKey is not ("name" or "email" or "role" or "created")) return Results.BadRequest();
    var sortDirection = string.IsNullOrWhiteSpace(direction) ? "desc" : direction.Trim().ToLowerInvariant();
    if (sortDirection is not ("asc" or "desc")) return Results.BadRequest();
    var currentPage = Math.Clamp(page ?? 1, 1, 10000);
    var size = Math.Clamp(pageSize ?? 50, 10, 50);
    var offset = checked((currentPage - 1) * size);
    const string fromAndWhere = """
        FROM astatradon.accounts a
        LEFT JOIN astatradon.moderation_state m ON m.account=a.id
        WHERE a.deleted_at IS NULL AND (position(lower($1) in lower(a.name)) > 0
           OR position(lower($1) in lower(a.email)) > 0
           OR a.public_id::text = $1 OR a.id::text = $1)
          AND ($2='all'
           OR ($2='active' AND a.confirmed=true AND COALESCE(m.blocked,false)=false AND COALESCE(m.review_required,false)=false AND (m.suspended_until IS NULL OR m.suspended_until<=now()) AND (m.muted_until IS NULL OR m.muted_until<=now()))
           OR ($2='blocked' AND COALESCE(m.blocked,false))
           OR ($2='suspended' AND m.suspended_until>now())
           OR ($2='muted' AND m.muted_until>now())
           OR ($2='review' AND COALESCE(m.review_required,false))
           OR ($2='unconfirmed' AND a.confirmed=false))
          AND ($3='' OR a.role=$3)
        """;
    await using var countCommand = db.CreateCommand("SELECT count(*)::bigint " + fromAndWhere);
    Add(countCommand, term, status, roleFilter);
    var total = Convert.ToInt64(await countCommand.ExecuteScalarAsync(ct), System.Globalization.CultureInfo.InvariantCulture);
    await using var command = db.CreateCommand("""
        SELECT a.id, a.public_id, a.name, a.email, a.confirmed, a.role, a.created_at,
               COALESCE(m.blocked,false), m.block_reason, m.suspended_until, m.muted_until,
               COALESCE(m.review_required,false), m.review_reason,
               (SELECT count(*)::int FROM astatradon.admin_audit au WHERE au.target=a.id AND au.action='warn')
        """ + fromAndWhere + """
        ORDER BY
          CASE WHEN $4='name' AND $5='asc' THEN a.name END ASC,
          CASE WHEN $4='name' AND $5='desc' THEN a.name END DESC,
          CASE WHEN $4='email' AND $5='asc' THEN a.email END ASC,
          CASE WHEN $4='email' AND $5='desc' THEN a.email END DESC,
          CASE WHEN $4='role' AND $5='asc' THEN a.role END ASC,
          CASE WHEN $4='role' AND $5='desc' THEN a.role END DESC,
          CASE WHEN $4='created' AND $5='asc' THEN a.created_at END ASC,
          CASE WHEN $4='created' AND $5='desc' THEN a.created_at END DESC,
          a.id
        LIMIT $6 OFFSET $7
        """);
    Add(command, term, status, roleFilter, sortKey, sortDirection, size, offset);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var users = new List<object>();
    while (await reader.ReadAsync(ct)) users.Add(new AdminUserInfo(
        reader.GetString(2), reader.GetString(3), reader.GetBoolean(4), [reader.GetString(5)],
        CreatedAt: reader.GetDateTime(6), IsBlocked: reader.GetBoolean(7),
        BlockReason: reader.IsDBNull(8) ? null : reader.GetString(8),
        SuspendedUntil: reader.IsDBNull(9) ? null : reader.GetFieldValue<DateTimeOffset>(9),
        MutedUntil: reader.IsDBNull(10) ? null : reader.GetFieldValue<DateTimeOffset>(10),
        ReviewRequired: reader.GetBoolean(11), ReviewReason: reader.IsDBNull(12) ? null : reader.GetString(12),
        WarningCount: reader.GetInt32(13), AstatId: reader.GetInt64(1), AccountId: reader.GetGuid(0)));
    ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers["X-Total-Count"] = total.ToString(System.Globalization.CultureInfo.InvariantCulture);
    ctx.Response.Headers["X-Current-Page"] = currentPage.ToString(System.Globalization.CultureInfo.InvariantCulture);
    ctx.Response.Headers["X-Page-Size"] = size.ToString(System.Globalization.CultureInfo.InvariantCulture);
    return Results.Ok(users);
});
app.MapGet("/account/admin/users/{accountId:guid}/detail", async (Guid accountId, HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    var isOwner = ownerAccountId == actor.Value.Id;
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageUsers, isOwner, ct))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    var canManageAccounts = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageAccounts, isOwner, ct);
    var canManageRoles = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageRoles, isOwner, ct);
    var canModerate = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ModerateCommunity, isOwner, ct);
    var canViewAudit = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ViewAuditLogs, isOwner, ct);
    var canManageStatuses = await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ManageProfessionalStatuses, isOwner, ct);

    string userName, email, role, professionalStatus;
    long astatId;
    bool emailConfirmed, blocked, reviewRequired, mfaEnabled;
    DateTime createdAt;
    string? blockReason, reviewReason;
    DateTimeOffset? suspendedUntil, mutedUntil, lastActivity;
    await using (var command = db.CreateCommand("""
        SELECT a.public_id,a.name,a.email,a.confirmed,a.role,a.professional_status,a.created_at,
               COALESCE(m.blocked,false),m.block_reason,m.suspended_until,m.muted_until,
               COALESCE(m.review_required,false),m.review_reason,
               COALESCE((SELECT max(s.last_seen_at) FROM astatradon.sessions s WHERE s.account=a.id),
                        (SELECT max(h.created_at) FROM astatradon.account_login_history h WHERE h.account=a.id)),
               EXISTS(SELECT 1 FROM astatradon.account_mfa f WHERE f.account=a.id AND f.enabled_at IS NOT NULL)
        FROM astatradon.accounts a LEFT JOIN astatradon.moderation_state m ON m.account=a.id
        WHERE a.id=$1 AND a.deleted_at IS NULL
        """))
    {
        Add(command, accountId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.NotFound();
        astatId=reader.GetInt64(0); userName=reader.GetString(1); email=reader.GetString(2);
        emailConfirmed=reader.GetBoolean(3); role=reader.GetString(4); professionalStatus=reader.GetString(5);
        createdAt=reader.GetDateTime(6); blocked=reader.GetBoolean(7);
        blockReason=reader.IsDBNull(8)?null:reader.GetString(8);
        suspendedUntil=reader.IsDBNull(9)?null:reader.GetFieldValue<DateTimeOffset>(9);
        mutedUntil=reader.IsDBNull(10)?null:reader.GetFieldValue<DateTimeOffset>(10);
        reviewRequired=reader.GetBoolean(11); reviewReason=reader.IsDBNull(12)?null:reader.GetString(12);
        lastActivity=reader.IsDBNull(13)?null:reader.GetFieldValue<DateTimeOffset>(13); mfaEnabled=reader.GetBoolean(14);
    }

    var sessions = new List<object>();
    if (canManageAccounts)
    {
        await using var command = db.CreateCommand("""
            SELECT device_name,created_at,last_seen_at,expires FROM astatradon.sessions
            WHERE account=$1 AND refresh_until>now() ORDER BY last_seen_at DESC LIMIT 50
            """);
        Add(command, accountId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) sessions.Add(new {
            deviceName=reader.GetString(0), createdAt=reader.GetFieldValue<DateTimeOffset>(1),
            lastSeenAt=reader.GetFieldValue<DateTimeOffset>(2), expiresAt=reader.GetFieldValue<DateTimeOffset>(3)
        });
    }

    var moderationHistory = new List<object>();
    if (canModerate || canViewAudit)
    {
        await using var command = db.CreateCommand("""
            SELECT actor.name,audit.action,audit.reason,audit.created_at
            FROM astatradon.admin_audit audit JOIN astatradon.accounts actor ON actor.id=audit.actor
            WHERE audit.target=$1 AND ($2::boolean OR audit.action IN ('warn','block','unblock','suspend','mute','unmute'))
            ORDER BY audit.created_at DESC,audit.id DESC LIMIT 100
            """);
        Add(command, accountId, canViewAudit);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) moderationHistory.Add(new {
            actor=reader.GetString(0), action=reader.GetString(1), reason=reader.GetString(2), createdAt=reader.GetDateTime(3)
        });
    }

    var roleHistory = new List<object>();
    if (canManageRoles || canViewAudit)
    {
        await using var command = db.CreateCommand("""
            SELECT COALESCE(actor.name,audit.actor::text),audit.old_role,audit.new_role,audit.reason,audit.created_at
            FROM astatradon.role_audit audit LEFT JOIN astatradon.accounts actor ON actor.id=audit.actor
            WHERE audit.target=$1 ORDER BY audit.created_at DESC,audit.id DESC LIMIT 100
            """);
        Add(command, accountId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) roleHistory.Add(new {
            actor=reader.GetString(0), oldRole=reader.IsDBNull(1)?null:reader.GetString(1),
            newRole=reader.IsDBNull(2)?null:reader.GetString(2), reason=reader.GetString(3), createdAt=reader.GetDateTime(4)
        });
    }

    var professionalStatusHistory = new List<object>();
    if (canManageStatuses)
    {
        await using var command = db.CreateCommand("""
            SELECT h.old_status,h.new_status,h.reason,h.created_at,COALESCE(actor.name,h.actor::text)
            FROM astatradon.professional_status_audit h LEFT JOIN astatradon.accounts actor ON actor.id=h.actor
            WHERE h.account_id=$1 ORDER BY h.created_at DESC,h.id DESC LIMIT 100
            """);
        Add(command, accountId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) professionalStatusHistory.Add(new {
            oldStatus=reader.GetString(0), newStatus=reader.GetString(1), reason=reader.GetString(2),
            createdAt=reader.GetDateTime(3), actor=reader.GetString(4)
        });
    }

    ctx.Response.Headers.CacheControl = "no-store";
    return Results.Ok(new {
        account = new {
            accountId, astatId, userName, email=canManageAccounts?email:null, emailConfirmed, role, professionalStatus,
            createdAt, lastActivity=canManageAccounts?lastActivity:null, blocked, blockReason, suspendedUntil, mutedUntil,
            reviewRequired, reviewReason, mfaEnabled=canManageAccounts?(bool?)mfaEnabled:null,
            activeSessionCount=canManageAccounts?(int?)sessions.Count:null
        },
        permissions = new { canManageAccounts, canManageRoles, canModerate, canViewAudit, canManageStatuses },
        sessions = canManageAccounts?sessions:null, moderationHistory, roleHistory, professionalStatusHistory
    });
});

app.MapGet("/account/admin/users/{accountId:guid}/notes", async (Guid accountId, HttpContext ctx, CancellationToken ct) => {
    if(db is null)return Results.StatusCode(503);
    var actor=await ReadAdminActor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
    if(!await RolePermissions.HasAsync(db,actor.Value.Role,PlatformPermission.ManageAccounts,ownerAccountId==actor.Value.Id,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using var command=db.CreateCommand("""
        SELECT note.id,note.note,note.created_at,author.name FROM astatradon.admin_user_notes note
        JOIN astatradon.accounts author ON author.id=note.author
        WHERE note.account=$1 ORDER BY note.created_at DESC,note.id DESC LIMIT 100
        """);
    Add(command,accountId);await using var reader=await command.ExecuteReaderAsync(ct);var notes=new List<object>();
    while(await reader.ReadAsync(ct))notes.Add(new{id=reader.GetInt64(0),note=reader.GetString(1),createdAt=reader.GetDateTime(2),author=reader.GetString(3)});
    ctx.Response.Headers.CacheControl="no-store";return Results.Ok(notes);
});

app.MapPost("/account/admin/users/{accountId:guid}/notes", async (Guid accountId, HttpContext ctx, AdminUserNoteRequest request, CancellationToken ct) => {
    if(db is null)return Results.StatusCode(503);
    var note=request.Note?.Trim();if(string.IsNullOrWhiteSpace(note)||note.Length is <3 or >2000)return Results.BadRequest();
    await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
    var actor=await ReadLockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();
    var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,transaction,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
    if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts)))return Results.StatusCode(StatusCodes.Status403Forbidden);
    await using(var target=new NpgsqlCommand("SELECT 1 FROM astatradon.accounts WHERE id=$1 AND deleted_at IS NULL FOR UPDATE",connection,transaction)){
        Add(target,accountId);if(await target.ExecuteScalarAsync(ct) is null)return Results.NotFound();
    }
    await using(var insert=new NpgsqlCommand("INSERT INTO astatradon.admin_user_notes(account,author,note) VALUES($1,$2,$3)",connection,transaction)){
        Add(insert,accountId,actor.Value.Id,note);await insert.ExecuteNonQueryAsync(ct);
    }
    await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,'admin_note_added','Private administrative note added')",connection,transaction)){
        Add(audit,actor.Value.Id,accountId);await audit.ExecuteNonQueryAsync(ct);
    }
    await transaction.CommitAsync(ct);ctx.Response.Headers.CacheControl="no-store";return Results.NoContent();
});

app.MapGet("/account/admin/audit", async (HttpContext ctx, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var actor = await ReadAdminActor(db, ctx, ct);
    if (actor is null) return Results.Unauthorized();
    if (!await RolePermissions.HasAsync(db, actor.Value.Role, PlatformPermission.ViewAuditLogs, ownerAccountId == actor.Value.Id, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var query = ctx.Request.Query["query"].ToString().Trim();
    var actionFilter = ctx.Request.Query["action"].ToString().Trim();
    var sourceFilter = ctx.Request.Query["source"].ToString().Trim();
    if (query.Length > 120 || actionFilter.Length > 80 || sourceFilter.Length > 80) return Results.BadRequest();
    if (!int.TryParse(ctx.Request.Query["page"], out var page)) page = 1;
    if (page is < 1 or > 100000) return Results.BadRequest();
    const int pageSize = 50;
    const string auditCte = """
        WITH entries AS (
            SELECT audit.id,'admin'::text AS source,actor.name AS actor,
                   COALESCE(target.name,CASE WHEN audit.action='platform_settings_changed' THEN 'Платформа' ELSE 'Удалённый аккаунт' END) AS target,
                   audit.action,audit.reason,audit.created_at,NULL::text AS old_value,NULL::text AS new_value
            FROM astatradon.admin_audit audit
            JOIN astatradon.accounts actor ON actor.id=audit.actor
            LEFT JOIN astatradon.accounts target ON target.id=audit.target
            UNION ALL
            SELECT audit.id,'role'::text AS source,actor.name AS actor,
                   COALESCE(target.name,'Удалённый аккаунт') AS target,
                   audit.action,audit.reason,audit.created_at,audit.old_role,audit.new_role
            FROM astatradon.role_audit audit
            JOIN astatradon.accounts actor ON actor.id=audit.actor
            LEFT JOIN astatradon.accounts target ON target.id=audit.target
            UNION ALL
            SELECT audit.id,'professional_status_catalog'::text AS source,COALESCE(actor.name,audit.actor::text) AS actor,
                   audit.status_key AS target,'professional_status_' || audit.action AS action,audit.action AS reason,audit.created_at,
                   COALESCE(audit.snapshot->'before'->>'title',audit.snapshot->>'title') AS old_value,
                   COALESCE(audit.snapshot->'after'->>'title',CASE WHEN audit.action='deleted' THEN NULL ELSE audit.snapshot->>'title' END) AS new_value
            FROM astatradon.professional_status_catalog_audit audit
            LEFT JOIN astatradon.accounts actor ON actor.id=audit.actor
        )
        """;
    const string filter = "WHERE ($1='' OR action ILIKE '%' || $1 || '%') AND ($2='' OR concat_ws(' ',actor,target,action,reason,old_value,new_value) ILIKE '%' || $2 || '%') AND ($3='' OR source=$3)";
    const string countSql = auditCte + " SELECT count(*) FROM entries " + filter;
    const string pageSql = auditCte + " SELECT id,source,actor,target,action,reason,created_at,old_value,new_value FROM entries " + filter + " ORDER BY created_at DESC,source,id DESC LIMIT $4 OFFSET $5";
    await using var count = db.CreateCommand(countSql);
    Add(count, actionFilter, query, sourceFilter);
    var total = Convert.ToInt64(await count.ExecuteScalarAsync(ct));
    await using var command = db.CreateCommand(pageSql);
    Add(command, actionFilter, query, sourceFilter, pageSize, (page - 1) * pageSize);
    await using var reader = await command.ExecuteReaderAsync(ct);
    var entries = new List<object>();
    while (await reader.ReadAsync(ct)) entries.Add(new {
        id = reader.GetInt64(0), source = reader.GetString(1), actor = reader.GetString(2), target = reader.GetString(3),
        action = reader.GetString(4), reason = reader.GetString(5), createdAt = reader.GetDateTime(6),
        oldValue = reader.IsDBNull(7) ? null : reader.GetString(7), newValue = reader.IsDBNull(8) ? null : reader.GetString(8)
    });
    ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers["X-Total-Count"] = total.ToString(System.Globalization.CultureInfo.InvariantCulture);
    ctx.Response.Headers["X-Current-Page"] = page.ToString(System.Globalization.CultureInfo.InvariantCulture);
    ctx.Response.Headers["X-Page-Size"] = pageSize.ToString(System.Globalization.CultureInfo.InvariantCulture);
    return Results.Ok(entries);
});
app.MapGet("/platform/settings", async (CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    await using var command = db.CreateCommand("""
        SELECT support_email,official_github_url,official_website_url,platform_name,updated_at
        FROM astatradon.platform_settings WHERE singleton=true
        """);
    await using var reader = await command.ExecuteReaderAsync(ct);
    if (!await reader.ReadAsync(ct)) return Results.Ok(new PlatformSettingsResponse(null,null,null,null,null));
    return Results.Ok(new PlatformSettingsResponse(
        reader.IsDBNull(0)?null:reader.GetString(0),reader.IsDBNull(1)?null:reader.GetString(1),
        reader.IsDBNull(2)?null:reader.GetString(2),reader.IsDBNull(3)?null:reader.GetString(3),
        reader.IsDBNull(4)?null:reader.GetFieldValue<DateTimeOffset>(4)));
});
app.MapPut("/account/admin/platform-settings", async (HttpContext ctx, PlatformSettingsRequest request, CancellationToken ct) => {
    if (db is null) return Results.StatusCode(503);
    var supportEmail=request.SupportEmail?.Trim() ?? "";
    var github=request.OfficialGitHubUrl?.Trim() ?? "";
    var website=request.OfficialWebsiteUrl?.Trim() ?? "";
    var platformName=request.PlatformName?.Trim() ?? "";
    if (request.SupportEmail is null || request.OfficialGitHubUrl is null || request.OfficialWebsiteUrl is null || request.PlatformName is null)
        return Results.BadRequest();
    var emailValid=true;
    if (supportEmail.Length>0) { try { AccountValidation.ValidateEmail(supportEmail); } catch (ArgumentException) { emailValid=false; } }
    if (!emailValid || supportEmail.Length>254 ||
        github.Length>300 || (github.Length>0 && !IsOfficialGitHubUrl(github)) ||
        website.Length>300 || (website.Length>0 && !IsHttpsWebsiteUrl(website)) ||
        platformName.Length>80 || platformName.Any(char.IsControl)) return Results.BadRequest();
    await using var connection=await db.OpenConnectionAsync(ct);
    await using var transaction=await connection.BeginTransactionAsync(ct);
    var actor=await ReadLockedActor(connection,transaction,ctx,ct);
    if (actor is null) return Results.Unauthorized();
    if (actor.Value.Role!="Owner" || ownerAccountId != actor.Value.Id) return Results.StatusCode(StatusCodes.Status403Forbidden);
    var reauthentication=await AdminReauthentication.VerifyAsync(connection,transaction,actor.Value.Id,
        request.ReauthPassword,request.ReauthTotpCode,hasher,cfg["Security:TotpEncryptionKey"],ct);
    if(AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure)return reauthenticationFailure;
    string? oldEmail; string? oldGitHub; string? oldWebsite; string? oldName;
    await using (var read=new NpgsqlCommand("""
        SELECT support_email,official_github_url,official_website_url,platform_name
        FROM astatradon.platform_settings WHERE singleton=true FOR UPDATE
        """,connection,transaction))
    {
        await using var reader=await read.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return Results.StatusCode(503);
        oldEmail=reader.IsDBNull(0)?null:reader.GetString(0); oldGitHub=reader.IsDBNull(1)?null:reader.GetString(1);
        oldWebsite=reader.IsDBNull(2)?null:reader.GetString(2); oldName=reader.IsDBNull(3)?null:reader.GetString(3);
    }
    var changed=new List<string>();
    if ((oldEmail??"")!=supportEmail) changed.Add("SupportEmail");
    if ((oldGitHub??"")!=github) changed.Add("OfficialGitHubUrl");
    if ((oldWebsite??"")!=website) changed.Add("OfficialWebsiteUrl");
    if ((oldName??"")!=platformName) changed.Add("PlatformName");
    if (changed.Count==0) return Results.NoContent();
    await using (var update=new NpgsqlCommand("""
        UPDATE astatradon.platform_settings SET support_email=NULLIF($1,''),official_github_url=NULLIF($2,''),
          official_website_url=NULLIF($3,''),platform_name=NULLIF($4,''),updated_by=$5,updated_at=now()
        WHERE singleton=true
        """,connection,transaction))
    { Add(update,supportEmail,github,website,platformName,actor.Value.Id); await update.ExecuteNonQueryAsync(ct); }
    await using (var audit=new NpgsqlCommand("""
        INSERT INTO astatradon.admin_audit(actor,target,action,reason)
        VALUES ($1,NULL,'platform_settings_changed',$2)
        """,connection,transaction))
    { Add(audit,actor.Value.Id,"Updated official fields: "+string.Join(", ",changed)); await audit.ExecuteNonQueryAsync(ct); }
    await transaction.CommitAsync(ct);
    return Results.NoContent();
});
var monitorStop = app.Lifetime.ApplicationStopping;
_ = Task.Run(async () =>
{
    while (!monitorStop.IsCancellationRequested)
    {
        try
        {
            var snapshot = await CollectPublicHealthAsync(monitorStop);
            await StorePublicHealthAsync(snapshot, monitorStop);
            if(db is not null)
            {
                await using var expiredSessions=db.CreateCommand("DELETE FROM astatradon.sessions WHERE refresh_until<=now()");
                await expiredSessions.ExecuteNonQueryAsync(monitorStop);
                await using var oldRefreshHistory=db.CreateCommand("DELETE FROM astatradon.session_refresh_history WHERE created_at<now()-interval '30 days'");
                await oldRefreshHistory.ExecuteNonQueryAsync(monitorStop);
                await using var oldDeviceChallenges=db.CreateCommand("DELETE FROM astatradon.device_trust_challenges WHERE expires_at<now()-interval '1 day'");
                await oldDeviceChallenges.ExecuteNonQueryAsync(monitorStop);
                await using var oldLoginHistory=db.CreateCommand("DELETE FROM astatradon.account_login_history WHERE created_at<now()-interval '30 days'");
                await oldLoginHistory.ExecuteNonQueryAsync(monitorStop);
            }
        }
        catch (OperationCanceledException) when (monitorStop.IsCancellationRequested) { break; }
        catch { }
        try { await Task.Delay(TimeSpan.FromMinutes(5), monitorStop); }
        catch (OperationCanceledException) when (monitorStop.IsCancellationRequested) { break; }
    }
});
await app.RunAsync();

static async Task<(Guid Id, string Name, string Role)?> ReadAdminActor(
    NpgsqlDataSource dataSource, HttpContext context, CancellationToken ct)
{
    var authorization = context.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return null;
    await using var command = dataSource.CreateCommand("""
        SELECT a.id, a.name, a.role
        FROM astatradon.accounts a
        JOIN astatradon.sessions s ON s.account = a.id
        WHERE s.access = $1 AND s.expires > now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS (SELECT 1 FROM astatradon.moderation_state m
                          WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        """);
    Add(command, Digest(authorization[7..]));
    await using var reader = await command.ExecuteReaderAsync(ct);
    return await reader.ReadAsync(ct) ? (reader.GetGuid(0), reader.GetString(1), reader.GetString(2)) : null;
}

static async Task<(Guid Id, string Name, string Role)?> ReadLockedActor(
    NpgsqlConnection connection, NpgsqlTransaction transaction, HttpContext context, CancellationToken ct)
{
    var authorization = context.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
        return null;
    await using var command = new NpgsqlCommand("""
        SELECT a.id,a.name,a.role FROM astatradon.accounts a
        JOIN astatradon.sessions s ON s.account=a.id
        WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL
          AND NOT EXISTS (SELECT 1 FROM astatradon.moderation_state m
                          WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))
        FOR UPDATE OF a
        """,connection,transaction);
    Add(command,Digest(authorization[7..]));
    await using var reader=await command.ExecuteReaderAsync(ct);
    return await reader.ReadAsync(ct)?(reader.GetGuid(0),reader.GetString(1),reader.GetString(2)):null;
}

static bool IsOfficialGitHubUrl(string value) => Uri.TryCreate(value,UriKind.Absolute,out var uri) &&
    uri.Scheme==Uri.UriSchemeHttps && uri.Host.Equals("github.com",StringComparison.OrdinalIgnoreCase) &&
    uri.IsDefaultPort && string.IsNullOrEmpty(uri.UserInfo) && string.IsNullOrEmpty(uri.Query) &&
    string.IsNullOrEmpty(uri.Fragment) && uri.AbsolutePath.Split('/',StringSplitOptions.RemoveEmptyEntries).Length>=2;

static bool IsValidRoleDefinition(RoleDefinitionRequest request, bool creating)
{
    var validKey = !creating || (!string.IsNullOrWhiteSpace(request.Key) &&
        Regex.IsMatch(request.Key.Trim(), "^custom_[a-z0-9_]{2,32}$", RegexOptions.CultureInvariant));
    return validKey && request.Title is { Length: > 0 and <= 80 } && !string.IsNullOrWhiteSpace(request.Title) &&
        request.Description is { Length: <= 500 } && request.Color is not null &&
        Regex.IsMatch(request.Color, "^#[0-9A-Fa-f]{6}$", RegexOptions.CultureInvariant) &&
        request.Icon is { Length: > 0 and <= 40 } && Regex.IsMatch(request.Icon, "^[a-z0-9-]+$", RegexOptions.CultureInvariant) &&
        request.Priority is > 0 and <= 999 && request.Permissions is not null && request.Permissions.Length <= Enum.GetNames<PlatformPermission>().Length;
}

static bool IsValidCustomProfessionalStatusKey(string key) =>
    Regex.IsMatch(key, "^custom_[A-Za-z0-9_]{1,32}$", RegexOptions.CultureInvariant);

static bool IsValidProfessionalStatusDefinition(ProfessionalStatusDefinitionRequest request, bool creating)
{
    var validKey = !creating || (request.Key is not null && IsValidCustomProfessionalStatusKey(request.Key.Trim()));
    return validKey && request.Title is { Length: > 0 and <= 80 } && !string.IsNullOrWhiteSpace(request.Title) &&
        request.Description is { Length: <= 500 } && request.Color is not null &&
        Regex.IsMatch(request.Color, "^#[0-9A-Fa-f]{6}$", RegexOptions.CultureInvariant) &&
        request.Icon is { Length: > 0 and <= 40 } && Regex.IsMatch(request.Icon, "^[A-Za-z0-9_-]+$", RegexOptions.CultureInvariant) &&
        request.DisplayPriority is >= 0 and <= 1000;
}

static async Task WriteProfessionalStatusCatalogAudit(NpgsqlConnection connection, NpgsqlTransaction transaction, Guid actor,
    string statusKey, string action, string snapshot, CancellationToken ct)
{
    await using var command = new NpgsqlCommand("""
        INSERT INTO astatradon.professional_status_catalog_audit(actor,status_key,action,snapshot)
        VALUES($1,$2,$3,$4::jsonb)
        """, connection, transaction);
    Add(command, actor, statusKey, action, snapshot);
    await command.ExecuteNonQueryAsync(ct);
}

static async Task WriteRoleDefinitionAudit(NpgsqlConnection connection, NpgsqlTransaction transaction, Guid actor,
    string roleKey, string action, string snapshot, CancellationToken ct)
{
    await using var command = new NpgsqlCommand("""
        INSERT INTO astatradon.platform_role_audit(actor,role_key,action,snapshot)
        VALUES($1,$2,$3,$4::jsonb)
        """, connection, transaction);
    Add(command, actor, roleKey, action, snapshot);
    await command.ExecuteNonQueryAsync(ct);
}

static bool IsHttpsWebsiteUrl(string value) => Uri.TryCreate(value,UriKind.Absolute,out var uri) &&
    uri.Scheme==Uri.UriSchemeHttps && uri.HostNameType==UriHostNameType.Dns && uri.IsDefaultPort &&
    string.IsNullOrEmpty(uri.UserInfo);

static string NewCode() => RandomNumberGenerator.GetInt32(1_000_000).ToString("D6",System.Globalization.CultureInfo.InvariantCulture);
static string Token() => WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
static string CleanDeviceLabel(string? value,int limit)
{
    var clean=new string((value??"").Where(c=>!char.IsControl(c)).Take(limit).ToArray()).Trim();
    return string.IsNullOrWhiteSpace(clean)?"Unknown":clean;
}
static byte[] Digest(string token) => SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));
static string? NormalizeRecoveryCode(string? code)
{
    if(code is null)return null;
    var normalized=code.Trim().Replace("-","",StringComparison.Ordinal).Replace(" ","",StringComparison.Ordinal).ToUpperInvariant();
    return normalized.Length==32&&normalized.All(Uri.IsHexDigit)?normalized:null;
}
static async Task<Guid?> SignedInAccountId(NpgsqlDataSource dataSource,HttpContext context,CancellationToken ct)
{
    var authorization=context.Request.Headers.Authorization.ToString();
    if(!authorization.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||authorization.Length!=50)return null;
    await using var cmd=dataSource.CreateCommand("SELECT a.id FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))");
    Add(cmd,Digest(authorization[7..]));
    var result=await cmd.ExecuteScalarAsync(ct);
    return result is Guid id?id:null;
}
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
async Task<bool> SendPasswordReset(string address,string token,string code,CancellationToken ct)
{
    var host=cfg["Smtp:Host"];
    if (string.IsNullOrWhiteSpace(host) || !Uri.TryCreate(cfg["PublicOrigin"],UriKind.Absolute,out var origin) || origin.Scheme!="https" ||
        !MailboxAddress.TryParse(cfg["Smtp:From"],out var from)) return false;
    var message=new MimeMessage(); message.From.Add(from); message.To.Add(MailboxAddress.Parse(address));
    message.Subject="Сброс пароля AstatRadon";
    message.Body=new TextPart("plain"){Text="Для смены пароля откройте ссылку и введите одноразовый код из этого письма: "+
        new Uri(origin,"/reset#"+token)+"\nКод действует 10 минут: "+code+"\nЕсли вы не запрашивали смену пароля, проигнорируйте письмо."};
    try {
        using var smtp=new SmtpClient {Timeout=10000};
        var local=app.Environment.IsDevelopment() && host is "127.0.0.1" or "localhost" or "::1";
        var port=cfg.GetValue("Smtp:Port",587);
        await smtp.ConnectAsync(host,port,local?SecureSocketOptions.None:port==465?SecureSocketOptions.SslOnConnect:SecureSocketOptions.StartTls,ct);
        if (cfg["Smtp:Username"] is { Length: > 0 } user) await smtp.AuthenticateAsync(user,cfg["Smtp:Password"] ?? "",ct);
        await smtp.SendAsync(message,ct); return true;
    } catch (Exception ex) when (ex is not OperationCanceledException) { return false; }
}
record Confirmation(string Token,string? Code);
record MfaEnrollRequest(string? Password);
record RoleDefinitionRequest(string? Key,string? Title,string? Description,string? Color,string? Icon,int Priority,string[]? Permissions,bool Assignable,string? ReauthPassword=null,string? ReauthTotpCode=null);
record AdminReauthenticationRequest(string? ReauthPassword,string? ReauthTotpCode);
record BlackOperationsAccessRequest(Guid AccountId,bool Enabled,string? Reason,string? ReauthPassword,string? ReauthTotpCode);
record BlackOperationsPermissionsRequest(Guid AccountId,string[]? Permissions,string? Reason,string? ReauthPassword,string? ReauthTotpCode);
record BlackOperationsCreateRequest(string? Title,string? Objective,string? AuthorizedScope,string? AuthorizationBasis,int Priority);
record BlackOperationsStatusRequest(string? Status,string? Reason,DateTimeOffset? ExpectedUpdatedAt = null);
record BlackOperationsReportVersionRequest(string? Content,string? Reason,int? ExpectedVersion = null);
record BlackOperationsMessageRequest(string? Body,string? Room,Guid? MaterialId = null);
record BlackOperationsMemberRequest(string? AccountIdentifier,string? Role,string? Reason);
record BlackOperationsTaskRequest(string? Title,string? Description,int Priority,Guid? AssignedTo,DateTimeOffset? DueAt);
record BlackOperationsTaskStatusRequest(string? Status,string? Reason,string? ReviewDecision = null,DateTimeOffset? ExpectedUpdatedAt = null);
record BlackOperationsTaskAssigneeRequest(Guid? AssignedTo,string? Reason,DateTimeOffset? ExpectedUpdatedAt);
record BlackOperationsTaskPriorityRequest(int Priority,string? Reason,DateTimeOffset? ExpectedUpdatedAt);
record BlackOperationsTaskDueDateRequest(DateTimeOffset? DueAt,string? Reason,DateTimeOffset? ExpectedUpdatedAt);
record BlackOperationsTaskDependencyRequest(Guid DependsOn,string? Reason);
record BlackOperationsTaskTemplateRequest(string? TemplateId, AstatRadon.Core.Tools.CustomWorkflowStep[]? Steps = null);
record BlackOperationsApprovalRequest(string? Reason);
record BlackOperationsApprovalDecisionRequest(string? Decision,string? Reason);
record BlackOperationsMaterialRequest(string? Title,string? SourceLabel,string? SourceReference,string? Summary,int Confidence,string? Classification,string? Sha256,Guid? SurfaceAssetId = null);
record BlackOperationsMaterialFileRequest(string? FileName,string? ContentBase64,string? Sha256);
record BlackOperationsMaterialFileRekeyRequest(string? Reason);
record BlackOperationsMaterialReviewRequest(string? Decision,string? Reason);
record BlackOperationsMaterialCommentRequest(string? Body);
record BlackOperationsRetentionRequest(DateTimeOffset ReviewDueAt,bool LegalHold,string? Reason,bool ConfirmHoldRelease=false,DateTimeOffset? ExpectedUpdatedAt=null);
record BlackOperationsEntityRequest(string? Label,string? Kind,string? Summary,string? Classification,int Confidence,string? SourceReference);
record BlackOperationsEntityReviewRequest(string? Decision,string? Reason);
record BlackOperationsEntityLinkRequest(Guid FromEntity,Guid ToEntity,string? Relation,string? Explanation,string? Classification,int Confidence);
record BlackOperationsSurfaceAssetRequest(string? AssetType,string? Identifier,string? Details,string? ScopeReference,string? Classification,int Confidence,string? SourceReference);
record BlackOperationsShadowDnsRequest(string? Domain,string? Type,bool ConfirmedExternalLookup);
record BlackOperationsShadowCertificateRequest(string? Domain,bool ConfirmedExternalLookup);
record BlackOperationsScopedCpeRequest(bool ConfirmedExternalLookup, string? ExpectedCpe, int? StartIndex = null);
record BlackOperationsReconDnsRequest(string? Domain,string? Type);
record BlackOperationsScopedIocRequest(string? Ioc,bool ConfirmedExternalLookup);
record BlackOperationsReconDomainRequest(string? Domain);
record BlackOperationsReconIpRequest(string? Address);
record ProfessionalStatusRequest(string? Status, string? Reason);
record ProfessionalStatusDefinitionRequest(string? Key, string? Title, string? Description, string? Color, string? Icon, int DisplayPriority);
record ModerationAppealAccessRequest(string? Mode,string? Email,string? Password,string? Message,string? TotpCode);
record ModerationAppealReviewRequest(string? Decision,string? Response,string? ReauthPassword=null,string? ReauthTotpCode=null);
record AdminUserNoteRequest(string? Note);
record DeviceTrustEnrollRequest(Guid ChallengeId,string? Password,string? PublicKeySpki,string? Signature,string? Name,string? OperatingSystem,string? AppVersion,bool StrictIp=false,string? SidPseudonym=null,string? InstallationId=null,string? TotpCode=null);
record DeviceTrustRevokeRequest(Guid DeviceId,string? Password);
record DeviceTrustRevokeAllRequest(string? Password);
record DeviceTrustChallengeRequest(Guid DeviceId,string? TrustToken,string? SidPseudonym,string? InstallationId);
record DeviceTrustLoginRequest(Guid ChallengeId,Guid DeviceId,string? TrustToken,string? Signature,string? TotpCode,string? SidPseudonym,string? InstallationId);

public partial class Program { }

record BlackOperationsEditRequest(string? Title,string? Objective,string? AuthorizedScope,string? AuthorizationBasis,int Priority,string? Reason,DateTimeOffset? ExpectedUpdatedAt = null);

record BlackOperationsTransferRequest(Guid DestinationOperation,string? Reason,bool IncludeAttachment = false);
