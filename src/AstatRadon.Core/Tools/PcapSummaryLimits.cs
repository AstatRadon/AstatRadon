namespace AstatRadon.Core.Tools;

/// <summary>Bounds distinct connection and application metadata keys during offline capture analysis.</summary>
internal sealed class PcapSummaryLimits
{
    internal const int MaximumDistinctKeys = 20_000;
    public bool Reached { get; private set; }

    public void Increment<TKey>(Dictionary<TKey, int> counts, TKey key) where TKey : notnull
    {
        if (counts.TryGetValue(key, out var count)) counts[key] = count + 1;
        else if (counts.Count < MaximumDistinctKeys) counts.Add(key, 1);
        else Reached = true;
    }
}
