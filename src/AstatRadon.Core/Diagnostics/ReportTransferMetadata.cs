using System.Text.Json;

namespace AstatRadon.Core.Diagnostics;

public sealed record ReportTransferMetadata(Guid OperationId, Guid MaterialId, string Reason)
{
    public static ReportTransferMetadata? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || json.Length > 16384) return null;
        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !UniqueJsonFields.AreUnique(root) ||
                !root.TryGetProperty("operationId", out var operation) || operation.ValueKind != JsonValueKind.String ||
                !operation.TryGetGuid(out var operationId) || operationId == Guid.Empty ||
                !root.TryGetProperty("materialId", out var material) || material.ValueKind != JsonValueKind.String ||
                !material.TryGetGuid(out var materialId) || materialId == Guid.Empty ||
                !root.TryGetProperty("reason", out var reason) || reason.ValueKind != JsonValueKind.String)
                return null;
            var explanation = reason.GetString();
            if (explanation is null || explanation.Length is < 8 or > 500 ||
                explanation != explanation.Trim() || explanation.Any(char.IsControl)) return null;
            return new(operationId, materialId, explanation);
        }
        catch (JsonException) { return null; }
    }
}
