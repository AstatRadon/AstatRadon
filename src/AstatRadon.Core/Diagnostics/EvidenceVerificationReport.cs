using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class EvidenceVerificationReport
{
    public const int MaximumBytes = 8_000_000;
    public const string Format = "astatradon-local-evidence-verification-v1";

    public static IReadOnlyDictionary<string, EvidenceVerificationResult> Parse(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length > MaximumBytes) throw new InvalidDataException("Отчёт превышает предел 8 МБ.");
        using var document = JsonDocument.Parse(bytes);
        var root = document.RootElement;
        if (root.GetProperty("format").GetString() != Format) throw new InvalidDataException("Формат отчёта не поддерживается.");
        var rows = root.GetProperty("results");
        if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() > 10000)
            throw new InvalidDataException("Некорректный список результатов.");
        var result = new Dictionary<string, EvidenceVerificationResult>(StringComparer.Ordinal);
        foreach (var row in rows.EnumerateArray())
        {
            var id = row.GetProperty("RecordId").GetString();
            var message = row.GetProperty("Result").GetString();
            if (string.IsNullOrWhiteSpace(id) || id.Length > 200 || message is null || message.Length > 2000 ||
                !result.TryAdd(id, new(id, row.GetProperty("CheckedAtUtc").GetDateTimeOffset(),
                    row.GetProperty("Match").GetBoolean(), message)))
                throw new InvalidDataException("Некорректная или повторная запись отчёта.");
        }
        if (root.GetProperty("total").GetInt32() != result.Count ||
            root.GetProperty("matched").GetInt32() != result.Values.Count(item => item.Match))
            throw new InvalidDataException("Итоги отчёта не совпадают с записями.");
        return result;
    }

    public static string Compare(IReadOnlyDictionary<string, EvidenceVerificationResult> previous,
        IReadOnlyList<EvidenceVerificationResult> current)
    {
        var changed = current.Count(item => previous.TryGetValue(item.RecordId, out var old) && old.Match != item.Match);
        var added = current.Count(item => !previous.ContainsKey(item.RecordId));
        var present = current.Select(item => item.RecordId).ToHashSet(StringComparer.Ordinal);
        var missing = previous.Keys.Count(id => !present.Contains(id));
        return $"Изменился результат: {changed} · новых записей: {added} · отсутствуют сейчас: {missing}.";
    }
}
