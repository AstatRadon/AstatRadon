namespace AstatRadon.Core.Tools;

public sealed record WorkflowTask(Guid Id, string Status, IReadOnlyList<Guid> Prerequisites, bool ReviewRequired, string? ReviewDecision);
public sealed record WorkflowTaskState(Guid Id, bool Ready, IReadOnlyList<Guid> Blocking, int Depth);
public sealed record WorkflowAnalysis(IReadOnlyList<WorkflowTaskState> Tasks, IReadOnlyList<Guid> LongestChain, bool HasCycle);

public static class OperationWorkflowAnalysis
{
    // Return affected unfinished tasks once, including through completed intermediate nodes.
    public static IReadOnlyList<Guid> DownstreamTasks(IReadOnlyList<WorkflowTask> tasks, Guid root)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var byId = tasks.ToDictionary(t => t.Id);
        if (!byId.ContainsKey(root)) throw new ArgumentException("Task not found.", nameof(root));
        var children = byId.Keys.ToDictionary(id => id, _ => new List<Guid>());
        foreach (var task in tasks)
            foreach (var parent in task.Prerequisites.Distinct())
                if (children.TryGetValue(parent, out var list)) list.Add(task.Id);
        var seen = new HashSet<Guid> { root };
        var pending = new Queue<Guid>(children[root].Order());
        var result = new List<Guid>();
        while (pending.TryDequeue(out var child))
        {
            if (!seen.Add(child)) continue;
            if (byId[child].Status is "open" or "in_progress") result.Add(child);
            foreach (var next in children[child].Order()) pending.Enqueue(next);
        }
        return result;
    }

    public static int CountDownstream(IReadOnlyList<WorkflowTask> tasks, Guid root) => DownstreamTasks(tasks, root).Count;
    // Collect unresolved prerequisites in dependency order. Missing IDs remain explicit.
    public static IReadOnlyList<Guid> UnresolvedPrerequisites(IReadOnlyList<WorkflowTask> tasks, Guid root)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var byId = tasks.ToDictionary(t => t.Id);
        if (!byId.ContainsKey(root)) throw new ArgumentException("Task not found.", nameof(root));
        var visited = new HashSet<Guid> { root };
        var result = new List<Guid>();
        var pending = new Stack<(Guid Id, bool Expanded)>();
        foreach (var parent in byId[root].Prerequisites.Reverse()) pending.Push((parent, false));
        while (pending.TryPop(out var entry))
        {
            if (entry.Expanded) { result.Add(entry.Id); continue; }
            if (!visited.Add(entry.Id)) continue;
            if (!byId.TryGetValue(entry.Id, out var task)) { result.Add(entry.Id); continue; }
            if (task.Status == "done" && (!task.ReviewRequired || task.ReviewDecision == "approved")) continue;
            pending.Push((entry.Id, true));
            foreach (var parent in task.Prerequisites.Reverse()) pending.Push((parent, false));
        }
        return result;
    }
    // Missing prerequisites remain blockers. Only approved independent reviews satisfy an edge.
    public static WorkflowAnalysis Analyze(IReadOnlyList<WorkflowTask> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var byId = tasks.ToDictionary(t => t.Id);
        var incoming = tasks.ToDictionary(t => t.Id, t => t.Prerequisites.Where(byId.ContainsKey).Distinct().Count());
        var children = tasks.ToDictionary(t => t.Id, _ => new List<Guid>());
        foreach (var task in tasks)
            foreach (var parent in task.Prerequisites.Distinct())
                if (children.TryGetValue(parent, out var list)) list.Add(task.Id);
        var queue = new PriorityQueue<Guid, Guid>();
        var depth = tasks.ToDictionary(t => t.Id, _ => 0);
        var previous = new Dictionary<Guid, Guid>();
        foreach (var pair in incoming) if (pair.Value == 0) queue.Enqueue(pair.Key, pair.Key);
        int visited = 0;
        while (queue.TryDequeue(out var id, out _))
        {
            visited++;
            foreach (var child in children[id])
            {
                if (depth[id] + 1 > depth[child])
                {
                    depth[child] = depth[id] + 1;
                    previous[child] = id;
                }
                if (--incoming[child] == 0) queue.Enqueue(child, child);
            }
        }
        bool cycle = visited != tasks.Count;
        var states = tasks.Select(task =>
        {
            var blocked = task.Prerequisites.Distinct().Where(id => !byId.TryGetValue(id, out var parent) ||
                parent.Status != "done" || (parent.ReviewRequired && parent.ReviewDecision != "approved")).ToArray();
            return new WorkflowTaskState(task.Id, !cycle && task.Status == "open" && blocked.Length == 0,
                blocked, depth[task.Id]);
        }).ToArray();
        var chain = new List<Guid>();
        if (!cycle && tasks.Count > 0)
        {
            var end = depth.OrderByDescending(p => p.Value).ThenBy(p => p.Key).First().Key;
            chain.Add(end);
            while (previous.TryGetValue(end, out var parent)) { chain.Add(parent); end = parent; }
            chain.Reverse();
        }
        return new(states, chain, cycle);
    }
}
