using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class MaterialCursorPage
{
    public static bool MatchesAsset(IReadOnlyList<JsonElement> page, Guid assetId) =>
        assetId != Guid.Empty && page.All(item => item.ValueKind == JsonValueKind.Object &&
            item.TryGetProperty("surfaceAssetId", out var value) && value.ValueKind == JsonValueKind.String &&
            value.TryGetGuid(out var linked) && linked == assetId);

    // PostgreSQL orders by submitted_at DESC, id ASC.
    public static bool TryAccept(IReadOnlyList<JsonElement> existing, IReadOnlyList<JsonElement> page)
    {
        if (!ReportGuidPage.TryAccept(existing, page)) return false;
        DateTime? previousTime = null;
        string? previousId = null;
        foreach (var item in existing.Concat(page))
        {
            if (!item.TryGetProperty("submittedAt", out var time) || time.ValueKind != JsonValueKind.String ||
                !time.TryGetDateTime(out var currentTime)) return false;
            var currentId = item.GetProperty("id").GetGuid().ToString("D");
            if (previousTime.HasValue && (currentTime > previousTime.Value ||
                (currentTime == previousTime.Value && string.CompareOrdinal(currentId, previousId) <= 0))) return false;
            previousTime = currentTime;
            previousId = currentId;
        }
        return true;
    }
}
