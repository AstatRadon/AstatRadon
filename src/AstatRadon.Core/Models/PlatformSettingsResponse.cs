namespace AstatRadon.Core.Models;

public sealed record PlatformSettingsResponse(
    string? SupportEmail,
    string? OfficialGitHubUrl,
    string? OfficialWebsiteUrl,
    string? PlatformName,
    DateTimeOffset? UpdatedAt = null);
