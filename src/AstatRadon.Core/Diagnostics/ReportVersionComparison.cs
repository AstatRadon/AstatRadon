namespace AstatRadon.Core.Diagnostics;

public sealed record ReportVersionDifference(int FirstChangedLine, IReadOnlyList<string> Removed, IReadOnlyList<string> Added);

public static class ReportVersionComparison
{
    public sealed record Change(int BeforeLine, int AfterLine, IReadOnlyList<string> Removed, IReadOnlyList<string> Added);
    public sealed record Comparison(bool UsedSingleRangeFallback, IReadOnlyList<Change> Changes);

    // Line comparison normalizes separators. Preserve visibility of byte-level changes.
    public static bool OnlyLineEndingsChanged(string before, string after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        if (before.Length > 250000 || after.Length > 250000)
            throw new ArgumentException("Отчёт превышает допустимый размер.");
        static string Normalize(string value) => value.Replace("\r\n", "\n").Replace('\r', '\n')
            .Replace('\u0085', '\n').Replace('\u2028', '\n').Replace('\u2029', '\n');
        return !string.Equals(before, after, StringComparison.Ordinal) &&
            string.Equals(Normalize(before), Normalize(after), StringComparison.Ordinal);
    }
    // Bound the LCS table to one million cells. Large reports use the linear range comparison.
    public static Comparison CompareChanges(string before, string after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        if (before.Length > 250000 || after.Length > 250000)
            throw new ArgumentException("Отчёт превышает допустимый размер.");
        static string[] Lines(string s) => s.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u0085', '\n').Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n');
        var a = Lines(before);
        var b = Lines(after);
        if ((long)(a.Length + 1) * (b.Length + 1) > 1000000)
        {
            var range = Compare(before, after);
            return new(true, range.Removed.Count + range.Added.Count == 0 ? [] :
                [new(range.FirstChangedLine, range.FirstChangedLine, range.Removed, range.Added)]);
        }
        var lengths = new int[a.Length + 1, b.Length + 1];
        for (int x = a.Length - 1; x >= 0; x--)
            for (int y = b.Length - 1; y >= 0; y--)
                lengths[x, y] = a[x] == b[y] ? 1 + lengths[x + 1, y + 1] :
                    Math.Max(lengths[x + 1, y], lengths[x, y + 1]);
        var changes = new List<Change>();
        int i = 0, j = 0;
        while (i < a.Length || j < b.Length)
        {
            if (i < a.Length && j < b.Length && a[i] == b[j]) { i++; j++; continue; }
            int startI = i, startJ = j;
            var removed = new List<string>();
            var added = new List<string>();
            while (i < a.Length || j < b.Length)
            {
                if (i < a.Length && j < b.Length && a[i] == b[j]) break;
                if (i < a.Length && (j == b.Length || lengths[i + 1, j] >= lengths[i, j + 1]))
                    removed.Add(a[i++]);
                else added.Add(b[j++]);
            }
            changes.Add(new(startI + 1, startJ + 1, removed, added));
        }
        return new(false, changes);
    }

    // A single changed range keeps comparison bounded even for large reports.
    public static ReportVersionDifference Compare(string before, string after)
    {
        if (before.Length > 250000 || after.Length > 250000)
            throw new ArgumentException("Отчёт превышает допустимый размер.");
        static string[] Lines(string text) => text.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u0085', '\n').Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n');
        var a = Lines(before);
        var b = Lines(after);
        int start = 0;
        while (start < a.Length && start < b.Length && a[start] == b[start]) start++;
        int endA = a.Length, endB = b.Length;
        while (endA > start && endB > start && a[endA - 1] == b[endB - 1]) { endA--; endB--; }
        return new(start + 1, a[start..endA], b[start..endB]);
    }
}
