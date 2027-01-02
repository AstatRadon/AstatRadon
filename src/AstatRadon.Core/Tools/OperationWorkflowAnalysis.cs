namespace AstatRadon.Core.Tools;

public sealed record WorkflowTask(Guid Id, string Status, IReadOnlyList<Guid> Prerequisites, bool ReviewRequired, string? ReviewDecision);
public sealed record WorkflowTaskState(Guid Id, bool Ready, IReadOnlyList<Guid> Blocking, int Depth);
public sealed record WorkflowAnalysis(IReadOnlyList<WorkflowTaskState> Tasks, IReadOnlyList<Guid> LongestChain, bool HasCycle);

public static class OperationWorkflowAnalysis
{
    /// <summary>Assigns stable graph columns. Unresolved dependencies share a final column.</summary>
    public static IReadOnlyDictionary<Guid, int> GraphColumns(IReadOnlyList<WorkflowTask> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var byId = tasks.ToDictionary(t => t.Id);
        var incoming = tasks.ToDictionary(t => t.Id, t => t.Prerequisites.Distinct().Count());
        var children = byId.Keys.ToDictionary(id => id, _ => new List<Guid>());
        foreach (var task in tasks)
            foreach (var parent in task.Prerequisites.Distinct())
                if (children.TryGetValue(parent, out var list)) list.Add(task.Id);
        var columns = new Dictionary<Guid, int>();
        var levels = byId.Keys.ToDictionary(id => id, _ => 0);
        var queue = new PriorityQueue<Guid, Guid>();
        foreach (var (id, count) in incoming) if (count == 0) queue.Enqueue(id, id);
        while (queue.TryDequeue(out var id, out _))
        {
            columns[id] = levels[id];
            foreach (var child in children[id])
            {
                levels[child] = Math.Max(levels[child], levels[id] + 1);
                if (--incoming[child] == 0) queue.Enqueue(child, child);
            }
        }
        int unresolvedColumn = columns.Count == 0 ? 0 : columns.Values.Max() + 1;
        foreach (var id in byId.Keys) columns.TryAdd(id, unresolvedColumn);
        return columns;
    }

