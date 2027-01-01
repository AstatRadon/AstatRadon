using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Portable, unsigned response handoff. Integrity checks do not establish authorship.</summary>
public static class IncidentResponsePackage
{
    public const int MaximumBytes = 524288;
    private sealed record Package(int Version, DateTimeOffset GeneratedAtUtc, string PlanJson, string PlanSha256, string ReportMarkdown, string ReportSha256);
    private static string Digest(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public static string Create(IncidentResponseDocument plan, DateTimeOffset generatedAt)
    {
        if (generatedAt == default) throw new ArgumentException("Укажите время передачи.");
        var json = IncidentResponsePlan.Export(plan);
        var report = IncidentResponseHandoff.Create(plan, generatedAt);
        var package = JsonSerializer.Serialize(new Package(1, generatedAt.ToUniversalTime(), json, Digest(json), report, Digest(report)));
        if (Encoding.UTF8.GetByteCount(package) > MaximumBytes) throw new ArgumentException("Пакет превышает лимит.");
        return package;
    }

    public static IncidentResponseDocument Verify(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (Encoding.UTF8.GetByteCount(json) > MaximumBytes) throw new ArgumentException("Пакет превышает лимит.");
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 4 });
            if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new ArgumentException("Некорректный пакет.");
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var field in doc.RootElement.EnumerateObject())
                if (!names.Add(field.Name)) throw new ArgumentException("Повторяющееся поле пакета.");
            if (!doc.RootElement.TryGetProperty("GeneratedAtUtc", out var timestamp) ||
                timestamp.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(timestamp.GetString()) ||
                IncidentResponsePlan.ParseReviewTime(timestamp.GetString()) is null)
                throw new ArgumentException("Укажите время передачи с часовым поясом.");
            var package = JsonSerializer.Deserialize<Package>(json, new JsonSerializerOptions {
                UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow, MaxDepth = 4
            }) ?? throw new ArgumentException("Пустой пакет.");
            if (names.Count != 6 || package.Version != 1 || package.GeneratedAtUtc == default ||
                package.PlanJson is null || package.ReportMarkdown is null ||
                package.PlanSha256 != Digest(package.PlanJson) || package.ReportSha256 != Digest(package.ReportMarkdown))
                throw new ArgumentException("Нарушена целостность пакета.");
            var plan = IncidentResponsePlan.Import(package.PlanJson);
            // Older packages used the host's line endings. Check the original digest
            // first, then compare normalized reports across Windows and Unix.
            static string Normalize(string value) => value.Replace("\r\n", "\n");
            if (Normalize(IncidentResponseHandoff.Create(plan, package.GeneratedAtUtc, true, package.PlanJson)) != Normalize(package.ReportMarkdown) &&
                Normalize(IncidentResponseHandoff.Create(plan, package.GeneratedAtUtc, false, package.PlanJson)) != Normalize(package.ReportMarkdown))
                throw new ArgumentException("Отчёт не соответствует плану.");
            return plan;
        }
        catch (JsonException ex) { throw new ArgumentException("Некорректный JSON пакета.", nameof(json), ex); }
    }

    public static async Task<IncidentResponseDocument> VerifyAsync(Stream stream, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int read;
        while ((read = await stream.ReadAsync(chunk.AsMemory(), cancellation)) > 0)
        {
            if (buffer.Length + read > MaximumBytes) throw new ArgumentException("Пакет превышает лимит.");
            buffer.Write(chunk, 0, read);
        }
        cancellation.ThrowIfCancellationRequested();
        string json;
        try { json = new UTF8Encoding(false, true).GetString(buffer.GetBuffer(), 0, (int)buffer.Length); }
        catch (DecoderFallbackException ex) { throw new ArgumentException("Пакет должен быть в UTF-8.", nameof(stream), ex); }
        return Verify(json);
    }
}
