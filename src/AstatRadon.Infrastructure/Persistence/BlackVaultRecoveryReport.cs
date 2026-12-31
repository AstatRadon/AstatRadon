using System.Text.Json;

namespace AstatRadon.Infrastructure.Persistence;

public static class BlackVaultRecoveryReport
{
    public sealed record Report(int Version, DateTimeOffset CheckedAtUtc, IReadOnlyList<BlackVaultRecoveryAudit.Result> Results);
    public static string Export(IReadOnlyList<BlackVaultRecoveryAudit.Result> results, DateTimeOffset checkedAt)
    {
        ArgumentNullException.ThrowIfNull(results);
        if (checkedAt == default || results.Count is < 1 or > 32) throw new ArgumentException("Некорректный отчёт.");
        var seen = new HashSet<(Guid, Guid)>();
        foreach (var row in results)
        {
            if (string.IsNullOrWhiteSpace(row.Archive) || row.Archive.Length > 255 || row.Archive.Any(char.IsControl))
                throw new ArgumentException("Некорректное имя архива.");
            if (row.Status == "failed")
            {
                if (row.Operation != null || row.Material != null || row.Sha256 != null || row.Bytes != 0)
                    throw new ArgumentException("Некорректный результат проверки.");
                continue;
            }
            if (row.Status is not ("verified" or "duplicate") || row.Operation is not { } op || op == Guid.Empty ||
                row.Material is not { } material || material == Guid.Empty ||
                row.Sha256 is not { Length: 64 } hash || !hash.All(Uri.IsHexDigit) || row.Bytes is < 1 or > 1572864)
                throw new ArgumentException("Некорректный результат проверки.");
            if (seen.Add((op, material)) != (row.Status == "verified"))
                throw new ArgumentException("Некорректная отметка повтора.");
        }
        return JsonSerializer.Serialize(new Report(1, checkedAt.ToUniversalTime(), results),
            new JsonSerializerOptions { WriteIndented = true });
    }
}
