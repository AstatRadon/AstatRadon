using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportTransferPage
{
    private static bool TryUtc(JsonElement value, out DateTimeOffset time)
    {
        time = default;
        if (value.ValueKind != JsonValueKind.String) return false;
        var text = value.GetString();
        if (text is null || !(text.EndsWith("Z", StringComparison.Ordinal) || text.EndsWith("+00:00", StringComparison.Ordinal))) return false;
        return value.TryGetDateTimeOffset(out time) && time.Offset == TimeSpan.Zero;
    }
    // Validate the response before presenting review decisions for a destination.
    public static bool TryAcceptReviewPage(ISet<Guid> seen, IReadOnlyList<JsonElement> page)
    {
        if (page.Count > 200) return false;
        foreach (var row in page)
        {
            if (row.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(row) ||
                !row.TryGetProperty("destinationOperation", out var operation) || operation.ValueKind != JsonValueKind.String ||
                !operation.TryGetGuid(out var operationId) || operationId == Guid.Empty ||
                !row.TryGetProperty("reviewStatus", out var status) || status.ValueKind != JsonValueKind.String ||
                status.GetString() is not ("pending" or "accepted" or "rejected") ||
                !row.TryGetProperty("createdAt", out var created) || created.ValueKind != JsonValueKind.String ||
                !TryUtc(created, out var createdTime) ||
                !row.TryGetProperty("reason", out var reason) || reason.ValueKind != JsonValueKind.String ||
                !ReportPreflight.IsValidReason(reason.GetString()))
                return false;
            if (!row.TryGetProperty("reviewReason", out var reviewReason) ||
                reviewReason.ValueKind is not (JsonValueKind.Null or JsonValueKind.String) ||
                !row.TryGetProperty("reviewedAt", out var reviewedAt) ||
                reviewedAt.ValueKind is not (JsonValueKind.Null or JsonValueKind.String)) return false;
            if (status.GetString() == "pending")
            {
                if (reviewReason.ValueKind != JsonValueKind.Null || reviewedAt.ValueKind != JsonValueKind.Null) return false;
            }
            else if (reviewReason.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(reviewReason.GetString()) ||
                !ReportPreflight.IsValidReason(reviewReason.GetString(), 1000) || reviewedAt.ValueKind != JsonValueKind.String ||
                !TryUtc(reviewedAt, out var reviewTime) || reviewTime < createdTime) return false;
        }
        return TryAccept(seen, page);
    }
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
