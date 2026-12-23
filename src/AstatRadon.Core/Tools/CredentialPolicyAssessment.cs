using System.Globalization;

namespace AstatRadon.Core.Tools;

public sealed record CredentialPolicyResult(
    bool MeetsLengthGuidance,
    bool HasObviousPattern,
    int CharacterCount,
    string Summary,
    IReadOnlyList<string> Recommendations);

/// <summary>
/// Performs a deliberately limited, offline check of a user-supplied password.
/// It does not estimate entropy, check breach corpora, or retain the input.
/// </summary>
public static class CredentialPolicyAssessment
{
    private const int RecommendedMinimumCharacters = 14;

    private static readonly HashSet<string> CommonPasswords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "password123", "qwerty", "qwerty123", "123456", "123456789", "letmein", "admin", "welcome", "пароль", "пароль123", "qwertyuiop"
    };

    public static CredentialPolicyResult Assess(string? password)
    {
        password ??= string.Empty;
        var characterCount = new StringInfo(password).LengthInTextElements;
        var meetsLengthGuidance = characterCount >= RecommendedMinimumCharacters;
        var hasObviousPattern = IsCommonPassword(password) || HasRepeatedRun(password) || HasSimpleSequence(password);
        var recommendations = new List<string>();
        if (!meetsLengthGuidance)
            recommendations.Add("Используйте уникальную парольную фразу длиной не менее 14 символов.");
        if (hasObviousPattern)
            recommendations.Add("Замените распространённый пароль, повтор или простой последовательный шаблон.");
        recommendations.Add("Не используйте этот пароль повторно; храните уникальные пароли в менеджере паролей.");
        recommendations.Add("Включите MFA или используйте passkey, если сервис поддерживает их.");

        var summary = hasObviousPattern
            ? "Найдены очевидные слабые шаблоны."
            : meetsLengthGuidance
                ? "Базовые локальные рекомендации по длине и шаблонам выполнены."
                : "Длина ниже локальной рекомендации.";

        return new CredentialPolicyResult(meetsLengthGuidance, hasObviousPattern, characterCount, summary, recommendations);
    }

    private static bool IsCommonPassword(string value) => CommonPasswords.Contains(value.Trim());

    private static bool HasRepeatedRun(string value)
    {
        if (value.Length < 4) return false;
        var run = 1;
        for (var index = 1; index < value.Length; index++)
        {
            run = value[index] == value[index - 1] ? run + 1 : 1;
            if (run >= 4) return true;
        }
        return false;
    }

    private static bool HasSimpleSequence(string value)
    {
        if (value.Length < 4) return false;
        var ascending = 1;
        var descending = 1;
        for (var index = 1; index < value.Length; index++)
        {
            var delta = value[index] - value[index - 1];
            ascending = delta == 1 ? ascending + 1 : 1;
            descending = delta == -1 ? descending + 1 : 1;
            if (ascending >= 4 || descending >= 4) return true;
        }
        return false;
    }
}
