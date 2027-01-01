namespace AstatRadon.Core.Tools;

public sealed record IntegrityBatchItem(string Name, string ExpectedSha256, Func<Task<Stream>> Open);
public sealed record IntegrityBatchResult(string Name, ForensicIntegrityResult? Comparison, string? Error);
public sealed record IntegrityBatchProgress(int CompletedFiles, int TotalFiles, long VerifiedBytes, long CurrentFileBytes = 0);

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

    public sealed record RecheckResult(string Name, string Status)
    {
        public string? RecordedSha256 { get; init; }
        public string? ObservedSha256 { get; init; }
        public long? ObservedBytes { get; init; }
    }

    public sealed record RecheckChange(string Name, string PreviousStatus, string CurrentStatus, bool ObservedContentChanged);

    public static IReadOnlyList<RecheckChange> CompareRechecks(ReadOnlyMemory<byte> previous, ReadOnlyMemory<byte> current)
    {
        var a = ParseRecheck(previous);
        var b = ParseRecheck(current);
        if (!string.Equals(a.SourceReportSha256, b.SourceReportSha256, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Отчёты сверки относятся к разным исходным отчётам.");
        var first = a.Records.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);
        var second = b.Records.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);
        return first.Keys.Union(second.Keys, StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)
            .Select(name =>
            {
                var before = first.GetValueOrDefault(name);
                var after = second.GetValueOrDefault(name);
                bool changed = !string.Equals(before?.ObservedSha256, after?.ObservedSha256, StringComparison.OrdinalIgnoreCase) ||
                    before?.ObservedBytes != after?.ObservedBytes;
                return new RecheckChange(name, before?.Status ?? "absent", after?.Status ?? "absent", changed);
            }).Where(c => c.PreviousStatus != c.CurrentStatus || c.ObservedContentChanged).ToArray();
    }

    public static string ExportRecheck(IReadOnlyList<RecheckResult> results, string reportSha256, DateTimeOffset checkedAt)
    {
        ArgumentNullException.ThrowIfNull(results);
        if (reportSha256 is not { Length: 64 } || !reportSha256.All(Uri.IsHexDigit) ||
            results.Count is < 1 or > MaximumFiles * 2 ||
            results.Any(r => r is null || string.IsNullOrWhiteSpace(r.Name) || r.Name.Length > 255 ||
                r.Name.Any(char.IsControl) || r.Name.Contains('/') || r.Name.Contains('\\') || r.Name is "." or ".." ||
                r.Status is not ("no_recorded_hash" or "file_missing" or "read_failed" or "matches_report" or "differs_from_report" or "not_in_report")) ||
            results.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != results.Count ||
            results.Any(r => (r.RecordedSha256 is not null && !ValidHash(r.RecordedSha256)) ||
                (r.ObservedSha256 is not null && !ValidHash(r.ObservedSha256)) ||
                (r.ObservedBytes is < 0 or > ForensicIntegrityComparison.MaximumBytes) ||
                (r.Status is "matches_report" or "differs_from_report"
                    ? r.RecordedSha256 is null || r.ObservedSha256 is null || r.ObservedBytes is null
                    : r.ObservedSha256 is not null || r.ObservedBytes is not null) ||
                (r.Status == "matches_report" && !string.Equals(r.RecordedSha256, r.ObservedSha256, StringComparison.OrdinalIgnoreCase)) ||
                (r.Status == "differs_from_report" && string.Equals(r.RecordedSha256, r.ObservedSha256, StringComparison.OrdinalIgnoreCase)) ||
                (r.Status == "not_in_report" && r.RecordedSha256 is not null) ||
                (r.Status is "file_missing" or "read_failed" && r.RecordedSha256 is null) ||
                (r.Status == "no_recorded_hash" && r.RecordedSha256 is not null)))
            throw new ArgumentException("Некорректный результат повторной сверки.");
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            format = "astatradon-integrity-recheck-v1",
            checkedAtUtc = checkedAt.ToUniversalTime(),
            sourceReportSha256 = reportSha256.ToUpperInvariant(),
            records = results.Select(r => new { fileName = r.Name, status = r.Status,
                recordedSha256 = r.RecordedSha256, observedSha256 = r.ObservedSha256, observedBytes = r.ObservedBytes }),
            limitation = "Unsigned comparison with the supplied report. Report authenticity and custody are unverified."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    private static bool ValidHash(string value) => value.Length == 64 && value.All(Uri.IsHexDigit);

    public static (DateTimeOffset CheckedAtUtc, string SourceReportSha256, IReadOnlyList<RecheckResult> Records)
        ParseRecheck(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is < 1 or > 1_048_576) throw new ArgumentException("Некорректный размер отчёта.");
        try
        {
            using var document = System.Text.Json.JsonDocument.Parse(bytes, new System.Text.Json.JsonDocumentOptions { MaxDepth = 5 });
            static void Fields(System.Text.Json.JsonElement element, params string[] expected)
            {
                if (element.ValueKind != System.Text.Json.JsonValueKind.Object) throw new ArgumentException("Ожидается объект.");
                var names = element.EnumerateObject().Select(p => p.Name).ToArray();
                if (names.Length != expected.Length || names.Distinct(StringComparer.Ordinal).Count() != names.Length ||
                    names.Except(expected, StringComparer.Ordinal).Any()) throw new ArgumentException("Некорректные поля.");
            }
            var root = document.RootElement;
            Fields(root, "format", "checkedAtUtc", "sourceReportSha256", "records", "limitation");
            if (root.GetProperty("format").GetString() != "astatradon-integrity-recheck-v1" ||
                !root.GetProperty("checkedAtUtc").TryGetDateTimeOffset(out var time) ||
                root.GetProperty("limitation").ValueKind != System.Text.Json.JsonValueKind.String)
                throw new ArgumentException("Некорректный формат отчёта.");
            var hash = root.GetProperty("sourceReportSha256").GetString() ?? "";
            var records = root.GetProperty("records");
            if (records.ValueKind != System.Text.Json.JsonValueKind.Array || records.GetArrayLength() is < 1 or > MaximumFiles * 2)
                throw new ArgumentException("Некорректное число записей.");
            var results = new List<RecheckResult>();
            foreach (var record in records.EnumerateArray())
            {
                Fields(record, "fileName", "status", "recordedSha256", "observedSha256", "observedBytes");
                var size = record.GetProperty("observedBytes");
                results.Add(new(record.GetProperty("fileName").GetString() ?? "", record.GetProperty("status").GetString() ?? "")
                {
                    RecordedSha256 = record.GetProperty("recordedSha256").GetString(),
                    ObservedSha256 = record.GetProperty("observedSha256").GetString(),
                    ObservedBytes = size.ValueKind == System.Text.Json.JsonValueKind.Null ? null : size.GetInt64()
                });
            }
            var canonical = ExportRecheck(results, hash, time);
            if (!System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(bytes.Span),
                System.Text.Json.Nodes.JsonNode.Parse(canonical)))
                throw new ArgumentException("Содержимое отчёта сверки не соответствует формату.");
            return (time.ToUniversalTime(), hash.ToUpperInvariant(), results);
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException)
        {
            throw new ArgumentException("Некорректный отчёт повторной сверки.", ex);
        }
    }

    public static async Task<IReadOnlyList<RecheckResult>> RecheckAsync(
        IReadOnlyList<IntegrityBatchResult> report, IEnumerable<IntegrityBatchItem> files, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(files);
        cancellation.ThrowIfCancellationRequested();
        var selected = files.Take(MaximumFiles + 1).ToArray();
        if (report.Count is < 1 or > MaximumFiles || selected.Length > MaximumFiles ||
            selected.Any(f => f is null || string.IsNullOrWhiteSpace(f.Name) || f.Name.Length > 255 ||
                f.Name.Any(char.IsControl) || f.Name.Contains('/') || f.Name.Contains('\\') || f.Name is "." or ".." || f.Open is null) ||
            report.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != report.Count ||
            selected.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != selected.Length)
            throw new ArgumentException("Повторяющиеся имена или превышен лимит.");
        var byName = selected.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);
        var matched = report.Where(r => r.Comparison is not null && byName.ContainsKey(r.Name)).ToArray();
        var checkedFiles = matched.Length == 0 ? Array.Empty<IntegrityBatchResult>() :
            (await CompareAsync(matched.Select(r => byName[r.Name] with { ExpectedSha256 = r.Comparison!.ActualSha256 }), cancellation)).ToArray();
        var checks = checkedFiles.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);
        var recordedNames = report.Select(r => r.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return report.Select(r => new RecheckResult(r.Name,
            r.Comparison is null ? "no_recorded_hash" :
            !checks.TryGetValue(r.Name, out var check) ? "file_missing" :
            check.Comparison is null ? "read_failed" :
            check.Comparison.Matches && check.Comparison.BytesRead == r.Comparison.BytesRead ? "matches_report" : "differs_from_report")
        {
            RecordedSha256 = r.Comparison?.ActualSha256,
            ObservedSha256 = checks.GetValueOrDefault(r.Name)?.Comparison?.ActualSha256,
            ObservedBytes = checks.GetValueOrDefault(r.Name)?.Comparison?.BytesRead
        })
            .Concat(selected.Where(f => !recordedNames.Contains(f.Name))
                .Select(f => new RecheckResult(f.Name, "not_in_report"))).ToArray();
    }
    public static (DateTimeOffset CheckedAtUtc, IReadOnlyList<IntegrityBatchResult> Records) Parse(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is < 1 or > 1_048_576) throw new ArgumentException("Некорректный размер отчёта.");
        try
        {
            using var document = System.Text.Json.JsonDocument.Parse(bytes, new System.Text.Json.JsonDocumentOptions { MaxDepth = 8 });
            var root = document.RootElement;
            static void Fields(System.Text.Json.JsonElement obj, params string[] expected)
            {
                if (obj.ValueKind != System.Text.Json.JsonValueKind.Object) throw new ArgumentException("Ожидается объект.");
                var names = obj.EnumerateObject().Select(p => p.Name).ToArray();
                if (names.Length != expected.Length || names.Distinct(StringComparer.Ordinal).Count() != names.Length ||
                    names.Except(expected, StringComparer.Ordinal).Any()) throw new ArgumentException("Некорректные поля.");
            }
            Fields(root, "format", "checkedAtUtc", "records", "limitation");
            if (root.GetProperty("format").GetString() != "astatradon-integrity-batch-v1" ||
                !root.GetProperty("checkedAtUtc").TryGetDateTimeOffset(out var time) ||
                root.GetProperty("limitation").ValueKind != System.Text.Json.JsonValueKind.String)
                throw new ArgumentException("Некорректный формат отчёта.");
            var records = root.GetProperty("records");
            if (records.ValueKind != System.Text.Json.JsonValueKind.Array || records.GetArrayLength() is < 1 or > MaximumFiles)
                throw new ArgumentException("Некорректное число записей.");
            var results = new List<IntegrityBatchResult>();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            long total = 0;
            foreach (var record in records.EnumerateArray())
            {
                IntegrityBatchResult item;
                if (record.ValueKind == System.Text.Json.JsonValueKind.Object && record.TryGetProperty("error", out _))
                {
                    Fields(record, "fileName", "error");
                    var name = record.GetProperty("fileName").GetString() ?? "";
                    if (record.GetProperty("error").GetString() != "comparison_failed") throw new ArgumentException("Некорректная ошибка.");
                    item = new(name, null, "comparison_failed");
                }
                else
                {
                    var parsed = ForensicIntegrityManifest.Parse(System.Text.Encoding.UTF8.GetBytes(record.GetRawText()));
                    if (parsed.CheckedAtUtc != time.ToUniversalTime()) throw new ArgumentException("Время записи не совпадает.");
                    item = new(parsed.FileName, parsed.Result, null);
                    total += parsed.Result.BytesRead;
                    if (total > MaximumTotalBytes) throw new ArgumentException("Превышен общий лимит.");
                }
                if (string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 255 || item.Name.Any(char.IsControl) ||
                    item.Name.Contains('/') || item.Name.Contains('\\') || item.Name is "." or ".." || !names.Add(item.Name))
                    throw new ArgumentException("Некорректное или повторяющееся имя.");
                results.Add(item);
            }
            return (time.ToUniversalTime(), results);
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException)
        {
            throw new ArgumentException("Некорректный пакетный отчёт.", ex);
        }
    }
    public static async Task<IReadOnlyList<IntegrityBatchResult>> CompareAsync(
        IEnumerable<IntegrityBatchItem> items, CancellationToken cancellation = default, IProgress<IntegrityBatchProgress>? progress = null)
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
        long verified = 0;
        progress?.Report(new(0, selected.Length, 0));
        foreach (var item in selected)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                var reference = ForensicIntegrityComparison.ValidateReference(item.ExpectedSha256);
                using var source = await item.Open();
                var available = Math.Min(ForensicIntegrityComparison.MaximumBytes, MaximumTotalBytes - consumed);
                if (!source.CanSeek || source.Length - source.Position > available)
                    throw new InvalidDataException("Недоступен размер или превышен общий лимит.");
                // Reserve the available budget on failure to account for partial reads.
                consumed += available;
                var currentProgress = progress is null ? null : new CurrentFileProgress(bytes =>
                    progress.Report(new(results.Count, selected.Length, verified, bytes)));
                var result = await ForensicIntegrityComparison.CompareAsync(source, reference, cancellation, currentProgress, available);
                consumed -= available - result.BytesRead;
                verified += result.BytesRead;
                results.Add(new(item.Name, result, null));
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException)
            {
                results.Add(new(item.Name, null, ex.Message));
            }
            progress?.Report(new(results.Count, selected.Length, verified));
        }
        return results;
    }

    private sealed class CurrentFileProgress(Action<long> report) : IProgress<long>
    {
        public void Report(long value) => report(value);
    }
}
