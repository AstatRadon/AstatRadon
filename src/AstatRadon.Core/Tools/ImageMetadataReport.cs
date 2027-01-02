using System.Security.Cryptography;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record ImageMetadataReport(int SchemaVersion, string Format, long Bytes,
    string Sha256, int? Width, int? Height, int? CrcErrors,
    string[] MetadataBlocks, string[] Warnings, string Summary)
{
    public byte? BitDepth { get; init; }
    public byte? ColorType { get; init; }
    public int? ChunkCount { get; init; }
    public bool? HasEnd { get; init; }
    public int? TrailingBytes { get; init; }
    public PngTextKeyword[] TextKeywords { get; init; } = [];
    public PngTextValue[] TextValues { get; init; } = [];
    public PngMetadataChunk[] MetadataLocations { get; init; } = [];

    public ExifTimestamp[] ExifTimestamps { get; init; } = [];
    public IReadOnlyDictionary<string, string> ExifFields { get; init; } = new Dictionary<string, string>();

    public const int MaximumBytes = 20 * 1024 * 1024;

    public static ImageMetadataReport Inspect(string name, byte[] bytes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        cancellationToken.ThrowIfCancellationRequested();
        if (bytes.Length == 0 || bytes.Length > MaximumBytes)
            throw new InvalidDataException("Image exceeds the supported size.");
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int offset = 0; offset < bytes.Length; offset += 65536)
        {
            cancellationToken.ThrowIfCancellationRequested();
            digest.AppendData(bytes, offset, Math.Min(65536, bytes.Length - offset));
        }
        cancellationToken.ThrowIfCancellationRequested();
        var hash = Convert.ToHexString(digest.GetHashAndReset());
        if (bytes.AsSpan().StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
        {
            var png = PngStructureInspector.Inspect(bytes, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            return new(1, "PNG", bytes.Length, hash, png.Width, png.Height, png.CrcErrors,
                png.MetadataChunks.ToArray(), png.StructureWarnings.ToArray(), "")
            {
                BitDepth = png.BitDepth, ColorType = png.ColorType, ChunkCount = png.ChunkCount,
                HasEnd = png.HasEnd, TrailingBytes = png.TrailingBytes,
                MetadataLocations = png.MetadataLocations.ToArray(), TextKeywords = png.TextKeywords.ToArray(), TextValues = png.TextValues.ToArray()
            };
        }
        var dimensions = JpegExifInspector.ReadFrameDimensions(bytes);
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        var summary = JpegExifInspector.InspectJpegExif("image", bytes, fields);
        cancellationToken.ThrowIfCancellationRequested();
        return new(1, "JPEG", bytes.Length, hash, dimensions?.Width, dimensions?.Height, null,
            [], [], summary) { ExifFields = fields, ExifTimestamps = ExifTimestampReader.Read(fields) };
    }

    /// <summary>Compares an exported report with a fresh inspection of the supplied image.</summary>
    public static bool VerifyJson(string json, byte[] image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(json);
        ArgumentNullException.ThrowIfNull(image);
        cancellationToken.ThrowIfCancellationRequested();
        if (json.Length is 0 or > 1_000_000) throw new InvalidDataException("Invalid report size.");
        using var supplied = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 12 });
        if (supplied.RootElement.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(supplied.RootElement))
            throw new InvalidDataException("Invalid report structure.");
        var expected = Inspect("image", image, cancellationToken).ExportJson();
        using var canonical = JsonDocument.Parse(expected);
        cancellationToken.ThrowIfCancellationRequested();
        return JsonElement.DeepEquals(supplied.RootElement, canonical.RootElement);
    }

    public string ExportJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
}
