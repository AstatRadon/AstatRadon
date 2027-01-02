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
    /// <summary>Checks an exported manual review by recomputing its derived fields.</summary>
    public static bool Verify(string json, out CredentialStoragePolicyResult? policy)
    {
        policy = null;
        if (json is null || json.Length > 16384) return false;
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            var root = doc.RootElement;
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("controls", out var controls) || controls.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("exportedAtUtc", out var time) || !time.TryGetDateTimeOffset(out var exported))
                return false;
            bool Read(string name) => controls.GetProperty(name).GetBoolean();
            var assessed = CredentialPolicyAssessment.AssessStoragePolicy(
                Read("UsesSaltedPasswordHash"), Read("RateLimitsAuthentication"), Read("BlocksWeakPasswords"),
                Read("SupportsPasswordManagers"), Read("ReviewsHashingCost"), Read("SupportsMfa"));
            using var expected = JsonDocument.Parse(Export(assessed, exported));
            if (!JsonElement.DeepEquals(root, expected.RootElement)) return false;
            policy = assessed;
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        { return false; }
    }
}
