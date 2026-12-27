using System.Globalization;
using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public sealed record ReportTimelineEntry(DateTimeOffset Time, string Kind, string Id, string Label);

public static class ReportTimeline
{
    public static IEnumerable<ReportTimelineEntry> Read(IEnumerable<JsonElement> items, string kind, string timeKey, string labelKey, bool numeric = false)
    {
        foreach (var item in items)
        {
            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty(timeKey, out var time) ||
                time.ValueKind != JsonValueKind.String || !HasExplicitOffset(time.GetString()) || !time.TryGetDateTimeOffset(out var stamp) ||
                !item.TryGetProperty("id", out var id)) continue;
            string identifier = numeric
                ? id.ValueKind == JsonValueKind.Number && id.TryGetInt64(out var number) && number > 0 ? number.ToString(CultureInfo.InvariantCulture) : ""
                : id.ValueKind == JsonValueKind.String && id.TryGetGuid(out var guid) && guid != Guid.Empty ? guid.ToString("D") : "";
            if (identifier.Length == 0) continue;
            string label = item.TryGetProperty(labelKey, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() ?? "—" : "—";
            yield return new(stamp.ToUniversalTime(), kind, identifier, label);
        }
    }

    // JSON timestamps without an offset depend on the machine's local time zone.
    private static bool HasExplicitOffset(string? value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        if (value.EndsWith("Z", StringComparison.Ordinal)) return true;
        return value.Length >= 6 && (value[^6] == '+' || value[^6] == '-') && value[^3] == ':' &&
            char.IsAsciiDigit(value[^5]) && char.IsAsciiDigit(value[^4]) &&
            char.IsAsciiDigit(value[^2]) && char.IsAsciiDigit(value[^1]);
    }
    public static IOrderedEnumerable<ReportTimelineEntry> Order(IEnumerable<ReportTimelineEntry> entries) =>
        entries.OrderBy(x => x.Time).ThenBy(x => x.Kind, StringComparer.Ordinal).ThenBy(x => x.Id, StringComparer.Ordinal);
}
