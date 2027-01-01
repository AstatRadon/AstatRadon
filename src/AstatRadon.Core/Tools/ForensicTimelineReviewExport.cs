using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class ForensicTimelineReviewExport
{
    public static bool Verify(string json, IEnumerable<ImportedTimelineEvent> events, TimeSpan minimumGap)
    {
        if (json is null || Encoding.UTF8.GetByteCount(json) > 4_000_000) return false;
        try
        {
            using var doc = JsonDocument.Parse(json, new() { MaxDepth = 16 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("exportedAtUtc", out var time) || time.ValueKind != JsonValueKind.String ||
                !time.TryGetDateTimeOffset(out var stamp) || stamp == default || stamp.Offset != TimeSpan.Zero)
                return false;
            var expected = System.Text.Json.Nodes.JsonNode.Parse(Create(events, minimumGap, stamp));
            return System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(json), expected);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }
    /// <summary>Exports aggregate review findings bound to a serialized timeline, without note contents.</summary>
    public static string Create(IEnumerable<ImportedTimelineEvent> events, TimeSpan minimumGap, DateTimeOffset exportedAt)
    {
        ArgumentNullException.ThrowIfNull(events);
        var items = events.Take(ForensicTimelineImport.MaximumEvents + 1).ToArray();
        var review = ForensicTimelineReview.Analyze(items, minimumGap);
        var timeline = ForensicTimelineImport.Export(items, DateTimeOffset.UnixEpoch);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(timeline)));
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-timeline-review-v1",
            exportedAtUtc = exportedAt.ToUniversalTime(),
            serializedTimelineSha256 = hash,
            minimumGapSeconds = minimumGap.TotalSeconds,
            review.EventCount,
            review.DuplicateCount,
            conflicts = review.Conflicts.Select(c => new { timeUtc = c.TimeUtc, c.Variants }),
            gaps = review.Gaps.Select(g => new { fromUtc = g.FromUtc, toUtc = g.ToUtc }),
            limitation = "Unsigned local review. Gaps do not establish absence of activity. Source notes require independent verification."
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
