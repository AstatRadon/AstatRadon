using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Exports aggregate comparison results without endpoints or application metadata.</summary>
public static class SpectreComparisonExport
{
    public static string Create(PcapMetadataReport before, PcapMetadataReport after,
        string beforeSha256, string afterSha256, DateTimeOffset exportedAt)
    {
        static string Hash(string value)
        {
            if (value is null || value.Length != 64 || !value.All(Uri.IsHexDigit))
                throw new ArgumentException("Ожидается SHA-256 в шестнадцатеричном виде.");
            return value.ToUpperInvariant();
        }

        var firstHash = Hash(beforeSha256);
        var secondHash = Hash(afterSha256);
        var comparison = SpectreCaptureComparer.Compare(before, after);
        return JsonSerializer.Serialize(new
        {
            schema = "astatradon.spectre.comparison.v1",
            exportedAtUtc = exportedAt.ToUniversalTime(),
            beforeSha256 = firstHash,
            afterSha256 = secondHash,
            comparison.BeforePackets,
            comparison.AfterPackets,
            comparison.BeforePacketsPerSecond,
            comparison.AfterPacketsPerSecond,
            comparison.Limited,
            limitations = comparison.Limitations,
            protocols = comparison.Protocols.Select(p => new { p.Protocol, p.Before, p.After, p.Difference }),
            limitation = "Rates use observed packet spans. Aggregate differences do not establish an incident."
        }, new JsonSerializerOptions { WriteIndented = true });
    }
    // Recompute the complete export from the selected source reports and hashes.
    public static bool Verify(string json, PcapMetadataReport before, PcapMetadataReport after,
        string beforeSha256, string afterSha256)
    {
        if (json is null || System.Text.Encoding.UTF8.GetByteCount(json) > 262144) return false;
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 16 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("exportedAtUtc", out var time) || time.ValueKind != JsonValueKind.String ||
                !time.TryGetDateTimeOffset(out var stamp) || stamp == default || stamp.Offset != TimeSpan.Zero)
                return false;
            var expected = System.Text.Json.Nodes.JsonNode.Parse(Create(before, after, beforeSha256, afterSha256, stamp));
            return System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(json), expected);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }
}
