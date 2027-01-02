using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportHistoryPage
{
    public static bool TryAccept(long? before, IReadOnlyList<JsonElement> page)
    {
        if (before is <= 0 || page.Count > 200) return false;
        long? previous = before;
        foreach (var item in page)
        {
            if (item.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(item) ||
                !item.TryGetProperty("id", out var value) || value.ValueKind != JsonValueKind.Number ||
                !value.TryGetInt64(out var id) || id <= 0 || (previous.HasValue && id >= previous.Value))
                return false;
            previous = id;
        }
        return true;
    }
}
