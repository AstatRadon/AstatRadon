using System.Buffers.Binary;
using System.Text;

namespace AstatRadon.Core.Tools;

public sealed record PngStructure(int Width, int Height, byte BitDepth, byte ColorType,
    int ChunkCount, int CrcErrors, IReadOnlyList<string> MetadataChunks, bool HasEnd, int TrailingBytes)
{
    public IReadOnlyList<string> StructureWarnings { get; init; } = [];
    public IReadOnlyList<PngMetadataChunk> MetadataLocations { get; init; } = [];
    public IReadOnlyList<PngTextKeyword> TextKeywords { get; init; } = [];
    public IReadOnlyList<PngTextValue> TextValues { get; init; } = [];
}
public sealed record PngMetadataChunk(string Type, int Offset, int DataLength, bool CrcValid);
public sealed record PngTextKeyword(string Type, int Offset, string? Keyword, bool Valid);

/// <summary>Inspects PNG container structure without decompressing or executing content.</summary>
public static class PngStructureInspector
{
    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(i =>
    {
        uint value = (uint)i;
        for (int bit = 0; bit < 8; bit++) value = (value >> 1) ^ ((value & 1) != 0 ? 0xedb88320u : 0u);
        return value;
    }).ToArray();

    public static PngStructure Inspect(ReadOnlySpan<byte> bytes, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (bytes.Length < 8 || !bytes[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
            throw new ArgumentException("Ожидается PNG.");
        int position = 8, count = 0, errors = 0, width = 0, height = 0;
        byte depth = 0, color = 0;
        bool end = false, imageData = false, imageDataEnded = false, palette = false;
        var warnings = new HashSet<string>(StringComparer.Ordinal);
        var metadata = new HashSet<string>(StringComparer.Ordinal);
        var locations = new List<PngMetadataChunk>();
        var keywords = new List<PngTextKeyword>();
        var values = new List<PngTextValue>();
        int textBudget = 1024 * 1024;
        while (position < bytes.Length)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (++count > 10000 || bytes.Length - position < 12)
                throw new InvalidDataException("Слишком много или обрезанные блоки PNG.");
            uint length = BinaryPrimitives.ReadUInt32BigEndian(bytes.Slice(position, 4));
            if (length > bytes.Length - position - 12) throw new InvalidDataException("Некорректная длина блока PNG.");
            var typeBytes = bytes.Slice(position + 4, 4);
            foreach (byte b in typeBytes)
                if (b is not (>= 65 and <= 90) and not (>= 97 and <= 122))
                    throw new InvalidDataException("Некорректный тип блока PNG.");
            string type = Encoding.ASCII.GetString(typeBytes);
            int size = (int)length;
            if (count == 1)
            {
                if (type != "IHDR" || size != 13) throw new InvalidDataException("Отсутствует корректный IHDR.");
                uint w = BinaryPrimitives.ReadUInt32BigEndian(bytes.Slice(position + 8, 4));
                uint h = BinaryPrimitives.ReadUInt32BigEndian(bytes.Slice(position + 12, 4));
                if (w == 0 || h == 0 || w > int.MaxValue || h > int.MaxValue) throw new InvalidDataException("Некорректный размер PNG.");
                width = (int)w; height = (int)h; depth = bytes[position + 16]; color = bytes[position + 17];
                bool validDepth = color switch
                {
                    0 => depth is 1 or 2 or 4 or 8 or 16,
                    2 or 4 or 6 => depth is 8 or 16,
                    3 => depth is 1 or 2 or 4 or 8,
                    _ => false
                };
                if (!validDepth) warnings.Add("Недопустимое сочетание типа цвета и глубины.");
                if (bytes[position + 18] != 0 || bytes[position + 19] != 0 || bytes[position + 20] > 1)
                    warnings.Add("Неизвестный метод сжатия, фильтрации или чересстрочной развёртки.");
            }
            else if (type == "IHDR") throw new InvalidDataException("Повторный IHDR.");
            if (type == "IDAT")
            {
                if (imageDataEnded) warnings.Add("Блоки IDAT не идут подряд.");
                imageData = true;
            }
            else if (imageData) imageDataEnded = true;
            if (type == "PLTE")
            {
                if (palette || imageData || size == 0 || size > 768 || size % 3 != 0 || color is 0 or 4)
                    warnings.Add("Некорректная палитра PLTE.");
                if (color == 3 && depth <= 8 && size / 3 > (1 << depth))
                    warnings.Add("Палитра PLTE превышает диапазон глубины цвета.");
                palette = true;
            }
            if ((typeBytes[2] & 32) != 0) warnings.Add("Установлен зарезервированный бит типа блока.");
            if ((typeBytes[0] & 32) == 0 && type is not ("IHDR" or "PLTE" or "IDAT" or "IEND"))
                warnings.Add("Неизвестный критический блок: " + type);
            uint crc = uint.MaxValue;
            var crcBytes = bytes.Slice(position + 4, size + 4);
            for (int i = 0; i < crcBytes.Length; i++)
            {
                if ((i & 0x3fff) == 0) cancellationToken.ThrowIfCancellationRequested();
                crc = CrcTable[(crc ^ crcBytes[i]) & 255] ^ (crc >> 8);
            }
            bool crcValid = ~crc == BinaryPrimitives.ReadUInt32BigEndian(bytes.Slice(position + 8 + size, 4));
            if (!crcValid) errors++;
            if (type is "tEXt" or "zTXt" or "iTXt" or "eXIf" or "tIME")
            {
                metadata.Add(type);
                locations.Add(new(type, position, size, crcValid));
            }
            if (type is "tEXt" or "zTXt" or "iTXt")
            {
                var payload = bytes.Slice(position + 8, size);
                int separator = payload[..Math.Min(payload.Length, 80)].IndexOf((byte)0);
                bool valid = separator is >= 1 and <= 79;
                if (valid)
                {
                    var keyword = payload[..separator];
                    valid = keyword[0] != 32 && keyword[^1] != 32;
                    for (int i = 0; i < keyword.Length; i++)
                        if (keyword[i] < 32 || keyword[i] is >= 127 and <= 160 ||
                            (i > 0 && keyword[i] == 32 && keyword[i - 1] == 32)) valid = false;
                }
                keywords.Add(new(type, position, valid ? Encoding.Latin1.GetString(payload[..separator]) : null, valid));
                if (values.Count >= 128 || textBudget <= 0)
                    warnings.Add("Превышен общий лимит текстовых блоков PNG.");
                else
                {
                    var value = PngTextReader.Read(type, position, payload, cancellationToken);
                    int valueSize = value.Text is null ? 0 : Encoding.UTF8.GetByteCount(value.Text);
                    if (valueSize > textBudget)
                    {
                        value = new(type, position, null, "Превышен общий лимит текста.");
                        textBudget = 0;
                    }
                    else textBudget -= valueSize;
                    values.Add(value with { CrcValid = crcValid });
                }
                if (!valid) warnings.Add("Некорректный ключ текстового блока PNG.");
            }
            position += size + 12;
            if (type == "IEND")
            {
                if (size != 0) throw new InvalidDataException("Некорректный IEND.");
                end = true; break;
            }
        }
        if (!imageData) warnings.Add("Блоки данных изображения IDAT отсутствуют.");
        if (color == 3 && !palette) warnings.Add("Для индексированного цвета отсутствует PLTE.");
        if (!end) warnings.Add("IEND отсутствует.");
        if (end && position < bytes.Length) warnings.Add("После IEND обнаружены дополнительные данные.");
        return new(width, height, depth, color, count, errors, metadata.Order(StringComparer.Ordinal).ToArray(), end, bytes.Length - position)
        { StructureWarnings = warnings.Order(StringComparer.Ordinal).ToArray(), MetadataLocations = locations, TextKeywords = keywords, TextValues = values };
    }
}
