using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportGuidPage
{
    public static bool TryReadMatrix(JsonElement page, out JsonElement[] entities, out JsonElement[] links)
    {
        entities = [];
        links = [];
        if (page.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(page) ||
            !page.TryGetProperty("entities", out var entityArray) || entityArray.ValueKind != JsonValueKind.Array ||
            !page.TryGetProperty("links", out var linkArray) || linkArray.ValueKind != JsonValueKind.Array ||
            entityArray.GetArrayLength() > 200 || linkArray.GetArrayLength() > 200) return false;
        entities = entityArray.EnumerateArray().ToArray();
        links = linkArray.EnumerateArray().ToArray();
        return true;
    }

    // Reject a whole page before merging if IDs are missing or repeated.
    public static bool TryAccept(IEnumerable<JsonElement> existing, IReadOnlyList<JsonElement> page)
    {
        if (page.Count > 200) return false;
        var ids = new HashSet<Guid>();
        foreach (var item in existing)
            if (!TryAdd(item, ids)) return false;
        foreach (var item in page)
            if (!TryAdd(item, ids)) return false;
        return true;
    }

    private static bool TryAdd(JsonElement item, HashSet<Guid> ids) =>
        item.ValueKind == JsonValueKind.Object &&
        AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(item) &&
        item.TryGetProperty("id", out var value) && value.ValueKind == JsonValueKind.String &&
        value.TryGetGuid(out var id) && id != Guid.Empty && ids.Add(id);
}
