using System.Text;

namespace AstatRadon.Core.Tools;

public static class BoundedJsonReader
{
    public const int MaximumExportBytes = 262144;

    public static async Task<string> ReadAsync(Stream source, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        while (true)
        {
            cancellation.ThrowIfCancellationRequested();
            var allowed = (int)Math.Min(chunk.Length, MaximumExportBytes + 1L - buffer.Length);
            var count = await source.ReadAsync(chunk.AsMemory(0, allowed), cancellation);
            if (count == 0) break;
            if (buffer.Length + count > MaximumExportBytes)
                throw new InvalidDataException("Недопустимый размер JSON.");
            await buffer.WriteAsync(chunk.AsMemory(0, count), cancellation);
        }
        return new UTF8Encoding(false, true).GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
    }
}
