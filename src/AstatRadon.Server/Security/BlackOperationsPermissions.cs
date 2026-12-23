using Npgsql;

namespace AstatRadon.Server.Security;

/// <summary>Account-level BLACK OPS capabilities, separate from platform roles and operation membership.</summary>
public static class BlackOperationsPermissions
{
    private static readonly string[] Catalog =
    [
        "ViewOperations", "ManageOperations", "ManageMembers",
        "ReadMaterials", "SubmitMaterials", "ReviewMaterials",
        "ReadMatrix", "EditMatrix", "ReadSurface", "EditSurface",
        "ReadTasks", "ManageTasks", "UpdateAssignedTasks", "ManageApprovals",
        "UseTools", "Communicate"
    ];

    public static IReadOnlyList<string> All => Catalog;

    public static bool IsValidSet(IEnumerable<string> permissions) =>
        permissions.All(permission => Catalog.Contains(permission, StringComparer.Ordinal));

    public static async Task<bool> HasAsync(NpgsqlDataSource db, Guid accountId, string permission, CancellationToken ct)
    {
        if (!Catalog.Contains(permission, StringComparer.Ordinal)) return false;
        // Evaluate role, MFA, account state, moderation, and the requested capability
        // in one PostgreSQL statement so a concurrent revocation cannot split the check.
        await using var command = db.CreateCommand("""
            SELECT EXISTS(
                SELECT 1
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
            )
            """);
        command.Parameters.AddWithValue(accountId);
        command.Parameters.AddWithValue(permission);
        return await command.ExecuteScalarAsync(ct) is true;
    }
}
