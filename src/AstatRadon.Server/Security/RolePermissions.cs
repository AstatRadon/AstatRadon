namespace AstatRadon.Server.Security;

/// <summary>Server-side permissions for the built-in account roles. Rank remains for channel visibility and role ordering.</summary>
public enum PlatformPermission
{
    ModerateCommunity,
    ManageUsers,
    ManageAccounts,
    ManageRoles,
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
            PlatformPermission.ManageAccounts or PlatformPermission.ManageRoles or PlatformPermission.ViewAuditLogs =>
                role == "Admin",
            PlatformPermission.ManagePlatform or PlatformPermission.PublishNews => false,
            _ => false
        };
    }
}
