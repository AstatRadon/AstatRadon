namespace AstatRadon.Server;

/// <summary>Calculates the last bounded window for NVD's default ascending publication order.</summary>
public static class NvdResultWindow
{
    public static int StartIndex(int totalResults, int pageSize)
    {
        if (totalResults < 0) throw new ArgumentOutOfRangeException(nameof(totalResults));
        if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
        return Math.Max(totalResults - pageSize, 0);
    }
}
