using Npgsql;

namespace AstatRadon.Server.Security;

/// <summary>Server-side permissions for the built-in account roles. Rank remains for channel visibility and role ordering.</summary>
public enum PlatformPermission
{
    ModerateCommunity,
    ManageUsers,
    ManageAccounts,
    ManageRoles,
    ManageCommunitySettings,
    ViewAuditLogs,
    ManagePlatform,
    PublishNews
}

public static class RolePermissions
{
    public static bool Has(string? role, PlatformPermission permission, bool isConfiguredOwner = false)
    {
        if (role == "Owner") return isConfiguredOwner;
        return permission switch
        {
            PlatformPermission.ModerateCommunity or PlatformPermission.ManageUsers =>
                role is "Admin" or "Moderator",
            PlatformPermission.ManageAccounts or PlatformPermission.ManageRoles or PlatformPermission.ManageCommunitySettings or PlatformPermission.ViewAuditLogs =>
                role == "Admin",
            PlatformPermission.ManagePlatform or PlatformPermission.PublishNews => false,
            _ => false
        };
    }

    public static async Task<bool> HasAsync(NpgsqlDataSource db, string? role, PlatformPermission permission,
        bool isConfiguredOwner, CancellationToken ct)
    {
        if (role == "Owner") return isConfiguredOwner;
        if (role is "Admin" or "Moderator" or "Analyst" or "Member" or "Guest") return Has(role, permission);
        await using var command = db.CreateCommand("SELECT $2=ANY(permissions) FROM astatradon.platform_roles WHERE role_key=$1");
        command.Parameters.AddWithValue(role ?? "");
        command.Parameters.AddWithValue(permission.ToString());
        return await command.ExecuteScalarAsync(ct) is true;
    }

    public static async Task<HashSet<string>> GetPermissionsAsync(NpgsqlDataSource db, string? role,
        bool isConfiguredOwner, CancellationToken ct)
    {
        if (role == "Owner" && isConfiguredOwner)
            return Enum.GetNames<PlatformPermission>().ToHashSet(StringComparer.Ordinal);
        if (role is "Admin" or "Moderator" or "Analyst" or "Member" or "Guest")
            return Enum.GetValues<PlatformPermission>().Where(permission => Has(role, permission))
                .Select(permission => permission.ToString()).ToHashSet(StringComparer.Ordinal);
        await using var command = db.CreateCommand("SELECT permissions FROM astatradon.platform_roles WHERE role_key=$1");
        command.Parameters.AddWithValue(role ?? "");
        var value = await command.ExecuteScalarAsync(ct);
        return value is string[] permissions ? permissions.ToHashSet(StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal);
    }
}
