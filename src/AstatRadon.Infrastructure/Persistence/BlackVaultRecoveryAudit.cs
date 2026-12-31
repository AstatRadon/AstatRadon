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
        var results = new List<Result>();
        var seen = new HashSet<(Guid, Guid)>();
        foreach (var (name, stream) in archives)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                var opened = await BlackVaultBackup.OpenAsync(stream, password, cancellation);
                try
                {
                    var status = seen.Add((opened.Operation, opened.Material)) ? "verified" : "duplicate";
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
