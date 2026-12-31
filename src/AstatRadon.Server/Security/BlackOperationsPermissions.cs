using Npgsql;

namespace AstatRadon.Server.Security;

/// <summary>Account-level BLACK OPS capabilities, separate from platform roles and operation membership.</summary>
public static class BlackOperationsPermissions
{
    private sealed class RequestAuthorizationLease : IAsyncDisposable
    {
        public RequestAuthorizationLease(Guid accountId, NpgsqlConnection connection, NpgsqlTransaction transaction)
        {
            AccountId = accountId;
            Connection = connection;
            Transaction = transaction;
        }

        public Guid AccountId { get; }
        public NpgsqlConnection Connection { get; }
        public NpgsqlTransaction Transaction { get; }

        public async ValueTask DisposeAsync()
        {
            try
            {
                try { await Transaction.CommitAsync(CancellationToken.None); }
                catch { try { await Transaction.RollbackAsync(CancellationToken.None); } catch { } }
            }
            finally
            {
                try { await Transaction.DisposeAsync(); }
                finally { await Connection.DisposeAsync(); }
            }
        }
    }

    private static readonly string[] Catalog = AstatRadon.Core.Models.BlackOperationsPermissionCatalog.Entries.Select(entry => entry.Key).ToArray();
    private static readonly object RequestLeaseKey = new();

    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly(Catalog);

