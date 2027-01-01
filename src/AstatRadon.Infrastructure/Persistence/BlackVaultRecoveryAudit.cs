using System.Security.Cryptography;

namespace AstatRadon.Infrastructure.Persistence;

public static class BlackVaultRecoveryAudit
{
    public sealed record Result(string Archive, Guid? Operation, Guid? Material, string? Sha256, int Bytes, string Status);

    public static async Task<IReadOnlyList<Result>> VerifyAsync(
        IReadOnlyList<(string Name, Stream Stream)> archives, string password, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(archives);
        ArgumentNullException.ThrowIfNull(password);
        if (archives.Count is < 1 or > 32 || password.Length < 12)
            throw new ArgumentException("Выберите 1–32 копии и укажите пароль от 12 символов.");
        if (archives.Any(a => !AstatRadon.Core.Tools.EvidenceFileName.IsValid(a.Name) || a.Stream is null))
            throw new ArgumentException("Укажите допустимые имена архивов без путей и открытые потоки.", nameof(archives));
        var results = new List<Result>();
        var seen = new Dictionary<(Guid, Guid), (string Hash, int Bytes)>();
        foreach (var (name, stream) in archives)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                var opened = await BlackVaultBackup.OpenAsync(stream, password, cancellation);
                try
                {
                    var identity = (opened.Operation, opened.Material);
                    var status = "verified";
                    if (seen.TryGetValue(identity, out var previous))
                        status = previous.Bytes == opened.Content.Length && string.Equals(previous.Hash, opened.Sha256, StringComparison.OrdinalIgnoreCase)
                            ? "duplicate" : "conflict";
                    else
                        seen.Add(identity, (opened.Sha256, opened.Content.Length));
                    results.Add(new(name, opened.Operation, opened.Material, opened.Sha256, opened.Content.Length, status));
                }
                finally { CryptographicOperations.ZeroMemory(opened.Content); }
            }
            catch (Exception ex) when (ex is CryptographicException or InvalidDataException or System.Text.Json.JsonException or FormatException or ArgumentException)
            {
                results.Add(new(name, null, null, null, 0, "failed"));
            }
        }
        return results;
    }
}
