namespace AstatRadon.Core.Tools;

/// <summary>
/// Versioned, exportable envelope for a completed local Tool Engine operation.
/// Input contents are deliberately excluded.
/// </summary>
public sealed record ToolExecutionResult(
    int SchemaVersion,
    string OperationId,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset CompletedAtUtc,
    int InputCharacters,
    int ResultCharacters,
    string Result);
