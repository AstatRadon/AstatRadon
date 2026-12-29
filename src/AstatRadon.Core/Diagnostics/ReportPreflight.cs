namespace AstatRadon.Core.Diagnostics;

public sealed record ReportPreflightResult(int Characters, int MalformedReferences, bool HasNull,
    bool Empty, bool TooLong, bool TooManyReferences, bool HasUnsafeControls)
{
    public bool CanSave => !Empty && !TooLong && !HasNull && !HasUnsafeControls && !TooManyReferences && MalformedReferences == 0;
}

public static class ReportPreflight
{
    public const int MaximumCharacters = 250000;

    public static ReportPreflightResult Inspect(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        bool tooLong = content.Length > MaximumCharacters;
        int malformed = tooLong ? 0 : ReportCitationValidator.FindMalformedReportReferences(content).Count;
        bool tooMany = false;
        if (!tooLong && malformed == 0)
        {
            try { ReportCitationValidator.ExtractReferences(content); }
            catch (ArgumentException) { tooMany = true; }
        }
        return new(content.Length, malformed, content.Contains('\0'), string.IsNullOrWhiteSpace(content), tooLong, tooMany, content.Any(ch => (char.IsControl(ch) && ch is not ('\r' or '\n' or '\t')) || System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) == System.Globalization.UnicodeCategory.Format));
    }
}
