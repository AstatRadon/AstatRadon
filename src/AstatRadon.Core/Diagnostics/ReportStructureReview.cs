namespace AstatRadon.Core.Diagnostics;

public sealed record ReportSectionReview(string Title, bool Present, bool HasContent);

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
        string? active = null;
        bool fenced = false;
        foreach (var raw in content.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith("```", StringComparison.Ordinal) || line.StartsWith("~~~", StringComparison.Ordinal))
            { fenced = !fenced; continue; }
            if (!fenced && line.StartsWith("## ", StringComparison.Ordinal))
            {
                active = line[3..].Trim();
                sections.TryAdd(active, false);
            }
            else if (!fenced && line.StartsWith("# ", StringComparison.Ordinal)) active = null;
            else if (active is not null && line.Length > 0) sections[active] = true;
        }
        return titles.Select(t => new ReportSectionReview(t, sections.ContainsKey(t), sections.GetValueOrDefault(t))).ToArray();
    }
}
