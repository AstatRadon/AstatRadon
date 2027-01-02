namespace AstatRadon.Core.Diagnostics;

public sealed record EvidenceVerificationResult(string RecordId, DateTimeOffset CheckedAtUtc, bool Match, string Result);

public static class EvidenceVerificationBatch
{
    public static async Task<IReadOnlyList<EvidenceVerificationResult>> RunAsync(
        IEnumerable<string> recordIds,
        Func<string, CancellationToken, Task<(bool Match, string Message)>> verify,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(recordIds);
        ArgumentNullException.ThrowIfNull(verify);
        cancellationToken.ThrowIfCancellationRequested();
        // Validate the entire selection before opening any evidence files.
        var ids = recordIds.Take(10001).ToArray();
        if (ids.Length > 10000 || ids.Any(id => string.IsNullOrWhiteSpace(id) || id.Length > 200) ||
            ids.Distinct(StringComparer.Ordinal).Count() != ids.Length)
            throw new ArgumentException("Список записей превышает предел или содержит некорректные и повторные ID.", nameof(recordIds));
        var results = new List<EvidenceVerificationResult>(ids.Length);
        foreach (var id in ids)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var checkedAt = DateTimeOffset.UtcNow;
            try
            {
                var result = await verify(id, cancellationToken);
                results.Add(new(id, checkedAt, result.Match, result.Message));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.Cryptography.CryptographicException or ArgumentException)
            {
                results.Add(new(id, checkedAt, false, "Не удалось проверить локальную копию."));
            }
            progress?.Report(results.Count);
        }
        return results;
    }
}
