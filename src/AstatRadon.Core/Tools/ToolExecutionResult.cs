namespace AstatRadon.Core.Tools;

/// <summary>
/// Versioned, exportable envelope for a completed Arsenal operation.
/// Input contents are deliberately excluded.
/// </summary>
public sealed record ToolExecutionResult(
    int SchemaVersion,
    string OperationId,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset CompletedAtUtc,
    int SubmittedTextCharacters,
    int ResultCharacters,
    string Result)
{
    public IReadOnlyList<TransformationStepResult>? TransformationSteps { get; init; }
    public double? ElapsedMilliseconds { get; init; }

    public static ToolExecutionResult FromRecipe(TransformationRecipeResult recipe, int inputCharacters, DateTimeOffset startedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        return FromResult("text.recipe", inputCharacters, recipe.Output, startedAtUtc) with
        {
            TransformationSteps = recipe.Steps.ToArray(),
            ElapsedMilliseconds = recipe.Steps.Sum(step => step.ElapsedMilliseconds)
        };
    }

    public static ToolExecutionResult FromResult(string operationId, int submittedTextCharacters, string result, DateTimeOffset startedAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operationId);
        ArgumentOutOfRangeException.ThrowIfNegative(submittedTextCharacters);
        ArgumentNullException.ThrowIfNull(result);
        return new ToolExecutionResult(1, operationId, startedAtUtc.ToUniversalTime(), DateTimeOffset.UtcNow, submittedTextCharacters, result.Length, result);
    }
}
