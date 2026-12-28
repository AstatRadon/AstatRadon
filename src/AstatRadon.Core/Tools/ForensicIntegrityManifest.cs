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

    private static bool ValidHash(string? value) => value is { Length: 64 } && value.All(Uri.IsHexDigit);
}
