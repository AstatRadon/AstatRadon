using System.Text.Json;
using System.Text.RegularExpressions;

namespace AstatRadon.Server;

public static class VirusTotalFileReport
{
    private static readonly string[] AnalysisStatNames = ["malicious", "suspicious", "undetected", "harmless", "timeout", "failure"];

    public static JsonElement? TryMap(JsonElement root, string sha256, DateTimeOffset observedAt)
    {
        var normalized = sha256.ToLowerInvariant();
        if (!Regex.IsMatch(normalized, "^[a-f0-9]{64}$", RegexOptions.CultureInvariant) ||
            root.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
            !root.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Object ||
            !data.TryGetProperty("id", out var id) ||
            id.ValueKind != JsonValueKind.String ||
            !string.Equals(id.GetString(), normalized, StringComparison.OrdinalIgnoreCase) ||
            !data.TryGetProperty("attributes", out var attributes) ||
            attributes.ValueKind != JsonValueKind.Object)
            return null;

        static string? ReadString(JsonElement attributes, string name) =>
            attributes.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                ? (value.GetString() is { Length: > 256 } text ? text[..256] : value.GetString())
                : null;

        static int? ReadInt(JsonElement attributes, string name) =>
            attributes.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var result) ? result : null;

        var stats = new Dictionary<string, int>(StringComparer.Ordinal);
        if (attributes.TryGetProperty("last_analysis_stats", out var analysis) && analysis.ValueKind == JsonValueKind.Object)
        {
            foreach (var name in AnalysisStatNames)
            {
                if (analysis.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var count) && count >= 0)
                    stats[name] = count;
            }
        }

        return JsonSerializer.SerializeToElement(new
        {
            source = "VirusTotal",
            state = "ready",
            query = normalized,
            observedAt,
            typeDescription = ReadString(attributes, "type_description"),
            reputation = ReadInt(attributes, "reputation"),
            lastAnalysisDateUnix = ReadInt(attributes, "last_analysis_date"),
            analysisStats = stats,
            note = "Provider-reported observations only; a positive detection is not by itself proof of malware or attribution."
        });
    }
}
