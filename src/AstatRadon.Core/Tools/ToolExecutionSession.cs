namespace AstatRadon.Core.Tools;

public enum ToolRunStage { Validating, Running, Completed }

public sealed record ToolRunProgress(ToolRunStage Stage, string Message);

/// <summary>Runs a registered local engine operation with cancellation and lifecycle notifications.</summary>
public static class ToolExecutionSession
{
    public static async Task<ToolExecutionResult> RunAsync(string operation, string input,
        IProgress<ToolRunProgress>? progress = null, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        progress?.Report(new(ToolRunStage.Validating, "Проверка входных данных"));
        var validation = ToolEngine.ValidateInput(operation, input);
        if (!validation.IsValid) throw new ArgumentException(validation.Message, nameof(input));
        cancellation.ThrowIfCancellationRequested();
        progress?.Report(new(ToolRunStage.Running, "Выполнение операции"));
        var result = await Task.Run(() => ToolEngine.ExecuteStructured(operation, input, cancellation), cancellation);
        cancellation.ThrowIfCancellationRequested();
        progress?.Report(new(ToolRunStage.Completed, "Операция завершена"));
        return result;
    }
}
