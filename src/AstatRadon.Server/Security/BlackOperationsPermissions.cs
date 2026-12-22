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
        if (!await BlackOperationsAuthorization.HasAccessAsync(db, accountId, ct)) return false;
        await using var command = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_access WHERE account=$1 AND enabled AND permissions @> ARRAY[$2]::text[])");
        command.Parameters.AddWithValue(accountId);
        command.Parameters.AddWithValue(permission);
        return await command.ExecuteScalarAsync(ct) is true;
    }
}
