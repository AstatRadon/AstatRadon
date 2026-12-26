namespace AstatRadon.Core.Tools;

public sealed record CustomWorkflowStep(string? Title, string? Description, int Priority,
    int[]? DependsOn, bool RequiresIndependentReview);

public static class CustomWorkflowDefinition
{
    public static bool IsValid(IReadOnlyList<CustomWorkflowStep>? steps) => Validate(steps).Count == 0;

    // Dependencies refer to earlier steps, making cycles impossible by construction.
    public static IReadOnlyList<string> Validate(IReadOnlyList<CustomWorkflowStep>? steps)
    {
        var errors = new List<string>();
        if (steps is null || steps.Count is < 2 or > 20)
        {
            errors.Add("Нужно от 2 до 20 шагов.");
            return errors;
        }
        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            string prefix = $"Шаг {i + 1} · ";
            if (step is null) { errors.Add(prefix + "пустой шаг."); continue; }
            if (string.IsNullOrWhiteSpace(step.Title) || step.Title.Trim().Length is < 3 or > 160)
                errors.Add(prefix + "название должно содержать 3–160 символов.");
            if (string.IsNullOrWhiteSpace(step.Description) || step.Description.Trim().Length is < 8 or > 2000)
                errors.Add(prefix + "описание должно содержать 8–2000 символов.");
            if (step.Priority is < 1 or > 3) errors.Add(prefix + "выберите приоритет.");
            if (step.DependsOn is null || step.DependsOn.Any(parent => parent < 0 || parent >= i) ||
                step.DependsOn.Distinct().Count() != step.DependsOn.Length)
                errors.Add(prefix + "зависимости должны ссылаться на разные предыдущие шаги.");
        }
        return errors;
    }
}
