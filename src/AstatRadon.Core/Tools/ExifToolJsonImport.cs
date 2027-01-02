using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ExifToolImportedImage(string? Format, int? Width, int? Height, string? RecordedDate,
    int OmittedFields, bool HasReportedWarning);

/// <summary>Reads selected fields from a locally supplied ExifTool JSON export.</summary>
public static class ExifToolJsonImport
{
    public const int MaximumBytes = 1_048_576;
    public const int MaximumImages = 100;

    public static IReadOnlyList<ExifToolImportedImage> Parse(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is < 1 or > MaximumBytes) throw new ArgumentException("JSON должен быть до 1 МиБ.");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 12 });
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() is < 1 or > MaximumImages ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root))
            throw new ArgumentException("Ожидается массив ExifTool из 1–100 записей без повторных полей.");
        var result = new List<ExifToolImportedImage>();
        foreach (var item in root.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) throw new ArgumentException("Некорректная запись ExifTool.");
            string? format = null, date = null;
            int? width = null, height = null;
            int omitted = 0;
            bool warning = false;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in item.EnumerateObject())
            {
                var key = property.Name;
                // ExifTool -G prefixes tags with their group name.
                var separator = key.LastIndexOf(':');
                var tag = separator >= 0 ? key[(separator + 1)..] : key;
                if (tag is "FileType" or "ImageWidth" or "ImageHeight" or "DateTimeOriginal")
                    if (!seen.Add(tag)) throw new ArgumentException("Неоднозначные поля ExifTool.");
                if (key == "Warning" || key.EndsWith(":Warning", StringComparison.Ordinal)) { warning = true; continue; }
                if (tag == "FileType" && property.Value.ValueKind == JsonValueKind.String)
                {
                    var value = property.Value.GetString();
                    format = value is "JPEG" or "PNG" or "TIFF" or "WEBP" or "HEIC" ? value : "unknown";
                }
                else if (tag is "ImageWidth" or "ImageHeight")
                {
                    if (property.Value.ValueKind != JsonValueKind.Number || !property.Value.TryGetInt32(out int n) || n is < 1 or > 1000000)
                        throw new ArgumentException("Некорректный размер изображения.");
                    if (tag == "ImageWidth") width = n; else height = n;
                }
                else if (tag == "DateTimeOriginal" && property.Value.ValueKind == JsonValueKind.String)
                {
                    var value = property.Value.GetString() ?? "";
                    if (value.Length == 19 && DateTime.TryParseExact(value, "yyyy:MM:dd HH:mm:ss",
                        System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _))
                        date = value;
                }
                else omitted++;
            }
            result.Add(new(format, width, height, date, omitted, warning));
        }
        return result;
    }
}
