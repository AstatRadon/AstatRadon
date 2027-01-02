namespace AstatRadon.Core.Tools;

public sealed record CaptureGraphNode(string Endpoint, double X, double Y);
public sealed record CaptureGraphEdge(int SourceIndex, int DestinationIndex, string Protocol, int Packets);
public sealed record CaptureGraph(IReadOnlyList<CaptureGraphNode> Nodes, IReadOnlyList<CaptureGraphEdge> Edges);

public static class CaptureConnectionGraph
{
    public sealed record Arrow(double X1, double Y1, double X2, double Y2, double Wing1X, double Wing1Y, double Wing2X, double Wing2Y);

    // Intersect node rectangles so the arrowhead remains visible outside each node.
    public static Arrow? DirectedArrow(CaptureGraphNode source, CaptureGraphNode destination)
    {
        const double halfWidth = 100, halfHeight = 20;
        var sx = source.X + halfWidth; var sy = source.Y + halfHeight;
        var dx = destination.X - source.X; var dy = destination.Y - source.Y;
        var length = Math.Sqrt(dx * dx + dy * dy);
        if (!double.IsFinite(length) || length == 0) return null;
        var ux = dx / length; var uy = dy / length;
        var inset = Math.Min(ux == 0 ? double.PositiveInfinity : halfWidth / Math.Abs(ux),
            uy == 0 ? double.PositiveInfinity : halfHeight / Math.Abs(uy));
        if (length <= 2 * inset + 12) return null;
        var x1 = sx + ux * inset; var y1 = sy + uy * inset;
        var x2 = sx + dx - ux * (inset + 2); var y2 = sy + dy - uy * (inset + 2);
        return new(x1, y1, x2, y2, x2 - ux * 10 - uy * 5, y2 - uy * 10 + ux * 5,
            x2 - ux * 10 + uy * 5, y2 - uy * 10 - ux * 5);
    }
    public static IReadOnlyList<CaptureGraphEdge> Filter(CaptureGraph graph, int? nodeIndex, string? protocol)
    {
        ArgumentNullException.ThrowIfNull(graph);
        if (nodeIndex is < 0 || nodeIndex >= graph.Nodes.Count) throw new ArgumentOutOfRangeException(nameof(nodeIndex));
        return graph.Edges.Where(edge =>
            (nodeIndex is null || edge.SourceIndex == nodeIndex || edge.DestinationIndex == nodeIndex) &&
            (protocol is null || string.Equals(edge.Protocol, protocol, StringComparison.OrdinalIgnoreCase))).ToArray();
    }

    public static string ExportConnectionsCsv(IReadOnlyList<PcapConnectionSummary> connections)
    {
        ArgumentNullException.ThrowIfNull(connections);
        if (connections.Count > 20000) throw new ArgumentException("Слишком много соединений.", nameof(connections));
        static string Cell(string value)
        {
            // Prevent spreadsheet formula evaluation in externally supplied fields.
            var first = 0;
            while (first < value.Length && (char.IsWhiteSpace(value[first]) || char.IsControl(value[first]) || value[first] == '\uFEFF')) first++;
            if ((value.Length > 0 && "\t\r\n".Contains(value[0])) ||
                (first < value.Length && "=+-@".Contains(value[first]))) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var result = new System.Text.StringBuilder("protocol,source,destination,packets\n");
        foreach (var item in connections)
        {
            if (item.Packets < 0) throw new ArgumentException("Недопустимое число пакетов.", nameof(connections));
            result.Append(Cell(item.Protocol)).Append(',').Append(Cell(item.Source)).Append(',')
                .Append(Cell(item.Destination)).Append(',').Append(item.Packets.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
        }
        return result.ToString();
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
