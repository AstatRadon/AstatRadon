namespace AstatRadon.Core.Tools;

public static class ImageExifTimeline
{
    // Only timestamps with explicit offsets can be represented as timeline instants.
    public static ImportedTimelineEvent[] Create(ImageMetadataReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return report.ExifTimestamps
            .Where(t => t.InstantUtc.HasValue && t.Warning is null)
            .Select(t => new ImportedTimelineEvent(t.InstantUtc!.Value.ToUniversalTime(),
                $"EXIF {t.Tag}",
                $"Image SHA-256: {report.Sha256}\nEXIF tag: {t.Tag}\nLocal time as recorded: {t.LocalTime}\nTimestamp is unverified metadata."))
            .ToArray();
    }
}
