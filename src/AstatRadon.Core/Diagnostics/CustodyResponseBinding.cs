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

    public static bool VerifyAcceptedChain(JsonElement response, Guid material, out string message)
    {
        if (!VerifyChain(response, material, out message)) return false;
        try
        {
            var events = response.GetProperty("events");
            var first = events[0];
            var submitter = first.GetProperty("actorId").GetGuid();
            if (first.GetProperty("action").GetString() != "submitted")
            { message = "Первое событие должно быть подачей материала."; return false; }
            var decisions = 0;
            foreach (var item in events.EnumerateArray().Skip(1))
            {
                var action = item.GetProperty("action").GetString();
                if (action == "submitted") { message = "Повторная подача в цепочке."; return false; }
                if (action is "accepted" or "rejected")
                {
                    decisions++;
                    if (action != "accepted" || item.GetProperty("actorId").GetGuid() == submitter)
                    { message = "Независимое принятие материала не подтверждено."; return false; }
                }
            }
            if (decisions != 1) { message = "Требуется одно независимое решение о принятии."; return false; }
            return true;
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or FormatException or IndexOutOfRangeException)
        { message = "Некорректные события проверки."; return false; }
    }}
