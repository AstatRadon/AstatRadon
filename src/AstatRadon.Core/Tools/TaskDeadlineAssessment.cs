namespace AstatRadon.Core.Tools;

public enum TaskDeadlineState { Unscheduled, Finished, Overdue, DueSoon, Scheduled }

public static class TaskDeadlineAssessment
{
    public sealed record Summary(int Overdue, int DueSoon, int Scheduled, int Unscheduled, int Finished);

    public static bool MatchesFilter(string status, DateTimeOffset? dueAt, int priority,
        string? statusFilter, int? priorityFilter, bool overdueOnly, DateTimeOffset now)
    {
        if (statusFilter is not null && status != statusFilter) return false;
        if (priorityFilter is not null && priority != priorityFilter) return false;
        return !overdueOnly || Evaluate(status, dueAt, now) == TaskDeadlineState.Overdue;
    }
    public static string PriorityLabel(int priority) => priority switch
    {
        1 => "Высокий",
        2 => "Обычный",
        3 => "Низкий",
        _ => "Неизвестный"
    };

    public static Summary Summarize<T>(IEnumerable<T> tasks, Func<T, string> status,
        Func<T, DateTimeOffset?> dueAt, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        ArgumentNullException.ThrowIfNull(status);
        ArgumentNullException.ThrowIfNull(dueAt);
        var counts = new int[5];
        foreach (var task in tasks) counts[(int)Evaluate(status(task), dueAt(task), now)]++;
        return new(counts[(int)TaskDeadlineState.Overdue], counts[(int)TaskDeadlineState.DueSoon],
            counts[(int)TaskDeadlineState.Scheduled], counts[(int)TaskDeadlineState.Unscheduled],
            counts[(int)TaskDeadlineState.Finished]);
    }
    public static IReadOnlyList<T> Order<T>(IEnumerable<T> tasks, Func<T, string> status,
        Func<T, DateTimeOffset?> dueAt, Func<T, int> priority, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        return tasks.OrderBy(task => Evaluate(status(task), dueAt(task), now) switch
            {
                TaskDeadlineState.Overdue => 0,
                TaskDeadlineState.DueSoon => 1,
                TaskDeadlineState.Scheduled => 2,
                TaskDeadlineState.Unscheduled => 3,
                _ => 4
            })
            .ThenBy(task => dueAt(task) ?? DateTimeOffset.MaxValue)
            .ThenBy(task => priority(task))
            .ToArray();
    }

    public static TaskDeadlineState Evaluate(string status, DateTimeOffset? dueAt, DateTimeOffset now)
    {
        if (status is "done" or "cancelled") return TaskDeadlineState.Finished;
        if (dueAt is null) return TaskDeadlineState.Unscheduled;
        if (dueAt <= now) return TaskDeadlineState.Overdue;
        return dueAt - now <= TimeSpan.FromHours(24) ? TaskDeadlineState.DueSoon : TaskDeadlineState.Scheduled;
    }
}
