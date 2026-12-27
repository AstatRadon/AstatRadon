using System.Diagnostics;

namespace AstatRadon.Server.Security;

/// <summary>
/// Fixed-memory fixed-window limiter. Identities share a bucket on hash collisions,
/// which can only make the limit stricter; attacker-controlled identities cannot grow memory.
/// </summary>
public sealed class BoundedWindowRateLimiter
{
    public const int DefaultBucketCount = 4096;

    private readonly Bucket[] buckets;

    public BoundedWindowRateLimiter(int bucketCount = DefaultBucketCount)
    {
        if (bucketCount <= 0) throw new ArgumentOutOfRangeException(nameof(bucketCount));
        buckets = new Bucket[bucketCount];
        for (var index = 0; index < buckets.Length; index++) buckets[index] = new Bucket();
    }

    public int BucketCount => buckets.Length;

    public bool TryAcquire(string identity, int permitLimit, TimeSpan window)
    {
        ArgumentNullException.ThrowIfNull(identity);
        if (permitLimit <= 0) throw new ArgumentOutOfRangeException(nameof(permitLimit));
        if (window <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(window));

        var index = (StringComparer.Ordinal.GetHashCode(identity) & int.MaxValue) % buckets.Length;
        var bucket = buckets[index];
        var now = Stopwatch.GetTimestamp();
        lock (bucket.Gate)
        {
            if (bucket.StartedAt == 0 || Stopwatch.GetElapsedTime(bucket.StartedAt, now) >= window)
            {
                bucket.StartedAt = now;
                bucket.Count = 0;
            }

            if (bucket.Count >= permitLimit) return false;
            bucket.Count++;
            return true;
        }
    }

    private sealed class Bucket
    {
        public readonly object Gate = new();
        public long StartedAt;
        public int Count;
    }
}