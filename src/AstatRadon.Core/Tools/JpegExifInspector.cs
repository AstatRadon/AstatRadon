using System.Text;

namespace AstatRadon.Core.Tools;

public static class JpegExifInspector
{
    public static (int Width, int Height)? ReadFrameDimensions(byte[] jpeg)
    {
        if (jpeg.Length < 4 || jpeg[0] != 0xff || jpeg[1] != 0xd8)
            throw new ArgumentException("Ожидается JPEG.");
        int position = 2;
        while (position < jpeg.Length)
        {
            if (jpeg[position++] != 0xff) throw new InvalidDataException("Некорректный маркер JPEG.");
            while (position < jpeg.Length && jpeg[position] == 0xff) position++;
            if (position >= jpeg.Length) throw new InvalidDataException("Обрезанный маркер JPEG.");
            int marker = jpeg[position++];
            if (marker is 0xda or 0xd9) return null;
            if (marker is 0x01 or >= 0xd0 and <= 0xd7) continue;
            if (position + 2 > jpeg.Length) throw new InvalidDataException("Обрезанный сегмент JPEG.");
            int size = (jpeg[position] << 8) | jpeg[position + 1];
            if (size < 2 || position + size > jpeg.Length) throw new InvalidDataException("Некорректная длина сегмента JPEG.");
            if (marker is >= 0xc0 and <= 0xcf && marker is not (0xc4 or 0xc8 or 0xcc))
            {
                if (size < 8) throw new InvalidDataException("Обрезанный заголовок кадра JPEG.");
                int height = (jpeg[position + 3] << 8) | jpeg[position + 4];
                int width = (jpeg[position + 5] << 8) | jpeg[position + 6];
                if (width == 0) throw new InvalidDataException("Некорректная ширина JPEG.");
                return (width, height);
            }
            position += size;
        }
        return null;
    }

    public static string InspectJpegExif(string name, byte[] jpeg, IDictionary<string, string>? metadata = null)
    {
        if (jpeg.Length < 4 || jpeg[0] != 0xFF || jpeg[1] != 0xD8) throw new ArgumentException("EXIF Inspector принимает JPEG. Исходный файл не изменяется.");
        var dimensions = ReadFrameDimensions(jpeg);
        var frame = dimensions is { } d ? $"Размер кадра JPEG: {d.Width} × {(d.Height == 0 ? "не указан" : d.Height.ToString())}\n" : "Размер кадра JPEG: не найден\n";
        var position = 2;
        while (position + 4 <= jpeg.Length)
        {
            if (jpeg[position++] != 0xFF) break;
            while (position < jpeg.Length && jpeg[position] == 0xff) position++;
            if (position >= jpeg.Length) break;
            var marker = jpeg[position++];
            if (marker is 0x01 or >= 0xd0 and <= 0xd7) continue;
            if (marker is 0xD9 or 0xDA) break;
            var size = (jpeg[position] << 8) | jpeg[position + 1];
            if (size < 2 || position + size > jpeg.Length) break;
            var start = position + 2; var payloadLength = size - 2;
            if (marker == 0xE1 && payloadLength >= 14 && Encoding.ASCII.GetString(jpeg, start, 6) == "Exif\0\0")
                return frame + ReadExifDirectory(name, jpeg, start + 6, payloadLength - 6, metadata);
            position += size;
        }
        return frame + $"Файл: {name}\nEXIF APP1: не найден\nВозможно, метаданные удалены или формат не содержит EXIF.";
    }

