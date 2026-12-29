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
        if (!UniqueJsonFields.AreUnique(root)) throw new InvalidDataException("Duplicate report fields.");
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("format", out var format) || format.ValueKind != JsonValueKind.String || format.GetString() != Format ||
            !root.TryGetProperty("results", out var rows) || rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() > 10000)
            throw new InvalidDataException("Некорректная структура отчёта.");
        var result = new Dictionary<string, EvidenceVerificationResult>(StringComparer.Ordinal);
        foreach (var row in rows.EnumerateArray())
        {
            if (row.ValueKind != JsonValueKind.Object ||
                !row.TryGetProperty("RecordId", out var idNode) || idNode.ValueKind != JsonValueKind.String ||
                !row.TryGetProperty("Result", out var messageNode) || messageNode.ValueKind != JsonValueKind.String ||
                !row.TryGetProperty("CheckedAtUtc", out var timeNode) || timeNode.ValueKind != JsonValueKind.String ||
                !timeNode.TryGetDateTimeOffset(out var checkedAt) || checkedAt.Offset != TimeSpan.Zero ||
                !row.TryGetProperty("Match", out var matchNode) || matchNode.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                throw new InvalidDataException("Некорректные поля записи отчёта.");
            var id = idNode.GetString();
            var message = messageNode.GetString();
            if (string.IsNullOrWhiteSpace(id) || id.Length > 200 || message is null || message.Length > 2000 ||
                !result.TryAdd(id, new(id, checkedAt, matchNode.GetBoolean(), message)))
                throw new InvalidDataException("Некорректная или повторная запись отчёта.");
        }
        if (!root.TryGetProperty("total", out var total) || total.ValueKind != JsonValueKind.Number ||
            !total.TryGetInt32(out int totalCount) || totalCount != result.Count ||
            !root.TryGetProperty("matched", out var matched) || matched.ValueKind != JsonValueKind.Number ||
            !matched.TryGetInt32(out int matchedCount) || matchedCount != result.Values.Count(item => item.Match))
            throw new InvalidDataException("Итоги отчёта не совпадают с записями.");
        return result;
    }

    public static IReadOnlyList<string> DescribeChanges(IReadOnlyDictionary<string, EvidenceVerificationResult> previous,
        IReadOnlyList<EvidenceVerificationResult> current)
    {
        var changes = new List<string>();
        var present = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in current)
        {
            present.Add(item.RecordId);
            if (!previous.TryGetValue(item.RecordId, out var old))
                changes.Add($"{item.RecordId} · новая запись");
            else if (old.Match != item.Match)
                changes.Add($"{item.RecordId} · {(old.Match ? "совпадало" : "не совпадало")} → {(item.Match ? "совпадает" : "требует внимания")}");
        }
        foreach (var id in previous.Keys.Where(id => !present.Contains(id)).Order(StringComparer.Ordinal))
            changes.Add($"{id} · отсутствует в текущем отчёте");
        return changes;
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
