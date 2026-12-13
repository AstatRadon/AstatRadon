namespace AstatRadon.Infrastructure.Networking;

/// <summary>Reads small local control files without trusting their on-disk length.</summary>
internal static class BoundedFileReader
{
    public static async Task<byte[]> ReadAllBytesAsync(string path, int maximumBytes, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        using var buffer = new MemoryStream((int)Math.Min(stream.Length, maximumBytes));
        var chunk = new byte[4096];
        while (true)
        {
            int count = await stream.ReadAsync(chunk.AsMemory(0, Math.Min(chunk.Length, maximumBytes + 1 - (int)buffer.Length)), cancellationToken);
            if (count == 0) break;
            if (buffer.Length + count > maximumBytes)
                throw new InvalidDataException($"Local file exceeds the {maximumBytes}-byte limit.");
            buffer.Write(chunk, 0, count);
        }
        return buffer.ToArray();
    }

    public static byte[] ReadAllBytes(string path, int maximumBytes)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.SequentialScan);
        using var buffer = new MemoryStream((int)Math.Min(stream.Length, maximumBytes));
        var chunk = new byte[4096];
        while (true)
        {
            int count = stream.Read(chunk, 0, Math.Min(chunk.Length, maximumBytes + 1 - (int)buffer.Length));
            if (count == 0) break;
            if (buffer.Length + count > maximumBytes)
                throw new InvalidDataException($"Local file exceeds the {maximumBytes}-byte limit.");
            buffer.Write(chunk, 0, count);
        }
        return buffer.ToArray();
    }
}