    private static string ReadExifDirectory(string name, byte[] bytes, int tiff, int length, IDictionary<string, string>? metadata)
    {
        var little = tiff + 2 < bytes.Length && bytes[tiff] == (byte)'I' && bytes[tiff + 1] == (byte)'I';
        if (!little && !(bytes[tiff] == (byte)'M' && bytes[tiff + 1] == (byte)'M')) throw new InvalidDataException("Некорректный TIFF byte order в EXIF.");
        var end = tiff + length;
        ushort U16(int p) { if (p < tiff || p + 2 > end) throw new InvalidDataException("EXIF offset выходит за размер файла."); return little ? (ushort)(bytes[p] | bytes[p + 1] << 8) : (ushort)(bytes[p] << 8 | bytes[p + 1]); }
        uint U32(int p) { if (p < tiff || p + 4 > end) throw new InvalidDataException("EXIF offset выходит за размер файла."); return little ? (uint)(bytes[p] | bytes[p + 1] << 8 | bytes[p + 2] << 16 | bytes[p + 3] << 24) : (uint)(bytes[p] << 24 | bytes[p + 1] << 16 | bytes[p + 2] << 8 | bytes[p + 3]); }
        if (U16(tiff + 2) != 42) throw new InvalidDataException("Неподдерживаемый EXIF TIFF header.");
        var ifdOffset = checked((int)U32(tiff + 4)); var dir = tiff + ifdOffset; var count = U16(dir);
        if (count > 512 || dir + 2L + count * 12L > end) throw new InvalidDataException("EXIF IFD имеет некорректный размер.");
        var fields = new Dictionary<ushort, string>(); var gpsPresent = false;
        uint? exifOffset = null;
        void ReadDirectory(int directory, int entries)
        {
            for (var i = 0; i < entries; i++)
            {
                var entry = directory + 2 + i * 12; var tag = U16(entry); var type = U16(entry + 2); var n = U32(entry + 4);
                if (tag == 0x8825) gpsPresent = true;
                if (tag == 0x8769 && type == 4 && n == 1) exifOffset = U32(entry + 8);
                if (tag is not (0x010F or 0x0110 or 0x0112 or 0x0131 or 0x0132 or 0x9003 or 0x9004 or
                    0x9010 or 0x9011 or 0x9012 or 0x9290 or 0x9291 or 0x9292 or 0xA002 or 0xA003)) continue;
                if (n > 2048) continue;
                var unit = type switch { 1 or 2 or 7 => 1, 3 => 2, 4 or 9 => 4, 5 or 10 => 8, _ => 0 };
                if (unit == 0) continue;
                var total = checked((int)n * unit); var data = total <= 4 ? entry + 8 : checked(tiff + (int)U32(entry + 8));
                if (data < tiff || data + total > end) continue;
                string value = type switch
                {
                    2 => new string(Encoding.ASCII.GetString(bytes, data, total).TrimEnd('\0', ' ')
                        .Select(ch => char.IsControl(ch) ? ' ' : ch).ToArray()),
                    3 => string.Join(", ", Enumerable.Range(0, Math.Min((int)n, 16)).Select(k => U16(data + k * 2))),
                    4 => string.Join(", ", Enumerable.Range(0, Math.Min((int)n, 16)).Select(k => U32(data + k * 4))),
                    _ => "данные присутствуют"
                };
                if (tag == 0x0112 && type == 3 && n == 1)
                    value += U16(data) switch
                    {
                        1 => " (обычная)", 2 => " (зеркально по горизонтали)",
                        3 => " (поворот 180°)", 4 => " (зеркально по вертикали)",
                        5 => " (транспонирование)", 6 => " (поворот 90° по часовой)",
                        7 => " (поперечное отражение)", 8 => " (поворот 270° по часовой)",
                        _ => " (неизвестное значение)"
                    };
                fields[tag] = value;
            }
        }
        ReadDirectory(dir, count);
        if (exifOffset is uint invalidOffset && invalidOffset > (uint)(length - 2))
            throw new InvalidDataException("EXIF subdirectory offset exceeds the APP1 segment.");
        if (exifOffset is uint offset)
        {
            var sub = checked(tiff + (int)offset);
            if (sub != dir)
            {
                var subCount = U16(sub);
                if (subCount > 512 || sub + 2L + subCount * 12L > end)
                    throw new InvalidDataException("Invalid EXIF subdirectory size.");
                ReadDirectory(sub, subCount);
            }
        }
        var labels = new (ushort Tag, string Label)[] { (0x010F, "Производитель"), (0x0110, "Модель"), (0x0112, "Ориентация"), (0x0131, "ПО"), (0x0132, "Дата изменения"), (0x9003, "Дата съёмки"), (0x9004, "Дата оцифровки"),
            (0x9010, "Смещение времени изменения"), (0x9011, "Смещение времени съёмки"), (0x9012, "Смещение времени оцифровки"),
            (0x9290, "Доли секунды изменения"), (0x9291, "Доли секунды съёмки"), (0x9292, "Доли секунды оцифровки"),
            (0xA002, "Ширина изображения"), (0xA003, "Высота изображения") };
        if (metadata is not null)
        {
            foreach (var label in labels)
                if (fields.TryGetValue(label.Tag, out var value)) metadata[label.Tag.ToString("X4")] = value;
            metadata["GPSPresent"] = gpsPresent ? "true" : "false";
        }
        return $"Файл: {name}\n" + string.Join("\n", labels.Where(x => fields.ContainsKey(x.Tag)).Select(x => $"{x.Label}: {fields[x.Tag]}")) + $"\nGPS-блок: {(gpsPresent ? "присутствует (координаты не показываются)" : "не найден")}\nEXIF прочитан локально; метаданные могут содержать личную информацию.";
    }

}
