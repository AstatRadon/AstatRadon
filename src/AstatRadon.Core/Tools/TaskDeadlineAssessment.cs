namespace AstatRadon.Core.Tools;

public enum TaskDeadlineState { Unscheduled, Finished, Overdue, DueSoon, Scheduled }

public static class TaskDeadlineAssessment
{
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
