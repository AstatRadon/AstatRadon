namespace AstatRadon.Core.Tools;

public sealed record TimelineDifference(ImportedTimelineEvent Event, int PreviousCount, int CurrentCount);

public static class ForensicTimelineComparison
{
    // Compare recorded events as multisets. A changed description is reported as
    // removal and addition, since timestamps and titles are not unique IDs.
    public static IReadOnlyList<TimelineDifference> Compare(IEnumerable<ImportedTimelineEvent> previous,
        IEnumerable<ImportedTimelineEvent> current)
    {
        static Dictionary<(long Time, string Summary, string Details), (ImportedTimelineEvent Event, int Count)> Index(
            IEnumerable<ImportedTimelineEvent> events)
        {
            ArgumentNullException.ThrowIfNull(events);
            var items = events.Take(ForensicTimelineImport.MaximumEvents + 1).ToArray();
            if (items.Length > ForensicTimelineImport.MaximumEvents ||
                items.Any(e => e is null || string.IsNullOrWhiteSpace(e.Summary) || e.Details is null))
                throw new ArgumentException("Некорректная временная шкала.", nameof(events));
            return items.GroupBy(e => (e.EventTime.UtcTicks, e.Summary.Trim(), e.Details))
                .ToDictionary(g => g.Key, g => (g.First(), g.Count()));
        }
        var before = Index(previous);
        var after = Index(current);
        return before.Keys.Union(after.Keys).OrderBy(k => k.Time).ThenBy(k => k.Summary, StringComparer.Ordinal)
            .ThenBy(k => k.Details, StringComparer.Ordinal)
            .Select(k => new TimelineDifference(
                after.TryGetValue(k, out var a) ? a.Event : before[k].Event,
                before.TryGetValue(k, out var b) ? b.Count : 0,
                after.TryGetValue(k, out var c) ? c.Count : 0))
            .Where(d => d.PreviousCount != d.CurrentCount).ToArray();
    }
}
