namespace AstatRadon.Core.Models;

public sealed record ModerationRequest(string UserName, string Action, string Reason, int? DurationMinutes = null, string? ReauthPassword = null, string? ReauthTotpCode = null);
