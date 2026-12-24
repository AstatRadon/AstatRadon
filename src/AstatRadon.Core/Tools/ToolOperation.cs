namespace AstatRadon.Core.Tools;

public sealed record ToolOperation(string Id, string Category, string Name, bool RequiresInput = true, int MaximumInputCharacters = ToolEngine.MaxInput);

public sealed record ToolInputValidationResult(bool IsValid, string Message)
{
	public static ToolInputValidationResult Valid { get; } = new(true, "Ввод прошёл предварительную проверку.");
	public static ToolInputValidationResult Invalid(string message) => new(false, message);
}
