using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class UniqueJsonFields
{
    public static bool AreUnique(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in element.EnumerateObject())
                if (!names.Add(property.Name) || !AreUnique(property.Value)) return false;
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray())
                if (!AreUnique(item)) return false;
        return true;
    }
}
