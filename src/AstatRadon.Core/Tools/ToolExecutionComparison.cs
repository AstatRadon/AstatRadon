namespace AstatRadon.Core.Tools;

public sealed record ToolResultComparison(
    string OperationId, bool SameResult, int EarlierCharacters, int LaterCharacters,
    int? FirstDifferentCharacter, double? EarlierMilliseconds, double? LaterMilliseconds);

/// <summary>Compares inspected result archives without executing their contents.</summary>
public static class ToolExecutionComparison
{
    public static ToolResultComparison Compare(ToolExecutionResult earlier, ToolExecutionResult later)
    {
        ArgumentNullException.ThrowIfNull(earlier);
        ArgumentNullException.ThrowIfNull(later);
        if (earlier.SchemaVersion != 1 || later.SchemaVersion != 1 ||
            string.IsNullOrWhiteSpace(earlier.OperationId) || earlier.OperationId != later.OperationId)
            throw new ArgumentException("Для сравнения нужны результаты одной операции.");
        if (earlier.Result is null || later.Result is null ||
            earlier.Result.Length > ToolEngine.MaxInput || later.Result.Length > ToolEngine.MaxInput ||
            earlier.ResultCharacters != earlier.Result.Length || later.ResultCharacters != later.Result.Length)
            throw new ArgumentException("Некорректный размер результата.");
        int index = 0;
        int common = Math.Min(earlier.Result.Length, later.Result.Length);
        while (index < common && earlier.Result[index] == later.Result[index]) index++;
        bool same = index == earlier.Result.Length && index == later.Result.Length;
        return new(earlier.OperationId, same, earlier.Result.Length, later.Result.Length,
            same ? null : index + 1, earlier.ElapsedMilliseconds, later.ElapsedMilliseconds);
    }
}
