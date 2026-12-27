namespace AstatRadon.Core.Models;

public sealed record AssignRoleRequest(string UserName, string Role, string? Reason = null, string? ReauthPassword = null, string? ReauthTotpCode = null);
