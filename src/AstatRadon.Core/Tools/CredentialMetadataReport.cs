using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class CredentialMetadataReport
{
    /// <summary>Exports structural findings only. Input IDs and salts are excluded.</summary>
    public static string Export(string input, string? comparison, DateTimeOffset exportedAt)
    {
        var result = CredentialHashMetadataAssessment.Analyze(input);
        int? sharedSalts = string.IsNullOrWhiteSpace(comparison)
            ? null : CredentialHashMetadataAssessment.CountSharedSalts(input, comparison);
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-credential-metadata-review-v1",
            exportedAtUtc = exportedAt.ToUniversalTime(),
            result.EntryCount,
            result.Findings,
            sharedSalts,
            limitation = "Structural metadata review only. No passwords, hashes, identifiers or salts are included. KDF security was not verified."
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
