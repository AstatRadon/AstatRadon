using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class VaultRestoreReceipt
{
    public static bool Matches(JsonElement response, Guid material, string sha256, int bytes)
    {
        if (string.IsNullOrEmpty(sha256) || bytes is <= 0 or > 1_572_864 || material == Guid.Empty) return false;
        return response.ValueKind == JsonValueKind.Object &&
            AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(response) &&
            response.TryGetProperty("materialId", out var id) && id.ValueKind == JsonValueKind.String &&
            id.TryGetGuid(out var parsed) && parsed == material && material != Guid.Empty &&
            response.TryGetProperty("sha256", out var hash) && hash.ValueKind == JsonValueKind.String &&
            sha256.Length == 64 && sha256.All(Uri.IsHexDigit) &&
            string.Equals(hash.GetString(), sha256, StringComparison.OrdinalIgnoreCase) &&
            response.TryGetProperty("bytes", out var size) && size.ValueKind == JsonValueKind.Number && size.TryGetInt32(out var count) &&
            count == bytes && bytes is > 0 and <= 1_572_864;
    }
}
