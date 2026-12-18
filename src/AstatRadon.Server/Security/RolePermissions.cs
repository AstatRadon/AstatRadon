using Npgsql;

namespace AstatRadon.Server.Security;

/// <summary>Server-side permissions stored in the shared role catalog. Rank remains for channel visibility and role ordering.</summary>
public enum PlatformPermission
{
    ModerateCommunity,
    ManageUsers,
    ManageAccounts,
    ManageRoles,
    ManageCommunitySettings,
    ViewAuditLogs,
    ManagePlatform,
    PublishNews,
    ManageSupport,
    ManageContent,
    ManageAcademy,
    ManageSecurity,
    ManageProfessionalStatuses
}

public static class RolePermissions
{
    public sealed record AssignmentSnapshot(
        HashSet<string> ActorPermissions,
        HashSet<string> RequestedPermissions,
        int ActorPriority,
        int TargetPriority,
        int RequestedPriority,
        bool RequestedAssignable,
        bool RequestedExists);

    public sealed record ModerationSnapshot(
        HashSet<string> ActorPermissions,
        int ActorPriority,
        int TargetPriority,
        int MemberPriority);

    /// <summary>Reads actor permissions and all relevant hierarchy ranks under locks held until the mutation commits.</summary>
    public static async Task<ModerationSnapshot> ReadModerationSnapshotAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string actorRole, string targetRole,
        bool actorIsConfiguredOwner, CancellationToken ct)
    {
        var roles = new Dictionary<string, (string[] Permissions, int Priority)>(StringComparer.Ordinal);
        await using (var command = new NpgsqlCommand("""
            SELECT role_key, permissions, priority
            FROM astatradon.platform_roles
            WHERE role_key = ANY($1)
            ORDER BY role_key
            FOR UPDATE
            """, connection, transaction))
        {
            command.Parameters.AddWithValue(new[] { actorRole, targetRole, "Member" }.Distinct(StringComparer.Ordinal).ToArray());
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                roles[reader.GetString(0)] = (reader.GetFieldValue<string[]>(1), reader.GetInt32(2));
        }

        var actorPermissions = actorRole == "Owner"
            ? actorIsConfiguredOwner ? Enum.GetNames<PlatformPermission>().ToHashSet(StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal)
            : roles.TryGetValue(actorRole, out var actor) ? actor.Permissions.ToHashSet(StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal);
        if (actorRole != "Owner" || !actorIsConfiguredOwner)
        {
            actorPermissions.Remove(nameof(PlatformPermission.ManagePlatform));
            actorPermissions.Remove(nameof(PlatformPermission.PublishNews));
        }
        return new ModerationSnapshot(actorPermissions,
            roles.TryGetValue(actorRole, out var actorDefinition) ? actorDefinition.Priority : 0,
            roles.TryGetValue(targetRole, out var targetDefinition) ? targetDefinition.Priority : 0,
            roles.TryGetValue("Member", out var memberDefinition) ? memberDefinition.Priority : 0);
    }

    /// <summary>Reads authorization data while holding row locks until the caller's transaction ends.</summary>
    public static async Task<AssignmentSnapshot> ReadAssignmentSnapshotAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string actorRole, string targetRole, string requestedRole,
        bool actorIsConfiguredOwner, CancellationToken ct)
    {
        var roles = new Dictionary<string, (string[] Permissions, int Priority, bool Assignable)>(StringComparer.Ordinal);
        await using (var command = new NpgsqlCommand("""
            SELECT role_key, permissions, priority, assignable
            FROM astatradon.platform_roles
            WHERE role_key = ANY($1)
            ORDER BY role_key
            FOR UPDATE
            """, connection, transaction))
        {
            command.Parameters.AddWithValue(new[] { actorRole, targetRole, requestedRole }.Distinct(StringComparer.Ordinal).ToArray());
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                roles[reader.GetString(0)] = (reader.GetFieldValue<string[]>(1), reader.GetInt32(2), reader.GetBoolean(3));
        }

        var actorPermissions = actorRole == "Owner"
            ? actorIsConfiguredOwner ? Enum.GetNames<PlatformPermission>().ToHashSet(StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal)
            : roles.TryGetValue(actorRole, out var actor) ? actor.Permissions.ToHashSet(StringComparer.Ordinal) : new(StringComparer.Ordinal);
        if (actorRole != "Owner" || !actorIsConfiguredOwner)
        {
            actorPermissions.Remove(nameof(PlatformPermission.ManagePlatform));
            actorPermissions.Remove(nameof(PlatformPermission.PublishNews));
        }
        var requestedExists = roles.TryGetValue(requestedRole, out var requested);
        roles.TryGetValue(actorRole, out var actorDefinition);
        roles.TryGetValue(targetRole, out var targetDefinition);
        return new AssignmentSnapshot(actorPermissions,
            requestedExists ? requested.Permissions.ToHashSet(StringComparer.Ordinal) : new(StringComparer.Ordinal),
            actorDefinition.Priority,
            targetDefinition.Priority,
            requestedExists ? requested.Priority : 0,
            requestedExists && requested.Assignable,
            requestedExists);
    }

    public static async Task<bool> HasAsync(NpgsqlDataSource db, string? role, PlatformPermission permission,
        bool isConfiguredOwner, CancellationToken ct)
    {
        if (role == "Owner") return isConfiguredOwner;
        if (permission is PlatformPermission.ManagePlatform or PlatformPermission.PublishNews) return false;
        await using var command = db.CreateCommand("SELECT $2=ANY(permissions) FROM astatradon.platform_roles WHERE role_key=$1");
        command.Parameters.AddWithValue(role ?? "");
        command.Parameters.AddWithValue(permission.ToString());
        return await command.ExecuteScalarAsync(ct) is true;
    }

}
