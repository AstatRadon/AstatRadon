using System.Text.Json;

namespace AstatRadon.Core.Tools;

/// <summary>Exports aggregate comparison results without endpoints or application metadata.</summary>
public static class SpectreComparisonExport
{
    public static string Create(PcapMetadataReport before, PcapMetadataReport after,
        string beforeSha256, string afterSha256, DateTimeOffset exportedAt)
    {
        static string Hash(string value)
        {
            if (value is null || value.Length != 64 || !value.All(Uri.IsHexDigit))
                throw new ArgumentException("Ожидается SHA-256 в шестнадцатеричном виде.");
            return value.ToUpperInvariant();
        }

        var firstHash = Hash(beforeSha256);
        var secondHash = Hash(afterSha256);
        var comparison = SpectreCaptureComparer.Compare(before, after);
        return JsonSerializer.Serialize(new
        {
            schema = "astatradon.spectre.comparison.v1",
            exportedAtUtc = exportedAt.ToUniversalTime(),
            beforeSha256 = firstHash,
            afterSha256 = secondHash,
            comparison.BeforePackets,
            comparison.AfterPackets,
            comparison.BeforePacketsPerSecond,
            comparison.AfterPacketsPerSecond,
            comparison.Limited,
            limitations = comparison.Limitations,
            protocols = comparison.Protocols.Select(p => new { p.Protocol, p.Before, p.After, p.Difference }),
            limitation = "Rates use observed packet spans. Aggregate differences do not establish an incident."
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
