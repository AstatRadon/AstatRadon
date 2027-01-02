using System.Text.RegularExpressions;

namespace AstatRadon.Core.Diagnostics;

public sealed record ReportCitationCheck(IReadOnlyList<string> Unknown, IReadOnlyList<string> Malformed);

public static class ReportCitationValidator
{
    public const int MaximumReferences = 2000;

    private static readonly Regex Citation = new(@"\[(MATERIAL|TASK|ENTITY|LINK|ASSET|APPROVAL|EVENT|MESSAGE)\b([^\[\]\r\n]*)\]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    private static readonly Regex CitationStart = new(@"\[(MATERIAL|TASK|ENTITY|LINK|ASSET|APPROVAL|EVENT|MESSAGE)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    // Markdown-escaped brackets are literal labels, not citations.
    private static bool IsEscaped(string text, int position)
    {
        int slashes = 0;
        while (position > 0 && text[--position] == '\\') slashes++;
        return (slashes & 1) != 0;
    }

    // Normalize IDs before matching so equivalent numeric and GUID spellings agree.
    private static string? Reference(string kind, string id)
    {
        if (kind is "EVENT" or "MESSAGE")
            return long.TryParse(id, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number) && number > 0
                ? kind + "|" + number.ToString(System.Globalization.CultureInfo.InvariantCulture) : null;
        return Guid.TryParseExact(id, "D", out var guid) && guid != Guid.Empty ? kind + "|" + guid.ToString("D") : null;
    }
    // Flag nonempty finding lines without a well-formed reference to this export.
    // A reference is a navigation aid and does not establish evidentiary support.
    public static IReadOnlyList<int> FindUnreferencedFindingLines(string findings, IEnumerable<string> knownReferences)
    {
        ArgumentNullException.ThrowIfNull(findings);
        ArgumentNullException.ThrowIfNull(knownReferences);
        if (findings.Length > 8000) throw new ArgumentException("Раздел отчёта превышает лимит.", nameof(findings));
        var known = new HashSet<string>(knownReferences, StringComparer.OrdinalIgnoreCase);
        var lines = findings.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u0085', '\n').Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n');
        var missing = new List<int>();
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.Length == 0 || !line.Any(char.IsLetterOrDigit)) continue;
            bool found = false;
            foreach (Match match in Citation.Matches(line))
            {
                if (IsEscaped(line, match.Index)) continue;
                var kind = match.Groups[1].Value.ToUpperInvariant();
                var raw = match.Groups[2].Value;
                var id = raw.Trim();
                if (raw.Length == 0 || !char.IsWhiteSpace(raw[0])) continue;
                bool valid = kind is "EVENT" or "MESSAGE"
                    ? long.TryParse(id, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n) && n > 0
                    : Guid.TryParseExact(id, "D", out var guid) && guid != Guid.Empty;
                if (valid && Reference(kind, id) is { } reference && known.Contains(reference)) { found = true; break; }
            }
            if (!found) missing.Add(i + 1);
        }
        return missing;
    }

    // A citation alone does not describe a finding.
    public static bool HasFindingText(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Length > 250000) throw new ArgumentException("Строка превышает лимит.", nameof(line));
        var prose = Citation.Replace(line, match => IsEscaped(line, match.Index) ? match.Value : " ");
        return prose.Any(char.IsLetter);
    }

    public static IReadOnlyList<string> ExtractReferences(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length > 250000) throw new ArgumentException("Отчёт превышает лимит.", nameof(content));
        var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in Citation.Matches(content))
        {
            if (IsEscaped(content, match.Index)) continue;
            var kind = match.Groups[1].Value.ToUpperInvariant();
            var raw = match.Groups[2].Value;
            if (raw.Length == 0 || !char.IsWhiteSpace(raw[0])) continue;
            var id = raw.Trim();
            bool valid = kind is "EVENT" or "MESSAGE"
                ? long.TryParse(id, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number) && number > 0
                : Guid.TryParseExact(id, "D", out var guid) && guid != Guid.Empty;
            if (valid && Reference(kind, id) is { } reference) references.Add(reference);
            if (references.Count > MaximumReferences) throw new ArgumentException("Слишком много ссылок в отчёте.", nameof(content));
        }
        return references.Order(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public static IReadOnlyList<string> FindMaterialReviewWarnings(string findings, IEnumerable<System.Text.Json.JsonElement> materials)
    {
        if (findings.Length > 16002) throw new ArgumentException("Разделы отчёта превышают лимит.", nameof(findings));
        return FindMaterialReviewWarnings([findings], materials);
    }

    public static IReadOnlyList<string> FindMaterialReviewWarnings(IEnumerable<string> sections, IEnumerable<System.Text.Json.JsonElement> materials)
    {
        ArgumentNullException.ThrowIfNull(sections);
        ArgumentNullException.ThrowIfNull(materials);
        var cited = sections.SelectMany(ExtractReferences).Where(r => r.StartsWith("MATERIAL|", StringComparison.Ordinal))
            .Select(r => r[9..]).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var statuses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in materials)
        {
            if (item.ValueKind != System.Text.Json.JsonValueKind.Object || !item.TryGetProperty("id", out var id) ||
                id.ValueKind != System.Text.Json.JsonValueKind.String || !id.TryGetGuid(out var guid)) continue;
            var status = item.TryGetProperty("reviewStatus", out var value) && value.ValueKind == System.Text.Json.JsonValueKind.String
                ? value.GetString() : null;
            var key = guid.ToString("D");
            var normalized = status is "accepted" or "pending" or "rejected" ? status : "unknown";
            if (!statuses.TryAdd(key, normalized) && statuses[key] != normalized) statuses[key] = "unknown";
        }
        return cited.Select(id => (Id: id, Status: statuses.GetValueOrDefault(id, "unknown")))
            .Where(item => item.Status != "accepted").OrderBy(item => item.Id, StringComparer.OrdinalIgnoreCase)
            .Select(item => $"{item.Id} · {item.Status}").ToArray();
    }

    public sealed record MaterialReviewCoverage(int Accepted, int Pending, int Rejected, int Unknown);

    public static MaterialReviewCoverage GetCitedMaterialReviews(string findings, IEnumerable<System.Text.Json.JsonElement> materials)
    {
        ArgumentNullException.ThrowIfNull(findings);
        return GetCitedMaterialReviews([findings], materials);
    }

    public static MaterialReviewCoverage GetCitedMaterialReviews(IEnumerable<string> sections, IEnumerable<System.Text.Json.JsonElement> materials)
    {
        ArgumentNullException.ThrowIfNull(sections);
        ArgumentNullException.ThrowIfNull(materials);
        var cited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var allReferences = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var section in sections)
        {
            ArgumentNullException.ThrowIfNull(section);
            var references = ExtractReferences(section);
            allReferences.UnionWith(references);
            if (allReferences.Count > MaximumReferences) throw new ArgumentException("Слишком много ссылок в отчёте.", nameof(sections));
            cited.UnionWith(references.Where(r => r.StartsWith("MATERIAL|", StringComparison.Ordinal)).Select(r => r[9..]));
        }
        var statuses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var material in materials)
        {
            if (material.ValueKind != System.Text.Json.JsonValueKind.Object ||
                !material.TryGetProperty("id", out var id) || id.ValueKind != System.Text.Json.JsonValueKind.String ||
                !id.TryGetGuid(out var guid) || !cited.Contains(guid.ToString("D"))) continue;
            var status = material.TryGetProperty("reviewStatus", out var value) && value.ValueKind == System.Text.Json.JsonValueKind.String
                ? value.GetString() : null;
            var normalized = status is "accepted" or "pending" or "rejected" ? status : "unknown";
            var key = guid.ToString("D");
            if (!statuses.TryAdd(key, normalized) && statuses[key] != normalized) statuses[key] = "unknown";
        }
        int accepted = 0, pending = 0, rejected = 0, unknown = 0;
        foreach (var id in cited)
        {
            switch (statuses.GetValueOrDefault(id, "unknown"))
            {
                case "accepted": accepted++; break;
                case "pending": pending++; break;
                case "rejected": rejected++; break;
                default: unknown++; break;
            }
        }
        return new(accepted, pending, rejected, unknown);
    }

    public sealed record CitationCoverage(int KnownCount, int ReferencedCount, IReadOnlyList<string> Unreferenced);

    public sealed record FindingReferences(int Line, IReadOnlyList<string> Known, IReadOnlyList<string> Unknown);

    public static IReadOnlyList<FindingReferences> MapFindingReferences(string findings, IEnumerable<string> knownReferences)
    {
        ArgumentNullException.ThrowIfNull(findings);
        ArgumentNullException.ThrowIfNull(knownReferences);
        if (findings.Length > 8000) throw new ArgumentException("Раздел отчёта превышает лимит.", nameof(findings));
        var known = new HashSet<string>(knownReferences, StringComparer.OrdinalIgnoreCase);
        var lines = findings.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u0085', '\n').Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n');
        var result = new List<FindingReferences>();
        for (int i = 0; i < lines.Length; i++)
        {
            if (!lines[i].Any(char.IsLetterOrDigit)) continue;
            var references = ExtractReferences(lines[i]);
            result.Add(new(i + 1, references.Where(known.Contains).ToArray(),
                references.Where(r => !known.Contains(r)).ToArray()));
        }
        return result;
    }

    public static CitationCoverage GetSectionCoverage(IEnumerable<string> sections, IEnumerable<string> knownReferences)
    {
        ArgumentNullException.ThrowIfNull(sections);
        ArgumentNullException.ThrowIfNull(knownReferences);
        var known = new HashSet<string>(knownReferences, StringComparer.OrdinalIgnoreCase);
        var cited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var section in sections)
        {
            ArgumentNullException.ThrowIfNull(section);
            if (section.Length > 8000) throw new ArgumentException("Раздел отчёта превышает лимит.", nameof(sections));
            cited.UnionWith(ExtractReferences(section).Where(known.Contains));
        }
        return new(known.Count, cited.Count, known.Except(cited, StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToArray());
    }

    // Coverage describes references in the supplied findings only, not the truth of conclusions.
    public static CitationCoverage GetFindingCoverage(string findings, IEnumerable<string> knownReferences)
    {
        ArgumentNullException.ThrowIfNull(findings);
        ArgumentNullException.ThrowIfNull(knownReferences);
        if (findings.Length > 8000) throw new ArgumentException("Раздел отчёта превышает лимит.", nameof(findings));
        var known = new HashSet<string>(knownReferences, StringComparer.OrdinalIgnoreCase);
        var cited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in Citation.Matches(findings))
        {
            if (IsEscaped(findings, match.Index)) continue;
            var kind = match.Groups[1].Value.ToUpperInvariant();
            var raw = match.Groups[2].Value;
            if (raw.Length == 0 || !char.IsWhiteSpace(raw[0])) continue;
            var id = raw.Trim();
            bool valid = kind is "EVENT" or "MESSAGE"
                ? long.TryParse(id, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n) && n > 0
                : Guid.TryParseExact(id, "D", out var guid) && guid != Guid.Empty;
            var reference = Reference(kind, id) ?? "";
            if (valid && known.Contains(reference)) cited.Add(reference);
        }
        return new(known.Count, cited.Count, known.Except(cited, StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToArray());
    }

    public static IReadOnlyList<string> FindMalformedReportReferences(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length > 250000) throw new ArgumentException("Отчёт превышает лимит.", nameof(content));
        return ValidateCore([content], [], 250000).Malformed;
    }

    public static ReportCitationCheck Validate(IEnumerable<string> sections, IEnumerable<string> knownReferences)
        => ValidateCore(sections, knownReferences, 8000);

    private static ReportCitationCheck ValidateCore(IEnumerable<string> sections, IEnumerable<string> knownReferences, int sectionLimit)
    {
        ArgumentNullException.ThrowIfNull(sections);
        ArgumentNullException.ThrowIfNull(knownReferences);
        var known = new HashSet<string>(knownReferences, StringComparer.OrdinalIgnoreCase);
        var unknown = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var malformed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var section in sections)
        {
            if (section.Length > sectionLimit) throw new ArgumentException("Раздел отчёта превышает лимит.", nameof(sections));
            // Report incomplete citations as well as closed citations with invalid IDs.
            foreach (Match start in CitationStart.Matches(section))
            {
                if (IsEscaped(section, start.Index)) continue;
                var end = start.Index + start.Length;
                while (end < section.Length && section[end] != ']' && section[end] != '[' &&
                       section[end] != '\r' && section[end] != '\n') end++;
                if (end == section.Length || section[end] != ']')
                    malformed.Add(section.Substring(start.Index, Math.Min(end - start.Index, 100)));
            }
            foreach (Match match in Citation.Matches(section))
            {
                if (IsEscaped(section, match.Index)) continue;
                var kind = match.Groups[1].Value.ToUpperInvariant();
                var raw = match.Groups[2].Value;
                var id = raw.Trim();
                bool valid = raw.Length > 0 && char.IsWhiteSpace(raw[0]) &&
                    (kind is "EVENT" or "MESSAGE" ? long.TryParse(id, System.Globalization.NumberStyles.None,
                        System.Globalization.CultureInfo.InvariantCulture, out var number) && number > 0
                        : Guid.TryParseExact(id, "D", out var guid) && guid != Guid.Empty);
                if (!valid) { malformed.Add(match.Value); continue; }
                var reference = Reference(kind, id) ?? "";
                if (!known.Contains(reference)) unknown.Add(reference);
            }
        }
        return new(unknown.Order(StringComparer.OrdinalIgnoreCase).ToArray(), malformed.Order(StringComparer.OrdinalIgnoreCase).ToArray());
    }
}
