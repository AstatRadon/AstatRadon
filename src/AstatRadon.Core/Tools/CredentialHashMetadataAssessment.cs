using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record CredentialHashMetadataResult(int EntryCount, IReadOnlyList<string> Findings)
{
    public bool HasFindings => Findings.Count > 0;
}

/// <summary>
/// Reviews only synthetic or owner-provided password-storage metadata. It rejects
/// password/hash/digest fields and never returns salt or identifier values.
/// </summary>
public static class CredentialHashMetadataAssessment
{
    private const int MaximumInputBytes = 64 * 1024;
    private const int MaximumEntries = 500;
    private const int MinimumSaltBytes = 4;

    private static readonly HashSet<string> KnownSchemes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Argon2id", "bcrypt", "PBKDF2-SHA256", "scrypt", "plaintext", "unsalted-SHA256"
    };

    /// <summary>Compares validated metadata sets without returning salts or identifiers.</summary>
    public static int CountSharedSalts(string first, string second)
    {
        _ = Analyze(first);
        _ = Analyze(second);
        static HashSet<string> ReadSalts(string json)
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.EnumerateArray()
                .Select(entry => entry.GetProperty("saltHex").GetString() ?? string.Empty)
                .Where(salt => salt.Length > 0)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
        var salts = ReadSalts(first);
        salts.IntersectWith(ReadSalts(second));
        return salts.Count;
    }

    public static CredentialHashMetadataResult Analyze(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) throw new FormatException("Добавьте JSON с учебными метаданными.");
        if (Encoding.UTF8.GetByteCount(json) > MaximumInputBytes) throw new FormatException("Метаданные превышают локальный лимит 64 КиБ.");

        JsonDocument document;
        try { document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 4 }); }
        catch (JsonException) { throw new FormatException("Не удалось прочитать учебный JSON. Содержимое не выводится в сообщение."); }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Array) throw new FormatException("Ожидается JSON-массив записей.");
            if (document.RootElement.GetArrayLength() > MaximumEntries) throw new FormatException("Допускается не более 500 учебных записей.");

            var findings = new List<string>();
            var recordCount = 0;
            var identifiers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var salts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var schemes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var entry in document.RootElement.EnumerateArray())
            {
                if (entry.ValueKind != JsonValueKind.Object) throw new FormatException("Каждая запись должна быть JSON-объектом.");
                var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
                foreach (var property in entry.EnumerateObject())
                {
                    if (property.Name is not ("id" or "scheme" or "saltHex" or "workFactor"))
                        throw new FormatException("Разрешены только поля id, scheme, saltHex и workFactor; секреты и hash-значения запрещены.");
                    if (!fields.TryAdd(property.Name, property.Value)) throw new FormatException("Повторяющееся поле в учебной записи.");
                }

                if (!fields.TryGetValue("id", out var idElement) || idElement.ValueKind != JsonValueKind.String)
                    throw new FormatException("В каждой записи требуется строковый id.");
                var id = idElement.GetString() ?? string.Empty;
                if (id.Length is < 1 or > 64 || id.Any(character => !(char.IsAsciiLetterOrDigit(character) || character is '-' or '_')))
                    throw new FormatException("id должен содержать 1–64 символа: латинские буквы, цифры, дефис или подчёркивание.");
                if (!identifiers.Add(id)) throw new FormatException("Идентификаторы учебных записей должны быть уникальными.");

                if (!fields.TryGetValue("scheme", out var schemeElement) || schemeElement.ValueKind != JsonValueKind.String)
                    throw new FormatException("В каждой записи требуется строковый scheme.");
                var scheme = schemeElement.GetString() ?? string.Empty;
                if (scheme.Length is < 1 or > 48) throw new FormatException("Название scheme должно содержать 1–48 символов.");
                schemes.Add(scheme);
                if (!KnownSchemes.Contains(scheme)) findings.Add("Есть неизвестная схема; её параметры требуют ручной проверки.");
                if (scheme.Equals("plaintext", StringComparison.OrdinalIgnoreCase) || scheme.Equals("unsalted-SHA256", StringComparison.OrdinalIgnoreCase))
                    findings.Add("Обнаружено учебное обозначение хранения без подходящего password-hashing scheme.");

                if (!fields.TryGetValue("saltHex", out var saltElement) || saltElement.ValueKind != JsonValueKind.String)
                    throw new FormatException("В каждой записи требуется строковая saltHex.");
                var salt = saltElement.GetString() ?? string.Empty;
                if (salt.Length % 2 != 0 || salt.Any(character => !Uri.IsHexDigit(character)))
                    throw new FormatException("saltHex должна содержать только полные байты в шестнадцатеричном виде.");
                var saltBytes = salt.Length / 2;
                if (saltBytes < MinimumSaltBytes) findings.Add("Есть соль короче минимальных 32 бит.");
                else if (saltBytes < 16) findings.Add("Есть соль короче 128 бит. Проверьте рекомендации выбранной схемы хранения.");
                if (salt.Length > 0) salts[salt] = salts.GetValueOrDefault(salt) + 1;

                if (!fields.TryGetValue("workFactor", out var workFactorElement) || workFactorElement.ValueKind != JsonValueKind.Number || !workFactorElement.TryGetInt32(out var workFactor))
                    throw new FormatException("В каждой записи требуется целочисленный workFactor.");
                if (workFactor <= 0) findings.Add("Есть отсутствующий или неположительный параметр стоимости.");
                if (scheme.Equals("bcrypt", StringComparison.OrdinalIgnoreCase) && workFactor is < 4 or > 31)
                    findings.Add("Параметр стоимости bcrypt вне допустимого диапазона 4–31.");
                recordCount++;
            }

            if (recordCount == 0) findings.Add("В учебном массиве нет записей.");
            if (schemes.Count > 1) findings.Add("Используются разные схемы хранения. Проверьте план миграции и обновления записей.");
            if (salts.Values.Any(count => count > 1)) findings.Add("Повторяется соль между несколькими записями.");
            return new CredentialHashMetadataResult(recordCount, findings.Distinct(StringComparer.Ordinal).ToArray());
        }
    }
}
