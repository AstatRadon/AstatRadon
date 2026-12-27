namespace AstatRadon.Core.Models;

/// <summary>Non-secret view of the effective server security configuration for authorized security staff.</summary>
public sealed record AdminSecurityPolicySnapshot(
    int ApiRequestsPerMinute,
    int AuthenticationRequestsPerMinute,
    bool TotpEncryptionConfigured,
    bool ConfiguredOwnerIdentityPresent,
    IReadOnlyList<string> AuthenticationRateLimitedEndpoints);
