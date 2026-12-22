namespace AstatRadon.Core.Models;

/// <summary>Fail-closed visibility rules for Desktop navigation backed by server-computed capabilities.</summary>
public static class AdminNavigationPolicy
{
    public static bool IsAdministrativeItem(string item) => item is
        "Admin Overview" or "Users" or "Roles & Permissions" or "Professional Statuses" or
        "Moderation" or "Audit Logs" or "Platform Admin" or "Community Settings" or "Official Contacts" or "Security Policies" or "BLACK OPS Access";

    public static bool CanAccess(string item, bool hasProfileAccount, AccountCapabilities? capabilities)
    {
        if (!hasProfileAccount || capabilities is null) return false;

        return item switch
        {
            "Admin Overview" or "Moderation" => capabilities.CanModerateCommunity,
            "Users" => capabilities.CanManageUsers,
            "Roles & Permissions" => capabilities.CanManageRoles,
            "Professional Statuses" => capabilities.CanManageProfessionalStatuses,
            "Audit Logs" => capabilities.CanViewAuditLogs,
            "Platform Admin" => capabilities.IsOwner,
            "BLACK OPS Access" => capabilities.IsOwner,
            "Community Settings" => capabilities.CanManageCommunitySettings,
            "Official Contacts" => capabilities.IsOwner,
            "Security Policies" => capabilities.CanManageSecurity,
            _ => false
        };
    }
}
