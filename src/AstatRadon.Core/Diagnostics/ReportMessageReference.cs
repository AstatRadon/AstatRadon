using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class ReportMessageReference
{
    // Only include a material reference actually returned to the current reader.
    public static string? Read(JsonElement message)
    {
        if (message.ValueKind != JsonValueKind.Object ||
            !message.TryGetProperty("materialId", out var id) ||
            id.ValueKind != JsonValueKind.String || !id.TryGetGuid(out var material) ||
            material == Guid.Empty) return null;
        return $"[MATERIAL {material:D}]";
    }
}
