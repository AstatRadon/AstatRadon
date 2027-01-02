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

    // The server flag is advisory. Recompute the exported chain for the selected material.
    public static bool VerifyChain(JsonElement response, Guid material, out string message)
    {
        message = "Ответ сервера не соответствует выбранному материалу.";
        if (!Matches(response, material)) return false;
        var export = JsonSerializer.SerializeToElement(new
        {
            format = "astatradon-black-vault-custody-v1",
            materialId = material,
            events = response.GetProperty("events")
        });
        return CustodyExportVerifier.VerifyForMaterial(export, material, null, out message);
    }
}
