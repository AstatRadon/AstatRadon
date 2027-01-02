using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstatRadon.Core.Tools;

/// <summary>Local defensive tabletop handoff with integrity checks. Does not authenticate authors.</summary>
public static class HydraAssessmentPackage
{
    public const int MaximumBytes = 131072;
    private sealed record Package(int Version, string ScenarioJson, string ReviewJson, string Summary, string Sha256);
    private static readonly JsonSerializerOptions Options = new()
    {
        MaxDepth = 8, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };
    private static string Hash(string scenario, string review, string summary) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] { scenario, review, summary })));

    public static string Create(HydraScenarioDefinition definition, IReadOnlyList<RedTeamTabletopFinding> findings)
    {
        var normalized = HydraScenarioDefinition.Validate(definition);
        var scenario = JsonSerializer.Serialize(normalized, Options);
        var review = HydraReviewFile.Export(normalized, findings);
        var summary = HydraScenarioPlanner.CreateReviewSummary(normalized, findings);
        var json = JsonSerializer.Serialize(new Package(1, scenario, review, summary, Hash(scenario, review, summary)), Options);
        if (Encoding.UTF8.GetByteCount(json) > MaximumBytes) throw new ArgumentException("Пакет превышает лимит.");
        return json;
    }

    public static (HydraScenarioDefinition Scenario, IReadOnlyList<RedTeamTabletopFinding> Findings) Verify(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (Encoding.UTF8.GetByteCount(json) > MaximumBytes) throw new ArgumentException("Пакет превышает лимит.");
        try
        {
            using var parsed = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            if (parsed.RootElement.ValueKind != JsonValueKind.Object ||
                !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(parsed.RootElement))
                throw new ArgumentException("Некорректные поля пакета.");
            var package = parsed.RootElement.Deserialize<Package>(Options);
            if (package is null || package.Version != 1 || package.ScenarioJson is null ||
                package.ReviewJson is null || package.Summary is null ||
                package.Sha256 != Hash(package.ScenarioJson, package.ReviewJson, package.Summary))
                throw new ArgumentException("Нарушена целостность пакета.");
            var scenario = HydraScenarioDefinition.ParseJson(package.ScenarioJson);
            var findings = HydraReviewFile.Import(package.ReviewJson, scenario);
            if (HydraScenarioPlanner.CreateReviewSummary(scenario, findings) != package.Summary)
                throw new ArgumentException("Сводка не соответствует оценке.");
            return (scenario, findings);
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный JSON пакета.", nameof(json), ex); }
    }

    public static IReadOnlyList<HydraReviewFile.ReviewChange> Compare(string beforeJson, string afterJson)
    {
        var before = Verify(beforeJson);
        var after = Verify(afterJson);
        return CompareVerified(before, after);
    }

    public static IReadOnlyList<HydraReviewFile.ReviewChange> CompareVerified(
        (HydraScenarioDefinition Scenario, IReadOnlyList<RedTeamTabletopFinding> Findings) before,
        (HydraScenarioDefinition Scenario, IReadOnlyList<RedTeamTabletopFinding> Findings) after)
    {
        _ = HydraScenarioPlanner.Assess(before.Scenario, before.Findings);
        _ = HydraScenarioPlanner.Assess(after.Scenario, after.Findings);
        if (HydraReviewFile.Fingerprint(before.Scenario) != HydraReviewFile.Fingerprint(after.Scenario))
            throw new ArgumentException("Пакеты относятся к разным сценариям.");
        return before.Scenario.Steps.Select((step, index) =>
            new HydraReviewFile.ReviewChange(step.TechniqueId, before.Findings[index], after.Findings[index]))
            .Where(change => change.Before != change.After).ToArray();
    }

    public static string ExportComparison(string beforeJson, string afterJson)
    {
        var before = Verify(beforeJson);
        var after = Verify(afterJson);
        _ = CompareVerified(before, after);
        static string HashPackage(string json) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
        var reviewBefore = HydraReviewFile.Export(before.Scenario, before.Findings);
        var reviewAfter = HydraReviewFile.Export(after.Scenario, after.Findings);
        return "# Пакеты HYDRA\n\nИсходный пакет SHA-256 · " + HashPackage(beforeJson) +
            "\nПовторный пакет SHA-256 · " + HashPackage(afterJson) + "\n\n" +
            HydraReviewFile.ExportComparison(reviewBefore, reviewAfter, before.Scenario);
    }

    public static bool VerifyComparison(string report, string beforeJson, string afterJson)
    {
        if (report is null || report.Length > 16384) return false;
        try { return string.Equals(report, ExportComparison(beforeJson, afterJson), StringComparison.Ordinal); }
        catch (ArgumentException) { return false; }
    }
    public static async Task<(HydraScenarioDefinition Scenario, IReadOnlyList<RedTeamTabletopFinding> Findings)> VerifyAsync(
        Stream stream, CancellationToken cancellation = default)
        => Verify(await ReadVerifiedJsonAsync(stream, cancellation));

    public static async Task<string> ReadVerifiedJsonAsync(
        Stream stream, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        cancellation.ThrowIfCancellationRequested();
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int count;
        while ((count = await stream.ReadAsync(chunk.AsMemory(), cancellation)) > 0)
        {
            if (buffer.Length + count > MaximumBytes) throw new ArgumentException("Пакет превышает лимит.");
            buffer.Write(chunk, 0, count);
        }
        cancellation.ThrowIfCancellationRequested();
        var bytes = buffer.ToArray();
        int offset = bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
        try { var json = new UTF8Encoding(false, true).GetString(bytes, offset, bytes.Length - offset); _ = Verify(json); return json; }
        catch (DecoderFallbackException ex) { throw new ArgumentException("Пакет должен быть в UTF-8.", nameof(stream), ex); }
    }
}
