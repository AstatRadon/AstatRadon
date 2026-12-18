namespace AstatRadon.Core.Models;

public sealed record PlatformSettingsRequest(
    string? SupportEmail,
    string? OfficialGitHubUrl,
    string? OfficialWebsiteUrl,
    string? PlatformName,
    string? ReauthPassword = null,
    string? ReauthTotpCode = null);
