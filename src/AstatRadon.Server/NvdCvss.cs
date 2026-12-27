using System.Text.Json;
using System.Text.RegularExpressions;

namespace AstatRadon.Server;

public static class NvdCvss
{
    public sealed record Assessment(double? Score, string? Severity, string? Version, string? Vector, string? Source);

    public static (double? Score, string? Severity) Read(JsonElement cve)
    {
        var assessment = ReadAssessment(cve);
        return (assessment.Score, assessment.Severity);
    }

    public static Assessment ReadAssessment(JsonElement cve)
    {
        var empty = new Assessment(null, null, null, null, null);
        if (cve.ValueKind != JsonValueKind.Object || !cve.TryGetProperty("metrics", out var metrics) ||
            metrics.ValueKind != JsonValueKind.Object) return empty;
        foreach (var (key, version) in new[] { ("cvssMetricV40", "4.0"), ("cvssMetricV31", "3.1"), ("cvssMetricV30", "3.0"), ("cvssMetricV2", "2.0") })
        {
            if (!metrics.TryGetProperty(key, out var rows) || rows.ValueKind != JsonValueKind.Array) continue;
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
                string? vector = data.TryGetProperty("vectorString", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
                if (vector is not null && (vector.Length > 256 || !Regex.IsMatch(vector, @"^[A-Z0-9:/._-]+$", RegexOptions.CultureInvariant))) vector = null;
                string? source = row.TryGetProperty("source", out var src) && src.ValueKind == JsonValueKind.String ? src.GetString() : null;
                if (source?.Length > 160) source = null;
                return new(value, severity, version, vector, source);
            }
        }
        return empty;
    }
}
