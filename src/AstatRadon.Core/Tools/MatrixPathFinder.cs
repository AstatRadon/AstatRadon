namespace AstatRadon.Core.Tools;

public sealed record MatrixConnection(Guid Id, Guid From, Guid To, string Classification, string ReviewStatus);
public sealed record MatrixNode(Guid Id, string Classification, string ReviewStatus, string SourceReference = "");
public static class MatrixPathFinder
{
    public static HashSet<Guid> EligibleNodes(IEnumerable<MatrixNode> nodes, bool reviewedFactsOnly) =>
        nodes.Where(n => n.ReviewStatus != "rejected" &&
            (!reviewedFactsOnly || (n.Classification == "fact" && n.ReviewStatus == "accepted" && n.SourceReference.Trim().Length >= 3)))
            .Select(n => n.Id).ToHashSet();

    // Directed shortest path through the currently loaded graph. Hypotheses are opt-in.
    public static IReadOnlyList<MatrixConnection>? Find(IReadOnlyCollection<Guid> nodes,
        IReadOnlyCollection<MatrixConnection> edges, Guid start, Guid end, bool reviewedFactsOnly)
    {
        var nodeSet = nodes.ToHashSet();
        if (!nodeSet.Contains(start) || !nodeSet.Contains(end)) return null;
        if (start == end) return Array.Empty<MatrixConnection>();
        var adjacency = edges.Where(e => nodeSet.Contains(e.From) && nodeSet.Contains(e.To) && e.ReviewStatus != "rejected" &&
                (!reviewedFactsOnly || (e.Classification == "fact" && e.ReviewStatus == "accepted")))
            .ToLookup(e => e.From);
        var previous = new Dictionary<Guid, MatrixConnection>();
        var visited = new HashSet<Guid> { start };
        var queue = new Queue<Guid>(); queue.Enqueue(start);
        while (queue.TryDequeue(out var current))
        {
            foreach (var edge in adjacency[current])
            {
                if (!visited.Add(edge.To)) continue;
                previous[edge.To] = edge;
                if (edge.To == end)
                {
                    var path = new List<MatrixConnection>();
                    for (var node = end; node != start; node = previous[node].From) path.Add(previous[node]);
                    path.Reverse(); return path;
                }
                queue.Enqueue(edge.To);
            }
        }
        return null;
    }
}
