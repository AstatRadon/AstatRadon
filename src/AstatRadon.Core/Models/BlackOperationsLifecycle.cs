namespace AstatRadon.Core.Models;

public static class BlackOperationsLifecycle
{
    public static IReadOnlyList<string> NextStatuses(string? current) => current switch
    {
        "draft" => ["active", "closed"],
        "active" => ["paused", "closed"],
        "paused" => ["active", "closed"],
        _ => []
    };

    public static bool CanTransition(string? current, string? next) =>
        next is not null && NextStatuses(current).Contains(next, StringComparer.Ordinal);
}
