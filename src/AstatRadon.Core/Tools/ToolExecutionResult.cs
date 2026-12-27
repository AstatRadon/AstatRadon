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
    public static ToolExecutionResult FromResult(string operationId, int submittedTextCharacters, string result, DateTimeOffset startedAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operationId);
        ArgumentOutOfRangeException.ThrowIfNegative(submittedTextCharacters);
        ArgumentNullException.ThrowIfNull(result);
        return new ToolExecutionResult(1, operationId, startedAtUtc.ToUniversalTime(), DateTimeOffset.UtcNow, submittedTextCharacters, result.Length, result);
    }
}
