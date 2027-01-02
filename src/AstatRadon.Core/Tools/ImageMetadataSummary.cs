using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Allowlisted structural fields for sharing. Free text and metadata are excluded.</summary>
public sealed record ImageMetadataSummary(int SchemaVersion, string Format, long Bytes,
    string Sha256, int? Width, int? Height, int? CrcErrors, int WarningCount,
    int TextBlockCount, int ExifFieldCount)
{
    public static ImageMetadataSummary FromReport(ImageMetadataReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return new(1, report.Format is "PNG" or "JPEG" ? report.Format : "unknown",
            report.Bytes, report.Sha256, report.Width, report.Height, report.CrcErrors,
            report.Warnings.Length, report.TextValues.Length, report.ExifFields.Count);
    }

    public string ExportJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
}
