using System.Buffers.Binary;
using System.Text;

namespace AstatRadon.Core.Tools;

public sealed record PngStructure(int Width, int Height, byte BitDepth, byte ColorType,
    int ChunkCount, int CrcErrors, IReadOnlyList<string> MetadataChunks, bool HasEnd, int TrailingBytes);

/// <summary>Inspects PNG container structure without decompressing or executing content.</summary>
public static class PngStructureInspector
{
    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(i =>
    {
        uint value = (uint)i;
        for (int bit = 0; bit < 8; bit++) value = (value >> 1) ^ ((value & 1) != 0 ? 0xedb88320u : 0u);
        return value;
    }).ToArray();

    public static PngStructure Inspect(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < 8 || !bytes[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
            throw new ArgumentException("Ожидается PNG.");
        int position = 8, count = 0, errors = 0, width = 0, height = 0;
        byte depth = 0, color = 0;
        bool end = false;
        var metadata = new HashSet<string>(StringComparer.Ordinal);
        while (position < bytes.Length)
        {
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
            }
            else if (type == "IHDR") throw new InvalidDataException("Повторный IHDR.");
            uint crc = uint.MaxValue;
            foreach (byte b in bytes.Slice(position + 4, size + 4))
                crc = CrcTable[(crc ^ b) & 255] ^ (crc >> 8);
            if (~crc != BinaryPrimitives.ReadUInt32BigEndian(bytes.Slice(position + 8 + size, 4))) errors++;
            if (type is "tEXt" or "zTXt" or "iTXt" or "eXIf" or "tIME") metadata.Add(type);
            position += size + 12;
            if (type == "IEND")
            {
                if (size != 0) throw new InvalidDataException("Некорректный IEND.");
                end = true; break;
            }
        }
        return new(width, height, depth, color, count, errors, metadata.Order(StringComparer.Ordinal).ToArray(), end, bytes.Length - position);
    }
}
