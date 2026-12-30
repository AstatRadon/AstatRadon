using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public static class UniqueJsonFields
{
    public static bool AreUnique(JsonElement element)
    {
        // JsonElement can originate from a document with a custom maximum depth.
        // Walk iteratively so deeply nested input cannot exhaust the call stack.
        var pending = new Stack<JsonElement>();
        pending.Push(element);
        while (pending.TryPop(out var current))
        {
            if (current.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var property in current.EnumerateObject())
                {
                    if (!names.Add(property.Name)) return false;
                    if (property.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                        pending.Push(property.Value);
                }
            }
            else if (current.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in current.EnumerateArray())
                    if (item.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                        pending.Push(item);
            }
        }
        return true;
    }
}
