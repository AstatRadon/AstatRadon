using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public sealed record EvidenceManifestEntry(string RecordId, string Name, string? ExpectedSha256, long? RecordedSizeBytes);
public sealed record EvidenceManifestDifference(string RecordId, string Description);

public static class EvidenceManifest
{
    public const string Format = "astatradon-local-evidence-manifest-v1";
    public const int MaximumBytes = 8_000_000;

    public static IReadOnlyDictionary<string, EvidenceManifestEntry> Parse(ReadOnlyMemory<byte> bytes)
    {
        if (bytes.Length is 0 or > MaximumBytes) throw new InvalidDataException("Недопустимый размер манифеста.");
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 12 });
        var root = document.RootElement;
        if (!UniqueJsonFields.AreUnique(root)) throw new InvalidDataException("Duplicate manifest fields.");
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("format", out var format) ||
            format.ValueKind != JsonValueKind.String || format.GetString() != Format ||
            !root.TryGetProperty("entries", out var entries) || entries.ValueKind != JsonValueKind.Array ||
            entries.GetArrayLength() > 10000) throw new InvalidDataException("Некорректный манифест Evidence Vault.");
        var result = new Dictionary<string, EvidenceManifestEntry>(StringComparer.Ordinal);
        foreach (var item in entries.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object ||
                !item.TryGetProperty("recordId", out var idNode) || idNode.ValueKind != JsonValueKind.String ||
                !item.TryGetProperty("name", out var nameNode) || nameNode.ValueKind != JsonValueKind.String)
                throw new InvalidDataException("Некорректная запись манифеста.");
            var id = idNode.GetString()!; var name = nameNode.GetString()!;
            if (string.IsNullOrWhiteSpace(id) || id.Length > 200 || string.IsNullOrWhiteSpace(name) || name.Length > 512)
                throw new InvalidDataException("Некорректный ID или имя записи.");
            string? hash = null;
            if (item.TryGetProperty("expectedSha256", out var hashNode) && hashNode.ValueKind != JsonValueKind.Null)
            {
                if (hashNode.ValueKind != JsonValueKind.String || hashNode.GetString() is not { Length: 64 } h || !h.All(Uri.IsHexDigit))
                    throw new InvalidDataException("Некорректная SHA-256 в манифесте.");
                hash = h.ToUpperInvariant();
            }
            long? size = null;
            if (item.TryGetProperty("recordedSizeBytes", out var sizeNode) && sizeNode.ValueKind != JsonValueKind.Null)
            {
                if (sizeNode.ValueKind != JsonValueKind.Number || !sizeNode.TryGetInt64(out var n) || n < 0)
                    throw new InvalidDataException("Некорректный размер записи.");
                size = n;
            }
            if (!result.TryAdd(id, new(id, name, hash, size))) throw new InvalidDataException("Повторный ID записи.");
        }
        return result;
    }

    public static IReadOnlyList<EvidenceManifestDifference> Compare(
        IReadOnlyDictionary<string, EvidenceManifestEntry> previous,
        IReadOnlyDictionary<string, EvidenceManifestEntry> current)
    {
        var differences = new List<EvidenceManifestDifference>();
        foreach (var (id, entry) in current.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (!previous.TryGetValue(id, out var old)) differences.Add(new(id, "Новая запись"));
            else
            {
                var fields = new List<string>();
                if (old.Name != entry.Name) fields.Add("имя");
                if (!string.Equals(old.ExpectedSha256, entry.ExpectedSha256, StringComparison.OrdinalIgnoreCase)) fields.Add("SHA-256");
                if (old.RecordedSizeBytes != entry.RecordedSizeBytes) fields.Add("размер");
                if (fields.Count > 0) differences.Add(new(id, "Изменены поля: " + string.Join(", ", fields)));
            }
        }
        foreach (var id in previous.Keys.Where(id => !current.ContainsKey(id)).Order(StringComparer.Ordinal))
            differences.Add(new(id, "Запись отсутствует"));
        return differences;
    }
}
