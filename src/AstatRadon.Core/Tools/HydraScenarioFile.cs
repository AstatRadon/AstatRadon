using System.Text;

namespace AstatRadon.Core.Tools;

public static class HydraScenarioFile
{
    public const int MaximumBytes = 65_536;

    public static async Task<string> ReadAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        cancellationToken.ThrowIfCancellationRequested();
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        while (true)
        {
            int count = await stream.ReadAsync(chunk.AsMemory(), cancellationToken);
            if (count == 0) break;
            if (buffer.Length + count > MaximumBytes)
                throw new ArgumentException("Р¤Р°Р№Р» СЃС†РµРЅР°СЂРёСЏ HYDRA СЃР»РёС€РєРѕРј Р±РѕР»СЊС€РѕР№.", nameof(stream));
            buffer.Write(chunk, 0, count);
        }
        try
        {
            var bytes = buffer.ToArray();
            int offset = bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
            var json = new UTF8Encoding(false, true).GetString(bytes, offset, bytes.Length - offset);
            _ = HydraScenarioDefinition.ParseJson(json);
            return json;
        }
        catch (DecoderFallbackException ex)
        {
            throw new ArgumentException("РЎС†РµРЅР°СЂРёР№ HYDRA РґРѕР»Р¶РµРЅ Р±С‹С‚СЊ РІ UTF-8.", nameof(stream), ex);
        }
    }
}
