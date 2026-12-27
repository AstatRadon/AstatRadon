using System.Text;

namespace AstatRadon.Core.Tools;

public sealed record CredentialPolicyResult(
    bool MeetsLengthGuidance,
    bool HasObviousPattern,
    int CharacterCount,
    string Summary,
    IReadOnlyList<string> Recommendations);

public sealed record CredentialStoragePolicyResult(
    bool UsesSaltedPasswordHash,
    bool RateLimitsAuthentication,
    bool BlocksWeakPasswords,
    bool SupportsPasswordManagers,
    bool ReviewsHashingCost,
    bool SupportsMfa,
    bool MeetsCoreGuidance,
    IReadOnlyList<string> UnverifiedControls);

/// <summary>
/// Performs a deliberately limited, offline check of a user-supplied password.
/// It does not estimate entropy, check breach corpora, or retain the input.
/// </summary>
public static class CredentialPolicyAssessment
{
    private const int RecommendedMinimumCharacters = 15;

    private static readonly HashSet<string> CommonPasswords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "password123", "qwerty", "qwerty123", "123456", "123456789", "letmein", "admin", "welcome", "пароль", "пароль123", "qwertyuiop"
    };

    /// <summary>Observed character diversity in bits. This is not a password guessing entropy estimate.</summary>
    public static double ObservedCharacterDiversity(string? value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        var counts = value.EnumerateRunes().GroupBy(r => r.Value).Select(g => g.Count()).ToArray();
        var total = counts.Sum();
        return counts.Sum(count => -count * Math.Log2((double)count / total));
    }

    public static CredentialPolicyResult Assess(string? password)
    {
        password ??= string.Empty;
        var characterCount = password.EnumerateRunes().Count();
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

    public static CredentialStoragePolicyResult AssessStoragePolicy(
        bool usesSaltedPasswordHash,
        bool rateLimitsAuthentication,
        bool blocksWeakPasswords,
        bool supportsPasswordManagers,
        bool reviewsHashingCost,
        bool supportsMfa)
    {
        var unverified = new List<string>();
        if (!usesSaltedPasswordHash) unverified.Add("Хранение паролей с солью и подходящей схемой хеширования");
        if (!rateLimitsAuthentication) unverified.Add("Ограничение повторных неудачных попыток входа");
        if (!blocksWeakPasswords) unverified.Add("Блок-лист распространённых, ожидаемых или скомпрометированных паролей");
        if (!supportsPasswordManagers) unverified.Add("Совместимость с менеджерами паролей и вставкой");
        if (!reviewsHashingCost) unverified.Add("Периодический пересмотр вычислительной стоимости хеширования");
        if (!supportsMfa) unverified.Add("Поддержка MFA");
        return new CredentialStoragePolicyResult(usesSaltedPasswordHash, rateLimitsAuthentication, blocksWeakPasswords, supportsPasswordManagers, reviewsHashingCost, supportsMfa, unverified.Count == 0, unverified);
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