    public static bool IsValidSet(IEnumerable<string>? permissions)
    {
        if (permissions is null) return false;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var permission in permissions)
            if (permission is null || !Catalog.Contains(permission, StringComparer.Ordinal) || !seen.Add(permission))
                return false;
        return true;
    }

    // Streaming requests must recheck without retaining authorization locks for the
    // lifetime of the response, so revocation can take effect while connected.
    public static async Task<bool> HasStreamAccessAsync(NpgsqlDataSource db, Guid accountId, string permission, CancellationToken ct)
    {
        if (!Catalog.Contains(permission, StringComparer.Ordinal)) return false;
        await using var command = db.CreateCommand("""
            SELECT EXISTS(
                SELECT 1 FROM astatradon.black_ops_access access
                JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key
                  AND role.is_system AND NOT role.assignable
                  AND role.permissions @> ARRAY['AccessBlackOperations']::text[]
                JOIN astatradon.accounts account ON account.id=access.account
                JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL
                WHERE access.account=$1 AND access.enabled AND access.role_key='BlackOperationsSpecialist'
                  AND access.permissions @> ARRAY[$2]::text[] AND account.confirmed AND account.deleted_at IS NULL
                  AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state state
                      WHERE state.account=account.id AND (state.blocked OR state.suspended_until>now()))
            )
            """);
        command.Parameters.AddWithValue(accountId);
        command.Parameters.AddWithValue(permission);
        return await command.ExecuteScalarAsync(ct) is true;
    }

    // A stream must recheck the session, capability and operation membership
    // together. No transaction or row lock survives the individual poll.
    public static async Task<bool> HasOperationStreamAccessAsync(NpgsqlDataSource db, byte[] sessionDigest,
        Guid operationId, string permission, CancellationToken ct)
    {
        if (sessionDigest.Length != 32 || operationId == Guid.Empty || !Catalog.Contains(permission, StringComparer.Ordinal)) return false;
        await using var command = db.CreateCommand("""
            SELECT EXISTS(
                SELECT 1 FROM astatradon.sessions session
                JOIN astatradon.accounts account ON account.id=session.account
                JOIN astatradon.black_ops_access access ON access.account=account.id
                JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key
                  AND role.is_system AND NOT role.assignable
                  AND role.permissions @> ARRAY['AccessBlackOperations']::text[]
                JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL
                JOIN astatradon.black_ops_operation_members member ON member.account=account.id AND member.operation=$2
                WHERE session.access=$1 AND session.expires>now() AND account.confirmed AND account.deleted_at IS NULL
                  AND access.enabled AND access.role_key='BlackOperationsSpecialist' AND access.permissions @> ARRAY[$3]::text[]
                  AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state state
                      WHERE state.account=account.id AND (state.blocked OR state.suspended_until>now()))
            )
            """);
        command.Parameters.AddWithValue(sessionDigest);
        command.Parameters.AddWithValue(operationId);
        command.Parameters.AddWithValue(permission);
        return await command.ExecuteScalarAsync(ct) is true;
    }
    public static async Task<bool> HasAsync(NpgsqlDataSource db, HttpContext context, Guid accountId, string permission, CancellationToken ct)
    {
        if (!Catalog.Contains(permission, StringComparer.Ordinal)) return false;
        var existingLease = context.Items.TryGetValue(RequestLeaseKey, out var item) ? item as RequestAuthorizationLease : null;
        if (existingLease is not null && existingLease.AccountId != accountId)
            throw new InvalidOperationException("A request cannot hold BLACK OPS authorization leases for multiple accounts.");

        var connection = existingLease?.Connection ?? await db.OpenConnectionAsync(ct);
        var transaction = existingLease?.Transaction;
        try
        {
            transaction ??= await connection.BeginTransactionAsync(ct);
            var authorization = context.Request.Headers.Authorization.ToString();
            if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || authorization.Length != 50)
            {
                if (existingLease is null)
                {
                    await transaction.RollbackAsync(ct);
                    await transaction.DisposeAsync();
                    await connection.DisposeAsync();
                }
                return false;
            }
            // Serialize session revocation with the authorized request.
            await using (var session = new NpgsqlCommand("""
                SELECT account FROM astatradon.sessions
                WHERE access=$1 AND account=$2 AND expires>now() FOR SHARE
                """, connection, transaction))
            {
                session.Parameters.AddWithValue(System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(authorization[7..])));
                session.Parameters.AddWithValue(accountId);
                if (await session.ExecuteScalarAsync(ct) is not Guid)
                {
                    if (existingLease is null)
                    {
                        await transaction.RollbackAsync(ct);
                        await transaction.DisposeAsync();
                        await connection.DisposeAsync();
                    }
                    return false;
                }
            }
            // Hold a shared row lock through response completion. Owner revocation or
            // capability updates must wait for an in-flight authorized operation, while
            // a request resuming after revocation commits sees the new permissions.
            await using var command = new NpgsqlCommand("""
                SELECT access.account
                FROM astatradon.black_ops_access access
                JOIN astatradon.black_ops_roles role
                  ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable
                  AND role.permissions @> ARRAY['AccessBlackOperations']::text[]
                JOIN astatradon.accounts account ON account.id=access.account
                JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL
                WHERE access.account=$1 AND access.enabled
                  AND access.role_key='BlackOperationsSpecialist'
                  AND access.permissions @> ARRAY[$2]::text[]
                  AND account.confirmed AND account.deleted_at IS NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM astatradon.moderation_state state
                      WHERE state.account=account.id AND (state.blocked OR state.suspended_until>now())
                  )
                FOR SHARE OF access, account, mfa, role
                """, connection, transaction);
            command.Parameters.AddWithValue(accountId);
            command.Parameters.AddWithValue(permission);
            var allowed = await command.ExecuteScalarAsync(ct) is Guid;
            // A moderation row can be inserted while the account lock is being
            // acquired. Recheck in a new READ COMMITTED statement after locking.
            if (allowed)
            {
                await using var eligibility = new NpgsqlCommand("""
                    SELECT NOT EXISTS (SELECT 1 FROM astatradon.moderation_state
                        WHERE account=$1 AND (blocked OR suspended_until>now()))
                    """, connection, transaction);
                eligibility.Parameters.AddWithValue(accountId);
                allowed = await eligibility.ExecuteScalarAsync(ct) is true;
            }
            if (!allowed)
            {
                if (existingLease is null)
                {
                    await transaction.RollbackAsync(ct);
                    try { await transaction.DisposeAsync(); }
                    finally { await connection.DisposeAsync(); }
                }
                return false;
            }

            if (existingLease is null)
            {
                var lease = new RequestAuthorizationLease(accountId, connection, transaction!);
                context.Items[RequestLeaseKey] = lease;
                context.Response.OnCompleted(static state => ((RequestAuthorizationLease)state).DisposeAsync().AsTask(), lease);
            }
            return true;
        }
        catch
        {
            if (existingLease is null)
            {
                if (transaction is not null)
                {
                    try { await transaction.RollbackAsync(CancellationToken.None); } catch { }
                    try { await transaction.DisposeAsync(); }
                    finally { await connection.DisposeAsync(); }
                }
                else await connection.DisposeAsync();
            }
            throw;
        }
    }
}
