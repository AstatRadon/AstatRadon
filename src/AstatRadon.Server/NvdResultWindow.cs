namespace AstatRadon.Server;

/// <summary>Calculates the last bounded window for NVD's default ascending publication order.</summary>
public static class NvdResultWindow
{
    /// <summary>Reads the required NVD result count without trusting an upstream field's JSON type.</summary>
    public static bool TryReadTotalResults(System.Text.Json.JsonElement response, out int totalResults)
    {
        if (response.ValueKind == System.Text.Json.JsonValueKind.Object &&
            response.TryGetProperty("totalResults", out var total) &&
            total.ValueKind == System.Text.Json.JsonValueKind.Number &&
            total.TryGetInt32(out totalResults) && totalResults >= 0)
            return true;

        totalResults = 0;
        return false;
    }

    public static bool IsValidRequestedIndex(int? index) => index is null or >= 0 and <= 1000000;

    public static int StartIndex(int totalResults, int pageSize)
    {
        if (totalResults < 0) throw new ArgumentOutOfRangeException(nameof(totalResults));
        if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
        return Math.Max(totalResults - pageSize, 0);
    }
}
