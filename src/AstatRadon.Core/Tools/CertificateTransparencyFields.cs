using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class CertificateTransparencyFields
{
    public static string? Read(JsonElement row, string name)
    {
        if (row.ValueKind != JsonValueKind.Object || !row.TryGetProperty(name, out var value)) return null;
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number when name == "id" && value.TryGetInt64(out var id) && id > 0 =>
                id.ToString(System.Globalization.CultureInfo.InvariantCulture),
            _ => null
        };
    }
}
