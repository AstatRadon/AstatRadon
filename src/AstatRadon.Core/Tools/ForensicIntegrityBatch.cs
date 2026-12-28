namespace AstatRadon.Core.Tools;

public sealed record IntegrityBatchItem(string Name, string ExpectedSha256, Func<Task<Stream>> Open);
public sealed record IntegrityBatchResult(string Name, ForensicIntegrityResult? Comparison, string? Error);

public static class ForensicIntegrityBatch
{
    public const int MaximumFiles = 100;
    public const long MaximumTotalBytes = 1024L * 1024 * 1024;

    public static string Export(IReadOnlyList<IntegrityBatchResult> results, DateTimeOffset checkedAt)
    {
        ArgumentNullException.ThrowIfNull(results);
        if (results.Count is < 1 or > MaximumFiles ||
            results.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != results.Count)
            throw new ArgumentException("Некорректный список результатов.");
        var records = results.Select(item =>
        {
            if (string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 255 || item.Name.Any(char.IsControl) ||
                item.Name.Contains('/') || item.Name.Contains('\\') || item.Name is "." or "..")
                throw new ArgumentException("Некорректное имя файла.");
            if (item.Comparison is { } comparison && item.Error is null)
            {
                using var document = System.Text.Json.JsonDocument.Parse(ForensicIntegrityManifest.Export(item.Name, comparison, checkedAt));
                return document.RootElement.Clone();
            }
            if (item.Comparison is not null || string.IsNullOrWhiteSpace(item.Error))
                throw new ArgumentException("Некорректный результат проверки.");
            // Exception messages can contain full local paths. Do not export them.
            return System.Text.Json.JsonSerializer.SerializeToElement(new { fileName = item.Name, error = "comparison_failed" });
        }).ToArray();
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            format = "astatradon-integrity-batch-v1",
            checkedAtUtc = checkedAt.ToUniversalTime(),
            records,
            limitation = "Unsigned local record. Reference provenance and chain of custody require independent verification."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    public static async Task<IReadOnlyList<IntegrityBatchResult>> CompareAsync(
        IEnumerable<IntegrityBatchItem> items, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        var selected = items.Take(MaximumFiles + 1).ToArray();
        if (selected.Length is < 1 or > MaximumFiles ||
            selected.Any(i => i is null || string.IsNullOrWhiteSpace(i.Name) || i.Name.Length > 255 ||
                i.Name.Any(char.IsControl) || i.Name.Contains('/') || i.Name.Contains('\\') || i.Open is null) ||
            selected.Select(i => i.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != selected.Length)
            throw new ArgumentException("Укажите 1–100 файлов с уникальными именами.");
        var results = new List<IntegrityBatchResult>();
        long consumed = 0;
        foreach (var item in selected)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                using var source = await item.Open();
                // Reserve the maximum even on failure or if the stream grows while reading.
                if (MaximumTotalBytes - consumed < ForensicIntegrityComparison.MaximumBytes)
                    throw new InvalidDataException("Недостаточно остатка общего лимита для следующего файла.");
                if (!source.CanSeek || source.Length - source.Position > ForensicIntegrityComparison.MaximumBytes)
                    throw new InvalidDataException("Недоступен размер или превышен общий лимит.");
                consumed += ForensicIntegrityComparison.MaximumBytes;
                var result = await ForensicIntegrityComparison.CompareAsync(source, item.ExpectedSha256, cancellation);
                consumed -= ForensicIntegrityComparison.MaximumBytes - result.BytesRead;
                results.Add(new(item.Name, result, null));
            }
            catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException)
            {
                results.Add(new(item.Name, null, ex.Message));
            }
        }
        return results;
    }
}
