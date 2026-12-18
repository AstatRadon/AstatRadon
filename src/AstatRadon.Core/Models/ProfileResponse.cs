using System;
using System.Collections.Generic;

namespace AstatRadon.Core.Models;

public sealed record ProfileResponse(string Id, string UserName, string Email, bool EmailConfirmed, string Plan, DateTimeOffset CreatedAt, IReadOnlyList<string>? Roles = null, DateTimeOffset? MutedUntil = null, IReadOnlyList<ModerationNotice>? ModerationNotices = null, long AstatId = 0, AccountCapabilities? Capabilities = null, string ProfessionalStatus = "Member");

/// <summary>Server-computed UI capability hints. API handlers remain the security boundary.</summary>
public sealed record AccountCapabilities(
    bool CanModerateCommunity,
    bool CanManageUsers,
    bool CanManageRoles,
    bool CanViewAuditLogs,
    bool CanManagePlatform,
    bool CanPublishNews,
    bool CanManageSupport,
    bool CanManageProfessionalStatuses,
    bool IsOwner,
    bool CanManageAcademy = false,
    bool CanManageAccounts = false,
    bool CanManageCommunitySettings = false,
    bool CanManageSecurity = false);
