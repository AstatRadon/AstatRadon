using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AstatRadon.Core.Diagnostics;

public static class CustodyHistoryReceipt
{
    public static string Create(JsonElement earlier, JsonElement later, Guid material, DateTimeOffset checkedAt)
    {
        if (!CustodyExportVerifier.CompareHistory(earlier, later, material, out _))
            throw new ArgumentException("Цепочки не прошли проверку общего префикса.");
        static object Describe(JsonElement chain)
        {
            var events = chain.GetProperty("events");
            return new
            {
                count = events.GetArrayLength(),
                finalHash = events[events.GetArrayLength() - 1].GetProperty("eventHash").GetString(),
                jsonSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(chain.GetRawText())))
            };
        }
        return JsonSerializer.Serialize(new
        {
            format = "astatradon-custody-history-comparison-v1", materialId = material,
            checkedAtUtc = checkedAt.ToUniversalTime(), earlier = Describe(earlier), later = Describe(later),
            limitation = "Internal prefix consistency only. Export origin and completeness are not authenticated."
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public static bool Verify(JsonElement receipt, JsonElement earlier, JsonElement later, Guid material)
    {
        try
        {
            if (!UniqueJsonFields.AreUnique(receipt) ||
                !receipt.GetProperty("checkedAtUtc").TryGetDateTimeOffset(out var time) || time.Offset != TimeSpan.Zero)
                return false;
            var expected = JsonNode.Parse(Create(earlier, later, material, time));
            return JsonNode.DeepEquals(JsonNode.Parse(receipt.GetRawText()), expected);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException or JsonException)
        { return false; }
    }
}
