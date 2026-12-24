namespace AstatRadon.Core.Tools;

public enum TaskDeadlineState { Unscheduled, Finished, Overdue, DueSoon, Scheduled }

public static class TaskDeadlineAssessment
{
    public static TaskDeadlineState Evaluate(string status, DateTimeOffset? dueAt, DateTimeOffset now)
    {
        if (status is "done" or "cancelled") return TaskDeadlineState.Finished;
        if (dueAt is null) return TaskDeadlineState.Unscheduled;
        if (dueAt <= now) return TaskDeadlineState.Overdue;
        return dueAt - now <= TimeSpan.FromHours(24) ? TaskDeadlineState.DueSoon : TaskDeadlineState.Scheduled;
    }
}
