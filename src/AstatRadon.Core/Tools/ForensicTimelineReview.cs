namespace AstatRadon.Core.Tools;

public sealed record TimelineGap(DateTimeOffset FromUtc, DateTimeOffset ToUtc)
{
    public TimeSpan Duration => ToUtc - FromUtc;
}
public sealed record TimelineConflict(DateTimeOffset TimeUtc, string Summary, int Variants);
public sealed record TimelineReview(IReadOnlyList<TimelineGap> Gaps, IReadOnlyList<TimelineConflict> Conflicts,
    int DuplicateCount, int EventCount);

/// <summary>Reviews entered timestamps and source notes without inferring missing events.</summary>
public static class ForensicTimelineReview
{
    public static TimelineReview Analyze(IEnumerable<ImportedTimelineEvent> events, TimeSpan minimumGap)
    {
        ArgumentNullException.ThrowIfNull(events);
        if (minimumGap <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(minimumGap));
        var items = events.Take(ForensicTimelineImport.MaximumEvents + 1).ToArray();
        if (items.Length > ForensicTimelineImport.MaximumEvents || items.Any(e => e is null ||
            string.IsNullOrWhiteSpace(e.Summary) || e.Details is null))
            throw new ArgumentException("Некорректная временная шкала.", nameof(events));
        var times = items.Select(e => e.EventTime.ToUniversalTime()).Distinct().Order().ToArray();
        var gaps = times.Zip(times.Skip(1), (a, b) => new TimelineGap(a, b))
            .Where(g => g.Duration >= minimumGap).ToArray();
        var groups = items.GroupBy(e => (Time: e.EventTime.ToUniversalTime(), Summary: e.Summary.Trim()));
        var conflicts = groups.Select(g => new TimelineConflict(g.Key.Time, g.Key.Summary,
                g.Select(e => e.Details).Distinct(StringComparer.Ordinal).Count()))
            .Where(g => g.Variants > 1).OrderBy(g => g.TimeUtc).ThenBy(g => g.Summary, StringComparer.Ordinal).ToArray();
        int unique = items.Select(e => (e.EventTime.UtcTicks, e.Summary.Trim(), e.Details)).Distinct().Count();
        return new(gaps, conflicts, items.Length - unique, items.Length);
    }
}
