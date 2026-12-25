using System.Globalization;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public static class ProbabilityValue
{
    public static bool TryRead(JsonElement node, out double value)
    {
        value = 0;
        var valid = node.ValueKind switch
        {
            JsonValueKind.String => double.TryParse(node.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value),
            JsonValueKind.Number => node.TryGetDouble(out value),
            _ => false
        };
        return valid && double.IsFinite(value) && value >= 0 && value <= 1;
    }
}
