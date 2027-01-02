using System.Globalization;
using System.Text;

namespace AstatRadon.Core.Diagnostics;

public static class ReportTimelineCsv
{
    public static string Export(IEnumerable<ReportTimelineEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var rows = entries.Take(10001).ToArray();
        if (rows.Length > 10000) throw new ArgumentException("Слишком много событий.");
        static bool HasUnsafeField(string value) => ReportPreflight.HasUnsafeText(value) ||
            value.Contains((char)0x85) || value.Contains((char)0x2028) || value.Contains((char)0x2029) ||
            value.Contains((char)13) || value.Contains((char)10) || value.Contains((char)9);
        static string Cell(string value)
        {
            var trimmed = value.TrimStart();
            if ((trimmed.Length > 0 && "'=+-@".Contains(trimmed[0])) ||
                (value.Length > 0 && "\t\r\n".Contains(value[0]))) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var result = new StringBuilder("time_utc,kind,id,label\n");
        if (rows.Any(row => row is null || row.Kind is null || row.Id is null || row.Label is null || HasUnsafeField(row.Kind) || HasUnsafeField(row.Id) || HasUnsafeField(row.Label) ||
            (long)row.Kind.Length + row.Id.Length + row.Label.Length > 4_000_000))
            throw new ArgumentException("Некорректное или слишком длинное событие.");
        foreach (var row in ReportTimeline.Order(rows))
        {
            result.Append(Cell(row.Time.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture))).Append(',')
                .Append(Cell(row.Kind)).Append(',').Append(Cell(row.Id)).Append(',').Append(Cell(row.Label)).Append('\n');
            if (result.Length > 4_000_000) throw new ArgumentException("CSV превышает допустимый размер 4 МБ.");
        }
        var output = result.ToString();
        if (Encoding.UTF8.GetByteCount(output) > 4_000_000) throw new ArgumentException("CSV превышает допустимый размер 4 МБ.");
        return output;
    }
}