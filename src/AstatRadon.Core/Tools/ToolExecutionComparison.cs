namespace AstatRadon.Core.Tools;

public sealed record ToolStepDifference(int Position, TransformationStepResult? Earlier, TransformationStepResult? Later);

public sealed record ToolResultComparison(
    string OperationId, bool SameResult, int EarlierCharacters, int LaterCharacters,
    int? FirstDifferentCharacter, double? EarlierMilliseconds, double? LaterMilliseconds)
{
    public IReadOnlyList<ToolStepDifference> StepDifferences { get; init; } = [];
}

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
        var before = earlier.TransformationSteps ?? [];
        var after = later.TransformationSteps ?? [];
        if (before.Count > 12 || after.Count > 12)
            throw new ArgumentException("Слишком много шагов преобразования.");
        var differences = new List<ToolStepDifference>();
        for (int i = 0; i < Math.Max(before.Count, after.Count); i++)
        {
            var a = i < before.Count ? before[i] : null;
            var b = i < after.Count ? after[i] : null;
            if (a != b) differences.Add(new(i + 1, a, b));
        }
        return new(earlier.OperationId, same, earlier.Result.Length, later.Result.Length,
            same ? null : index + 1, earlier.ElapsedMilliseconds, later.ElapsedMilliseconds)
            { StepDifferences = differences };
    }
}
