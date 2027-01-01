using System.Text.Json;

namespace AstatRadon.Infrastructure.Persistence;

public static class BlackVaultRecoveryReport
{
    public sealed record Report(int Version, DateTimeOffset CheckedAtUtc, IReadOnlyList<BlackVaultRecoveryAudit.Result> Results);
    public static Report Read(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (System.Text.Encoding.UTF8.GetByteCount(json) > 262144) throw new ArgumentException("Отчёт слишком большой.");
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(doc.RootElement))
                throw new ArgumentException("Повторяющиеся поля отчёта.");
            var report = doc.RootElement.Deserialize<Report>(new JsonSerializerOptions {
                MaxDepth = 8, UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
            }) ?? throw new ArgumentException("Пустой отчёт.");
            if (report.Version != 1 || report.Results is null || report.Results.Any(r => r is null))
                throw new ArgumentException("Некорректная версия отчёта.");
            _ = Export(report.Results, report.CheckedAtUtc);
            return report;
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный JSON отчёта.", nameof(json), ex); }
    }

    public sealed record Difference(Guid Operation, Guid Material, string Change);
    public static IReadOnlyList<Difference> Compare(Report earlier, IReadOnlyList<BlackVaultRecoveryAudit.Result> current)
    {
        _ = Export(earlier.Results, earlier.CheckedAtUtc);
        if (earlier.Results.Any(r => r.Status == "conflict") || current.Any(r => r.Status == "conflict")) throw new ArgumentException("Сначала разрешите конфликт содержимого копий.");
        if (earlier.Version != 1) throw new ArgumentException("Неизвестная версия отчёта.");
        if (current.Count > 0) _ = Export(current, DateTimeOffset.UtcNow);
        static Dictionary<(Guid, Guid), BlackVaultRecoveryAudit.Result> Index(IReadOnlyList<BlackVaultRecoveryAudit.Result> rows) =>
            rows.Where(r => r.Status == "verified").ToDictionary(r => (r.Operation!.Value, r.Material!.Value));
        var before = Index(earlier.Results);
        var after = Index(current);
        return before.Keys.Union(after.Keys).OrderBy(k => k.Item1).ThenBy(k => k.Item2).Select(key =>
        {
            var a = before.GetValueOrDefault(key);
            var b = after.GetValueOrDefault(key);
            var change = a is null ? "new" : b is null ? (current.Any(r => r.Status == "failed") ? "unresolved" : "missing") :
                a.Bytes != b.Bytes || !string.Equals(a.Sha256, b.Sha256, StringComparison.OrdinalIgnoreCase) ? "changed" : "same";
            return new Difference(key.Item1, key.Item2, change);
        }).Where(d => d.Change != "same").ToArray();
    }
    public static string Export(IReadOnlyList<BlackVaultRecoveryAudit.Result> results, DateTimeOffset checkedAt)
    {
        ArgumentNullException.ThrowIfNull(results);
        if (checkedAt == default || results.Count is < 1 or > 32) throw new ArgumentException("Некорректный отчёт.");
        var seen = new Dictionary<(Guid, Guid), (string Hash, int Bytes)>();
        foreach (var row in results)
        {
            if (string.IsNullOrWhiteSpace(row.Archive) || row.Archive.Length > 255 || row.Archive.Any(char.IsControl) ||
                row.Archive.Contains('/') || row.Archive.Contains('\\') || row.Archive is "." or "..")
                throw new ArgumentException("Некорректное имя архива.");
            if (row.Status == "failed")
            {
                if (row.Operation != null || row.Material != null || row.Sha256 != null || row.Bytes != 0)
                    throw new ArgumentException("Некорректный результат проверки.");
                continue;
            }
            if (row.Status is not ("verified" or "duplicate" or "conflict") || row.Operation is not { } op || op == Guid.Empty ||
                row.Material is not { } material || material == Guid.Empty ||
                row.Sha256 is not { Length: 64 } hash || !hash.All(Uri.IsHexDigit) || row.Bytes is < 1 or > 1572864)
                throw new ArgumentException("Некорректный результат проверки.");
            var identity = (op, material);
            var expected = "verified";
            if (seen.TryGetValue(identity, out var prior))
                expected = prior.Bytes == row.Bytes && string.Equals(prior.Hash, hash, StringComparison.OrdinalIgnoreCase)
                    ? "duplicate" : "conflict";
            else
                seen.Add(identity, (hash, row.Bytes));
            if (row.Status != expected)
                throw new ArgumentException("Некорректная отметка повтора.");
        }
        return JsonSerializer.Serialize(new Report(1, checkedAt.ToUniversalTime(), results),
            new JsonSerializerOptions { WriteIndented = true });
    }
}
