using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text;

namespace AstatRadon.Core.Diagnostics;

public static class ReportComparisonArtifact
{
    public const int MaximumBytes = 8_000_000;

    public static string Create(Guid operationId, int beforeVersion, string before, string beforeHash,
        int afterVersion, string after, string afterHash, DateTimeOffset comparedAt)
    {
        if (operationId == Guid.Empty || beforeVersion < 1 || afterVersion <= beforeVersion ||
            !ReportContentIntegrity.Verify(before, beforeHash) || !ReportContentIntegrity.Verify(after, afterHash))
            throw new ArgumentException("Нужны проверенные версии отчёта в возрастающем порядке.");
        var diff = ReportVersionComparison.CompareChanges(before, after);
        var json = JsonSerializer.Serialize(new
        {
            format = "astatradon-report-comparison-v1", comparedAtUtc = comparedAt.ToUniversalTime(),
            operationId, before = new { version = beforeVersion, sha256 = beforeHash },
            after = new { version = afterVersion, sha256 = afterHash },
            onlyLineEndingsChanged = ReportVersionComparison.OnlyLineEndingsChanged(before, after),
            diff.UsedSingleRangeFallback, diff.Changes
        }, new JsonSerializerOptions { WriteIndented = true });
        if (Encoding.UTF8.GetByteCount(json) > MaximumBytes)
            throw new ArgumentException("Экспорт сравнения превышает допустимый размер.");
        return json;
    }

    public static bool Verify(string json, Guid operationId, int beforeVersion, string before,
        string? beforeHash, int afterVersion, string after, string? afterHash)
    {
        if (operationId == Guid.Empty || beforeVersion < 1 || afterVersion <= beforeVersion ||
            json is null || json.Length > MaximumBytes || Encoding.UTF8.GetByteCount(json) > MaximumBytes ||
            !ReportContentIntegrity.Verify(before, beforeHash) ||
            !ReportContentIntegrity.Verify(after, afterHash)) return false;
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 32 });
            var root = doc.RootElement;
            if (!UniqueJsonFields.AreUnique(root) ||
                !(HasFields(root, "format", "operationId", "comparedAtUtc", "before", "after", "UsedSingleRangeFallback", "Changes") ||
                  HasFields(root, "format", "operationId", "comparedAtUtc", "before", "after", "UsedSingleRangeFallback", "Changes", "onlyLineEndingsChanged")))
                return false;
            if (root.GetProperty("format").GetString() != "astatradon-report-comparison-v1" ||
                root.GetProperty("operationId").GetGuid() != operationId ||
                root.GetProperty("comparedAtUtc").ValueKind != JsonValueKind.String ||
                !root.GetProperty("comparedAtUtc").TryGetDateTimeOffset(out var comparedAt) ||
                comparedAt.Offset != TimeSpan.Zero ||
                !HasUtcDesignator(root.GetProperty("comparedAtUtc").GetString())) return false;
            static bool Matches(JsonElement e, int version, string? hash) =>
                HasFields(e, "version", "sha256") && e.GetProperty("version").GetInt32() == version &&
                string.Equals(e.GetProperty("sha256").GetString(), hash, StringComparison.OrdinalIgnoreCase);
            if (!Matches(root.GetProperty("before"), beforeVersion, beforeHash) ||
                !Matches(root.GetProperty("after"), afterVersion, afterHash)) return false;
            if (root.TryGetProperty("onlyLineEndingsChanged", out var endings) &&
                (endings.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                 endings.GetBoolean() != ReportVersionComparison.OnlyLineEndingsChanged(before, after))) return false;
            var expected = ReportVersionComparison.CompareChanges(before, after);
            if (root.GetProperty("UsedSingleRangeFallback").GetBoolean() != expected.UsedSingleRangeFallback) return false;
            var supplied = JsonNode.Parse(root.GetProperty("Changes").GetRawText());
            return JsonNode.DeepEquals(supplied, JsonSerializer.SerializeToNode(expected.Changes));
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or ArgumentException)
        {
            return false;
        }
    }

    private static bool HasFields(JsonElement element, params string[] fields)
    {
        if (element.ValueKind != JsonValueKind.Object) return false;
        var actual = element.EnumerateObject().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        return actual.SetEquals(fields);
    }

    private static bool HasUtcDesignator(string? timestamp) =>
        timestamp is not null && (timestamp.EndsWith("Z", StringComparison.Ordinal) ||
                                  timestamp.EndsWith("+00:00", StringComparison.Ordinal));
}
