using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace AstatRadon.Server;

/// <summary>Isolated, size-bounded cache for public intelligence lookup responses.</summary>
public sealed class IntelResponseCache : IDisposable
{
    public const long DefaultSizeLimitBytes = 16L * 1024 * 1024;
    public const long DefaultMaxEntryBytes = 2L * 1024 * 1024;

    private readonly MemoryCache _cache;
    private readonly long _maxEntryBytes;

    public IntelResponseCache(long sizeLimitBytes = DefaultSizeLimitBytes, long maxEntryBytes = DefaultMaxEntryBytes)
    {
        if (sizeLimitBytes <= 0) throw new ArgumentOutOfRangeException(nameof(sizeLimitBytes));
        if (maxEntryBytes <= 0 || maxEntryBytes > sizeLimitBytes) throw new ArgumentOutOfRangeException(nameof(maxEntryBytes));
        _maxEntryBytes = maxEntryBytes;
        _cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = sizeLimitBytes });
    }

    public bool TryGetValue<T>(string key, out T? value)
    {
        if (_cache.TryGetValue(key, out var cached) && cached is T typed)
        {
            value = typed;
            return true;
        }

        value = default;
        return false;
    }

    public T? Get<T>(string key) => _cache.Get<T>(key);

    public void Set(string key, JsonElement value, TimeSpan lifetime) =>
        Set(key, value, lifetime, Encoding.UTF8.GetByteCount(value.GetRawText()) + 256L);

    public void Set<T>(string key, T value, TimeSpan lifetime, long estimatedSizeBytes)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Cache key is required.", nameof(key));
        if (lifetime <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(lifetime));
        if (estimatedSizeBytes <= 0) throw new ArgumentOutOfRangeException(nameof(estimatedSizeBytes));
        if (estimatedSizeBytes > _maxEntryBytes) return;

        _cache.Set(key, value, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = lifetime,
            Size = estimatedSizeBytes
        });
    }

    public void Dispose() => _cache.Dispose();
}
