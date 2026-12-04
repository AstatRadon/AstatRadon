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
    PublishNews,
    ManageSupport,
    ManageContent,
    ManageAcademy,
    ManageSecurity,
    ManageProfessionalStatuses
}

public static class RolePermissions
{
    public static bool Has(string? role, PlatformPermission permission, bool isConfiguredOwner = false)
    {
        if (role == "Owner") return isConfiguredOwner;
        return permission switch
        {
            PlatformPermission.ModerateCommunity => role is "CoOwner" or "SuperAdministrator" or "Admin" or "Administrator"
                or "SeniorModerator" or "Moderator" or "CommunityManager" or "JuniorModerator",
            PlatformPermission.ManageUsers => role is "CoOwner" or "SuperAdministrator" or "Admin" or "Administrator"
                or "SeniorModerator" or "Moderator" or "SupportLead",
            PlatformPermission.ManageAccounts or PlatformPermission.ManageRoles =>
                role is "CoOwner" or "SuperAdministrator" or "Admin" or "Administrator",
            PlatformPermission.ManageCommunitySettings => role is "CoOwner" or "SuperAdministrator" or "Admin" or "Administrator" or "CommunityManager",
            PlatformPermission.ViewAuditLogs => role is "CoOwner" or "SuperAdministrator" or "Admin" or "Administrator" or "SecurityOfficer" or "Auditor",
            PlatformPermission.PublishNews => role is "CoOwner" or "SuperAdministrator" or "ContentManager",
            PlatformPermission.ManageSupport => role is "CoOwner" or "SuperAdministrator" or "Admin" or "Administrator" or "Moderator" or "SupportLead" or "SupportAgent",
            PlatformPermission.ManageContent => role is "CoOwner" or "SuperAdministrator" or "ContentManager",
            PlatformPermission.ManageAcademy => role is "CoOwner" or "SuperAdministrator" or "AcademyManager" or "Instructor",
            PlatformPermission.ManageSecurity => role is "CoOwner" or "SecurityOfficer",
            PlatformPermission.ManageProfessionalStatuses => role is "CoOwner" or "SuperAdministrator",
            PlatformPermission.ManagePlatform => false,
            _ => false
        };
    }

    public static async Task<bool> HasAsync(NpgsqlDataSource db, string? role, PlatformPermission permission,
        bool isConfiguredOwner, CancellationToken ct)
    {
        if (role == "Owner") return isConfiguredOwner;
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
        await using var command = db.CreateCommand("SELECT permissions FROM astatradon.platform_roles WHERE role_key=$1");
        command.Parameters.AddWithValue(role ?? "");
        var value = await command.ExecuteScalarAsync(ct);
        return value is string[] permissions ? permissions.ToHashSet(StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal);
    }
}
