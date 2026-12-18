namespace AstatRadon.Core.Models;

public sealed record AdminReauthenticationRequest(string? ReauthPassword, string? ReauthTotpCode);
