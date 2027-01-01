using System.Globalization;

namespace AstatRadon.Core.Tools;

public static class VaultReviewDate
{
    // Preserve the original instant when only the reason or hold changes.
    public static DateTimeOffset Resolve(string date, DateTimeOffset? original, TimeZoneInfo zone)
    {
        if (!DateTime.TryParseExact(date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var day))
            throw new ArgumentException("Укажите дату в формате ГГГГ-ММ-ДД.");
        if (original.HasValue && TimeZoneInfo.ConvertTime(original.Value, zone).Date == day.Date)
            return original.Value.ToUniversalTime();
        day = DateTime.SpecifyKind(day, DateTimeKind.Unspecified);
        if (zone.IsInvalidTime(day) || zone.IsAmbiguousTime(day))
            throw new ArgumentException("Полночь выбранной даты неоднозначна в местном часовом поясе.");
        return new DateTimeOffset(day, zone.GetUtcOffset(day)).ToUniversalTime();
    }
}
