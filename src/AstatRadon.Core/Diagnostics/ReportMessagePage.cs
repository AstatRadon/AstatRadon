using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportMessagePage
{
    // Report entries must contain the fields returned by the room endpoint.
    public static bool HasReportFields(JsonElement item)
    {
        if (item.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(item) ||
            !item.TryGetProperty("body", out var body) || body.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(body.GetString()) || body.GetString()!.Length > 4000 ||
            !item.TryGetProperty("author", out var author) || author.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(author.GetString()) ||
            !item.TryGetProperty("createdAt", out var created) || created.ValueKind != JsonValueKind.String ||
            !created.TryGetDateTimeOffset(out _) ) return false;
        var stamp = created.GetString();
        if (stamp is null || !(stamp.EndsWith("Z", StringComparison.Ordinal) || stamp.EndsWith("+00:00", StringComparison.Ordinal))) return false;
        return item.TryGetProperty("materialId", out var material) &&
            (material.ValueKind == JsonValueKind.Null ||
             (material.ValueKind == JsonValueKind.String && material.TryGetGuid(out var id) && id != Guid.Empty));
    }

    // The endpoint selects newest IDs first, then returns each page in ascending order.
    public static bool TryGetNextCursor(IReadOnlyList<JsonElement> page, long? before, out long? next)
    {
        next = before;
        if (before is <= 0 || page.Count > 100) return false;
        long? previous = null;
        long? first = null;
        foreach (var item in page)
        {
            if (item.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(item) || !item.TryGetProperty("id", out var id) ||
                id.ValueKind != JsonValueKind.Number || !id.TryGetInt64(out long value) ||
                value <= 0 || (previous.HasValue && value <= previous.Value) ||
                (before.HasValue && value >= before.Value))
                return false;
            if (!previous.HasValue) first = value;
            previous = value;
        }
        next = first ?? before;
        return true;
    }
}
