using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace AstatRadon.Infrastructure.Persistence;

/// <summary>Stores local evidence as DPAPI-protected chunks bound to the current Windows user.</summary>
public static class EvidenceVaultStore
{
    public const long MaxEvidenceBytes = 100L * 1024 * 1024;
    private const int ChunkBytes = 64 * 1024;
    private const int MaxProtectedChunkBytes = ChunkBytes + 4096;
    public const long MaxEncryptedBytes = MaxEvidenceBytes * 2;
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("ARVEVID1");

    public static bool IsEncryptedCopy(string path) => string.Equals(Path.GetExtension(path), ".arve", StringComparison.OrdinalIgnoreCase);

    public static async Task<(long Size, string Sha256)> SaveEncryptedCopyAsync(
        string sourcePath,
        string destinationPath,
        CancellationToken cancellationToken = default)
    {
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Локальное шифрование Evidence Vault требует Windows DPAPI.");
        cancellationToken.ThrowIfCancellationRequested();

        var entropy = RandomNumberGenerator.GetBytes(32);
        var buffer = new byte[ChunkBytes];
        var lengthBytes = new byte[sizeof(int)];
        long total = 0;
        string temporaryPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(destinationPath))!, $".{Guid.NewGuid():N}.arve.tmp");
        bool temporaryCreated = false;
        try
        {
            await using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, ChunkBytes, useAsync: true);
            if (source.Length > MaxEvidenceBytes) throw new InvalidDataException("Файл превышает лимит 100 МиБ.");
            cancellationToken.ThrowIfCancellationRequested();
            await using var target = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, ChunkBytes, useAsync: true);
            temporaryCreated = true;
            await target.WriteAsync(Magic, cancellationToken);
            await target.WriteAsync(entropy, cancellationToken);
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

            while (true)
            {
                var read = await source.ReadAsync(buffer.AsMemory(), cancellationToken);
                if (read == 0) break;
                total += read;
                if (total > MaxEvidenceBytes) throw new InvalidDataException("Файл превысил лимит 100 МиБ во время копирования.");
                hash.AppendData(buffer, 0, read);
                var plainChunk = buffer.AsSpan(0, read).ToArray();
                byte[] protectedChunk;
                try { protectedChunk = ProtectedData.Protect(plainChunk, entropy, DataProtectionScope.CurrentUser); }
                finally { CryptographicOperations.ZeroMemory(plainChunk); }
                if (protectedChunk.Length > MaxProtectedChunkBytes) throw new InvalidDataException("Размер защищённого блока превышает допустимый предел.");
                BinaryPrimitives.WriteInt32LittleEndian(lengthBytes, protectedChunk.Length);
                await target.WriteAsync(lengthBytes, cancellationToken);
                await target.WriteAsync(protectedChunk, cancellationToken);
                CryptographicOperations.ZeroMemory(buffer.AsSpan(0, read));
                CryptographicOperations.ZeroMemory(protectedChunk);
            }

            BinaryPrimitives.WriteInt32LittleEndian(lengthBytes, 0);
            await target.WriteAsync(lengthBytes, cancellationToken);
            await target.FlushAsync(cancellationToken);
            var digest = Convert.ToHexString(hash.GetHashAndReset());
            await target.DisposeAsync();
            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, destinationPath);
            temporaryCreated = false;
            return (total, digest);
        }
        catch
        {
            // CreateNew can fail because the destination already exists. Never delete that file.
            if (temporaryCreated && File.Exists(temporaryPath)) File.Delete(temporaryPath);
            throw;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(buffer);
            CryptographicOperations.ZeroMemory(entropy);
            CryptographicOperations.ZeroMemory(lengthBytes);
        }
    }

    public static async Task<(bool Match, long Size, string Sha256, string Message)> VerifyEncryptedCopyAsync(
        string path,
        string expectedSha256,
        CancellationToken cancellationToken = default)
    {
        if (expectedSha256 is null || expectedSha256.Length != 64 || !expectedSha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Ожидается SHA-256 из 64 шестнадцатеричных символов.", nameof(expectedSha256));
        cancellationToken.ThrowIfCancellationRequested();
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Проверка зашифрованного Evidence Vault требует Windows DPAPI.");
        await using var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, ChunkBytes, useAsync: true);
        if (source.Length > MaxEncryptedBytes) throw new InvalidDataException("Зашифрованная копия превышает допустимый размер.");
        var header = new byte[Magic.Length + 32];
        await source.ReadExactlyAsync(header, cancellationToken);
        if (!header.AsSpan(0, Magic.Length).SequenceEqual(Magic)) throw new InvalidDataException("Формат зашифрованной копии не распознан.");
        var entropy = header.AsSpan(Magic.Length, 32).ToArray();
        var lengthBytes = new byte[sizeof(int)];
        var ciphertext = new byte[MaxProtectedChunkBytes];
        long total = 0;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        try
        {
            while (true)
            {
                await source.ReadExactlyAsync(lengthBytes, cancellationToken);
                var length = BinaryPrimitives.ReadInt32LittleEndian(lengthBytes);
                if (length == 0)
                {
                    if (source.Position != source.Length) throw new InvalidDataException("В зашифрованной копии обнаружены данные после маркера конца.");
                    break;
                }
                if (length < 1 || length > MaxProtectedChunkBytes) throw new InvalidDataException("Размер блока зашифрованной копии некорректен.");
                if (source.Position + length > MaxEncryptedBytes) throw new InvalidDataException("Зашифрованная копия превышает допустимый размер.");
                await source.ReadExactlyAsync(ciphertext.AsMemory(0, length), cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                var protectedChunk = ciphertext.AsSpan(0, length).ToArray();
                byte[] plain;
                try { plain = ProtectedData.Unprotect(protectedChunk, entropy, DataProtectionScope.CurrentUser); }
                finally { CryptographicOperations.ZeroMemory(protectedChunk); }
                try
                {
                    if (plain.Length is < 1 or > ChunkBytes) throw new InvalidDataException("Размер расшифрованного блока некорректен.");
                    total += plain.Length;
                    if (total > MaxEvidenceBytes) throw new InvalidDataException("Зашифрованная копия превышает лимит 100 МиБ.");
                    hash.AppendData(plain);
                }
                finally { CryptographicOperations.ZeroMemory(plain); }
            }

            cancellationToken.ThrowIfCancellationRequested();
            var actual = Convert.ToHexString(hash.GetHashAndReset());
            var match = CryptographicOperations.FixedTimeEquals(Convert.FromHexString(actual), Convert.FromHexString(expectedSha256));
            return (match, total, actual, match ? "Совпадает" : "SHA-256 не совпадает с записью расследования.");
        }
        finally
        {
            CryptographicOperations.ZeroMemory(header);
            CryptographicOperations.ZeroMemory(entropy);
            CryptographicOperations.ZeroMemory(lengthBytes);
            CryptographicOperations.ZeroMemory(ciphertext);
        }
    }
}
