namespace AstatRadon.Server;

/// <summary>Calculates the last bounded window for NVD's default ascending publication order.</summary>
public static class NvdResultWindow
{
    /// <summary>Reads NVD's optional result count without trusting an upstream field's JSON type.</summary>
    public static int ReadTotalResults(System.Text.Json.JsonElement response)
    {
        if (response.ValueKind == System.Text.Json.JsonValueKind.Object &&
            response.TryGetProperty("totalResults", out var total) &&
            total.ValueKind == System.Text.Json.JsonValueKind.Number &&
            total.TryGetInt32(out var count) && count >= 0)
            return count;

        return response.ValueKind == System.Text.Json.JsonValueKind.Object &&
               response.TryGetProperty("vulnerabilities", out var vulnerabilities) &&
               vulnerabilities.ValueKind == System.Text.Json.JsonValueKind.Array
            ? vulnerabilities.GetArrayLength()
            : 0;
    }

    public static int StartIndex(int totalResults, int pageSize)
    {
        if (totalResults < 0) throw new ArgumentOutOfRangeException(nameof(totalResults));
        if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
        return Math.Max(totalResults - pageSize, 0);
    }
}
