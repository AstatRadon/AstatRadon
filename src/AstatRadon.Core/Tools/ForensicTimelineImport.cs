using System.Globalization;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ImportedTimelineEvent(DateTimeOffset EventTime, string Summary, string Details, DateTimeOffset? NoteSavedAtUtc = null);

public static class ForensicTimelineImport
{
    public const int MaximumBytes = 1_048_576;
    public const int MaximumEvents = 500;

    public static bool TryParseManualTime(string? text, out DateTimeOffset time)
    {
        time = default;
        if (string.IsNullOrWhiteSpace(text)) return false;
        text = text.Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(text,
            @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d{1,7})?(?:Z|[+-]\d{2}:\d{2})$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant)) return false;
        return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out time)
            && time != default;
    }

    public static ImportedTimelineEvent CreateManual(DateTimeOffset time, string? summary, string? details)
    {
        if (time == default || summary is null || summary.Any(char.IsControl) ||
            AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(summary) ||
            summary.Trim().Length is < 1 or > 160 || (details?.Length ?? 0) > 4000 ||
            details is not null && AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(details))
            throw new ArgumentException("Проверьте дату, название (1–160 символов) и описание (до 4000 символов).");
        return new(time, summary.Trim(), details ?? "");
    }

    public static IReadOnlyList<ImportedTimelineEvent> NewEvents(
        IEnumerable<ImportedTimelineEvent> incoming, IEnumerable<ImportedTimelineEvent> existing)
    {
        static (long, string, string) Key(ImportedTimelineEvent item) =>
            (item.EventTime.UtcTicks, item.Summary.Trim(), item.Details);
        var known = existing.Select(Key).ToHashSet();
        return incoming.Where(item => known.Add(Key(item))).ToArray();
    }

    // A shared time and title with different details warrants review, not automatic merging.
    public static bool HasConflictingDetails(ImportedTimelineEvent item, IEnumerable<ImportedTimelineEvent> candidates) =>
        candidates.Any(other => other.EventTime.UtcTicks == item.EventTime.UtcTicks &&
            other.Summary.Trim() == item.Summary.Trim() && other.Details != item.Details);

    public static string ExportCsv(IEnumerable<ImportedTimelineEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        var items = events.Take(MaximumEvents + 1).OrderBy(item => item.EventTime).ToArray();
        if (items.Length is < 1 or > MaximumEvents) throw new ArgumentException("Укажите 1–500 событий для экспорта.");
        // Use the JSON validator for the same field and size limits as the interchange format.
        _ = Export(items, DateTimeOffset.UnixEpoch);
        static string Cell(string value)
        {
            var trimmed = value.TrimStart();
            if ((trimmed.Length > 0 && "'=+-@".Contains(trimmed[0])) ||
                (value.Length > 0 && "\t\r\n".Contains(value[0]))) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var result = new System.Text.StringBuilder("event_time_utc,summary_escaped,details_and_source_escaped,note_saved_at_utc\n");
        foreach (var item in items)
            result.Append(Cell(item.EventTime.UtcDateTime.ToString("O", CultureInfo.InvariantCulture))).Append(',')
                .Append(Cell(item.Summary)).Append(',').Append(Cell(item.Details)).Append(',')
                .Append(Cell(item.NoteSavedAtUtc?.UtcDateTime.ToString("O", CultureInfo.InvariantCulture) ?? "")).Append('\n');
        var csv = result.ToString();
        if (System.Text.Encoding.UTF8.GetByteCount(csv) > MaximumBytes)
            throw new ArgumentException("CSV превышает лимит 1 МиБ.");
        return csv;
    }

    public static string Export(IEnumerable<ImportedTimelineEvent> events, DateTimeOffset exportedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(events);
        var items = events.Take(MaximumEvents + 1).OrderBy(item => item.EventTime).ToArray();
        if (items.Length is < 1 or > MaximumEvents) throw new ArgumentException("Укажите 1–500 событий для экспорта.");
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new
        {
            format = "astatradon-local-forensic-timeline-v1",
            exportedAtUtc = exportedAtUtc.ToUniversalTime(),
            events = items.Select(item => new { eventTimeAsEntered = item.EventTime, summary = item.Summary, detailsAndSourceReference = item.Details, noteSavedAtUtc = item.NoteSavedAtUtc }),
            limitation = "Event times and source references are researcher-entered and are not independently verified. This local export is not digitally signed."
        }, new JsonSerializerOptions { WriteIndented = true });
        _ = Parse(bytes);
        return System.Text.Encoding.UTF8.GetString(bytes);
    }

    // Accept Windows Event Viewer XML exports without resolving external entities.
    public static IReadOnlyList<ImportedTimelineEvent> ParseWindowsEvents(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is 0 or > MaximumBytes) throw new ArgumentException("Размер XML должен быть до 1 МиБ.");
        using var stream = new MemoryStream(bytes.ToArray(), writable: false);
        using var reader = System.Xml.XmlReader.Create(stream, new System.Xml.XmlReaderSettings
        {
            DtdProcessing = System.Xml.DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = MaximumBytes
        });
        var result = new List<ImportedTimelineEvent>();
        try
        {
            var document = System.Xml.Linq.XDocument.Load(reader);
            var root = document.Root ?? throw new ArgumentException("Пустой XML.");
            System.Xml.Linq.XNamespace ns = "http://schemas.microsoft.com/win/2004/08/events/event";
            if (root.Name != ns + "Event" && root.Name != ns + "Events")
                throw new ArgumentException("Ожидается XML событий Windows.");
            var events = root.Name == ns + "Event" ? new[] { root } : root.Elements(ns + "Event").ToArray();
            if (events.Length is < 1 or > MaximumEvents) throw new ArgumentException("Ожидается 1–500 событий Windows.");
            foreach (var item in events)
            {
                var system = item.Element(ns + "System");
                var stamp = (string?)system?.Element(ns + "TimeCreated")?.Attribute("SystemTime");
                var id = (string?)system?.Element(ns + "EventID");
                var provider = (string?)system?.Element(ns + "Provider")?.Attribute("Name");
                if (stamp is null || !TryTimestamp(System.Text.Json.JsonSerializer.SerializeToElement(stamp), out var time) ||
                    !uint.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var eventId) ||
                    string.IsNullOrWhiteSpace(provider) || provider.Length > 100 || provider.Any(char.IsControl))
                    throw new ArgumentException("Некорректные поля System события Windows.");
                var record = (string?)system?.Element(ns + "EventRecordID");
                if (record is not null && !ulong.TryParse(record, NumberStyles.None, CultureInfo.InvariantCulture, out _))
                    throw new ArgumentException("Некорректный EventRecordID.");
                var channel = (string?)system?.Element(ns + "Channel");
                var computer = (string?)system?.Element(ns + "Computer");
                var level = (string?)system?.Element(ns + "Level");
                if ((channel is not null && (channel.Length is < 1 or > 128 || channel.Any(char.IsControl))) ||
                    (computer is not null && (computer.Length is < 1 or > 255 || computer.Any(char.IsControl))) ||
                    (level is not null && !byte.TryParse(level, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
                    throw new ArgumentException("Некорректные поля Channel, Computer или Level.");
                result.Add(new(time, $"Windows · {eventId} · {provider}",
                    $"Windows Event XML; Provider={provider}; EventID={eventId}; RecordID={record ?? "не указан"}; " +
                    $"Channel={channel ?? "не указан"}; Computer={computer ?? "не указан"}; Level={level ?? "не указан"}. Содержимое события исключено."));
            }
        }
        catch (System.Xml.XmlException ex) { throw new ArgumentException("Некорректный или запрещённый XML.", ex); }
        return result.OrderBy(item => item.EventTime).ToArray();
    }

    public static IReadOnlyList<ImportedTimelineEvent> ParseCsv(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is 0 or > MaximumBytes)
            throw new ArgumentException("Размер CSV должен быть от 1 байта до 1 МиБ.");
        string content;
        try { content = new System.Text.UTF8Encoding(false, true).GetString(bytes.Span).TrimStart('\uFEFF'); }
        catch (System.Text.DecoderFallbackException ex) { throw new ArgumentException("CSV должен быть в UTF-8.", ex); }
        using var parser = new Microsoft.VisualBasic.FileIO.TextFieldParser(new StringReader(content))
        {
            TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        parser.SetDelimiters(",");
        var header = parser.ReadFields();
        // Interchange format for researcher-prepared CSV. Source references remain unverified.
        if (header is not null && header.SequenceEqual(new[] { "timestamp", "summary", "source" }))
        {
            var imported = new List<ImportedTimelineEvent>();
            try
            {
                while (!parser.EndOfData)
                {
                    if (imported.Count >= MaximumEvents) throw new ArgumentException("CSV содержит более 500 событий.");
                    var fields = parser.ReadFields();
                    if (fields is null || fields.Length != 3 || !TryParseManualTime(fields[0], out var timestamp) ||
                        fields[2].Length is < 1 or > 4000 || string.IsNullOrWhiteSpace(fields[2]))
                        throw new ArgumentException("Укажите время с часовым поясом, название и источник.");
                    imported.Add(CreateManual(timestamp, fields[1], fields[2]));
                }
            }
            catch (Microsoft.VisualBasic.FileIO.MalformedLineException ex)
            { throw new ArgumentException("Некорректные кавычки в CSV.", ex); }
            if (imported.Count == 0) throw new ArgumentException("CSV не содержит событий.");
            return imported.OrderBy(item => item.EventTime).ToArray();
        }

        bool escaped = header is not null && header.SequenceEqual(new[] { "event_time_utc", "summary_escaped", "details_and_source_escaped", "note_saved_at_utc" });
        if (!escaped && (header is null || !header.SequenceEqual(new[] { "event_time_utc", "summary", "details_and_source", "note_saved_at_utc" })))
            throw new ArgumentException("Заголовок CSV не соответствует формату ASTAT.");
        static string DecodeCell(string value)
        {
            if (!value.StartsWith('\'')) return value;
            var original = value[1..];
            var trimmed = original.TrimStart();
            return (trimmed.Length > 0 && "'=+-@".Contains(trimmed[0])) ||
                (original.Length > 0 && "\t\r\n".Contains(original[0])) ? original : value;
        }
        var result = new List<ImportedTimelineEvent>();
        try
        {
            while (!parser.EndOfData)
            {
                if (result.Count >= MaximumEvents) throw new ArgumentException("CSV содержит более 500 событий.");
                var fields = parser.ReadFields();
                if (fields is null || fields.Length != 4 ||
                    !DateTimeOffset.TryParseExact(fields[0], "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ||
                    time.Offset != TimeSpan.Zero)
                    throw new ArgumentException("Некорректная дата или число столбцов CSV.");
                DateTimeOffset? saved = null;
                if (fields[3].Length != 0)
                {
                    if (!DateTimeOffset.TryParseExact(fields[3], "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out var stamp) ||
                        stamp.Offset != TimeSpan.Zero) throw new ArgumentException("Некорректное время сохранения CSV.");
                    saved = stamp;
                }
                var rawTitle = escaped ? DecodeCell(fields[1]) : fields[1];
                var title = rawTitle.Trim();
                var details = escaped ? DecodeCell(fields[2]) : fields[2];
                if (title.Length is < 1 or > 160 || title.Any(char.IsControl) || details.Length > 4000 ||
                    AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(rawTitle) ||
                    AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(details) || time == default)
                    throw new ArgumentException("Некорректное название или описание CSV.");
                result.Add(new(time, title, details, saved));
            }
        }
        catch (Microsoft.VisualBasic.FileIO.MalformedLineException ex)
        { throw new ArgumentException("Некорректные кавычки в CSV.", ex); }
        if (result.Count == 0) throw new ArgumentException("CSV не содержит событий.");
        return result.OrderBy(item => item.EventTime).ToArray();
    }

    private static bool TryTimestamp(JsonElement value, out DateTimeOffset timestamp)
    {
        timestamp = default;
        if (value.ValueKind != JsonValueKind.String) return false;
        var text = value.GetString() ?? "";
        // Require an explicit zone so importing on another workstation preserves the instant.
        bool explicitZone = text.EndsWith("Z", StringComparison.OrdinalIgnoreCase) ||
            (text.Length >= 6 && (text[^6] == '+' || text[^6] == '-') && text[^3] == ':');
        return explicitZone && value.TryGetDateTimeOffset(out timestamp);
    }

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new ArgumentException("Повторяющееся поле JSON временной шкалы.");
                RejectDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) RejectDuplicateProperties(item);
    }

    public static IReadOnlyList<ImportedTimelineEvent> Parse(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is 0 or > MaximumBytes)
            throw new ArgumentException("Размер JSON должен быть от 1 байта до 1 МиБ.");
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 12 });
        var root = document.RootElement;
        RejectDuplicateProperties(root);
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("format", out var format) || format.ValueKind != JsonValueKind.String ||
            format.GetString() != "astatradon-local-forensic-timeline-v1" ||
            !root.TryGetProperty("events", out var events) || events.ValueKind != JsonValueKind.Array ||
            events.GetArrayLength() is < 1 or > MaximumEvents)
            throw new ArgumentException("Ожидается временная шкала ASTAT с 1–500 событиями.");
        var result = new List<ImportedTimelineEvent>();
        foreach (var item in events.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object ||
                !item.TryGetProperty("eventTimeAsEntered", out var time) || time.ValueKind != JsonValueKind.String ||
                !TryTimestamp(time, out var timestamp) ||
                !item.TryGetProperty("summary", out var summary) || summary.ValueKind != JsonValueKind.String ||
                !item.TryGetProperty("detailsAndSourceReference", out var details) || details.ValueKind != JsonValueKind.String)
                throw new ArgumentException("Событие содержит неверную дату или поля.");
            var rawTitle = summary.GetString() ?? "";
            var title = rawTitle.Trim();
            var content = details.GetString() ?? "";
            if (title.Length is < 1 or > 160 || title.Any(char.IsControl) || content.Length > 4000 ||
                AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(rawTitle) ||
                AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(content) || timestamp == default)
                throw new ArgumentException("Название или описание события превышает лимит либо содержит недопустимые символы.");
            DateTimeOffset? savedAt = null;
            if (item.TryGetProperty("noteSavedAtUtc", out var saved) && saved.ValueKind != JsonValueKind.Null)
            {
                if (saved.ValueKind != JsonValueKind.String || !TryTimestamp(saved, out var parsed))
                    throw new ArgumentException("Некорректное время сохранения заметки.");
                savedAt = parsed.ToUniversalTime();
            }
            result.Add(new(timestamp, title, content, savedAt));
        }
        return result.OrderBy(item => item.EventTime).ToArray();
    }
}
