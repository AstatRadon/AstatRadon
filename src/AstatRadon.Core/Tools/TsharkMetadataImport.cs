using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace AstatRadon.Core.Tools;

/// <summary>Imports a fixed set of fields exported from an offline TShark capture.</summary>
public static class TsharkMetadataImport
{
    public const int MaxBytes = 16_000_000;
    public const int MaxRows = 100_000;

    public sealed record Summary(int Rows, int InvalidRows, IReadOnlyDictionary<string, int> Protocols,
        DateTimeOffset? FirstUtc, DateTimeOffset? LastUtc);

    public sealed record ProtocolChange(string Protocol, int Baseline, int Current)
    {
        public int Difference => Current - Baseline;
    }

    public static IReadOnlyList<ProtocolChange> Compare(Summary baseline, Summary current)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentNullException.ThrowIfNull(current);
        return baseline.Protocols.Keys.Union(current.Protocols.Keys, StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(key => new ProtocolChange(key, baseline.Protocols.GetValueOrDefault(key), current.Protocols.GetValueOrDefault(key)))
            .Where(change => change.Difference != 0).ToArray();
    }

    public static string ExportSummary(Summary summary, string sourceSha256)
    {
        ArgumentNullException.ThrowIfNull(summary);
        if (sourceSha256 is not { Length: 64 } || !sourceSha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Нужен SHA-256 исходного TSV.", nameof(sourceSha256));
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.tshark.summary.v1",
            sourceSha256 = sourceSha256.ToUpperInvariant(),
            summary.Rows, summary.InvalidRows, summary.FirstUtc, summary.LastUtc,
            protocols = summary.Protocols.OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal),
            limitation = "Сводка не подтверждает происхождение TSV или исходного захвата."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    public static string ExportComparison(Summary baseline, string baselineSha256, Summary current, string currentSha256)
    {
        static string Hash(string value) => value is { Length: 64 } && value.All(Uri.IsHexDigit)
            ? value.ToUpperInvariant() : throw new ArgumentException("Нужен SHA-256 исходного TSV.");
        var changes = Compare(baseline, current);
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            schema = "astatradon.tshark.comparison.v1",
            baselineSha256 = Hash(baselineSha256),
            currentSha256 = Hash(currentSha256),
            baselineRows = baseline.Rows,
            currentRows = current.Rows,
            baselineInvalidRows = baseline.InvalidRows,
            currentInvalidRows = current.InvalidRows,
            changes,
            limitation = "Сравниваются только количества в предоставленных TSV. Происхождение и полнота не подтверждены."
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>Checks an exported comparison against both locally analyzed inputs.</summary>
    public static bool VerifyComparison(string json, Summary baseline, string baselineSha256, Summary current, string currentSha256)
    {
        if (json is null || Encoding.UTF8.GetByteCount(json) > 262144) return false;
        try
        {
            var expected = ExportComparison(baseline, baselineSha256, current, currentSha256);
            using var supplied = System.Text.Json.JsonDocument.Parse(json,
                new System.Text.Json.JsonDocumentOptions { MaxDepth = 12 });
            if (supplied.RootElement.ValueKind != System.Text.Json.JsonValueKind.Object ||
                !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(supplied.RootElement)) return false;
            using var expectedDocument = System.Text.Json.JsonDocument.Parse(expected);
            return System.Text.Json.JsonElement.DeepEquals(supplied.RootElement, expectedDocument.RootElement);

        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }

    public static Summary AnalyzeUtf8(byte[] bytes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length > MaxBytes) throw new InvalidDataException("Экспорт TShark превышает 16 МБ.");
        var text = new UTF8Encoding(false, true).GetString(bytes);
        if (text.StartsWith('\uFEFF')) text = text[1..];
        return Analyze(text, cancellationToken);
    }

    // Expected columns: frame.time_epoch, ip.src, ip.dst, ipv6.src, ipv6.dst, _ws.col.Protocol.
    // Empty address columns are permitted for non-IP frames. No payload is retained.
    public static Summary Analyze(string text, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (Encoding.UTF8.GetByteCount(text) > MaxBytes) throw new InvalidDataException("Экспорт TShark превышает 16 МБ.");
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        int rows = 0, invalid = 0, total = 0;
        DateTimeOffset? first = null, last = null;
        using var reader = new StringReader(text);
        while (reader.ReadLine() is { } line)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (++total > MaxRows) throw new InvalidDataException("Экспорт TShark превышает 100 000 строк.");
            var fields = line.Split('\t');
            if (line.Length > 1024 || fields.Length != 6 ||
                !decimal.TryParse(fields[0], NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var seconds) ||
                seconds < -62135596800m || seconds >= 253402300800m ||
                fields.Skip(1).Take(4).Select((value, index) => (value, index)).Any(field =>
                    field.value.Length > 0 && (!IPAddress.TryParse(field.value, out var address) ||
                    address.AddressFamily != (field.index < 2 ? AddressFamily.InterNetwork : AddressFamily.InterNetworkV6))) ||
                fields[5].Length is < 1 or > 32 || !fields[5].All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or ' ' or '/'))
            { invalid++; continue; }
            var stamp = DateTimeOffset.UnixEpoch.AddTicks((long)(seconds * TimeSpan.TicksPerSecond));
            first = first is null || stamp < first ? stamp : first;
            last = last is null || stamp > last ? stamp : last;
            var protocol = fields[5].ToUpperInvariant();
            if (!counts.ContainsKey(protocol) && counts.Count >= 128) protocol = "OTHER";
            counts[protocol] = counts.GetValueOrDefault(protocol) + 1;
            rows++;
        }
        return new Summary(rows, invalid, counts, first, last);
    }
}
