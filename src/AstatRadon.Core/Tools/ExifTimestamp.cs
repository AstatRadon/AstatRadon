using System.Globalization;

namespace AstatRadon.Core.Tools;

public sealed record ExifTimestamp(string Tag, string Original, string? LocalTime, DateTimeOffset? InstantUtc, string? Warning);

public static class ExifTimestampReader
{
    // EXIF dates without an explicit offset must remain local, never assumed to be UTC.
    public static ExifTimestamp[] Read(IReadOnlyDictionary<string, string> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var results = new List<ExifTimestamp>();
        foreach (var (dateTag, offsetTag, fractionTag) in new[]
                 { ("0132", "9010", "9290"), ("9003", "9011", "9291"), ("9004", "9012", "9292") })
        {
            if (!fields.TryGetValue(dateTag, out var raw)) continue;
            if (!DateTime.TryParseExact(raw, "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date))
            {
                results.Add(new(dateTag, raw, null, null, "Invalid EXIF date"));
                continue;
            }
            string local = date.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
            string? warning = null;
            if (fields.TryGetValue(fractionTag, out var fraction))
            {
                if (fraction.Length is >= 1 and <= 7 && fraction.All(c => c is >= '0' and <= '9'))
                {
                    date = date.AddTicks(long.Parse(fraction.PadRight(7, '0'), CultureInfo.InvariantCulture));
                    local += "." + fraction;
                }
                else warning = "Invalid EXIF subsecond value";
            }
            DateTimeOffset? instant = null;
            if (fields.TryGetValue(offsetTag, out var offset))
            {
                if (offset.Length == 6 && (offset[0] is '+' or '-') && offset[3] == ':' &&
                    int.TryParse(offset.AsSpan(1, 2), NumberStyles.None, CultureInfo.InvariantCulture, out int hours) &&
                    int.TryParse(offset.AsSpan(4, 2), NumberStyles.None, CultureInfo.InvariantCulture, out int minutes) &&
                    hours <= 14 && minutes < 60 && (hours < 14 || minutes == 0))
                {
                    var delta = TimeSpan.FromMinutes((hours * 60 + minutes) * (offset[0] == '-' ? -1 : 1));
                    try { instant = new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Unspecified), delta).ToUniversalTime(); }
                    catch (ArgumentException) { warning = "EXIF timestamp outside supported range"; }
                }
                else warning = "Invalid EXIF offset";
            }
            results.Add(new(dateTag, raw, local, instant, warning));
        }
        return results.ToArray();
    }
}
