using System.Text;

namespace AstatRadon.Core.Diagnostics;

public static class ReportMarkdown
{
    // Keep untrusted record fields on one Markdown line and prevent embedded markup.
    public static string Inline(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "—";
        var result = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            if (ch is '\r' or '\n' or '\t') { result.Append(' '); continue; }
            if (ch is '\u0085' or '\u2028' or '\u2029') { result.Append(' '); continue; }
            if (char.IsControl(ch) || char.GetUnicodeCategory(ch) == System.Globalization.UnicodeCategory.Format) continue;
            if ("\\`*_{}[]<>()#+-.!|~".Contains(ch)) result.Append('\\');
            result.Append(ch);
        }
        return result.ToString();
    }
}
