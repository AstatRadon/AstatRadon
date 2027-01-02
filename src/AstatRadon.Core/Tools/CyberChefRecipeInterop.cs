using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Converts a limited set of CyberChef JSON recipes to local steps without running them.</summary>
public static class CyberChefRecipeInterop
{
    private static readonly Dictionary<string, string> Simple = new(StringComparer.Ordinal)
    {
        ["JSON Minify"] = "json.minify",
        ["To Lower case"] = "lower"
    };

    public static TransformationRecipe Import(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length is < 1 or > 8192 || System.Text.Encoding.UTF8.GetByteCount(json) > 8192 ||
            AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(json)) throw new ArgumentException("Недопустимый размер рецепта.");
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 5 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() is < 1 or > 12)
                throw new ArgumentException("Ожидается массив из 1–12 операций CyberChef.");
            var steps = new List<string>();
            foreach (var item in root.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object ||
                    !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(item) ||
                    item.EnumerateObject().Any(p => p.Name is not ("op" or "args")) ||
                    !item.TryGetProperty("op", out var op) || op.ValueKind != JsonValueKind.String ||
                    !item.TryGetProperty("args", out var args) || args.ValueKind != JsonValueKind.Array)
                    throw new ArgumentException("Некорректная операция CyberChef.");
                string name = op.GetString()!;
                if (Simple.TryGetValue(name, out var step) && args.GetArrayLength() == 0)
                    steps.Add(step);
                else if (name == "To Base64" && args.GetArrayLength() == 1 &&
                         args[0].ValueKind == JsonValueKind.String && args[0].GetString() == "A-Za-z0-9+/=")
                    steps.Add("base64.encode");
                // Local decoding returns strict UTF-8 text. Binary output is unsupported.
                else if (name == "From Base64" && args.GetArrayLength() == 3 &&
                         args[0].ValueKind == JsonValueKind.String && args[0].GetString() == "A-Za-z0-9+/=" &&
                         args[1].ValueKind == JsonValueKind.False && args[2].ValueKind == JsonValueKind.True)
                    steps.Add("base64.decode");
                else if (name == "To Upper case" && args.GetArrayLength() == 1 && args[0].ValueKind == JsonValueKind.String && args[0].GetString() == "All")
                    steps.Add("upper");
                else throw new ArgumentException("Операция или параметры CyberChef не поддерживаются: " + name);
            }
            var recipe = new TransformationRecipe(1, steps.ToArray());
            _ = LocalTransformationRecipe.Export(recipe);
            return recipe;
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный JSON CyberChef.", nameof(json), ex); }
    }

    public static string Export(TransformationRecipe recipe)
    {
        _ = LocalTransformationRecipe.Export(recipe);
        var operations = recipe.Steps.Select(step => step switch
        {
            "base64.decode" => new { op = "From Base64", args = new object[] { "A-Za-z0-9+/=", false, true } },
            "base64.encode" => new { op = "To Base64", args = new object[] { "A-Za-z0-9+/=" } },
            "json.minify" => new { op = "JSON Minify", args = Array.Empty<object>() },
            "lower" => new { op = "To Lower case", args = Array.Empty<object>() },
            "upper" => new { op = "To Upper case", args = new object[] { "All" } },
            _ => throw new ArgumentException("Для шага нет проверенного соответствия CyberChef: " + step)
        });
        return JsonSerializer.Serialize(operations, new JsonSerializerOptions { WriteIndented = true });
    }
}
