using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class CustodyResponseBinding
{
    public static bool Matches(JsonElement response, Guid material) =>
        material != Guid.Empty && response.ValueKind == JsonValueKind.Object &&
        UniqueJsonFields.AreUnique(response) && response.TryGetProperty("materialId", out var id) &&
        id.ValueKind == JsonValueKind.String && id.TryGetGuid(out var actual) && actual == material &&
        response.TryGetProperty("verified", out var verified) &&
        verified.ValueKind is JsonValueKind.True or JsonValueKind.False &&
        response.TryGetProperty("events", out var events) && events.ValueKind == JsonValueKind.Array;
}
