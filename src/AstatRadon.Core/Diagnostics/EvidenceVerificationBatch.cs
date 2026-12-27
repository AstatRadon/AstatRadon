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
        var results = new List<EvidenceVerificationResult>();
        foreach (var id in recordIds)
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