    // Return a closed dependency path when a cycle exists, including self-dependencies.
    public static IReadOnlyList<Guid> FindCycle(IReadOnlyList<WorkflowTask> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var byId = tasks.ToDictionary(t => t.Id);
        var state = new Dictionary<Guid, int>();
        var path = new List<Guid>();
        var positions = new Dictionary<Guid, int>();
        var stack = new Stack<(Guid Id, IEnumerator<Guid> Parents)>();
        void Enter(Guid id)
        {
            state[id] = 1;
            positions[id] = path.Count;
            path.Add(id);
            stack.Push((id, byId[id].Prerequisites.Distinct().Order().GetEnumerator()));
        }
        try
        {
            foreach (var root in byId.Keys.Order())
            {
                if (state.ContainsKey(root)) continue;
                Enter(root);
                while (stack.Count > 0)
                {
                    var (id, parents) = stack.Peek();
                    if (!parents.MoveNext())
                    {
                        stack.Pop().Parents.Dispose();
                        state[id] = 2;
                        positions.Remove(id);
                        path.RemoveAt(path.Count - 1);
                        continue;
                    }
                    var parent = parents.Current;
                    if (!byId.ContainsKey(parent)) continue;
                    if (!state.TryGetValue(parent, out var color)) Enter(parent);
                    else if (color == 1) return path.Skip(positions[parent]).Append(parent).ToArray();
                }
            }
            return Array.Empty<Guid>();
        }
        finally
        {
            foreach (var frame in stack) frame.Parents.Dispose();
        }
    }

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
        var reachable = new HashSet<Guid> { root };
        var pending = new Stack<Guid>(children[root]);
        while (pending.TryPop(out var child))
        {
            if (!reachable.Add(child)) continue;
            foreach (var next in children[child]) pending.Push(next);
        }
        var incoming = reachable.ToDictionary(id => id, _ => 0);
        foreach (var id in reachable)
            foreach (var child in children[id])
                if (reachable.Contains(child)) incoming[child]++;
        var ready = new PriorityQueue<Guid, Guid>();
        foreach (var (id, count) in incoming) if (count == 0) ready.Enqueue(id, id);
        var ordered = new List<Guid>();
        while (ready.TryDequeue(out var id, out _))
        {
            ordered.Add(id);
            foreach (var child in children[id])
                if (--incoming[child] == 0) ready.Enqueue(child, child);
        }
        // Cyclic nodes cannot be topologically ordered. Keep them visible deterministically.
        ordered.AddRange(reachable.Except(ordered).Order());
        return ordered.Where(id => id != root && byId[id].Status is "open" or "in_progress").ToArray();
    }

    public sealed record DeadlineConflict(Guid Task, Guid Prerequisite, DateTimeOffset TaskDue, DateTimeOffset PrerequisiteDue);

    /// <summary>Finds unfinished direct and indirect prerequisites scheduled after the dependent task.</summary>
    public static IReadOnlyList<DeadlineConflict> DeadlineConflicts(IReadOnlyList<WorkflowTask> tasks,
        IReadOnlyDictionary<Guid, DateTimeOffset?> deadlines)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        ArgumentNullException.ThrowIfNull(deadlines);
        var byId = tasks.ToDictionary(t => t.Id);
        var conflicts = new List<DeadlineConflict>();
        foreach (var task in tasks.OrderBy(t => t.Id))
        {
            if (task.Status is "done" or "cancelled" || !deadlines.TryGetValue(task.Id, out var due) || due is null) continue;
            var visited = new HashSet<Guid> { task.Id };
            var pending = new Stack<Guid>(task.Prerequisites);
            while (pending.TryPop(out var parentId))
            {
                if (!visited.Add(parentId) || !byId.TryGetValue(parentId, out var parent)) continue;
                if (parent.Status == "done" && (!parent.ReviewRequired || parent.ReviewDecision == "approved")) continue;
                foreach (var ancestor in parent.Prerequisites) pending.Push(ancestor);
                if (deadlines.TryGetValue(parentId, out var parentDue) && parentDue is not null && parentDue > due)
                    conflicts.Add(new(task.Id, parentId, due.Value.ToUniversalTime(), parentDue.Value.ToUniversalTime()));
            }
        }
        return conflicts.OrderBy(c => c.Task).ThenBy(c => c.Prerequisite).ToArray();
    }
    // Missing references indicate an incomplete snapshot or a broken dependency.
    public static IReadOnlyList<Guid> MissingPrerequisites(IReadOnlyList<WorkflowTask> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var known = tasks.Select(task => task.Id).ToHashSet();
        return tasks.SelectMany(task => task.Prerequisites).Where(id => !known.Contains(id))
            .Distinct().Order().ToArray();
    }
    // Longest remaining dependency chain for a selected task. Missing references
    // and cycles are reported separately instead of implying a complete plan.
    public static IReadOnlyList<Guid> RemainingChain(IReadOnlyList<WorkflowTask> tasks, Guid root)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        var byId = tasks.ToDictionary(t => t.Id);
        if (!byId.ContainsKey(root)) throw new ArgumentException("Task not found.", nameof(root));
        var unresolved = UnresolvedPrerequisites(tasks, root).ToHashSet();
        if (unresolved.Any(id => !byId.ContainsKey(id))) throw new InvalidOperationException("В цепочке отсутствуют задачи.");
        unresolved.Add(root);
        var subset = tasks.Where(t => unresolved.Contains(t.Id))
            .Select(t => t with { Prerequisites = t.Prerequisites.Where(unresolved.Contains).ToArray() }).ToArray();
        if (MissingPrerequisites(subset).Count != 0 || FindCycle(subset).Count != 0)
            throw new InvalidOperationException("Цепочка содержит отсутствующие задачи или цикл.");
        var analysis = Analyze(subset);
        var parents = subset.ToDictionary(t => t.Id, t => t.Prerequisites);
        var depths = analysis.Tasks.ToDictionary(t => t.Id, t => t.Depth);
        var chain = new List<Guid> { root };
        var current = root;
        while (parents[current].Count > 0)
        {
            current = parents[current].OrderByDescending(id => depths[id]).ThenBy(id => id).First();
            chain.Add(current);
        }
        chain.Reverse();
        return chain;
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
        var incoming = tasks.ToDictionary(t => t.Id, t => t.Prerequisites.Distinct().Count());
        var children = tasks.ToDictionary(t => t.Id, _ => new List<Guid>());
        foreach (var task in tasks)
            foreach (var parent in task.Prerequisites.Distinct())
                if (children.TryGetValue(parent, out var list)) list.Add(task.Id);
        var queue = new PriorityQueue<Guid, Guid>();
        var depth = tasks.ToDictionary(t => t.Id, _ => 0);
        var previous = new Dictionary<Guid, Guid>();
        foreach (var pair in incoming) if (pair.Value == 0) queue.Enqueue(pair.Key, pair.Key);
        var ordered = new HashSet<Guid>();
        while (queue.TryDequeue(out var id, out _))
        {
            ordered.Add(id);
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
        bool cycle = ordered.Count != tasks.Count && FindCycle(tasks).Count > 0;
        var states = tasks.Select(task =>
        {
            var blocked = task.Prerequisites.Distinct().Where(id => !byId.TryGetValue(id, out var parent) ||
                parent.Status != "done" || (parent.ReviewRequired && parent.ReviewDecision != "approved")).ToArray();
            return new WorkflowTaskState(task.Id, ordered.Contains(task.Id) && task.Status == "open" && blocked.Length == 0,
                blocked, depth[task.Id]);
        }).ToArray();
        var chain = new List<Guid>();
        if (ordered.Count > 0)
        {
            var end = depth.Where(pair => ordered.Contains(pair.Key)).OrderByDescending(p => p.Value).ThenBy(p => p.Key).First().Key;
            chain.Add(end);
            while (previous.TryGetValue(end, out var parent)) { chain.Add(parent); end = parent; }
            chain.Reverse();
        }
        return new(states, chain, cycle);
    }
}
