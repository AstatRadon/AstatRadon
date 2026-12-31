using System.Text.Json;
using System.Text.Json.Serialization;
using AstatRadon.Core.Diagnostics;

namespace AstatRadon.Core.Tools;

/// <summary>Reads exported results for inspection only. Archives are unsigned and never executed.</summary>
public static class ToolExecutionArchive
{
    public const int MaximumFileBytes = 16 * 1024 * 1024;
    private static readonly JsonSerializerOptions Options = new()
    {
        MaxDepth = 8,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static async Task<ToolExecutionResult> ImportAsync(Stream stream, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int count;
        while ((count = await stream.ReadAsync(chunk.AsMemory(), cancellation)) != 0)
        {
            if (buffer.Length + count > MaximumFileBytes) throw new ArgumentException("Файл превышает лимит 16 МБ.");
            buffer.Write(chunk, 0, count);
        }
        var bytes = buffer.ToArray();
        int offset = bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
        using var doc = JsonDocument.Parse(bytes.AsMemory(offset), new JsonDocumentOptions { MaxDepth = 8 });
        if (doc.RootElement.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(doc.RootElement))
            throw new ArgumentException("Некорректная структура JSON.");
        foreach (var name in new[] { "SchemaVersion", "OperationId", "StartedAtUtc", "CompletedAtUtc",
                     "SubmittedTextCharacters", "ResultCharacters", "Result" })
            if (!doc.RootElement.TryGetProperty(name, out _))
                throw new ArgumentException($"Отсутствует обязательное поле {name}.");
        var result = doc.RootElement.Deserialize<ToolExecutionResult>(Options);
        if (result is null || result.SchemaVersion != 1 || string.IsNullOrWhiteSpace(result.OperationId) ||
            (result.OperationId != "text.recipe" && !ToolEngine.Operations.Any(x => x.Id == result.OperationId)) ||
            result.Result is null || result.Result.Length != result.ResultCharacters ||
            result.Result.Length > ToolEngine.MaxInput || result.SubmittedTextCharacters is < 0 or > ToolEngine.MaxInput ||
            result.StartedAtUtc == default || result.CompletedAtUtc < result.StartedAtUtc ||
            result.StartedAtUtc.Offset != TimeSpan.Zero || result.CompletedAtUtc.Offset != TimeSpan.Zero ||
            result.ElapsedMilliseconds is double elapsed && (!double.IsFinite(elapsed) || elapsed < 0))
            throw new ArgumentException("Результат не соответствует поддерживаемому формату.");
        var steps = result.TransformationSteps;
        if (result.OperationId == "text.recipe")
        {
            if (steps is null || steps.Count is < 1 or > 12) throw new ArgumentException("Некорректная цепочка.");
            foreach (var element in doc.RootElement.GetProperty("TransformationSteps").EnumerateArray())
                if (element.ValueKind != JsonValueKind.Object ||
                    !element.TryGetProperty("OperationId", out _) || !element.TryGetProperty("InputCharacters", out _) ||
                    !element.TryGetProperty("OutputCharacters", out _) || !element.TryGetProperty("ElapsedMilliseconds", out _))
                    throw new ArgumentException("Отсутствуют обязательные поля шага.");
            int previous = result.SubmittedTextCharacters;
            foreach (var step in steps)
            {
                if (step is null || !LocalTransformationRecipe.SupportedSteps.Contains(step.OperationId) ||
                    step.InputCharacters != previous || step.OutputCharacters is < 0 or > ToolEngine.MaxInput ||
                    !double.IsFinite(step.ElapsedMilliseconds) || step.ElapsedMilliseconds < 0)
                    throw new ArgumentException("Некорректный шаг цепочки.");
                previous = step.OutputCharacters;
            }
            if (previous != result.ResultCharacters) throw new ArgumentException("Размер результата цепочки не совпадает.");
        }
        else if (steps is not null) throw new ArgumentException("Шаги допустимы только для цепочки.");
        return result;
    }
}
