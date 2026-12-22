using Npgsql;

namespace AstatRadon.Server.Security;

/// <summary>Authorizes the BLACK OPS workspace independently of an account's administrative platform role.</summary>
public static class BlackOperationsAuthorization
{
    public static async Task<bool> HasAccessAsync(NpgsqlDataSource db, Guid accountId, CancellationToken ct)
    {
        await using var command = db.CreateCommand("""
            SELECT EXISTS(
                SELECT 1
                FROM astatradon.black_ops_access access
                JOIN astatradon.black_ops_roles role ON role.role_key=access.role_key AND role.is_system AND NOT role.assignable
                JOIN astatradon.accounts account ON account.id=access.account
                JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL
                WHERE access.account=$1 AND access.enabled AND access.role_key='BlackOperationsSpecialist'
                  AND role.permissions @> ARRAY['AccessBlackOperations']
                  AND account.confirmed AND account.deleted_at IS NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM astatradon.moderation_state state
                      WHERE state.account=account.id AND (state.blocked OR state.suspended_until>now())
                  )
            )
            """);
        command.Parameters.AddWithValue(accountId);
        return await command.ExecuteScalarAsync(ct) is true;
    }
}
