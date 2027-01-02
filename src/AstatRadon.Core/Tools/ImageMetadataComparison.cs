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
                ["PNG bit depth"] = report.BitDepth?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "",
                ["PNG color type"] = report.ColorType?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "",
                ["PNG end marker"] = report.HasEnd?.ToString() ?? "",
                ["PNG trailing bytes"] = report.TrailingBytes?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? ""
            };
            for (int i = 0; i < report.MetadataBlocks.Length; i++)
                fields[$"PNG block {i + 1}"] = report.MetadataBlocks[i];
            for (int i = 0; i < report.TextKeywords.Length; i++)
            {
                var keyword = report.TextKeywords[i];
                fields[$"PNG text {i + 1} type"] = keyword.Type;
                fields[$"PNG text {i + 1} keyword"] = keyword.Keyword ?? "";
                fields[$"PNG text {i + 1} valid"] = keyword.Valid.ToString();
            }
            for (int i = 0; i < report.TextValues.Length; i++)
            {
                var value = report.TextValues[i];
                fields[$"PNG text value {i + 1}"] = value.Text ?? "";
                fields[$"PNG text warning {i + 1}"] = value.Warning ?? "";
                fields[$"PNG text CRC {i + 1}"] = value.CrcValid?.ToString() ?? "";
            }
            foreach (var warning in report.Warnings) fields["Warning: " + warning] = "present";
            foreach (var timestamp in report.ExifTimestamps)
            {
                fields["EXIF local time " + timestamp.Tag] = timestamp.LocalTime ?? "";
                fields["EXIF UTC " + timestamp.Tag] = timestamp.InstantUtc?.ToString("O", System.Globalization.CultureInfo.InvariantCulture) ?? "";
                fields["EXIF time warning " + timestamp.Tag] = timestamp.Warning ?? "";
            }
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

    public static bool VerifyJson(string json, byte[] previous, byte[] current, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(json);
        cancellation.ThrowIfCancellationRequested();
        if (json.Length is 0 or > 1_000_000) throw new InvalidDataException("Invalid report size.");
        using var supplied = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 12 });
        if (supplied.RootElement.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(supplied.RootElement))
            throw new InvalidDataException("Invalid report structure.");
        using var expected = JsonDocument.Parse(Compare(previous, current, cancellation).ExportJson());
        cancellation.ThrowIfCancellationRequested();
        return JsonElement.DeepEquals(supplied.RootElement, expected.RootElement);
    }

    public string ExportJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
}
