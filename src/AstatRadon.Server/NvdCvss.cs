using System.Text.Json;

namespace AstatRadon.Server;

public static class NvdCvss
{
    public static (double? Score, string? Severity) Read(JsonElement cve)
    {
        if (cve.ValueKind != JsonValueKind.Object || !cve.TryGetProperty("metrics", out var metrics) ||
            metrics.ValueKind != JsonValueKind.Object) return (null, null);
        foreach (var version in new[] { "cvssMetricV40", "cvssMetricV31", "cvssMetricV30", "cvssMetricV2" })
        {
            if (!metrics.TryGetProperty(version, out var rows) || rows.ValueKind != JsonValueKind.Array) continue;
            foreach (var row in rows.EnumerateArray().OrderByDescending(r =>
                r.ValueKind == JsonValueKind.Object && r.TryGetProperty("type", out var type) &&
                type.ValueKind == JsonValueKind.String && type.GetString() == "Primary"))
            {
                if (row.ValueKind != JsonValueKind.Object || !row.TryGetProperty("cvssData", out var data) ||
                    data.ValueKind != JsonValueKind.Object || !data.TryGetProperty("baseScore", out var score) ||
                    score.ValueKind != JsonValueKind.Number || !score.TryGetDouble(out var value) || value is < 0 or > 10) continue;
                string? severity = null;
                if ((data.TryGetProperty("baseSeverity", out var s) || row.TryGetProperty("baseSeverity", out s)) &&
                    s.ValueKind == JsonValueKind.String) severity = s.GetString();
                return (value, severity);
            }
        }
        return (null, null);
    }
}
