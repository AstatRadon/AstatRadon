using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportApprovalPage
{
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
