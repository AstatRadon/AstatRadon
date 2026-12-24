namespace AstatRadon.Core.Tools;

public sealed record CaptureGraphNode(string Endpoint, double X, double Y);
public sealed record CaptureGraphEdge(int SourceIndex, int DestinationIndex, string Protocol, int Packets);
public sealed record CaptureGraph(IReadOnlyList<CaptureGraphNode> Nodes, IReadOnlyList<CaptureGraphEdge> Edges);

public static class CaptureConnectionGraph
{
    public static IReadOnlyList<CaptureGraphEdge> Filter(CaptureGraph graph, int? nodeIndex, string? protocol)
    {
        ArgumentNullException.ThrowIfNull(graph);
        if (nodeIndex is < 0 || nodeIndex >= graph.Nodes.Count) throw new ArgumentOutOfRangeException(nameof(nodeIndex));
        return graph.Edges.Where(edge =>
            (nodeIndex is null || edge.SourceIndex == nodeIndex || edge.DestinationIndex == nodeIndex) &&
            (protocol is null || string.Equals(edge.Protocol, protocol, StringComparison.OrdinalIgnoreCase))).ToArray();
    }

    // Layout is deterministic and bounded by the report's most frequent directed connections.
    public static CaptureGraph Build(IReadOnlyList<PcapConnectionSummary> connections)
    {
        ArgumentNullException.ThrowIfNull(connections);
        var selected = connections.Where(c => c.Packets > 0)
            .OrderByDescending(c => c.Packets).ThenBy(c => c.Source, StringComparer.Ordinal)
            .ThenBy(c => c.Destination, StringComparer.Ordinal).ThenBy(c => c.Protocol, StringComparer.Ordinal)
            .Take(20).ToArray();
        var endpoints = selected.SelectMany(c => new[] { c.Source, c.Destination })
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var indexes = endpoints.Select((name, index) => (name, index))
            .ToDictionary(x => x.name, x => x.index, StringComparer.Ordinal);
        var nodes = endpoints.Select((name, i) => new CaptureGraphNode(name,
            20 + i % 4 * 220, 20 + i / 4 * 64)).ToArray();
        var edges = selected.Select(c => new CaptureGraphEdge(indexes[c.Source], indexes[c.Destination],
            c.Protocol, c.Packets)).ToArray();
        return new(nodes, edges);
    }
}
