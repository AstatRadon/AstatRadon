using System.IO.Compression;
using System.Text;

namespace AstatRadon.Core.Tools;

public sealed record PngTextValue(string Type, int Offset, string? Text, string? Warning)
{
    public bool? CrcValid { get; init; }
}

public static class PngTextReader
{
    public const int MaximumTextBytes = 65536;
    public const int MaximumCompressedBytes = 131072;
    public const int MaximumHeaderFieldBytes = 1024;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    // Input is the data portion of an already bounds-checked PNG text chunk.
    public static PngTextValue Read(string type, int offset, ReadOnlySpan<byte> data, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        PngTextValue Invalid(string message) => new(type, offset, null, message);
        int separator = data[..Math.Min(data.Length, 80)].IndexOf((byte)0);
        if (separator is < 1 or > 79) return Invalid("Некорректный ключ текста.");
        int pos = separator + 1;
        bool compressed = false, utf8 = false;
        if (type == "zTXt")
        {
            if (pos >= data.Length || data[pos++] != 0) return Invalid("Неизвестный метод сжатия.");
            compressed = true;
        }
        else if (type == "iTXt")
        {
            utf8 = true;
            if (pos + 2 > data.Length) return Invalid("Обрезан заголовок iTXt.");
            byte flag = data[pos++], method = data[pos++];
            if (flag > 1 || method != 0) return Invalid("Некорректные параметры iTXt.");
            compressed = flag == 1;
            for (int i = 0; i < 2; i++)
            {
                int end = data.Slice(pos, Math.Min(data.Length - pos, MaximumHeaderFieldBytes + 1)).IndexOf((byte)0);
                if (end < 0) return Invalid("Обрезан заголовок iTXt.");
                if (i == 1)
                {
                    try { StrictUtf8.GetString(data.Slice(pos, end)); }
                    catch (DecoderFallbackException) { return Invalid("Некорректный перевод ключа UTF-8."); }
                }
                pos += end + 1;
            }
        }
        else if (type != "tEXt") return Invalid("Неизвестный тип текста.");
        var content = data[pos..];
        if (compressed && content.Length > MaximumCompressedBytes) return Invalid("Превышен лимит сжатого текста.");
        byte[]? expanded = null;
        if (compressed)
        {
            try
            {
                using var input = new MemoryStream(content.ToArray(), writable: false);
                using var inflater = new ZLibStream(input, CompressionMode.Decompress);
                using var output = new MemoryStream();
                var buffer = new byte[4096];
                int read;
                while ((read = inflater.Read(buffer)) != 0)
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (output.Length + read > MaximumTextBytes) return Invalid("Превышен лимит распакованного текста.");
                    output.Write(buffer, 0, read);
                }
                expanded = output.ToArray();
                content = expanded;
            }
            catch (InvalidDataException) { return Invalid("Повреждён сжатый текст."); }
            catch (IOException) { return Invalid("Не удалось прочитать сжатый текст."); }
        }
        if (content.Length > MaximumTextBytes) return Invalid("Превышен лимит текста.");
        try { return new(type, offset, utf8 ? StrictUtf8.GetString(content) : Encoding.Latin1.GetString(content), null); }
        catch (DecoderFallbackException) { return Invalid("Некорректный текст UTF-8."); }
    }
}
