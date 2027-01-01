using System.Text.Json;
using System.Text.Json.Nodes;

namespace AstatRadon.Core.Diagnostics;

public static class ReportComparisonResponse
{
    public static bool Verify(JsonElement response, Guid operationId, int beforeVersion, string before,
        string? beforeHash, int afterVersion, string after, string? afterHash)
    {
        if (operationId == Guid.Empty || beforeVersion < 1 || afterVersion <= beforeVersion ||
            !ReportContentIntegrity.Verify(before, beforeHash) || !ReportContentIntegrity.Verify(after, afterHash)) return false;
        try
        {
            if (!UniqueJsonFields.AreUnique(response) ||
                !(HasFields(response, "operationId", "before", "after", "comparison") ||
                  HasFields(response, "operationId", "before", "after", "comparison", "onlyLineEndingsChanged")) ||
                response.GetProperty("operationId").GetGuid() != operationId) return false;
            static bool Matches(JsonElement version, int number, string? hash) =>
                HasFields(version, "version", "sha256") && version.GetProperty("version").GetInt32() == number &&
                string.Equals(version.GetProperty("sha256").GetString(), hash, StringComparison.OrdinalIgnoreCase);
            if (!Matches(response.GetProperty("before"), beforeVersion, beforeHash) ||
                !Matches(response.GetProperty("after"), afterVersion, afterHash)) return false;
            if (response.TryGetProperty("onlyLineEndingsChanged", out var endings) &&
                (endings.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                 endings.GetBoolean() != ReportVersionComparison.OnlyLineEndingsChanged(before, after))) return false;
            var expected = JsonSerializer.SerializeToNode(ReportVersionComparison.CompareChanges(before, after),
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
            return JsonNode.DeepEquals(JsonNode.Parse(response.GetProperty("comparison").GetRawText()), expected);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or FormatException or JsonException or ArgumentException or OverflowException)
        {
            return false;
        }
    }
    private static bool HasFields(JsonElement element, params string[] fields) =>
        element.ValueKind == JsonValueKind.Object &&
        element.EnumerateObject().Select(property => property.Name).ToHashSet(StringComparer.Ordinal).SetEquals(fields);
}
