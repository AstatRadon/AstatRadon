namespace AstatRadon.Core.Diagnostics;

public sealed record ReportVersionDifference(int FirstChangedLine, IReadOnlyList<string> Removed, IReadOnlyList<string> Added);

public static class ReportVersionComparison
{
    // A single changed range keeps comparison bounded even for large reports.
    public static ReportVersionDifference Compare(string before, string after)
    {
        if (before.Length > 250000 || after.Length > 250000)
            throw new ArgumentException("Отчёт превышает допустимый размер.");
        static string[] Lines(string text) => text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var a = Lines(before);
        var b = Lines(after);
        int start = 0;
        while (start < a.Length && start < b.Length && a[start] == b[start]) start++;
        int endA = a.Length, endB = b.Length;
        while (endA > start && endB > start && a[endA - 1] == b[endB - 1]) { endA--; endB--; }
        return new(start + 1, a[start..endA], b[start..endB]);
    }
}
