using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using AstatRadon.Core.Diagnostics;

namespace AstatRadon.Core.Tools;

public static class ForensicTimelineComparisonExport
{
    public static string Create(IEnumerable<ImportedTimelineEvent> previous, IEnumerable<ImportedTimelineEvent> current,
        DateTimeOffset exportedAt)
    {
        var before = previous.Take(ForensicTimelineImport.MaximumEvents + 1).ToArray();
        var after = current.Take(ForensicTimelineImport.MaximumEvents + 1).ToArray();
        var changes = ForensicTimelineComparison.Compare(before, after);
        static string Digest(ImportedTimelineEvent[] events) => Convert.ToHexString(SHA256.HashData(
            Encoding.UTF8.GetBytes(ForensicTimelineImport.Export(events, DateTimeOffset.UnixEpoch))));
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-timeline-comparison-v1",
            exportedAtUtc = exportedAt.ToUniversalTime(),
            previousTimelineSha256 = Digest(before),
            currentTimelineSha256 = Digest(after),
            previousCount = before.Length,
            currentCount = after.Length,
            changes = changes.Select(d => new { timeUtc = d.Event.EventTime.ToUniversalTime(), d.PreviousCount, d.CurrentCount }),
            limitation = "Unsigned local comparison. Digests refer to ASTAT serialization, not original file bytes. Changes do not establish cause."
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public static bool Verify(string json, IEnumerable<ImportedTimelineEvent> previous, IEnumerable<ImportedTimelineEvent> current)
    {
        if (json is null || Encoding.UTF8.GetByteCount(json) > 1_000_000) return false;
        try
        {
            using var doc = JsonDocument.Parse(json, new() { MaxDepth = 16 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("exportedAtUtc", out var time) || time.ValueKind != JsonValueKind.String ||
                !time.TryGetDateTimeOffset(out var stamp) || stamp == default || stamp.Offset != TimeSpan.Zero) return false;
            return JsonNode.DeepEquals(JsonNode.Parse(json), JsonNode.Parse(Create(previous, current, stamp)));
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException) { return false; }
    }
}
