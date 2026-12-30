using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportTransferPage
{
    // A transfer is identified by its destination material within the source history.
    public static bool TryAccept(ISet<Guid> seen, IReadOnlyList<JsonElement> page)
    {
        if (page.Count > 200) return false;
        var added = new HashSet<Guid>();
        foreach (var row in page)
        {
            if (row.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(row) ||
                !row.TryGetProperty("destinationMaterial", out var material) ||
                material.ValueKind != JsonValueKind.String || !material.TryGetGuid(out var id) ||
                id == Guid.Empty || seen.Contains(id) || !added.Add(id))
                return false;
        }
        foreach (var id in added) seen.Add(id);
        return true;
    }
}
