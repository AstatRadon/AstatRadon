using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class RetentionReviewPage
{
    public static bool TryAccept(DateTimeOffset? afterTime, Guid? afterId, IReadOnlyList<JsonElement> page)
    {
        if (afterTime.HasValue != afterId.HasValue || afterId == Guid.Empty || page.Count > 300) return false;
        var seen = new HashSet<Guid>();
        if (afterId.HasValue) seen.Add(afterId.Value);
        foreach (var item in page)
        {
            if (item.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(item) ||
                !item.TryGetProperty("materialId", out var idValue) || idValue.ValueKind != JsonValueKind.String ||
                !idValue.TryGetGuid(out var id) || id == Guid.Empty || !seen.Add(id) ||
                !item.TryGetProperty("title", out var title) || title.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(title.GetString()) || ReportPreflight.HasUnsafeText(title.GetString()!) ||
                !item.TryGetProperty("reason", out var reason) || reason.ValueKind != JsonValueKind.String ||
                !ReportPreflight.IsValidReason(reason.GetString(), 800) ||
                !item.TryGetProperty("reviewDueAt", out var timeValue) || timeValue.ValueKind != JsonValueKind.String ||
                !timeValue.TryGetDateTimeOffset(out var time)) return false;
            if (afterTime.HasValue && (time < afterTime.Value ||
                (time == afterTime.Value && string.CompareOrdinal(id.ToString("D"), afterId!.Value.ToString("D")) <= 0))) return false;
            afterTime = time;
            afterId = id;
        }
        return true;
    }
}
