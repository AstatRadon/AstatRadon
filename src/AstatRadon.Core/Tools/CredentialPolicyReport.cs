using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class CredentialPolicyReport
{
    /// <summary>Exports only manually selected storage controls, never a password or hash.</summary>
    public static string Export(CredentialStoragePolicyResult policy, DateTimeOffset exportedAt)
    {
        ArgumentNullException.ThrowIfNull(policy);
        var checkedPolicy = CredentialPolicyAssessment.AssessStoragePolicy(policy.UsesSaltedPasswordHash,
            policy.RateLimitsAuthentication, policy.BlocksWeakPasswords, policy.SupportsPasswordManagers,
            policy.ReviewsHashingCost, policy.SupportsMfa);
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-credential-policy-review-v1",
            exportedAtUtc = exportedAt.ToUniversalTime(),
            controls = new
            {
                checkedPolicy.UsesSaltedPasswordHash, checkedPolicy.RateLimitsAuthentication,
                checkedPolicy.BlocksWeakPasswords, checkedPolicy.SupportsPasswordManagers,
                checkedPolicy.ReviewsHashingCost, checkedPolicy.SupportsMfa
            },
            checkedPolicy.MeetsCoreGuidance,
            checkedPolicy.UnverifiedControls,
            limitation = "Manual self-assessment only. No service, password, hash or account was tested."
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
