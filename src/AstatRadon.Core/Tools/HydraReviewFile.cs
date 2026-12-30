using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstatRadon.Core.Tools;

public sealed record HydraReviewFile(int Version, string ScenarioSha256, IReadOnlyList<RedTeamTabletopFinding> Findings)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        MaxDepth = 8,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public static string Fingerprint(HydraScenarioDefinition definition)
    {
        var normalized = HydraScenarioDefinition.Validate(definition);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(normalized, Options))));
    }

    public static string Export(HydraScenarioDefinition definition, IReadOnlyList<RedTeamTabletopFinding> findings)
    {
        _ = HydraScenarioPlanner.Assess(definition, findings);
        return JsonSerializer.Serialize(new HydraReviewFile(1, Fingerprint(definition), findings), Options);
    }

    public sealed record ReviewChange(string TechniqueId, RedTeamTabletopFinding Before, RedTeamTabletopFinding After);

    public static IReadOnlyList<ReviewChange> Compare(string beforeJson, string afterJson, HydraScenarioDefinition definition)
    {
        var before = Import(beforeJson, definition);
        var after = Import(afterJson, definition);
        var steps = HydraScenarioDefinition.Validate(definition).Steps;
        return steps.Select((step, index) => new ReviewChange(step.TechniqueId, before[index], after[index]))
            .Where(change => change.Before != change.After).ToArray();
    }
    public static async Task<string> ReadAsync(Stream stream, HydraScenarioDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        cancellationToken.ThrowIfCancellationRequested();
        using var buffer = new MemoryStream();
        var chunk = new byte[4096];
        while (true)
        {
            int count = await stream.ReadAsync(chunk.AsMemory(), cancellationToken);
            if (count == 0) break;
            if (buffer.Length + count > 16384)
                throw new ArgumentException("Hydra review exceeds the byte limit.", nameof(stream));
            buffer.Write(chunk, 0, count);
        }
        var bytes = buffer.ToArray();
        int offset = bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
        string json;
        try { json = new UTF8Encoding(false, true).GetString(bytes, offset, bytes.Length - offset); }
        catch (DecoderFallbackException ex) { throw new ArgumentException("Hydra review must be UTF-8.", nameof(stream), ex); }
        _ = Import(json, definition);
        return json;
    }

    public static IReadOnlyList<RedTeamTabletopFinding> Import(string json, HydraScenarioDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > 16384) throw new ArgumentException("Файл оценки HYDRA слишком большой.");
        HydraReviewFile? review;
        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 8 });
            if (!AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(document.RootElement))
                throw new ArgumentException("Duplicate Hydra review fields.");
            review = document.RootElement.Deserialize<HydraReviewFile>(Options);
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный файл оценки HYDRA.", ex); }
        if (review is null || review.Version != 1 || review.ScenarioSha256 != Fingerprint(definition) || review.Findings is null)
            throw new ArgumentException("Оценка относится к другому сценарию или версии.");
        _ = HydraScenarioPlanner.Assess(definition, review.Findings);
        return review.Findings;
    }
}
