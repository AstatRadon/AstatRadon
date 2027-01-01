using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

public sealed record MatrixExportNode(Guid Id, string Label, string Kind, string Classification,
    string ReviewStatus, string SourceReference);
public sealed record MatrixExportEdge(Guid Id, Guid From, Guid To, string Relation, string Classification,
    string ReviewStatus, int Confidence);

public static class MatrixPathExport
{
    public static string Create(Guid operation, IReadOnlyList<MatrixExportNode> nodes,
        IReadOnlyList<MatrixExportEdge> edges, bool reviewedFactsOnly, DateTimeOffset exportedAt)
    {
        if (operation == Guid.Empty || nodes.Count != edges.Count + 1 || nodes.Count > 10001 ||
            nodes.Select(n => n.Id).Distinct().Count() != nodes.Count ||
            edges.Where((edge, index) => edge.From != nodes[index].Id || edge.To != nodes[index + 1].Id ||
                edge.ReviewStatus == "rejected" || (reviewedFactsOnly && (edge.Classification != "fact" || edge.ReviewStatus != "accepted"))).Any() ||
            nodes.Any(n => n.Id == Guid.Empty || n.ReviewStatus == "rejected" ||
                (reviewedFactsOnly && (n.Classification != "fact" || n.ReviewStatus != "accepted"))))
            throw new ArgumentException("Некорректный путь матрицы.");
        var path = JsonSerializer.SerializeToUtf8Bytes(new { nodes, edges });
        return JsonSerializer.Serialize(new
        {
            format = "astat-matrix-path-v1", operation, exportedAt = exportedAt.ToUniversalTime(),
            reviewedFactsOnly, pathSha256 = Convert.ToHexString(SHA256.HashData(path)).ToLowerInvariant(),
            nodes, edges
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
