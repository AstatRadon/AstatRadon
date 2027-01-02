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
    /// <summary>Verifies a redacted export against explicitly supplied metadata.</summary>
    public static bool Verify(string json, string input, string? comparison)
    {
        if (json is null || json.Length > 16384) return false;
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("exportedAtUtc", out var timestamp) ||
                !timestamp.TryGetDateTimeOffset(out var exported)) return false;
            using var expected = JsonDocument.Parse(Export(input, comparison, exported));
            return JsonElement.DeepEquals(root, expected.RootElement);
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException)
        { return false; }
    }
}
