namespace AstatRadon.Core.Diagnostics;

public sealed record ReportSectionReview(string Title, bool Present, bool HasContent)
{
    public bool Repeated { get; init; }
}

public static class ReportStructureReview
{
    // Advisory checks for the headings produced by the Desktop report editor.
    public static IReadOnlyList<ReportSectionReview> Inspect(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length > ReportPreflight.MaximumCharacters) throw new ArgumentException("Отчёт превышает лимит.");
        string[] titles = ["Краткое резюме", "Выводы аналитика", "Методика и ограничения",
            "Цель и разрешённая область", "Материалы и источники", "Сводная временная линия"];
        var sections = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        var repeated = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? active = null;
        char fence = '\0';
        int fenceLength = 0;
        foreach (var raw in content.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            var line = raw.Trim();
            int markerLength = 0;
            if (line.Length > 0 && line[0] is '`' or '~')
                while (markerLength < line.Length && line[markerLength] == line[0]) markerLength++;
            if (markerLength >= 3)
            {
                if (fence == '\0') { fence = line[0]; fenceLength = markerLength; }
                else if (fence == line[0] && markerLength >= fenceLength && line[markerLength..].Trim().Length == 0)
                    fence = '\0';
                continue;
            }
            if (fence != '\0') continue;
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                active = line[3..].Trim();
                if (!sections.TryAdd(active, false)) repeated.Add(active);
            }
            else if (line.StartsWith("# ", StringComparison.Ordinal)) active = null;
            else if (line.StartsWith("#", StringComparison.Ordinal)) continue;
            else if (active is not null && line.Length > 0 &&
                !line.StartsWith("Не заполнено.", StringComparison.OrdinalIgnoreCase) &&
                !line.StartsWith("Не заполнены.", StringComparison.OrdinalIgnoreCase) &&
                !line.StartsWith("Методика и ограничения не указаны.", StringComparison.OrdinalIgnoreCase)) sections[active] = true;
        }
        return titles.Select(t => new ReportSectionReview(t, sections.ContainsKey(t),
            sections.GetValueOrDefault(t)) { Repeated = repeated.Contains(t) }).ToArray();
    }
}
