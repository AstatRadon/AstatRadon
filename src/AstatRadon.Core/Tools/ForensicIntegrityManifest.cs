using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Local unsigned inventory of independently compared files.</summary>
public static class ForensicIntegrityManifest
{
    public static string Export(string fileName, ForensicIntegrityResult result, DateTimeOffset checkedAt)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 255 || fileName.Any(char.IsControl) ||
            fileName.Contains('/') || fileName.Contains('\\') || fileName is "." or ".." ||
            result.BytesRead < 0 || result.BytesRead > ForensicIntegrityComparison.MaximumBytes ||
            !ValidHash(result.ExpectedSha256) || !ValidHash(result.ActualSha256))
            throw new ArgumentException("Некорректные данные проверки.");
        var matches = string.Equals(result.ExpectedSha256, result.ActualSha256, StringComparison.OrdinalIgnoreCase);
        if (matches != result.Matches) throw new ArgumentException("Противоречивый результат проверки.");
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-integrity-check-v1",
            checkedAtUtc = checkedAt.ToUniversalTime(),
            fileName,
            bytes = result.BytesRead,
            expectedSha256 = result.ExpectedSha256.ToUpperInvariant(),
            actualSha256 = result.ActualSha256.ToUpperInvariant(),
            matches,
            limitation = "Unsigned local record. Reference provenance and chain of custody require independent verification."
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public static (string FileName, ForensicIntegrityResult Result, DateTimeOffset CheckedAtUtc) Parse(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is < 1 or > 16384) throw new ArgumentException("Некорректный размер отчёта.");
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 4 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new ArgumentException("Ожидается объект отчёта.");
            string[] fields = ["format", "checkedAtUtc", "fileName", "bytes", "expectedSha256", "actualSha256", "matches", "limitation"];
            var properties = root.EnumerateObject().Select(p => p.Name).ToArray();
            if (properties.Length != fields.Length || properties.Distinct(StringComparer.Ordinal).Count() != fields.Length ||
                properties.Except(fields, StringComparer.Ordinal).Any())
                throw new ArgumentException("Некорректные поля отчёта.");
            if (root.GetProperty("format").GetString() != "astatradon-integrity-check-v1" ||
                !root.GetProperty("checkedAtUtc").TryGetDateTimeOffset(out var time))
                throw new ArgumentException("Некорректный формат или время отчёта.");
            var name = root.GetProperty("fileName").GetString() ?? "";
            var result = new ForensicIntegrityResult(root.GetProperty("bytes").GetInt64(),
                root.GetProperty("expectedSha256").GetString() ?? "", root.GetProperty("actualSha256").GetString() ?? "",
                root.GetProperty("matches").GetBoolean());
            if (root.GetProperty("limitation").ValueKind != JsonValueKind.String)
                throw new ArgumentException("Некорректное описание ограничений.");
            _ = Export(name, result, time);
            return (name, result, time.ToUniversalTime());
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException)
        {
            throw new ArgumentException("Некорректный отчёт целостности.", ex);
        }
    }
    private static bool ValidHash(string? value) => value is { Length: 64 } && value.All(Uri.IsHexDigit);
}
