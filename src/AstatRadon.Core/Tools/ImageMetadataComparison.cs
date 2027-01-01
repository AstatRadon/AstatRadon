using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ImageMetadataChange(string Field, string? Before, string? After);
public sealed record ImageMetadataComparison(int SchemaVersion, string PreviousSha256,
    string CurrentSha256, bool SameBytes, ImageMetadataChange[] Changes)
{
    public static ImageMetadataComparison Compare(byte[] previous, byte[] current, CancellationToken cancellation = default)
    {
        var before = ImageMetadataReport.Inspect("image", previous, cancellation);
        var after = ImageMetadataReport.Inspect("image", current, cancellation);
        static SortedDictionary<string, string> Fields(ImageMetadataReport report)
        {
            var fields = new SortedDictionary<string, string>(StringComparer.Ordinal)
            {
                ["Format"] = report.Format,
                ["Width"] = report.Width?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "",
                ["Height"] = report.Height?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "",
                ["CRC errors"] = report.CrcErrors?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "",
                ["PNG blocks"] = string.Join(",", report.MetadataBlocks),
                ["PNG keywords"] = string.Join("|", report.TextKeywords.Select(k => k.Type + ":" + k.Keyword))
            };
            foreach (var field in report.ExifFields) fields["EXIF " + field.Key] = field.Value;
            return fields;
        }
        var a = Fields(before);
        var b = Fields(after);
        var changes = a.Keys.Union(b.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal)
            .Select(key => new ImageMetadataChange(key, a.GetValueOrDefault(key), b.GetValueOrDefault(key)))
            .Where(change => change.Before != change.After).ToArray();
        cancellation.ThrowIfCancellationRequested();
        return new(1, before.Sha256, after.Sha256, before.Sha256 == after.Sha256, changes);
    }

    public string ExportJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
}
