using System.Text;

namespace AstatRadon.Core.Tools;

public static class BoundedJsonReader
{
    public const int MaximumExportBytes = 262144;

    public static async Task<string> ReadAsync(Stream source, CancellationToken cancellation = default, int maximumBytes = MaximumExportBytes)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumBytes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maximumBytes, 4_000_000);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        while (true)
        {
            cancellation.ThrowIfCancellationRequested();
            var allowed = (int)Math.Min(chunk.Length, maximumBytes + 1L - buffer.Length);
            var count = await source.ReadAsync(chunk.AsMemory(0, allowed), cancellation);
            if (count == 0) break;
            if (buffer.Length + count > maximumBytes)
                throw new InvalidDataException("Недопустимый размер JSON.");
            await buffer.WriteAsync(chunk.AsMemory(0, count), cancellation);
        }
        var bytes = buffer.GetBuffer();
        // Accept an optional UTF-8 byte order mark from external JSON editors.
        int offset = buffer.Length >= 3 && bytes[0] == 0xef && bytes[1] == 0xbb && bytes[2] == 0xbf ? 3 : 0;
        return new UTF8Encoding(false, true).GetString(bytes, offset, (int)buffer.Length - offset);
    }
}
