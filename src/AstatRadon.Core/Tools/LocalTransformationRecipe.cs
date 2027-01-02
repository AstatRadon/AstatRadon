using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstatRadon.Core.Tools;

public sealed record TransformationRecipe(int SchemaVersion, string[] Steps);
public sealed record TransformationStepResult(string OperationId, int InputCharacters, int OutputCharacters)
{
    public double ElapsedMilliseconds { get; init; }
}
public sealed record TransformationRecipeResult(string Output, IReadOnlyList<TransformationStepResult> Steps);
public sealed record TransformationProgress(int CompletedSteps, int TotalSteps, string OperationId);

/// <summary>Runs a bounded sequence of local text transformations without network or filesystem access.</summary>
public static class LocalTransformationRecipe
{
    private static readonly HashSet<string> Allowed = new(StringComparer.Ordinal)
    {
        "base64.encode", "base64.decode", "hex.encode", "hex.decode", "url.encode", "url.decode",
        "json.escape", "json.unescape", "json.pretty", "json.minify",
        "json.sort", "xml.pretty", "trim", "lines", "upper", "lower"
    };

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 4,
        WriteIndented = true
    };

    public static IReadOnlyCollection<string> SupportedSteps => Allowed.Order(StringComparer.Ordinal).ToArray();

    public const int MaximumFileBytes = 32768;

    public static async Task<TransformationRecipe> ImportAsync(Stream stream, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        cancellation.ThrowIfCancellationRequested();
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        int count;
        while ((count = await stream.ReadAsync(chunk.AsMemory(), cancellation)) != 0)
        {
            if (buffer.Length + count > MaximumFileBytes)
                throw new ArgumentException("Recipe file exceeds the size limit.", nameof(stream));
            buffer.Write(chunk, 0, count);
        }
        cancellation.ThrowIfCancellationRequested();
        try
        {
            var bytes = buffer.ToArray();
            int offset = bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
            var recipe = Import(new UTF8Encoding(false, true).GetString(bytes, offset, bytes.Length - offset));
            cancellation.ThrowIfCancellationRequested();
            return recipe;
        }
        catch (DecoderFallbackException ex) { throw new ArgumentException("Recipe file must be UTF-8.", nameof(stream), ex); }
    }

    public static TransformationRecipe Import(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > 8192) throw new ArgumentException("Рецепт превышает лимит 8192 символов.");
        try
        {
            using var parsed = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 4 });
            if (parsed.RootElement.ValueKind != JsonValueKind.Object)
                throw new ArgumentException("Ожидается объект JSON рецепта.");
            var fields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in parsed.RootElement.EnumerateObject())
                if (!fields.Add(property.Name)) throw new ArgumentException("Повторяющееся поле JSON рецепта.");
            var recipe = JsonSerializer.Deserialize<TransformationRecipe>(json, Options)
                ?? throw new ArgumentException("Пустой рецепт.");
            Validate(recipe);
            return recipe;
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный JSON рецепта.", nameof(json), ex); }
    }

    public static string Export(TransformationRecipe recipe)
    {
        Validate(recipe);
        return JsonSerializer.Serialize(recipe, Options);
    }

    private static void Validate(TransformationRecipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        if (recipe.SchemaVersion != 1 || recipe.Steps is null || recipe.Steps.Length is < 1 or > 12 ||
            recipe.Steps.Any(step => step is null || !Allowed.Contains(step)))
            throw new ArgumentException("Рецепт должен содержать от 1 до 12 разрешённых локальных преобразований.");
    }

    public static TransformationRecipeResult Execute(TransformationRecipe recipe, string input,
        CancellationToken cancellation = default, IProgress<TransformationProgress>? progress = null)
    {
        Validate(recipe);
        ArgumentNullException.ThrowIfNull(input);
        if (input.Length > ToolEngine.MaxInput) throw new ArgumentException("Ввод превышает лимит Tool Engine.");
        var current = input;
        var results = new List<TransformationStepResult>();
        foreach (var step in recipe.Steps)
        {
            cancellation.ThrowIfCancellationRequested();
            var started = System.Diagnostics.Stopwatch.GetTimestamp();
            var validation = ToolEngine.ValidateInput(step, current, cancellation);
            if (!validation.IsValid) throw new ArgumentException($"Шаг {results.Count + 1} ({step}) · {validation.Message}");
            var next = ToolEngine.Execute(step, current, cancellation);
            if (next.Length > ToolEngine.MaxInput) throw new ArgumentException($"Результат шага {results.Count + 1} превышает лимит.");
            results.Add(new(step, current.Length, next.Length)
            {
                ElapsedMilliseconds = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds
            });
            current = next;
            progress?.Report(new(results.Count, recipe.Steps.Length, step));
        }
        cancellation.ThrowIfCancellationRequested();
        return new(current, results);
    }
}
