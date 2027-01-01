using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AstatRadon.Core.Tools;

public sealed record MatrixExportNode(Guid Id, string Label, string Kind, string Classification,
    string ReviewStatus, string SourceReference, string ReviewReason = "");
public sealed record MatrixExportEdge(Guid Id, Guid From, Guid To, string Relation, string Classification,
    string ReviewStatus, int Confidence, string Explanation = "", string ReviewReason = "");

public static class MatrixPathExport
{
    public static bool Verify(string json, Guid operation, IReadOnlyList<MatrixExportNode> nodes,
        IReadOnlyList<MatrixExportEdge> edges, bool reviewedFactsOnly)
    {
        if (json is null || Encoding.UTF8.GetByteCount(json) > 16_000_000) return false;
        try
        {
            using var document = JsonDocument.Parse(json, new() { MaxDepth = 16 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !Diagnostics.UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("exportedAt", out var time) || time.ValueKind != JsonValueKind.String ||
                !time.TryGetDateTimeOffset(out var stamp) || stamp == default || stamp.Offset != TimeSpan.Zero)
                return false;
            return JsonNode.DeepEquals(JsonNode.Parse(json), JsonNode.Parse(Create(operation, nodes, edges, reviewedFactsOnly, stamp)));
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }

    public static string Create(Guid operation, IReadOnlyList<MatrixExportNode> nodes,
        IReadOnlyList<MatrixExportEdge> edges, bool reviewedFactsOnly, DateTimeOffset exportedAt)
    {
        if (operation == Guid.Empty || nodes.Count != edges.Count + 1 || nodes.Count > 10001 ||
            nodes.Select(n => n.Id).Distinct().Count() != nodes.Count ||
            edges.Where((edge, index) => edge.From != nodes[index].Id || edge.To != nodes[index + 1].Id ||
                edge.ReviewStatus == "rejected" || (reviewedFactsOnly && (edge.Classification != "fact" || edge.ReviewStatus != "accepted"))).Any() ||
            nodes.Any(n => n.Id == Guid.Empty || n.ReviewStatus == "rejected" ||
                (reviewedFactsOnly && (n.Classification != "fact" || n.ReviewStatus != "accepted" || string.IsNullOrWhiteSpace(n.SourceReference) || n.SourceReference.Trim().Length < 3))))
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
