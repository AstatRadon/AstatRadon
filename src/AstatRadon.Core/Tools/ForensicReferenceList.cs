using System.Text;
using System.Text.Json;
using AstatRadon.Core.Diagnostics;

namespace AstatRadon.Core.Tools;

/// <summary>Imports independently supplied reference hashes. Names are labels, never filesystem paths.</summary>
public static class ForensicReferenceList
{
    public const int MaximumBytes = 131072;

    public static async Task<IReadOnlyDictionary<string, string>> ImportAsync(Stream stream, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int count;
        while ((count = await stream.ReadAsync(chunk.AsMemory(), cancellation)) != 0)
        {
            if (buffer.Length + count > MaximumBytes) throw new ArgumentException("Список эталонов превышает 128 КиБ.");
            buffer.Write(chunk, 0, count);
        }
        var bytes = buffer.ToArray();
        int offset = bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
        using var document = JsonDocument.Parse(bytes.AsMemory(offset), new JsonDocumentOptions { MaxDepth = 4 });
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(root) ||
            root.EnumerateObject().Count() != 2 || !root.TryGetProperty("format", out var format) ||
            format.ValueKind != JsonValueKind.String || format.GetString() != "astatradon-reference-list-v1" ||
            !root.TryGetProperty("files", out var files) || files.ValueKind != JsonValueKind.Array ||
            files.GetArrayLength() is < 1 or > ForensicIntegrityBatch.MaximumFiles)
            throw new ArgumentException("Некорректный список эталонов.");
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in files.EnumerateArray())
        {
            if (file.ValueKind != JsonValueKind.Object || file.EnumerateObject().Count() != 2 ||
                !file.TryGetProperty("fileName", out var nameElement) || nameElement.ValueKind != JsonValueKind.String ||
                !file.TryGetProperty("sha256", out var hashElement) || hashElement.ValueKind != JsonValueKind.String)
                throw new ArgumentException("Некорректная запись эталона.");
            var name = nameElement.GetString() ?? "";
            if (string.IsNullOrWhiteSpace(name) || name.Length > 255 || name.Any(char.IsControl) ||
                name.Contains('/') || name.Contains('\\') || name is "." or ".." ||
                !result.TryAdd(name, ForensicIntegrityComparison.ValidateReference(hashElement.GetString() ?? "").ToUpperInvariant()))
                throw new ArgumentException("Недопустимое или повторяющееся имя файла.");
        }
        return result;
    }

    public static string Export(IReadOnlyDictionary<string, string> references)
    {
        ArgumentNullException.ThrowIfNull(references);
        if (references.Count is < 1 or > ForensicIntegrityBatch.MaximumFiles)
            throw new ArgumentException("Укажите 1–100 эталонов.");
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var files = new List<object>();
        foreach (var pair in references)
        {
            var name = pair.Key;
            if (string.IsNullOrWhiteSpace(name) || name.Length > 255 || name.Any(char.IsControl) ||
                name.Contains('/') || name.Contains('\\') || name is "." or ".." || !names.Add(name))
                throw new ArgumentException("Недопустимое или повторяющееся имя файла.");
            files.Add(new { fileName = name, sha256 = ForensicIntegrityComparison.ValidateReference(pair.Value).ToUpperInvariant() });
        }
        var json = JsonSerializer.Serialize(new { format = "astatradon-reference-list-v1", files },
            new JsonSerializerOptions { WriteIndented = true });
        if (Encoding.UTF8.GetByteCount(json) > MaximumBytes)
            throw new ArgumentException("Список эталонов превышает 128 КиБ.");
        return json;
    }
}
