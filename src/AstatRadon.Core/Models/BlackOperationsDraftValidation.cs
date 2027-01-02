using System.Globalization;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace AstatRadon.Core.Models;

/// <summary>Validates operation descriptions before they enter the audit and review workflow.</summary>
public static class BlackOperationsDraftValidation
{
    public static bool IsValid(string? title, string? objective, string? scope, string? basis, int priority) =>
        Valid(title, 3, 160, false) && Valid(objective, 10, 4000, true) &&
        Valid(scope, 10, 4000, true) && Valid(basis, 8, 2000, true) && priority is >= 1 and <= 3;

    public static bool IsValidReason([NotNullWhen(true)] string? reason) => Valid(reason, 8, 500, false);
    public static bool IsValidApprovalReason([NotNullWhen(true)] string? reason) => Valid(reason, 8, 1000, false);

    private static bool Valid(string? value, int minimum, int maximum, bool multiline)
    {
        if (value is null || value.Length < minimum || value.Length > maximum) return false;
        foreach (var rune in value.EnumerateRunes())
        {
            if (multiline && rune.Value is '\r' or '\n' or '\t') continue;
            var category = Rune.GetUnicodeCategory(rune);
            if (category is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator
                or UnicodeCategory.ParagraphSeparator or UnicodeCategory.Surrogate) return false;
        }
        // Reject unpaired UTF-16 surrogates, which rune enumeration otherwise replaces.
        try { _ = new UTF8Encoding(false, true).GetByteCount(value); }
        catch (EncoderFallbackException) { return false; }
        return true;
    }
}
