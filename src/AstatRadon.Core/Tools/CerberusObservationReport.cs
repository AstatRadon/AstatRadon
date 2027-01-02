using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record CerberusTimelineEntry(DateTimeOffset AtUtc, string Kind);
public sealed record CerberusActivityMinute(DateTimeOffset StartUtc, int Observations);
public sealed record CerberusCountChange(string Kind, int Baseline, int Current)
{
    public int Difference => Current - Baseline;
}
public sealed record CerberusComparison(string BaselineSha256, string CurrentSha256,
    bool BaselineEnded, bool CurrentEnded, IReadOnlyList<CerberusCountChange> Changes)
{
    public TimeSpan BaselineDuration { get; init; }
    public TimeSpan CurrentDuration { get; init; }
}

public sealed record CerberusObservationSummary(int Events, DateTimeOffset FirstUtc, DateTimeOffset LastUtc,
    IReadOnlyDictionary<string, int> Counts, bool EndObserved, string SourceSha256,
    IReadOnlyList<CerberusTimelineEntry> Timeline)
{
    public IReadOnlyList<CerberusActivityMinute> ActivityMinutes { get; init; } = [];
    public int OmittedActivityEvents { get; init; }
}

/// <summary>Reads a manually exported guest observation log as untrusted data.</summary>
public static class CerberusObservationReport
{
    public static string ObservationState(CerberusObservationSummary report)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (report.Counts.ContainsKey("sample start failed in sandbox")) return "Запуск завершился ошибкой";
        if (report.Counts.ContainsKey("sample not started")) return "Запуск отменён пользователем";
        if (report.EndObserved) return "Завершение наблюдения отмечено";
        if (report.Counts.ContainsKey("sample process started in sandbox")) return "Запуск отмечен, завершение отсутствует";
        return "Запуск и завершение не отмечены";
    }

    public static CerberusComparison Compare(CerberusObservationSummary baseline, CerberusObservationSummary current)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentNullException.ThrowIfNull(current);
        var changes = baseline.Counts.Keys.Union(current.Counts.Keys, StringComparer.Ordinal)
            .OrderBy(key => key, StringComparer.Ordinal)
            .Select(key => new CerberusCountChange(key, baseline.Counts.GetValueOrDefault(key), current.Counts.GetValueOrDefault(key)))
            .Where(change => change.Difference != 0).ToArray();
        return new(baseline.SourceSha256, current.SourceSha256, baseline.EndObserved, current.EndObserved, changes)
        {
            BaselineDuration = baseline.LastUtc - baseline.FirstUtc,
            CurrentDuration = current.LastUtc - current.FirstUtc
        };
    }

    /// <summary>Summarizes an already imported guest log for independent review.</summary>
    public static AstatRadon.Core.Models.BlackOperationsMaterialCreateRequest CreateMaterial(CerberusObservationSummary report)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (report.SourceSha256.Length != 64 || !report.SourceSha256.All(Uri.IsHexDigit) ||
            report.Events < 1 || report.FirstUtc > report.LastUtc)
            throw new ArgumentException("Некорректная сводка CERBERUS.");
        var counts = string.Join(", ", report.Counts.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => $"{x.Key}: {x.Value}"));
        var summary = $"Импортированный журнал CERBERUS, SHA-256 {report.SourceSha256}. " +
            $"Период UTC {report.FirstUtc:u} — {report.LastUtc:u}. Событий: {report.Events}. " +
            $"Завершение наблюдения {(report.EndObserved ? "отмечено" : "не отмечено")}. Категории: {counts}. " +
            "Происхождение журнала не подтверждено. Содержимое событий и пути исключены. Требуется независимая проверка.";
        if (summary.Length > 4000) throw new ArgumentException("Сводка слишком длинная.");
        return new("CERBERUS · наблюдения", "Импортированный журнал CERBERUS", $"SHA-256 {report.SourceSha256}",
            summary, 1, "lead", report.SourceSha256.ToLowerInvariant());
    }

    // Rates describe observed intervals only. Missing completion or zero duration makes comparison uncertain.
    public static double? ObservationsPerMinute(CerberusObservationSummary report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var minutes = (report.LastUtc - report.FirstUtc).TotalMinutes;
        if (!report.EndObserved || minutes <= 0) return null;
        long observations = report.Counts.Where(p => p.Key.StartsWith("process ", StringComparison.Ordinal) ||
            p.Key.StartsWith("file ", StringComparison.Ordinal) || p.Key.StartsWith("registry ", StringComparison.Ordinal))
            .Sum(p => (long)p.Value);
        return observations / minutes;
    }
    public static bool VerifyExport(string json, CerberusObservationSummary report)
    {
        if (json is null || System.Text.Encoding.UTF8.GetByteCount(json) > BoundedJsonReader.MaximumExportBytes) return false;
        try
        {
            using var doc = JsonDocument.Parse(json, new() { MaxDepth = 16 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("exportedAtUtc", out var time) || time.ValueKind != JsonValueKind.String ||
                !time.TryGetDateTimeOffset(out var stamp) || stamp == default || stamp.Offset != TimeSpan.Zero)
                return false;
            var expected = System.Text.Json.Nodes.JsonNode.Parse(ExportJson(report, stamp));
            return System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(json), expected);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }
    public static string ExportJson(CerberusObservationSummary report, DateTimeOffset exportedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(report);
        return JsonSerializer.Serialize(new
        {
            schema = "astatradon.cerberus.summary.v1",
            exportedAtUtc = exportedAtUtc.ToUniversalTime(),
            report.SourceSha256,
            report.Events,
            report.FirstUtc,
            report.LastUtc,
            report.EndObserved,
            report.Counts,
            report.Timeline,
            report.ActivityMinutes,
            report.OmittedActivityEvents,
            omittedTimelineEvents = report.Events - report.Timeline.Count,
            provenanceVerified = false
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public const int TimelineLimit = 200;
    public const int ActivityMinuteLimit = 120;
    public const int MaximumBytes = 16 * 1024 * 1024;
    private static readonly HashSet<string> Kinds = new(StringComparer.Ordinal)
    {
        "monitor started", "monitor ended", "sample not started", "sample process started in sandbox",
        "sample start failed in sandbox", "process added", "process changed", "process removed",
        "file added", "file changed", "file removed", "registry added", "registry changed", "registry removed"
    };

    /// <summary>Reads a manually exported guest observation log as untrusted data.</summary>
    public static async Task<CerberusObservationSummary> ReadAsync(Stream stream, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int n;
        while ((n = await stream.ReadAsync(chunk.AsMemory(), cancellation)) > 0)
        {
            if (buffer.Length + n > MaximumBytes) throw new InvalidDataException("Отчёт превышает 16 МиБ.");
            buffer.Write(chunk, 0, n);
        }
        cancellation.ThrowIfCancellationRequested();
        string content;
        try { content = new UTF8Encoding(false, true).GetString(buffer.GetBuffer(), 0, (int)buffer.Length).TrimStart('\uFEFF'); }
        catch (DecoderFallbackException ex) { throw new InvalidDataException("Отчёт должен быть в UTF-8.", ex); }
        var timeline = new List<CerberusTimelineEntry>();
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var minutes = new SortedDictionary<DateTimeOffset, int>();
        int omittedActivityEvents = 0;
        DateTimeOffset? first = null, last = null;
        int total = 0;
        DateTimeOffset? previous = null;
        bool ended = false;
        bool sampleStarted = false, sampleUnavailable = false;
        using var lines = new StringReader(content);
        while (lines.ReadLine() is { } line)
        {
            cancellation.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (++total > 10000 || line.Length > 16384) throw new InvalidDataException("Превышен предел записей или длины строки.");
            try
            {
                using var doc = JsonDocument.Parse(line, new JsonDocumentOptions { MaxDepth = 8 });
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object || !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
                    !root.TryGetProperty("atUtc", out var time) ||
                    !time.TryGetDateTimeOffset(out var stamp) || stamp.Offset != TimeSpan.Zero ||
                    !root.TryGetProperty("kind", out var kind) || kind.ValueKind != JsonValueKind.String ||
                    kind.GetString() is not { } name || !Kinds.Contains(name) ||
                    !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException("Некорректная запись CERBERUS.");
                if (ended || (total == 1 && name != "monitor started") ||
                    (total > 1 && name == "monitor started") || (previous is { } prior && stamp < prior))
                    throw new InvalidDataException("Нарушена последовательность событий CERBERUS.");
                bool launch = name == "sample process started in sandbox";
                bool unavailable = name is "sample not started" or "sample start failed in sandbox";
                bool observation = name.StartsWith("process ", StringComparison.Ordinal) ||
                    name.StartsWith("file ", StringComparison.Ordinal) || name.StartsWith("registry ", StringComparison.Ordinal);
                if ((launch || unavailable) && (sampleStarted || sampleUnavailable) ||
                    observation && !sampleStarted || name == "monitor ended" && !sampleStarted)
                    throw new InvalidDataException("Нарушен жизненный цикл наблюдения CERBERUS.");
                sampleStarted |= launch;
                sampleUnavailable |= unavailable;
                previous = stamp;
                ended = name == "monitor ended";
                first = first is null || stamp < first ? stamp : first;
                last = last is null || stamp > last ? stamp : last;
                counts[name] = counts.GetValueOrDefault(name) + 1;
                if (observation)
                {
                    var minute = new DateTimeOffset(stamp.Ticks - stamp.Ticks % TimeSpan.TicksPerMinute, TimeSpan.Zero);
                    if (minutes.ContainsKey(minute) || minutes.Count < ActivityMinuteLimit)
                        minutes[minute] = minutes.GetValueOrDefault(minute) + 1;
                    else omittedActivityEvents++;
                }
                if (timeline.Count < TimelineLimit) timeline.Add(new(stamp, name));
            }
            catch (JsonException ex) { throw new InvalidDataException("Некорректный JSONL CERBERUS.", ex); }
        }
        if (total == 0 || !counts.ContainsKey("monitor started")) throw new InvalidDataException("Нет начальной записи наблюдения.");
        var digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(buffer.GetBuffer().AsSpan(0, (int)buffer.Length)));
        cancellation.ThrowIfCancellationRequested();
        return new(total, first!.Value, last!.Value, counts, counts.ContainsKey("monitor ended"), digest, timeline)
        {
            ActivityMinutes = minutes.Select(pair => new CerberusActivityMinute(pair.Key, pair.Value)).ToArray(),
            OmittedActivityEvents = omittedActivityEvents
        };
    }
}
