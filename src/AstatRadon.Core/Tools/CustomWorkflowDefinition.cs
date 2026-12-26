namespace AstatRadon.Core.Tools;

public sealed record CustomWorkflowStep(string? Title, string? Description, int Priority,
    int[]? DependsOn, bool RequiresIndependentReview);

public static class CustomWorkflowDefinition
{
    // Dependencies refer to earlier steps, making cycles impossible by construction.
    public static bool IsValid(IReadOnlyList<CustomWorkflowStep>? steps)
    {
        if (steps is null || steps.Count is < 2 or > 20 || steps.Any(s => s is null)) return false;
        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            if (string.IsNullOrWhiteSpace(step.Title) || step.Title.Trim().Length is < 3 or > 160 ||
                string.IsNullOrWhiteSpace(step.Description) || step.Description.Trim().Length is < 8 or > 2000 ||
                step.Priority is < 1 or > 3 || step.DependsOn is null ||
                step.DependsOn.Any(parent => parent < 0 || parent >= i) ||
                step.DependsOn.Distinct().Count() != step.DependsOn.Length) return false;
        }
        return true;
    }
}
