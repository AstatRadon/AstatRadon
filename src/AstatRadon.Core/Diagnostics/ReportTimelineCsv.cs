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
        static string Cell(string value)
        {
            var trimmed = value.TrimStart();
            if ((trimmed.Length > 0 && "'=+-@".Contains(trimmed[0])) ||
                (value.Length > 0 && "\t\r\n".Contains(value[0]))) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var result = new StringBuilder("time_utc,kind,id,label\n");
        foreach (var row in ReportTimeline.Order(rows))
            result.Append(Cell(row.Time.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture))).Append(',')
                .Append(Cell(row.Kind)).Append(',').Append(Cell(row.Id)).Append(',').Append(Cell(row.Label)).Append('\n');
        return result.ToString();
    }
}