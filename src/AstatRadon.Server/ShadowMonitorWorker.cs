using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AstatRadon.Core.Tools;
using Npgsql;

namespace AstatRadon.Server;

public sealed class ShadowMonitorWorker(IServiceProvider services, IHttpClientFactory clients,
    ILogger<ShadowMonitorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var db = services.GetService<NpgsqlDataSource>();
        if (db is null) return;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        do
        {
            try
            {
                await using (var expire=db.CreateCommand("""
                    UPDATE astatradon.black_ops_shadow_schedules
                    SET enabled=false,lease_id=NULL,lease_until=NULL,last_result='expired'
                    WHERE enabled AND expires_at<=now()
                    """))
                    await expire.ExecuteNonQueryAsync(stoppingToken);
                for (int i = 0; i < 10 && await RunOneAsync(db, stoppingToken); i++) { }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex) { logger.LogWarning(ex, "SHADOW scheduling cycle failed"); }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task<bool> RunOneAsync(NpgsqlDataSource db, CancellationToken ct)
    {
        var lease = Guid.NewGuid();
        Guid id, operation, actor;
        string domain, type;
        int interval, failures;
        DateTimeOffset expires;
        await using (var claim = db.CreateCommand("""
            UPDATE astatradon.black_ops_shadow_schedules SET lease_id=$1,lease_until=now()+interval '2 minutes'
            WHERE id=(SELECT id FROM astatradon.black_ops_shadow_schedules
                WHERE enabled AND expires_at>now() AND next_at<=now() AND (lease_until IS NULL OR lease_until<now())
                ORDER BY next_at FOR UPDATE SKIP LOCKED LIMIT 1)
            RETURNING id,operation,actor,domain,record_type,interval_minutes,failures,expires_at
            """))
        {
            claim.Parameters.AddWithValue(lease);
            await using var reader = await claim.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return false;
            id=reader.GetGuid(0); operation=reader.GetGuid(1); actor=reader.GetGuid(2);
            domain=reader.GetString(3); type=reader.GetString(4); interval=reader.GetInt32(5);
            failures=reader.GetInt32(6); expires=reader.GetFieldValue<DateTimeOffset>(7);
        }
        try
        {
            if (!await AuthorizedAsync(db, id, lease, ct)) { await FinishAsync(db,id,lease,expires,interval,failures,true,ct); return true; }
            string hash;
            int status=0;
            string[] records=Array.Empty<string>();
            string? certificateJson=null;
            if(type=="CT")
            {
                using var response=await clients.CreateClient("CertTransparency").GetAsync(
                    "https://crt.sh/?q="+Uri.EscapeDataString("%."+domain)+"&output=json",HttpCompletionOption.ResponseHeadersRead,ct);
                response.EnsureSuccessStatusCode();
                using var stream=await response.Content.ReadAsStreamAsync(ct);
                using var buffer=new MemoryStream();
                var chunk=new byte[8192];int read;
                while((read=await stream.ReadAsync(chunk,ct))>0)
                {
                    if(buffer.Length+read>2000000)throw new InvalidDataException();
                    buffer.Write(chunk,0,read);
                }
                using var json=JsonDocument.Parse(buffer.ToArray(),new JsonDocumentOptions{MaxDepth=24});
                if(!ShadowCertificateResponse.TryRead(json.RootElement,domain,out var certificates))throw new InvalidDataException();
                certificateJson=JsonSerializer.Serialize(certificates);
                hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(certificateJson)));
            }
            else
            {
                using var response = await clients.CreateClient("PublicDns").GetAsync(
                    "https://cloudflare-dns.com/dns-query?name="+Uri.EscapeDataString(domain)+"&type="+type,
                    HttpCompletionOption.ResponseHeadersRead, ct);
                response.EnsureSuccessStatusCode();
                using var stream = await response.Content.ReadAsStreamAsync(ct);
                using var buffer = new MemoryStream();
                var chunk = new byte[8192];int read;
                while ((read = await stream.ReadAsync(chunk, ct)) > 0)
                {
                    if (buffer.Length + read > 256000) throw new InvalidDataException();
                    buffer.Write(chunk, 0, read);
                }
                using var json = JsonDocument.Parse(buffer.ToArray(), new JsonDocumentOptions { MaxDepth=12 });
                if (!ShadowDnsQuestion.Matches(json.RootElement,domain,type) ||
                    !ShadowDnsQuestion.TryGetObservableStatus(json.RootElement,out status) ||
                    !ShadowDnsQuestion.TryReadRecords(json.RootElement,status,out records)) throw new InvalidDataException();
                hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(status.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n"+string.Join("\n",records))));
            }
            await using var connection=await db.OpenConnectionAsync(ct);
            await using var tx=await connection.BeginTransactionAsync(ct);
            if (!await AuthorizedAsync(connection,tx,id,lease,ct)) { await tx.RollbackAsync(ct); await FinishAsync(db,id,lease,expires,interval,failures,true,ct); return true; }
            if(type=="CT")
            {
                await SaveCertificateAsync(connection,tx,operation,actor,domain,hash,certificateJson!,ct);
            }
            else
            {



            Guid targetId;
            await using(var ensure=new NpgsqlCommand("""
                INSERT INTO astatradon.black_ops_shadow_dns_targets(id,operation,domain,record_type)
                VALUES($1,$2,$3,$4) ON CONFLICT(operation,domain,record_type) DO NOTHING
                """,connection,tx))
            {
                foreach(var value in new object[]{Guid.NewGuid(),operation,domain,type}) ensure.Parameters.AddWithValue(value);
                await ensure.ExecuteNonQueryAsync(ct);
            }
            string? previous;
            await using(var target=new NpgsqlCommand("""
                SELECT id,current_hash FROM astatradon.black_ops_shadow_dns_targets
                WHERE operation=$1 AND domain=$2 AND record_type=$3 FOR UPDATE
                """,connection,tx))
            {
                foreach(var value in new object[]{operation,domain,type}) target.Parameters.AddWithValue(value);
                await using var reader=await target.ExecuteReaderAsync(ct);
                if(!await reader.ReadAsync(ct)) throw new InvalidOperationException("Missing DNS target");
                targetId=reader.GetGuid(0); previous=reader.IsDBNull(1)?null:reader.GetString(1).Trim();
            }
            var change=previous is null?"baseline":previous==hash?"unchanged":"changed";
            long observation;
            await using(var insert=new NpgsqlCommand("""
                INSERT INTO astatradon.black_ops_shadow_dns_observations(target,operation,actor,previous_hash,content_hash,records,change_kind,dns_status)
                VALUES($1,$2,$3,$4,$5,$6,$7,$8) RETURNING id
                """,connection,tx))
            {
                foreach(var value in new object[]{targetId,operation,actor}) insert.Parameters.AddWithValue(value);
                insert.Parameters.Add(new NpgsqlParameter { NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Text,Value=(object?)previous??DBNull.Value });
                foreach(var value in new object[]{hash,records,change,status}) insert.Parameters.AddWithValue(value);
                observation=(long)(await insert.ExecuteScalarAsync(ct)??throw new InvalidOperationException());
            }
            await using(var update=new NpgsqlCommand("UPDATE astatradon.black_ops_shadow_dns_targets SET current_hash=$2,current_records=$3,last_observed_at=now() WHERE id=$1",connection,tx))
            {
                foreach(var value in new object[]{targetId,hash,records}) update.Parameters.AddWithValue(value);
                await update.ExecuteNonQueryAsync(ct);
            }
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail) VALUES($1,$2,'shadow_scheduled_dns',$3)",connection,tx))
            {
                foreach(var value in new object[]{operation,actor,$"{domain} · {type} · {change} · SHA-256 {hash}"}) audit.Parameters.AddWithValue(value);
                await audit.ExecuteNonQueryAsync(ct);
            }
            if(change=="changed")
            {
                await using var notify=new NpgsqlCommand("""
                    INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary)
                    SELECT m.account,NULL,$1,'blackops:shadow:scheduled:'||$2::text,
                      'SHADOW обнаружил изменение DNS '||$3||' ('||$4||').'
                    FROM astatradon.black_ops_operation_members m
                    JOIN astatradon.accounts a ON a.id=m.account AND a.confirmed AND a.deleted_at IS NULL
                    JOIN astatradon.black_ops_access x ON x.account=m.account AND x.enabled AND x.role_key='BlackOperationsSpecialist' AND x.permissions @> ARRAY['UseTools']::text[]
                    JOIN astatradon.black_ops_roles r ON r.role_key=x.role_key AND r.is_system AND NOT r.assignable AND r.permissions @> ARRAY['AccessBlackOperations']::text[]
                    JOIN astatradon.account_mfa f ON f.account=m.account AND f.enabled_at IS NOT NULL
                    WHERE m.operation=$1 AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state s WHERE s.account=m.account AND (s.blocked OR s.suspended_until>now()))
                    ON CONFLICT(account,event_key) DO NOTHING
                    """,connection,tx);
                foreach(var value in new object[]{operation,observation,domain,type}) notify.Parameters.AddWithValue(value);
                await notify.ExecuteNonQueryAsync(ct);
            }

            }
            await FinishAsync(connection,tx,id,lease,expires,interval,0,false,ct);
            await tx.CommitAsync(ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or InvalidDataException ||
            ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            logger.LogWarning("SHADOW observation {Schedule} failed: {Error}",id,ex.GetType().Name);
            await FinishAsync(db,id,lease,expires,interval,Math.Min(100,failures+1),failures>=5,ct);
        }
        return true;
    }

    private static async Task SaveCertificateAsync(NpgsqlConnection connection,NpgsqlTransaction tx,
        Guid operation,Guid actor,string domain,string hash,string json,CancellationToken ct)
    {
        await using(var ensure=new NpgsqlCommand("""
            INSERT INTO astatradon.black_ops_shadow_ct_targets(id,operation,domain)
            VALUES($1,$2,$3) ON CONFLICT(operation,domain) DO NOTHING
            """,connection,tx))
        {
            foreach(var value in new object[]{Guid.NewGuid(),operation,domain})ensure.Parameters.AddWithValue(value);
            await ensure.ExecuteNonQueryAsync(ct);
        }
        Guid targetId;string? previous;
        await using(var target=new NpgsqlCommand("""
            SELECT id,current_hash FROM astatradon.black_ops_shadow_ct_targets
            WHERE operation=$1 AND domain=$2 FOR UPDATE
            """,connection,tx))
        {
            target.Parameters.AddWithValue(operation);target.Parameters.AddWithValue(domain);
            await using var reader=await target.ExecuteReaderAsync(ct);
            if(!await reader.ReadAsync(ct))throw new InvalidOperationException("Missing CT target");
            targetId=reader.GetGuid(0);previous=reader.IsDBNull(1)?null:reader.GetString(1).Trim();
        }
        var change=previous is null?"baseline":previous==hash?"unchanged":"changed";
        long observation;
        await using(var insert=new NpgsqlCommand("""
            INSERT INTO astatradon.black_ops_shadow_ct_observations(target,operation,actor,previous_hash,content_hash,records,change_kind)
            VALUES($1,$2,$3,$4,$5,$6::jsonb,$7) RETURNING id
            """,connection,tx))
        {
            foreach(var value in new object[]{targetId,operation,actor})insert.Parameters.AddWithValue(value);
            insert.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlTypes.NpgsqlDbType.Text,Value=(object?)previous??DBNull.Value});
            foreach(var value in new object[]{hash,json,change})insert.Parameters.AddWithValue(value);
            observation=(long)(await insert.ExecuteScalarAsync(ct)??throw new InvalidOperationException());
        }
        await using(var update=new NpgsqlCommand("""
            UPDATE astatradon.black_ops_shadow_ct_targets SET current_hash=$2,current_records=$3::jsonb,last_observed_at=now() WHERE id=$1
            """,connection,tx))
        {
            foreach(var value in new object[]{targetId,hash,json})update.Parameters.AddWithValue(value);
            await update.ExecuteNonQueryAsync(ct);
        }
        await using(var audit=new NpgsqlCommand("""
            INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)
            VALUES($1,$2,'shadow_scheduled_certificate',$3)
            """,connection,tx))
        {
            foreach(var value in new object[]{operation,actor,$"{domain} · CT · {change} · SHA-256 {hash}"})audit.Parameters.AddWithValue(value);
            await audit.ExecuteNonQueryAsync(ct);
        }
        if(change!="changed")return;
        await using var notify=new NpgsqlCommand("""
            INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary)
            SELECT m.account,NULL,$1,'blackops:shadow:scheduled:ct:'||$2::text,
              'SHADOW обнаружил изменение публичных записей CT для '||$3||'.'
            FROM astatradon.black_ops_operation_members m
            JOIN astatradon.accounts a ON a.id=m.account AND a.confirmed AND a.deleted_at IS NULL
            JOIN astatradon.black_ops_access x ON x.account=m.account AND x.enabled AND x.role_key='BlackOperationsSpecialist' AND x.permissions @> ARRAY['UseTools']::text[]
            JOIN astatradon.black_ops_roles r ON r.role_key=x.role_key AND r.is_system AND NOT r.assignable AND r.permissions @> ARRAY['AccessBlackOperations']::text[]
            JOIN astatradon.account_mfa f ON f.account=m.account AND f.enabled_at IS NOT NULL
            WHERE m.operation=$1 AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state s WHERE s.account=m.account AND (s.blocked OR s.suspended_until>now()))
            ON CONFLICT(account,event_key) DO NOTHING
            """,connection,tx);
        foreach(var value in new object[]{operation,observation,domain})notify.Parameters.AddWithValue(value);
        await notify.ExecuteNonQueryAsync(ct);
    }

    private static async Task<bool> AuthorizedAsync(NpgsqlDataSource db,Guid id,Guid lease,CancellationToken ct)
    {
        await using var connection=await db.OpenConnectionAsync(ct);
        await using var tx=await connection.BeginTransactionAsync(ct);
        return await AuthorizedAsync(connection,tx,id,lease,ct);
    }

    private static async Task<bool> AuthorizedAsync(NpgsqlConnection connection,NpgsqlTransaction tx,Guid id,Guid lease,CancellationToken ct)
    {
        await using var command=new NpgsqlCommand("""
            SELECT s.id FROM astatradon.black_ops_shadow_schedules s
            JOIN astatradon.black_ops_operations o ON o.id=s.operation AND o.status='active'
            JOIN astatradon.black_ops_operation_members m ON m.operation=o.id AND m.account=s.actor
            JOIN astatradon.accounts a ON a.id=s.actor AND a.confirmed AND a.deleted_at IS NULL
            JOIN astatradon.black_ops_access x ON x.account=a.id AND x.enabled AND x.role_key='BlackOperationsSpecialist' AND x.permissions @> ARRAY['UseTools']::text[]
            JOIN astatradon.black_ops_roles r ON r.role_key=x.role_key AND r.is_system AND NOT r.assignable AND r.permissions @> ARRAY['AccessBlackOperations']::text[]
            JOIN astatradon.account_mfa f ON f.account=a.id AND f.enabled_at IS NOT NULL
            WHERE s.id=$1 AND s.lease_id=$2 AND s.enabled AND s.expires_at>now() AND s.lease_until>now()
            AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,'[,;'||chr(10)||chr(13)||']+') e(v) WHERE lower(trim(v))=s.domain)
            AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state b WHERE b.account=a.id AND (b.blocked OR b.suspended_until>now()))
            FOR SHARE OF s,o,m,a,x,r,f
            """,connection,tx);
        command.Parameters.AddWithValue(id); command.Parameters.AddWithValue(lease);
        if (await command.ExecuteScalarAsync(ct) is not Guid) return false;
        // A moderation row may be inserted while the account lock is being acquired.
        // Recheck after obtaining the locks, using a fresh READ COMMITTED snapshot.
        await using var eligibility = new NpgsqlCommand("""
            SELECT NOT EXISTS (
                SELECT 1 FROM astatradon.moderation_state b
                JOIN astatradon.black_ops_shadow_schedules s ON s.actor=b.account
                WHERE s.id=$1 AND (b.blocked OR b.suspended_until>now()))
            """, connection, tx);
        eligibility.Parameters.AddWithValue(id);
        return await eligibility.ExecuteScalarAsync(ct) is true;
    }

    private static async Task FinishAsync(NpgsqlDataSource db,Guid id,Guid lease,DateTimeOffset expires,int interval,int failures,bool stop,CancellationToken ct)
    {
        await using var connection=await db.OpenConnectionAsync(ct);
        await using var tx=await connection.BeginTransactionAsync(ct);
        await FinishAsync(connection,tx,id,lease,expires,interval,failures,stop,ct);
        await tx.CommitAsync(ct);
    }

    private static async Task FinishAsync(NpgsqlConnection connection,NpgsqlTransaction tx,Guid id,Guid lease,DateTimeOffset expires,int interval,int failures,bool stop,CancellationToken ct)
    {
        var next=ShadowMonitorSchedule.Next(DateTimeOffset.UtcNow,expires,TimeSpan.FromMinutes(interval),failures);
        await using var command=new NpgsqlCommand("""
            UPDATE astatradon.black_ops_shadow_schedules SET enabled=$3,next_at=$4,failures=$5,lease_id=NULL,lease_until=NULL,
                last_result=$6,last_checked_at=now()
            WHERE id=$1 AND lease_id=$2
            """,connection,tx);
        foreach(var value in new object[]{id,lease,!stop && next.HasValue,next ?? expires,failures,
            ShadowMonitorSchedule.Result(stop,failures,next.HasValue)}) command.Parameters.AddWithValue(value);
        await command.ExecuteNonQueryAsync(ct);
    }
}
