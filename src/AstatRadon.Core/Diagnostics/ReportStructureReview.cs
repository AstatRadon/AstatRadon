namespace AstatRadon.Core.Diagnostics;

public sealed record ReportSectionReview(string Title, bool Present, bool HasContent)
{
    public bool Repeated { get; init; }
}

public static class ReportStructureReview
{
    public sealed record FindingReferenceReview(int Lines, int WithoutReference, bool Limited);

    // Check citation syntax in the findings section. This does not establish evidence support.
    public static FindingReferenceReview InspectFindingReferences(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length > ReportPreflight.MaximumCharacters) throw new ArgumentException("Отчёт превышает лимит.");
        bool active = false;
        char fence = '\0';
        int fenceLength = 0, lines = 0, missing = 0;
        foreach (var raw in content.Replace("\r\n", "\n").Replace('\r', '\n')
            .Replace('\u0085', '\n').Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n'))
        {
            var line = raw.Trim();
            int marker = 0;
            if (line.Length > 0 && line[0] is '`' or '~')
                while (marker < line.Length && line[marker] == line[0]) marker++;
            if (marker >= 3)
            {
                if (fence == '\0') { fence = line[0]; fenceLength = marker; }
                else if (fence == line[0] && marker >= fenceLength && line[marker..].Trim().Length == 0) fence = '\0';
                continue;
            }
            if (fence != '\0') continue;
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                active = string.Equals(line[3..].Trim(), "Выводы аналитика", StringComparison.OrdinalIgnoreCase);
                continue;
            }
            if (line.StartsWith("#", StringComparison.Ordinal))
            {
                if (line.StartsWith("# ", StringComparison.Ordinal)) active = false;
                continue;
            }
            if (!active || line.Length == 0 || !line.Any(char.IsLetterOrDigit) ||
                line.StartsWith("Не заполнено.", StringComparison.OrdinalIgnoreCase)) continue;
            if (++lines > 2000) return new(lines - 1, missing, true);
            var refs = ReportCitationValidator.ExtractReferences(line);
            if (refs.Count == 0) missing++;
        }
        return new(lines, missing, false);
    }

    // Closing an operation requires the report's expected sections and cited findings.
    // These checks establish structure and citation presence only.
    public static bool HasFinalReportStructure(string content)
    {
        var sections = Inspect(content);
        if (sections.Any(section => !section.HasContent || section.Repeated)) return false;
        var findings = InspectFindingReferences(content);
        return findings.Lines > 0 && findings.WithoutReference == 0 && !findings.Limited;
    }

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
        foreach (var raw in content.Replace("\r\n", "\n").Replace('\r', '\n')
            .Replace('\u0085', '\n').Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n'))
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
