using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class SurfaceRevisionPage
{
    public static bool TryAccept(long? afterId, IReadOnlyList<JsonElement> page, out long? nextId)
    {
        nextId = afterId;
        if (page.Count > 200) return false;
        foreach (var item in page)
        {
            if (item.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(item) ||
                !item.TryGetProperty("id", out var value) || value.ValueKind != JsonValueKind.Number ||
                !value.TryGetInt64(out var id) || id <= 0 || (nextId.HasValue && id <= nextId.Value))
                return false;
            nextId = id;
        }
        return true;
    }
}
