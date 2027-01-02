using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportMessagePage
{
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
