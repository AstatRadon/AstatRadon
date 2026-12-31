namespace AstatRadon.Core.Tools;

public enum ToolRunStage { Validating, Running, Completed }

public sealed record ToolRunProgress(ToolRunStage Stage, string Message)
{
    // Lifecycle progress describes completed stages. Work inside Running is indeterminate.
    public int CompletedStages => Stage switch
    {
        ToolRunStage.Validating => 0,
        ToolRunStage.Running => 1,
        ToolRunStage.Completed => 2,
        _ => 0
    };
    public const int TotalStages = 2;
    public bool IsIndeterminate => Stage == ToolRunStage.Running;
}

/// <summary>Runs a registered local engine operation with cancellation and lifecycle notifications.</summary>
public static class ToolExecutionSession
{
    public static async Task<ToolExecutionResult> RunAsync(string operation, string input,
        IProgress<ToolRunProgress>? progress = null, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        var started = System.Diagnostics.Stopwatch.GetTimestamp();
        progress?.Report(new(ToolRunStage.Validating, "Проверка входных данных"));
        var result = await Task.Run(() =>
        {
            var validation = ToolEngine.ValidateInput(operation, input, cancellation);
            if (!validation.IsValid) throw new ArgumentException(validation.Message, nameof(input));
            cancellation.ThrowIfCancellationRequested();
            progress?.Report(new(ToolRunStage.Running, "Выполнение операции"));
            cancellation.ThrowIfCancellationRequested();
            return ToolEngine.ExecuteStructured(operation, input, cancellation);
        }, cancellation).ConfigureAwait(false);
        cancellation.ThrowIfCancellationRequested();
        progress?.Report(new(ToolRunStage.Completed, "Операция завершена"));
        return result with { ElapsedMilliseconds = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds };
    }
}
