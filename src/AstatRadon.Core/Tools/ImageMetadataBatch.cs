using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Ordered, privacy-limited inventory of locally inspected images.</summary>
public static class ImageMetadataBatch
{
    public const int MaximumImages = 20;

    public static string Export(IEnumerable<ImageMetadataSummary> summaries)
    {
        ArgumentNullException.ThrowIfNull(summaries);
        var items = summaries.Take(MaximumImages + 1).ToArray();
        if (items.Length is < 1 or > MaximumImages || items.Any(s => s is null ||
            s.SchemaVersion != 1 || s.Format is not ("PNG" or "JPEG" or "unknown") ||
            s.Bytes is < 1 or > ImageMetadataReport.MaximumBytes ||
            s.Sha256 is not { Length: 64 } || !s.Sha256.All(Uri.IsHexDigit) ||
            s.Width is <= 0 || s.Height is <= 0 || s.CrcErrors is < 0 ||
            s.WarningCount < 0 || s.TextBlockCount < 0 || s.ExifFieldCount < 0))
            throw new ArgumentException("Некорректная сводка изображений.");
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-image-batch-v1",
            images = items.Select((summary, index) => new { index = index + 1, summary }),
            limitation = "Unsigned local inventory. Metadata is unverified. Filenames and free text are excluded."
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public sealed record Change(string Sha256, int PreviousCount, int CurrentCount);

    // Compare content inventories as multisets, retaining duplicate counts.
    public static IReadOnlyList<Change> Compare(IEnumerable<ImageMetadataSummary> previous,
        IEnumerable<ImageMetadataSummary> current)
    {
        ArgumentNullException.ThrowIfNull(previous);
        ArgumentNullException.ThrowIfNull(current);
        var a = previous.Take(MaximumImages + 1).ToArray();
        var b = current.Take(MaximumImages + 1).ToArray();
        _ = Export(a);
        _ = Export(b);
        var first = a.GroupBy(s => s.Sha256.ToUpperInvariant()).ToDictionary(g => g.Key, g => g.Count());
        var second = b.GroupBy(s => s.Sha256.ToUpperInvariant()).ToDictionary(g => g.Key, g => g.Count());
        return first.Keys.Union(second.Keys).Order(StringComparer.Ordinal)
            .Select(hash => new Change(hash, first.GetValueOrDefault(hash), second.GetValueOrDefault(hash)))
            .Where(change => change.PreviousCount != change.CurrentCount).ToArray();
    }

    public static string ExportComparison(IEnumerable<ImageMetadataSummary> previous,
        IEnumerable<ImageMetadataSummary> current)
    {
        ArgumentNullException.ThrowIfNull(previous);
        ArgumentNullException.ThrowIfNull(current);
        var a = previous.Take(MaximumImages + 1).ToArray();
        var b = current.Take(MaximumImages + 1).ToArray();
        var changes = Compare(a, b);
        static string HashInventory(ImageMetadataSummary[] items) =>
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(Export(items))));
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-image-comparison-v1",
            previousInventorySha256 = HashInventory(a),
            currentInventorySha256 = HashInventory(b),
            previousCount = a.Length,
            currentCount = b.Length,
            changes,
            limitation = "Unsigned local comparison. Changes count identical file hashes; inventory fingerprints include selection order."
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public static bool VerifyComparison(string json, IEnumerable<ImageMetadataSummary> previous,
        IEnumerable<ImageMetadataSummary> current)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length is 0 or > 100_000) return false;
        try
        {
            using var supplied = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 12 });
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(supplied.RootElement)) return false;
            using var expected = JsonDocument.Parse(ExportComparison(previous, current));
            return JsonElement.DeepEquals(supplied.RootElement, expected.RootElement);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException) { return false; }
    }

    public static bool Verify(string json, IEnumerable<ImageMetadataSummary> summaries)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length is 0 or > 100_000) return false;
        try
        {
            using var supplied = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 12 });
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(supplied.RootElement)) return false;
            using var expected = JsonDocument.Parse(Export(summaries));
            return JsonElement.DeepEquals(supplied.RootElement, expected.RootElement);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException) { return false; }
    }
}
