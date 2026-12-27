using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AstatRadon.Infrastructure.Networking;

public sealed record ReleasePackageManifest(
    string Version,
    string Channel,
    string Name,
    long Size,
    string Sha256,
    IReadOnlyList<string> Parts,
    string? Signature = null);

public sealed record ReleaseDownloadProgress(long BytesReceived, long TotalBytes, int PartNumber, int PartCount)
{
    public double Percentage => TotalBytes <= 0 ? 0 : Math.Clamp(BytesReceived * 100d / TotalBytes, 0, 100);
}

public sealed class ReleasePackageDownloader
{
    private const long MaximumPackageBytes = 4L * 1024 * 1024 * 1024;
    private const int MaximumParts = 128;
    private const long MaximumManifestBytes = 128 * 1024;
    private static readonly TimeSpan DefaultReadTimeout = TimeSpan.FromSeconds(30);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };
    private readonly HttpClient client;
    private readonly TimeSpan readTimeout;
    private readonly string? trustedPublisherPublicKeyPem;

    public ReleasePackageDownloader(HttpClient client, TimeSpan? readTimeout = null, string? trustedPublisherPublicKeyPem = null)
    {
        this.client = client ?? throw new ArgumentNullException(nameof(client));
        this.readTimeout = readTimeout ?? DefaultReadTimeout;
        this.trustedPublisherPublicKeyPem = string.IsNullOrWhiteSpace(trustedPublisherPublicKeyPem) ? null : trustedPublisherPublicKeyPem;
        if (this.readTimeout <= TimeSpan.Zero || this.readTimeout == Timeout.InfiniteTimeSpan)
            throw new ArgumentOutOfRangeException(nameof(readTimeout), "The release response read timeout must be finite and positive.");
        if (this.trustedPublisherPublicKeyPem is not null)
        {
            if (!this.trustedPublisherPublicKeyPem.Contains("-----BEGIN PUBLIC KEY-----", StringComparison.Ordinal) &&
                !this.trustedPublisherPublicKeyPem.Contains("-----BEGIN RSA PUBLIC KEY-----", StringComparison.Ordinal))
                throw new ArgumentException("The trusted publisher key must contain a public-key PEM block, never a private key.", nameof(trustedPublisherPublicKeyPem));
            using var rsa = RSA.Create();
            try { rsa.ImportFromPem(this.trustedPublisherPublicKeyPem); }
            catch (CryptographicException ex) { throw new ArgumentException("The trusted publisher key must be a valid RSA public key in PEM format.", nameof(trustedPublisherPublicKeyPem), ex); }
            if (rsa.KeySize < 2048) throw new ArgumentException("The trusted publisher RSA key must be at least 2048 bits.", nameof(trustedPublisherPublicKeyPem));
        }
    }

    public async Task<ReleasePackageManifest> GetManifestAsync(Uri downloadRoot, CancellationToken cancellationToken = default)
    {
        ValidateDownloadRoot(downloadRoot);
        var uri = new Uri(downloadRoot, "release.json");
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        using var response = await SendWithTimeoutAsync(request, cancellationToken);
        EnsureSameOriginResponse(response, uri);
        if (response.StatusCode != HttpStatusCode.OK)
            throw new HttpRequestException($"Сервер релизов вернул HTTP {(int)response.StatusCode}.");
        if (response.Content.Headers.ContentLength is long manifestLength && manifestLength > MaximumManifestBytes)
            throw new InvalidDataException("Манифест релиза превышает допустимый размер.");

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var boundedManifest = new MemoryStream((int)Math.Min(response.Content.Headers.ContentLength ?? 4096, MaximumManifestBytes));
        var buffer = new byte[8192];
        while (true)
        {
            var count = await ReadWithTimeoutAsync(stream, buffer, cancellationToken);
            if (count == 0) break;
            if (boundedManifest.Length + count > MaximumManifestBytes)
                throw new InvalidDataException("Манифест релиза превышает допустимый размер.");
            await boundedManifest.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
        }

        boundedManifest.Position = 0;
        var manifest = await JsonSerializer.DeserializeAsync<ReleasePackageManifest>(boundedManifest, Json, cancellationToken)
            ?? throw new InvalidDataException("Пустой манифест релиза.");
        ValidateManifest(manifest);
        return manifest;
    }

    public async Task<string> DownloadAndVerifyAsync(
        Uri downloadRoot,
        ReleasePackageManifest manifest,
        string destinationDirectory,
        IProgress<ReleaseDownloadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ValidateDownloadRoot(downloadRoot);
        ValidateManifest(manifest);
        if (string.IsNullOrWhiteSpace(destinationDirectory)) throw new ArgumentException("Укажите папку загрузки.", nameof(destinationDirectory));

        var directory = Path.GetFullPath(destinationDirectory);
        Directory.CreateDirectory(directory);
        var destination = UniqueDestination(directory, manifest.Name);
        var temporary = Path.Combine(directory, $".{Guid.NewGuid():N}.download");
        long received = 0;

        try
        {
            await using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                for (var index = 0; index < manifest.Parts.Count; index++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var part = manifest.Parts[index];
                    var uri = new Uri(downloadRoot, part);
                    using var request = new HttpRequestMessage(HttpMethod.Get, uri);
                    using var response = await SendWithTimeoutAsync(request, cancellationToken);
                    EnsureSameOriginResponse(response, uri);
                    if (response.StatusCode != HttpStatusCode.OK)
                        throw new HttpRequestException($"Часть {index + 1} не загружена: HTTP {(int)response.StatusCode}.");
                    if (response.Content.Headers.ContentLength is long partLength && partLength > manifest.Size - received)
                        throw new InvalidDataException("Часть пакета превышает оставшийся размер из манифеста.");

                    await using var input = await response.Content.ReadAsStreamAsync(cancellationToken);
                    var buffer = new byte[128 * 1024];
                    while (true)
                    {
                        var count = await ReadWithTimeoutAsync(input, buffer, cancellationToken);
                        if (count == 0) break;
                        received = checked(received + count);
                        if (received > manifest.Size) throw new InvalidDataException("Загруженный файл превышает размер из манифеста.");
                        await output.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
                        progress?.Report(new ReleaseDownloadProgress(received, manifest.Size, index + 1, manifest.Parts.Count));
                    }
                }

                await output.FlushAsync(cancellationToken);
            }

            if (received != manifest.Size) throw new InvalidDataException($"Размер не совпадает: загружено {received} байт, в манифесте {manifest.Size}.");
            await using (var verification = new FileStream(temporary, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                var actualHash = await SHA256.HashDataAsync(verification, cancellationToken);
                var expectedHash = Convert.FromHexString(manifest.Sha256);
                if (!CryptographicOperations.FixedTimeEquals(actualHash, expectedHash))
                    throw new InvalidDataException("SHA-256 пакета не совпадает с опубликованным манифестом.");
            }

            VerifyPublisherSignature(manifest);

            File.Move(temporary, destination, overwrite: false);
            return destination;
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private async Task<HttpResponseMessage> SendWithTimeoutAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(readTimeout);
        try
        {
            return await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"Сервер релизов не прислал заголовки ответа за {readTimeout.TotalSeconds:0} секунд.", ex);
        }
    }

    private async Task<int> ReadWithTimeoutAsync(Stream stream, Memory<byte> buffer, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(readTimeout);
        try
        {
            return await stream.ReadAsync(buffer, timeout.Token);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"Сервер релизов не передавал данные {readTimeout.TotalSeconds:0} секунд.", ex);
        }
    }

    public static void ValidateManifest(ReleasePackageManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Version) || !Version.TryParse(manifest.Version.TrimStart('v', 'V'), out _))
            throw new InvalidDataException("В манифесте указана некорректная версия релиза.");
        if (manifest.Channel is not ("Stable" or "Beta" or "Alpha"))
            throw new InvalidDataException("В манифесте указан неизвестный канал релиза.");
        if (string.IsNullOrWhiteSpace(manifest.Name) || !Regex.IsMatch(manifest.Name, "^[A-Za-z0-9._-]+\\.zip$", RegexOptions.CultureInvariant))
            throw new InvalidDataException("Имя ZIP-пакета содержит недопустимые символы.");
        if (manifest.Size is <= 0 or > MaximumPackageBytes)
            throw new InvalidDataException("Размер пакета выходит за допустимые пределы.");
        if (manifest.Sha256 is null || !Regex.IsMatch(manifest.Sha256, "^[A-Fa-f0-9]{64}$", RegexOptions.CultureInvariant))
            throw new InvalidDataException("Манифест не содержит корректную SHA-256.");
        if (manifest.Parts is null || manifest.Parts.Count is 0 or > MaximumParts)
            throw new InvalidDataException("Количество частей пакета недопустимо.");
        for (var index = 0; index < manifest.Parts.Count; index++)
            if (!string.Equals(manifest.Parts[index], $"part-{index}.bin", StringComparison.Ordinal))
                throw new InvalidDataException("Список частей должен содержать последовательные имена part-0.bin, part-1.bin и далее.");
    }

    /// <summary>Returns the stable UTF-8 bytes that the publisher signs with RSA-PSS/SHA-256.</summary>
    public static byte[] GetSignaturePayload(ReleasePackageManifest manifest)
    {
        ValidateManifest(manifest);
        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteString("version", manifest.Version);
            writer.WriteString("channel", manifest.Channel);
            writer.WriteString("name", manifest.Name);
            writer.WriteNumber("size", manifest.Size);
            writer.WriteString("sha256", manifest.Sha256.ToUpperInvariant());
            writer.WriteStartArray("parts");
            foreach (var part in manifest.Parts) writer.WriteStringValue(part);
            writer.WriteEndArray();
            writer.WriteEndObject();
        }
        return buffer.ToArray();
    }

    private void VerifyPublisherSignature(ReleasePackageManifest manifest)
    {
        if (trustedPublisherPublicKeyPem is null)
        {
            if (!string.IsNullOrWhiteSpace(manifest.Signature))
                throw new InvalidDataException("Манифест содержит подпись, но доверенный ключ издателя не настроен.");
            return; // SHA-256-only download remains manual; the application has no auto-install path.
        }
        if (string.IsNullOrWhiteSpace(manifest.Signature))
            throw new InvalidDataException("Манифест релиза не содержит обязательную подпись издателя.");

        if (manifest.Signature.Length > 1024)
            throw new InvalidDataException("Подпись издателя превышает допустимую длину.");
        byte[] signature;
        try { signature = Convert.FromBase64String(manifest.Signature); }
        catch (FormatException ex) { throw new InvalidDataException("Подпись издателя имеет некорректный формат.", ex); }
        using var rsa = RSA.Create();
        rsa.ImportFromPem(trustedPublisherPublicKeyPem);
        if (signature.Length != rsa.KeySize / 8)
            throw new InvalidDataException("Подпись издателя имеет некорректную длину.");
        if (!rsa.VerifyData(GetSignaturePayload(manifest), signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pss))
            throw new InvalidDataException("Подпись издателя релиза недействительна.");
    }

    private static void ValidateDownloadRoot(Uri root)
    {
        if (!root.IsAbsoluteUri || root.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(root.UserInfo) ||
            !string.IsNullOrEmpty(root.Query) || !string.IsNullOrEmpty(root.Fragment) || !root.AbsolutePath.EndsWith("/download/", StringComparison.OrdinalIgnoreCase) ||
            !(root.IdnHost.Equals("astatradon.online", StringComparison.OrdinalIgnoreCase) || root.IsLoopback))
            throw new InvalidOperationException("Пакет можно загружать только из HTTPS-каталога релизов AstatRadon.");
    }

    private static void EnsureSameOriginResponse(HttpResponseMessage response, Uri requested)
    {
        var finalUri = response.RequestMessage?.RequestUri;
        if (finalUri is null || finalUri.Scheme != Uri.UriSchemeHttps || !SameOrigin(finalUri, requested))
            throw new HttpRequestException("Сервер релизов перенаправил запрос на другой адрес.");
    }

    private static bool SameOrigin(Uri left, Uri right) =>
        left.Scheme.Equals(right.Scheme, StringComparison.OrdinalIgnoreCase) &&
        left.IdnHost.Equals(right.IdnHost, StringComparison.OrdinalIgnoreCase) && left.Port == right.Port;

    private static string UniqueDestination(string directory, string fileName)
    {
        var candidate = Path.Combine(directory, fileName);
        if (!File.Exists(candidate)) return candidate;
        var name = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName);
        for (var suffix = 2; suffix < 10_000; suffix++)
        {
            candidate = Path.Combine(directory, $"{name} ({suffix}){extension}");
            if (!File.Exists(candidate)) return candidate;
        }
        throw new IOException("Не удалось выбрать свободное имя файла для релиза.");
    }
}
