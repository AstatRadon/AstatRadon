using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class ForensicTimelineReviewExport
{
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
