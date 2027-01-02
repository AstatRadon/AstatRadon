namespace AstatRadon.Core.Diagnostics;

public sealed record ReportPreflightResult(int Characters, int MalformedReferences, bool HasNull,
    bool Empty, bool TooLong, bool TooManyReferences, bool HasUnsafeControls)
{
    public bool CanSave => !Empty && !TooLong && !HasNull && !HasUnsafeControls && !TooManyReferences && MalformedReferences == 0;
}

public static class ReportPreflight
{
    public const int MaximumCharacters = 250000;

    // Return line numbers only, without exposing potentially sensitive report text.
    public static IReadOnlyList<int> UnsafeLineNumbers(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length > MaximumCharacters) throw new ArgumentException("Отчёт превышает лимит.", nameof(content));
        var lines = content.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u0085', '\n')
            .Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n');
        return lines.Select((line, index) => (line, index)).Where(x => HasUnsafeText(x.line))
            .Select(x => x.index + 1).ToArray();
    }

    // Return locations without exposing the citation or report text.
    public static IReadOnlyList<int> MalformedReferenceLines(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length > MaximumCharacters) throw new ArgumentException("Отчёт превышает лимит.", nameof(content));
        var lines = content.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u0085', '\n')
            .Replace('\u2028', '\n').Replace('\u2029', '\n').Split('\n');
        var result = new List<int>();
        for (int i = 0; i < lines.Length; i++)
            if (lines[i].Contains('[') && ReportCitationValidator.FindMalformedReportReferences(lines[i]).Count > 0)
                result.Add(i + 1);
        return result;
    }

    // Validate the original text before trimming whitespace.
    public static string? NormalizeReason(string? reason) => reason is null || HasUnsafeText(reason) ||
        reason.Contains('\r') || reason.Contains('\n') || reason.Contains('\t') ||
        reason.Contains('\u0085') || reason.Contains('\u2028') || reason.Contains('\u2029') ? null : reason.Trim();

    public static bool IsValidReason([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] string? reason, int maximumLength = 500)
    {
        if (string.IsNullOrWhiteSpace(reason) || HasUnsafeText(reason) ||
            reason.Contains('\r') || reason.Contains('\n') || reason.Contains('\t') ||
            reason.Contains('\u0085') || reason.Contains('\u2028') || reason.Contains('\u2029')) return false;
        var trimmed = reason.Trim();
        return trimmed.Length >= 8 && trimmed.Length <= maximumLength && !HasUnsafeText(trimmed) &&
            !trimmed.Contains('\r') && !trimmed.Contains('\n') && !trimmed.Contains('\t') &&
            !trimmed.Contains('\u2028') && !trimmed.Contains('\u2029');
    }

    public static bool HasUnsafeText(string content)
    {
        for (int i = 0; i < content.Length; i++)
        {
            char ch = content[i];
            if (char.IsHighSurrogate(ch))
            {
                if (i + 1 >= content.Length || !char.IsLowSurrogate(content[i + 1])) return true;
                var rune = new System.Text.Rune(ch, content[++i]);
                if (System.Text.Rune.GetUnicodeCategory(rune) == System.Globalization.UnicodeCategory.Format) return true;
                continue;
            }
            if (char.IsLowSurrogate(ch) || (char.IsControl(ch) && ch is not ('\r' or '\n' or '\t')) ||
                System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) == System.Globalization.UnicodeCategory.Format) return true;
        }
        return false;
    }

    public static ReportPreflightResult Inspect(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        bool tooLong = content.Length > MaximumCharacters;
        // Avoid scanning or parsing an oversized input. Other flags are not evaluated.
        if (tooLong) return new(content.Length, 0, false, false, true, false, false);
        int malformed = tooLong ? 0 : ReportCitationValidator.FindMalformedReportReferences(content).Count;
        bool tooMany = false;
        if (!tooLong && malformed == 0)
        {
            try { ReportCitationValidator.ExtractReferences(content); }
            catch (ArgumentException) { tooMany = true; }
        }
        return new(content.Length, malformed, content.Contains('\0'), string.IsNullOrWhiteSpace(content), tooLong, tooMany, HasUnsafeText(content));
    }
}
