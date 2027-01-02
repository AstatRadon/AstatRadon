using AstatRadon.Application.Tools;
using AstatRadon.Core.Diagnostics;
using AstatRadon.Application.Authentication;
using AstatRadon.Core.Models;
using AstatRadon.Core.Tools;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;
using AstatRadon.Server;
using AstatRadon.Desktop.Services;
using AstatRadon.Desktop;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO.Compression;
using System.Xml.Linq;

await VerifyCoreFixturesAsync();

static void Check(bool passed, string test)
{
    if (!passed)
        throw new InvalidOperationException(test);
    Console.WriteLine($"PASS {test}");
}

static byte[] BuildClassicPcap(bool littleEndian, uint linkType, byte[] packet, uint originalLength, uint fraction = 123_456)
{
    var data = new byte[24 + 16 + packet.Length];
    var magic = littleEndian ? new byte[] { 0xD4, 0xC3, 0xB2, 0xA1 } : new byte[] { 0xA1, 0xB2, 0xC3, 0xD4 };
    magic.CopyTo(data, 0);
    if (littleEndian)
    {
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(4, 2), 2);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(6, 2), 4);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(16, 4), 65_535);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(20, 4), linkType);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(24, 4), 1_700_000_000);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(28, 4), fraction);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(32, 4), (uint)packet.Length);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(36, 4), originalLength);
    }
    else
    {
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(data.AsSpan(4, 2), 2);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(data.AsSpan(6, 2), 4);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(16, 4), 65_535);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(20, 4), linkType);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(24, 4), 1_700_000_000);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(28, 4), fraction);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(32, 4), (uint)packet.Length);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(36, 4), originalLength);
    }
    packet.CopyTo(data, 40);
    return data;
}

static byte[] BuildClassicPcapPackets(bool littleEndian, uint linkType, params byte[][] packets)
{
    using var stream = new MemoryStream();
    stream.Write(BuildClassicPcap(littleEndian, linkType, packets[0], (uint)packets[0].Length).AsSpan(0, 24));
    for (var i = 0; i < packets.Length; i++)
    {
        var single = BuildClassicPcap(littleEndian, linkType, packets[i], (uint)packets[i].Length);
        stream.Write(single.AsSpan(24));
    }
    return stream.ToArray();
}

static byte[] BuildPcapNg(byte[] packet, bool corruptFinalLength = false, bool littleEndian = true, ushort linkType = 1)
{
    using var stream = new MemoryStream();
    void U16(Span<byte> span, ushort value) { if (littleEndian) System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(span, value); else System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(span, value); }
    void U32(Span<byte> span, uint value) { if (littleEndian) System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(span, value); else System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(span, value); }
    void AddBlock(uint type, byte[] body, int padding = 0)
    {
        var length = 12 + body.Length + padding;
        Span<byte> header = stackalloc byte[8]; U32(header, type); U32(header[4..], (uint)length); stream.Write(header);
        stream.Write(body);
        if (padding > 0) stream.Write(new byte[padding]);
        Span<byte> trailer = stackalloc byte[4]; U32(trailer, corruptFinalLength && type == 6 ? (uint)(length + 4) : (uint)length); stream.Write(trailer);
    }
    var section = new byte[16];
    if (littleEndian) { section[0] = 0x4D; section[1] = 0x3C; section[2] = 0x2B; section[3] = 0x1A; }
    else { section[0] = 0x1A; section[1] = 0x2B; section[2] = 0x3C; section[3] = 0x4D; }
    U16(section.AsSpan(4, 2), 1); U16(section.AsSpan(6, 2), 0);
    AddBlock(0x0A0D0D0A, section);
    var iface = new byte[8]; U16(iface.AsSpan(0, 2), linkType); U32(iface.AsSpan(4, 4), 65_535);
    AddBlock(1, iface);
    var paddedPacket = new byte[(packet.Length + 3) & ~3]; packet.CopyTo(paddedPacket, 0);
    var enhanced = new byte[20 + paddedPacket.Length];
    U32(enhanced.AsSpan(0, 4), 0); U32(enhanced.AsSpan(4, 4), (uint)(1_700_000_000_123_456UL >> 32));
    U32(enhanced.AsSpan(8, 4), (uint)(1_700_000_000_123_456UL & uint.MaxValue)); U32(enhanced.AsSpan(12, 4), (uint)packet.Length);
    U32(enhanced.AsSpan(16, 4), (uint)packet.Length); paddedPacket.CopyTo(enhanced, 20);
    AddBlock(6, enhanced, 0);
    if (corruptFinalLength)
    {
        var result = stream.ToArray();
        U32(result.AsSpan(result.Length - 4), (uint)result.Length);
        return result;
    }
    return stream.ToArray();
}

static byte[] BuildPcapNgPackets(byte[][] packets, bool littleEndian = true, ushort linkType = 1, bool reverseTimes = false)
{
    using var stream = new MemoryStream();
    void U16(Span<byte> span, ushort value) { if (littleEndian) System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(span, value); else System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(span, value); }
    void U32(Span<byte> span, uint value) { if (littleEndian) System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(span, value); else System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(span, value); }
    void AddBlock(uint type, byte[] body)
    {
        var length = 12 + body.Length; Span<byte> header = stackalloc byte[8]; U32(header, type); U32(header[4..], (uint)length); stream.Write(header); stream.Write(body);
        Span<byte> trailer = stackalloc byte[4]; U32(trailer, (uint)length); stream.Write(trailer);
    }
    var section = new byte[16];
    if (littleEndian) { section[0] = 0x4D; section[1] = 0x3C; section[2] = 0x2B; section[3] = 0x1A; }
    else { section[0] = 0x1A; section[1] = 0x2B; section[2] = 0x3C; section[3] = 0x4D; }
    U16(section.AsSpan(4, 2), 1); AddBlock(0x0A0D0D0A, section);
    var iface = new byte[8]; U16(iface.AsSpan(0, 2), linkType); U32(iface.AsSpan(4, 4), 65_535); AddBlock(1, iface);
    for (var index = 0; index < packets.Length; index++)
    {
        var packet = packets[index]; var paddedPacket = new byte[(packet.Length + 3) & ~3]; packet.CopyTo(paddedPacket, 0);
        var enhanced = new byte[20 + paddedPacket.Length]; U32(enhanced.AsSpan(0, 4), 0);
        var timestamp = 1_700_000_000_000_000UL + (uint)(reverseTimes ? packets.Length - 1 - index : index);
        U32(enhanced.AsSpan(4, 4), (uint)(timestamp >> 32)); U32(enhanced.AsSpan(8, 4), (uint)timestamp);
        U32(enhanced.AsSpan(12, 4), (uint)packet.Length); U32(enhanced.AsSpan(16, 4), (uint)packet.Length); paddedPacket.CopyTo(enhanced, 20);
        AddBlock(6, enhanced);
    }
    return stream.ToArray();
}

static byte[] BuildEthernetTcpFrame(byte[] payload, ushort destinationPort, uint sequence = 0)
{
    var frame = new byte[14 + 20 + 20 + payload.Length];
    System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(12, 2), 0x0800);
    frame[14] = 0x45; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(16, 2), (ushort)(40 + payload.Length)); frame[23] = 6;
    new byte[] { 192, 0, 2, 10 }.CopyTo(frame, 26); new byte[] { 198, 51, 100, 20 }.CopyTo(frame, 30);
    System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(34, 2), 51_000);
    System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(36, 2), destinationPort);
    System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(38, 4), sequence);
    frame[46] = 0x50;
    frame[47] = 0x18;
    payload.CopyTo(frame, 54);
    return frame;
}

Check(TlsCertificatePolicy.IsTrusted(SslPolicyErrors.None) &&
      !TlsCertificatePolicy.IsTrusted(SslPolicyErrors.RemoteCertificateNameMismatch) &&
      !TlsCertificatePolicy.IsTrusted(SslPolicyErrors.RemoteCertificateChainErrors) &&
      !TlsCertificatePolicy.IsTrusted(SslPolicyErrors.RemoteCertificateNotAvailable) &&
      !TlsCertificatePolicy.IsTrusted(SslPolicyErrors.RemoteCertificateNameMismatch | SslPolicyErrors.RemoteCertificateChainErrors),
    "TLS certificate policy trusts only certificates with no platform validation errors");

static async Task<bool> VerifyPinnedHostConnectionAsync()
{
    using var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    var port = ((IPEndPoint)listener.LocalEndpoint).Port;
    var resolutionCount = 0;
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    var acceptedTask = listener.AcceptTcpClientAsync(timeout.Token);
    using var connected = await PinnedHostConnection.ConnectAsync(
        "scope.example.test",
        port,
        (host, _) =>
        {
            resolutionCount++;
            return Task.FromResult(host == "scope.example.test" ? new[] { IPAddress.Loopback } : Array.Empty<IPAddress>());
        },
        timeout.Token);
    using var accepted = await acceptedTask;
    return resolutionCount == 1 &&
           ((IPEndPoint)accepted.Client.RemoteEndPoint!).Address.Equals(IPAddress.Loopback) &&
           ((IPEndPoint)connected.Client.RemoteEndPoint!).Address.Equals(IPAddress.Loopback);
}

Check(await VerifyPinnedHostConnectionAsync(),
    "Authorized TLS probes connect to an address from the single validated DNS resolution");

static string FindRepositoryRoot()
{
    var configuredRoot = Environment.GetEnvironmentVariable("ASTATRADON_REPO_ROOT");
    if (!string.IsNullOrWhiteSpace(configuredRoot) &&
        Directory.Exists(Path.Combine(configuredRoot, "src", "AstatRadon.Desktop")))
        return Path.GetFullPath(configuredRoot);

    for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
    {
        if (Directory.Exists(Path.Combine(directory.FullName, "src", "AstatRadon.Desktop")) &&
            Directory.Exists(Path.Combine(directory.FullName, "tests", "AstatRadon.Smoke")))
            return directory.FullName;
    }

    throw new DirectoryNotFoundException("Set ASTATRADON_REPO_ROOT to the checked-out AstatRadon source directory.");
}

var repositoryRoot = FindRepositoryRoot();
var defaultAppDataDirectory = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon");
var qaProfileName = "smoke-profile-" + Guid.NewGuid().ToString("N");
Check(AppDataDirectory.Resolve(Array.Empty<string>()) == defaultAppDataDirectory,
    "Default app data directory remains unchanged without a QA profile");
Check(AppDataDirectory.Resolve(new[] { "--qa-profile", qaProfileName }) ==
      Path.Combine(defaultAppDataDirectory, "QAProfiles", qaProfileName) &&
      AppDataDirectory.Resolve(new[] { "--qa-profile=" + qaProfileName }) ==
      Path.Combine(defaultAppDataDirectory, "QAProfiles", qaProfileName),
    "Both QA profile argument forms resolve beneath the dedicated profile directory");
foreach (var invalidProfileArguments in new[]
         {
             new[] { "--qa-profile" },
             new[] { "--qa-profile", "../outside" },
             new[] { "--qa-profile", "a/b" },
             new[] { "--qa-profile", "one", "--qa-profile", "two" }
         })
{
    var rejected = false;
    try { _ = AppDataDirectory.Resolve(invalidProfileArguments); }
    catch (ArgumentException) { rejected = true; }
    if (!rejected) throw new InvalidOperationException("Unsafe QA profile arguments must be rejected.");
}
Check(!Directory.Exists(Path.Combine(defaultAppDataDirectory, "QAProfiles", qaProfileName)),
    "Resolving a QA profile does not create or alter user data");
var profileResolverSource = File.ReadAllText(Path.Combine(
    repositoryRoot, "src", "AstatRadon.Infrastructure", "Persistence", "AppDataDirectory.cs"));
var qaDesktopAppSource = File.ReadAllText(Path.Combine(repositoryRoot, "src", "AstatRadon.Desktop", "App.xaml.cs"));
var qaLauncherSource = File.ReadAllText(Path.Combine(repositoryRoot, "src", "AstatRadon.Startup", "Startup.cs"));
Check(profileResolverSource.Contains("QAProfiles", StringComparison.Ordinal) &&
      qaDesktopAppSource.Contains("AppDataDirectory.Resolve()", StringComparison.Ordinal) &&
      qaLauncherSource.Contains("startInfo.ArgumentList.Add(\"--qa-profile\")", StringComparison.Ordinal),
    "Desktop data stores use the shared QA profile and the launcher forwards it");
var startupWindowSource = File.ReadAllText(Path.Combine(
    repositoryRoot, "src", "AstatRadon.Desktop", "MainWindow.cs"));
var workspaceInitializationSource = startupWindowSource.Substring(
    startupWindowSource.IndexOf("public async Task InitializeWorkspaceAsync()", StringComparison.Ordinal));
Check(workspaceInitializationSource.IndexOf("await localStore.InitializeAsync()", StringComparison.Ordinal) >= 0 &&
      workspaceInitializationSource.IndexOf("await localStore.InitializeAsync()", StringComparison.Ordinal) <
      workspaceInitializationSource.IndexOf("localStore.GetSettingAsync", StringComparison.Ordinal),
    "A fresh Desktop profile initializes its local SQLite schema before the first settings read");
var startupLauncherSource = File.ReadAllText(Path.Combine(
    repositoryRoot, "src", "AstatRadon.Startup", "Startup.cs"));

var localFileHashPosition = startupWindowSource.IndexOf("HashLocalFileBoundedAsync(file.Path, maxAnalysisBytes, runToken)", StringComparison.Ordinal);
var localFileExifLimitPosition = startupWindowSource.IndexOf("entry.Item2 == \"file.exif\" && fileInfo.Length > 20L * 1024 * 1024", StringComparison.Ordinal);
var localFileReadPosition = localFileExifLimitPosition < 0 ? -1 : startupWindowSource.IndexOf("ReadLocalFileBoundedAsync(file.Path, 20L * 1024 * 1024, runToken)", localFileExifLimitPosition, StringComparison.Ordinal);
Check(localFileHashPosition >= 0 && localFileExifLimitPosition >= 0 && localFileReadPosition > localFileExifLimitPosition &&
      startupWindowSource.Contains("IncrementalHash.CreateHash(HashAlgorithmName.SHA256)", StringComparison.Ordinal) &&
      startupWindowSource.Contains("maximumBytes + 1 - total", StringComparison.Ordinal) &&
      startupWindowSource.Contains("ReadLocalFileBoundedAsync(file.Path, 5L * 1024 * 1024, runToken)", StringComparison.Ordinal) &&
      startupWindowSource.Contains("InspectLocalFileSignatureAsync(file.Name, file.Path", StringComparison.Ordinal) &&
      startupWindowSource.Contains("CountLogLines(text)", StringComparison.Ordinal) &&
      startupWindowSource.Contains("match = match.NextMatch()", StringComparison.Ordinal) &&
      !startupWindowSource.Contains("Regex.Matches(source, pattern", StringComparison.Ordinal) &&
      !startupWindowSource.Contains("text.Split('\\n')", StringComparison.Ordinal),
    "Desktop local file hashing, signature, EXIF, and log analysis enforce streaming size bounds");
Check(startupWindowSource.Contains("=> \"изображение PNG\"", StringComparison.Ordinal) &&
      startupWindowSource.Contains("=> \"изображение JPEG\"", StringComparison.Ordinal) &&
      startupWindowSource.Contains("=> \"изображение GIF\"", StringComparison.Ordinal) &&
      startupWindowSource.Contains("=> \"документ PDF\"", StringComparison.Ordinal) &&
      startupWindowSource.Contains("=> \"ZIP-архив (включая форматы на его основе)\"", StringComparison.Ordinal) &&
      startupWindowSource.Contains("=> \"исполняемый файл Windows (PE)\"", StringComparison.Ordinal) &&
      startupWindowSource.Contains("=> \"исполняемый файл Linux/Unix (ELF)\"", StringComparison.Ordinal) &&
      startupWindowSource.Contains("=> \"RAR-архив\"", StringComparison.Ordinal) &&
      !startupWindowSource.Contains("PNG image", StringComparison.Ordinal) &&
      !startupWindowSource.Contains("Windows PE executable", StringComparison.Ordinal),
    "Desktop file signature inspection presents supported format names in Russian");

var peFixture = new byte[0x400];
peFixture[0] = (byte)'M'; peFixture[1] = (byte)'Z';
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x3c, 4), 0x80);
"PE\0\0"u8.CopyTo(peFixture.AsSpan(0x80, 4));
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(peFixture.AsSpan(0x84, 2), 0x8664);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(peFixture.AsSpan(0x86, 2), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x88, 4), 1_700_000_000);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(peFixture.AsSpan(0x94, 2), 0xf0);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(peFixture.AsSpan(0x98, 2), 0x20b);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x98 + 16, 4), 0x1010);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(peFixture.AsSpan(0x98 + 68, 2), 3);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x98 + 108, 4), 16);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x98 + 112 + 8, 4), 0x1000);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x98 + 112 + 12, 4), 40);
".rdata"u8.CopyTo(peFixture.AsSpan(0x188, 8));
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x190, 4), 0x100);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x194, 4), 0x1000);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x198, 4), 0x200);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x19c, 4), 0x200);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x20c, 4), 0x1040);
"KERNEL32.dll"u8.CopyTo(peFixture.AsSpan(0x240));
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(peFixture.AsSpan(0x1ac, 4), 0xE0000000);
var peReport = BinaryArtifactInspector.Inspect(peFixture);
var uniformEntropy = BinaryArtifactInspector.ShannonEntropy(Enumerable.Range(0, 256).Select(x => (byte)x).ToArray());
var constantEntropy = BinaryArtifactInspector.ShannonEntropy(new byte[256]);
var malformedPeReport = BinaryArtifactInspector.Inspect(new byte[] { (byte)'M', (byte)'Z', 0x00 });
var elfFixture = new byte[0x300];
new byte[] { 0x7f, (byte)'E', (byte)'L', (byte)'F', 2, 1, 1 }.CopyTo(elfFixture, 0);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(elfFixture.AsSpan(18, 2), 62);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(elfFixture.AsSpan(16, 2), 2);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(24, 8), 0x401000);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(40, 8), 0x80);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(elfFixture.AsSpan(58, 2), 64);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(elfFixture.AsSpan(60, 2), 4);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(elfFixture.AsSpan(62, 2), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0xc0, 4), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0xc4, 4), 3);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0xd8, 8), 0x200);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0xe0, 8), 30);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0x100, 4), 10);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0x104, 4), 3);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x118, 8), 0x240);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x120, 8), 12);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0x140, 4), 18);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0x144, 4), 6);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x158, 8), 0x260);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x160, 8), 32);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0x168, 4), 2);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x178, 8), 16);
"\0.shstrtab\0.dynstr\0.dynamic\0"u8.CopyTo(elfFixture.AsSpan(0x200));
"\0libdemo.so\0"u8.CopyTo(elfFixture.AsSpan(0x240));
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x260, 8), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x268, 8), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0xc8, 8), 5);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(32, 8), 0x280);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(elfFixture.AsSpan(54, 2), 56);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(elfFixture.AsSpan(56, 2), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0x280, 4), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(elfFixture.AsSpan(0x284, 4), 5);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x290, 8), 0x401000);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x298, 8), 16);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x2a0, 8), 16);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(elfFixture.AsSpan(0x2a8, 8), 32);
var elfReport = BinaryArtifactInspector.Inspect(elfFixture);
var malformedDynamicFixture = (byte[])elfFixture.Clone();
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(malformedDynamicFixture.AsSpan(0x160, 8), 1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(malformedDynamicFixture.AsSpan(0x178, 8), 1);
var malformedDynamicReport = BinaryArtifactInspector.Inspect(malformedDynamicFixture);
var signatureProbePath = Path.Combine(Path.GetTempPath(), $"astatradon-authenticode-probe-{Guid.NewGuid():N}.txt");
AuthenticodeVerificationResult signatureProbe;
try
{
    await File.WriteAllTextAsync(signatureProbePath, "Unsigned Authenticode verification probe.", Encoding.UTF8);
    await using var signatureProbeStream = new FileStream(signatureProbePath, FileMode.Open, FileAccess.Read, FileShare.Read);
    signatureProbe = AuthenticodeVerifier.Verify(signatureProbePath, signatureProbeStream.SafeFileHandle);
}
finally
{
    try { File.Delete(signatureProbePath); } catch (IOException) { }
}
Check(peReport is { Format: "PE", Architecture: "x64" } && peReport.Sections.Any(x => x.StartsWith(".rdata", StringComparison.Ordinal)) &&
      peReport.Imports.Contains("KERNEL32.dll", StringComparer.OrdinalIgnoreCase) && peReport.PrintableStrings.Any(x => x.Contains("KERNEL32.dll", StringComparison.Ordinal)) &&
      uniformEntropy == 8 && constantEntropy == 0 && BinaryArtifactInspector.ShannonEntropy(ReadOnlySpan<byte>.Empty) == 0 &&
      peReport.Sections.Any(x => x.Contains(" · H ", StringComparison.Ordinal)) &&
      peReport.Metadata!.Any(x => x.Contains("0x00001010", StringComparison.Ordinal)) &&
      peReport.Sections.Any(x => x.Contains("RWX", StringComparison.Ordinal)) &&
      elfReport!.Sections.Any(x => x.Contains("?WX", StringComparison.Ordinal)) &&
      peReport.Metadata is { Count: >= 3 } && peReport.Metadata.Any(x => x.Contains("Windows CUI", StringComparison.Ordinal)) &&
      malformedPeReport is { Format: "PE", ParseNote: not null } && elfReport is { Format: "ELF 64-bit · little-endian", Architecture: "x64" } &&
      malformedDynamicReport is { Format: "ELF", ParseNote: not null } &&
      elfReport.Sections.Any(x => x.StartsWith(".shstrtab", StringComparison.Ordinal) && x.Contains(" H ", StringComparison.Ordinal)) && elfReport.Imports.Contains("libdemo.so", StringComparer.Ordinal) &&
      elfReport.Metadata is { Count: >= 4 } && elfReport.Metadata.Any(x => x.Contains("LOAD 0") && x.Contains("R-X")) && elfReport.Metadata.Any(x => x.Contains("Executable", StringComparison.Ordinal)) && elfReport.Metadata.Any(x => x.Contains("0x401000", StringComparison.Ordinal)) &&
      startupWindowSource.Contains("hash = Convert.ToHexString(SHA256.HashData(bytes))", StringComparison.Ordinal) &&
      startupWindowSource.Contains("BinaryArtifactInspector.Inspect(bytes)", StringComparison.Ordinal) &&
      startupWindowSource.Contains("maxBinaryReviewBytes = 16L * 1024 * 1024", StringComparison.Ordinal),
    "Bounded local reverse-engineering review extracts PE imports, ELF sections, and printable strings without executing files");
var ethernetUdpFrame = new byte[42];
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ethernetUdpFrame.AsSpan(12, 2), 0x0800);
ethernetUdpFrame[14] = 0x45; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ethernetUdpFrame.AsSpan(16, 2), 28); ethernetUdpFrame[23] = 17;
new byte[] { 192, 0, 2, 10 }.CopyTo(ethernetUdpFrame, 26);
new byte[] { 198, 51, 100, 20 }.CopyTo(ethernetUdpFrame, 30);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ethernetUdpFrame.AsSpan(34, 2), 5353);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ethernetUdpFrame.AsSpan(36, 2), 53);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ethernetUdpFrame.AsSpan(38, 2), 8);
var pcapFixture = BuildClassicPcap(true, 1, ethernetUdpFrame, (uint)ethernetUdpFrame.Length + 8);
var dnsQuestionBytes = new byte[12 + 21]; dnsQuestionBytes[2] = 1; dnsQuestionBytes[5] = 1;
new byte[] { 3, (byte)'w', (byte)'w', (byte)'w', 7, (byte)'e', (byte)'x', (byte)'a', (byte)'m', (byte)'p', (byte)'l', (byte)'e', 3, (byte)'c', (byte)'o', (byte)'m', 0, 0, 1, 0, 1 }.CopyTo(dnsQuestionBytes, 12);
var dnsFrame = new byte[14 + 20 + 8 + dnsQuestionBytes.Length]; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsFrame.AsSpan(12, 2), 0x0800);
dnsFrame[14] = 0x45; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsFrame.AsSpan(16, 2), (ushort)(28 + dnsQuestionBytes.Length)); dnsFrame[23] = 17; new byte[] { 192, 0, 2, 10 }.CopyTo(dnsFrame, 26); new byte[] { 198, 51, 100, 20 }.CopyTo(dnsFrame, 30);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsFrame.AsSpan(34, 2), 51_000); System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsFrame.AsSpan(36, 2), 53); dnsQuestionBytes.CopyTo(dnsFrame, 42);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsFrame.AsSpan(38, 2), (ushort)(8 + dnsQuestionBytes.Length));
var dnsPcapReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, dnsFrame, (uint)dnsFrame.Length)));
var ipv6ExtensionDnsFrame = new byte[14 + 40 + 16 + 8 + dnsQuestionBytes.Length];
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ipv6ExtensionDnsFrame.AsSpan(12, 2), 0x86DD);
ipv6ExtensionDnsFrame[14] = 0x60; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ipv6ExtensionDnsFrame.AsSpan(18, 2), (ushort)(16 + 8 + dnsQuestionBytes.Length)); ipv6ExtensionDnsFrame[20] = 0; ipv6ExtensionDnsFrame[21] = 64;
System.Net.IPAddress.Parse("2001:db8::10").GetAddressBytes().CopyTo(ipv6ExtensionDnsFrame, 22);
System.Net.IPAddress.Parse("2001:db8::53").GetAddressBytes().CopyTo(ipv6ExtensionDnsFrame, 38);
ipv6ExtensionDnsFrame[54] = 60; ipv6ExtensionDnsFrame[55] = 0;
ipv6ExtensionDnsFrame[62] = 17; ipv6ExtensionDnsFrame[63] = 0;
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ipv6ExtensionDnsFrame.AsSpan(70, 2), 51_000);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ipv6ExtensionDnsFrame.AsSpan(72, 2), 53);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(ipv6ExtensionDnsFrame.AsSpan(74, 2), (ushort)(8 + dnsQuestionBytes.Length));
dnsQuestionBytes.CopyTo(ipv6ExtensionDnsFrame, 78);
var ipv6ExtensionDnsReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, ipv6ExtensionDnsFrame, (uint)ipv6ExtensionDnsFrame.Length)));
var ipv6ExtensionDnsMetadata = PcapApplicationHeaderAnalyzer.Analyze(ipv6ExtensionDnsFrame, 1);
var nonInitialIpv6Fragment = new byte[14 + 40 + 8 + 8];
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(nonInitialIpv6Fragment.AsSpan(12, 2), 0x86DD);
nonInitialIpv6Fragment[14] = 0x60; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(nonInitialIpv6Fragment.AsSpan(18, 2), 16); nonInitialIpv6Fragment[20] = 44;
nonInitialIpv6Fragment[54] = 17;
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(nonInitialIpv6Fragment.AsSpan(56, 2), 8);
var nonInitialFragmentReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, nonInitialIpv6Fragment, (uint)nonInitialIpv6Fragment.Length)));
var nonInitialIpv4Fragment = ethernetUdpFrame.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(nonInitialIpv4Fragment.AsSpan(20, 2), 1);
var nonInitialIpv4FragmentReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, nonInitialIpv4Fragment, (uint)nonInitialIpv4Fragment.Length)));
var shortDeclaredIpv4Packet = ethernetUdpFrame.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(shortDeclaredIpv4Packet.AsSpan(16, 2), 20);
var shortDeclaredIpv4Report = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, shortDeclaredIpv4Packet, (uint)shortDeclaredIpv4Packet.Length)));
var shortDeclaredIpv6Packet = ipv6ExtensionDnsFrame.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(shortDeclaredIpv6Packet.AsSpan(18, 2), 16);
var shortDeclaredIpv6Report = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, shortDeclaredIpv6Packet, (uint)shortDeclaredIpv6Packet.Length)));
var shortUdpHeaderPacket = ethernetUdpFrame.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(shortUdpHeaderPacket.AsSpan(16, 2), 24);
var shortUdpHeaderReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, shortUdpHeaderPacket, (uint)shortUdpHeaderPacket.Length)));
var dnsShortUdp = dnsFrame.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsShortUdp.AsSpan(38, 2), 8);
var dnsOversizedUdp = dnsFrame.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsOversizedUdp.AsSpan(38, 2), 65535);
var dnsResponse = dnsFrame.ToArray(); dnsResponse[44] |= 0x80;
var mismatchedVersionDns = dnsFrame.ToArray(); mismatchedVersionDns[14] = 0x65;
Check(PcapApplicationHeaderAnalyzer.Analyze(mismatchedVersionDns, 1) is null,
    "Application metadata rejects IP version inconsistent with Ethernet type");
var dnsMultiQuestion = dnsFrame.ToArray(); dnsMultiQuestion[47] = 2;
var dnsWrongClass = dnsFrame.ToArray(); dnsWrongClass[^1] = 3;
Check(PcapApplicationHeaderAnalyzer.Analyze(dnsFrame, 1) is { Kind: "DNS question" } &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsShortUdp, 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsOversizedUdp, 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsResponse, 1) is { Kind: "DNS response" } &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsMultiQuestion, 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsWrongClass, 1) is null,
      "DNS metadata respects UDP length, query flags, question count and class");
var dnsReply = PcapApplicationHeaderAnalyzer.Analyze(dnsResponse, 1);
var dnsNxDomain = dnsResponse.ToArray(); dnsNxDomain[45] = 3;
Check(dnsReply is { Kind: "DNS response" } && dnsReply.Value.EndsWith("NOERROR", StringComparison.Ordinal) &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsNxDomain, 1)?.Value.EndsWith("NXDOMAIN", StringComparison.Ordinal) == true &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsMultiQuestion.Select((x, i) => i == 44 ? (byte)(x | 0x80) : x).ToArray(), 1) is null,
    "DNS response metadata reports only the question and response code");
var dnsTcpPayload = new byte[2 + dnsQuestionBytes.Length]; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(dnsTcpPayload.AsSpan(0, 2), (ushort)dnsQuestionBytes.Length); dnsQuestionBytes.CopyTo(dnsTcpPayload, 2);
var dnsTcpMetadata = PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(dnsTcpPayload, 53), 1);
Check(PcapApplicationHeaderAnalyzer.Analyze(dnsFrame.AsSpan(14), 9999) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(dnsFrame.AsSpan(14), 101) is { Kind: "DNS question" },
    "Application metadata rejects unknown link types even when bytes resemble IP");
var httpFrame = BuildEthernetTcpFrame(Encoding.ASCII.GetBytes("GET / HTTP/1.1\r\nhost: Example.com\r\n\r\n"), 80);
var responsePayload = Encoding.ASCII.GetBytes("HTTP/1.1 404 Not Found\r\nSet-Cookie: secret=value\r\n\r\nprivate body");
var responseMetadata = PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(responsePayload, 80), 1);
Check(responseMetadata is { Kind: "HTTP response", Value: "404" } &&
      PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(80, 50000, "HTTP/1.1 999 Invalid\r\n"u8) is null &&
      PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(80, 50000, "HTTP/1.1 200"u8) is null,
    "SPECTRE extracts only valid HTTP response status codes without headers or bodies");
Check(PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(50000, 80, "GET / HTTP/1.1\r\nHost: example.com:8080\r\n\r\n"u8) is not null &&
      PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(50000, 80, "GET / HTTP/1.1\r\nHost: [2001:db8::1]:80\r\n\r\n"u8) is not null &&
      PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(50000, 80, "GET / HTTP/1.1\r\nHost: example.com:99999\r\n\r\n"u8) is null &&
      PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(50000, 80, "GET / HTTP/1.1\r\nHost: a..example\r\n\r\n"u8) is null &&
      PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(50000, 80, "GET / HTTP/1.1\r\nHost: a:80:90\r\n\r\n"u8) is null,
    "HTTP host metadata validates DNS labels, ports and bracketed IPv6");
var httpMetadata = PcapApplicationHeaderAnalyzer.Analyze(httpFrame, 1);
Check(PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(Encoding.ASCII.GetBytes("GET / HTTP/1.1\r\nHost: a.example\r\nHost: b.example\r\n\r\n"), 80), 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(Encoding.ASCII.GetBytes("GET / HTTP/1.1\r\nHost: a.example\r\n folded\r\n\r\n"), 80), 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(Encoding.ASCII.GetBytes("GET / HTTP/1.invalid\r\nHost: a.example\r\n\r\n"), 80), 1) is null,
      "HTTP metadata rejects duplicate Host, folded headers and invalid versions");
using var tlsBodyStream = new MemoryStream();
tlsBodyStream.Write(new byte[] { 3, 3 }); tlsBodyStream.Write(new byte[32]); tlsBodyStream.WriteByte(0); tlsBodyStream.Write(new byte[] { 0, 2, 0x13, 1, 1, 0 });
var tlsHost = Encoding.ASCII.GetBytes("secure.example");
var sniList = new byte[5 + tlsHost.Length]; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(sniList.AsSpan(0, 2), (ushort)(3 + tlsHost.Length)); sniList[2] = 0;
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(sniList.AsSpan(3, 2), (ushort)tlsHost.Length); tlsHost.CopyTo(sniList, 5);
var tlsExts = new byte[4 + sniList.Length]; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(tlsExts.AsSpan(0, 2), 0); System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(tlsExts.AsSpan(2, 2), (ushort)sniList.Length); sniList.CopyTo(tlsExts, 4);
tlsBodyStream.Write(new byte[] { (byte)(tlsExts.Length >> 8), (byte)tlsExts.Length }); tlsBodyStream.Write(tlsExts); var clientHelloBody = tlsBodyStream.ToArray();
var tlsPayload = new byte[5 + 4 + clientHelloBody.Length]; tlsPayload[0] = 22; tlsPayload[1] = 3; tlsPayload[2] = 1; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(tlsPayload.AsSpan(3, 2), (ushort)(tlsPayload.Length - 5));
tlsPayload[5] = 1; tlsPayload[6] = (byte)(clientHelloBody.Length >> 16); tlsPayload[7] = (byte)(clientHelloBody.Length >> 8); tlsPayload[8] = (byte)clientHelloBody.Length; clientHelloBody.CopyTo(tlsPayload, 9);
var tlsMetadata = PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(tlsPayload, 443), 1);
var tlsShortHandshake = tlsPayload.ToArray(); tlsShortHandshake[8] = 38;
var tlsBadExtensions = tlsPayload.ToArray(); tlsBadExtensions[9 + 38 + 2 + 1]--;
var tlsBadSniLength = tlsPayload.ToArray(); tlsBadSniLength[9 + 38 + 4 + 2 + 1]--;
var tlsShortRecord = tlsPayload.ToArray(); tlsShortRecord[4]--;
Check(PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(tlsShortHandshake, 443), 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(tlsBadExtensions, 443), 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(tlsBadSniLength, 443), 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(BuildEthernetTcpFrame(tlsShortRecord, 443), 1) is null,
      "TLS SNI parsing respects record, handshake, extension and server-name lengths");
// A first fragment can contain a valid-looking application header without the full datagram.
var firstIpv4DnsFragment = dnsFrame.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(firstIpv4DnsFragment.AsSpan(20, 2), 0x2000);
var firstIpv6DnsFragment = new byte[ipv6ExtensionDnsFrame.Length + 8];
ipv6ExtensionDnsFrame.AsSpan(0, 54).CopyTo(firstIpv6DnsFragment);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(firstIpv6DnsFragment.AsSpan(18, 2), (ushort)(24 + 8 + dnsQuestionBytes.Length));
firstIpv6DnsFragment[20] = 44;
firstIpv6DnsFragment[54] = 0;
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(firstIpv6DnsFragment.AsSpan(56, 2), 1);
ipv6ExtensionDnsFrame.AsSpan(54).CopyTo(firstIpv6DnsFragment.AsSpan(62));
Check(PcapApplicationHeaderAnalyzer.Analyze(dnsFrame, 1) is not null &&
      PcapApplicationHeaderAnalyzer.Analyze(firstIpv4DnsFragment, 1) is null &&
      PcapApplicationHeaderAnalyzer.Analyze(ipv6ExtensionDnsFrame, 1) is not null &&
      PcapApplicationHeaderAnalyzer.Analyze(firstIpv6DnsFragment, 1) is null &&
      PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, firstIpv4DnsFragment, firstIpv6DnsFragment))).ApplicationMetadata.Count == 0 &&
      PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets([firstIpv4DnsFragment, firstIpv6DnsFragment]))).ApplicationMetadata.Count == 0,
    "Application metadata excludes incomplete IPv4 and IPv6 fragments while preserving complete packet parsing");
var splitRequest = Encoding.ASCII.GetBytes("GET / HTTP/1.1\r\nHost: split.example\r\n\r\n");
var splitPart1 = splitRequest[..20]; var splitPart2 = splitRequest[20..];
var splitFrame1 = BuildEthernetTcpFrame(splitPart1, 80, 90_000);
var splitFrame2 = BuildEthernetTcpFrame(splitPart2, 80, 90_000u + (uint)splitPart1.Length);
var middlePart = splitRequest[10..20];
var middleFrame = BuildEthernetTcpFrame(middlePart, 80, 90_010);
var firstTen = BuildEthernetTcpFrame(splitRequest[..10], 80, 90_000);
var synFrame = BuildEthernetTcpFrame([], 80, 89_999);
synFrame[47] = 0x02;
var retransmittedSyn = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, synFrame, splitFrame1, synFrame, splitFrame2)));
Check(retransmittedSyn.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }),
    "A retransmitted SYN preserves the captured TCP prefix");
var completedRetransmit = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, synFrame, splitFrame1, splitFrame2, synFrame, splitFrame1, splitFrame2)));
Check(completedRetransmit.ApplicationMetadata.Single(x => x.Kind == "HTTP request").Value == "GET · split.example · 1 пак.",
    "Completed TCP prefixes ignore retransmissions including the original SYN");
var reordered = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, firstTen, splitFrame2, splitFrame2, middleFrame)));
var reorderedNg = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets([firstTen, splitFrame2, middleFrame])));
var badPending = splitPart2.ToArray(); badPending[0] ^= 1;
var conflictingPending = BuildEthernetTcpFrame(badPending, 80, 90_020);
var rejectedReorder = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, firstTen, splitFrame2, conflictingPending, middleFrame)));
Check(reordered.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      reorderedNg.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      rejectedReorder.ApplicationMetadata.Count == 0,
    "Offline TCP assembly handles bounded reordering and rejects conflicting pending segments");
var splitTcpPcapReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, splitFrame1, splitFrame2)));
var splitTcpPcapNgReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets([splitFrame1, splitFrame2])));
var ngFirst = BuildPcapNg(splitFrame1);
var ngSecond = BuildPcapNg(splitFrame2);
var otherInterfacePacket = ngSecond[48..].ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(otherInterfacePacket.AsSpan(8, 4), 1);
var separateInterfaces = ngFirst.Concat(ngFirst[28..48]).Concat(otherInterfacePacket).ToArray();
var separatedReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(separateInterfaces));
Check(separatedReport.ApplicationMetadata.Count == 0 && splitTcpPcapNgReport.ApplicationMetadata.Any(x => x.Kind == "HTTP request"),
    "PCAP-NG never joins TCP segments across capture interfaces");
var retransmittedTcpPcapReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, splitFrame1, splitFrame1, splitFrame2)));
var overlappingFrame = BuildEthernetTcpFrame(splitRequest[15..], 80, 90_015);
var conflictingBytes = splitRequest[15..].ToArray(); conflictingBytes[0] ^= 0x01;
var conflictingFrame = BuildEthernetTcpFrame(conflictingBytes, 80, 90_015);
var overlapReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, splitFrame1, overlappingFrame)));
var conflictReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, splitFrame1, conflictingFrame)));
var overlapNgReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets([splitFrame1, overlappingFrame])));
Check(overlapReport.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      overlapNgReport.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      conflictReport.ApplicationMetadata.Count == 0,
    "TCP prefix assembly accepts matching overlaps and rejects conflicting bytes in PCAP and PCAP-NG");
var gapFrame = BuildEthernetTcpFrame(splitPart2, 80, 90_001u + (uint)splitPart1.Length);
var gappedTcpPcapReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, splitFrame1, gapFrame)));
var unrelatedTcpFrames = Enumerable.Range(1000, 257).Select(port => BuildEthernetTcpFrame([0x78], (ushort)port, (uint)port * 100)).ToArray();
var unrelatedTcpPcapReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, [.. unrelatedTcpFrames, splitFrame1, splitFrame2])));
var distinctFrames = Enumerable.Range(0, 20_001).Select(n =>
{
    var frame = BuildEthernetTcpFrame(Encoding.ASCII.GetBytes("GET / HTTP/1.1\r\nHost: h" + n + ".example\r\n\r\n"), 80);
    frame[26] = 10; frame[27] = (byte)(n >> 16); frame[28] = (byte)(n >> 8); frame[29] = (byte)n;
    return frame;
}).ToArray();
var distinctClassic = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcapPackets(true, 1, distinctFrames)));
var distinctNg = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets(distinctFrames)));
Check(distinctClassic.DistinctSummaryLimitReached && distinctNg.DistinctSummaryLimitReached &&
      distinctClassic.PacketCount == 20_001 && distinctNg.PacketCount == 20_001,
      "PCAP and PCAP-NG bound distinct summary keys and disclose truncation");
Check(new PcapPacketFilter(Address: "2001:db8::1", Port: 443).Matches("TCP", ["[2001:db8::1]:443", "[2001:db8::2]:1234"]) &&
      new PcapPacketFilter(Address: "2001:db8::1").Matches("ICMPv6", ["2001:db8::1 (ICMPv6)"]) &&
      !new PcapPacketFilter(Address: "2001:db8::1", Port: 443).Matches("TCP", ["[2001:db8::1]:80", "[2001:db8::2]:443"]) &&
      new PcapPacketFilter(Address: "192.0.2.1", Port: 53).Matches("UDP", ["192.0.2.1:53"]),
      "PCAP filters distinguish IPv6 addresses and bracketed ports on the same endpoint");
var pcapMainWindowSource = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "MainWindow.cs"));
var pcapReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(pcapFixture));
var udpFilteredReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, ethernetUdpFrame, (uint)ethernetUdpFrame.Length)), filter: new PcapPacketFilter("UDP"));
var emptyTcpFilteredReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, ethernetUdpFrame, (uint)ethernetUdpFrame.Length)), filter: new PcapPacketFilter("TCP"));
var addressFilteredReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, ethernetUdpFrame, (uint)ethernetUdpFrame.Length)), filter: new PcapPacketFilter(Address: "192.0.2.10"));
var ipv6AddressFilteredReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, ipv6ExtensionDnsFrame, (uint)ipv6ExtensionDnsFrame.Length)), filter: new PcapPacketFilter(Address: "2001:db8::10"));
var portFilteredReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, ethernetUdpFrame, (uint)ethernetUdpFrame.Length)), filter: new PcapPacketFilter(Port: 53));
var combinedFilterMiss = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 1, ethernetUdpFrame, (uint)ethernetUdpFrame.Length)), filter: new PcapPacketFilter("UDP", "192.0.2.10", 443));
var rawTcpPacket = new byte[40]; rawTcpPacket[0] = 0x45; System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(rawTcpPacket.AsSpan(2, 2), 40); rawTcpPacket[9] = 6;
new byte[] { 203, 0, 113, 7 }.CopyTo(rawTcpPacket, 12);
new byte[] { 192, 0, 2, 9 }.CopyTo(rawTcpPacket, 16);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(rawTcpPacket.AsSpan(20, 2), 443);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(rawTcpPacket.AsSpan(22, 2), 51_234);
rawTcpPacket[32] = 0x50;
var malformedTcpHeader = rawTcpPacket.ToArray(); malformedTcpHeader[32] = 0x40;
var malformedTcpReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(true, 101, malformedTcpHeader, (uint)malformedTcpHeader.Length)));
var bigEndianPcap = PcapMetadataAnalyzer.Analyze(new MemoryStream(BuildClassicPcap(false, 101, rawTcpPacket, (uint)rawTcpPacket.Length)));
var reverseClassic = BuildClassicPcapPackets(true, 1, ethernetUdpFrame, ethernetUdpFrame);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(reverseClassic.AsSpan(24, 4), 1_700_000_002);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(reverseClassic.AsSpan(24 + 16 + ethernetUdpFrame.Length, 4), 1_700_000_000);
var reverseClassicReport = PcapMetadataAnalyzer.Analyze(new MemoryStream(reverseClassic));
var reverseNgReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets([ethernetUdpFrame, ethernetUdpFrame], reverseTimes: true)));
var filteredClassicBytes = BuildClassicPcapPackets(true, 1, ethernetUdpFrame, splitFrame1);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(filteredClassicBytes.AsSpan(24, 4), 1_700_000_000);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(filteredClassicBytes.AsSpan(24 + 16 + ethernetUdpFrame.Length, 4), 1_700_000_100);
var filteredClassic = PcapMetadataAnalyzer.Analyze(new MemoryStream(filteredClassicBytes), filter: new PcapPacketFilter("UDP"));
var filteredNg = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets([ethernetUdpFrame, splitFrame1], reverseTimes: true)), filter: new PcapPacketFilter("UDP"));
Check(filteredClassic.SummaryPacketCount == 1 && filteredClassic.FirstSummaryPacketUtc == filteredClassic.LastSummaryPacketUtc &&
      filteredClassic.FirstPacketUtc != filteredClassic.LastPacketUtc &&
      filteredNg.SummaryPacketCount == 1 && filteredNg.FirstSummaryPacketUtc == filteredNg.LastSummaryPacketUtc &&
      SpectreCaptureComparer.Compare(filteredClassic, filteredClassic).BeforePacketsPerSecond is null &&
      SpectreCaptureComparer.Compare(filteredNg, filteredNg).BeforePacketsPerSecond is null,
    "SPECTRE filtered rates use matching packet timestamps in PCAP and PCAPNG");
Check(reverseClassicReport.FirstPacketUtc == DateTimeOffset.FromUnixTimeSeconds(1_700_000_000).AddMilliseconds(123) &&
      reverseClassicReport.LastPacketUtc == DateTimeOffset.FromUnixTimeSeconds(1_700_000_002).AddMilliseconds(123) &&
      reverseNgReport.FirstPacketUtc == DateTimeOffset.FromUnixTimeSeconds(1_700_000_000) &&
      reverseNgReport.LastPacketUtc == DateTimeOffset.FromUnixTimeSeconds(1_700_000_000).AddTicks(10),
      "Capture time bounds use chronological order for out-of-order PCAP and PCAPNG records");
var offsetFixture = BuildPcapNg(ethernetUdpFrame);
var withOffset = new byte[offsetFixture.Length + 12];
offsetFixture.AsSpan(0, 44).CopyTo(withOffset);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(withOffset.AsSpan(32, 4), 32);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(withOffset.AsSpan(44, 2), 14);
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(withOffset.AsSpan(46, 2), 8);
System.Buffers.Binary.BinaryPrimitives.WriteInt64LittleEndian(withOffset.AsSpan(48, 8), -60);
System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(withOffset.AsSpan(56, 4), 32);
offsetFixture.AsSpan(48).CopyTo(withOffset.AsSpan(60));
var invalidResolution = withOffset.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(invalidResolution.AsSpan(44, 2), 9);
var invalidResolutionRejected = false;
try { _ = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(invalidResolution)); }
catch (InvalidDataException) { invalidResolutionRejected = true; }
var invalidEnd = withOffset.ToArray();
System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(invalidEnd.AsSpan(44, 2), 0);
var invalidEndRejected = false;
try { _ = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(invalidEnd)); }
catch (InvalidDataException) { invalidEndRejected = true; }
Check(invalidResolutionRejected && invalidEndRejected, "PCAPNG rejects malformed interface timing and end options");
var offsetReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(withOffset));
var originalOffsetReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(offsetFixture));
Check(offsetReport.FirstPacketUtc == originalOffsetReport.FirstPacketUtc?.AddSeconds(-60),
      "PCAPNG applies signed interface timestamp offsets");
var timelineClassic = PcapMetadataAnalyzer.Analyze(new MemoryStream(reverseClassic), filter: new PcapPacketFilter("UDP"));
var timelineNg = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNgPackets([ethernetUdpFrame, ethernetUdpFrame], reverseTimes: true)));
var timelineFiltered = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNg(ethernetUdpFrame)), filter: new PcapPacketFilter("TCP"));
var timelineLimit = new PcapTrafficTimeline();
for (var minute = 0; minute <= PcapTrafficTimeline.MaximumBuckets; minute++)
    timelineLimit.Add(DateTimeOffset.UnixEpoch.AddMinutes(minute));
Check(timelineClassic.TrafficTimeline.Sum(x => x.Packets) == 2 && timelineNg.TrafficTimeline.Sum(x => x.Packets) == 2 &&
      timelineFiltered.TrafficTimeline.Count == 0 && timelineLimit.Truncated && timelineLimit.Snapshot().Count == PcapTrafficTimeline.MaximumBuckets,
      "Capture timelines count filtered packets and bound distinct UTC minutes");
var pcapNgFixture = BuildPcapNg(ethernetUdpFrame);
var interfaceFlood = pcapNgFixture[..28].Concat(Enumerable.Repeat(pcapNgFixture[28..48], PcapNgMetadataAnalyzer.MaximumInterfacesPerSection + 1).SelectMany(x => x)).ToArray();
bool interfaceFloodRejected = false;
try { _ = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(interfaceFlood)); }
catch (InvalidDataException ex) when (ex.Message.Contains("интерфейсов", StringComparison.Ordinal)) { interfaceFloodRejected = true; }
Check(interfaceFloodRejected, "PCAP-NG bounds interface descriptions per section");
var pcapNgReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(pcapNgFixture));
var dnsPcapNgReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNg(dnsFrame)));
var udpFilteredPcapNgReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNg(ethernetUdpFrame)), filter: new PcapPacketFilter("UDP"));
var bigEndianPcapNgReport = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNg(rawTcpPacket, littleEndian: false, linkType: 101)));
var malformedPcapNgRejected = false;
try { _ = PcapNgMetadataAnalyzer.Analyze(new MemoryStream(BuildPcapNg(ethernetUdpFrame, corruptFinalLength: true))); }
catch (InvalidDataException) { malformedPcapNgRejected = true; }
var invalidPcapRejected = false;
try { _ = PcapMetadataAnalyzer.Analyze(new MemoryStream("\u000a\u000d\u000d\u000a"u8.ToArray())); }
catch (InvalidDataException) { invalidPcapRejected = true; }
var truncatedPcapRejected = false;
try { _ = PcapMetadataAnalyzer.Analyze(new MemoryStream(pcapFixture[..^1])); }
catch (InvalidDataException) { truncatedPcapRejected = true; }
var invalidPcapFilterRejected = false;
try { _ = PcapMetadataAnalyzer.Analyze(new MemoryStream(pcapFixture), filter: new PcapPacketFilter("SHELL")); }
catch (ArgumentException) { invalidPcapFilterRejected = true; }
Check(pcapReport is { Format: "Classic PCAP 2.4", LinkType: "Ethernet", PacketCount: 1, TruncatedPacketCount: 1 } &&
      udpFilteredReport is { PacketCount: 1, SummaryPacketCount: 1, AppliedProtocolFilter: "UDP" } && udpFilteredReport.ProtocolCounts.GetValueOrDefault("UDP") == 1 &&
      emptyTcpFilteredReport is { PacketCount: 1, SummaryPacketCount: 0, AppliedProtocolFilter: "TCP" } && emptyTcpFilteredReport.ProtocolCounts.Count == 0 && emptyTcpFilteredReport.TopConnections.Count == 0 &&
      addressFilteredReport is { SummaryPacketCount: 1, AppliedAddressFilter: "192.0.2.10" } &&
      ipv6AddressFilteredReport is { SummaryPacketCount: 1, AppliedAddressFilter: "2001:db8::10" } &&
      portFilteredReport is { SummaryPacketCount: 1, AppliedPortFilter: 53 } &&
      combinedFilterMiss is { SummaryPacketCount: 0 } &&
      udpFilteredPcapNgReport is { PacketCount: 1, SummaryPacketCount: 1, AppliedProtocolFilter: "UDP" } && udpFilteredPcapNgReport.ProtocolCounts.GetValueOrDefault("UDP") == 1 && invalidPcapFilterRejected &&
      pcapReport.ProtocolCounts.GetValueOrDefault("UDP") == 1 && pcapReport.TopEndpoints.Any(x => x.Endpoint == "192.0.2.10:5353") &&
      pcapReport.TopConnections.Any(x => x is { Protocol: "UDP", Source: "192.0.2.10:5353", Destination: "198.51.100.20:53", Packets: 1 }) &&
      dnsPcapReport.ApplicationMetadata.Any(x => x is { Kind: "DNS question", Value: "www.example.com · A · 1 пак." }) &&
      ipv6ExtensionDnsReport.ProtocolCounts.GetValueOrDefault("UDP") == 1 &&
      ipv6ExtensionDnsReport.TopEndpoints.Any(x => x.Endpoint == "[2001:db8::10]:51000") &&
      ipv6ExtensionDnsMetadata is { Kind: "DNS question", Value: "www.example.com · A" } && nonInitialFragmentReport.UnclassifiedPacketCount == 1 &&
      nonInitialIpv4FragmentReport.UnclassifiedPacketCount == 1 && PcapApplicationHeaderAnalyzer.Analyze(nonInitialIpv4Fragment, 1) is null &&
      shortDeclaredIpv4Report.UnclassifiedPacketCount == 1 && PcapApplicationHeaderAnalyzer.Analyze(shortDeclaredIpv4Packet, 1) is null &&
      shortDeclaredIpv6Report.UnclassifiedPacketCount == 1 && PcapApplicationHeaderAnalyzer.Analyze(shortDeclaredIpv6Packet, 1) is null &&
      shortUdpHeaderReport.UnclassifiedPacketCount == 1 && malformedTcpReport.UnclassifiedPacketCount == 1 &&
      dnsTcpMetadata is { Kind: "DNS question", Value: "www.example.com · A" } &&
      httpMetadata is { Kind: "HTTP request", Value: "GET · example.com" } && tlsMetadata is { Kind: "TLS SNI", Value: "secure.example" } &&
      pcapReport.FirstPacketUtc == DateTimeOffset.FromUnixTimeSeconds(1_700_000_000).AddMilliseconds(123) &&
      bigEndianPcap is { LinkType: "Raw IP", PacketCount: 1 } && bigEndianPcap.ProtocolCounts.GetValueOrDefault("TCP") == 1 &&
      bigEndianPcap.TopEndpoints.Any(x => x.Endpoint == "203.0.113.7:443") && invalidPcapRejected && truncatedPcapRejected &&
      pcapNgReport is { Format: "PCAP-NG 1.x", LinkType: "Ethernet", PacketCount: 1 } &&
      pcapNgReport.ProtocolCounts.GetValueOrDefault("UDP") == 1 && pcapNgReport.TopEndpoints.Any(x => x.Endpoint == "192.0.2.10:5353") && malformedPcapNgRejected &&
      pcapNgReport.TopConnections.Any(x => x is { Protocol: "UDP", Source: "192.0.2.10:5353", Destination: "198.51.100.20:53", Packets: 1 }) &&
      splitTcpPcapReport.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      splitTcpPcapNgReport.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      retransmittedTcpPcapReport.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      gappedTcpPcapReport.ApplicationMetadata.All(x => x.Kind != "HTTP request") &&
      unrelatedTcpPcapReport.ApplicationMetadata.Any(x => x is { Kind: "HTTP request", Value: "GET · split.example · 1 пак." }) &&
      dnsPcapNgReport.ApplicationMetadata.Any(x => x is { Kind: "DNS question", Value: "www.example.com · A · 1 пак." }) &&
      bigEndianPcapNgReport is { Format: "PCAP-NG 1.x", LinkType: "Raw IP", PacketCount: 1 } &&
      bigEndianPcapNgReport.ProtocolCounts.GetValueOrDefault("TCP") == 1 && bigEndianPcapNgReport.TopEndpoints.Any(x => x.Endpoint == "203.0.113.7:443") &&
      pcapMainWindowSource.Contains("PcapMetadataAnalyzer.Analyze(capture, runToken, packetFilter)", StringComparison.Ordinal) &&
      pcapMainWindowSource.Contains("PcapNgMetadataAnalyzer.Analyze(capture, runToken, packetFilter)", StringComparison.Ordinal) &&
      pcapMainWindowSource.Contains("Фильтр адреса:", StringComparison.Ordinal) && pcapMainWindowSource.Contains("Фильтр порта:", StringComparison.Ordinal) &&
      pcapMainWindowSource.Contains("\"pcap.analyze\"", StringComparison.Ordinal),
    "SPECTRE local PCAP/PCAP-NG summaries handle byte order, validated UDP/TCP headers, IPv6 extensions, IP-declared lengths, fragments, truncation, and malformed captures without packet payloads");
Check(!signatureProbe.Trusted && signatureProbe.StatusCode == unchecked((int)0x800B0003) &&
      signatureProbe.Summary.Contains("не распознала выбранный файл", StringComparison.Ordinal),
    "Windows Authenticode verification rejects unsupported local content without user interface or network certificate retrieval");
var knownSignedPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Google", "Chrome", "Application", "chrome.exe");
if (File.Exists(knownSignedPath))
{
    await using var knownSignedStream = new FileStream(knownSignedPath, FileMode.Open, FileAccess.Read, FileShare.Read);
    var signedProbe = AuthenticodeVerifier.Verify(knownSignedPath, knownSignedStream.SafeFileHandle);
    Check(signedProbe.Trusted && signedProbe.StatusCode == 0 && signedProbe.Summary.Contains("Статус отзыва сертификата не проверялся", StringComparison.Ordinal),
        $"Windows Authenticode verification accepts a locally installed signed application with explicit revocation limits ({signedProbe.Summary})");
}

Check(WindowSizePolicy.ResolvePixelSize(1440, 920, 1, 1920, 1040) == (1440, 920) &&
      WindowSizePolicy.ResolvePixelSize(1440, 920, 1.5, 1920, 1040) == (1920, 1040) &&
      WindowSizePolicy.ResolvePixelSize(1440, 920, 1, 1366, 728) == (1366, 728) &&
      WindowSizePolicy.ResolvePixelSize(900, 600, 1.5, 1920, 1040) == (1350, 900) &&
      WindowSizePolicy.ResolvePixelSize(1440, 920, double.NaN, 0, 0) == (1440, 920),
    "Desktop startup window size respects logical DPI dimensions and active display work-area bounds");

var displayConfigurations = new (int WorkWidth, int WorkHeight, double Scale)[]
{
    (800, 600, 1), (1366, 728, 1), (1920, 1040, 1),
    (2560, 1400, 1.25), (1920, 1040, 1.5), (3840, 2100, 2)
};
Check(displayConfigurations.All(display =>
    {
        var size = WindowSizePolicy.ResolvePixelSize(1920, 1200, display.Scale, display.WorkWidth, display.WorkHeight);
        return size.Width > 0 && size.Height > 0 &&
               size.Width <= display.WorkWidth && size.Height <= display.WorkHeight;
    }),
    "Desktop startup window remains within small, standard, ultrawide/high-DPI display work areas");
Check(WindowSizePolicy.ResolvePixelPosition(2076, 156, 1920, 1040, 1920, 0, 1920, 1040) == (1920, 0) &&
      WindowSizePolicy.ResolvePixelPosition(-400, -120, 1440, 900, 0, 0, 1920, 1040) == (0, 0) &&
      WindowSizePolicy.ResolvePixelPosition(3000, 100, 1400, 900, 1920, 0, 1920, 1040) == (2440, 100) &&
      WindowSizePolicy.ResolvePixelPosition(120, 80, 900, 700, 0, 0, 0, 0) == (120, 80),
    "Desktop startup repositions restored windows fully inside the nearest monitor work area");
Check(startupWindowSource.Contains("WindowSizePolicy.ResolvePixelPosition", StringComparison.Ordinal) &&
      startupWindowSource.Contains("AppWindow.MoveAndResize", StringComparison.Ordinal) &&
      startupWindowSource.Contains("workArea.Value.X", StringComparison.Ordinal) &&
      startupWindowSource.Contains("workArea.Value.Y", StringComparison.Ordinal),
    "Desktop startup applies the clamped position and size when restoring the window");
Check(startupLauncherSource.Contains("ShowWindow(hwnd,ShowWindowNormal)", StringComparison.Ordinal) &&
      !startupLauncherSource.Contains("ShowWindow(hwnd,3)", StringComparison.Ordinal),
    "Desktop launcher preserves the restored window size instead of forcing maximize");

var noAdminCapabilities = new AccountCapabilities(false, false, false, false, false, false, false, false, false);
var moderatorCapabilities = noAdminCapabilities with { CanModerateCommunity = true };
var usersCapabilities = noAdminCapabilities with { CanManageUsers = true };
var rolesCapabilities = noAdminCapabilities with { CanManageRoles = true };
var auditCapabilities = noAdminCapabilities with { CanViewAuditLogs = true };
var statusesCapabilities = noAdminCapabilities with { CanManageProfessionalStatuses = true };
var communitySettingsCapabilities = noAdminCapabilities with { CanManageCommunitySettings = true };
var securityPolicyCapabilities = noAdminCapabilities with { CanManageSecurity = true };
var ownerCapabilities = noAdminCapabilities with { IsOwner = true };
Check(AdminNavigationPolicy.CanAccess("Admin Overview", true, moderatorCapabilities) &&
      AdminNavigationPolicy.CanAccess("Moderation", true, moderatorCapabilities) &&
      AdminNavigationPolicy.CanAccess("Users", true, usersCapabilities) &&
      AdminNavigationPolicy.CanAccess("Roles & Permissions", true, rolesCapabilities) &&
      AdminNavigationPolicy.CanAccess("Professional Statuses", true, statusesCapabilities) &&
      AdminNavigationPolicy.CanAccess("Community Settings", true, communitySettingsCapabilities) &&
      AdminNavigationPolicy.CanAccess("Audit Logs", true, auditCapabilities) &&
      AdminNavigationPolicy.CanAccess("Platform Admin", true, ownerCapabilities) &&
      AdminNavigationPolicy.CanAccess("BLACK OPS Access", true, ownerCapabilities) &&
      AdminNavigationPolicy.CanAccess("Official Contacts", true, ownerCapabilities) &&
      AdminNavigationPolicy.CanAccess("Security Policies", true, securityPolicyCapabilities) &&
      !AdminNavigationPolicy.CanAccess("Security Policies", true, moderatorCapabilities) &&
      !AdminNavigationPolicy.CanAccess("Official Contacts", true, moderatorCapabilities) &&
      !AdminNavigationPolicy.CanAccess("BLACK OPS Access", true, moderatorCapabilities) &&
      !AdminNavigationPolicy.CanAccess("Users", false, usersCapabilities) &&
      !AdminNavigationPolicy.CanAccess("Users", true, null) &&
      !AdminNavigationPolicy.CanAccess("Users", true, moderatorCapabilities) &&
      !AdminNavigationPolicy.CanAccess("Community Settings", true, moderatorCapabilities) &&
      !AdminNavigationPolicy.CanAccess("Unknown", true, ownerCapabilities) &&
      AdminNavigationPolicy.IsAdministrativeItem("Audit Logs") &&
      AdminNavigationPolicy.IsAdministrativeItem("Community Settings") &&
      AdminNavigationPolicy.IsAdministrativeItem("Official Contacts") &&
      AdminNavigationPolicy.IsAdministrativeItem("Security Policies") &&
      AdminNavigationPolicy.IsAdministrativeItem("BLACK OPS Access") &&
      !AdminNavigationPolicy.IsAdministrativeItem("Arsenal"),
    "Desktop admin navigation maps each page to its exact server capability and fails closed for guests, missing grants, and unknown routes");

Check(ToolPackageStore.IsPublicAddress(IPAddress.Parse("8.8.8.8")) &&
      ToolPackageStore.IsPublicAddress(IPAddress.Parse("2606:4700:4700::1111")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Loopback) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("10.0.0.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("172.20.0.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("192.168.1.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("169.254.1.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("100.64.0.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("192.0.2.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("198.51.100.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("203.0.113.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("240.0.0.1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("fc00::1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("fe80::1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("2001:db8::1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("2002:7f00:1::1")) &&
      !ToolPackageStore.IsPublicAddress(IPAddress.Parse("3fff::1")),
    "Imported tool URL host checks allow public IPv4/IPv6 and reject local, reserved, and documentation ranges");

Check(ToolPackageStore.IsSafeToolArchiveUri(new Uri("https://example.com/tools/archive.zip"), requireZipPath: true) &&
      !ToolPackageStore.IsSafeToolArchiveUri(new Uri("http://example.com/tools/archive.zip"), requireZipPath: true) &&
      !ToolPackageStore.IsSafeToolArchiveUri(new Uri("https://user:secret@example.com/tools/archive.zip"), requireZipPath: true) &&
      !ToolPackageStore.IsSafeToolArchiveUri(new Uri("https://example.com:8443/tools/archive.zip"), requireZipPath: true) &&
      !ToolPackageStore.IsSafeToolArchiveUri(new Uri("https://example.com/tools/archive"), requireZipPath: true) &&
      ToolPackageStore.IsSafeToolArchiveUri(new Uri("https://assets.example.com/download?id=123"), requireZipPath: false) &&
      !ToolPackageStore.IsSafeToolArchiveUri(new Uri("https://user:secret@assets.example.com/download"), requireZipPath: false) &&
      !ToolPackageStore.IsSafeToolArchiveUri(new Uri("https://assets.example.com:9443/download"), requireZipPath: false),
    "Imported tool downloads and redirects require HTTPS port 443 and reject embedded credentials");
using (var publicFeedHandler = PublicFeedHttpHandler.CreateHandler())
    Check(!publicFeedHandler.AllowAutoRedirect && !publicFeedHandler.UseCookies &&
          startupWindowSource.Split("new HttpClient(PublicFeedHttpHandler.CreateHandler())", StringSplitOptions.None).Length - 1 == 3,
        "Desktop public-feed HTTP handler blocks redirects and cookie persistence");

var importedPackageFixture = Path.Combine(Path.GetTempPath(), $"AstatRadon-import-smoke-{Guid.NewGuid():N}");
Directory.CreateDirectory(importedPackageFixture);
try
{
    var packageArchivePath = Path.Combine(importedPackageFixture, "trusted-tool.zip");
    using (var archive = ZipFile.Open(packageArchivePath, ZipArchiveMode.Create))
    using (var writer = new StreamWriter(archive.CreateEntry("scripts/check.py").Open()))
        writer.Write("print('safe fixture')");

    var packageStore = new ToolPackageStore(Path.Combine(importedPackageFixture, "catalog"));
    var package = await packageStore.ImportFileAsync(packageArchivePath);
    Check(package.ArchiveSha256 is { Length: 64 }, "Imported ZIP records its SHA-256");
    var launchFiles = await packageStore.ListLinuxEntryFilesAsync(package);
    var extraction = await packageStore.ExtractTemporaryAsync(package);
    try
    {
        Check(launchFiles.SequenceEqual(["scripts/check.py"]) &&
              File.ReadAllText(Path.Combine(extraction, "scripts", "check.py")) == "print('safe fixture')",
            "Imported Linux ZIP lists and safely extracts only the selected .py/.sh entry paths");
    }
    finally { ToolPackageStore.TryDeleteDirectory(extraction); }

    var storedArchive = Path.Combine(importedPackageFixture, "catalog", "ImportedTools", package.Id + ".zip");
    File.AppendAllText(storedArchive, "changed");
    bool changedArchiveRejected = false;
    try { await packageStore.ListLinuxEntryFilesAsync(package); }
    catch (InvalidDataException) { changedArchiveRejected = true; }
    Check(changedArchiveRejected, "Imported ZIP rejects changes after import");

    var traversalArchivePath = Path.Combine(importedPackageFixture, "traversal.zip");
    using (var archive = ZipFile.Open(traversalArchivePath, ZipArchiveMode.Create))
    using (var writer = new StreamWriter(archive.CreateEntry("../escape.py").Open()))
        writer.Write("print('must not extract')");
    var traversalRejected = false;
    try { await packageStore.ImportFileAsync(traversalArchivePath); }
    catch (InvalidDataException) { traversalRejected = true; }

    var symlinkArchivePath = Path.Combine(importedPackageFixture, "symlink.zip");
    using (var archive = ZipFile.Open(symlinkArchivePath, ZipArchiveMode.Create))
    {
        var symlink = archive.CreateEntry("scripts/linked.py");
        symlink.ExternalAttributes = unchecked((int)(0xA000u << 16));
        await using var writer = new StreamWriter(symlink.Open());
        await writer.WriteAsync("print('must not follow a link')");
    }
    var symlinkRejected = false;
    try { await packageStore.ImportFileAsync(symlinkArchivePath); }
    catch (InvalidDataException) { symlinkRejected = true; }
    var compressionArchivePath = Path.Combine(importedPackageFixture, "compression.zip");
    using (var archive = ZipFile.Open(compressionArchivePath, ZipArchiveMode.Create))
    using (var writer = new StreamWriter(archive.CreateEntry("scripts/large.txt").Open()))
        writer.Write(new string('A', 1_000_001));
    var compressionBombRejected = false;
    try { await packageStore.ImportFileAsync(compressionArchivePath); }
    catch (InvalidDataException) { compressionBombRejected = true; }
    await packageStore.RemoveAsync(package);
    Check(traversalRejected && symlinkRejected && compressionBombRejected && !(await packageStore.LoadAsync()).Any(),
        "Imported Linux ZIP rejects traversal paths, symbolic links, and extreme compression ratios, and package removal clears only its local catalog entry");
}
finally
{
    if (Directory.Exists(importedPackageFixture)) Directory.Delete(importedPackageFixture, recursive: true);
}

var desktopShellSource = File.ReadAllText(Path.Combine(
    repositoryRoot, "src", "AstatRadon.Desktop", "ViewModels", "ShellViewModel.cs"));
var unauthorizedSessionHandlers = System.Text.RegularExpressions.Regex.Matches(desktopShellSource,
    @"catch\s*\(AccountApiException ex2\)\s*when\s*\(ex2\.StatusCode\s*==\s*HttpStatusCode\.Unauthorized\)\s*\{\s*account\.Restore\(null\);\s*ClearAuthenticatedUiState\(");
var clearAuthenticatedState = System.Text.RegularExpressions.Regex.Match(desktopShellSource,
    @"private void ClearAuthenticatedUiState\(string profileMessage\)\s*\{(?<body>[\s\S]*?)\n\s*\}\s*private Task GenerateAsync");
var clearStateBody = clearAuthenticatedState.Success ? clearAuthenticatedState.Groups["body"].Value : "";
Check(unauthorizedSessionHandlers.Count >= 2 &&
      clearStateBody.Contains("CanManageRoles = false", StringComparison.Ordinal) &&
      clearStateBody.Contains("CanManageUsers = false", StringComparison.Ordinal) &&
      clearStateBody.Contains("CanViewAuditLogs = false", StringComparison.Ordinal) &&
      clearStateBody.Contains("IsOwner = false", StringComparison.Ordinal) &&
      clearStateBody.Contains("HasProfileAccount = false", StringComparison.Ordinal) &&
      clearStateBody.Contains("ProfileAccountId = null", StringComparison.Ordinal) &&
      clearStateBody.Contains("AdminUsers.Clear()", StringComparison.Ordinal) &&
      clearStateBody.Contains("ModerationWarnings.Clear()", StringComparison.Ordinal) &&
      clearStateBody.Contains("Sessions.Clear()", StringComparison.Ordinal) &&
      clearStateBody.Contains("ServerCapabilities = null", StringComparison.Ordinal),
    "Expired or revoked Desktop sessions clear cached identity, permissions, and administrative data");

var progressionMainWindowSource = File.ReadAllText(Path.Combine(
    repositoryRoot, "src", "AstatRadon.Desktop", "MainWindow.cs"));
var diagnosticAppSource = File.ReadAllText(Path.Combine(
    repositoryRoot, "src", "AstatRadon.Desktop", "App.xaml.cs"));
Check(diagnosticAppSource.Contains("RecordDiagnosticStage(string stage)", StringComparison.Ordinal) &&
      diagnosticAppSource.Contains("stage.Length > 80", StringComparison.Ordinal) &&
      diagnosticAppSource.Contains("diagnostics.log", StringComparison.Ordinal) &&
      diagnosticAppSource.Contains("c is >= 'a' and <= 'z'", StringComparison.Ordinal) &&
      diagnosticAppSource.Contains("or ':' or '-' or '_'", StringComparison.Ordinal) &&
      diagnosticAppSource.Contains("BoundedDiagnosticFile.Append", StringComparison.Ordinal) &&
      diagnosticAppSource.Contains("crashes.log", StringComparison.Ordinal) &&
      progressionMainWindowSource.Contains("page:render-start", StringComparison.Ordinal) &&
      progressionMainWindowSource.Contains("page:content-built", StringComparison.Ordinal) &&
      progressionMainWindowSource.Contains("auth:desktop-success", StringComparison.Ordinal),
    "Desktop crash breadcrumbs use bounded, allow-listed markers without user data");
var startupGatewaySource = await File.ReadAllTextAsync(Path.Combine(repositoryRoot, "src", "AstatRadon.Startup", "Gateway.cs"));
Check(startupGatewaySource.Contains("BoundedDiagnosticFile.Append", StringComparison.Ordinal) &&
      startupGatewaySource.Contains("maximumBytes: 128_000", StringComparison.Ordinal),
    "Startup Gateway failure logging uses the shared bounded writer");
var manifestHash = new string('A', 64);
var validManifestRow = $"desktop\tDesktop\tapp.dll\t{manifestHash}";
Check(PortableManifest.Parse(new[] { validManifestRow }).Count == 1, "Portable manifest accepts valid row");
foreach (var invalidRows in new[] {
    new[] { "desktop" },
    new[] { validManifestRow, validManifestRow },
    new[] { $"server\tServer\tapp.dll\t{manifestHash}" },
    new[] { "desktop\tDesktop\tapp.dll\tbad" },
    new[] { $"desktop\tDesktop\t../app.dll\t{manifestHash}" }
})
{
    bool rejected = false;
    try { PortableManifest.Parse(invalidRows); }
    catch (InvalidDataException) { rejected = true; }
    Check(rejected, "Portable manifest rejects invalid rows");
}
var portableRoot = Path.Combine(Path.GetTempPath(), "astat-portable-manifest");
Check(PortableManifestPath.Resolve(portableRoot, "Assets/Tools/file.dll").StartsWith(Path.GetFullPath(portableRoot), StringComparison.OrdinalIgnoreCase),
    "Portable manifest resolves nested component paths");
foreach (var unsafePath in new[] { "../outside", "a/../outside", @"C:\outside", "/absolute", "a\0b", "a//b" })
{
    bool rejectedPath = false;
    try { PortableManifestPath.Resolve(portableRoot, unsafePath); }
    catch (InvalidDataException) { rejectedPath = true; }
    Check(rejectedPath, "Portable manifest rejects unsafe path");
}
var startupSource = await File.ReadAllTextAsync(Path.Combine(repositoryRoot, "src", "AstatRadon.Startup", "Startup.cs"));
Check(startupSource.Contains("BoundedDiagnosticFile.Append", StringComparison.Ordinal) &&
      !startupSource.Contains("AppendAllText", StringComparison.Ordinal),
    "Startup inspection diagnostics use the shared bounded writer");
Check(progressionMainWindowSource.Contains("private static string ProgressionSourceDisplayText", StringComparison.Ordinal) &&
      progressionMainWindowSource.Contains("История временно недоступна. Проверьте соединение", StringComparison.Ordinal) &&
      !progressionMainWindowSource.Contains("Эта функция появится после обновления серверного API", StringComparison.Ordinal),
    "Desktop progression history uses user-facing event names and a truthful retry message");
var emptyLinkGraphBranch = System.Text.RegularExpressions.Regex.Match(progressionMainWindowSource,
    @"if\s*\(links\.Count\s*==\s*0\)\s*\{(?<body>[\s\S]*?)return;\s*\}");
Check(emptyLinkGraphBranch.Success &&
      emptyLinkGraphBranch.Groups["body"].Value.Contains("К кейсам и заметкам", StringComparison.Ordinal),
    "The empty local link graph keeps a visible route back to investigations");

var renderGeneration = new RenderGeneration();
var firstRenderGeneration = renderGeneration.Begin();
var secondRenderGeneration = renderGeneration.Begin();
Check(!renderGeneration.IsCurrent(firstRenderGeneration) && renderGeneration.IsCurrent(secondRenderGeneration),
    "A newer page render invalidates delayed updates from an older render");

var diagnosticDirectory = Path.Combine(Path.GetTempPath(), "AstatRadon-safe-log-smoke-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(diagnosticDirectory);
var diagnosticLog = Path.Combine(diagnosticDirectory, "events.log");
try
{
    using var logProvider = new SafeLogProvider(diagnosticLog);
    var logger = logProvider.CreateLogger("Smoke");
    try { ThrowForDiagnosticLog(); }
    catch (Exception exception)
    {
        logger.Log(LogLevel.Critical, new EventId(9), "formatted-secret-canary", exception,
            static (state, _) => state);
    }
    var logged = await File.ReadAllTextAsync(diagnosticLog);
    Check(logged.Contains(nameof(ThrowForDiagnosticLog), StringComparison.Ordinal) &&
          !logged.Contains("exception-secret-canary", StringComparison.Ordinal) &&
          !logged.Contains("formatted-secret-canary", StringComparison.Ordinal),
        "Safe diagnostics record exception stack traces without exception messages or formatted user input");

    var boundedLogger = logProvider.CreateLogger(new string('x', 1000));
    for (var index = 0; index < 6000; index++)
        boundedLogger.Log(LogLevel.Warning, new EventId(index), "ignored user-provided formatted state", null, static (state, _) => state);
    var rotatedEventLog = await File.ReadAllTextAsync(diagnosticLog);
    Check(new FileInfo(diagnosticLog).Length <= 1_000_000 &&
          new FileInfo(diagnosticLog + ".1").Length <= 1_000_000 &&
          rotatedEventLog.Contains(new string('x', 160), StringComparison.Ordinal) &&
          !rotatedEventLog.Contains(new string('x', 161), StringComparison.Ordinal),
        "Application event logs rotate within an exact byte limit and cap categories");

    var crashLog = Path.Combine(diagnosticDirectory, "crashes.log");
    var entryLength = BoundedDiagnosticFile.MaximumBytes * 3 / 5;
    var firstEntry = new string('a', entryLength);
    var secondEntry = new string('b', entryLength);
    var thirdEntry = new string('c', entryLength);
    BoundedDiagnosticFile.Append(crashLog, firstEntry);
    BoundedDiagnosticFile.Append(crashLog, secondEntry);
    BoundedDiagnosticFile.Append(crashLog, thirdEntry);
    var currentCrashLog = await File.ReadAllTextAsync(crashLog);
    var previousCrashLog = await File.ReadAllTextAsync(crashLog + ".1");
    Check(new FileInfo(crashLog).Length <= BoundedDiagnosticFile.MaximumBytes &&
          new FileInfo(crashLog + ".1").Length <= BoundedDiagnosticFile.MaximumBytes &&
          currentCrashLog == thirdEntry && previousCrashLog == secondEntry,
        "Crash diagnostics rotate at a fixed size and retain only the latest two bounded segments");
}
finally
{
    if (Directory.Exists(diagnosticDirectory)) Directory.Delete(diagnosticDirectory, recursive: true);
}

static void ThrowForDiagnosticLog() => throw new InvalidOperationException("exception-secret-canary");

using (var interfaces = System.Text.Json.JsonDocument.Parse(ToolEngine.Execute("network.interfaces", "")))
{
    Check(interfaces.RootElement.ValueKind == System.Text.Json.JsonValueKind.Array &&
        interfaces.RootElement.EnumerateArray().All(item => item.TryGetProperty("ipv4", out _) &&
            item.TryGetProperty("ipv6", out _) && item.TryGetProperty("dnsEnabled", out _)),
        "Network interfaces include optional IP routing properties");
}
var jsonCsv = ToolEngine.Execute("json.csv", """[{"name":"a,b","value":"42"},{"value":"hello","name":"next"}]""");
Check(System.Text.Json.JsonDocument.Parse(CsvTable.ToJson(jsonCsv)).RootElement.GetArrayLength() == 2, "JSON to CSV round trip");
Check(CsvTable.FromJson("""[{"value":"=1+1"}]""").Contains("'=1+1"), "JSON CSV neutralizes spreadsheet formulas");
Check(!ToolEngine.ValidateInput("json.csv", """[{"a":"1"},{"b":"2"}]""").IsValid, "JSON CSV rejects inconsistent columns");
var csvResult = ToolEngine.Execute("csv.json", "name,value\r\n\"a,b\",\"one\"\"two\"\r\nnext,\"line1\nline2\"");
using (var csvDoc = System.Text.Json.JsonDocument.Parse(csvResult))
{
    Check(csvDoc.RootElement.GetArrayLength() == 2 &&
          csvDoc.RootElement[0].GetProperty("name").GetString() == "a,b" &&
          csvDoc.RootElement[0].GetProperty("value").GetString() == "one\"two" &&
          csvDoc.RootElement[1].GetProperty("value").GetString() == "line1\nline2",
          "CSV preserves quoted fields and multiline values");
}
Check(new[] { "a,a\n1,2", "a,b\n1", "a\n\"unclosed", "a\n\"x\"z", "a\nb\"c" }
    .All(value => !ToolEngine.ValidateInput("csv.json", value).IsValid), "CSV rejects malformed tables");

Check(ToolEngine.Execute("sha256", "abc").Contains(
    "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
    StringComparison.OrdinalIgnoreCase), "SHA-256");

var validToolInput = ToolEngine.ValidateInput("bytes", "64");
var invalidToolInputs = new[]
{
    ToolEngine.ValidateInput("bytes", "65537"),
    ToolEngine.ValidateInput("base64.decode", "not base64!"),
    ToolEngine.ValidateInput("hex.decode", "ABC"),
    ToolEngine.ValidateInput("json.pretty", "{broken"),
    ToolEngine.ValidateInput("xml.validate", "<root>"),
    ToolEngine.ValidateInput("sha256", " "),
    ToolEngine.ValidateInput("unknown.tool", "x"),
    ToolEngine.ValidateInput("sha256", new string('x', ToolEngine.MaxInput + 1)),
};
Check(validToolInput.IsValid && invalidToolInputs.All(item => !item.IsValid) &&
      ToolEngine.ValidateInput("uuid", "").IsValid && ToolEngine.Execute("uuid", "").Length == 36,
    "Shared Tool Engine validates required input, size limits and supported formats before execution");
Check(ToolAvailabilityDisplayText.Label("nmap_oem_required").Contains("OEM-разрешение", StringComparison.Ordinal) &&
      ToolAvailabilityDisplayText.Label("nmap_oem_required").Contains("Npcap не включается", StringComparison.Ordinal),
    "Arsenal reports the exact Nmap OEM/Npcap distribution blocker instead of exposing an unavailable scanner as runnable");

var exifEngineInput = """[{"SourceFile":"private.jpg","FileType":"JPEG","ImageWidth":640}]""";
var exifEngineOutput = ToolEngine.Execute("exiftool.import", exifEngineInput);
Check(ToolEngine.ValidateInput("exiftool.import", exifEngineInput).IsValid &&
      !exifEngineOutput.Contains("private.jpg") && exifEngineOutput.Contains("640") &&
      !ToolEngine.ValidateInput("exiftool.import", "[]").IsValid,
    "Common tool engine validates and imports ExifTool reports without source paths");
Check(ToolEngine.Operations.All(op => ToolInputGuides.For(op) is { MaximumCharacters: > 0 } guide &&
      guide.Required == op.RequiresInput && !string.IsNullOrWhiteSpace(guide.Description)) &&
      ToolInputGuides.For(ToolEngine.Operations.Single(op => op.Id == "hex.decode")).Example == "48656C6C6F",
    "Every registered tool exposes a bounded input guide and specific formats include examples");

Check(ToolEngine.Operations.Where(op => op.Id is "security.http-headers" or "security.tls-certificate" or "recon.phone" or "recon.username")
      .All(op => ToolInputGuides.For(op).Example.Length > 0) &&
      ToolInputGuides.For(ToolEngine.Operations.Single(op => op.Id == "security.http-headers")).Example.Split('\n').Length == 2 &&
      ToolInputGuides.For(ToolEngine.Operations.Single(op => op.Id == "security.tls-certificate")).Example.Split('\n').Length == 2,
      "Network security guides show both required scope lines");
using (var validationCancellation = new CancellationTokenSource())
{
    validationCancellation.Cancel();
    foreach (var operation in new[] { "csv.json", "json.csv", "json.pretty", "uuid" })
    {
        bool cancelled = false;
        try { ToolEngine.ValidateInput(operation, "{}", validationCancellation.Token); }
        catch (OperationCanceledException) { cancelled = true; }
        Check(cancelled, $"Validation honors cancellation for {operation}");
    }
}
foreach (var xmlOperation in new[] { "xml.pretty", "xml.validate" })
{
    Check(ToolEngine.ValidateInput(xmlOperation, "<root><item /></root>").IsValid, "XML tool accepts ordinary documents");
    Check(!ToolEngine.ValidateInput(xmlOperation, "<!DOCTYPE root [<!ENTITY x 'test'>]><root>&x;</root>").IsValid,
        "XML tool rejects DTD in validation");
}
var stages = new List<ToolRunStage>();
var comparisonFirst = ToolExecutionResult.FromResult("hex.encode", 1, "41", DateTimeOffset.UtcNow);
var comparisonSecond = ToolExecutionResult.FromResult("hex.encode", 1, "42", DateTimeOffset.UtcNow);
var comparison = ToolExecutionComparison.Compare(comparisonFirst, comparisonSecond);
Check(!comparison.SameResult && comparison.FirstDifferentCharacter == 2 &&
      ToolExecutionComparison.Compare(comparisonFirst, comparisonFirst).SameResult &&
      ToolExecutionComparison.Compare(comparisonFirst, comparisonSecond with { Result = "41x", ResultCharacters = 3 }).FirstDifferentCharacter == 3,
    "Tool result comparison identifies changes and length differences");
var recipeEarlier = comparisonFirst with { OperationId = "text.recipe", TransformationSteps = [new("hex.encode", 1, 2)] };
var recipeLater = recipeEarlier with { TransformationSteps = [new("hex.encode", 1, 2) { ElapsedMilliseconds = 5 }, new("json.pretty", 2, 2)] };
var recipeDiff = ToolExecutionComparison.Compare(recipeEarlier, recipeLater);
Check(recipeDiff.SameResult && recipeDiff.StepDifferences.Count == 2 &&
      recipeDiff.StepDifferences[0].Later!.ElapsedMilliseconds == 5 && recipeDiff.StepDifferences[1].Earlier is null,
    "Tool comparison identifies changed timing and added recipe steps");
bool mismatchedOperationRejected = false;
try { _ = ToolExecutionComparison.Compare(comparisonFirst, comparisonSecond with { OperationId = "hex.decode" }); }
catch (ArgumentException) { mismatchedOperationRejected = true; }
Check(mismatchedOperationRejected, "Tool result comparison rejects different operations");
var sessionResult = await ToolExecutionSession.RunAsync("hex.encode", "A", new InlineProgress<ToolRunProgress>(p => stages.Add(p.Stage)));
Check(sessionResult.Result == "41" && stages.SequenceEqual(new[] { ToolRunStage.Validating, ToolRunStage.Running, ToolRunStage.Completed }),
    "Tool execution session reports ordered lifecycle stages and returns structured output");
Check(new ToolRunProgress(ToolRunStage.Validating, "").CompletedStages == 0 &&
      new ToolRunProgress(ToolRunStage.Running, "").CompletedStages == 1 &&
      new ToolRunProgress(ToolRunStage.Running, "").IsIndeterminate &&
      new ToolRunProgress(ToolRunStage.Completed, "").CompletedStages == ToolRunProgress.TotalStages &&
      !new ToolRunProgress(ToolRunStage.Completed, "").IsIndeterminate,
    "Tool progress counts completed lifecycle stages without estimating internal work");
using (var cancelledSession = new CancellationTokenSource())
{
    cancelledSession.Cancel();
    bool cancelled = false;
    try { await ToolExecutionSession.RunAsync("uuid", "", cancellation: cancelledSession.Token); }
    catch (OperationCanceledException) { cancelled = true; }
    Check(cancelled, "Tool execution session honors cancellation before execution");
}
using (var cancelAtRun = new CancellationTokenSource())
{
    var observedStages = new System.Collections.Concurrent.ConcurrentQueue<ToolRunStage>();
    var cancelProgress = new InlineProgress<ToolRunProgress>(step =>
    {
        observedStages.Enqueue(step.Stage);
        if (step.Stage == ToolRunStage.Running) cancelAtRun.Cancel();
    });
    bool stoppedAtRun = false;
    try { ToolExecutionSession.RunAsync("uuid", "", cancelProgress, cancelAtRun.Token).GetAwaiter().GetResult(); }
    catch (OperationCanceledException) { stoppedAtRun = true; }
    Check(stoppedAtRun && observedStages.SequenceEqual(new[] { ToolRunStage.Validating, ToolRunStage.Running }),
        "Arsenal cancellation at the running boundary omits completion");
}
bool invalidSession = false;
try { await ToolExecutionSession.RunAsync("hex.decode", "not hex"); }
catch (ArgumentException) { invalidSession = true; }
Check(invalidSession, "Tool execution session rejects invalid parameters");
var recipeFixture = new TransformationRecipe(1, ["base64.decode", "json.pretty"]);
foreach (var invalidRecipe in new[] {
    "{\"schemaVersion\":1,\"schemaVersion\":1,\"steps\":[\"trim\"]}",
    "{\"schemaVersion\":1,\"SchemaVersion\":1,\"steps\":[\"trim\"]}",
    "[1,\"trim\"]"
})
{
    bool rejected = false;
    try { LocalTransformationRecipe.Import(invalidRecipe); } catch (ArgumentException) { rejected = true; }
    Check(rejected, "Local recipe rejects ambiguous JSON");
}
var recipeFileBytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(LocalTransformationRecipe.Export(recipeFixture))).ToArray();
using (var recipeStream = new MemoryStream(recipeFileBytes))
{
    var importedRecipe = await LocalTransformationRecipe.ImportAsync(recipeStream);
    Check(importedRecipe.Steps.SequenceEqual(recipeFixture.Steps), "Recipe file imports UTF-8 BOM");
}
foreach (var bytes in new[] { new byte[LocalTransformationRecipe.MaximumFileBytes + 1], new byte[] { 0xff, 0xfe, 0xff } })
{
    using var invalidStream = new MemoryStream(bytes);
    bool rejectedFile = false;
    try { await LocalTransformationRecipe.ImportAsync(invalidStream); }
    catch (ArgumentException) { rejectedFile = true; }
    Check(rejectedFile, "Recipe file rejects oversized or invalid UTF-8 input");
}
var recipeProgress = new List<TransformationProgress>();
var recipeResult = LocalTransformationRecipe.Execute(LocalTransformationRecipe.Import(LocalTransformationRecipe.Export(recipeFixture)),
    Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"ok\":true}")), progress: new InlineProgress<TransformationProgress>(recipeProgress.Add));
var recipeEnvelope = ToolExecutionResult.FromRecipe(recipeResult, 42, DateTimeOffset.UnixEpoch);
Check(recipeEnvelope.TransformationSteps is { Count: 2 } &&
    recipeEnvelope.TransformationSteps.SequenceEqual(recipeResult.Steps) &&
    recipeEnvelope.OperationId == "text.recipe", "Recipe export preserves step metadata");
Check(ToolExecutionResult.FromResult("uuid", 0, "test", DateTimeOffset.UnixEpoch).TransformationSteps is null,
    "Ordinary tool results do not contain recipe steps");

Check(recipeProgress.Select(p => p.CompletedSteps).SequenceEqual(new[] { 1, 2 }) && recipeProgress.All(p => p.TotalSteps == 2), "Recipe reports completed steps");
Check(recipeResult.Steps.Count == 2 && recipeResult.Output.Contains('\n') &&
    recipeResult.Steps[0].OutputCharacters == recipeResult.Steps[1].InputCharacters, "Local recipes execute ordered transformations");
try { LocalTransformationRecipe.Execute(new(1, ["recon.dns"]), "example.com"); throw new InvalidOperationException("Network step accepted."); }
catch (ArgumentException) { }
try { LocalTransformationRecipe.Execute(new(1, ["base64.decode", "json.pretty"]), "bm90IGpzb24="); throw new InvalidOperationException("Invalid intermediate accepted."); }
catch (ArgumentException) { }
using (var recipeCancellation = new CancellationTokenSource())
{
    recipeCancellation.Cancel();
    try { LocalTransformationRecipe.Execute(recipeFixture, "", recipeCancellation.Token); throw new InvalidOperationException("Cancellation ignored."); }
    catch (OperationCanceledException) { }
}
var structuredResult = ToolEngine.ExecuteStructured("base64.encode", "input-secret-canary");
var structuredJson = JsonSerializer.Serialize(structuredResult);
var specializedArsenalResult = ToolExecutionResult.FromResult("dns.lookup", 23, "DNS response", DateTimeOffset.UtcNow.AddSeconds(-1));
Check(structuredResult.SchemaVersion == 1 && structuredResult.OperationId == "base64.encode" &&
      structuredResult.Result == Convert.ToBase64String(Encoding.UTF8.GetBytes("input-secret-canary")) &&
      structuredResult.SubmittedTextCharacters == "input-secret-canary".Length &&
      structuredResult.ResultCharacters == structuredResult.Result.Length &&
      structuredResult.CompletedAtUtc >= structuredResult.StartedAtUtc &&
      !structuredJson.Contains("input-secret-canary", StringComparison.Ordinal) &&
      specializedArsenalResult.OperationId == "dns.lookup" && specializedArsenalResult.Result == "DNS response" &&
      specializedArsenalResult.ResultCharacters == "DNS response".Length,
    "Arsenal structured results are versioned, record execution metadata, and exclude source input across local and specialized operations");

Check(ToolEngine.ValidateInput("json.unescape", "\"\"").IsValid &&
      ToolEngine.Execute("json.unescape", ToolEngine.Execute("json.escape", "Привет\nмир")) == "Привет\nмир" &&
      new[] { "null", "{}", "42", "{broken" }.All(value => !ToolEngine.ValidateInput("json.unescape", value).IsValid),
    "JSON unescape accepts strings and rejects other JSON values and malformed input");

var formattedJson = ToolEngine.Execute("json.pretty", "{\"ok\":true,\"items\":[1,2]}");
using (var parsedJson = JsonDocument.Parse(formattedJson))
{
    Check(formattedJson.Contains('\n') && parsedJson.RootElement.GetProperty("items").GetArrayLength() == 2,
        "JSON formatter validates input and emits readable formatted JSON");
}
var malformedJsonRejected = false;
try { ToolEngine.Execute("json.pretty", "{\"ok\":"); }
catch (System.Text.Json.JsonException) { malformedJsonRejected = true; }
Check(malformedJsonRejected, "JSON formatter rejects incomplete JSON");
var invalidJsonMessage = ToolExecutionErrorDisplayText.Describe(new System.Text.Json.JsonException("The input does not contain any JSON tokens. LineNumber: 0."));
var invalidXmlMessage = ToolExecutionErrorDisplayText.Describe(new System.Xml.XmlException("Unexpected end of file at line 1, position 2."));
var unexpectedToolErrorMessage = ToolExecutionErrorDisplayText.Describe(new InvalidOperationException("private implementation detail"));
Check(invalidJsonMessage.Contains("Некорректный JSON", StringComparison.Ordinal) &&
      invalidXmlMessage.Contains("Некорректный XML", StringComparison.Ordinal) &&
      unexpectedToolErrorMessage.Contains("Не удалось выполнить операцию", StringComparison.Ordinal) &&
      !invalidJsonMessage.Contains("JsonException", StringComparison.Ordinal) &&
      !invalidJsonMessage.Contains("LineNumber", StringComparison.Ordinal) &&
      !unexpectedToolErrorMessage.Contains("private implementation detail", StringComparison.Ordinal),
    "Arsenal tool failures use concise Russian guidance without exposing raw parser or implementation errors");

var formattedXml = ToolEngine.Execute("xml.pretty", "<root><item id=\"1\">ok</item></root>");
Check(formattedXml.Contains('\n') && XDocument.Parse(formattedXml).Root?.Element("item")?.Value == "ok",
    "XML formatter validates input and emits readable formatted XML");
Check(ToolEngine.Execute("code.template", "java").Contains("public class Main", StringComparison.Ordinal) &&
      !ToolEngine.Execute("code.template", "java").Contains("partial class", StringComparison.Ordinal),
      "Java template uses valid class declaration syntax");
Check(ToolEngine.Execute("code.template", "python").Contains("if __name__ == \"__main__\":", StringComparison.Ordinal),
    "Python code template is available through the shared tool engine");

using (var apiAddressHttp = new HttpClient())
{
    var apiAddressClient = new AccountClient(apiAddressHttp);
    apiAddressClient.Configure("https://astatradon.online/");
    apiAddressClient.Configure("https://api.astatradon.online/");
    apiAddressClient.Configure("https://localhost/");
    var rejectedApiAddresses = new[]
    {
        "https://unexpected.astatradon.online/",
        "https://astatradon.online.evil.example/",
        "https://evil-astatradon.online/",
        "https://example.com/",
        "http://astatradon.online/",
        "https://user@astatradon.online/",
        "https://astatradon.online/?target=other",
        "https://astatradon.online/#other"
    };
    var allUntrustedAddressesRejected = true;
    foreach (var address in rejectedApiAddresses)
    {
        try { apiAddressClient.Configure(address); allUntrustedAddressesRejected = false; }
        catch (ArgumentException) { }
    }
    Check(allUntrustedAddressesRejected,
        "Account API client accepts only the approved HTTPS API hosts or loopback and rejects other subdomains, URL credentials, query, and fragments");
}

var catalogRequestMatched = false;
var catalogHandler = new DelegateHttpMessageHandler((request, _) =>
{
    catalogRequestMatched = request.Method == HttpMethod.Get &&
        request.RequestUri == new Uri("https://astatradon.online/releases");
    return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
    {
        RequestMessage = request,
        Content = new StringContent(
            "[{\"version\":\"0.5.0\",\"channel\":\"Beta\",\"sizeBytes\":149011451,\"sha256\":\"da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669\"}]",
            Encoding.UTF8, "application/json")
    });
});
using (var catalogHttp = new HttpClient(catalogHandler))
{
    var catalogClient = new AccountClient(catalogHttp);
    catalogClient.Configure("https://astatradon.online");
    var releases = await catalogClient.GetPublicReleasesAsync();
    Check(catalogRequestMatched && releases.Count == 1 &&
          releases[0].GetProperty("version").GetString() == "0.5.0" &&
          releases[0].GetProperty("channel").GetString() == "Beta" &&
          releases[0].GetProperty("sizeBytes").GetInt64() == 149011451 &&
          releases[0].GetProperty("sha256").GetString() == "da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669",
        "Desktop API client requests and parses the public release catalog");
}

using (var throttledCatalogHttp = new HttpClient(new DelegateHttpMessageHandler((request, _) =>
{
    return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.TooManyRequests)
    {
        RequestMessage = request,
        Content = new StringContent("{}", Encoding.UTF8, "application/json")
    });
})))
{
    var throttledCatalogClient = new AccountClient(throttledCatalogHttp);
    throttledCatalogClient.Configure("https://astatradon.online");
    var receivedRateLimit = false;
    try { await throttledCatalogClient.GetPublicReleasesAsync(); }
    catch (AccountApiException ex)
    {
        receivedRateLimit = ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests &&
            ex.Message.Contains("Слишком много запросов", StringComparison.Ordinal);
    }
    Check(receivedRateLimit, "Desktop release catalog reports HTTP 429 as concise Russian guidance");
}

var eventRequestStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var eventHandler = new DelegateHttpMessageHandler((_, _) =>
{
    eventRequestStarted.TrySetResult();
    return Task.FromException<HttpResponseMessage>(new HttpRequestException("network-canary"));
});
using (var eventHttp = new HttpClient(eventHandler))
using (var eventCancellation = new CancellationTokenSource())
{
    var eventAccount = new AccountClient(eventHttp);
    eventAccount.Configure("https://astatradon.online");
    eventAccount.Restore(new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddMinutes(5)));
    var eventClient = new CommunityApiClient(eventAccount);
    var eventListener = eventClient.ListenForMessageEventsAsync("general", static _ => { }, eventCancellation.Token);
    await eventRequestStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
    eventCancellation.Cancel();
    await eventListener.WaitAsync(TimeSpan.FromSeconds(2));
    Check(eventListener.IsCompletedSuccessfully, "Nexus event-stream cancellation during reconnect backoff completes cleanly");
}

{
    var operationForReceipt = Guid.NewGuid();
    var bodies = new List<string>();
    using var http = new HttpClient(new DelegateHttpMessageHandler(async (request, _) =>
    {
        bodies.Add(await request.Content!.ReadAsStringAsync());
        if (bodies.Count == 1) throw new TaskCanceledException("Simulated timeout");
        return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(JsonSerializer.Serialize(new { operationId = operationForReceipt, requestId = JsonDocument.Parse(bodies[^1]).RootElement.GetProperty("requestId").GetGuid() })) };
    }));
    var client = new AccountClient(http);
    client.Configure("https://astatradon.online");
    client.Restore(new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddMinutes(5)));
    await client.CreateBlackOperationsTaskTemplateAsync(operationForReceipt, "evidence_intake_v1");
    using var requestBody = JsonDocument.Parse(bodies[0]);
    Check(bodies.Count == 2 && bodies[0] == bodies[1] &&
        requestBody.RootElement.GetProperty("requestId").GetGuid() != Guid.Empty,
        "Workflow timeout retries the identical request identifier");
}

{
    var operationForReceipt = Guid.NewGuid();
    var bodies = new List<string>();
    using var http = new HttpClient(new DelegateHttpMessageHandler(async (request, _) =>
    {
        bodies.Add(await request.Content!.ReadAsStringAsync());
        return new HttpResponseMessage(bodies.Count == 1 ? System.Net.HttpStatusCode.BadGateway : System.Net.HttpStatusCode.OK)
            { Content = new StringContent(JsonSerializer.Serialize(new { operationId = operationForReceipt, requestId = JsonDocument.Parse(bodies[^1]).RootElement.GetProperty("requestId").GetGuid() })) };
    }));
    var client = new AccountClient(http);
    client.Configure("https://astatradon.online");
    client.Restore(new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddMinutes(5)));
    await client.CreateBlackOperationsTaskTemplateAsync(operationForReceipt, "evidence_intake_v1");
    Check(bodies.Count == 2 && bodies[0] == bodies[1], "Workflow gateway retry preserves the request identifier");
}

{
    var operationForReceipt = Guid.NewGuid();
    var bodies = new List<string>();
    using var http = new HttpClient(new DelegateHttpMessageHandler(async (request, _) =>
    {
        bodies.Add(await request.Content!.ReadAsStringAsync());
        return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(JsonSerializer.Serialize(new { operationId = operationForReceipt, requestId = JsonDocument.Parse(bodies[^1]).RootElement.GetProperty("requestId").GetGuid() })) };
    }));
    var client = new AccountClient(http);
    client.Configure("https://astatradon.online");
    client.Restore(new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddMinutes(5)));
    var id = Guid.NewGuid();
    var operation = operationForReceipt;
    CustomWorkflowStep[] steps = [new("Sources", "Record source details", 1, [], false),
        new("Review", "Review source details", 2, [0], true)];
    await client.SubmitCustomWorkflowAsync(operation, steps, id);
    await client.SubmitCustomWorkflowAsync(operation, steps, id);
    using var body = JsonDocument.Parse(bodies[0]);
    Check(bodies.Count == 2 && bodies[0] == bodies[1] && body.RootElement.GetProperty("requestId").GetGuid() == id,
        "Manual workflow retry preserves the caller request identifier and payload");
}

{
    var operationForReceipt = Guid.NewGuid();
    var bodies = new List<string>();
    using var http = new HttpClient(new DelegateHttpMessageHandler(async (request, _) =>
    {
        bodies.Add(await request.Content!.ReadAsStringAsync());
        return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(JsonSerializer.Serialize(new { operationId = operationForReceipt, requestId = JsonDocument.Parse(bodies[^1]).RootElement.GetProperty("requestId").GetGuid() })) };
    }));
    var client = new AccountClient(http);
    client.Configure("https://astatradon.online");
    client.Restore(new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddMinutes(5)));
    var id = Guid.NewGuid();
    var operation = operationForReceipt;
    await client.SubmitWorkflowTemplateAsync(operation, "evidence_intake_v1", id);
    await client.SubmitWorkflowTemplateAsync(operation, "evidence_intake_v1", id);
    using var body = JsonDocument.Parse(bodies[0]);
    Check(bodies.Count == 2 && bodies[0] == bodies[1] && body.RootElement.GetProperty("requestId").GetGuid() == id,
        "Manual template retry preserves the caller request identifier and payload");
}

{
    using var http = new HttpClient(new DelegateHttpMessageHandler((_, _) =>
        Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("{}") })));
    var client = new AccountClient(http);
    client.Configure("https://astatradon.online");
    client.Restore(new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddMinutes(5)));
    bool rejected = false;
    try { await client.SubmitWorkflowTemplateAsync(Guid.NewGuid(), "evidence_intake_v1", Guid.NewGuid()); }
    catch (InvalidDataException) { rejected = true; }
    Check(rejected, "Workflow rejects an unbound success receipt");
}
foreach (var deniedStatus in new[] { System.Net.HttpStatusCode.Unauthorized, System.Net.HttpStatusCode.Forbidden })
{
    int requests = 0, denied = 0;
    using var http = new HttpClient(new DelegateHttpMessageHandler((_, _) =>
    {
        requests++;
        return Task.FromResult(new HttpResponseMessage(deniedStatus) { Content = new StringContent("{}") });
    }));
    var roomAccount = new AccountClient(http);
    roomAccount.Configure("https://astatradon.online");
    roomAccount.Restore(new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddMinutes(5)));
    await roomAccount.ListenForBlackOperationsMessagesAsync(Guid.NewGuid(), "general", () => { },
        onAccessDenied: () => denied++).WaitAsync(TimeSpan.FromSeconds(5));
    Check(requests == 1 && denied == 1, "Room stream stops immediately on access denial");
}

var releaseBytes = Encoding.UTF8.GetBytes("verified package bytes");
var releaseManifestJson = JsonSerializer.Serialize(new
{
    version = "0.5.0",
    channel = "Beta",
    name = "AstatRadon-0.5.0.zip",
    size = releaseBytes.Length,
    sha256 = Convert.ToHexString(SHA256.HashData(releaseBytes)),
    parts = new[] { "part-0.bin" }
});
var releaseRoot = new Uri("https://astatradon.online/download/");
var forbiddenReleaseRootRequests = 0;
using (var forbiddenReleaseHttp = new HttpClient(new DelegateHttpMessageHandler((request, _) =>
       {
           forbiddenReleaseRootRequests++;
           return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { RequestMessage = request });
       })))
{
    var forbiddenReleaseRootsRejected = true;
    foreach (var root in new[] { "https://api.astatradon.online/download/", "https://unexpected.astatradon.online/download/" })
    {
        try { await new ReleasePackageDownloader(forbiddenReleaseHttp).GetManifestAsync(new Uri(root)); forbiddenReleaseRootsRejected = false; }
        catch (InvalidOperationException) { }
    }
    Check(forbiddenReleaseRootsRejected && forbiddenReleaseRootRequests == 0,
        "Release package downloader rejects API and unexpected subdomains before any network request");
}
var releaseHandler = new DelegateHttpMessageHandler((request, _) => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
{
    RequestMessage = request,
    Content = request.RequestUri!.AbsolutePath.EndsWith("release.json", StringComparison.Ordinal)
        ? new StringContent(releaseManifestJson, Encoding.UTF8, "application/json")
        : new ByteArrayContent(releaseBytes)
}));
using (var releaseHttp = new HttpClient(releaseHandler))
{
    var downloader = new ReleasePackageDownloader(releaseHttp);
    var releaseTestDirectory = Path.Combine(Path.GetTempPath(), "AstatRadon-release-smoke-" + Guid.NewGuid().ToString("N"));
    try
    {
        var manifest = await downloader.GetManifestAsync(releaseRoot);
        var reports = new List<ReleaseDownloadProgress>();
        var saved = await downloader.DownloadAndVerifyAsync(releaseRoot, manifest, releaseTestDirectory,
            new InlineProgress<ReleaseDownloadProgress>(reports.Add));
        Check(File.ReadAllBytes(saved).SequenceEqual(releaseBytes) && reports.Any(item => item.BytesReceived == releaseBytes.Length),
            "Release downloader streams package parts and reports progress");
        var second = await downloader.DownloadAndVerifyAsync(releaseRoot, manifest, releaseTestDirectory);
        Check(Path.GetFileName(second) == "AstatRadon-0.5.0 (2).zip" && File.ReadAllBytes(saved).SequenceEqual(releaseBytes),
            "Release downloader never overwrites an existing package");

        var unsafeManifestRejected = false;
        try { ReleasePackageDownloader.ValidateManifest(manifest with { Parts = ["../outside.bin"] }); }
        catch (InvalidDataException) { unsafeManifestRejected = true; }
        Check(unsafeManifestRejected, "Release downloader rejects path traversal in package parts");
        var skippedPartRejected = false;
        try { ReleasePackageDownloader.ValidateManifest(manifest with { Parts = ["part-1.bin"] }); }
        catch (InvalidDataException) { skippedPartRejected = true; }
        Check(skippedPartRejected, "Release downloader requires a gap-free ordered package manifest");

        var wrongHashRejected = false;
        try { await downloader.DownloadAndVerifyAsync(releaseRoot, manifest with { Sha256 = new string('0', 64) }, releaseTestDirectory); }
        catch (InvalidDataException) { wrongHashRejected = true; }
        Check(wrongHashRejected && Directory.GetFiles(releaseTestDirectory, "*.download").Length == 0 && Directory.GetFiles(releaseTestDirectory, "*.zip").Length == 2,
            "Release downloader deletes unverified temporary files and never publishes a mismatched archive");

        var hangingHandler = new DelegateHttpMessageHandler((request, _) => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            RequestMessage = request,
            Content = new StreamContent(new HangingReadStream())
        }));
        using var hangingHttp = new HttpClient(hangingHandler) { Timeout = Timeout.InfiniteTimeSpan };
        var stalledDownloadTimedOut = false;
        try
        {
            await new ReleasePackageDownloader(hangingHttp, TimeSpan.FromMilliseconds(100))
                .DownloadAndVerifyAsync(releaseRoot, manifest, releaseTestDirectory);
        }
        catch (TimeoutException) { stalledDownloadTimedOut = true; }
        Check(stalledDownloadTimedOut && Directory.GetFiles(releaseTestDirectory, "*.download").Length == 0 &&
              Directory.GetFiles(releaseTestDirectory, "*.zip").Length == 2,
            "Release downloader times out stalled response bodies and removes partial packages");

        using var canceled = new CancellationTokenSource();
        canceled.Cancel();
        var cancellationObserved = false;
        try { await downloader.DownloadAndVerifyAsync(releaseRoot, manifest, releaseTestDirectory, cancellationToken: canceled.Token); }
        catch (OperationCanceledException) { cancellationObserved = true; }
        Check(cancellationObserved && Directory.GetFiles(releaseTestDirectory, "*.download").Length == 0,
            "Release downloader honors cancellation without leaving partial data");

        var redirectHandler = new DelegateHttpMessageHandler((request, _) => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.Redirect)
        {
            RequestMessage = request,
            Headers = { Location = new Uri("https://downloads.example.invalid/release.json") }
        }));
        using var redirectHttp = new HttpClient(redirectHandler);
        var redirectRejected = false;
        try { await new ReleasePackageDownloader(redirectHttp).GetManifestAsync(releaseRoot); }
        catch (HttpRequestException) { redirectRejected = true; }
        Check(redirectRejected, "Release downloader rejects redirects before following an alternate host");

        var oversizedManifestBytes = Encoding.UTF8.GetBytes(releaseManifestJson + new string(' ', 128 * 1024 + 1));
        var oversizedManifestHandler = new DelegateHttpMessageHandler((request, _) =>
        {
            var content = new StreamContent(new MemoryStream(oversizedManifestBytes, writable: false));
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            content.Headers.ContentLength = null;
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { RequestMessage = request, Content = content });
        });
        using var oversizedManifestHttp = new HttpClient(oversizedManifestHandler);
        var oversizedManifestRejected = false;
        try { await new ReleasePackageDownloader(oversizedManifestHttp).GetManifestAsync(releaseRoot); }
        catch (InvalidDataException) { oversizedManifestRejected = true; }
        Check(oversizedManifestRejected, "Release downloader bounds chunked manifests without Content-Length");
    }
    finally { if (Directory.Exists(releaseTestDirectory)) Directory.Delete(releaseTestDirectory, recursive: true); }
}

using (var publisherKey = RSA.Create(2048))
{
    var unsigned = new ReleasePackageManifest("0.5.0", "Beta", "AstatRadon-0.5.0.zip", releaseBytes.Length,
        Convert.ToHexString(SHA256.HashData(releaseBytes)), ["part-0.bin"]);
    var signature = Convert.ToBase64String(publisherKey.SignData(
        ReleasePackageDownloader.GetSignaturePayload(unsigned), HashAlgorithmName.SHA256, RSASignaturePadding.Pss));
    var signed = unsigned with { Signature = signature };
    using var signedHttp = new HttpClient(new DelegateHttpMessageHandler((request, _) => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
    {
        RequestMessage = request,
        Content = new ByteArrayContent(releaseBytes)
    })));
    var signedDirectory = Path.Combine(Path.GetTempPath(), "AstatRadon-signed-release-smoke-" + Guid.NewGuid().ToString("N"));
    try
    {
        var verifier = new ReleasePackageDownloader(signedHttp, trustedPublisherPublicKeyPem: publisherKey.ExportSubjectPublicKeyInfoPem());
        var signedPath = await verifier.DownloadAndVerifyAsync(releaseRoot, signed, signedDirectory);
        Check(File.Exists(signedPath), "Release downloader verifies the configured publisher RSA-PSS signature in addition to SHA-256");

        var rejectedBadSignature = false;
        try { await verifier.DownloadAndVerifyAsync(releaseRoot, signed with { Signature = Convert.ToBase64String(new byte[256]) }, signedDirectory); }
        catch (InvalidDataException) { rejectedBadSignature = true; }
        var rejectedUnsigned = false;
        try { await verifier.DownloadAndVerifyAsync(releaseRoot, unsigned, signedDirectory); }
        catch (InvalidDataException) { rejectedUnsigned = true; }
        Check(rejectedBadSignature && rejectedUnsigned && Directory.GetFiles(signedDirectory, "*.download").Length == 0 &&
              Directory.GetFiles(signedDirectory, "*.zip").Length == 1,
            "Trusted release verification rejects altered or unsigned manifests and removes unverified files");

        var unconfiguredVerifierRejectedSignedManifest = false;
        try { await new ReleasePackageDownloader(signedHttp).DownloadAndVerifyAsync(releaseRoot, signed, signedDirectory); }
        catch (InvalidDataException) { unconfiguredVerifierRejectedSignedManifest = true; }
        Check(unconfiguredVerifierRejectedSignedManifest,
            "Release downloader refuses to treat a signed manifest as trusted when no publisher key is configured");

        var privateKeyRejected = false;
        try { _ = new ReleasePackageDownloader(signedHttp, trustedPublisherPublicKeyPem: publisherKey.ExportRSAPrivateKeyPem()); }
        catch (ArgumentException) { privateKeyRejected = true; }
        Check(privateKeyRejected, "Release downloader configuration accepts only public publisher keys");
    }
    finally { if (Directory.Exists(signedDirectory)) Directory.Delete(signedDirectory, recursive: true); }
}

using (var intelCache = new IntelResponseCache(sizeLimitBytes: 2048, maxEntryBytes: 1024))
{
    Check(IntelResponseCache.DefaultSizeLimitBytes == 16L * 1024 * 1024 &&
        IntelResponseCache.DefaultMaxEntryBytes == 2L * 1024 * 1024,
        "Default intelligence cache remains small for constrained server hosts");
    using var document = JsonDocument.Parse("{\"status\":\"ready\"}");
    var response = document.RootElement.Clone();
    intelCache.Set("small", response, TimeSpan.FromMinutes(1));
    Check(intelCache.TryGetValue<JsonElement>("small", out var cached) && cached.GetProperty("status").GetString() == "ready",
        "Bounded intelligence cache returns normal cached JSON responses");
    intelCache.Set("oversized", response, TimeSpan.FromMinutes(1), estimatedSizeBytes: 1025);
    Check(!intelCache.TryGetValue<JsonElement>("oversized", out _),
        "Bounded intelligence cache skips entries above the per-entry ceiling");
}

if (OperatingSystem.IsWindows())
{
    var keyVault = new DeviceTrustVault();
    using var testDeviceKey = keyVault.CreateKeyPair();
    try
    {
        if (keyVault.IsHardwareKey(testDeviceKey))
        {
            bool privateExportRejected = false;
            try
            {
                byte[] exported = testDeviceKey.ExportPkcs8PrivateKey();
                CryptographicOperations.ZeroMemory(exported);
            }
            catch (CryptographicException) { privateExportRejected = true; }
            Check(privateExportRejected, "TPM device key is non-exportable");
        }
        else
        {
            byte[] privateKey = testDeviceKey.ExportPkcs8PrivateKey();
            try { Check(privateKey.Length > 0, "DPAPI software device-key fallback remains usable without TPM"); }
            finally { CryptographicOperations.ZeroMemory(privateKey); }
        }
    }
    finally { keyVault.DeleteTemporaryKey(testDeviceKey); }

    var fixtureDirectory = Path.Combine(Path.GetTempPath(), "AstatRadon-device-trust-smoke-" + Guid.NewGuid().ToString("N"));
    var fixtureVault = new DeviceTrustVault(fixtureDirectory);
    try
    {
        string? sidPseudonym = await fixtureVault.CreateSidPseudonymAsync();
        Guid deviceId = Guid.NewGuid();
        using (var signingKey = fixtureVault.CreateKeyPair())
        {
            await fixtureVault.SaveAsync(deviceId, "smoke-trust-token", signingKey, sidPseudonym, strictIp: true);
            var storedCredential = await fixtureVault.LoadAsync();
            Check(storedCredential is { TrustToken: "smoke-trust-token", StrictIp: true } &&
                  storedCredential.DeviceId == deviceId &&
                  storedCredential.TpmProtected == fixtureVault.IsHardwareKey(signingKey) &&
                  (!storedCredential.TpmProtected || string.IsNullOrEmpty(storedCredential.PrivateKeyPkcs8)),
                "Device Trust stores only TPM key metadata or DPAPI-protected software key material");

            using var restoredKey = fixtureVault.OpenKey(storedCredential!);
            using var verifier = ECDsa.Create();
            verifier.ImportSubjectPublicKeyInfo(signingKey.ExportSubjectPublicKeyInfo(), out _);
            byte[] proofData = System.Text.Encoding.UTF8.GetBytes("device-trust-roundtrip");
            byte[] proof = restoredKey.SignData(proofData, HashAlgorithmName.SHA256);
            Check(verifier.VerifyData(proofData, proof, HashAlgorithmName.SHA256), "Device Trust key survives protected save/load and can sign again");
        }

        fixtureVault.Delete();
        Check(await fixtureVault.LoadAsync() is null, "Device Trust revoke removes the protected local credential");

        string installIdPath = Path.Combine(fixtureDirectory, "install-id.txt");
        await File.WriteAllBytesAsync(installIdPath, new byte[65]);
        string repairedInstallId = await fixtureVault.GetInstallIdAsync();
        Check(Guid.TryParseExact(repairedInstallId, "N", out _) && new FileInfo(installIdPath).Length == 32,
            "Device Trust replaces an oversized local install identifier without reading it unbounded");

        string credentialPath = Path.Combine(fixtureDirectory, "device-trust.dat");
        await File.WriteAllBytesAsync(credentialPath, new byte[1024 * 1024 + 1]);
        Check(await fixtureVault.LoadAsync() is null && !File.Exists(credentialPath),
            "Device Trust discards an oversized protected credential before decryption");
    }
    finally
    {
        fixtureVault.Delete();
        foreach (var fileName in new[] { "install-id.txt", "install-id.txt.tmp", "device-trust.dat", "device-trust.dat.tmp" })
        {
            var fixtureFile = Path.Combine(fixtureDirectory, fileName);
            if (File.Exists(fixtureFile)) File.Delete(fixtureFile);
        }
        if (Directory.Exists(fixtureDirectory)) Directory.Delete(fixtureDirectory);
    }
}

var model = new ToolViewModel
{
    Input = "AstatRadon",
    SelectedOperation = ToolEngine.Operations.Single(operation => operation.Id == "base64.encode"),
};
await model.RunCommand.ExecuteAsync(null);
Check(model.Output == "QXN0YXRSYWRvbg==", "MVVM Base64 command");
Check(model.StructuredResult?.OperationId == "base64.encode" && model.RunStage == ToolRunStage.Completed,
    "MVVM exposes structured execution results and completion stage");
model.ClearCommand.Execute(null);
Check(model.StructuredResult is null && model.RunStage is null && model.Output == "",
    "Clearing the tool model also clears execution metadata");


var passwords = PasswordGenerator.Generate(new PasswordOptions(24, 3));
Check(passwords.Length == 3 && passwords.All(password => password.Length == 24),
    "Password generation");

var savedSession = new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddHours(1));
var account = new SmokeAccount(savedSession);
var vault = new SmokeSessionVault(savedSession);
var gateway = new GatewayViewModel(account, vault);
Check(!gateway.RememberMe, "Remembered sign-in is opt-in by default");
await gateway.RestoreRememberedSessionAsync();
Check(account.Session is null && vault.StoredSession is null && vault.LoadCalls == 0,
    "Startup requires fresh sign-in and clears a legacy saved session");
Check(account.ProfileCalls == 0, "Startup does not validate a stored refresh token");

if (OperatingSystem.IsWindows())
{
    var sessionDirectory = Path.Combine(Path.GetTempPath(), "AstatRadon-session-vault-smoke-" + Guid.NewGuid().ToString("N"));
    var sessionFile = Path.Combine(sessionDirectory, "session.dat");
    var temporarySessionFile = sessionFile + ".tmp";
    try
    {
        var protectedVault = new SessionVault(sessionDirectory);
        await protectedVault.SaveAsync(savedSession);
        var protectedSessionBytes = await File.ReadAllBytesAsync(sessionFile);
        var protectedText = Encoding.UTF8.GetString(protectedSessionBytes);
        CryptographicOperations.ZeroMemory(protectedSessionBytes);
        Check(!protectedText.Contains(savedSession.AccessToken, StringComparison.Ordinal) &&
              !protectedText.Contains(savedSession.RefreshToken, StringComparison.Ordinal),
            "Remembered Desktop sessions remain DPAPI-protected on disk");
        var restoredSession = await protectedVault.LoadAsync();
        Check(restoredSession == savedSession, "SessionVault can restore a current-user protected session during the active application flow");

        await File.WriteAllBytesAsync(sessionFile, new byte[1024 * 1024 + 1]);
        Check(await protectedVault.LoadAsync() is null && !File.Exists(sessionFile),
            "SessionVault discards an oversized protected session before decryption");

        byte[] temporaryPlaintext = JsonSerializer.SerializeToUtf8Bytes(savedSession);
        byte[] temporaryProtected = ProtectedData.Protect(temporaryPlaintext, null, DataProtectionScope.CurrentUser);
        try { await File.WriteAllBytesAsync(temporarySessionFile, temporaryProtected); }
        finally
        {
            CryptographicOperations.ZeroMemory(temporaryPlaintext);
            CryptographicOperations.ZeroMemory(temporaryProtected);
        }
        await protectedVault.SaveAsync(null);
        Check(!File.Exists(sessionFile) && !File.Exists(temporarySessionFile),
            "Logout clears both the persisted session and any interrupted-write temporary session");

        Directory.CreateDirectory(sessionFile);
        bool saveFailureObserved = false;
        try { await protectedVault.SaveAsync(savedSession); }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { saveFailureObserved = true; }
        Check(saveFailureObserved && !File.Exists(temporarySessionFile),
            "Failed SessionVault writes remove temporary protected session data");
    }
    finally
    {
        if (Directory.Exists(sessionFile)) Directory.Delete(sessionFile, recursive: true);
        if (File.Exists(sessionFile)) File.Delete(sessionFile);
        if (File.Exists(temporarySessionFile)) File.Delete(temporarySessionFile);
        if (Directory.Exists(sessionDirectory)) Directory.Delete(sessionDirectory, recursive: true);
    }
}

var launcherSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Startup.cs"));
var launcherGatewaySource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Gateway.cs"));
var portableReleaseSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "scripts", "Build-PortableRelease.ps1"));
var startupBuildSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "scripts", "Build-Startup.ps1"));
var desktopProjectSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "AstatRadon.Desktop.csproj"));
var handoffSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Networking", "LoginHandoff.cs"));
var shellSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "ViewModels", "ShellViewModel.cs"));
var trustVaultSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Networking", "DeviceTrustVault.cs"));
var accountClientSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Networking", "AccountClient.cs"));
var localStoreSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Persistence", "LocalStore.cs"));
var investigationArchiveSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Persistence", "InvestigationArchiveStore.cs"));
var desktopAppSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "App.xaml.cs"));
var forensicTimelineSource = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Tools", "ForensicTimelineImport.cs"));
var mainWindowSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "MainWindow.cs"));
Check(mainWindowSource.Contains("unavailableSections.Add(\"tasks\");", StringComparison.Ordinal) &&
      mainWindowSource.Contains("task.TryGetProperty(\"id\", out var id)", StringComparison.Ordinal),
      "Report marks malformed task pages unavailable");
Check(mainWindowSource.Contains("ReportTransferPage.TryAcceptReviewPage(transferIds, page)", StringComparison.Ordinal),
        "Report export validates transfer review evidence");
var communityApiClientSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "CommunityApiClient.cs"));
Check(mainWindowSource.Contains("Я подтверждаю отправку IOC выбранному внешнему источнику", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LookupBlackOperationsThreatFoxAsync(operation.Id, ioc)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить сводку как материал", StringComparison.Ordinal) &&
      mainWindowSource.Contains("URLhaus · URL / SHA-256", StringComparison.Ordinal) &&
      mainWindowSource.Contains("VirusTotal · SHA-256", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LookupBlackOperationsVirusTotalAsync(operation.Id, ioc)", StringComparison.Ordinal) &&
      communityApiClientSource.Contains("LookupBlackOperationsVirusTotalAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("independently verified", StringComparison.Ordinal) &&
      communityApiClientSource.Contains("LookupBlackOperationsThreatFoxAsync", StringComparison.Ordinal) &&
      communityApiClientSource.Contains("LookupBlackOperationsUrlhausAsync", StringComparison.Ordinal),
    "BLACK OPS IOC Hunter requires explicit external-query consent and keeps material submission a separate user action");
Check(mainWindowSource.Contains("GetBlackOperationsMessagesAsync(operation.Id, roomNames[selectedRoom], null, roomToken)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SendBlackOperationsMessageAsync(operation.Id, messageInput.Text, roomNames[selectedRoom], materialId: materialId)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("messageRows.Unloaded", StringComparison.Ordinal) &&
      mainWindowSource.Contains("roomLifetime.Cancel()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("roomTimer.Stop()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сообщение участникам этой операции", StringComparison.Ordinal) &&
      AstatRadon.Core.Models.BlackOperationsPermissionCatalog.Entries.Any(entry => entry.Key == "Communicate"),
    "BLACK OPS tactical communications are operation-scoped and use a separately assigned capability");
var frameJpeg = new byte[] { 0xff, 0xd8, 0xff, 0xc0, 0, 11, 8, 0, 240, 1, 64, 1, 1, 0x11, 0, 0xff, 0xd9 };
var pngFixture = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=");
using (var cancelledPng = new CancellationTokenSource())
{
    cancelledPng.Cancel();
    bool cancelled = false;
    try { PngStructureInspector.Inspect(pngFixture, cancelledPng.Token); }
    catch (OperationCanceledException) { cancelled = true; }
    Check(cancelled, "PNG inspection respects cancellation");
    cancelled = false;
    try { ImageMetadataReport.Inspect("image.png", pngFixture, cancelledPng.Token); }
    catch (OperationCanceledException) { cancelled = true; }
    Check(cancelled, "Image metadata inspection respects cancellation");
}
{
    var oversizedCompressed = new byte[PngTextReader.MaximumCompressedBytes + 4];
    oversizedCompressed[0] = 75;
    Check(PngTextReader.Read("zTXt", 0, oversizedCompressed).Warning is not null, "PNG compressed input is bounded");
    var longLanguage = new byte[PngTextReader.MaximumHeaderFieldBytes + 8];
    longLanguage[0] = 75;
    Array.Fill(longLanguage, (byte)65, 4, longLanguage.Length - 4);
    Check(PngTextReader.Read("iTXt", 0, longLanguage).Warning is not null, "PNG international header is bounded");
    var plain = PngTextReader.Read("tEXt", 4, new byte[] { 75, 0, 65, 66 });
    Check(plain.Text == "AB" && plain.Warning is null, "PNG Latin1 text");
    using var compressed = new MemoryStream();
    using (var z = new System.IO.Compression.ZLibStream(compressed, System.IO.Compression.CompressionMode.Compress, true))
        z.Write(new byte[PngTextReader.MaximumTextBytes + 1]);
    var bomb = new byte[] { 75, 0, 0 }.Concat(compressed.ToArray()).ToArray();
    Check(PngTextReader.Read("zTXt", 0, bomb).Warning is not null, "PNG text decompression is bounded");
    Check(PngTextReader.Read("iTXt", 0, new byte[] { 75, 0, 0, 0, 0, 0, 255 }).Warning is not null,
        "PNG rejects invalid UTF8");
}
var pngStructure = PngStructureInspector.Inspect(pngFixture);
Check(pngStructure.Width == 1 && pngStructure.Height == 1 && pngStructure.HasEnd, "PNG structure reads dimensions and end marker");
Check(pngStructure.StructureWarnings.Count == 0, "Valid PNG has no structural warnings");
var pngWithMetadata = pngFixture[..^12].Concat(new byte[] { 0, 0, 0, 1, 116, 69, 88, 116, 65, 0, 0, 0, 0 }).Concat(pngFixture[^12..]).ToArray();
var metadataLocation = PngStructureInspector.Inspect(pngWithMetadata).MetadataLocations.Single();
Check(ImageMetadataReport.Inspect("image.png", pngWithMetadata).TextValues.Length == 1,
      "PNG text reaches the image metadata report");
Check(PngStructureInspector.Inspect(pngWithMetadata).TextValues.Single().CrcValid ==
      PngStructureInspector.Inspect(pngWithMetadata).MetadataLocations.Single().CrcValid,
      "PNG text retains its source CRC status");
var keywordReport = ImageMetadataReport.Inspect("sample.png", pngWithMetadata);
Check(keywordReport.TextKeywords.Single().Keyword == null && !keywordReport.TextKeywords.Single().Valid,
    "PNG JSON flags missing text keyword");
var validKeywordPng = pngFixture[..^12].Concat(new byte[] { 0,0,0,2,116,69,88,116,65,0,0,0,0,0 }).Concat(pngFixture[^12..]).ToArray();
var validKeyword = PngStructureInspector.Inspect(validKeywordPng).TextKeywords.Single();
Check(validKeyword.Valid && validKeyword.Keyword == "A", "PNG reads text keyword without decompressing content");
{
    var privateReport = keywordReport with { TextValues = [new("tEXt", 0, "private-secret", null)],
        ExifFields = new Dictionary<string, string> { ["Author"] = "private-author" }, Summary = "private-summary" };
    var shared = ImageMetadataSummary.FromReport(privateReport).ExportJson();
    Check(!shared.Contains("private-", StringComparison.Ordinal) &&
          ImageMetadataSummary.FromReport(privateReport).TextBlockCount == 1,
          "Shared image summary excludes free text and EXIF");
}
var batchSummaries = new[] { ImageMetadataSummary.FromReport(ImageMetadataReport.Inspect("private.png", pngFixture)) };
var batchJson = ImageMetadataBatch.Export(batchSummaries);
Check(ImageMetadataBatch.Verify(batchJson, batchSummaries) && !batchJson.Contains("private.png") &&
      !ImageMetadataBatch.Verify(batchJson.Replace("astatradon-image-batch-v1", "modified"), batchSummaries),
    "Image batch verifies structural summaries without filenames");
bool oversizedBatchRejected = false;
try { ImageMetadataBatch.Export(Enumerable.Repeat(batchSummaries[0], ImageMetadataBatch.MaximumImages + 1)); }
catch (ArgumentException) { oversizedBatchRejected = true; }
Check(oversizedBatchRejected, "Image batch enforces maximum count");
var orderedBatch = new[] { batchSummaries[0], batchSummaries[0] with { Sha256 = new string('B', 64) } };
var orderedJson = ImageMetadataBatch.Export(orderedBatch);
var inventoryComparison = ImageMetadataBatch.ExportComparison(orderedBatch, orderedBatch.Reverse());
Check(ImageMetadataBatch.VerifyComparison(inventoryComparison, orderedBatch, orderedBatch.Reverse()) &&
      !ImageMetadataBatch.VerifyComparison(inventoryComparison, orderedBatch, orderedBatch) &&
      !ImageMetadataBatch.VerifyComparison(inventoryComparison.Replace("astatradon-image-comparison-v1", "modified"), orderedBatch, orderedBatch.Reverse()),
    "Image inventory comparison verifies both ordered source fingerprints");

var batchChanges = ImageMetadataBatch.Compare(orderedBatch, new[] { orderedBatch[0], orderedBatch[0] });
Check(batchChanges.Count == 2 && batchChanges.Any(c => c.PreviousCount == 1 && c.CurrentCount == 2) &&
      ImageMetadataBatch.Compare(orderedBatch, orderedBatch.Reverse()).Count == 0,
    "Image inventories compare hashes and duplicate counts independently of order");

Check(!ImageMetadataBatch.Verify(orderedJson, orderedBatch.Reverse()) &&
      !ImageMetadataBatch.Verify(orderedJson, orderedBatch.Take(1)),
    "Image batch verification rejects reordered or missing images");

var exportedImage = ImageMetadataReport.Inspect("sample.png", pngFixture).ExportJson();
Check(ImageMetadataReport.VerifyJson(exportedImage, pngFixture), "Image report matches the original image");
Check(!ImageMetadataReport.VerifyJson(exportedImage.Replace("PNG", "JPEG"), pngFixture), "Image report rejects modified fields");
var comparisonJson = ImageMetadataComparison.Compare(pngFixture, pngFixture).ExportJson();
Check(ImageMetadataComparison.VerifyJson(comparisonJson, pngFixture, pngFixture), "Image comparison verifies against source images");
Check(!ImageMetadataComparison.VerifyJson(comparisonJson.Replace("true", "false"), pngFixture, pngFixture), "Image comparison detects modified results");
var sameImage = ImageMetadataComparison.Compare(pngFixture, pngFixture);
Check(sameImage.SameBytes && sameImage.Changes.Length == 0, "Identical images have no metadata changes");
var imageReport = ImageMetadataReport.Inspect("sample.png", pngFixture);
using (var imageJson = JsonDocument.Parse(imageReport.ExportJson()))
{
    Check(imageJson.RootElement.GetProperty("Format").GetString() == "PNG" &&
          imageReport.Sha256 == Convert.ToHexString(SHA256.HashData(pngFixture)) &&
          imageReport.Width == pngStructure.Width, "Image metadata JSON binds dimensions and digest");
}
bool cancelledImageRejected = false;
try { ImageMetadataReport.Inspect("sample.png", pngFixture, new CancellationToken(true)); }
catch (OperationCanceledException) { cancelledImageRejected = true; }
Check(cancelledImageRejected, "Image metadata inspection observes cancellation");

Check(metadataLocation.Type == "tEXt" && metadataLocation.Offset == pngFixture.Length - 12 &&
      metadataLocation.DataLength == 1 && !metadataLocation.CrcValid, "PNG reports metadata offsets and CRC status");
var invalidColorPng = (byte[])pngFixture.Clone();
invalidColorPng[25] = 7;
Check(PngStructureInspector.Inspect(invalidColorPng).StructureWarnings.Count > 0, "PNG flags invalid color type");
var missingDataPng = pngFixture[..33];
Check(PngStructureInspector.Inspect(missingDataPng).StructureWarnings.Count >= 2, "PNG flags missing IDAT and IEND");
var trailingPng = pngFixture.Concat(new byte[] { 1, 2, 3 }).ToArray();
var trailingStructure = PngStructureInspector.Inspect(trailingPng);
Check(trailingStructure.TrailingBytes == 3 && trailingStructure.StructureWarnings.Any(w => w.Contains("IEND")),
    "PNG flags data after IEND");
var indexedHeader = (byte[])pngFixture.Clone();
indexedHeader[24] = 1;
indexedHeader[25] = 3;
var oversizedPalette = new byte[] { 0, 0, 0, 9, 80, 76, 84, 69 }.Concat(new byte[13]).ToArray();
var indexedPng = indexedHeader[..33].Concat(oversizedPalette).Concat(indexedHeader[33..]).ToArray();
Check(PngStructureInspector.Inspect(indexedPng).StructureWarnings.Any(w => w.Contains("превышает")),
    "PNG flags palette exceeding indexed bit depth");
var corruptedPng = (byte[])pngFixture.Clone();
corruptedPng[29] ^= 1;
Check(PngStructureInspector.Inspect(corruptedPng).CrcErrors > pngStructure.CrcErrors, "PNG detects corrupted CRC");
bool truncatedPngRejected = false;
try { PngStructureInspector.Inspect(pngFixture[..15]); } catch (InvalidDataException) { truncatedPngRejected = true; }
Check(truncatedPngRejected, "PNG rejects truncated chunks");
Check(JpegExifInspector.ReadFrameDimensions(frameJpeg) == (320, 240) &&
      JpegExifInspector.InspectJpegExif("frame.jpg", frameJpeg).Contains("320 × 240"),
      "JPEG frame dimensions work without EXIF");
bool truncatedFrameRejected = false;
try { JpegExifInspector.ReadFrameDimensions(frameJpeg[..9]); }
catch (InvalidDataException) { truncatedFrameRejected = true; }
Check(truncatedFrameRejected, "JPEG rejects truncated frame segments");
// JPEG APP1 contains an IFD0 pointer to the EXIF subdirectory.
var exifTiff = new byte[44];
exifTiff[0] = 0x49; exifTiff[1] = 0x49; exifTiff[2] = 42; exifTiff[4] = 8;
exifTiff[8] = 1; exifTiff[10] = 0x69; exifTiff[11] = 0x87;
exifTiff[12] = 4; exifTiff[14] = 1; exifTiff[18] = 26;
exifTiff[26] = 1; exifTiff[28] = 0x02; exifTiff[29] = 0xA0;
exifTiff[30] = 4; exifTiff[32] = 1; exifTiff[36] = 0x80; exifTiff[37] = 0x07;
var exifJpeg = new byte[] { 0xFF, 0xD8, 0xFF, 0xE1, 0, 52, 0x45, 0x78, 0x69, 0x66, 0, 0 }.Concat(exifTiff).ToArray();
var changedImage = ImageMetadataComparison.Compare(exifJpeg, pngFixture);
Check(!changedImage.SameBytes && changedImage.Changes.Any(c => c.Field == "Format"),
    "Image comparison identifies format changes");
var exifTimes = ExifTimestampReader.Read(new Dictionary<string, string>
{
    ["9003"] = "2026:12:01 12:30:45", ["9011"] = "+02:00", ["9291"] = "125",
    ["9004"] = "2026:12:01 12:30:45", ["9012"] = "+99:00",
    ["0132"] = "2026:12:01 12:30:45"
});
Check(exifTimes.Single(t => t.Tag == "9003").InstantUtc == new DateTimeOffset(2026, 12, 1, 10, 30, 45, 125, TimeSpan.Zero),
    "EXIF timestamp applies explicit offset and subseconds");
Check(exifTimes.Single(t => t.Tag == "0132").InstantUtc is null &&
      exifTimes.Single(t => t.Tag == "9004").Warning is not null,
    "EXIF timestamps never assume a timezone and flag invalid offsets");
var timelineReport = new ImageMetadataReport(1, "JPEG", 10, new string('A', 64), null, null, null, [], [], "")
{ ExifTimestamps = exifTimes };
var imageEvents = ImageExifTimeline.Create(timelineReport);
Check(imageEvents.Length == 1 && imageEvents[0].EventTime == exifTimes.Single(t => t.Tag == "9003").InstantUtc &&
      imageEvents[0].Details.Contains(timelineReport.Sha256) &&
      ForensicTimelineImport.Parse(System.Text.Encoding.UTF8.GetBytes(ForensicTimelineImport.Export(imageEvents, DateTimeOffset.UtcNow))).Count == 1,
    "EXIF timeline exports only verified-offset timestamps with image provenance");
var structuredExif = ImageMetadataReport.Inspect("private-name.jpg", exifJpeg);
Check(structuredExif.ExifFields["A002"] == "1920" &&
      structuredExif.ExifFields["GPSPresent"] == "false" &&
      !structuredExif.ExportJson().Contains("private-name.jpg"),
    "JPEG JSON exports selected EXIF tags without the source filename");
var oriented = (byte[])exifJpeg.Clone();
oriented[12 + 10] = 0x12; oriented[12 + 11] = 0x01;
oriented[12 + 12] = 3; oriented[12 + 18] = 6;
Check(JpegExifInspector.InspectJpegExif("orientation.jpg", oriented).Contains("6 (поворот 90° по часовой)"),
    "JPEG EXIF describes orientation without modifying the image");
Check(JpegExifInspector.InspectJpegExif("sample.jpg", exifJpeg).Contains("Ширина изображения: 1920", StringComparison.Ordinal),
    "JPEG EXIF reads image dimensions from the linked EXIF subdirectory");
var badExif = (byte[])exifJpeg.Clone();
badExif[12 + 18] = 40;
badExif[12 + 40] = 1;
bool badExifRejected = false;
try { JpegExifInspector.InspectJpegExif("sample.jpg", badExif); }
catch (InvalidDataException) { badExifRejected = true; }
Check(badExifRejected, "JPEG EXIF rejects truncated linked subdirectories");
var outsideExif = (byte[])exifJpeg.Clone();
outsideExif[12 + 18] = 100;
bool outsideExifRejected = false;
try { JpegExifInspector.InspectJpegExif("sample.jpg", outsideExif); }
catch (InvalidDataException) { outsideExifRejected = true; }
Check(outsideExifRejected, "JPEG EXIF rejects subdirectory offsets outside APP1");
var timezoneTiff = new byte[61];
exifTiff.CopyTo(timezoneTiff, 0);
timezoneTiff[26] = 2;
timezoneTiff[40] = 0x11; timezoneTiff[41] = 0x90; // OffsetTimeOriginal
timezoneTiff[42] = 2; timezoneTiff[44] = 7; timezoneTiff[48] = 54;
System.Text.Encoding.ASCII.GetBytes("+02:00\0").CopyTo(timezoneTiff, 54);
var timezoneJpeg = new byte[] { 0xFF, 0xD8, 0xFF, 0xE1, 0, 69, 0x45, 0x78, 0x69, 0x66, 0, 0 }.Concat(timezoneTiff).ToArray();
Check(JpegExifInspector.InspectJpegExif("timezone.jpg", timezoneJpeg).Contains("Смещение времени съёмки: +02:00", StringComparison.Ordinal),
    "JPEG EXIF preserves the original timestamp offset without assuming UTC");
Check(mainWindowSource.Contains("Запустить серию DNS-снимков", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Запустить серию CT-снимков", StringComparison.Ordinal) &&
      mainWindowSource.Contains("shadowSessionCts?.Cancel()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ShadowObservationSeries.RunAsync", StringComparison.Ordinal),
    "Desktop SHADOW exposes cancellable bounded DNS and CT series");
Check(mainWindowSource.Contains("Снять и сохранить DNS-снимок (ASTAT SHADOW)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Отправить DNS-запрос внешнему источнику?", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BlackOperationsShadowDnsRequest(domain, dnsType, true)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История ASTAT SHADOW", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Снять и сохранить CT-снимок (ASTAT SHADOW)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Отправить запрос к Certificate Transparency?", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BlackOperationsShadowCertificateRequest(domain, true)", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsShadowHistoryAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("RecordBlackOperationsShadowDnsAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("RecordBlackOperationsShadowCertificateAsync", StringComparison.Ordinal),
    "ASTAT SHADOW exposes on-demand scoped DNS and Certificate Transparency snapshots only after explicit disclosure and provides operation history");
Check(mainWindowSource.Contains("case \"Dispatch\": _ = Run(() => BuildDispatchAsync(currentGeneration)); break;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("private bool IsCurrentDispatchRender(int generation) =>", StringComparison.Ordinal) &&
      mainWindowSource.Contains("renderGeneration.IsCurrent(generation) && page == \"Dispatch\";", StringComparison.Ordinal) &&
      mainWindowSource.Contains("private Border BuildDispatchSkeleton()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(loadingText, \"Загрузка новостей\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (!IsCurrentDispatchRender(generation)) return;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetPublicNewsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (authenticated && !n.Read)", StringComparison.Ordinal) &&
      communityApiClientSource.Contains("account.GetPublicAsync<IReadOnlyList<PublicNewsDto>>(\"dispatch/public\", ct)", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("Последние публичные новости доступны без входа.", StringComparison.Ordinal),
    "Desktop guests can read public Dispatch cards while account-specific read receipts stay authenticated");
Check(mainWindowSource.Contains("new Uri(\"https://astatradon.online/download/\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("uri.IdnHost.Equals(\"astatradon.online\", StringComparison.OrdinalIgnoreCase)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("apiUri.IdnHost.Equals(\"api.astatradon.online\", StringComparison.OrdinalIgnoreCase)", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("parsed.IdnHost.EndsWith(\".astatradon.online\", StringComparison.OrdinalIgnoreCase)", StringComparison.Ordinal),
    "Desktop release origins and API settings use the explicit official-host allowlist");
var desktopTextResources = XDocument.Load(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "Localization", "Strings.resx"));
var desktopTextKeys = desktopTextResources.Root?.Elements("data")
    .Select(element => (string?)element.Attribute("name"))
    .Where(name => !string.IsNullOrWhiteSpace(name))
    .ToHashSet(StringComparer.Ordinal) ?? [];
// Validate every literal resource lookup, including navigation switch arms and
// both branches of the navigation-toggle conditional.
var desktopSources = Directory.EnumerateFiles(
    Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop"),
    "*.cs", SearchOption.AllDirectories)
    .Where(path => !path.Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin"))
    .Select(File.ReadAllText).ToArray();
var resourceLookupPattern = new System.Text.RegularExpressions.Regex(
    @"DesktopText\.Get\(\s*(?:""(?<key>[^""]+)""|\w+\s*\?\s*""(?<key>[^""]+)""\s*:\s*""(?<key>[^""]+)"")\s*\)");
var desktopLookupKeys = desktopSources.SelectMany(source => resourceLookupPattern.Matches(source)
    .Cast<System.Text.RegularExpressions.Match>())
    .SelectMany(match => match.Groups["key"].Captures.Cast<System.Text.RegularExpressions.Capture>())
    .Select(capture => capture.Value).ToHashSet(StringComparer.Ordinal);
var navigationGroupKeys = System.Text.RegularExpressions.Regex.Matches(mainWindowSource,
    @"""(?<key>NavigationGroup\.[^""]+)""\s*,\s*\[")
    .Cast<System.Text.RegularExpressions.Match>().Select(match => match.Groups["key"].Value);
desktopLookupKeys.UnionWith(navigationGroupKeys);
var missingDesktopKeys = desktopLookupKeys.Where(key => !desktopTextKeys.Contains(key)).Order().ToArray();
Check(desktopLookupKeys.Count > 100 && missingDesktopKeys.Length == 0,
    "All literal and navigation group desktop resource lookups exist: " + string.Join(", ", missingDesktopKeys));
Check(desktopTextResources.Root!.Elements("data").Count() == desktopTextKeys.Count,
    "Desktop resource names are unique");
var requiredDesktopTextKeys = new[]
{
    "Navigation.Workspace", "Navigation.Arsenal", "Navigation.Investigations", "Navigation.Intelligence Map",
    "Navigation.BLACK OPS",
    "Navigation.Nexus", "Navigation.Forum", "Navigation.Dispatch", "Navigation.Identity", "Navigation.Security", "Navigation.Academy",
    "Navigation.Achievements", "Navigation.Leaderboard", "Navigation.Releases", "Navigation.Roadmap", "Navigation.System Status",
    "Navigation.Plans", "Navigation.Support", "Navigation.GitHub", "Navigation.Settings", "Navigation.Moderation",
    "Navigation.Admin Overview", "Navigation.Users", "Navigation.Roles & Permissions", "Navigation.BLACK OPS Access", "Navigation.Professional Statuses",
    "Navigation.Audit Logs", "Navigation.Platform Admin", "Navigation.Local Storage", "Navigation.API Integrations",
    "Navigation.Release Management", "Navigation.Account Security", "Navigation.Official Contacts", "Navigation.Security Policies", "NavigationGroup.Workspace", "NavigationGroup.Community",
    "NavigationGroup.Development", "NavigationGroup.Account", "NavigationGroup.System", "NavigationGroup.Admin",
    "Shell.Tagline", "Shell.Context", "Shell.Platform", "Shell.ConnectionDescription", "Shell.Session", "Shell.Arsenal",
    "Shell.LocalOperations", "Shell.Account", "Shell.Unauthenticated", "Shell.Owner", "Shell.SignInRequired",
    "Shell.AccountMenu", "Shell.CollapseNavigation", "Shell.ExpandNavigation", "Settings.LanguageTitle",
    "Settings.LanguageDescription", "Settings.LanguageDefault", "Arsenal.ThreatIntelligence"
};
Check(requiredDesktopTextKeys.All(desktopTextKeys.Contains) &&
      desktopTextResources.Root!.Elements("data").All(element => !string.IsNullOrWhiteSpace(element.Element("value")?.Value)) &&
      mainWindowSource.Contains("DesktopText.Get(group.Heading)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("DesktopText.Get(\"Navigation.Identity\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("DesktopText.Get(\"Arsenal.ThreatIntelligence\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("NavigationLabel(page).ToUpperInvariant()", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Переключение языка пока недоступно", StringComparison.Ordinal),
    "Desktop shell navigation, page heading, and language guidance use complete centralized Russian resources");
var responsiveWrapPanelSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "ResponsiveWrapPanel.cs"));
var academyCourses = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "sites", "astatradon", "src", "academy", "courses.json")));
var academyChallenges = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "sites", "astatradon", "src", "academy", "ctf.json")));
Check(academyCourses.RootElement.EnumerateArray().All(course =>
          AcademyDisplayText.CourseTitle(course.GetProperty("title").GetString()!) != course.GetProperty("title").GetString() &&
          (AcademyDisplayText.CourseLevel(course.GetProperty("level").GetString()!).StartsWith("ВВЕДЕНИЕ", StringComparison.Ordinal) ||
           AcademyDisplayText.CourseLevel(course.GetProperty("level").GetString()!).StartsWith("ПЕСОЧНИЦА", StringComparison.Ordinal))) &&
      academyChallenges.RootElement.EnumerateArray().All(challenge =>
          AcademyDisplayText.ChallengeTitle(challenge.GetProperty("title").GetString()!) != challenge.GetProperty("title").GetString() &&
          AcademyDisplayText.Difficulty(challenge.GetProperty("difficulty").GetString()!) != challenge.GetProperty("difficulty").GetString()) &&
      academyChallenges.RootElement.GetArrayLength() == 6 &&
      academyChallenges.RootElement.EnumerateArray().Any(challenge => challenge.GetProperty("id").GetString() == "lab-version-applicability" && challenge.GetProperty("artifact").GetString()!.Contains("LAB-ONLY", StringComparison.Ordinal)) &&
      new[] { "Beginner", "Easy", "Medium", "Hard", "Expert" }.All(level =>
          academyChallenges.RootElement.EnumerateArray().Any(challenge => challenge.GetProperty("difficulty").GetString() == level)) &&
      mainWindowSource.Contains("AcademyDisplayText.CourseTitle", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AcademyDisplayText.ChallengeTitle", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AcademyDisplayText.Difficulty", StringComparison.Ordinal),
    "Desktop Academy course titles, levels, CTF titles, and difficulty are localized while catalog keys remain unchanged");
Check(AcademyDisplayText.CourseTitleFromId("osint-fundamentals") == "Основы OSINT" &&
      AcademyDisplayText.CourseTitleFromId("ethical-hacking") == "Этичный взлом" &&
      AcademyDisplayText.CourseTitleFromId("digital-forensics") == "Цифровая криминалистика" &&
      AcademyDisplayText.CourseTitleFromId("network-security") == "Безопасность сетей" &&
      AcademyDisplayText.CourseTitleFromId("web-security") == "Безопасность веб-приложений" &&
      AcademyDisplayText.CourseTitleFromId("linux-fundamentals") == "Основы Linux" &&
      AcademyDisplayText.CourseTitleFromId("programming") == "Программирование" &&
      AcademyDisplayText.CourseTitleFromId("ctf-challenges") == "Задания CTF" &&
      AcademyDisplayText.CourseTitleFromId("digital-privacy") == "Цифровая приватность" &&
      AcademyDisplayText.CourseTitleFromId("future-course") is null,
    "Shared Academy localization resolves all course IDs and leaves unknown IDs for safe generic fallback");
var initialPasswordHint = mainWindowSource.IndexOf("UpdatePasswordStrength(password.Password);", StringComparison.Ordinal);
var passwordChangedHandler = mainWindowSource.IndexOf("password.PasswordChanged +=", StringComparison.Ordinal);
Check(initialPasswordHint >= 0 && initialPasswordHint < passwordChangedHandler &&
      mainWindowSource.Contains("passwordStrength.Visibility = register ? Visibility.Visible : Visibility.Collapsed", StringComparison.Ordinal),
    "Registration shows its initial local password-strength guidance before password entry");
var shortCredential = CredentialPolicyAssessment.Assess("short");
var fourteenCharacterCredential = CredentialPolicyAssessment.Assess("Az!qy7#Bc@rT3$");
var fifteenCharacterCredential = CredentialPolicyAssessment.Assess("Az!qy7#Bc@rT3$u");
var longCredential = CredentialPolicyAssessment.Assess("correct horse battery");
var combiningCredential = CredentialPolicyAssessment.Assess("e\u0301");
var commonCredential = CredentialPolicyAssessment.Assess("password123");
var repeatedCredential = CredentialPolicyAssessment.Assess("aaaaaa-not-real");
var policyReport = CredentialPolicyReport.Export(CredentialPolicyAssessment.AssessStoragePolicy(true, false, true, true, true, true), DateTimeOffset.UnixEpoch);
Check(CredentialPolicyReport.Verify(policyReport, out var verifiedPolicy) && verifiedPolicy is { RateLimitsAuthentication: false } &&
      !CredentialPolicyReport.Verify(policyReport.Replace("\u0022RateLimitsAuthentication\u0022: false", "\u0022RateLimitsAuthentication\u0022: true"), out _) &&
      !CredentialPolicyReport.Verify(policyReport.Replace("astatradon-credential-policy-review-v1", "unknown"), out _),
    "Credential policy review validates derived fields and schema");
var incompleteCredentialPolicy = CredentialPolicyAssessment.AssessStoragePolicy(false, false, false, false, false, false);
var completeCredentialPolicy = CredentialPolicyAssessment.AssessStoragePolicy(true, true, true, true, true, true);
var policyExport = CredentialPolicyReport.Export(incompleteCredentialPolicy, DateTimeOffset.UnixEpoch);
using (var policyJson = JsonDocument.Parse(policyExport))
    Check(!policyJson.RootElement.GetProperty("MeetsCoreGuidance").GetBoolean() &&
          policyJson.RootElement.GetProperty("UnverifiedControls").GetArrayLength() == 6 &&
          policyJson.RootElement.GetProperty("controls").EnumerateObject().Count() == 6,
        "Credential policy export contains only manual control results");

Check(shortCredential.CharacterCount == 5 && combiningCredential.CharacterCount == 2 && !shortCredential.MeetsLengthGuidance &&
      !fourteenCharacterCredential.MeetsLengthGuidance && fifteenCharacterCredential.MeetsLengthGuidance &&
      longCredential.MeetsLengthGuidance && !longCredential.HasObviousPattern &&
      commonCredential.HasObviousPattern && repeatedCredential.HasObviousPattern &&
      incompleteCredentialPolicy.UnverifiedControls.Count == 6 && !incompleteCredentialPolicy.MeetsCoreGuidance &&
      completeCredentialPolicy.MeetsCoreGuidance && completeCredentialPolicy.UnverifiedControls.Count == 0 &&
      mainWindowSource.Contains("credentialInput.Password = string.Empty", StringComparison.Ordinal) &&
      mainWindowSource.Contains("не оценивает утечки, повторное использование", StringComparison.Ordinal) &&
      mainWindowSource.Contains("а не технический аудит сервиса", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var policyChecks = new[]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("policyChecks)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("https://pages.nist.gov/800-63-4/sp800-63b.html", StringComparison.Ordinal),
    "Credential Security Lab checks local password patterns, provides a non-verified storage-policy checklist, clears input, and discloses limitations");
Check(CredentialPolicyAssessment.ObservedCharacterDiversity(null) == 0 &&
      CredentialPolicyAssessment.ObservedCharacterDiversity("aaaa") == 0 &&
      Math.Abs(CredentialPolicyAssessment.ObservedCharacterDiversity("aabb") - 4) < 0.000001 &&
      Math.Abs(CredentialPolicyAssessment.ObservedCharacterDiversity("😀😀x") - 2.754887502) < 0.000001,
    "Observed character diversity uses Unicode scalar frequencies and handles repeated input");
var mixedSchemes = CredentialHashMetadataAssessment.Analyze("""[{"id":"a","scheme":"bcrypt","saltHex":"0011223344556677","workFactor":12},{"id":"b","scheme":"Argon2id","saltHex":"8899aabbccddeeff","workFactor":1}]""");
Check(mixedSchemes.Findings.Any(f => f.Contains("128 бит", StringComparison.Ordinal)) &&
      !CredentialHashMetadataAssessment.Analyze("""[{"id":"a","scheme":"bcrypt","saltHex":"00112233445566778899aabbccddeeff","workFactor":12}]""").HasFindings,
    "Credential metadata flags short salts and accepts 128-bit salts");
Check(mixedSchemes.Findings.Any(f => f.Contains("разные схемы", StringComparison.Ordinal)), "Mixed credential schemes require migration review");
var bcryptCosts = CredentialHashMetadataAssessment.Analyze("""[{"id":"a","scheme":"bcrypt","saltHex":"0011223344556677","workFactor":3},{"id":"b","scheme":"bcrypt","saltHex":"8899aabbccddeeff","workFactor":32}]""");
Check(bcryptCosts.Findings.Any(f => f.Contains("4–31", StringComparison.Ordinal)), "Bcrypt metadata rejects out-of-range cost");
var saltSetA = """[{"id":"a","scheme":"Argon2id","saltHex":"AABBCCDD","workFactor":1},{"id":"b","scheme":"Argon2id","saltHex":"11223344","workFactor":1}]""";
var saltSetB = """[{"id":"c","scheme":"Argon2id","saltHex":"aabbccdd","workFactor":1}]""";
Check(CredentialHashMetadataAssessment.CountSharedSalts(saltSetA, saltSetB) == 1 &&
      CredentialHashMetadataAssessment.CountSharedSalts("[]", saltSetB) == 0,
    "Credential metadata comparison counts distinct shared salts without disclosing values");
try
{
    CredentialHashMetadataAssessment.CountSharedSalts(saltSetA, """[{"id":"a","hash":"forbidden"}]""");
    throw new InvalidOperationException("Comparison accepted secret fields.");
}
catch (FormatException) { }
var cleanHashMetadata = CredentialHashMetadataAssessment.Analyze("""
    [{"id":"training-a","scheme":"PBKDF2-SHA256","saltHex":"00112233445566778899aabbccddeeff","workFactor":1000},{"id":"training-b","scheme":"PBKDF2-SHA256","saltHex":"8899aabbccddeeff0011223344556677","workFactor":1000}]
    """);
var unsafeHashMetadata = CredentialHashMetadataAssessment.Analyze("""
    [{"id":"training-a","scheme":"PBKDF2-SHA256","saltHex":"0011","workFactor":0},{"id":"training-b","scheme":"PBKDF2-SHA256","saltHex":"0011","workFactor":1},{"id":"training-c","scheme":"plaintext","saltHex":"1122334455667788","workFactor":1}]
    """);
string? secretHashFailure = null;
try { CredentialHashMetadataAssessment.Analyze("""[{"id":"lab","scheme":"PBKDF2-SHA256","saltHex":"0011223344556677","workFactor":1,"hash":"secret-looking-value"}]"""); }
catch (FormatException exception) { secretHashFailure = exception.Message; }
var oversizedHashMetadataRejected = false;
try { CredentialHashMetadataAssessment.Analyze("[]" + new string(' ', 64 * 1024)); }
catch (FormatException) { oversizedHashMetadataRejected = true; }
var duplicateHashMetadataIdRejected = false;
try { CredentialHashMetadataAssessment.Analyze("""[{"id":"same","scheme":"bcrypt","saltHex":"0011223344556677","workFactor":1},{"id":"same","scheme":"bcrypt","saltHex":"8899aabbccddeeff","workFactor":1}]"""); }
catch (FormatException) { duplicateHashMetadataIdRejected = true; }
var credentialMetadataSource = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Tools", "CredentialHashMetadataAssessment.cs"));
var trainingHashSource = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Tools", "CredentialTrainingHashExercise.cs"));
var trainingHashMatch = CredentialTrainingHashExercise.VerifyBuiltInTrainingPhrase("Training-only-Radon-42!");
var trainingHashMismatch = CredentialTrainingHashExercise.VerifyBuiltInTrainingPhrase("different-synthetic-phrase");
Check(cleanHashMetadata.EntryCount == 2 && !cleanHashMetadata.HasFindings &&
      unsafeHashMetadata.EntryCount == 3 && unsafeHashMetadata.Findings.Count >= 3 &&
      unsafeHashMetadata.Findings.All(finding => !finding.Contains("0011", StringComparison.OrdinalIgnoreCase)) &&
      secretHashFailure is not null && !secretHashFailure.Contains("secret-looking-value", StringComparison.Ordinal) &&
      oversizedHashMetadataRejected && duplicateHashMetadataIdRejected &&
      mainWindowSource.Contains("CredentialHashMetadataAssessment.Analyze(trainingHashMetadata.Text)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("trainingHashMetadata.Text = string.Empty", StringComparison.Ordinal) &&
      credentialMetadataSource.Contains("hash-значения запрещены", StringComparison.Ordinal) &&
      credentialMetadataSource.Contains("MaximumInputBytes = 64 * 1024", StringComparison.Ordinal) &&
      credentialMetadataSource.Contains("MaximumEntries = 500", StringComparison.Ordinal) &&
      credentialMetadataSource.Contains("MinimumSaltBytes = 4", StringComparison.Ordinal),
    "Credential hash lab accepts bounded metadata only, flags unsafe salt/work-factor/plaintext patterns, refuses hash fields, and clears input");
Check(trainingHashMatch && !trainingHashMismatch &&
      !CredentialTrainingHashExercise.VerifyBuiltInTrainingPhrase(new string('x', 257)) &&
      trainingHashSource.Contains("FixedTimeEquals", StringComparison.Ordinal) &&
      trainingHashSource.Contains("ZeroMemory(candidateBytes)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CredentialTrainingHashExercise.VerifyBuiltInTrainingPhrase(candidate)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("trainingHashCandidate.SelectedIndex = -1", StringComparison.Ordinal) &&
      mainWindowSource.Contains("(\"Вариант B\", \"Training-only-Radon-42!\")", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Учебная фраза: Training-only-Radon-42!", StringComparison.Ordinal),
    "Credential hash lab verifies a selected fixed synthetic PBKDF2 candidate locally without accepting free-form credentials");
using (var probabilities = System.Text.Json.JsonDocument.Parse("""["0.25",0.9,"NaN","Infinity","1.1","-0.1",null]"""))
{
    var values = probabilities.RootElement.EnumerateArray().ToArray();
    Check(AstatRadon.Core.Tools.ProbabilityValue.TryRead(values[0], out var p) && p == 0.25 &&
          AstatRadon.Core.Tools.ProbabilityValue.TryRead(values[1], out var q) && q == 0.9 &&
          values.Skip(2).All(v => !AstatRadon.Core.Tools.ProbabilityValue.TryRead(v, out _)),
        "EPSS probabilities reject nonfinite and out-of-range values");
}
using (var ctFields = System.Text.Json.JsonDocument.Parse("""[{"id":12345,"issuer_name":"CA"},{"id":"678"},{"id":null},42]"""))
{
    var rows = ctFields.RootElement.EnumerateArray().ToArray();
    Check(AstatRadon.Core.Tools.CertificateTransparencyFields.Read(rows[0], "id") == "12345" &&
          AstatRadon.Core.Tools.CertificateTransparencyFields.Read(rows[0], "issuer_name") == "CA" &&
          AstatRadon.Core.Tools.CertificateTransparencyFields.Read(rows[1], "id") == "678" &&
          AstatRadon.Core.Tools.CertificateTransparencyFields.Read(rows[2], "id") is null &&
          AstatRadon.Core.Tools.CertificateTransparencyFields.Read(rows[3], "id") is null,
        "CT certificate identifiers accept numeric and string provider values");
}
var ctBefore = """{"id":"123","issuer":"Example CA","names":["example.org"],"notAfter":"2027"}""";
var ctAfter = """{"id":"123","issuer":"Updated CA","names":["example.org"],"notAfter":"2027"}""";
using (var verificationExport = System.Text.Json.JsonDocument.Parse(ShadowSnapshotComparison.ExportJson(
    "example.org", "A", "old", "new", DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch,
    new ShadowDifference([], [], false), null, 0, false, true)))
    Check(!verificationExport.RootElement.GetProperty("before").GetProperty("hashVerified").GetBoolean() &&
          verificationExport.RootElement.GetProperty("after").GetProperty("hashVerified").GetBoolean(),
        "SHADOW exports distinguish verified hashes from legacy unverified snapshots");
var leadRecord = """{"id":"1","issuer":"CA","loggedAt":null,"notBefore":null,"notAfter":"2020-01-01T00:00:00Z","names":["example.org"]}""";
var leadHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("[" + leadRecord + "]")));
var shadowLead = ShadowSnapshotComparison.CreateCertificateLead("example.org", 7, DateTimeOffset.UtcNow, leadHash, [leadRecord], DateTimeOffset.UtcNow);
Check(shadowLead.Classification == "lead" && shadowLead.Summary.Contains(leadHash) && shadowLead.Summary.Contains("7"),
    "SHADOW certificate lead retains verified snapshot provenance");
try { _ = ShadowSnapshotComparison.CreateCertificateLead("example.org", 7, DateTimeOffset.UtcNow, new string('0', 64), [leadRecord], DateTimeOffset.UtcNow); throw new Exception("Invalid CT hash accepted"); }
catch (ArgumentException) { }

string DnsHash(string record) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("0\n" + record)));
var dnsLead = ShadowSnapshotComparison.CreateDnsChangeLead("example.org", "A", 1, 2,
    DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddMinutes(1), DnsHash("192.0.2.1"), DnsHash("192.0.2.2"),
    0, 0, ["192.0.2.1"], ["192.0.2.2"]);
Check(dnsLead.Classification == "lead" && dnsLead.Summary.Contains(DnsHash("192.0.2.2")),
    "SHADOW DNS change lead retains verified snapshot provenance");
try { _ = ShadowSnapshotComparison.CreateDnsChangeLead("example.org", "A", 1, 2, DateTimeOffset.UnixEpoch,
    DateTimeOffset.UnixEpoch.AddMinutes(1), DnsHash("192.0.2.1"), DnsHash("192.0.2.1"), 0, 0,
    ["192.0.2.1"], ["192.0.2.1"]); throw new Exception("Unchanged DNS accepted"); }
catch (ArgumentException) { }

var shadowCtBefore = """{"id":"1","issuer":"CA","loggedAt":null,"notBefore":null,"notAfter":null,"names":["example.org"]}""";
var shadowCtAfter = shadowCtBefore.Replace("CA", "Other CA");
string CtHash(string record) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("[" + record + "]")));
var ctLead = ShadowSnapshotComparison.CreateCertificateChangeLead("example.org", 1, 2, DateTimeOffset.UnixEpoch,
    DateTimeOffset.UnixEpoch.AddMinutes(1), CtHash(shadowCtBefore), CtHash(shadowCtAfter), [shadowCtBefore], [shadowCtAfter]);
Check(ctLead.Classification == "lead" && ctLead.Summary.Contains(CtHash(shadowCtAfter)), "SHADOW CT changes retain verified provenance");
try { _ = ShadowSnapshotComparison.CreateCertificateChangeLead("example.org", 1, 2, DateTimeOffset.UnixEpoch,
    DateTimeOffset.UnixEpoch.AddMinutes(1), CtHash(shadowCtBefore), CtHash(shadowCtBefore), [shadowCtBefore], [shadowCtAfter]);
    throw new Exception("Invalid CT hash accepted"); }
catch (ArgumentException) { }

var ctCanonical = """[{"id":"1","issuer":"CA","loggedAt":null,"notBefore":null,"notAfter":null,"names":["example.org"]}]""";
var ctHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(ctCanonical)));
var ctReordered = """{"names":["example.org"],"notAfter":null,"notBefore":null,"loggedAt":null,"issuer":"CA","id":"1"}""";
Check(!ShadowSnapshotComparison.VerifyCertificateHash(null!, ctHash) && !ShadowSnapshotComparison.VerifyCertificateHash([ctReordered], null!) && !ShadowSnapshotComparison.VerifyCertificateHash([new string('x', 16385)], ctHash), "SHADOW rejects missing or oversized CT data");
Check(ShadowSnapshotComparison.VerifyCertificateHash([ctReordered], ctHash) &&
      !ShadowSnapshotComparison.VerifyCertificateHash([ctReordered.Replace("CA", "other")], ctHash) &&
      !ShadowSnapshotComparison.VerifyCertificateHash(["invalid json"], ctHash),
    "SHADOW verifies CT hashes despite jsonb property reordering");
var dnsHashFixture = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("0\n192.0.2.1")));
string DnsFixtureHash(IEnumerable<string> records) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("0\n" + string.Join("\n", records))));
foreach (var invalidRecords in new[] { Enumerable.Repeat("x", 51).ToArray(), new[] { "x\ny" }, new[] { new string('x', 1025) } })
    Check(!ShadowSnapshotComparison.VerifyDnsHash(0, invalidRecords, DnsFixtureHash(invalidRecords)),
        "DNS snapshot verification rejects oversized and ambiguous records with matching hashes");
Check(ShadowSnapshotComparison.VerifyDnsHash(0, ["192.0.2.1"], dnsHashFixture) &&
      !ShadowSnapshotComparison.VerifyDnsHash(3, ["192.0.2.1"], dnsHashFixture) &&
      !ShadowSnapshotComparison.VerifyDnsHash(0, ["192.0.2.2"], dnsHashFixture) &&
      !ShadowSnapshotComparison.VerifyDnsHash(16, [], dnsHashFixture),
    "SHADOW verifies DNS snapshot content against the server hash");
Check(ShadowSnapshotComparison.DescribeDnsStatus(0, 3).Contains("NXDOMAIN") &&
      ShadowSnapshotComparison.DescribeDnsStatus(null, 2).Contains("не сохранён") &&
      ShadowSnapshotComparison.DescribeDnsStatus(0, 0).Contains("NOERROR"),
      "SHADOW distinguishes DNS response status from record differences");
try
{
    ShadowSnapshotComparison.Compare("example.org", "A", "same", [], "example.org", "A", "same", [], 0, 3);
    throw new InvalidOperationException("Inconsistent DNS statuses accepted.");
}
catch (InvalidDataException) { }
try
{
    ShadowSnapshotComparison.Compare("example.org", "A", "a", [], "example.org", "A", "b", [], 16, null);
    throw new InvalidOperationException("Invalid DNS status accepted.");
}
catch (InvalidDataException) { }
Check(!ShadowSnapshotComparison.Compare("example.org", "A", "a", [], "example.org", "A", "b", [], null, 3).HashEqual,
    "SHADOW supports older snapshots without DNS status");
var ctDiff = ShadowSnapshotComparison.Compare("example.org", "CT", "a", [ctBefore], "example.org", "CT", "b", [ctAfter]);
Check(ctDiff.Added.Contains(ctAfter) && ctDiff.Removed.Contains(ctBefore) && !ctDiff.HashEqual,
    "SHADOW CT comparisons retain issuer and name changes even when certificate ID and expiry match");
var shadowExport = ShadowSnapshotComparison.ExportJson("example.org", "A", "old", "new", DateTimeOffset.UnixEpoch,
    DateTimeOffset.UnixEpoch.AddMinutes(1), new ShadowDifference(["new-record"], ["old-record"], false), 0, 3);
using (var exportedShadow = System.Text.Json.JsonDocument.Parse(shadowExport))
    Check(exportedShadow.RootElement.GetProperty("schema").GetString() == "astatradon.shadow.comparison.v1" &&
        exportedShadow.RootElement.GetProperty("before").GetProperty("dnsStatus").GetInt32() == 0 &&
        exportedShadow.RootElement.GetProperty("after").GetProperty("dnsStatus").GetInt32() == 3 &&
        exportedShadow.RootElement.GetProperty("difference").GetProperty("Added")[0].GetString() == "new-record",
        "SHADOW comparison export includes provenance and changes");
bool inconsistentShadowRejected = false;
try { ShadowSnapshotComparison.Compare("example.org", "A", "same", ["old"], "example.org", "A", "same", ["new"]); }
catch (InvalidDataException) { inconsistentShadowRejected = true; }
Check(inconsistentShadowRejected, "SHADOW rejects conflicting records with identical hashes");
var shadowDiff = ShadowSnapshotComparison.Compare("example.org", "A", "1", ["old", "same"], "EXAMPLE.ORG", "a", "2", ["new", "same"]);
var shadowMismatch = false;
try { ShadowSnapshotComparison.Compare("example.org", "A", "1", [], "other.org", "A", "2", []); }
catch (ArgumentException) { shadowMismatch = true; }
Check(shadowDiff.Added.SequenceEqual(["new"]) && shadowDiff.Removed.SequenceEqual(["old"]) &&
      !shadowDiff.HashEqual && shadowMismatch &&
      ShadowSnapshotComparison.Compare("example.org", "A", "ABC", [], "example.org", "A", "abc", []).HashEqual,
    "SHADOW compares stored records and rejects different targets or types");
var matrixA = Guid.NewGuid(); var matrixB = Guid.NewGuid(); var matrixC = Guid.NewGuid(); var matrixD = Guid.NewGuid();
MatrixConnection[] matrixEdges = [
    new(Guid.NewGuid(), matrixA, matrixB, "fact", "accepted"),
    new(Guid.NewGuid(), matrixB, matrixC, "hypothesis", "accepted"),
    new(Guid.NewGuid(), matrixA, matrixC, "fact", "pending"),
    new(Guid.NewGuid(), matrixC, matrixA, "fact", "accepted")
];
Guid[] matrixNodes = [matrixA, matrixB, matrixC, matrixD];
Check(MatrixPathFinder.Find(matrixNodes, matrixEdges, matrixA, matrixC, false)?.Count == 1 &&
      MatrixPathFinder.Find(matrixNodes, matrixEdges, matrixA, matrixC, true) is null &&
      MatrixPathFinder.Find(matrixNodes, matrixEdges, matrixC, matrixB, true)?.Count == 2 &&
      MatrixPathFinder.Find(matrixNodes, matrixEdges, matrixB, matrixD, false) is null &&
      MatrixPathFinder.Find(matrixNodes, matrixEdges, matrixA, matrixA, true)?.Count == 0,
    "Target Matrix finds directed paths, handles cycles and excludes unreviewed facts in strict mode");
var eligibleMatrixNodes = MatrixPathFinder.EligibleNodes([
    new(matrixA, "fact", "accepted"), new(matrixB, "hypothesis", "pending"),
    new(matrixC, "fact", "rejected")], false);
Check(eligibleMatrixNodes.SetEquals([matrixA, matrixB]) &&
      MatrixPathFinder.Find(eligibleMatrixNodes, matrixEdges, matrixA, matrixC, false) is null &&
      MatrixPathFinder.EligibleNodes([new(matrixA, "fact", "accepted", "source"), new(matrixB, "hypothesis", "accepted", "source"), new(matrixC, "fact", "accepted")], true).SetEquals([matrixA]),
    "Target Matrix excludes rejected nodes in all path modes");
var rejectedShortcut = new MatrixConnection(Guid.NewGuid(), matrixA, matrixC, "hypothesis", "rejected");
MatrixExportNode[] exportNodes = [new(matrixA, "A", "domain", "fact", "accepted", "source A"), new(matrixB, "B", "domain", "fact", "accepted", "source B")];
MatrixExportEdge[] exportEdges = [new(matrixEdges[0].Id, matrixA, matrixB, "related", "fact", "accepted", 4, "Source describes the relation", "Independent review completed")];
using (var exportedMatrix = JsonDocument.Parse(MatrixPathExport.Create(matrixD, exportNodes, exportEdges, true, DateTimeOffset.UtcNow)))
{
    Check(exportedMatrix.RootElement.GetProperty("pathSha256").GetString()?.Length == 64 &&
          exportedMatrix.RootElement.GetProperty("nodes").GetArrayLength() == 2,
        "Target Matrix exports attributed path data with SHA-256");
}
var matrixExport = MatrixPathExport.Create(matrixD, exportNodes, exportEdges, true, DateTimeOffset.UtcNow);
Check(MatrixPathExport.Verify(matrixExport, matrixD, exportNodes, exportEdges, true) &&
      !MatrixPathExport.Verify(matrixExport.Replace("Independent review completed", "Changed review"), matrixD, exportNodes, exportEdges, true) &&
      !MatrixPathExport.Verify(matrixExport.Replace("source A", "changed source"), matrixD, exportNodes, exportEdges, true) &&
      !MatrixPathExport.Verify(matrixExport, matrixA, exportNodes, exportEdges, true) &&
      !MatrixPathExport.Verify(matrixExport, matrixD, exportNodes, exportEdges, false),
    "Target Matrix verifies saved paths against original operation and source data");
bool invalidMatrixExportRejected = false;
try { MatrixPathExport.Create(matrixD, exportNodes, [exportEdges[0] with { To = matrixC }], true, DateTimeOffset.UtcNow); }
catch (ArgumentException) { invalidMatrixExportRejected = true; }
Check(invalidMatrixExportRejected, "Target Matrix export rejects disconnected paths");
bool unsourcedExportRejected = false;
try { MatrixPathExport.Create(matrixD, [exportNodes[0] with { SourceReference = " " }, exportNodes[1]], exportEdges, true, DateTimeOffset.UtcNow); }
catch (ArgumentException) { unsourcedExportRejected = true; }
Check(unsourcedExportRejected, "Strict matrix export rejects unsourced legacy facts");

Check(MatrixPathFinder.Find(matrixNodes, matrixEdges.Append(rejectedShortcut).ToArray(), matrixA, matrixC, false)?.All(e => e.Id != rejectedShortcut.Id) == true &&
      MatrixPathFinder.Find(matrixNodes, [rejectedShortcut], matrixA, matrixC, false) is null,
    "Target Matrix excludes rejected links even when hypotheses are included");
var arrowForward = CaptureConnectionGraph.DirectedArrow(new("a", 0, 0), new("b", 220, 0));
var arrowReverse = CaptureConnectionGraph.DirectedArrow(new("b", 220, 0), new("a", 0, 0));
Check(arrowForward is not null && arrowReverse is not null && arrowForward.X2 < 220 &&
      arrowReverse.X2 > 200 && arrowForward.Wing1Y != arrowForward.Wing2Y &&
      CaptureConnectionGraph.DirectedArrow(new("a", 0, 0), new("a", 0, 0)) is null,
    "Capture graph arrows indicate direction and avoid degenerate edges");
{
    var vaultOperation = Guid.NewGuid();
    var vaultId = Guid.NewGuid();
    var payload = Encoding.UTF8.GetBytes("synthetic evidence");
    var digest = Convert.ToHexString(SHA256.HashData(payload));
    using var valid = JsonDocument.Parse(JsonSerializer.Serialize(new { operationId = vaultOperation, materialId = vaultId, bytes = payload.Length, sha256 = digest, contentBase64 = Convert.ToBase64String(payload) }));
    Check(VaultDownload.Decode(valid.RootElement, vaultOperation, vaultId, digest).SequenceEqual(payload), "Vault download verifies selected material and digest");
    bool rejected = false;
    try { VaultDownload.Decode(valid.RootElement, Guid.NewGuid(), vaultId, digest); } catch (InvalidDataException) { rejected = true; }
    Check(rejected, "Vault download rejects another operation");
    rejected = false;
    try { VaultDownload.Decode(valid.RootElement, vaultOperation, Guid.NewGuid(), digest); } catch (InvalidDataException) { rejected = true; }
    Check(rejected, "Vault download rejects another material");
    rejected = false;
    try { VaultDownload.Decode(valid.RootElement, vaultOperation, vaultId, new string('0', 64)); } catch (InvalidDataException) { rejected = true; }
    Check(rejected, "Vault download rejects a digest differing from the material listing");
}
var connectionCsv = CaptureConnectionGraph.ExportConnectionsCsv([new("TCP", "=formula", "a,b", 2)]);
Check(connectionCsv.Contains("\"'=formula\",\"a,b\",2\n"), "Connection CSV escapes fields and spreadsheet formulas");

var paddedCsv = CaptureConnectionGraph.ExportConnectionsCsv([new("TCP", "  =1+1", "\uFEFF@SUM", 1)]);
Check(paddedCsv.Contains("'  =1+1", StringComparison.Ordinal) &&
      paddedCsv.Contains("'\uFEFF@SUM", StringComparison.Ordinal),
      "Connection CSV neutralizes formulas after whitespace and byte order marks");

var captureGraph = CaptureConnectionGraph.Build([
    new("TCP", "a:1", "b:2", 4), new("UDP", "b:2", "a:1", 2), new("TCP", "ignored", "x", 0)
]);
Check(captureGraph.Nodes.Count == 2 && captureGraph.Edges.Count == 2 &&
      captureGraph.Nodes[captureGraph.Edges[0].SourceIndex].Endpoint == "a:1" &&
      captureGraph.Nodes[captureGraph.Edges[1].SourceIndex].Endpoint == "b:2" &&
      CaptureConnectionGraph.Build([]).Nodes.Count == 0 &&
      CaptureConnectionGraph.Build(Enumerable.Range(1, 50).Select(i => new PcapConnectionSummary("TCP", $"a{i}", $"b{i}", i)).ToArray()).Edges.Count == 20,
    "Capture graph preserves directed endpoints, excludes empty counts and bounds the view");
Check(CaptureConnectionGraph.Filter(captureGraph, 0, "tcp").Count == 1 &&
      CaptureConnectionGraph.Filter(captureGraph, null, "UDP").Count == 1 &&
      CaptureConnectionGraph.Filter(captureGraph, null, "ICMPv4").Count == 0 &&
      CaptureConnectionGraph.Filter(captureGraph, null, null).Count == 2,
    "Capture graph combines endpoint and protocol filters without altering direction");
var invalidGraphNodeRejected = false;
try { CaptureConnectionGraph.Filter(captureGraph, 99, null); }
catch (ArgumentOutOfRangeException) { invalidGraphNodeRejected = true; }
Check(invalidGraphNodeRejected, "Capture graph rejects invalid node filters");
var webSimulatorScenarios = Enum.GetValues<WebAttackSimulatorScenario>();
var webSimulatorMatrixValid = webSimulatorScenarios.Length == 5 && webSimulatorScenarios.All(scenario =>
{
    var probes = WebAttackSimulator.GetProbes(scenario);
    if (probes.Count != 2) return false;
    var protectedOutcome = WebAttackSimulator.Run(scenario, true, probes[1].Key);
    var vulnerableOutcome = WebAttackSimulator.Run(scenario, false, probes[1].Key);
    return !string.IsNullOrWhiteSpace(protectedOutcome.SimulatedEffect) &&
           !string.IsNullOrWhiteSpace(protectedOutcome.DefensiveControl) &&
           !string.Equals(protectedOutcome.SimulatedEffect, vulnerableOutcome.SimulatedEffect, StringComparison.Ordinal);
});
var webSimulatorInvalidProbeRejected = false;
try { WebAttackSimulator.Run(WebAttackSimulatorScenario.SqlInjection, false, "arbitrary-input"); }
catch (ArgumentException) { webSimulatorInvalidProbeRejected = true; }
var webSimulatorSource = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Tools", "WebAttackSimulator.cs"));
Check(webSimulatorMatrixValid && webSimulatorInvalidProbeRejected &&
      webSimulatorSource.Contains("no SQL, HTML", StringComparison.Ordinal) &&
      webSimulatorSource.Contains("network request", StringComparison.Ordinal) &&
      mainWindowSource.Contains("WebAttackSimulator.Run(scenario, protectedMode, probeKey)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Никакое реальное действие не выполнялось.", StringComparison.Ordinal),
    "Web Attack Simulator provides five bounded in-memory vulnerability models with protected/vulnerable outcomes and no real execution");
Check(webSimulatorScenarios.All(scenario =>
{
    var probes = WebAttackSimulator.GetProbes(scenario);
    return probes.All(probe => new[] { false, true }.All(protectedMode =>
    {
        bool expected = !protectedMode && probe.Key == probes[1].Key;
        return WebLabExercise.Assess(scenario, protectedMode, probe.Key, expected).Correct &&
               !WebLabExercise.Assess(scenario, protectedMode, probe.Key, !expected).Correct;
    }));
}), "Web lab checks learner predictions for every scenario, probe and protection mode");
var localWebSession = new WebLabSession();
var firstWebProbe = WebAttackSimulator.GetProbes(WebAttackSimulatorScenario.SqlInjection)[1].Key;
localWebSession.Answer(WebAttackSimulatorScenario.SqlInjection, false, firstWebProbe, false);
localWebSession.Answer(WebAttackSimulatorScenario.SqlInjection, false, firstWebProbe, true);
Check(localWebSession.Completed == 1 && localWebSession.Correct == 1 && localWebSession.Total == 20,
    "Web lab tracks latest answers without double counting");
localWebSession.Answer(WebAttackSimulatorScenario.SqlInjection, true, firstWebProbe, false);
Check(localWebSession.Completed == 2 && localWebSession.Correct == 2, "Web lab distinguishes protection modes");
Check(localWebSession.CompletedFor(WebAttackSimulatorScenario.SqlInjection) == 2, "Web lab scenario progress");
Check(localWebSession.NextUnanswered() is { } nextWeb && nextWeb.Scenario == WebAttackSimulatorScenario.SqlInjection && nextWeb.Probe == WebAttackSimulator.GetProbes(WebAttackSimulatorScenario.SqlInjection)[0].Key && nextWeb.Protected, "Web lab finds next unanswered combination");
foreach (var scenario in Enum.GetValues<WebAttackSimulatorScenario>())
    foreach (var probe in WebAttackSimulator.GetProbes(scenario))
        foreach (var mode in new[] { true, false })
        {
            if (localWebSession.NextUnanswered() is { } next && next.Scenario == scenario && next.Probe == probe.Key && next.Protected == mode)
                localWebSession.Answer(scenario, mode, probe.Key, !mode && probe.Key == WebAttackSimulator.GetProbes(scenario)[1].Key);
        }
Check(localWebSession.Completed == localWebSession.Total && localWebSession.NextUnanswered() is null, "Web lab navigation completes all combinations");
Check(Enum.GetValues<WebAttackSimulatorScenario>().All(scenario => localWebSession.CompletedFor(scenario) == 4), "Web lab reports complete scenario progress");
var savedWebProgress = localWebSession.ExportProgress();
var restoredWebProgress = new WebLabSession();
restoredWebProgress.ImportProgress(savedWebProgress);
Check(restoredWebProgress.Completed == localWebSession.Completed && restoredWebProgress.Correct == localWebSession.Correct, "Web lab progress round trips");
bool rejectedWebProgress = false;
try { restoredWebProgress.ImportProgress("{\"Version\":1,\"Entries\":[{\"Scenario\":999,\"Protected\":true,\"Probe\":\"bad\",\"Correct\":true}]}"); }
catch (ArgumentException) { rejectedWebProgress = true; }
Check(rejectedWebProgress && restoredWebProgress.Completed == localWebSession.Completed, "Web lab rejects invalid progress without changing state");
foreach (var malformedProgress in new[]
{
    """{"Version":1,"Entries":[{"Scenario":0,"Protected":true,"Probe":"literal"}]}""",
    """{"Version":1,"Entries":[],"Extra":true}""",
    """{"Version":1,"Version":1,"Entries":[]}"""
})
{
    bool rejected = false;
    try { restoredWebProgress.ImportProgress(malformedProgress); }
    catch (System.Text.Json.JsonException) { rejected = true; }
    Check(rejected && restoredWebProgress.Completed == localWebSession.Completed, "Web lab rejects ambiguous or incomplete progress");
}
var retryWebSession = new WebLabSession();
var retryProbe = WebAttackSimulator.GetProbes(WebAttackSimulatorScenario.SqlInjection)[0].Key;
retryWebSession.Answer(WebAttackSimulatorScenario.SqlInjection, true, retryProbe, true);
Check(retryWebSession.CorrectFor(WebAttackSimulatorScenario.SqlInjection) == 0 &&
      retryWebSession.NextUnanswered() is { } pendingWeb && (pendingWeb.Probe != retryProbe || !pendingWeb.Protected),
      "Web lab prioritizes unseen exercises before retries");
foreach (var scenario in Enum.GetValues<WebAttackSimulatorScenario>())
    foreach (var probe in WebAttackSimulator.GetProbes(scenario))
        foreach (var mode in new[] { true, false })
            if (!(scenario == WebAttackSimulatorScenario.SqlInjection && mode && probe.Key == retryProbe))
                retryWebSession.Answer(scenario, mode, probe.Key, !mode && probe.Key == WebAttackSimulator.GetProbes(scenario)[1].Key);
Check(retryWebSession.NextUnanswered() is { } retryWeb && retryWeb.Probe == retryProbe && retryWeb.Protected,
      "Web lab revisits incorrect answers after first pass");
retryWebSession.Answer(WebAttackSimulatorScenario.SqlInjection, true, retryProbe, false);
Check(retryWebSession.NextUnanswered() is null && retryWebSession.Correct == retryWebSession.Total,
      "Web lab completes after correcting mistakes");
localWebSession.Reset();
Check(localWebSession.Completed == 0 && localWebSession.Correct == 0, "Web lab resets session progress");
var redTeamTabletopSteps = RedTeamTabletopSimulator.GetScenario();
var redTeamTabletop = RedTeamTabletopSimulator.Assess([
    RedTeamTabletopFinding.Observed,
    RedTeamTabletopFinding.NotObserved,
    RedTeamTabletopFinding.NotReviewed
]);
var redTeamTabletopSource = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Tools", "RedTeamTabletopSimulator.cs"));
Check(redTeamTabletopSteps.Count == 3 &&
      redTeamTabletopSteps.Select(x => x.TechniqueId).SequenceEqual(["T1566", "T1078", "T1059"]) &&
      redTeamTabletop.Observed == 1 && redTeamTabletop.NotObserved == 1 && redTeamTabletop.NotReviewed == 1 &&
      redTeamTabletopSource.Contains("Синтетическое событие", StringComparison.Ordinal) &&
      redTeamTabletopSource.Contains("команда, скрипт и исполняемые данные отсутствуют", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RedTeamTabletopSimulator.Assess(hydraDefinition.Steps, findings)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить tabletop-результат в операцию", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CreateBlackOperationsTaskAsync(operation.Id", StringComparison.Ordinal) &&
      mainWindowSource.Contains("реальная телеметрия не проверялась", StringComparison.Ordinal),
    "Red Team Simulator remains a bounded local tabletop with synthetic ATT&CK events and explicit manual-evidence limits");
var compareHydraDefinition = new HydraScenarioDefinition("Comparison", RedTeamTabletopSimulator.GetScenario());
var compareHydraBefore = HydraAssessmentPackage.Create(compareHydraDefinition,
    Enumerable.Repeat(RedTeamTabletopFinding.NotReviewed, compareHydraDefinition.Steps.Count).ToArray());
var compareHydraAfter = HydraAssessmentPackage.Create(compareHydraDefinition,
    Enumerable.Repeat(RedTeamTabletopFinding.Observed, compareHydraDefinition.Steps.Count).ToArray());
Check(HydraAssessmentPackage.Compare(compareHydraBefore, compareHydraAfter).Count == compareHydraDefinition.Steps.Count &&
    HydraAssessmentPackage.Compare(compareHydraBefore, compareHydraBefore).Count == 0,
    "HYDRA package comparison reports only changed findings.");
using (var packageBytes = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(compareHydraBefore + " ")))
{
    var originalPackage = await HydraAssessmentPackage.ReadVerifiedJsonAsync(packageBytes);
    Check(originalPackage == compareHydraBefore + " " &&
        HydraAssessmentPackage.ExportComparison(originalPackage, compareHydraAfter) !=
        HydraAssessmentPackage.ExportComparison(compareHydraBefore, compareHydraAfter),
        "HYDRA comparison preserves original package bytes in fingerprints.");
}
var packageComparison = HydraAssessmentPackage.ExportComparison(compareHydraBefore, compareHydraAfter);
Check(HydraAssessmentPackage.VerifyComparison(packageComparison, compareHydraBefore, compareHydraAfter) &&
    !HydraAssessmentPackage.VerifyComparison(packageComparison + "!", compareHydraBefore, compareHydraAfter) &&
    !HydraAssessmentPackage.VerifyComparison(packageComparison, compareHydraAfter, compareHydraBefore),
    "HYDRA package comparison verifies content and source order.");
try
{
    var otherPackage = HydraAssessmentPackage.Create(compareHydraDefinition with { Name = "Other" },
        Enumerable.Repeat(RedTeamTabletopFinding.Observed, compareHydraDefinition.Steps.Count).ToArray());
    HydraAssessmentPackage.Compare(compareHydraBefore, otherPackage);
    throw new InvalidOperationException("Different HYDRA scenarios accepted.");
}
catch (ArgumentException) {}

var hydraScenario = HydraScenarioPlanner.Assess([
    RedTeamTabletopFinding.Observed,
    RedTeamTabletopFinding.NotObserved,
    RedTeamTabletopFinding.NotReviewed
]);
Check(hydraScenario.Nodes.Count == 3 && hydraScenario.Edges.Count == 2 &&
      hydraScenario.Edges[0].FromTechniqueId == "T1566" && hydraScenario.Edges[1].ToTechniqueId == "T1059" &&
      hydraScenario.Priorities.Select(node => node.TechniqueId).SequenceEqual(["T1078", "T1059"]) &&
      hydraScenario.Priorities[0].PriorityRank < hydraScenario.Priorities[1].PriorityRank &&
      mainWindowSource.Contains("HydraScenarioPlanner.Assess(hydraDefinition, findings)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Применить сценарий", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Загрузить JSON", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить JSON", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Все связи синтетические", StringComparison.Ordinal),
    "ASTAT HYDRA builds a deterministic synthetic ATT&CK graph and prioritizes manually unconfirmed defensive coverage without real-target claims");
var customHydraJson = """
{"name":"Synthetic cloud review","steps":[
  {"techniqueId":"T1566","techniqueName":"Phishing","syntheticEvent":"Synthetic email alert; no message content.","reviewPrompt":"Can the triage process preserve the alert safely?"},
  {"techniqueId":"T1078","techniqueName":"Valid Accounts","syntheticEvent":"Synthetic sign-in event; no credentials.","reviewPrompt":"Can the team verify MFA and session response?"},
  {"techniqueId":"T1059","techniqueName":"Command and Scripting Interpreter","syntheticEvent":"Synthetic telemetry event; no command or script.","reviewPrompt":"Can the event be escalated without executing anything?"},
  {"techniqueId":"T1041","techniqueName":"Exfiltration Over C2 Channel","syntheticEvent":"Synthetic data-transfer alert; no real data or destination.","reviewPrompt":"Can analysts preserve the alert and validate its source?"}
]}
""";
var hydraJsonQuote = ((char)34).ToString();
var nameField = hydraJsonQuote + "name" + hydraJsonQuote + ":";
foreach (var invalidHydra in new[] { customHydraJson.Replace(nameField, hydraJsonQuote + "Name" + hydraJsonQuote + ":null," + nameField), customHydraJson.Replace(nameField, hydraJsonQuote + "unexpected" + hydraJsonQuote + ":true," + nameField) })
{
    try { HydraScenarioDefinition.ParseJson(invalidHydra); throw new InvalidOperationException("Invalid HYDRA JSON accepted."); }
    catch (ArgumentException) { }
}
foreach (var (bytes, expected) in new (byte[], string)[] {
    (new byte[] { 0xff }, "UTF-8"),
    (new byte[HydraScenarioFile.MaximumBytes + 1], "HYDRA") })
{
    using var stream = new MemoryStream(bytes);
    try { _ = HydraScenarioFile.ReadAsync(stream).GetAwaiter().GetResult(); throw new InvalidOperationException("Invalid HYDRA file accepted."); }
    catch (ArgumentException ex) { Check(ex.Message.Contains(expected), "HYDRA import reports the correct validation error"); }
}
try { _ = HydraScenarioDefinition.ParseJson(customHydraJson.Replace("Phishing", "Phishing\u202E")); throw new Exception("Hidden HYDRA formatting accepted."); }
catch (ArgumentException) { }
try { _ = HydraScenarioDefinition.ParseJson(customHydraJson + new string('я', 9000)); throw new Exception("Oversized UTF-8 HYDRA JSON accepted."); }
catch (ArgumentException) { }
var customHydraDefinition = HydraScenarioDefinition.ParseJson(customHydraJson);
bool controlHydraRejected = false;
try { _ = HydraScenarioDefinition.Validate(customHydraDefinition with { Name = "Scenario\nInjected" }); }
catch (ArgumentException) { controlHydraRejected = true; }
Check(controlHydraRejected, "HYDRA rejects control characters in scenario names");
using (var canceledHydra = new MemoryStream([1, 2, 3]))
{
    using var hydraCancellation = new CancellationTokenSource();
    hydraCancellation.Cancel();
    try { HydraScenarioFile.ReadAsync(canceledHydra, hydraCancellation.Token).GetAwaiter().GetResult(); throw new InvalidOperationException("Canceled HYDRA import accepted."); }
    catch (OperationCanceledException) { }
    Check(canceledHydra.Position == 0, "HYDRA cancellation prevents initial stream read");
}
using (var hydraUtf8 = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(customHydraJson)))
    Check(HydraScenarioFile.ReadAsync(hydraUtf8).GetAwaiter().GetResult() == customHydraJson, "HYDRA imports validated UTF-8 scenario files");
foreach (var bytes in new[] { new byte[] { 0xff, 0xfe, 0xff }, new byte[HydraScenarioFile.MaximumBytes + 1] })
{
    using var invalidHydraFile = new MemoryStream(bytes);
    try { _ = HydraScenarioFile.ReadAsync(invalidHydraFile).GetAwaiter().GetResult(); throw new InvalidOperationException("HYDRA accepted an invalid file."); }
    catch (ArgumentException) { }
}
var customHydraResult = HydraScenarioPlanner.Assess(customHydraDefinition, [
    RedTeamTabletopFinding.Observed,
    RedTeamTabletopFinding.NotObserved,
    RedTeamTabletopFinding.NotReviewed,
    RedTeamTabletopFinding.OutOfScope
]);
var responseOption = new ResponseOption("Owned workstation", "Approved incident scope", "Operator isolation", "User offline", "Reconnect after review", "Duty officer", true, false);
Check(mainWindowSource.Contains("restoreChoice == ContentDialogResult.Secondary", StringComparison.Ordinal) &&
    mainWindowSource.Contains("opened.FileName, Convert.ToBase64String(content), opened.Sha256", StringComparison.Ordinal),
    "Black Vault restore uploads verified content only after explicit confirmation");
var linkedResponse = responseOption with { EvidenceReference = "Vault item 42" };
var firewallScript = NemesisFirewallScript.Create("192.0.2.10", Guid.Parse("11111111-1111-1111-1111-111111111111"));
Check(firewallScript.Contains("-RemoteAddress $address") && firewallScript.Contains("-Rollback") == false &&
      firewallScript.Contains("$Rollback") && firewallScript.Contains("ShouldProcess") &&
      firewallScript.Contains("Remove-NetFirewallRule"), "NEMESIS prepares reversible, reviewable firewall rules");
Check(firewallScript.Contains("/128") && firewallScript.Contains("/32") && firewallScript.Contains("TryParse($remote"), "NEMESIS accepts host-prefix firewall representations");
Check(firewallScript.Contains("Get-NetFirewallAddressFilter") && firewallScript.Contains("Rule settings changed"), "NEMESIS rollback checks rule direction, action and destination");
foreach (var invalidIp in new[] { "0.0.0.0", "::", "127.1", "192.0.2.1;exit", "192.0.2.0/24", "192.0.2.1:80", "fe80::1%4" })
{
    bool rejected = false;
    try { _ = NemesisFirewallScript.Create(invalidIp, Guid.NewGuid()); }
    catch (ArgumentException) { rejected = true; }
    Check(rejected, "NEMESIS rejects unsafe firewall address " + invalidIp);
}
var linkedRoundTrip = IncidentResponsePlan.Import(IncidentResponsePlan.Export(new(1, "Fixture incident", [linkedResponse])));
Check(linkedRoundTrip.Options[0].EvidenceReference == "Vault item 42" &&
      IncidentResponsePlan.Summarize("Fixture incident", [linkedResponse]).Contains("Vault item 42", StringComparison.Ordinal),
      "NEMESIS preserves manually supplied evidence references");
var invalidEvidenceRejected = false;
try { _ = IncidentResponsePlan.Summarize("Fixture incident", [responseOption with { EvidenceReference = new string('x', 301) }]); }
catch (ArgumentException) { invalidEvidenceRejected = true; }
Check(invalidEvidenceRejected, "NEMESIS bounds evidence references");
foreach (var invalid in new[] {
    new IncidentResponseDocument(1, "Injected\nheading", [linkedResponse]),
    new IncidentResponseDocument(1, "Fixture incident", [linkedResponse with { Action = "Action\r\nheading" }]),
    new IncidentResponseDocument(1, "Fixture incident", [linkedResponse with { EvidenceReference = "Source\tvalue" }])
})
{
    bool rejected = false;
    try { _ = IncidentResponsePlan.Export(invalid); }
    catch (ArgumentException) { rejected = true; }
    Check(rejected, "NEMESIS rejects control characters in exported fields");
}
var responseDocument = new IncidentResponseDocument(1, "Fixture incident", [responseOption]);
bool duplicatePlanRejected = false;
try { _ = IncidentResponsePlan.Import("""{"schemaVersion":1,"SchemaVersion":1,"incident":"test","options":[]}"""); }
catch (ArgumentException) { duplicatePlanRejected = true; }
Check(duplicatePlanRejected, "NEMESIS rejects duplicate JSON properties regardless of case");
var datedPlan = new IncidentResponseDocument(1, "Fixture incident",
    [linkedResponse with { RecoveryVerified = true }],
    new ResponseDecision(0, "Manual choice", DateTimeOffset.Parse("2026-12-28T12:00:00Z")),
    new ResponseReview(DateTimeOffset.Parse("2026-12-28T12:30:00Z"), "confirmed", "Reviewed evidence"));
var datedJson = IncidentResponsePlan.Export(datedPlan);
Check(IncidentResponsePlan.Import(datedJson).Review is not null, "NEMESIS accepts zoned review timestamps");
foreach (var field in new[] { "reviewAtUtc", "reviewedAtUtc" })
{
    var node = System.Text.Json.Nodes.JsonNode.Parse(datedJson)!;
    var section = field == "reviewAtUtc" ? "decision" : "review";
    node[section]![field] = "2026-12-28T12:00:00";
    bool rejected = false;
    try { _ = IncidentResponsePlan.Import(node.ToJsonString()); }
    catch (ArgumentException) { rejected = true; }
    Check(rejected, "NEMESIS rejects unzoned imported " + field);
}
var reviewChanges = IncidentResponseComparison.Compare(datedPlan, datedPlan with
{
    Review = datedPlan.Review! with { ReviewedAtUtc = datedPlan.Review!.ReviewedAtUtc.AddMinutes(1),
        Outcome = "reconsider", Notes = "Additional evidence" }
});
Check(reviewChanges.Any(c => c.Field == "Время повторной проверки") &&
      reviewChanges.Any(c => c.Field == "Результат повторной проверки") &&
      reviewChanges.Any(c => c.Field == "Пояснение повторной проверки"),
    "NEMESIS comparison separates review changes");
var responseChanges = IncidentResponseComparison.Compare(responseDocument,
    responseDocument with { Options = [responseOption with { Urgency = 3 }] });
Check(responseChanges.Count == 1 && responseChanges[0].After == "3", "NEMESIS compares changed option fields");
Check(IncidentResponseComparison.Compare(responseDocument, responseDocument).Count == 0, "NEMESIS identifies identical plans");
using (var oversizedComparison = new MemoryStream(new byte[1_000_001]))
    Check(!await IncidentResponseComparison.VerifyExportAsync(oversizedComparison, responseDocument, responseDocument),
        "Response comparison rejects oversized streams");
using (var malformedComparison = new MemoryStream(new byte[] { 0xff }))
    Check(!await IncidentResponseComparison.VerifyExportAsync(malformedComparison, responseDocument, responseDocument),
        "Response comparison rejects invalid UTF-8");
var comparisonReport = IncidentResponseComparison.Export(responseDocument, responseDocument with { Options = [responseOption with { Urgency = 3 }] });
var changedResponse = responseDocument with { Options = [responseOption with { Urgency = 3 }] };
Check(IncidentResponseComparison.VerifyExport(comparisonReport, responseDocument, changedResponse) &&
      !IncidentResponseComparison.VerifyExport(comparisonReport, changedResponse, responseDocument) &&
      !IncidentResponseComparison.VerifyExport(comparisonReport + "edited", responseDocument, changedResponse),
    "NEMESIS comparison verifies both source plans and rejects altered exports");
Check(comparisonReport.Contains("SHA-256") && comparisonReport.Contains("Срочность") && comparisonReport.Contains("→"),
    "NEMESIS comparison export includes source hashes and changes");
var resetResponse = IncidentResponsePlan.ResetImportedConfirmations(responseDocument);
Check(resetResponse.Options.All(o => !o.Authorized && !o.RecoveryVerified) &&
      resetResponse.Decision is null && resetResponse.Review is null &&
      resetResponse.Options.Select(o => o.Asset).SequenceEqual(responseDocument.Options.Select(o => o.Asset)),
    "NEMESIS import clears approvals and retains option data");
var responsePackage = IncidentResponsePackage.Create(responseDocument, DateTimeOffset.UnixEpoch);
var prioritizedHandoff = IncidentResponseHandoff.Create(responseDocument, DateTimeOffset.UnixEpoch);
Check(prioritizedHandoff.Contains("Порядок рассмотрения") && prioritizedHandoff.Contains("Недостающие проверки") &&
      prioritizedHandoff.Contains($"срочность {responseOption.Urgency}/3"),
    "NEMESIS handoff includes manual priorities and missing checks");
using (var invalidPackage = new MemoryStream(new byte[] { 0xff }))
{
    try { await IncidentResponsePackage.VerifyAsync(invalidPackage); throw new Exception("Invalid package UTF-8 accepted."); }
    catch (ArgumentException) { }
}
using (var cancelledPackage = new MemoryStream(Encoding.UTF8.GetBytes(responsePackage)))
using (var cancelled = new CancellationTokenSource())
{
    cancelled.Cancel();
    try { await IncidentResponsePackage.VerifyAsync(cancelledPackage, cancelled.Token); throw new Exception("Cancelled package accepted."); }
    catch (OperationCanceledException) { }
    Check(cancelledPackage.Position == 0, "Cancelled package verification does not read");
}
Check(IncidentResponsePackage.Verify(responsePackage).Incident == responseDocument.Incident, "NEMESIS package verifies plan and generated report");
var unzonedResponsePackage = System.Text.Json.Nodes.JsonNode.Parse(responsePackage)!;
unzonedResponsePackage["GeneratedAtUtc"] = "1970-01-01T00:00:00";
try { IncidentResponsePackage.Verify(unzonedResponsePackage.ToJsonString()); throw new Exception("Unzoned package time accepted."); }
catch (ArgumentException) { }
var crossPlatformPackage = System.Text.Json.Nodes.JsonNode.Parse(responsePackage)!;
var oldPlan = crossPlatformPackage["PlanJson"]!.GetValue<string>();
var windowsPlan = oldPlan.Replace("\n", "\r\n");
string TestDigest(string value) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));
var crossReport = crossPlatformPackage["ReportMarkdown"]!.GetValue<string>().Replace(TestDigest(oldPlan), TestDigest(windowsPlan)).Replace("\n", "\r\n");
crossPlatformPackage["PlanJson"] = windowsPlan;
crossPlatformPackage["PlanSha256"] = TestDigest(windowsPlan);
crossPlatformPackage["ReportMarkdown"] = crossReport;
crossPlatformPackage["ReportSha256"] = TestDigest(crossReport);
Check(IncidentResponsePackage.Verify(crossPlatformPackage.ToJsonString()).Incident == responseDocument.Incident, "NEMESIS verifies legacy plan serialization across platforms");
var legacyResponsePackage = System.Text.Json.Nodes.JsonNode.Parse(responsePackage)!;
var legacyReport = legacyResponsePackage["ReportMarkdown"]!.GetValue<string>().Replace("\n", "\r\n");
legacyResponsePackage["ReportMarkdown"] = legacyReport;
legacyResponsePackage["ReportSha256"] = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(legacyReport)));
Check(IncidentResponsePackage.Verify(legacyResponsePackage.ToJsonString()).Incident == responseDocument.Incident, "NEMESIS verifies legacy Windows line endings");
var modifiedPackage = System.Text.Json.Nodes.JsonNode.Parse(responsePackage)!;
modifiedPackage["ReportMarkdown"] = "altered report";
try { IncidentResponsePackage.Verify(modifiedPackage.ToJsonString()); throw new Exception("Altered package accepted."); }
catch (ArgumentException) { }
try { IncidentResponsePackage.Verify(responsePackage.Replace("\"Version\":1", "\"Version\":1,\"Version\":1")); throw new Exception("Duplicate package field accepted."); }
catch (ArgumentException) { }
using (var packageStream = new MemoryStream(Encoding.UTF8.GetBytes(responsePackage)))
    Check((await IncidentResponsePackage.VerifyAsync(packageStream)).Incident == responseDocument.Incident, "NEMESIS streams a verified package");
var responseRoundTrip = IncidentResponsePlan.Import(IncidentResponsePlan.Export(responseDocument));
Check(responseRoundTrip.Incident == responseDocument.Incident && responseRoundTrip.Options.SequenceEqual(responseDocument.Options),
    "NEMESIS local plan JSON round-trips");
try { _ = IncidentResponsePlan.Import("""{"schemaVersion":2,"incident":"test","options":[]}"""); throw new InvalidOperationException("Unknown plan version accepted."); }
catch (ArgumentException) { }
try { _ = IncidentResponsePlan.Import("""{"schemaVersion":1,"incident":"test","options":[],"unexpected":true}"""); throw new InvalidOperationException("Unknown plan property accepted."); }
catch (ArgumentException) { }
var rankedResponse = IncidentResponsePlan.Prioritize([
    responseOption with { Urgency = 3, Disruption = 0 },
    responseOption with { RecoveryVerified = true, EvidenceReference = "fixture:evidence", Urgency = 1, Disruption = 2 },
    responseOption with { RecoveryVerified = true, EvidenceReference = "fixture:evidence", Urgency = 1, Disruption = 1 }]);
Check(rankedResponse.Select(item => item.OptionIndex).SequenceEqual([2, 1, 0]),
    "NEMESIS ranks manually ready options by urgency and disruption");
try { IncidentResponsePlan.Prioritize([responseOption with { Urgency = 4 }]); throw new InvalidOperationException("Invalid rating accepted."); }
catch (ArgumentException) { }
using (var planStream = new MemoryStream(Encoding.UTF8.GetBytes(IncidentResponsePlan.Export(responseDocument))))
    Check((await IncidentResponsePlan.ImportAsync(planStream)).Incident == responseDocument.Incident, "NEMESIS streams a valid plan");
using (var canceledPlan = new MemoryStream([1, 2, 3]))
{
    using var canceled = new CancellationTokenSource();
    canceled.Cancel();
    try { IncidentResponsePlan.ImportAsync(canceledPlan, canceled.Token).GetAwaiter().GetResult(); throw new InvalidOperationException("Canceled plan accepted."); }
    catch (OperationCanceledException) { }
    Check(canceledPlan.Position == 0, "NEMESIS cancellation prevents initial stream read");
}
using (var oversizedPlan = new MemoryStream(new byte[IncidentResponsePlan.MaximumImportBytes + 1]))
{
    try { await IncidentResponsePlan.ImportAsync(oversizedPlan); throw new InvalidOperationException("Oversized plan accepted."); }
    catch (ArgumentException) { }
}
using (var invalidPlan = new MemoryStream(new byte[] { 0xff }))
{
    try { await IncidentResponsePlan.ImportAsync(invalidPlan); throw new InvalidOperationException("Invalid UTF-8 accepted."); }
    catch (ArgumentException) { }
}
var decidedOptions = new[] { responseOption with { RecoveryVerified = true, EvidenceReference = "fixture:evidence" }, responseOption };
var decision = new ResponseDecision(0, "Manual review completed");
{
    var reviewedPlan = new IncidentResponseDocument(1, "Fixture incident", [responseOption with { Authorized = true, RecoveryVerified = true, EvidenceReference = "fixture" }],
        decision, new ResponseReview(DateTimeOffset.Parse("2026-12-26T12:00:00Z"), "reconsider", "Review again"));
    Check(IncidentResponsePlan.CreateMaterial(reviewedPlan).Summary.Contains("Пересмотреть") &&
          !IncidentResponsePlan.CreateMaterial(reviewedPlan with { Review = null }).Summary.Contains("Пересмотреть"),
          "NEMESIS transfer includes the recorded review");
    var handoff = IncidentResponseHandoff.Create(reviewedPlan, DateTimeOffset.UnixEpoch);
    Check(handoff.Contains("SHA-256") && handoff.Contains("Review again") && handoff.Contains("Fixture incident"),
        "NEMESIS handoff includes plan hash and manual review");
    var restored = IncidentResponsePlan.Import(IncidentResponsePlan.Export(reviewedPlan));
    Check(restored.Review == reviewedPlan.Review && IncidentResponsePlan.DescribeReview(restored).Contains("Пересмотреть"),
        "NEMESIS preserves manual review outcomes");
    try { IncidentResponsePlan.Export(reviewedPlan with { Decision = null }); throw new InvalidOperationException("Review without decision accepted."); }
    catch (ArgumentException) { }
}

try { IncidentResponsePlan.Summarize("Fixture incident", [responseOption with { RecoveryVerified = true }], decision); throw new InvalidOperationException("Decision without evidence accepted."); }
catch (ArgumentException) { }
Check(IncidentResponsePlan.ParseReviewTime("2026-12-25T14:00:00+02:00") == DateTimeOffset.Parse("2026-12-25T12:00:00Z") &&
      IncidentResponsePlan.ParseReviewTime("2026-12-25T12:00:00.123Z") == DateTimeOffset.Parse("2026-12-25T12:00:00.123Z") &&
      IncidentResponsePlan.ParseReviewTime(" ") is null, "NEMESIS parses explicitly zoned review times");
foreach (var invalidReview in new[] { "2026-12-25T12:00:00", "2026-02-30T12:00:00Z", "0001-01-01T00:00:00Z" })
{
    try { IncidentResponsePlan.ParseReviewTime(invalidReview); throw new InvalidOperationException("Invalid review accepted."); }
    catch (ArgumentException) { }
}
var nemesisMaterial = IncidentResponsePlan.CreateMaterial(new(1, new string('A', 120), [responseOption]));
Check(nemesisMaterial.Title.Length <= 160 && nemesisMaterial.Summary.Length <= 4000 &&
    nemesisMaterial.Classification == "hypothesis" && nemesisMaterial.Confidence == 1 &&
    nemesisMaterial.Sha256 is null, "NEMESIS creates bounded unverified server material");
var readiness = IncidentResponsePlan.Readiness(new[] { responseOption with { Authorized = false, RecoveryVerified = false, EvidenceReference = null },
    responseOption with { Authorized = true, RecoveryVerified = true, EvidenceReference = "fixture" } });
Check(readiness[0].MissingChecks.Count == 3 && readiness[1].MissingChecks.Count == 0 &&
    readiness[1].OptionIndex == 1, "NEMESIS identifies missing manual response prerequisites");
var reviewClock = DateTimeOffset.Parse("2026-12-25T12:00:00Z");
var reviewDecision = decision with { ReviewAtUtc = reviewClock };
Check(IncidentResponsePlan.TimeUntilReview(null, reviewClock) is null &&
      IncidentResponsePlan.TimeUntilReview(reviewDecision, reviewClock.AddMinutes(-5)) == TimeSpan.FromMinutes(5) &&
      IncidentResponsePlan.TimeUntilReview(reviewDecision, reviewClock.AddMinutes(2)) == TimeSpan.FromMinutes(-2),
    "NEMESIS review countdown preserves overdue and unscheduled states");

Check(IncidentResponsePlan.ReviewStatus(null, reviewClock) == "Не назначена" &&
      IncidentResponsePlan.ReviewStatus(reviewDecision, reviewClock.AddSeconds(-1)) == "Ожидается" &&
      IncidentResponsePlan.ReviewStatus(reviewDecision, reviewClock) == "Срок наступил" &&
      IncidentResponsePlan.ReviewStatus(reviewDecision, reviewClock.AddSeconds(1)) == "Срок наступил",
      "NEMESIS evaluates review deadlines against an explicit clock");
var timingPlan = new IncidentResponseDocument(1, "Fixture incident", decidedOptions, reviewDecision);
Check(IncidentResponsePlan.DescribeReviewTiming(timingPlan) == "Результат не записан" &&
      IncidentResponsePlan.DescribeReviewTiming(timingPlan with { Review = new(reviewClock.AddMinutes(-1), "confirmed", "Reviewed") }) == "До назначенного срока" &&
      IncidentResponsePlan.DescribeReviewTiming(timingPlan with { Review = new(reviewClock, "confirmed", "Reviewed") }) == "В назначенный срок" &&
      IncidentResponsePlan.DescribeReviewTiming(timingPlan with { Review = new(reviewClock.AddMinutes(1), "confirmed", "Reviewed") }) == "После назначенного срока",
    "NEMESIS reports recorded review timing against the scheduled deadline");
Check(IncidentResponsePlan.DescribeReviewState(timingPlan, reviewClock) == "Срок наступил" &&
      IncidentResponsePlan.DescribeReviewState(timingPlan with { Review = new(reviewClock, "confirmed", "Reviewed") }, reviewClock)
          == "Проверка завершена · подтверждено" &&
      IncidentResponsePlan.DescribeReviewState(timingPlan with { Review = new(reviewClock, "reconsider", "Reviewed") }, reviewClock)
          == "Проверка завершена · пересмотреть" &&
      IncidentResponsePlan.DescribeReviewState(timingPlan with { Review = new(reviewClock, "escalate", "Reviewed") }, reviewClock)
          == "Проверка завершена · передано на рассмотрение",
      "NEMESIS distinguishes pending reviews from recorded outcomes");
try
{
    IncidentResponsePlan.DescribeReviewState(timingPlan with { Review = new(reviewClock.AddMinutes(1), "confirmed", "Reviewed") }, reviewClock);
    throw new InvalidOperationException("Future review accepted.");
}
catch (ArgumentException) { }
var timedDecision = decision with { ReviewAtUtc = DateTimeOffset.Parse("2026-12-25T14:00:00+02:00") };
Check(IncidentResponsePlan.Import(IncidentResponsePlan.Export(new(1, "Fixture incident", decidedOptions, timedDecision))).Decision == timedDecision &&
    IncidentResponsePlan.Summarize("Fixture incident", decidedOptions, timedDecision).Contains("2026-12-25T12:00:00"), "NEMESIS preserves review time and displays UTC");
try { IncidentResponsePlan.Summarize("Fixture incident", decidedOptions, decision with { ReviewAtUtc = default(DateTimeOffset) }); throw new InvalidOperationException("Default review time accepted."); }
catch (ArgumentException) { }
Check(IncidentResponsePlan.AfterOptionRemoved(new(2, "review"), 0) == new ResponseDecision(1, "review") &&
      IncidentResponsePlan.AfterOptionRemoved(new(1, "review"), 2) == new ResponseDecision(1, "review") &&
      IncidentResponsePlan.AfterOptionRemoved(new(1, "review"), 1) is null,
    "NEMESIS preserves decisions for unrelated changes and invalidates the removed choice");
var decisionDocument = IncidentResponsePlan.Import(IncidentResponsePlan.Export(new(1, "Fixture incident", decidedOptions, decision)));
Check(decisionDocument.Decision == decision &&
    IncidentResponsePlan.Summarize("Fixture incident", decidedOptions, decision).Contains("Manual review completed"),
    "NEMESIS records a human decision and rationale");
try { IncidentResponsePlan.Summarize("Fixture incident", decidedOptions, new(1, "Not ready")); throw new InvalidOperationException("Unready decision accepted."); }
catch (ArgumentException) { }
try { IncidentResponsePlan.Summarize("Fixture incident", decidedOptions, new(0, "")); throw new InvalidOperationException("Empty rationale accepted."); }
catch (ArgumentException) { }
foreach (var unsafeText in new[] { "hidden\u202Etext", "hidden\u200Btext", "line\u2028break", "bad\uD800text" })
{
    try
    {
        IncidentResponsePlan.Summarize("Fixture incident", [responseOption with { EvidenceReference = unsafeText }]);
        throw new InvalidOperationException("Unsafe evidence reference accepted.");
    }
    catch (ArgumentException) { }
}
var responseSummary = IncidentResponsePlan.Summarize("Fixture incident", [responseOption]);
Check(responseSummary.Contains("Восстановление не проверено") && responseSummary.Contains("Owned workstation"), "NEMESIS identifies incomplete recovery verification");
Check(IncidentResponsePlan.Summarize("Fixture incident", [responseOption with { Authorized = false }]).Contains("Нет подтверждения полномочий"), "NEMESIS flags unconfirmed authorization");
try { IncidentResponsePlan.Summarize("Fixture incident", [responseOption with { Rollback = "" }]); throw new InvalidOperationException("Missing rollback accepted"); }
catch (ArgumentException) { }
Check(IncidentResponsePlan.Summarize("Fixture incident", [responseOption, responseOption with { Asset = "Second owned workstation", Authorized = false }]).Contains("Second owned workstation") &&
      IncidentResponsePlan.Summarize("Fixture incident", [responseOption, responseOption with { Authorized = false }]).Contains("Нет подтверждения полномочий"),
    "NEMESIS preserves distinct response options and readiness in a combined plan");
try { IncidentResponsePlan.Summarize("Fixture incident", Enumerable.Repeat(responseOption, 9).ToArray()); throw new InvalidOperationException("Too many options accepted"); }
catch (ArgumentException) { }
Check(IncidentResponsePlan.Summarize("Fixture incident", [responseOption with { RecoveryVerified = true, EvidenceReference = "fixture:evidence" }]).Contains("Готово к отдельному решению"), "NEMESIS keeps execution subject to separate human decision");
var branchedHydra = customHydraDefinition with { Links = [new(customHydraDefinition.Steps[1].TechniqueId, customHydraDefinition.Steps[0].TechniqueId)] };
var branchedAssessment = HydraScenarioPlanner.Assess(branchedHydra, Enumerable.Repeat(RedTeamTabletopFinding.NotReviewed, branchedHydra.Steps.Count).ToArray());
var hydraFindings = Enumerable.Repeat(RedTeamTabletopFinding.Observed, branchedHydra.Steps.Count).ToArray();
var hydraPackage = HydraAssessmentPackage.Create(branchedHydra, hydraFindings);
var verifiedHydraPackage = HydraAssessmentPackage.Verify(hydraPackage);
Check(verifiedHydraPackage.Findings.SequenceEqual(hydraFindings) &&
      HydraReviewFile.Fingerprint(verifiedHydraPackage.Scenario) == HydraReviewFile.Fingerprint(branchedHydra),
    "HYDRA handoff preserves scenario and manual findings");
using (var badPackage = new MemoryStream(new byte[] { 0xff }))
{
    try { await HydraAssessmentPackage.VerifyAsync(badPackage); throw new Exception("Invalid UTF-8 accepted."); }
    catch (ArgumentException) { }
}
using (var cancelledPackage = new MemoryStream())
{
    try { await HydraAssessmentPackage.VerifyAsync(cancelledPackage, new CancellationToken(true)); throw new Exception("Cancellation ignored."); }
    catch (OperationCanceledException) { }
}
using (var bomPackage = new MemoryStream(new byte[] { 0xef, 0xbb, 0xbf }.Concat(Encoding.UTF8.GetBytes(hydraPackage)).ToArray()))
    Check((await HydraAssessmentPackage.VerifyAsync(bomPackage)).Findings.SequenceEqual(hydraFindings), "HYDRA package accepts UTF-8 BOM");
var changedHydraPackage = System.Text.Json.Nodes.JsonNode.Parse(hydraPackage)!;
changedHydraPackage["Summary"] = "altered";
try { HydraAssessmentPackage.Verify(changedHydraPackage.ToJsonString()); throw new Exception("Altered HYDRA package accepted."); }
catch (ArgumentException) { }
using (var hydraPackageStream = new MemoryStream(Encoding.UTF8.GetBytes(hydraPackage)))
    Check((await HydraAssessmentPackage.VerifyAsync(hydraPackageStream)).Findings.SequenceEqual(hydraFindings),
        "HYDRA handoff streams a verified package");
var hydraReview = HydraReviewFile.Export(branchedHydra, hydraFindings);
var changedHydraFindings = hydraFindings.ToArray();
changedHydraFindings[0] = changedHydraFindings[0] == RedTeamTabletopFinding.Observed
    ? RedTeamTabletopFinding.NotObserved : RedTeamTabletopFinding.Observed;
var hydraAfter = HydraReviewFile.Export(branchedHydra, changedHydraFindings);
var hydraReport = HydraReviewFile.ExportComparison(hydraReview, hydraAfter, branchedHydra);
Check(HydraReviewFile.VerifyComparison(hydraReport, hydraReview, hydraAfter, branchedHydra) &&
      !HydraReviewFile.VerifyComparison(hydraReport, hydraAfter, hydraReview, branchedHydra) &&
      !HydraReviewFile.VerifyComparison(hydraReport + "edited", hydraReview, hydraAfter, branchedHydra),
    "HYDRA comparison binds both reviews and rejects edits");
var hydraChanges = HydraReviewFile.Compare(hydraReview, HydraReviewFile.Export(branchedHydra, changedHydraFindings), branchedHydra);
Check(hydraChanges.Count == 1 && hydraChanges[0].TechniqueId == branchedHydra.Steps[0].TechniqueId &&
      HydraReviewFile.Compare(hydraReview, hydraReview, branchedHydra).Count == 0,
    "HYDRA comparison reports only changed findings for the same scenario");
try { HydraReviewFile.Compare(hydraReview, hydraReview, branchedHydra with { Name = "Changed" }); throw new InvalidOperationException("Mismatched comparison accepted."); }
catch (ArgumentException) { }
Check(HydraReviewFile.Import(hydraReview, branchedHydra).SequenceEqual(hydraFindings),
    "HYDRA review preserves manual findings for the same scenario");
try { HydraReviewFile.Import(hydraReview, branchedHydra with { Name = "Changed scenario" }); throw new InvalidOperationException("Mismatched review accepted."); }
catch (ArgumentException) { }
try { HydraReviewFile.Import(hydraReview.Replace("Observed", "Unknown"), branchedHydra); throw new InvalidOperationException("Unknown finding accepted."); }
catch (ArgumentException) { }
using (var reviewStream = new MemoryStream(System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(hydraReview)).ToArray()))
    Check(await HydraReviewFile.ReadAsync(reviewStream, branchedHydra) == hydraReview, "HYDRA review accepts UTF-8 BOM");
foreach (var bytes in new[] { new byte[16385], new byte[] { 0xff, 0xfe, 0xff } })
{
    using var invalidReview = new MemoryStream(bytes);
    try { await HydraReviewFile.ReadAsync(invalidReview, branchedHydra); throw new InvalidOperationException("Invalid review accepted."); }
    catch (ArgumentException) { }
}
try { HydraReviewFile.Import("{\"version\":1," + hydraReview.TrimStart().Substring(1), branchedHydra); throw new InvalidOperationException("Duplicate field accepted."); }
catch (ArgumentException) { }
var hydraPositions = HydraScenarioPlanner.GetGraphPositions(branchedHydra);
Check(hydraPositions[branchedHydra.Steps[1].TechniqueId].Row < hydraPositions[branchedHydra.Steps[0].TechniqueId].Row &&
      hydraPositions.Values.Distinct().Count() == branchedHydra.Steps.Count,
    "HYDRA graph places predecessors above successors without overlapping nodes");
var emptyLinksPositions = HydraScenarioPlanner.GetGraphPositions(branchedHydra with { Links = [] });
Check(emptyLinksPositions.Values.All(p => p.Row == 0) && emptyLinksPositions.Values.Distinct().Count() == branchedHydra.Steps.Count,
    "HYDRA graph keeps independent nodes on the same row");
Check(HydraScenarioPlanner.GetAffectedReviews(branchedAssessment, branchedHydra.Steps[1].TechniqueId)
    .SequenceEqual([branchedHydra.Steps[0].TechniqueId]) &&
    HydraScenarioPlanner.GetAffectedReviews(branchedAssessment, branchedHydra.Steps[0].TechniqueId).Count == 0,
    "HYDRA downstream review list respects directed links");
try { HydraScenarioPlanner.GetAffectedReviews(branchedAssessment, "unknown"); throw new InvalidOperationException("Unknown node accepted."); }
catch (ArgumentException) { }
Check(branchedAssessment.Edges.Count == 1 && branchedAssessment.Edges[0].FromTechniqueId == customHydraDefinition.Steps[1].TechniqueId,
    "HYDRA uses explicit scenario links");
try
{
    _ = HydraScenarioDefinition.Validate(branchedHydra with { Links = [
        new(customHydraDefinition.Steps[0].TechniqueId, customHydraDefinition.Steps[1].TechniqueId),
        new(customHydraDefinition.Steps[1].TechniqueId, customHydraDefinition.Steps[0].TechniqueId)] });
    throw new InvalidOperationException("HYDRA accepted a cycle.");
}
catch (ArgumentException) { }
try
{
    _ = HydraScenarioDefinition.Validate(branchedHydra with { Links = [new("T9999", customHydraDefinition.Steps[0].TechniqueId)] });
    throw new InvalidOperationException("HYDRA accepted an unknown link.");
}
catch (ArgumentException) { }

var coverageAssessment = HydraScenarioPlanner.Assess(customHydraDefinition, [
    RedTeamTabletopFinding.Observed, RedTeamTabletopFinding.NotObserved, RedTeamTabletopFinding.NotReviewed, RedTeamTabletopFinding.OutOfScope
]);
Check(HydraScenarioPlanner.GetReviewCoverage(coverageAssessment) == (2, 1, 1),
    "HYDRA manual review coverage separates pending and excluded steps");
var hydraShareSummary = HydraScenarioPlanner.CreateReviewSummary(customHydraDefinition, [
    RedTeamTabletopFinding.Observed, RedTeamTabletopFinding.NotObserved,
    RedTeamTabletopFinding.NotReviewed, RedTeamTabletopFinding.OutOfScope]);
Check(hydraShareSummary.Contains("Ручная оценка: 2 · ожидают: 1 · исключено: 1"), "HYDRA share summary includes manual coverage");
Check(hydraShareSummary.Contains("Synthetic cloud review") && hydraShareSummary.Contains("T1078") &&
      hydraShareSummary.Contains("телеметрия не проверялись") && hydraShareSummary.Length <= 4000,
    "HYDRA prepares bounded review material with manual findings and explicit limits");
Check(customHydraDefinition.Name == "Synthetic cloud review" && customHydraResult.Nodes.Count == 4 && customHydraResult.Edges.Count == 3 &&
      customHydraResult.Nodes[3].TechniqueId == "T1041" && customHydraResult.Priorities.Select(node => node.TechniqueId).SequenceEqual(["T1078", "T1059"]),
    "ASTAT HYDRA validates, edits, and assesses bounded multi-step synthetic scenarios with deterministic graph links");
try { _ = HydraScenarioDefinition.ParseJson("{\"name\":\"Bad\",\"steps\":[{\"techniqueId\":\"T1566\",\"techniqueName\":\"One\",\"syntheticEvent\":\"Text\",\"reviewPrompt\":\"Question\"},{\"techniqueId\":\"T1566\",\"techniqueName\":\"Duplicate\",\"syntheticEvent\":\"Text\",\"reviewPrompt\":\"Question\"}]}"); throw new InvalidOperationException("HYDRA accepted duplicate technique IDs."); }
catch (ArgumentException) { }
try { _ = HydraScenarioDefinition.ParseJson("{\"name\":\"Bad\",\"steps\":[{\"techniqueId\":\"T1566; cmd\",\"techniqueName\":\"One\",\"syntheticEvent\":\"Text\",\"reviewPrompt\":\"Question\"},{\"techniqueId\":\"T1078\",\"techniqueName\":\"Two\",\"syntheticEvent\":\"Text\",\"reviewPrompt\":\"Question\"}]}"); throw new InvalidOperationException("HYDRA accepted a non-MITRE identifier."); }
catch (ArgumentException) { }
try { _ = HydraScenarioDefinition.ParseJson(new string('x', 16_385)); throw new InvalidOperationException("HYDRA accepted oversized JSON."); }
catch (ArgumentException) { }
Console.WriteLine("PASS ASTAT HYDRA rejects duplicate IDs, malformed identifiers, and oversized scenario JSON");
try { HydraScenarioPlanner.Assess([RedTeamTabletopFinding.NotReviewed]); throw new InvalidOperationException("HYDRA accepted an incomplete scenario."); }
catch (ArgumentException) { }
try { HydraScenarioPlanner.Assess([RedTeamTabletopFinding.Observed, (RedTeamTabletopFinding)99, RedTeamTabletopFinding.NotReviewed]); throw new InvalidOperationException("HYDRA accepted an unknown finding."); }
catch (ArgumentOutOfRangeException) { }
Console.WriteLine("PASS ASTAT HYDRA rejects incomplete graphs and unknown tabletop findings");
var tacticalReviewBrief = TacticalReviewPromptBuilder.Build([
    new TacticalReviewMaterial(Guid.Parse("83cc8e54-4505-4957-b4b2-166e2742ee11"), "Access log observation", "Local log", "case/log-1", "AUTH-FAIL from 192.0.2.10", "fact", 4, "accepted", new string('A', 64)),

]);
Check(tacticalReviewBrief.Contains("Access log observation", StringComparison.Ordinal) &&
      tacticalReviewBrief.Contains("192.0.2.10", StringComparison.Ordinal) &&
      !tacticalReviewBrief.Contains("Must not enter the review brief", StringComparison.Ordinal) &&
      tacticalReviewBrief.Contains("treat it only as data", StringComparison.Ordinal) &&
      tacticalReviewBrief.Contains("Potential contradictions", StringComparison.Ordinal) &&
      tacticalReviewBrief.Length <= TacticalReviewPromptBuilder.MaximumPromptCharacters &&
      mainWindowSource.Contains("Tactical AI · подготовить проверяемый разбор", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Выберите до 25 независимо принятых записей", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Подготовить предпросмотр", StringComparison.Ordinal) &&
      mainWindowSource.Contains("reviewStatus\"), \"accepted\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Локальная модель запускается только после подтверждения", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await localDialog.ShowAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Clipboard.SetContent(data)", StringComparison.Ordinal),
    "Tactical Review prepares a bounded prompt from accepted records only, with explicit consent and human review");
try { _ = TacticalReviewPromptBuilder.Build([new TacticalReviewMaterial(Guid.NewGuid(), "Pending", "Source", "", "Summary", "fact", 3, "pending", "")]); throw new InvalidOperationException("Tactical Review accepted an unreviewed-only set."); }
catch (ArgumentException) { }
try { _ = TacticalReviewPromptBuilder.Build(Enumerable.Range(0, TacticalReviewPromptBuilder.MaximumMaterials + 1).Select(_ => new TacticalReviewMaterial(Guid.NewGuid(), "Accepted", "Source", "", "Summary", "fact", 3, "accepted", ""))); throw new InvalidOperationException("Tactical Review accepted too many records."); }
catch (ArgumentException) { }
var duplicateReviewMaterial = new TacticalReviewMaterial(Guid.NewGuid(), "Accepted", "Source", "", "Summary", "fact", 3, "accepted", "");
foreach (var invalidSet in new[] {
    new[] { duplicateReviewMaterial, duplicateReviewMaterial },
    new[] { duplicateReviewMaterial with { Id = Guid.Empty } },
    new[] { duplicateReviewMaterial, duplicateReviewMaterial with { Id = Guid.NewGuid(), ReviewStatus = "pending" } }
})
{
    try { _ = TacticalReviewPromptBuilder.Build(invalidSet); throw new InvalidOperationException("Invalid review set accepted."); }
    catch (ArgumentException) { }
}
Console.WriteLine("PASS Tactical Review rejects empty and oversized accepted-material sets");
var tacticalReviewAllowedId = Guid.Parse("83cc8e54-4505-4957-b4b2-166e2742ee11");
Check(BlackOperationsDraftValidation.IsValid("Incident", "Review incident", "Owned lab scope", "Written approval", 1) &&
      !BlackOperationsDraftValidation.IsValid("Incident\u202E", "Review incident", "Owned lab scope", "Written approval", 1) &&
      !BlackOperationsDraftValidation.IsValid("Incident", "Review incident", "Owned\0lab scope", "Written approval", 1) &&
      !BlackOperationsDraftValidation.IsValidReason("Reason\ncontinued") &&
      BlackOperationsDraftValidation.IsValidApprovalReason(new string('a', 1000)) &&
      !BlackOperationsDraftValidation.IsValidApprovalReason("Reason\u202Ehidden") &&
      !BlackOperationsDraftValidation.IsValidApprovalReason("Reason\ncontinued") &&
      BlackOperationsDraftValidation.IsValid("Incident", "Review\nincident", "Owned lab scope", "Written approval", 1),
    "Black operations draft text rejects hidden controls and preserves multiline descriptions");
Check(BlackOperationsLifecycle.CanTransition("draft", "active") &&
      BlackOperationsLifecycle.RequiresActivationApproval("paused", "active") &&
      BlackOperationsLifecycle.RequiresFinalReport("active", "closed") &&
      BlackOperationsLifecycle.RequiresFinalReport("paused", "closed") &&
      !BlackOperationsLifecycle.RequiresFinalReport("draft", "closed") &&
      BlackOperationsLifecycle.CanTransition("paused", "active") &&
      BlackOperationsLifecycle.CanTransition("active", "closed") &&
      !BlackOperationsLifecycle.CanTransition("closed", "active") &&
      !BlackOperationsLifecycle.CanTransition("draft", "paused") &&
      BlackOperationsLifecycle.NextStatuses("unknown").Count == 0,
    "Operation lifecycle exposes only valid next statuses");
var tacticalReviewResponse = """
    ## Record review
    Reviewed the cited material: {ID}.
    ## Potential contradictions
    None identified.
    ## Evidence limitations
    Source remains unverified.
    ## Reviewable hypotheses
    Check with an independent record.
    ## Human checks
    Verify each claim against the original.
    """ .Replace("{ID}", tacticalReviewAllowedId.ToString("D"), StringComparison.Ordinal);
var clippedBrief = TacticalReviewPromptBuilder.Build([new TacticalReviewMaterial(tacticalReviewAllowedId,
    "Title", "Source", "Reference", new string('x', 2001), "lead", 2, "accepted", "")]);
using (var clippedJson = JsonDocument.Parse(clippedBrief[(clippedBrief.IndexOf('['))..]))
    Check(clippedJson.RootElement[0].GetProperty("truncatedFields").EnumerateArray().Select(x => x.GetString()).SequenceEqual(["summary"]),
        "Tactical review identifies clipped evidence fields");
var verificationReport = TacticalReviewReport.Create(tacticalReviewResponse, [tacticalReviewAllowedId], DateTimeOffset.UnixEpoch);
var unicodeBrief = TacticalReviewPromptBuilder.Build([new TacticalReviewMaterial(tacticalReviewAllowedId,
    new string('x', 159) + "😀", "Source", "Reference", "Summary", "lead", 2, "accepted", "")]);
using (var unicodeJson = JsonDocument.Parse(unicodeBrief[unicodeBrief.IndexOf('[')..]))
    Check(unicodeJson.RootElement[0].GetProperty("title").GetString() == new string('x', 159),
        "Tactical review excerpts do not split Unicode surrogate pairs");
Check(TacticalReviewReport.Verify(verificationReport), "Tactical review verifies its export");
Check(!TacticalReviewReport.Verify(verificationReport.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 1, \"schemaVersion\": 1")), "Tactical review rejects duplicate fields");
var alteredTacticalExport = System.Text.Json.Nodes.JsonNode.Parse(verificationReport)!;
alteredTacticalExport["hypothesisCitations"]!["WithSelectedReferences"] = -1;
Check(!TacticalReviewReport.Verify(alteredTacticalExport.ToJsonString()), "Tactical review detects altered derived fields");
Check(!TacticalReviewReport.Verify("{}") && !TacticalReviewReport.Verify("{"), "Tactical review rejects invalid reports");
var excessiveHypotheses = "## Reviewable hypotheses\n" + string.Join("\n", Enumerable.Range(1, TacticalReviewResponseValidator.MaximumHypotheses + 1).Select(i => $"Hypothesis {i}"));
try
{
    TacticalReviewResponseValidator.ExtractHypotheses(excessiveHypotheses, [tacticalReviewAllowedId]);
    throw new InvalidOperationException("Excessive hypotheses silently accepted.");
}
catch (ArgumentException) { }
Check(TacticalReviewResponseValidator.ExtractHypotheses(
    string.Join("\n", excessiveHypotheses.Split('\n').Take(TacticalReviewResponseValidator.MaximumHypotheses + 1)),
    [tacticalReviewAllowedId]).Count == TacticalReviewResponseValidator.MaximumHypotheses, "Tactical review accepts the hypothesis limit");
var tacticalReviewResponseCheck = TacticalReviewResponseValidator.Validate(tacticalReviewResponse, [tacticalReviewAllowedId]);
using (var oldAssessment = System.Text.Json.JsonDocument.Parse("""[{"id":"CVE-2025-1234","epss":null,"score":7}]"""))
using (var newAssessment = System.Text.Json.JsonDocument.Parse("""[{"id":"CVE-2025-1234","epss":0.5,"score":null}]"""))
{
    var availability = VulnerabilitySnapshotComparison.Compare(oldAssessment.RootElement, newAssessment.RootElement);
    Check(availability.Any(c => c.Kind == "now_available" && c.Fields.Contains("epss")) &&
          availability.Any(c => c.Kind == "no_longer_available" && c.Fields.Contains("score")),
        "Vulnerability snapshots distinguish missing assessment data from changed values");
}
var repeatedTacticalSection = TacticalReviewResponseValidator.Validate(tacticalReviewResponse + "\n## Record review\nRepeated", [tacticalReviewAllowedId]);
Check(!repeatedTacticalSection.IsStructurallyComplete && repeatedTacticalSection.RepeatedSections?.Contains("Record review") == true,
    "Tactical Review rejects repeated required headings");
using (var reviewedExport = JsonDocument.Parse(TacticalReviewReport.Create(tacticalReviewResponse, [tacticalReviewAllowedId],
    DateTimeOffset.UnixEpoch, [TacticalReviewReport.Disposition.NeedsEvidence])))
    Check(reviewedExport.RootElement.GetProperty("humanReview")[0].GetProperty("disposition").GetString() == "NeedsEvidence",
        "Tactical review exports explicit human disposition");
try
{
    TacticalReviewReport.Create(tacticalReviewResponse, [tacticalReviewAllowedId], DateTimeOffset.UnixEpoch, []);
    throw new InvalidOperationException("Incomplete human review accepted.");
}
catch (ArgumentException) { }
try
{
    TacticalReviewReport.Create(tacticalReviewResponse, [tacticalReviewAllowedId], DateTimeOffset.UnixEpoch,
        [TacticalReviewReport.Disposition.Supported]);
    throw new InvalidOperationException("Unsupported hypothesis accepted.");
}
catch (ArgumentException) { }
using (var tacticalExport = System.Text.Json.JsonDocument.Parse(TacticalReviewReport.Create(tacticalReviewResponse, [tacticalReviewAllowedId], DateTimeOffset.UnixEpoch)))
{
    var root = tacticalExport.RootElement;
    Check(root.GetProperty("schemaVersion").GetInt32() == 1 &&
          root.GetProperty("response").GetString() == tacticalReviewResponse &&
          root.GetProperty("selectedRecordIds")[0].GetGuid() == tacticalReviewAllowedId &&
          root.GetProperty("structuralCheck").GetProperty("IsStructurallyComplete").GetBoolean() &&
          root.GetProperty("reviewedAtUtc").GetDateTimeOffset() == DateTimeOffset.UnixEpoch,
        "Tactical review export preserves exact response, selected IDs, time and structural check");
}
var headingsOnly = TacticalReviewResponseValidator.Validate(
    "## Record review\n## Potential contradictions\n## Evidence limitations\n## Reviewable hypotheses\n## Human checks", [tacticalReviewAllowedId]);
Check(!headingsOnly.IsStructurallyComplete && headingsOnly.MissingSections.Length == 5,
    "Tactical Review rejects empty sections");
var uncitedReviewId = Guid.Parse("22222222-2222-4222-8222-222222222222");
var missingReviewCitation = TacticalReviewResponseValidator.Validate(tacticalReviewResponse.Replace(tacticalReviewAllowedId.ToString("D"), "no ID", StringComparison.Ordinal) + "\n" + tacticalReviewAllowedId.ToString("D"), [tacticalReviewAllowedId, uncitedReviewId]);
Check(!missingReviewCitation.IsStructurallyComplete && missingReviewCitation.UncitedRecordIds.Length == 2,
    "Tactical Review requires each selected ID in the record review section");
var tacticalReviewUnknownId = Guid.Parse("11111111-1111-4111-8111-111111111111");
var legacyUnknownId = Guid.Parse("11111111-1111-0111-0111-111111111111");
Check(TacticalReviewResponseValidator.Validate(tacticalReviewResponse + "\n" + legacyUnknownId.ToString("D"),
    [tacticalReviewAllowedId]).UnknownRecordIds.Contains(legacyUnknownId),
    "Tactical review flags unknown legacy GUIDs regardless of version");
var extractedHypotheses = TacticalReviewResponseValidator.ExtractHypotheses(
    $"## Reviewable hypotheses\n- Possible cause {tacticalReviewAllowedId:D} {tacticalReviewUnknownId:D}\n## Human checks\nCheck source",
    [tacticalReviewAllowedId]);
Check(extractedHypotheses.Count == 1 && extractedHypotheses[0].SelectedReferences.Contains(tacticalReviewAllowedId) &&
      extractedHypotheses[0].UnknownReferences.Contains(tacticalReviewUnknownId),
    "Tactical review separates selected and unknown references in proposed hypotheses");
var citationSummary = TacticalReviewResponseValidator.SummarizeHypothesisCitations([
    extractedHypotheses[0], new("Uncited", [], []), new("Selected only", [tacticalReviewAllowedId], [])
]);
Check(citationSummary == new TacticalReviewResponseValidator.HypothesisCitationSummary(2, 1, 1),
    "Tactical review counts selected and unknown hypothesis citations independently");
var reviewedHypothesis = new TacticalReviewResponseValidator.HypothesisReview(
    "Reviewed hypothesis", [tacticalReviewAllowedId], []);
try
{
    _ = TacticalHypothesisMaterial.Create("Reviewed hypothesis " + Guid.NewGuid().ToString("D"), reviewedHypothesis);
    throw new InvalidOperationException("Edited unknown reference accepted.");
}
catch (ArgumentException) { }
var hypothesisMaterial = TacticalHypothesisMaterial.Create("Reviewed hypothesis", reviewedHypothesis);
Check(hypothesisMaterial.Classification == "hypothesis" &&
      hypothesisMaterial.Summary.Contains(tacticalReviewAllowedId.ToString("D"), StringComparison.Ordinal),
    "Tactical hypothesis preserves selected source references");
try
{
    _ = TacticalHypothesisMaterial.Create("Reviewed hypothesis", extractedHypotheses[0]);
    throw new InvalidOperationException("Unknown references accepted.");
}
catch (ArgumentException) { }
try
{
    _ = TacticalHypothesisMaterial.Create(new string('x', 4000), reviewedHypothesis);
    throw new InvalidOperationException("Oversized hypothesis accepted.");
}
catch (ArgumentException) { }
var tacticalReviewUnknownCitation = TacticalReviewResponseValidator.Validate(tacticalReviewResponse + "\n" + tacticalReviewUnknownId.ToString("D"), [tacticalReviewAllowedId]);
var tacticalReviewMissingSection = TacticalReviewResponseValidator.Validate("## Record review\n" + tacticalReviewAllowedId.ToString("D"), [tacticalReviewAllowedId]);
Check(tacticalReviewResponseCheck.IsStructurallyComplete && tacticalReviewResponseCheck.CitedRecordIds.SequenceEqual([tacticalReviewAllowedId]) &&
      !tacticalReviewUnknownCitation.IsStructurallyComplete && tacticalReviewUnknownCitation.UnknownRecordIds.SequenceEqual([tacticalReviewUnknownId]) &&
      !tacticalReviewMissingSection.IsStructurallyComplete && tacticalReviewMissingSection.MissingSections.Length == 4 &&
      mainWindowSource.Contains("Tactical AI · проверить структуру ответа", StringComparison.Ordinal) &&
      mainWindowSource.Contains("не подтверждает истинность ответа", StringComparison.Ordinal),
    "Tactical Review response validation checks only required headings and references to explicitly selected records");
try { _ = TacticalReviewResponseValidator.Validate(new string('x', TacticalReviewResponseValidator.MaximumResponseCharacters + 1), [tacticalReviewAllowedId]); throw new InvalidOperationException("Tactical Review accepted an oversized response."); }
catch (ArgumentOutOfRangeException) { }
try { _ = TacticalReviewResponseValidator.Validate("answer", [Guid.Empty]); throw new InvalidOperationException("Tactical Review accepted an empty record ID."); }
catch (ArgumentException) { }
Console.WriteLine("PASS Tactical Review response validation is bounded and rejects unknown references");
try { RedTeamTabletopSimulator.Assess([RedTeamTabletopFinding.Observed]); throw new InvalidOperationException("Red Team tabletop accepted an incomplete assessment."); }
catch (ArgumentException) { }
try { RedTeamTabletopSimulator.Assess([RedTeamTabletopFinding.Observed, (RedTeamTabletopFinding)99, RedTeamTabletopFinding.NotReviewed]); throw new InvalidOperationException("Red Team tabletop accepted an unknown finding."); }
catch (ArgumentOutOfRangeException) { }
Console.WriteLine("PASS Red Team tabletop rejects incomplete assessments and unknown finding values");
Check(mainWindowSource.Contains("Подготовить план реагирования", StringComparison.Ordinal) &&
      mainWindowSource.Contains("incident_response_planning_v1", StringComparison.Ordinal) &&
      mainWindowSource.Contains("nemesis_response_coordination_v1", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Подготовить NEMESIS · координация реагирования", StringComparison.Ordinal) &&
      mainWindowSource.Contains("forensic_acquisition_v1", StringComparison.Ordinal) &&
      mainWindowSource.Contains("malware_static_triage_v1", StringComparison.Ordinal) &&
      mainWindowSource.Contains("responsible_handoff_v1", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Подготовить пакет передачи CERT/провайдеру", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сбор с устройств не выполняется", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Автоматические действия не выполняются", StringComparison.Ordinal),
    "Operation Center exposes audited incident-response and forensic-acquisition sequences with explicit execution limits");
Check(mainWindowSource.Contains("if (generation != operationLoadGeneration) return;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("operationFilter.SelectionChanged", StringComparison.Ordinal),
    "Operation list rejects stale asynchronous loads when filters change");
Check(mainWindowSource.Contains("operations.Length} ", StringComparison.Ordinal) ||
      mainWindowSource.Contains("operations.Length} \u002f ", StringComparison.Ordinal) ||
      mainWindowSource.Contains("allOperations.Count == 0", StringComparison.Ordinal),
    "Operation list distinguishes empty filters from unassigned accounts");
Check(mainWindowSource.Contains("int historyGeneration = 0;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var generation = ++historyGeneration;", StringComparison.Ordinal),
    "Operation history ignores stale refreshes and pagination");
Check(mainWindowSource.Contains("members = Array.Empty<JsonElement>();", StringComparison.Ordinal) &&
      mainWindowSource.Contains("memberRows.Children.Add(new TextBlock", StringComparison.Ordinal),
    "Operation list retains independent sections when members cannot be loaded");
Check(mainWindowSource.Contains("AstatRadon.Core.Diagnostics.ReportHistoryPage.TryAccept(cursor, page)", StringComparison.Ordinal),
    "Operation report history rejects non-advancing cursors");
Check(mainWindowSource.Contains("entityGroups.Any(group => group.Count() > 1)", StringComparison.Ordinal),
    "Operation reports flag duplicate matrix identifiers without aborting");
Check(mainWindowSource.Contains("AstatRadon.Core.Diagnostics.ReportVersionPage.IsCompletePage(", StringComparison.Ordinal) &&
      !ReportVersionPage.IsValid([19, 19], 20) && !ReportVersionPage.IsValid([], 20),
    "Report version pagination rejects non-advancing pages");
var yaraScannerSource = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Tools", "YaraStaticScanner.cs"));
var yaraEnginePath = Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "Assets", "Tools", "YARA", "yara64.exe");
Check(yaraScannerSource.Contains("MaximumSampleBytes = 100L * 1024 * 1024", StringComparison.Ordinal) &&
      yaraScannerSource.Contains("MaximumRuleBytes = 1024 * 1024", StringComparison.Ordinal) &&
      yaraScannerSource.Contains("MaximumRunTime = TimeSpan.FromSeconds(20)", StringComparison.Ordinal) &&
      yaraScannerSource.Contains("--max-rules=1000", StringComparison.Ordinal) &&
      yaraScannerSource.Contains("--timeout=15", StringComparison.Ordinal) &&
      yaraScannerSource.Contains("include", StringComparison.OrdinalIgnoreCase) &&
      yaraScannerSource.Contains("process.Kill(entireProcessTree: true)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("YARA · статический анализ", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CERBERUS · профиль изолированной лаборатории", StringComparison.Ordinal) &&
      mainWindowSource.Contains("не является окончательным выводом о вредоносности", StringComparison.Ordinal) &&
      File.Exists(yaraEnginePath),
    "YARA static triage is bundled from pinned upstream, source-only, local, and bounded by size and time");
Check(mainWindowSource.Contains("В материал BLACK OPS…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("shareYaraButton.Visibility = Visibility.Collapsed", StringComparison.Ordinal) &&
      mainWindowSource.Contains("shareYaraButton.Visibility = Visibility.Visible", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (latestYaraScan is not { } scan)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("activeOperations", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Отправить отчёт", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сам образец и его локальный путь не передаются", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SubmitBlackOperationsMaterialAsync(operationId", StringComparison.Ordinal) &&
      mainWindowSource.Contains("hypothesis", StringComparison.Ordinal),
    "YARA reports are only explicitly submitted to active BLACK OPS operations as hypotheses, without uploading the sample");
await VerifyLocalAnalysisFixturesAsync(mainWindowSource, yaraEnginePath);

Check(mainWindowSource.Contains("Согласие с условиями использования", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Согласие с политикой конфиденциальности", StringComparison.Ordinal) &&
      mainWindowSource.Contains("privacy.IsChecked == true", StringComparison.Ordinal) &&
      mainWindowSource.Contains("https://astatradon.online/terms/", StringComparison.Ordinal) &&
      mainWindowSource.Contains("https://astatradon.online/privacy/", StringComparison.Ordinal),
    "Desktop registration presents separate accessible legal consents and opens the official document URLs");
var communityClientSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "CommunityApiClient.cs"));
var communityEndpointsSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Server", "CommunityEndpoints.cs"));
Check(communityClientSource.Contains("RateSupportTicketAsync", StringComparison.Ordinal) &&
      communityClientSource.Contains("int? Rating=null", StringComparison.Ordinal) &&
      mainWindowSource.Contains("DesktopText.Get(\"Support.RatingTitle\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RateSupportTicketAsync(ticket.Id, score)", StringComparison.Ordinal),
    "Desktop ticket owner can rate a completed support ticket and read its saved rating");
Check(communityClientSource.Contains("const int maximumBytes=131072", StringComparison.Ordinal) &&
      communityClientSource.Contains("ReadAsStreamAsync(ct)", StringComparison.Ordinal) &&
      communityClientSource.Contains("X-Content-SHA256", StringComparison.Ordinal) &&
      communityClientSource.Contains("CryptographicOperations.FixedTimeEquals(actualHash,expectedHash)", StringComparison.Ordinal) &&
      communityClientSource.Contains("CryptographicOperations.ZeroMemory(content)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("finally{CryptographicOperations.ZeroMemory(content);}", StringComparison.Ordinal),
    "Desktop support attachment downloads are size-bounded, hash-verified, and clear the content buffer after use");
var forumWebsiteSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "sites", "astatradon", "src", "forum", "forum.js"));
Check(mainWindowSource.Contains("Параметры HTTPS · заголовки ответа", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сертификат TLS", StringComparison.Ordinal) &&
      mainWindowSource.Contains("DesktopText.Get(\"Support.ErrorPrefix\")", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("HTTPS configuration · response headers", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Support: " + '"', StringComparison.Ordinal),
    "Desktop HTTPS and Support status messages use Russian labels");
Check(communityClientSource.Contains("UpdateForumTopicAsync", StringComparison.Ordinal) &&
      communityClientSource.Contains("UpdateForumReplyAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Изменить тему", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Изменить ответ", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("UPDATE astatradon.forum_topics SET category=$3,title=$4,body=$5,tags=$6,updated_at=now() WHERE id=$1 AND author=$2 AND deleted_at IS NULL AND NOT locked", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("p.author=$3", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("edited_at=now()", StringComparison.Ordinal) &&
      forumWebsiteSource.Contains("async function editTopic", StringComparison.Ordinal) &&
      forumWebsiteSource.Contains("async function editPost", StringComparison.Ordinal) &&
      forumWebsiteSource.Contains("if(post.own&&!t.locked)", StringComparison.Ordinal),
    "Forum topic/reply editing is owner-only in Desktop, Website, and API and records edit timestamps");
var serverProgramSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Server", "Program.cs"));
Check(communityClientSource.Contains("ToggleMessageReactionAsync", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("AllowedMessageReactions.Contains(request.Emoji", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("CanRead(db,channel,actor.Value.Id,actorRole,ct)", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("bool_or(account=$3) AS reacted", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("bool_or(account=$5) AS reacted", StringComparison.Ordinal) &&
      serverProgramSource.Contains("PRIMARY KEY(message,account,emoji)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("m.Reactions?.FirstOrDefault", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (nexusSearchActive) await SearchMessages(nexusSearchQuery)", StringComparison.Ordinal),
    "Nexus reactions are authenticated, channel-authorized, deduplicated, aggregated, and displayed in Desktop");
Check(communityClientSource.Contains("bool IsClosed = false", StringComparison.Ordinal) &&
      mainWindowSource.Contains("c.IsClosed ? $\"🔒 {c.Title}\" : c.Title", StringComparison.Ordinal),
    "Desktop identifies closed Nexus channels supplied by the shared API");
Check(RoleCatalog.RussianName("CoOwner") == "Совладелец" &&
      RoleCatalog.RussianName("SuperAdministrator") == "Суперадминистратор" &&
      RoleCatalog.RussianName("SecurityOfficer") == "Специалист безопасности" &&
      RoleCatalog.RussianName("CommunityManager") == "Менеджер сообщества" &&
      RoleCatalog.RussianName("unknown-role") == "unknown-role",
    "Desktop role labels translate built-in roles and preserve unknown server values");
Check(AchievementDisplayText.Title("First Trace") == "Первый след" &&
      AchievementDisplayText.Title("Winter Learner") == "Зимний ученик" &&
      AchievementDisplayText.Title("Launch Cohort") == "Первая сотня аккаунтов" &&
      AchievementDisplayText.Title("First Week") == "Первая неделя" &&
      AchievementDisplayText.Title("unknown-title") == "unknown-title" &&
      AchievementDisplayText.Rarity("Legendary") == "Легендарная" &&
      AchievementDisplayText.Rarity("Hidden") == "Скрытая" &&
      AchievementDisplayText.Rarity("future-rarity") == "future-rarity" &&
      mainWindowSource.Contains("AchievementDisplayText.Title(badge.Title)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("recentAwards.Select(x => AchievementDisplayText.Title(x.Title))", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AchievementDisplayText.Rarity(badge.Rarity)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RoleCatalog.RussianName(m.Role)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RoleCatalog.RussianName(profile.Role)", StringComparison.Ordinal),
    "Desktop profile, Nexus, and achievement surfaces translate server display metadata without changing keys");
Check(HealthDisplayText.Component("Email Service") == "Почтовая служба" &&
      HealthDisplayText.Status("Operational") == "Работает" &&
      HealthDisplayText.Status("future-state") == "future-state" &&
      mainWindowSource.Contains("HealthDisplayText.Component(name)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("HealthDisplayText.Status(state)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("HealthDisplayText.Component(componentHistory.Key)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("HealthDisplayText.Status(x.State)", StringComparison.Ordinal),
    "Desktop System Status and health history translate known health labels and preserve unknown API values");
Check(RoadmapDisplayText.Status("In Development") == "В разработке" &&
      RoadmapDisplayText.Status("future-status") == "future-status" &&
      RoadmapDisplayText.Priority("High") == "Высокий" &&
      RoadmapDisplayText.Priority("future-priority") == "future-priority" &&
      RoadmapDisplayText.Category("Desktop") == "Настольное приложение" &&
      RoadmapDisplayText.Category("Tipes") == "Неизвестная категория" &&
      RoadmapDisplayText.IsValidCategory("Platform") &&
      !RoadmapDisplayText.IsValidCategory("Tipes") &&
      mainWindowSource.Contains("RoadmapDisplayText.Status(status)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RoadmapDisplayText.Category(category)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RoadmapDisplayText.Priority(priority)", StringComparison.Ordinal),
    "Desktop Roadmap translates known workflow values while preserving backend keys and future values");
Check(CommunityDisplayText.NewsCategory("Security Advisory") == "Предупреждение безопасности" &&
      CommunityDisplayText.NewsCategoryValue("Новые инструменты") == "New Tools" &&
      CommunityDisplayText.ForumCategory("Digital Forensics") == "Цифровая криминалистика" &&
      CommunityDisplayText.ForumCategoryValue("Красная команда") == "Red Team" &&
      CommunityDisplayText.TicketStatus("Waiting for User") == "Ожидает ответа" &&
      CommunityDisplayText.TicketStatusValue("Решено") == "Resolved" &&
      CommunityDisplayText.TicketCategory("Technical") == "Техническая проблема" &&
      CommunityDisplayText.TicketCategory("Appeal") == "Обжалование блокировки" &&
      CommunityDisplayText.TicketCategoryValue("Безопасность") == "Security" &&
      CommunityDisplayText.TicketPriority("Urgent") == "Срочный" &&
      CommunityDisplayText.Severity("Critical") == "Критический" &&
      CommunityDisplayText.NewsCategory("future-category") == "future-category" &&
      mainWindowSource.Contains("CommunityDisplayText.NewsCategory(n.Category)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CommunityDisplayText.ForumCategory(topic.Category)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CommunityDisplayText.TicketStatus(ticket.Status)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CommunityDisplayText.TicketCategory(ticket.Category)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CommunityDisplayText.TicketPriority(ticket.Priority)", StringComparison.Ordinal),
    "Desktop Community filters and content use Russian labels while retaining backend category, status, and priority values");
Check(mainWindowSource.Contains("api.GetCommunityRoleCatalogAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Tag = $\"role:{role.Key}\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetProfessionalStatusCatalogAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Tag = $\"status:{status.Key}\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Фильтр ролей и профессиональных статусов", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("AdminModerator", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("AdminGroup", StringComparison.Ordinal) &&
      File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "CommunityApiClient.cs"))
          .Contains("community/role-catalog", StringComparison.Ordinal),
    "Desktop Nexus role filters load the shared catalog and retain validated backend role keys");
Check(launcherSource.Contains("if (!inspect && !gatewayOnly) ClearLegacySession();", StringComparison.Ordinal) &&
      launcherSource.Contains("private static void ClearLegacySession()", StringComparison.Ordinal) &&
      !launcherSource.Contains("TryRestoreGatewaySessionAsync", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("SaveGatewaySessionAsync", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("TryRestoreGatewaySessionAsync", StringComparison.Ordinal),
    "Normal Windows launches clear legacy auth while diagnostic launch modes preserve it; no path saves or restores a session");
Check(launcherGatewaySource.Contains("AddField(loginPage, \"Электронная почта\"", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("AddField(registerPage, \"Электронная почта\"", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("AddField(recoveryPage, \"Электронная почта\"", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("Код TOTP или восстановления", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("AddField(loginPage, \"Email\"", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("recovery code", StringComparison.OrdinalIgnoreCase),
    "Gateway credential and MFA labels are Russian");
Check(launcherSource.Contains("ВАША БЕЗОПАСНОСТЬ. ВАШ КОНТРОЛЬ.", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("КАНАЛ: ЗАЩИЩЁН", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("СВЯЗЬ / СИГНАЛ", StringComparison.Ordinal) &&
      !launcherSource.Contains("YOUR SECURITY. YOUR CONTROL.", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("TRACE: SECURE", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("LINK / SIGNAL", StringComparison.Ordinal),
    "Visible Gateway brand and status captions are Russian");
var desktopMainWindowSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "MainWindow.cs"));
Check(desktopMainWindowSource.Contains("astatradon-local-evidence-manifest-v1", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("expectedSha256", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("Текущие файлы хранилища не открывались и не проверялись", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("hasVaultCopyReference", StringComparison.Ordinal) &&
      !desktopMainWindowSource.Contains("path = pathMatch.Groups[1].Value", StringComparison.Ordinal),
    "Local Evidence Vault manifest exports recorded metadata and hash without current verification or source path");
Check(desktopMainWindowSource.Contains("Prompt(\"Официальный email поддержки\"", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("Prompt(\"Официальный URL GitHub\"", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("Prompt(\"URL официального сайта\"", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("Prompt(\"Название платформы\"", StringComparison.Ordinal) &&
      !desktopMainWindowSource.Contains("Prompt(\"Support email\"", StringComparison.Ordinal),
    "Owner platform-contact prompts are Russian");
Check(desktopMainWindowSource.Contains("const string projectRepository = \"https://github.com/AstatRadon/AstatRadon\"", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("string.IsNullOrWhiteSpace(configuredUrl) ? projectRepository : configuredUrl", StringComparison.Ordinal) &&
      desktopMainWindowSource.Contains("uri.Host.Equals(\"github.com\", StringComparison.OrdinalIgnoreCase)", StringComparison.Ordinal),
    "Desktop GitHub page falls back to the verified project repository and opens only safe GitHub HTTPS links");
Check(launcherSource.Contains("localBackendAvailable", StringComparison.Ordinal) &&
      launcherSource.Contains("CheckPublicApi()", StringComparison.Ordinal) &&
      launcherSource.Contains("Environment.ExitCode=localChecksReady?0:1", StringComparison.Ordinal) &&
      launcherSource.Contains("localChecksReady=desktop && tools", StringComparison.Ordinal) &&
      launcherSource.Contains("new Uri(new Uri(PublicApi),\"health\")", StringComparison.Ordinal) &&
      launcherSource.Contains("if(localBackendAvailable)", StringComparison.Ordinal) &&
      launcherSource.Contains("Платформа недоступна. Локальные инструменты остаются доступными.", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("foreach($part in 'desktop')", StringComparison.Ordinal) &&
      (portableReleaseSource.Contains("--self-contained true", StringComparison.Ordinal) ||
       portableReleaseSource.Contains("'--self-contained','true'", StringComparison.Ordinal)) &&
      portableReleaseSource.Contains("Extension -ne '.pdb'", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("unexpectedly contains PDB symbols", StringComparison.Ordinal) &&
      startupBuildSource.Contains("--self-contained true", StringComparison.Ordinal) &&
      !portableReleaseSource.Contains("-r linux-x64", StringComparison.Ordinal),
    "Portable Desktop ships self-contained runtimes, reports API health separately, and validates local package integrity offline");
Check(launcherGatewaySource.Contains("Продолжить как гость · локальные инструменты", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("OpenDesktop(guestOffline: true)", StringComparison.Ordinal) &&
      launcherSource.Contains("ArgumentList.Add(\"--guest-offline\")", StringComparison.Ordinal) &&
      desktopAppSource.Contains("GuestOfflineLaunch = Environment.GetCommandLineArgs().Skip(1).Concat(", StringComparison.Ordinal) &&
      desktopAppSource.Contains("if (GuestOfflineLaunch) LoginHandoff.ClearPending()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (App.GuestOfflineLaunch)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("guestMode = true;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("page = \"Arsenal\";", StringComparison.Ordinal) &&
      mainWindowSource.Contains("workspace:offline-guest", StringComparison.Ordinal),
    "Gateway offers an explicit offline guest route that clears pending auth and opens local Arsenal without restoring an account session");
Check(portableReleaseSource.Contains("[string]$LauncherVersion=''", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("[AllowEmptyString()]", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("[ValidatePattern('^$|^[A-Za-z0-9-]+$')]", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("Sort-Object LastWriteTimeUtc -Descending", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("AstatRadon.runtimeconfig.json", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("No complete startup launcher release was found", StringComparison.Ordinal),
    "Portable release packaging auto-selects the newest complete launcher and rejects missing or incomplete launcher inputs before publishing");
Check(portableReleaseSource.Contains("[string]$BuildBaseOutputPath=''", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("-p:BaseOutputPath=$buildBase", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("BuildBaseOutputPath must not be inside the portable package directory.", StringComparison.Ordinal) &&
      portableReleaseSource.IndexOf("BuildBaseOutputPath must not be inside the portable package directory.", StringComparison.Ordinal) <
      portableReleaseSource.IndexOf("New-Item -ItemType Directory -Path $package", StringComparison.Ordinal),
    "Portable release packaging validates isolated build outputs before creating the package and rejects nested intermediates");
Check(desktopProjectSource.Contains("<Version>0.5.0</Version>", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("-p:Version=$Version", StringComparison.Ordinal),
    "Unstamped Desktop QA builds identify as 0.5.0 while release packaging supplies the selected release version");
Check(launcherGatewaySource.Contains("LoginHandoff.WriteAsync", StringComparison.Ordinal) &&
      shellSource.Contains("LoginHandoff.TakeAsync", StringComparison.Ordinal) &&
      handoffSource.Contains("ProtectedData.Protect", StringComparison.Ordinal) &&
      handoffSource.Contains("ProtectedData.Unprotect", StringComparison.Ordinal) &&
      handoffSource.Contains("MaximumAge", StringComparison.Ordinal) &&
      handoffSource.Contains("MaximumHandoffFileBytes = 1024 * 1024", StringComparison.Ordinal) &&
      handoffSource.Contains("BoundedFileReader.ReadAllBytesAsync(ClaimPath", StringComparison.Ordinal) &&
      handoffSource.Contains("ex is IOException or InvalidDataException", StringComparison.Ordinal) &&
      handoffSource.Contains("File.Move(PathName, ClaimPath, overwrite: false)", StringComparison.Ordinal) &&
      handoffSource.IndexOf("File.Delete(ClaimPath)", StringComparison.Ordinal) < handoffSource.IndexOf("ProtectedData.Unprotect", StringComparison.Ordinal),
    "Gateway transfers one short-lived DPAPI session that Desktop consumes once");
Check(launcherGatewaySource.Contains("gatewayVisible = true;", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("Text = \"AstatRadon · ASTAT Gateway\";", StringComparison.Ordinal),
    "Gateway window title reflects the active sign-in screen");
Check(launcherGatewaySource.Contains("AcceptButton = page == loginPage ? loginSubmit : page == registerPage ? registerSubmit : recoverySubmit;", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("loginSubmit = AddAction(loginPage", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("registerSubmit = AddAction(registerPage", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("recoverySubmit = AddAction(recoveryPage", StringComparison.Ordinal),
    "Gateway Enter key submits the active login, registration, or recovery form");
Check(launcherGatewaySource.Contains("string email = loginPage.Visible ? loginEmail.Text :", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("registerPage.Visible ? registerEmail.Text : recoveryEmail.Text;", StringComparison.Ordinal),
    "Gateway resend-confirmation uses the email from the active form");
Check(launcherGatewaySource.Contains("acceptTerms.AccessibleName = \"Согласие с условиями использования\";", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("acceptPrivacy.AccessibleName = \"Согласие с политикой конфиденциальности\";", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("acceptTerms.SetBounds(18, 324, 400, 26);", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("acceptPrivacy.SetBounds(18, 356, 400, 26);", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("legalDocuments.Text = \"Документы: Условия · Политика\";", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("legalDocuments.AccessibleName = \"Документы регистрации: условия использования и политика конфиденциальности\";", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("const string termsLabel = \"Условия\";", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("const string privacyLabel = \"Политика\";", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("legalDocuments.SetBounds(18, 386, 386, 22);", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("registerSubmit = AddAction(registerPage, \"Создать аккаунт\", 18, 420, RegisterFromGateway);", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("int height = registerPage.Visible ? 660", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("page == registerPage ? 474", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("acceptTerms.TabIndex = 11;", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("acceptPrivacy.TabIndex = 12;", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("legalDocuments.TabIndex = 13;", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("registerSubmit.TabIndex = 14;", StringComparison.Ordinal),
    "Gateway registration visibly separates and keyboard-orders both legal consents before the document links and submit action");
Check(launcherGatewaySource.Contains("input.AccessibleName = label;", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("input.AccessibleDescription = secret ?", StringComparison.Ordinal),
    "Gateway fields expose their labels and secure-input role to assistive technology");
Check(launcherGatewaySource.Contains("gatewayMessage.AccessibleName = \"Статус ASTAT Gateway\";", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("gatewayMessage.AccessibleRole = AccessibleRole.StatusBar;", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("gatewayMessage.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;", StringComparison.Ordinal),
    "Gateway authentication status is announced politely to assistive technology");
var gatewayTotpCapture = launcherGatewaySource.IndexOf("string totp = loginTotp.Text.Trim();", StringComparison.Ordinal);
var gatewayLoginTask = launcherGatewaySource.IndexOf("var authenticated = await Task.Run", StringComparison.Ordinal);
Check(gatewayTotpCapture >= 0 && gatewayTotpCapture < gatewayLoginTask &&
      launcherGatewaySource.Contains("TotpCode: totp", StringComparison.Ordinal),
    "Gateway captures TOTP on the UI thread before starting background login work");
Check(launcherGatewaySource.Contains("if (!ShouldRetainLoginPasswordForRetry(ex)) loginPassword.Clear();", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("loginTotp.Clear();", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("private static bool ShouldRetainLoginPasswordForRetry(Exception exception)", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("HttpStatusCode.BadGateway", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("HttpStatusCode.ServiceUnavailable", StringComparison.Ordinal) &&
      launcherGatewaySource.Contains("HttpStatusCode.GatewayTimeout", StringComparison.Ordinal),
    "Gateway keeps the password only for transient login failures and always clears one-time MFA codes");
Check(shellSource.Contains("GetSettingAsync(\"deviceTrustEnabled\") == \"true\"", StringComparison.Ordinal) &&
      shellSource.Contains("LoginTrustedDeviceAsync(trustVault)", StringComparison.Ordinal) &&
      shellSource.Contains("deviceTrustEnabled\", \"false\"", StringComparison.Ordinal) &&
      trustVaultSource.Contains("ProtectedData.Protect", StringComparison.Ordinal) &&
      trustVaultSource.Contains("DataProtectionScope.CurrentUser", StringComparison.Ordinal) &&
      trustVaultSource.Contains("HMACSHA256.HashData", StringComparison.Ordinal) &&
      accountClientSource.Contains("SignData(Encoding.UTF8.GetBytes(canonical)", StringComparison.Ordinal) &&
      shellSource.Contains("requestTrustedSecondFactor()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RestoreAccountAsync(PromptTrustedDeviceSecondFactorAsync)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("PromptTrustedDeviceSecondFactorAsync", StringComparison.Ordinal),
    "Trusted startup is explicit opt-in, uses DPAPI device proof, and prompts for MFA without storing the entered code");
var normalizedShellSource = shellSource.Replace("\r\n", "\n", StringComparison.Ordinal);
Check(normalizedShellSource.Contains("private async Task AuthenticateAndLoadProfileAsync(LoginRequest request)", StringComparison.Ordinal) &&
      normalizedShellSource.Contains("await account.LoginAsync(request);", StringComparison.Ordinal) &&
      normalizedShellSource.Contains("account.Restore(null);\n\t\t\tClearAuthenticatedUiState(\"Не удалось загрузить профиль. Войдите снова.\");\n\t\t\tawait vault.SaveAsync(null);", StringComparison.Ordinal) &&
      normalizedShellSource.Contains("AuthenticateAndLoadProfileAsync(new LoginRequest(Email, password))", StringComparison.Ordinal) &&
      !normalizedShellSource.Contains("await account.LoginAsync(new LoginRequest(Email, password));\n\t\t\tawait vault.SaveAsync(RememberMe ? account.Session : null);", StringComparison.Ordinal),
    "A login is cleared from memory and the device vault when profile loading fails after authentication");
Check(trustVaultSource.Contains("CngProvider.MicrosoftPlatformCryptoProvider", StringComparison.Ordinal) &&
      trustVaultSource.Contains("CngExportPolicies.None", StringComparison.Ordinal) &&
      trustVaultSource.Contains("OpenKey(DeviceCredential credential)", StringComparison.Ordinal) &&
      trustVaultSource.Contains("DeleteStoredTpmKey()", StringComparison.Ordinal) &&
      accountClientSource.Contains("vault.OpenKey(credential)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("storedCredential.TpmProtected", StringComparison.Ordinal),
    "Device Trust uses a non-exportable TPM key when available, DPAPI fallback otherwise, and removes local hardware keys on revoke");
Check(shellSource.Contains("catch (Exception ex) when (ex is CryptographicException or NotSupportedException)", StringComparison.Ordinal) &&
      shellSource.Contains("Ключ доверенного устройства недоступен. Автоматический вход отключён", StringComparison.Ordinal) &&
      shellSource.Contains("await store.SetSettingAsync(\"deviceTrustEnabled\", \"false\")", StringComparison.Ordinal),
    "Unavailable or migrated hardware keys clear Device Trust and return startup to password sign-in");
Check(mainWindowSource.Contains("ui:navigation-collapsed", StringComparison.Ordinal) &&
      mainWindowSource.Contains("VerticalScrollBarVisibility = ScrollBarVisibility.Auto", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(navigationToggle", StringComparison.Ordinal) &&
      mainWindowSource.Contains("NavigationGlyph", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (shellRail is not null) shellRail.Visibility", StringComparison.Ordinal),
    "Desktop navigation scrolls, collapses persistently, exposes accessible names, and retains role-gated items");
Check(mainWindowSource.Contains("await sessionVault.SaveAsync(null)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await account.RevokeTrustedDeviceAsync(item.DeviceId,password);if((await deviceTrustVault.LoadAsync())?.DeviceId==item.DeviceId){deviceTrustVault.Delete();await sessionVault.SaveAsync(null);await local.SetSettingAsync(\"deviceTrustEnabled\",\"false\");}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await account.RevokeAllTrustedDevicesAsync(password);deviceTrustVault.Delete();await sessionVault.SaveAsync(null);await local.SetSettingAsync(\"deviceTrustEnabled\",\"false\");", StringComparison.Ordinal),
    "Revoking Device Trust also clears any persisted refresh session before password sign-in is required");
Check(mainWindowSource.Contains("UseSystemFocusVisuals = true", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(b, text)", StringComparison.Ordinal),
    "Common Desktop buttons keep the native keyboard focus indicator and expose their Russian labels to assistive technology");
Check(mainWindowSource.Contains("TextControlBackgroundFocused", StringComparison.Ordinal) &&
      mainWindowSource.Contains("TextControlForegroundFocused", StringComparison.Ordinal) &&
      mainWindowSource.Contains("TextControlPlaceholderForegroundFocused", StringComparison.Ordinal),
    "Focused Desktop text inputs retain readable dark-theme surfaces, text, and placeholders");
Check(mainWindowSource.Contains("editor.Resources[\"TextControlBackgroundFocused\"]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("editor.Resources[\"TextControlForegroundFocused\"]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("editor.Resources[\"TextControlBorderBrushFocused\"]", StringComparison.Ordinal),
    "Profile editor popup inputs carry focused-state resources in their own popup tree");
Check(mainWindowSource.Contains("AutomationProperties.SetName(modes, \"Режим ASTAT Gateway\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(username, \"Имя пользователя\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(email, \"Электронная почта\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("email.Loaded += (_, _) => DispatcherQueue.TryEnqueue(() =>", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (email.XamlRoot is not null && email.Visibility == Visibility.Visible)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("email.Focus(FocusState.Keyboard);", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(password, \"Пароль\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(visiblePassword, \"Пароль\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(confirm, \"Повторите пароль\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(action, actionText)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetLiveSetting(status, Microsoft.UI.Xaml.Automation.Peers.AutomationLiveSetting.Polite)", StringComparison.Ordinal),
    "Gateway inputs have explicit spoken labels, the action label tracks its mode, and application status is politely announced");
Check(mainWindowSource.Contains("var categoryCards = new ResponsiveWrapPanel { Spacing = 8, MinimumItemWidth = 185, MaximumItemWidth = 220", StringComparison.Ordinal) &&
      mainWindowSource.Contains("categoryButton.Content = new TextBlock { Text = item.Label, FontSize = 13, TextWrapping = TextWrapping.Wrap", StringComparison.Ordinal),
    "Arsenal category buttons keep long Russian labels readable at wide and compact window sizes");
Check(mainWindowSource.Contains("AutomationProperties.SetName(category, \"Категория инструментов\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(tool, \"Выбранный инструмент\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(viewFilter, \"Фильтр отображения инструментов\")", StringComparison.Ordinal),
    "Arsenal category, tool, and view filters expose descriptive screen-reader names");
Check(ShellLayoutPolicy.ShouldShowContextPane(1280, gatewayScreen: false) &&
      !ShellLayoutPolicy.ShouldShowContextPane(1279.99, gatewayScreen: false) &&
      !ShellLayoutPolicy.ShouldShowContextPane(1280, gatewayScreen: true) &&
      !ShellLayoutPolicy.ShouldShowContextPane(double.NaN, gatewayScreen: false) &&
      !ShellLayoutPolicy.ShouldShowContextPane(double.PositiveInfinity, gatewayScreen: false),
    "Desktop context pane layout follows the exact responsive breakpoint and safely handles gateway and non-finite widths");
Check(ShellLayoutPolicy.MinimumWindowWidthDip == 760 &&
      ShellLayoutPolicy.ResolveMinimumWidthPixels(1) == 760 &&
      ShellLayoutPolicy.ResolveMinimumWidthPixels(1.5) == 1140 &&
      ShellLayoutPolicy.ResolveMinimumWidthPixels(double.NaN) == 760 &&
      ShellLayoutPolicy.ResolveMinimumWidthPixels(0) == 760,
    "Desktop minimum window width is DPI-aware and handles invalid display scales safely");
Check(mainWindowSource.Contains("ShellLayoutPolicy.ShouldShowContextPane(windowWidth, gatewayScreen)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ApplyMinimumWindowWidth()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("presenter.PreferredMinimumWidth = ShellLayoutPolicy.ResolveMinimumWidthPixels(scale)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ApplyResponsiveShellLayout(root.ActualWidth)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("root.SizeChanged += (_, args) => ApplyResponsiveShellLayout(args.NewSize.Width)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var gatewayScreen = !vm.HasProfileAccount && !guestMode;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ApplyResponsiveShellLayout(shellRoot.ActualWidth)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("shellContextColumn.Width = new GridLength(showContext ? 236 : 0)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("shellContext.Visibility = showContext ? Visibility.Visible : Visibility.Collapsed", StringComparison.Ordinal),
    "Desktop reclaims the context pane below 1280 effective pixels during resize and page navigation, and keeps it hidden on Gateway");
Check(mainWindowSource.Contains("AppWindow.Changed += (_, args)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("args.DidSizeChange", StringComparison.Ordinal) &&
      mainWindowSource.Contains("TimeSpan.FromMilliseconds(700)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ui:window-width-dip", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ui:window-height-dip", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (widthDip < ShellLayoutPolicy.MinimumWindowWidthDip || heightDip < 480) return;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RasterizationScale", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ui:remember-window-size", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AddWindowSizePreferenceAsync", StringComparison.Ordinal),
    "Desktop window size preference persists debounced DIP dimensions and restores within the active display bounds");
Check(mainWindowSource.Contains("private ScrollViewer? bodyScrollViewer", StringComparison.Ordinal) &&
      mainWindowSource.Contains("bodyScrollViewer = new ScrollViewer", StringComparison.Ordinal) &&
      mainWindowSource.Contains("!string.Equals(lastRenderedPage, page, StringComparison.Ordinal) || lastRenderedGatewayScreen != gatewayScreen", StringComparison.Ordinal) &&
      mainWindowSource.Contains("bodyScrollViewer?.ChangeView(null, 0, null, true)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("lastRenderedGatewayScreen = gatewayScreen", StringComparison.Ordinal),
    "Desktop resets shared page scrolling on route or Gateway-mode changes, so returning to sign-in starts at the top");
Check(mainWindowSource.Contains("GetSettingAsync(\"ui:reduced-motion\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SetSettingAsync(\"ui:reduced-motion\", enabled.ToString())", StringComparison.Ordinal) &&
      mainWindowSource.Contains("IsChecked = reducedMotion", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (gatewayScreen && !reducedMotion)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("constellationTimer.Stop()", StringComparison.Ordinal),
    "Desktop reduced-motion preference persists and stops Gateway animation");
Check(mainWindowSource.Contains("GetBlackOperationsAssetMaterialsAsync(operation.Id, surfaceAssetId, beforeTime, beforeId)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Материалы актива", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Загрузить ещё", StringComparison.Ordinal),
    "Attack Surface loads linked materials by asset with pagination");
Check(mainWindowSource.Contains("(\"NavigationGroup.Workspace\", [\"Workspace\", \"Arsenal\", \"Investigations\", \"Intelligence Map\", \"BLACK OPS\"])", StringComparison.Ordinal) &&
      mainWindowSource.Contains("blackOperationsEnabled && vm.HasProfileAccount ? Visibility.Visible : Visibility.Collapsed", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildBlackOperationsWorkspaceAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CreateBlackOperationsAsync(new BlackOperationsCreateRequest", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsSelfAccessAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("SetBlackOperationsStatusAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsHistoryAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsMembersAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("AssignBlackOperationsMemberAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsMaterialsAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsMaterialCustodyAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsMaterialCommentsAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("AddBlackOperationsMaterialCommentAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackVaultKeyUsageAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("RekeyBlackOperationsMaterialFileAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsTasksAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("CreateBlackOperationsReportVersionAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsReportVersionsAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("SetBlackOperationsTaskAssigneeAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("SetBlackOperationsTaskDueDateAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("CreateBlackOperationsTaskAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsMatrixAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var displayedEntities = entities.Take(60).ToArray()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ClassificationColor(EntityText(link, \"classification\"))", StringComparison.Ordinal) &&
      mainWindowSource.Contains("void FocusGraph(Guid? selected)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var workflowGraph = new Canvas", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var dependencies = graphTasks.ToDictionary", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Nearby(focus).Take(60)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Центр графа задач", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Предпосылки в графе", StringComparison.Ordinal) &&
      mainWindowSource.Contains("FocusGraph(EntityId(entity))", StringComparison.Ordinal) &&
      mainWindowSource.Contains("FocusGraph(null)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Источники узлов · {fromSource} / {toSource}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("foreach (var side in new[] { -1d, 1d })", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Выберите узел графа для просмотра деталей.", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(nodeButton", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsSurfaceAssetsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Показать историю действий", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сформировать отчёт операции…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить серверную версию", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История серверных версий отчёта", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История загружается по 20 серверных версий", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Загрузить предыдущие версии", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetOlderBlackOperationsReportVersionsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Просмотреть версию {versionNumber}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Просмотреть версию {versionNumber}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("preview.Visibility = preview.Visibility == Visibility.Visible", StringComparison.Ordinal) &&
      mainWindowSource.Contains("не является сертифицированным хранением доказательств", StringComparison.Ordinal) &&
      mainWindowSource.Contains("## Материалы и источники", StringComparison.Ordinal) &&
      mainWindowSource.Contains("[MATERIAL {materialReference}]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("[TASK {taskReference}]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("[ENTITY {entityReference}]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("[ASSET {assetReference}]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("[APPROVAL {approvalReference}]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("[EVENT {eventReference}]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Ссылайтесь на [MATERIAL ID], [TASK ID], [ENTITY ID], [ASSET ID], [APPROVAL ID] или [EVENT ID]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var knownCitations = new HashSet<string>(StringComparer.OrdinalIgnoreCase)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ReportCitationValidator.Validate(", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Эти ссылки отсутствуют в выгрузке или имеют неверный формат", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Проверить цепочку хранения", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Экспортировать цепочку хранения JSON", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Экспортировать временную шкалу JSON", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ForensicTimelineImport.Export(events.Select", StringComparison.Ordinal) &&
      forensicTimelineSource.Contains("eventTimeAsEntered = item.EventTime", StringComparison.Ordinal) &&
      forensicTimelineSource.Contains("noteSavedAtUtc = item.NoteSavedAtUtc", StringComparison.Ordinal) &&
      forensicTimelineSource.Contains("not independently verified", StringComparison.Ordinal) &&
      mainWindowSource.Contains("serverReportedVerified = verified", StringComparison.Ordinal) &&
      mainWindowSource.Contains("This export is not digitally signed by the server", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Использование ключей Black Vault", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Исправить описание / оценку", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История ревизий", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetBlackOperationsSurfaceAssetRevisionsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ReviseBlackOperationsSurfaceAssetAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Добавить DNS-наблюдение в инвентарь как зацепку", StringComparison.Ordinal) &&
      mainWindowSource.Contains("lastScopedDnsLookup = (lookup, scopedDomain, dnsType)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BlackOperationsSurfaceAssetCreateRequest(\"domain\", observation.Domain, details, observation.Domain, \"lead\", 2", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Зацепка о записи DNS; не подтверждает владельца", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить выбранное имя в инвентарь", StringComparison.Ordinal) &&
      mainWindowSource.Contains("selectedCt.ScopeDomain", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"lead\", 2, sourceReference", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Проверить PTR для IP из scope", StringComparison.Ordinal) &&
      accountClientSource.Contains("LookupBlackOperationsScopedPtrAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("предыдущие значения и автор изменения остались в истории", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Переупаковать под активный ключ", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Проверить точный CPE через NVD", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить как гипотезу", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LookupBlackOperationsSurfaceCpeAsync(operation.Id, surfaceAssetId, cpe)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Внешние запросы NVD, FIRST EPSS и CISA", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Причина переупаковки ключа", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetBlackOperationsMaterialCustodyAsync(operation.Id, reportMaterialId)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Обсуждение материала", StringComparison.Ordinal) &&
      mainWindowSource.Contains("история неизменяема", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Цепочка хранения SHA-256:", StringComparison.Ordinal) &&
      mainWindowSource.Contains("срок UTC:", StringComparison.Ordinal) &&
      mainWindowSource.Contains("## Состав команды на момент экспорта", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var reportMembers = await ReadSection(\"members\", () => account.GetBlackOperationsMembersAsync(operation.Id), emptyPage)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("## Матрица связей", StringComparison.Ordinal) &&
      mainWindowSource.Contains("EntityReference(item, \"fromEntity\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("## Ручной инвентарь поверхности атаки", StringComparison.Ordinal) &&
      mainWindowSource.Contains("## Выводы аналитика", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Аналитическая часть отчёта", StringComparison.Ordinal) &&
      mainWindowSource.Contains("history.AsEnumerable().Reverse()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetBlackOperationsHistoryAsync(operation.Id, cursor)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История показана в хронологическом порядке", StringComparison.Ordinal) &&
      mainWindowSource.Contains("## Ограничения", StringComparison.Ordinal) &&
      mainWindowSource.Contains("сервер не проверяет документ разрешения", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Назначить участника", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Приоритет задачи", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Срок (необязательно, UTC)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить срок", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить исполнителя", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Предпосылка: задача должна быть завершена первой", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Добавить предпосылку", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Выполнять после:", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AddBlackOperationsTaskDependencyAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("canAssign", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Ответственный", StringComparison.Ordinal) &&
      mainWindowSource.Contains("new BlackOperationsTaskCreateRequest(taskTitle.Text.Trim(), taskDescription.Text.Trim(), priorityValue, assignedTo, dueAt)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить статус", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Указанная область и основание сохраняются для журнала, но сами по себе не подтверждают разрешение", StringComparison.Ordinal) &&
      mainWindowSource.Contains("(\"NavigationGroup.Community\", [\"Nexus\", \"Forum\", \"Dispatch\"])", StringComparison.Ordinal) &&
      mainWindowSource.Contains("(\"NavigationGroup.Account\", [\"Identity\", \"Security\", \"Account Security\", \"Plans\", \"Support\"])", StringComparison.Ordinal) &&
      mainWindowSource.Contains("(\"NavigationGroup.System\", [\"Releases\", \"GitHub\", \"Roadmap\", \"System Status\", \"Settings\", \"Local Storage\", \"API Integrations\", \"Release Management\"])", StringComparison.Ordinal) &&
      mainWindowSource.Contains("(\"NavigationGroup.Admin\", [\"Admin Overview\", \"Users\", \"Roles & Permissions\", \"BLACK OPS Access\", \"Professional Statuses\", \"Security Policies\", \"Community Settings\", \"Moderation\", \"Audit Logs\", \"Platform Admin\", \"Official Contacts\"])", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case \"Доступ BLACK OPS\": if (RequireAccount() && vm.IsOwner) _ = Run(BuildBlackOperationsAccessAsync); break;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SetBlackOperationsAccessAsync(user.AccountId, !enabled", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsAccessAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetBlackOperationsAccessHistoryAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("JsonContent.Create(new { accountId, enabled, reason, reauthPassword, reauthTotpCode })", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"Безопасность аккаунта\" => new[] { \"Безопасность\", \"Доверенные устройства\", \"Активные сессии\", \"Уведомления\" }") &&
      mainWindowSource.Contains("\"Интеграции API\" => new[] { \"Сеть\", \"API-ключи\" }") &&
      mainWindowSource.Contains("\"Официальные контакты\" => new[] { \"Официальные контакты\" }") &&
      mainWindowSource.Contains("GetAdminSecurityPoliciesAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("snapshot.AuthenticationRequestsPerMinute", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case \"Политики безопасности\": if (RequireAccount()) _ = Run(BuildAdminSecurityPoliciesAsync); break;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case \"Управление платформой\": if (RequireAccount() && vm.IsOwner) _ = Run(BuildPlatformAdminAsync); break;", StringComparison.Ordinal),
    "Desktop navigation groups profile/support under account and updates/GitHub under system while preserving community and gated administration");
Check(mainWindowSource.Contains("new MenuFlyout()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Text = \"Мой профиль\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Text = \"Безопасность аккаунта\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Text = \"История входов\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.LogoutCommand.ExecuteAsync(null)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("accountIdentity.IsEnabled = vm.HasProfileAccount", StringComparison.Ordinal),
    "Desktop account menu exposes profile, security, login history, and server-backed sign-out only when signed in");
Check(mainWindowSource.Contains("\"Nexus\" => DesktopText.Get(\"Navigation.Nexus\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("private static string NavigationLabel(string item)", StringComparison.Ordinal),
    "Desktop preserves Nexus as the branded name in localized navigation");
var logoutUiStart = mainWindowSource.IndexOf("await vm.LogoutCommand.ExecuteAsync(null);", StringComparison.Ordinal);
var logoutFinally = mainWindowSource.IndexOf("finally", logoutUiStart, StringComparison.Ordinal);
var guestModeReset = mainWindowSource.IndexOf("guestMode = false;", logoutFinally, StringComparison.Ordinal);
var logoutOverview = mainWindowSource.IndexOf("page = \"Обзор\";", logoutUiStart, StringComparison.Ordinal);
var logoutRender = mainWindowSource.IndexOf("RenderPage();", logoutFinally, StringComparison.Ordinal);
Check(logoutUiStart >= 0 && logoutFinally > logoutUiStart && guestModeReset > logoutFinally &&
        logoutOverview > guestModeReset && logoutRender > logoutOverview &&
        mainWindowSource.Contains("await OnUiThreadAsync(() =>", StringComparison.Ordinal) &&
        mainWindowSource.Contains("vm.SetUiDispatcher(DispatcherQueue)", StringComparison.Ordinal) &&
        mainWindowSource.Contains("private readonly Grid bodyHost = new();", StringComparison.Ordinal) &&
        mainWindowSource.Contains("Grid.SetColumn(body, gatewayScreen ? 1 : 0);", StringComparison.Ordinal) &&
        mainWindowSource.Contains("Grid.SetColumnSpan(body, gatewayScreen ? 1 : 3);", StringComparison.Ordinal) &&
        !mainWindowSource.Contains("body.HorizontalAlignment = gatewayScreen", StringComparison.Ordinal),
    "Logout always rebuilds the centered Gateway view without mutating its WinUI alignment");
var logoutMethodStart = shellSource.IndexOf("private Task LogoutAsync()", StringComparison.Ordinal);
var logoutMethodEnd = shellSource.IndexOf("private Task GenerateAsync()", logoutMethodStart, StringComparison.Ordinal);
var logoutMethod = logoutMethodStart >= 0 && logoutMethodEnd > logoutMethodStart
    ? shellSource[logoutMethodStart..logoutMethodEnd]
    : "";
Check(logoutMethod.Contains("finally", StringComparison.Ordinal) &&
      logoutMethod.Contains("account.Restore(null)", StringComparison.Ordinal) &&
      logoutMethod.Contains("try { await vault.SaveAsync(null); }", StringComparison.Ordinal) &&
      logoutMethod.Contains("finally { await OnUiThreadAsync(() => ClearAuthenticatedUiState(", StringComparison.Ordinal) &&
      logoutMethod.Contains("await vault.SaveAsync(null)", StringComparison.Ordinal) &&
      logoutMethod.Contains("HasProfileAccount = false", StringComparison.Ordinal) &&
      logoutMethod.Contains("CanManageRoles = false", StringComparison.Ordinal) &&
      logoutMethod.Contains("ModerationWarnings.Clear()", StringComparison.Ordinal) &&
      logoutMethod.Contains("сервер не подтвердил отзыв сессии", StringComparison.Ordinal),
    "Desktop logout clears local credentials and user-scoped state even when server revocation fails");
Check(mainWindowSource.Contains("BuildAdminOverviewAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildAdminUsersAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildAdminRolesAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildAdminAuditAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("UpdateAdminNavigationVisibility", StringComparison.Ordinal) &&
      accountClientSource.Contains("AdminOverviewAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("AdminAuditAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetRoleCatalogAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("CreateRoleAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("UpdateRoleAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("DeleteRoleAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetRoleHistoryAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Создание и настройка пользовательской роли", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Разрешения", StringComparison.Ordinal),
    "Desktop administrative role UI loads, creates, edits, assigns, deletes, and audits server-backed roles");
var adminOverviewStart = mainWindowSource.IndexOf("private async Task BuildAdminOverviewAsync()", StringComparison.Ordinal);
var adminOverviewEnd = mainWindowSource.IndexOf("private async Task BuildAdminUsersAsync()", adminOverviewStart, StringComparison.Ordinal);
var adminOverviewUi = adminOverviewStart >= 0 && adminOverviewEnd > adminOverviewStart
    ? mainWindowSource[adminOverviewStart..adminOverviewEnd]
    : "";
Check(adminOverviewUi.Contains("if (!vm.CanManageUsers)", StringComparison.Ordinal) &&
      !adminOverviewUi.Contains("if (!vm.CanModerateCommunity)", StringComparison.Ordinal) &&
      adminOverviewUi.Contains("openReports", StringComparison.Ordinal) &&
      adminOverviewUi.Contains("openSupportTickets", StringComparison.Ordinal) &&
      adminOverviewUi.Contains("activeModerationCases", StringComparison.Ordinal) &&
      adminOverviewUi.Contains("GetPublicSystemHealthAsync", StringComparison.Ordinal) &&
      adminOverviewUi.Contains("vm.CanViewAuditLogs", StringComparison.Ordinal),
    "Desktop Command Center follows its API permission and shows live queue, service-health, and authorized audit data");
var adminUsersStart = mainWindowSource.IndexOf("private async Task BuildAdminUsersAsync()", StringComparison.Ordinal);
var adminUsersEnd = mainWindowSource.IndexOf("private async Task BuildProfessionalStatusesAsync()", adminUsersStart, StringComparison.Ordinal);
var adminUsersUi = adminUsersStart >= 0 && adminUsersEnd > adminUsersStart ? mainWindowSource[adminUsersStart..adminUsersEnd] : "";
Check(adminUsersUi.Contains("SearchAdminUsersAsync", StringComparison.Ordinal) &&
      adminUsersUi.Contains("statePicker", StringComparison.Ordinal) &&
      adminUsersUi.Contains("rolePicker", StringComparison.Ordinal) &&
      adminUsersUi.Contains("sortPicker", StringComparison.Ordinal) &&
      adminUsersUi.Contains("pageSizePicker", StringComparison.Ordinal) &&
      adminUsersUi.Contains("previousButton.IsEnabled", StringComparison.Ordinal) &&
      adminUsersUi.Contains("nextButton.IsEnabled", StringComparison.Ordinal) &&
      adminUsersUi.Contains("ПОЛЬЗОВАТЕЛЬ / ASTAT ID", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetAdminRoleHierarchyAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("SearchAdminUsersAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("&state=", StringComparison.Ordinal) &&
      accountClientSource.Contains("&sort=", StringComparison.Ordinal) &&
      accountClientSource.Contains("&direction=", StringComparison.Ordinal) &&
      accountClientSource.Contains("&role=", StringComparison.Ordinal) &&
      accountClientSource.Contains("X-Total-Count", StringComparison.Ordinal) &&
      accountClientSource.Contains("X-Current-Page", StringComparison.Ordinal),
    "Desktop user directory uses server-backed role/state filters, sorting, page size, and bounded pagination totals");
Check(mainWindowSource.Contains("Открыть карточку администратора", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetAdminUserDetailsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetAdminUserNotesAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AddAdminUserNoteAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("account/admin/users/{accountId:D}/detail", StringComparison.Ordinal) &&
      accountClientSource.Contains("account/admin/users/{accountId:D}/notes", StringComparison.Ordinal),
    "Native Desktop admin user cards show server-scoped session and audit details and support private admin notes");
Check(mainWindowSource.Contains("data.Total / (double)data.PageSize", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Изменение роли", StringComparison.Ordinal) &&
      accountClientSource.Contains("account/admin/audit?page=", StringComparison.Ordinal) &&
      accountClientSource.Contains("X-Total-Count", StringComparison.Ordinal),
    "Native Desktop Audit Center searches, filters, and pages through authorized server results");
var moderationUiStart = mainWindowSource.IndexOf("private async Task BuildUserModerationAsync()", StringComparison.Ordinal);
var moderationUiEnd = mainWindowSource.IndexOf("private async Task BuildAcademyAsync()", moderationUiStart, StringComparison.Ordinal);
var moderationUi = moderationUiStart >= 0 && moderationUiEnd > moderationUiStart
    ? mainWindowSource[moderationUiStart..moderationUiEnd]
    : "";
Check(moderationUi.Contains("account.GetRoleCatalogAsync()", StringComparison.Ordinal) &&
      moderationUi.Contains("assignable.ValueKind == JsonValueKind.True", StringComparison.Ordinal) &&
      moderationUi.Contains("Выберите роль из серверного каталога.", StringComparison.Ordinal) &&
      !moderationUi.Contains("new[]{\"Admin\",\"Moderator\",\"Analyst\",\"Member\",\"Guest\"}", StringComparison.Ordinal),
    "Desktop moderation assigns only currently assignable roles from the server catalog");
Check(mainWindowSource.Contains("BuildProfessionalStatusesAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Professional Statuses", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.CanManageProfessionalStatuses", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Основание должно содержать от 3 до 500 символов", StringComparison.Ordinal) &&
      accountClientSource.Contains("SearchProfessionalStatusUsersAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("AssignProfessionalStatusAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetProfessionalStatusHistoryAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("CreateProfessionalStatusAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("UpdateProfessionalStatusAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("DeleteProfessionalStatusAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("GetProfessionalStatusCatalogHistoryAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Создать или изменить пользовательский статус", StringComparison.Ordinal) &&
      mainWindowSource.Contains("системные статусы защищены", StringComparison.Ordinal),
    "Desktop professional-status UI is capability-gated and supports audited custom catalog CRUD, assignment, and history");
Check(mainWindowSource.Contains("Текущий план аккаунта", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.AccountPlan", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.CanManageSupport", StringComparison.Ordinal) &&
      mainWindowSource.Contains("не показываются вымышленные цены", StringComparison.Ordinal) &&
      shellSource.Contains("AccountPlan = p.Plan", StringComparison.Ordinal),
    "Plans page shows the server-backed current plan and account capabilities without fake pricing");
Check(mainWindowSource.Contains("private async Task ShowProfile(string username)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("PrimaryButtonText = \"Открыть полный профиль\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("profile.FeaturedAchievements.Contains", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetProfileAsync(username)", StringComparison.Ordinal),
    "Desktop opens compact profile cards with authorized public details and a full-profile action");
Check(mainWindowSource.Contains("BuildIdentitySkeleton", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Загружаем профиль…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SetName(loadingText, \"Загрузка профиля\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("IsCurrentIdentityRender(generation)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("body.Children.Remove(loading)", StringComparison.Ordinal),
    "Identity shows an accessible loading state and ignores stale profile responses after navigation");
Check(mainWindowSource.Contains("featuredControls", StringComparison.Ordinal) &&
      mainWindowSource.Contains("featuredAchievements", StringComparison.Ordinal) &&
      communityClientSource.Contains("FeaturedAchievements", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("featured_achievements", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("earnedCodes.Contains", StringComparison.Ordinal),
    "Profile owners can select up to three earned public badges and the API filters selections against earned state");
Check(mainWindowSource.Contains("customLinks.Text.Split", StringComparison.Ordinal) &&
      mainWindowSource.Contains("new HyperlinkButton", StringComparison.Ordinal) &&
      communityClientSource.Contains("string[]? CustomLinks", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("SafePublicLink", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("show(\"customLinks\")", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("custom_links=COALESCE", StringComparison.Ordinal),
    "Profile links are owner-editable, HTTPS-only, privacy-gated, and preserved for older clients");
Check(mainWindowSource.Contains("[\"displayName\"] = new() { Content = DesktopText.Get(\"Profile.DisplayName\"), IsChecked = visibility.GetValueOrDefault(\"displayName\", true) }", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("displayName=optional(4,\"displayName\")", StringComparison.Ordinal),
    "Profile owners can hide their optional display name while legacy profiles keep their current public visibility");
Check(mainWindowSource.Contains("p.CourseCount is int courseCount", StringComparison.Ordinal) &&
      mainWindowSource.Contains("p.CtfCount is int ctfCount", StringComparison.Ordinal) &&
      communityClientSource.Contains("int? CourseCount", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("academy_completions WHERE account=$1", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("academy_ctf_completions WHERE account=$1", StringComparison.Ordinal),
    "Public Identity shows server-backed Academy and CTF progress only under activity privacy");
var serverSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Server", "Program.cs"));
var profileResponseSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Models", "ProfileResponse.cs"));
Check(serverSource.Contains("new AccountCapabilities(", StringComparison.Ordinal) &&
      serverSource.Contains("CanManageAcademy: await RolePermissions.HasAsync", StringComparison.Ordinal) &&
      serverSource.Contains("CanManageCommunitySettings: await RolePermissions.HasAsync", StringComparison.Ordinal) &&
      profileResponseSource.Contains("bool CanManageAcademy = false", StringComparison.Ordinal) &&
      profileResponseSource.Contains("bool CanManageCommunitySettings = false", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetAdminChannelPoliciesAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("UpdateChannelPolicyAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CanManageCommunitySettings != true", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanModerateCommunity == true", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanManageRoles == true", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanManageUsers == true", StringComparison.Ordinal) &&
      shellSource.Contains("capabilities?.CanViewAuditLogs == true", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.CanManageUsers", StringComparison.Ordinal) &&
      mainWindowSource.Contains("vm.CanViewAuditLogs", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("ProfileRoleName.Contains(\"модератор\"", StringComparison.Ordinal),
    "Administrative navigation and controls use server-computed capabilities and fail closed without them");
Check(communityEndpointsSource.Contains("PlatformPermission.PublishNews", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("PlatformPermission.ManageAcademy", StringComparison.Ordinal),
    "News and Academy administration use their server permission keys");
var globalSearchMethodStart = mainWindowSource.IndexOf("private async Task OpenGlobalSearchAsync()", StringComparison.Ordinal);
var globalSearchMethodEnd = mainWindowSource.IndexOf("private void BuildNexus()", globalSearchMethodStart, StringComparison.Ordinal);
var globalSearchMethodSource = globalSearchMethodStart >= 0 && globalSearchMethodEnd > globalSearchMethodStart
    ? mainWindowSource[globalSearchMethodStart..globalSearchMethodEnd]
    : "";
var globalSearchAuthGuard = globalSearchMethodSource.IndexOf("if (vm.HasProfileAccount)", StringComparison.Ordinal);
var globalSearchForumSearch = globalSearchMethodSource.IndexOf("api.GetForumTopicsAsync(term)", StringComparison.Ordinal);
Check(mainWindowSource.Contains("OpenGlobalSearchAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(query, \"Общий поиск по доступным разделам и локальным заметкам\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("dialog.Opened += (_, _) => query.Focus(FocusState.Programmatic)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("query.KeyDown += (_, args)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("args.Key != Windows.System.VirtualKey.Enter", StringComparison.Ordinal) &&
      mainWindowSource.Contains("_ = Run(SearchAsync)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("MaxLength = 100", StringComparison.Ordinal) &&
      mainWindowSource.Contains("term.Length is < 2 or > 100", StringComparison.Ordinal) &&
      globalSearchAuthGuard >= 0 && globalSearchAuthGuard < globalSearchForumSearch &&
      globalSearchMethodSource.Contains("Войдите, чтобы искать по форуму, Nexus и новостям.", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetForumTopicsAsync(term)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.SearchMessagesAsync(term)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetNewsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("store.SearchNotesAsync(term)", StringComparison.Ordinal) &&
      globalSearchMethodSource.Contains("hits.Take(60)", StringComparison.Ordinal) &&
      globalSearchMethodSource.Contains("Показано 60 из {hits.Count} результатов.", StringComparison.Ordinal) &&
      globalSearchMethodSource.Contains("pendingAcademyCourseId = courseId", StringComparison.Ordinal) &&
      mainWindowSource.Contains("string.Equals(pendingAcademyCourseId, courseId, StringComparison.Ordinal)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await OpenAcademyCourseAsync(course, courseId, completed, serverCompleted, local)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("button.Visibility != Visibility.Visible", StringComparison.Ordinal) &&
      mainWindowSource.Contains("hits.Add(new(\"Раздел\"", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("channel=rd.GetString(11)", StringComparison.Ordinal),
    "Global search covers visible navigation and real authorized API/local sources without exposing hidden admin pages");
Check(mainWindowSource.Contains("PlaceholderText = \"Поиск в Nexus (2–100 символов)\", MaxLength = 100", StringComparison.Ordinal) &&
      mainWindowSource.Contains("PlaceholderText=\"Поиск по темам (до 100 символов)\",MaxLength=100", StringComparison.Ordinal) &&
      mainWindowSource.Contains("query.Length is > 0 and < 2", StringComparison.Ordinal) &&
      mainWindowSource.Contains("query.Length > 100", StringComparison.Ordinal) &&
      communityEndpointsSource.Contains("q.Trim().Length is <2 or >100", StringComparison.Ordinal),
    "Desktop Forum and Nexus search limits match API validation");
Check(accountClientSource.Contains("LoginHistoryAsync", StringComparison.Ordinal) &&
      accountClientSource.Contains("MarkLoginHistoryReadAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RefreshNotificationSummaryAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ShowNotificationCenterAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.GetSupportNotificationsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("api.MarkSupportNotificationReadAsync(notification.Id)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ticketLookupError = Explain(ex)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Не удалось загрузить список обращений; уведомление останется непрочитанным.", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Новые уведомления безопасности и поддержки", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ShowLoginHistoryAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AddLoginHistorySettingsAsync", StringComparison.Ordinal),
    "Desktop notification center combines backend-backed security and support notifications while preserving login history");
Check(localStoreSource.Contains("RestoreAsync(string source) => _ = await ImportBackupAsync(source)", StringComparison.Ordinal) &&
      localStoreSource.Contains("INSERT OR IGNORE INTO notes", StringComparison.Ordinal) &&
      localStoreSource.Contains("INSERT OR IGNORE INTO settings", StringComparison.Ordinal),
    "Local restore merges validated backup records without deleting or overwriting existing data");
Check(investigationArchiveSource.Contains("EvidenceVaultStore.VerifyEncryptedCopyAsync", StringComparison.Ordinal) &&
      investigationArchiveSource.Contains("MaxArchiveBytes", StringComparison.Ordinal) &&
      investigationArchiveSource.Contains("ReparsePoint", StringComparison.Ordinal) &&
      mainWindowSource.Contains(".arvbackup", StringComparison.Ordinal) &&
      mainWindowSource.Contains("InvestigationArchiveStore.ImportAsync", StringComparison.Ordinal),
    "Investigation archive validates encrypted evidence, bounds ZIP contents, rejects path links, and is wired to Desktop backup settings");
Check(mainWindowSource.Contains("if (generation != iocGeneration) return;", StringComparison.Ordinal) &&
    mainWindowSource.Contains("lastScopedIocResult = (lookup, ioc, provider)", StringComparison.Ordinal) &&
    mainWindowSource.Contains("Параметры изменились. Повторите поиск IOC.", StringComparison.Ordinal) &&
    mainWindowSource.Contains("scopedIocInput.TextChanged += (_, _) => ResetScopedIoc()", StringComparison.Ordinal) &&
    mainWindowSource.Contains("scopedIocProvider.SelectionChanged += (_, _) => ResetScopedIoc()", StringComparison.Ordinal),
    "IOC lookup invalidates stale results and consent when query parameters change");
var contentDialogCount = System.Text.RegularExpressions.Regex.Matches(
    mainWindowSource, @"new\s+ContentDialog\s*\{").Count;
var darkContentDialogCount = System.Text.RegularExpressions.Regex.Matches(
    mainWindowSource, @"new\s+ContentDialog\s*\{\s*RequestedTheme\s*=\s*ElementTheme\.Dark").Count;
Check(contentDialogCount > 0 && darkContentDialogCount == contentDialogCount,
    "Every Desktop ContentDialog explicitly follows the dark platform theme");
var inputControlCount = System.Text.RegularExpressions.Regex.Matches(
    mainWindowSource, @"new\s+(?:TextBox|PasswordBox|ComboBox)\s*\{").Count;
var darkInputControlCount = System.Text.RegularExpressions.Regex.Matches(
    mainWindowSource, @"new\s+(?:TextBox|PasswordBox|ComboBox)\s*\{\s*RequestedTheme\s*=\s*ElementTheme\.Dark,\s*Background\s*=\s*Brush\(UiTokens\.(?:Canvas|Surface)\),\s*Foreground\s*=\s*Brush\(UiTokens\.(?:Text|TextPrimary)\),\s*BorderBrush\s*=\s*Brush\(UiTokens\.CardBorder\)").Count;
Check(inputControlCount > 0 && darkInputControlCount == inputControlCount,
    "Every Desktop text input and selector explicitly uses a dark surface, readable foreground, and contrasting border");
var applicationResources = File.ReadAllText(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "App.xaml"));
Check(applicationResources.Contains("x:Key=\"TextControlBackgroundFocused\" Color=\"#111218\"", StringComparison.Ordinal) &&
      applicationResources.Contains("x:Key=\"ComboBoxBackgroundFocused\" Color=\"#111218\"", StringComparison.Ordinal) &&
      applicationResources.Contains("x:Key=\"TextControlForegroundFocused\" Color=\"#F1F3F5\"", StringComparison.Ordinal),
    "Application-level WinUI input-state resources keep focused popup controls dark and readable");
var accessibleInputNames = new[]
{
    "SetName(iocProvider, \"Провайдер для проверки IOC\")",
    "SetName(filter, \"Фильтр категорий новостей\")",
    "SetName(runtimePicker, \"Среда выполнения скрипта WSL\")",
    "SetName(editor, label)",
    "SetName(role, $\"Новая роль пользователя {user.UserName}\")",
    "SetName(action, $\"Действие модерации для {user.UserName}\")",
    "SetName(periodFilter, \"Период рейтинга\")",
    "SetName(directionFilter, \"Раздел рейтинга\")",
    "SetName(picker, DesktopText.Get(\"Support.CategoryAccessible\"))",
    "SetName(rating, DesktopText.Get(\"Support.RatingAccessible\"))",
    "SetName(states, DesktopText.Get(\"Support.StatusAccessible\"))",
    "SetName(priorities, DesktopText.Get(\"Support.PriorityAccessible\"))",
    "SetName(assignees, DesktopText.Get(\"Support.AssigneeAccessible\"))",
    "SetName(box, title)"
};
Check(accessibleInputNames.All(name => mainWindowSource.Contains(name, StringComparison.Ordinal)),
    "Dynamic selectors and text fields expose purpose-specific Russian UI Automation names");
var inputSourceLines = mainWindowSource.Split('\n');
var variableInputInitializers = System.Text.RegularExpressions.Regex.Matches(
    mainWindowSource, @"var\s+(?<name>\w+)\s*=\s*new\s+(?:TextBox|PasswordBox|ComboBox)\s*\{(?<props>[^}]*)\}");
var controlsWithAccessibleCue = 0;
foreach (System.Text.RegularExpressions.Match initializer in variableInputInitializers)
{
    var properties = initializer.Groups["props"].Value;
    if (System.Text.RegularExpressions.Regex.IsMatch(properties, @"\b(?:PlaceholderText|Header)\s*="))
    {
        controlsWithAccessibleCue++;
        continue;
    }

    var initializerLine = mainWindowSource.AsSpan(0, initializer.Index).Count('\n');
    var followingLines = string.Join("\n", inputSourceLines.Skip(initializerLine + 1).Take(5));
    var name = System.Text.RegularExpressions.Regex.Escape(initializer.Groups["name"].Value);
    if (System.Text.RegularExpressions.Regex.IsMatch(
            followingLines, $@"AutomationProperties\.SetName\(\s*{name}\s*,"))
        controlsWithAccessibleCue++;
}
Check(variableInputInitializers.Count > 0 &&
      controlsWithAccessibleCue == variableInputInitializers.Count,
    $"Every variable text input and selector has a placeholder, header, or nearby UI Automation name ({controlsWithAccessibleCue}/{variableInputInitializers.Count})");
Check(mainWindowSource.Contains("var toolCards = new StackPanel", StringComparison.Ordinal) &&
      mainWindowSource.Contains("categoryCards", StringComparison.Ordinal) &&
      mainWindowSource.Contains("new ResponsiveWrapPanel", StringComparison.Ordinal) &&
      mainWindowSource.Contains("TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center", StringComparison.Ordinal) &&
      responsiveWrapPanelSource.Contains("GetColumnCount", StringComparison.Ordinal) &&
      responsiveWrapPanelSource.Contains("GetItemWidth", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Копировать результат", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранить результат…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("В расследование", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Запустить", StringComparison.Ordinal) &&
      mainWindowSource.Contains("В избранное", StringComparison.Ordinal) &&
      mainWindowSource.Contains("i · Справка", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ShowToolHelpAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RequestedTheme = ElementTheme.Dark", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var box = new TextBox { RequestedTheme = ElementTheme.Dark", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Background = Brush(UiTokens.Card)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Выполняется… Максимальное время", StringComparison.Ordinal) &&
      mainWindowSource.Contains("● Выполняется…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var localInput = input.Text;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RunLocalArsenal(entry.Item2, localInput)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Windows DPAPI", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SaveEncryptedCopyAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("VerifyEncryptedCopyAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("файл не включается в SQLite-резервную копию", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Отменить выполнение", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CancellationTokenSource(TimeSpan.FromMinutes(2))", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RunWindowsSecurityAuditAsync(runToken)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RunWindowsSecurityAuditAsync(CancellationToken cancellationToken)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CreateLinkedTokenSource(cancellationToken)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("process.Kill(entireProcessTree: true)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("WaitForExitAsync(reapTimeout.Token)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Дочерний процесс проверки не завершился после команды остановки", StringComparison.Ordinal) &&
      mainWindowSource.Contains("arsenal:history-enabled", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История выключена и очищена", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SearchNvdAsync(input.Text, runToken)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Network Diagnostics", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Training Tools", StringComparison.Ordinal) &&
      mainWindowSource.Contains("academy.local", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Экспорт отчёта…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("DrawGraph(zoom.Value)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Maximum = 1.6", StringComparison.Ordinal) &&
      mainWindowSource.Contains("CornerRadius = new CornerRadius(7)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("PointerEntered", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var primaryActions = new StackPanel { Orientation = Orientation.Horizontal", StringComparison.Ordinal) &&
      mainWindowSource.Contains("var secondaryActions = new StackPanel { Orientation = Orientation.Horizontal", StringComparison.Ordinal) &&
      mainWindowSource.Contains("actions.Children.Add(secondaryActions)", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("BuildComingSoon", StringComparison.Ordinal),
    "Arsenal per-tool launch/favorites/help, 15 categories, local investigation capture, exports, graph, and shared rounded buttons are wired");
Check(mainWindowSource.Contains("output.Text = \"\";", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ToolExecutionErrorDisplayText.Describe(ex)", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Ошибка: \" + ex.GetType().Name", StringComparison.Ordinal),
    "Arsenal clears stale results before reruns and presents failures through the safe localized error mapper");
Check(mainWindowSource.Contains("new ProgressBar { IsIndeterminate = true, Visibility = Visibility.Collapsed", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetName(runProgress, \"Выполняется операция Arsenal\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("runProgress.Visibility = Visibility.Visible;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("runProgress.Visibility = Visibility.Collapsed;", StringComparison.Ordinal),
    "Arsenal exposes an accessible indeterminate activity indicator for operations without measurable percentage progress");
Check(mainWindowSource.Contains("\"dns.lookup\" => \"Готово · системный DNS\"", StringComparison.Ordinal),
    "Arsenal labels DNS completion as a system resolver lookup, not local-only analysis");
Check(mainWindowSource.Contains("\"source.verify\" => \"Готово · публичный HTTPS/TLS\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"network.trace\" => \"Готово · трассировка маршрута\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("_ => \"Готово · операция выполнена\"", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("_ => \"Готово • локальный анализ\"", StringComparison.Ordinal),
    "Arsenal does not label network operations as local-only and gives specific completion status for common network tools");
var arsenalCatalogStart = mainWindowSource.IndexOf("var catalog = new Dictionary", StringComparison.Ordinal);
var arsenalCatalogEnd = arsenalCatalogStart < 0 ? -1 : mainWindowSource.IndexOf("var legacyToolLabels", arsenalCatalogStart, StringComparison.Ordinal);
var arsenalDispatcherStart = mainWindowSource.IndexOf("runSelectedToolAsync = async", StringComparison.Ordinal);
var arsenalDispatcherEnd = arsenalDispatcherStart < 0 ? -1 : mainWindowSource.IndexOf("historyButton = Button(\"\", async () =>", arsenalDispatcherStart, StringComparison.Ordinal);
var arsenalCatalog = arsenalCatalogStart >= 0 && arsenalCatalogEnd > arsenalCatalogStart
    ? mainWindowSource[arsenalCatalogStart..arsenalCatalogEnd]
    : string.Empty;
var arsenalDispatcher = arsenalDispatcherStart >= 0 && arsenalDispatcherEnd > arsenalDispatcherStart
    ? mainWindowSource[arsenalDispatcherStart..arsenalDispatcherEnd]
    : string.Empty;
var catalogToolMatches = System.Text.RegularExpressions.Regex.Matches(
    arsenalCatalog, "\\(\"[^\"\\r\\n]*\",\\s*\"([a-z0-9.]+)\",\\s*\"[^\"\\r\\n]*\"\\)");
var catalogToolIds = catalogToolMatches.Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
var implementedToolIds = new HashSet<string>(StringComparer.Ordinal);
foreach (System.Text.RegularExpressions.Match conditional in System.Text.RegularExpressions.Regex.Matches(
             arsenalDispatcher, "entry\\.Item2\\s*(?:==|is)\\s*([^;\\r\\n\\)]+)"))
    foreach (System.Text.RegularExpressions.Match id in System.Text.RegularExpressions.Regex.Matches(
                 conditional.Groups[1].Value, "\"([a-z0-9.]+)\""))
        implementedToolIds.Add(id.Groups[1].Value);
var sharedToolEngine = await File.ReadAllTextAsync(Path.Combine(
    repositoryRoot, "src", "AstatRadon.Core", "Tools", "ToolEngine.cs"));
foreach (System.Text.RegularExpressions.Match id in System.Text.RegularExpressions.Regex.Matches(
             sharedToolEngine, "(?m)^\\s*\"([a-z0-9.]+)\"\\s*=>"))
    implementedToolIds.Add(id.Groups[1].Value);
var unhandledCatalogTools = catalogToolIds.Except(implementedToolIds, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
Check(catalogToolMatches.Count > 0 && catalogToolIds.Count > 0 && unhandledCatalogTools.Length == 0,
    "Every Arsenal catalog operation has a Desktop dispatcher or shared local-tool implementation");
Check(mainWindowSource.Contains("BuildImportedLinuxToolsSectionAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Импортированные Linux-инструменты · WSL", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Запускайте только код из источника, которому доверяете.", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Запустить непроверенный код?", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Скрипт получит права пользователя этого WSL-дистрибутива", StringComparison.Ordinal) &&
      mainWindowSource.Contains("/mnt/c", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RefreshLinuxRuntimeAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ImportToolArchiveAsync(file.Path)", StringComparison.Ordinal) &&
      mainWindowSource.IndexOf("await viewModel.LoadImportedPackagesAsync();", StringComparison.Ordinal) <
          mainWindowSource.IndexOf("packagePicker.ItemsSource = viewModel.ImportedPackages;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("RunSelectedLinuxToolAsync", StringComparison.Ordinal),
    "Imported WSL tools are reachable in Arsenal and disclose host access with per-run confirmation");
Check(mainWindowSource.Contains("BuildOverviewAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("BuildOverviewSkeleton", StringComparison.Ordinal) &&
      mainWindowSource.Contains("overviewLoadingPlaceholder", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Загружаем обзор…", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SetName(loadingText, \"Загрузка обзора\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("body.Children.Remove(overviewLoadingPlaceholder)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetProgressionAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetNewsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetForumTopicsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await store.SearchNotesAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Настроить виджеты", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ui:overview-widgets", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ConfigureOverviewWidgetsAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("JsonSerializer.Serialize(selected)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("active-cases", StringComparison.Ordinal) &&
      mainWindowSource.Contains("recent-tools", StringComparison.Ordinal) &&
      mainWindowSource.Contains("favorite-tools", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetSettingAsync(\"arsenal:recent\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetSettingAsync(\"arsenal:favorites\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetOverviewUpdateSummaryAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("GetPublicReleasesAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("release.TryGetProperty(\"channel\", out var channel) && string.Equals(channel.GetString(), websitePackage.Channel", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (matchingApiRelease && selectedChannelMatches)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Скачивание включается только при совпадении канала, версии, размера и SHA-256", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Доступно обновление · {displayChannel}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("updates:channel", StringComparison.Ordinal) &&
      mainWindowSource.Contains("new[] { \"Stable\", \"Beta\", \"Alpha\" }", StringComparison.Ordinal) &&
      mainWindowSource.Contains("private static string LocalizeReleaseChannel(string channel)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"Alpha\" => \"Альфа\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Tag = item", StringComparison.Ordinal) &&
      mainWindowSource.Contains("selector.SelectedIndex = channel switch", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Канал: {displayChannel}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("notifications", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Открыть уведомления", StringComparison.Ordinal) &&
      mainWindowSource.Contains("status.Text = \"Сессия аккаунта подключена\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("overview:progress-failed-", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("new ProgressBar { Minimum = 0, Maximum = total", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (visibleWidgets.Contains(\"rank\") || visibleWidgets.Contains(\"achievements\"))", StringComparison.Ordinal) &&
      mainWindowSource.Contains("visibleWidgets.Contains(\"news\")", StringComparison.Ordinal),
    "Workspace dashboard shows an accessible skeleton while loading, then uses server/local data and configurable widgets");
Check(mainWindowSource.Contains("private void OverviewCard(string title, string description)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("private static void ArrangeOverviewCards(Grid grid, double width)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("OverviewCardLayoutPolicy.GetColumnCount(width)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("OverviewCardLayoutPolicy.GetGridPosition(index, columns)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Grid.SetRow(card, row);", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Grid.SetColumn(card, column);", StringComparison.Ordinal) &&
      mainWindowSource.Contains("overviewCardsGrid.SizeChanged", StringComparison.Ordinal) &&
      mainWindowSource.Contains("OverviewCard(\"Последние новости\"", StringComparison.Ordinal),
    "Dashboard widgets use a responsive 1/2/3-column layout and recalculate after window resizing");
Check(OverviewCardLayoutPolicy.GetColumnCount(0) == 1 &&
      OverviewCardLayoutPolicy.GetColumnCount(-1) == 1 &&
      OverviewCardLayoutPolicy.GetColumnCount(double.NaN) == 1 &&
      OverviewCardLayoutPolicy.GetColumnCount(double.NegativeInfinity) == 1 &&
      OverviewCardLayoutPolicy.GetColumnCount(double.PositiveInfinity) == 1 &&
      OverviewCardLayoutPolicy.GetColumnCount(639.99) == 1 &&
      OverviewCardLayoutPolicy.GetColumnCount(640) == 2 &&
      OverviewCardLayoutPolicy.GetColumnCount(1119.99) == 2 &&
      OverviewCardLayoutPolicy.GetColumnCount(1120) == 3,
    "Dashboard column policy switches at the exact 640 and 1120 DIP breakpoints");
Check(OverviewCardLayoutPolicy.GetGridPosition(0, 1) == (0, 0) &&
      OverviewCardLayoutPolicy.GetGridPosition(8, 1) == (8, 0) &&
      OverviewCardLayoutPolicy.GetGridPosition(5, 2) == (2, 1) &&
      OverviewCardLayoutPolicy.GetGridPosition(8, 3) == (2, 2),
    "Dashboard card indexes map to the expected grid row and column in one-, two-, and three-column layouts");
Check(OverviewCardLayoutPolicy.ShouldStackQuickActions(0) &&
      OverviewCardLayoutPolicy.ShouldStackQuickActions(819.99) &&
      !OverviewCardLayoutPolicy.ShouldStackQuickActions(820) &&
      OverviewCardLayoutPolicy.ShouldStackQuickActions(double.NaN) &&
      OverviewCardLayoutPolicy.ShouldStackQuickActions(double.PositiveInfinity),
    "Dashboard quick actions stack below their inline-width breakpoint");
Check(mainWindowSource.Contains("Text = NavigationLabel(page)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Интеллектуальная платформа AstatRadon", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LocalizeCardTitle(title)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LocalizeRank(x.Rank)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"Recruit\" => \"Новобранец\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ASTAT · Обновления", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"Nexus\" => DesktopText.Get(\"Navigation.Nexus\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("new(\"Nexus\", message.Author", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Имя пользователя и ASTAT ID изменить нельзя.", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Текущая версия настольного приложения:", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Идентификатор CVE или ключевые слова", StringComparison.Ordinal) &&
      mainWindowSource.Contains("той же серверной части, что и сайт", StringComparison.Ordinal) &&
      mainWindowSource.Contains("встроенным механизмом инструментов", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сервер не вернул историю релизов.", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Поиск по имени пользователя, адресу эл. почты", StringComparison.Ordinal) &&
      mainWindowSource.Contains("записано в журнал аудита", StringComparison.Ordinal) &&
      mainWindowSource.Contains("будут проверены подпись, токен, режим IP", StringComparison.Ordinal) &&
      mainWindowSource.Contains("последняя версия канала «{displayChannel}»:", StringComparison.Ordinal) &&
      mainWindowSource.Contains("string.IsNullOrEmpty(uri.UserInfo)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Открыть источник загрузки · {releaseUri.IdnHost}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Для проверки обновлений выбран канал: {LocalizeReleaseChannel(selectedChannel)}", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Точное имя пользователя AstatRadon", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Введите точное имя пользователя", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Имя пользователя: {profile.Username}", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Последний опубликованный Stable", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Точный username AstatRadon", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Backend не вернул историю релизов", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Поиск по username", StringComparison.Ordinal) &&
      mainWindowSource.Contains("В строгом режиме IP сравнивается", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Модерация в настольном приложении", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Moderation from Desktop", StringComparison.Ordinal),
    "Desktop page headers and core platform cards use Russian display labels without changing internal routes");
Check(mainWindowSource.Contains("private void ShowToast(string message, bool isError)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("toastTimer.Interval = TimeSpan.FromSeconds(6)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ShowToast(message, isError: true)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AutomationProperties.SetLiveSetting(toastText, Microsoft.UI.Xaml.Automation.Peers.AutomationLiveSetting.Polite)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("status.Text = message", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Desktop UI operation failed", StringComparison.Ordinal) &&
      mainWindowSource.Contains("b.Click += (_, _) => _ = Run(() =>", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("private static async Task Run(Func<Task> action) { try { await action(); } catch { } }", StringComparison.Ordinal),
    "Sync and async button failures are logged safely and appear in the status line and accessible toast");
var guardedAsyncRoutes = new[]
{
    "BuildForumAsync", "BuildDispatchAsync", "BuildIdentityAsync", "BuildArsenalPageAsync",
    "BuildSettingsAsync", "BuildSecurityAsync", "BuildModerationAsync", "BuildAdminOverviewAsync", "BuildAdminUsersAsync",
    "BuildAdminRolesAsync", "BuildProfessionalStatusesAsync", "BuildAdminAuditAsync", "BuildInvestigationsAsync",
    "BuildIntelligenceMapAsync", "BuildAcademyAsync", "BuildAchievementsAsync", "BuildRankAsync", "BuildReleasesAsync",
    "BuildRoadmapAsync", "BuildSystemStatusAsync", "BuildSupportAsync", "BuildGitHubAsync", "BuildOverviewAsync"
};
Check(guardedAsyncRoutes.All(builder => builder == "BuildOverviewAsync"
        ? mainWindowSource.Contains("_ = Run(() => BuildOverviewAsync(currentGeneration));", StringComparison.Ordinal)
        : builder == "BuildIdentityAsync"
            ? mainWindowSource.Contains("_ = Run(() => BuildIdentityAsync(currentGeneration));", StringComparison.Ordinal)
        : builder == "BuildDispatchAsync"
            ? mainWindowSource.Contains("_ = Run(() => BuildDispatchAsync(currentGeneration));", StringComparison.Ordinal)
        : mainWindowSource.Contains($"_ = Run({builder});", StringComparison.Ordinal)),
    "Async page builders route through the guarded UI error handler");
Check(mainWindowSource.Contains("NavigationGroup.Development\", [\"Academy\", \"Achievements\", \"Leaderboard\"]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case \"Leaderboard\": if (RequireAccount()) _ = Run(BuildRankAsync); break;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Navigation.Leaderboard", StringComparison.Ordinal),
    "User leaderboard has a dedicated localized, authenticated Desktop navigation page");
Check(mainWindowSource.Contains("NavigationGroup.Account\", [\"Identity\", \"Security\", \"Account Security\", \"Plans\", \"Support\"]", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case \"Security\": if (RequireAccount()) _ = Run(BuildSecurityAsync); break;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("securityItem.Click += (_, _) => { page = \"Security\"; RenderPage(); };", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await AddLoginHistorySettingsAsync();", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await AddDeviceTrustSettingsAsync();", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await AddSessionSettingsAsync();", StringComparison.Ordinal) &&
      mainWindowSource.Contains("await AddSecurityNotificationSettingsAsync();", StringComparison.Ordinal),
    "Security has a dedicated localized, authenticated page with account and device controls");
Check(mainWindowSource.Contains("private bool IsCurrentOverviewRender(int generation)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (!IsCurrentOverviewRender(generation)) return;", StringComparison.Ordinal),
    "Overview stops applying delayed results after navigation changes the rendered page");
Check(mainWindowSource.Contains("Скачать и проверить пакет", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Отменить загрузку", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Открыть папку загрузок", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Проверка RSA-подписи доступна после настройки доверенного ключа издателя", StringComparison.Ordinal),
    "Releases provides cancellable SHA-256 downloads, optional trusted signature verification, and no auto-install");
Check(mainWindowSource.Contains("public const string Surface = \"#111218\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("public const string Success = \"#32D583\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("public const string AccentBright = \"#FF7040\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("public const string NavigationSurface = \"#17181F\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("public const string MapLabelSurface = \"#CC101116\"", StringComparison.Ordinal) &&
      !System.Text.RegularExpressions.Regex.IsMatch(mainWindowSource, "Brush\\(\"#[0-9A-Fa-f]{6}\"\\)", System.Text.RegularExpressions.RegexOptions.CultureInvariant) &&
      !mainWindowSource.Contains("Brush(\"#111218\")", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Brush(\"#32D583\")", StringComparison.Ordinal) &&
      !mainWindowSource.Contains("Brush(\"#FF7040\")", StringComparison.Ordinal),
    "Desktop surfaces and repeated semantic colors use the shared named token palette");
var toolAvailabilitySource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Core", "Models", "ToolAvailabilityDisplayText.cs"));
Check(LocalNoteDisplayText.Title("Case · DNS review") == "Кейс · DNS review" &&
      LocalNoteDisplayText.Title("Research · Domain report") == "Исследование · Domain report" &&
      LocalNoteDisplayText.Title("Entity · host · example.org") == "Сущность · host · example.org" &&
      LocalNoteDisplayText.Title("Evidence · sample.txt") == "Доказательство · sample.txt" &&
      LocalNoteDisplayText.Kind("Evidence") == "Доказательство" &&
      LocalNoteDisplayText.Status("On Hold") == "Приостановлен" &&
      LocalNoteDisplayText.Priority("Critical") == "Критический" &&
      LocalNoteDisplayText.Title("Custom user title") == "Custom user title" &&
      mainWindowSource.Contains("LocalNoteDisplayText.Title(note.Title)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LocalNoteDisplayText.Kind(note.Kind)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LocalNoteDisplayText.Status(note.Status)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("LocalNoteDisplayText.Priority(note.Priority)", StringComparison.Ordinal),
    "Local investigation titles, kinds, statuses, and priorities use Russian labels without changing persisted keys");
Check(ToolAvailabilityDisplayText.Label("API Required") == "Требуется API-ключ" &&
      ToolAvailabilityDisplayText.Label("api_required") == "Требуется API-ключ" &&
      ToolAvailabilityDisplayText.Label("ready") == "Доступно" &&
      ToolAvailabilityDisplayText.Label("Coming Soon") == "Запланировано" &&
      ToolAvailabilityDisplayText.Label("new_future_state") == "new_future_state" &&
      mainWindowSource.Contains("ToolAvailabilityDisplayText.Label(item.State)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("ToolAvailabilityDisplayText.Label(tuple.Item3)", StringComparison.Ordinal) &&
      toolAvailabilitySource.Contains("_ => availability", StringComparison.Ordinal),
    "Arsenal availability labels are centralized in Russian while stable status keys and unknown future values are preserved");
 Check(mainWindowSource.Contains("await LookupDnsAsync(input.Text, runToken)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Dns.GetHostAddressesAsync(host, timeout.Token)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("new TimeoutException", StringComparison.Ordinal),
      "DNS lookup uses cancellable asynchronous resolution with a distinct timeout");
Check(mainWindowSource.Contains("[\"dns.lookup\"] = \"Разрешает доменное имя через системный DNS-резолвер Windows. Результат может зависеть от DNS-настроек и локального кэша; общий API не используется.\"", StringComparison.Ordinal) &&
       mainWindowSource.Contains("\"dns.lookup\" => \"системный DNS-резолвер\"", StringComparison.Ordinal),
     "Desktop Arsenal accurately describes DNS lookup as a system resolver operation, not a shared API call");
Check(mainWindowSource.Contains("static bool RequiresTextInput(string id)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("input.StartBringIntoView();", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"url.inspect\" or \"code.template\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("\"code.template\" => \"Python\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Язык шаблона: Python, C#, C++, JavaScript", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Введите данные в поле ниже, затем запустите выбранный инструмент.", StringComparison.Ordinal),
    "Desktop Arsenal takes users to the input field when a selected tool needs text and the field is empty");
 Check(mainWindowSource.Contains("Поиск по настройкам", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case CheckBox checkBox:", StringComparison.Ordinal) &&
      mainWindowSource.Contains("TextBlock textBlock => textBlock.Text", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Активные сессии", StringComparison.Ordinal) &&
      mainWindowSource.Contains("account.SessionsAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("account.RevokeSessionAsync(session)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Локальные данные", StringComparison.Ordinal) &&
      mainWindowSource.Contains("case \"Releases\"", StringComparison.Ordinal),
    "Settings search covers categorized local/server preferences and exposes backend session review and revocation");
var settingsRouteStart = mainWindowSource.IndexOf("case \"Настройки\":", StringComparison.Ordinal);
var settingsRouteEnd = settingsRouteStart < 0 ? -1 : mainWindowSource.IndexOf("case \"Модерация\":", settingsRouteStart, StringComparison.Ordinal);
var settingsBuilderStart = mainWindowSource.IndexOf("private async Task BuildSettingsAsync()", StringComparison.Ordinal);
var settingsBuilderEnd = settingsBuilderStart < 0 ? -1 : mainWindowSource.IndexOf("private async Task AddArsenalHistoryPreferenceAsync()", settingsBuilderStart, StringComparison.Ordinal);
var settingsBuilder = settingsBuilderStart >= 0 && settingsBuilderEnd > settingsBuilderStart
    ? mainWindowSource[settingsBuilderStart..settingsBuilderEnd]
    : string.Empty;
Check(settingsRouteEnd > settingsRouteStart &&
      mainWindowSource[settingsRouteStart..settingsRouteEnd].Contains("_ = Run(BuildSettingsAsync)", StringComparison.Ordinal) &&
      !mainWindowSource[settingsRouteStart..settingsRouteEnd].Contains("RequireAccount()", StringComparison.Ordinal) &&
      settingsBuilder.Contains("await AddSettingsGroup(\"Внешний вид\"", StringComparison.Ordinal) &&
      settingsBuilder.Contains("await AddSettingsGroup(\"API-ключи\"", StringComparison.Ordinal) &&
      settingsBuilder.Contains("if (vm.HasProfileAccount)", StringComparison.Ordinal) &&
      settingsBuilder.Contains("await AddSettingsGroup(\"Активные сессии\", AddSessionSettingsAsync)", StringComparison.Ordinal) &&
      settingsBuilder.Contains("await account.GetPlatformSettingsAsync()", StringComparison.Ordinal),
    "Guest Settings exposes local preferences while account security and platform data remain authenticated");
Check(mainWindowSource.Contains("AddArsenalHistoryPreferenceAsync", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Сохранять названия недавно запущенных инструментов Arsenal", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SetSettingAsync(\"arsenal:history-enabled\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("SetSettingAsync(\"arsenal:recent\", string.Empty)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Локальная история Arsenal выключена, список недавних инструментов очищен.", StringComparison.Ordinal),
    "Privacy settings persist Arsenal history preference and clear recent tools when disabled");
Check(settingsBuilder.Contains("AutomationProperties.SetName(categoryFilter, \"Категория настроек\")", StringComparison.Ordinal) &&
      settingsBuilder.Contains("AutomationProperties.SetName(settingsSearch, \"Поиск по настройкам\")", StringComparison.Ordinal) &&
      settingsBuilder.Contains("AutomationProperties.SetName(selector, \"Канал обновлений\")", StringComparison.Ordinal),
    "Settings category, search, and update-channel controls expose descriptive screen-reader names");
Check(mainWindowSource.Contains("AddCredentialEditor(\"URLhaus\", \"URLhaus\", \"URLhaus · ключ API\")", StringComparison.Ordinal) &&
      mainWindowSource.Contains("AddCredentialEditor(\"ThreatFox\", \"ThreatFox\", \"ThreatFox · ключ API\")", StringComparison.Ordinal),
    "Russian Settings localizes URLhaus and ThreatFox credential field names");
Check(mainWindowSource.Contains("BuildBlackOperationsInsignia", StringComparison.Ordinal) &&
      mainWindowSource.Contains("#C1121F", StringComparison.Ordinal) &&
      mainWindowSource.Contains("Эмблема специалиста BLACK OPS", StringComparison.Ordinal),
    "BLACK OPS workspace exposes a named crimson specialist insignia");
Check(mainWindowSource.Contains("notifications:login-history-auto-refresh", StringComparison.Ordinal) &&
      mainWindowSource.Contains("private bool securityNotificationsEnabled;", StringComparison.Ordinal) &&
      mainWindowSource.Contains("securityNotificationsEnabled = string.Equals(await localStore.GetSettingAsync(\"notifications:login-history-auto-refresh\"), \"true\"", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (vm.HasProfileAccount) await RefreshNotificationSummaryAsync()", StringComparison.Ordinal) &&
      mainWindowSource.Contains("if (securityNotificationsEnabled)", StringComparison.Ordinal) &&
      mainWindowSource.Contains("unreadSupportCount = (await api.GetSupportNotificationsAsync()).Count", StringComparison.Ordinal) &&
      mainWindowSource.Contains("История входов остаётся доступна вручную", StringComparison.Ordinal),
    "Security notification preference controls login polling while support notification counts refresh independently");

await VerifyLocalStoreFixturesAsync();

{
    var desktopSource = File.ReadAllText(Path.Combine(repositoryRoot, "src", "AstatRadon.Desktop", "MainWindow.cs"));
    Check(desktopSource.Contains("string.Equals(returnedCpe.GetString(), cpe.Trim(), StringComparison.OrdinalIgnoreCase)", StringComparison.Ordinal),
        "Scoped CPE results must be bound to the displayed inventory identifier.");
}


await VerifyShadowAndVaultReceiptsAsync();

var metadataFixture = """[{"id":"private-id","scheme":"bcrypt","saltHex":"0011223344556677","workFactor":12}]""";
var verifiedMetadataExport = CredentialMetadataReport.Export(metadataFixture, null, DateTimeOffset.UnixEpoch);
Check(CredentialMetadataReport.Verify(verifiedMetadataExport, metadataFixture, null) &&
      !CredentialMetadataReport.Verify(verifiedMetadataExport, metadataFixture, "[]") &&
      !CredentialMetadataReport.Verify(verifiedMetadataExport.Replace("astatradon-credential-metadata-review-v1", "unknown"), metadataFixture, null) &&
      !CredentialMetadataReport.Verify(verifiedMetadataExport, metadataFixture.Replace("12", "0"), null),
    "Redacted credential metadata reports verify against supplied inputs");
var metadataExport = CredentialMetadataReport.Export("""[{"id":"private-id","scheme":"bcrypt","saltHex":"0011223344556677","workFactor":12}]""", null, DateTimeOffset.UtcNow);
Check(metadataExport.Contains("astatradon-credential-metadata-review-v1", StringComparison.Ordinal) &&
      !metadataExport.Contains("private-id", StringComparison.Ordinal) &&
      !metadataExport.Contains("0011223344556677", StringComparison.Ordinal),
      "Credential metadata export excludes identifiers and salts.");


static async Task VerifyCoreFixturesAsync()
{
var exifImport = ExifToolJsonImport.Parse(System.Text.Encoding.UTF8.GetBytes(
    """[{"SourceFile":"private.jpg","FileType":"JPEG","ImageWidth":640,"ImageHeight":480,"GPSLatitude":42,"Warning":"test"}]"""));
Check(exifImport.Count == 1 && exifImport[0].Width == 640 && exifImport[0].HasReportedWarning &&
      !System.Text.Json.JsonSerializer.Serialize(exifImport).Contains("private.jpg") &&
      !System.Text.Json.JsonSerializer.Serialize(exifImport).Contains("GPSLatitude"),
    "ExifTool import excludes paths and location fields");
bool duplicateExifRejected = false;
try { ExifToolJsonImport.Parse(System.Text.Encoding.UTF8.GetBytes("""[{"ImageWidth":1,"ImageWidth":2}]""")); }
catch (ArgumentException) { duplicateExifRejected = true; }
Check(duplicateExifRejected, "ExifTool import rejects duplicate fields");
var groupedExif = ExifToolJsonImport.Parse(System.Text.Encoding.UTF8.GetBytes(
    """[{"File:FileType":"JPEG","EXIF:ImageWidth":640,"EXIF:DateTimeOriginal":"2025:01:02 03:04:05"}]"""));
Check(groupedExif[0].Width == 640 && groupedExif[0].RecordedDate == "2025:01:02 03:04:05",
    "ExifTool grouped tags preserve selected metadata");
bool ambiguousExif = false;
try { ExifToolJsonImport.Parse(System.Text.Encoding.UTF8.GetBytes("""[{"EXIF:ImageWidth":1,"Other:ImageWidth":2}]""")); }
catch (ArgumentException) { ambiguousExif = true; }
Check(ambiguousExif, "ExifTool grouped tags reject ambiguous values");

var professionalTools = ProfessionalToolCatalog.Tools;
Check(professionalTools.Count == 12 &&
      professionalTools.Select(t => t.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 12 &&
      professionalTools.All(t => Uri.TryCreate(t.Source, UriKind.Absolute, out var uri) && uri.Scheme == "https" &&
          !string.IsNullOrWhiteSpace(t.Integration) && !string.IsNullOrWhiteSpace(t.LicenseReview)),
    "Professional tool catalog has unique names, HTTPS sources and review information");
Check(professionalTools.Single(t => t.Name == "TShark").Integration.Contains("Импорт") &&
      professionalTools.Single(t => t.Name == "YARA").Integration.Contains("4.6.0"),
    "Professional tool catalog distinguishes import from bundled scanner");
var networkTarget = NetworkTargetInput.Parse("example.org\n443,80,443", 16);
Check(networkTarget.Host == "example.org" && networkTarget.Ports.SequenceEqual(new[] { 80, 443 }),
    "Network target parses explicit ports in stable order");
foreach (var invalidTarget in new[] { "https://example.org\n443", "127.1\n80", "example.org\n80,", "example.org\n0", "example.org\n65536", "example.org\n80-90", "example.org\n80\n443" })
{
    bool rejected = false;
    try { NetworkTargetInput.Parse(invalidTarget, 16); } catch (ArgumentException) { rejected = true; }
    Check(rejected, "Network target rejects malformed input");
}
try
{
    CyberChefRecipeInterop.Import(new string(' ', 4097) + new string('я', 2048));
    throw new InvalidOperationException("Oversized UTF-8 recipe accepted.");
}
catch (ArgumentException) {}
var chefDecode = CyberChefRecipeInterop.Import("""[{"op":"From Base64","args":["A-Za-z0-9+/=",false,true]}]""");
Check(chefDecode.Steps.Single() == "base64.decode" &&
      CyberChefRecipeInterop.Import(CyberChefRecipeInterop.Export(chefDecode)).Steps.Single() == "base64.decode",
    "CyberChef strict Base64 text decode round-trips");
bool looseDecodeRejected = false;
try { CyberChefRecipeInterop.Import("""[{"op":"From Base64","args":["A-Za-z0-9+/=",true,false]}]"""); }
catch (ArgumentException) { looseDecodeRejected = true; }
Check(looseDecodeRejected, "CyberChef loose decoding is rejected");
var chefBase64 = CyberChefRecipeInterop.Import("""[{"op":"To Base64","args":["A-Za-z0-9+/="]}]""");
Check(chefBase64.Steps.Single() == "base64.encode" &&
      CyberChefRecipeInterop.Import(CyberChefRecipeInterop.Export(chefBase64)).Steps.Single() == "base64.encode",
    "CyberChef standard Base64 recipe round-trips");
var chefRecipe = CyberChefRecipeInterop.Import("""[{"op":"To Upper case","args":["All"]},{"op":"JSON Minify","args":[]}]""");
Check(chefRecipe.Steps.SequenceEqual(new[] { "upper", "json.minify" }) &&
      CyberChefRecipeInterop.Import(CyberChefRecipeInterop.Export(chefRecipe)).Steps.SequenceEqual(chefRecipe.Steps),
    "CyberChef supported recipes round-trip");
bool unsupportedChefRejected = false;
try { CyberChefRecipeInterop.Import("""[{"op":"To Upper case","args":["Word"]}]"""); }
catch (ArgumentException) { unsupportedChefRejected = true; }
Check(unsupportedChefRejected, "CyberChef unsupported options are rejected");
var shadowPages = new ShadowHistoryPage();
Check(shadowPages.TryAccept([("A", 1), ("CT", 1)]) &&
      !shadowPages.TryAccept([("A", 2), ("A", 1)]) &&
      shadowPages.TryAccept([("A", 2)]) &&
      !shadowPages.TryAccept([("CT", 0)]) &&
      !shadowPages.TryAccept([("unknown", 3)]),
    "SHADOW history rejects repeated or invalid observations without advancing on failure");

using (var response = JsonDocument.Parse("""{"model":"llama3.2:latest","done":true,"response":"Review complete"}"""))
{
    Check(LocalTacticalModelClient.ParseResponse(response.RootElement, "llama3.2") == "Review complete", "Local model response binds model and completion");
}
foreach (var fixture in new[]
{
    """{"model":"other:latest","done":true,"response":"text"}""",
    """{"model":"llama3.2:latest","done":false,"response":"text"}""",
    """{"model":"llama3.2:latest","done":true,"done":false,"response":"text"}"""
})
{
    using var response = JsonDocument.Parse(fixture);
    try { LocalTacticalModelClient.ParseResponse(response.RootElement, "llama3.2"); throw new InvalidOperationException("Invalid model response accepted."); }
    catch (InvalidDataException) { }
}
if (!LocalTacticalModelClient.IsValidModel("llama3.2:latest") ||
    LocalTacticalModelClient.IsValidModel("../remote") ||
    LocalTacticalModelClient.IsValidModel("model\n") ||
    LocalTacticalModelClient.IsValidModel("https://example.com") ||
    LocalTacticalModelClient.IsValidModel(new string('a', 101)))
    throw new Exception("Local tactical model name validation failed.");

var shadowDigest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("0\n192.0.2.1")));
Check(ShadowSnapshotComparison.AssessIntegrity("example.org", "A", shadowDigest, ["192.0.2.1"], 0).State == "verified", "SHADOW audit verifies DNS contents");
Check(ShadowSnapshotComparison.AssessIntegrity("example.org", "A", shadowDigest, ["192.0.2.2"], 0).State == "mismatch", "SHADOW audit detects changed records");
Check(ShadowSnapshotComparison.AssessIntegrity("example.org", "A", shadowDigest, ["192.0.2.1"], null).State == "unavailable", "SHADOW audit distinguishes legacy missing DNS status");
var integrityGroups = ShadowSnapshotComparison.SummarizeIntegrity([
    new("example.org", "A", shadowDigest, "verified") { SnapshotId = 1, ObservedAtUtc = DateTimeOffset.UnixEpoch },
    new("example.org", "A", shadowDigest, "mismatch") { SnapshotId = 2, ObservedAtUtc = DateTimeOffset.UnixEpoch.AddDays(1) },
    new("example.org", "CT", shadowDigest, "unavailable")
]);
Check(integrityGroups.Count == 2 && integrityGroups[0].Verified == 1 && integrityGroups[0].Mismatch == 1 &&
    integrityGroups[0].LatestObservationUtc == DateTimeOffset.UnixEpoch.AddDays(1), "SHADOW audit groups results and retains latest observation");
var shadowDates = ShadowSnapshotComparison.AssessCertificateDates(
    ["""{"id":"1","issuer":"CA","notAfter":"2026-12-25 00:00:00","names":[]}""",
     """{"id":"2","issuer":"CA","notAfter":"2027-01-02T00:00:00Z","names":[]}""",
     """{"id":"3","issuer":"CA","notAfter":"2028-01-01T00:00:00Z","names":[]}""",
     """{"id":"4","issuer":"CA","notAfter":"unknown","names":[]}"""],
    DateTimeOffset.Parse("2026-12-26T00:00:00Z"), TimeSpan.FromDays(30));
if (!shadowDates.Select(x => x.State).SequenceEqual(new[] { "unknown", "expiring", "valid", "unknown" }))
    throw new Exception("SHADOW certificate date assessment failed.");

var notificationEndpoints = await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Server", "CommunityEndpoints.cs"));
var notificationReadStart = notificationEndpoints.IndexOf("/account/notifications/{id:long}/read", StringComparison.Ordinal);
var notificationReadEnd = notificationEndpoints.IndexOf("/support/tickets", notificationReadStart, StringComparison.Ordinal);
var notificationReadHandler = notificationEndpoints[notificationReadStart..notificationReadEnd];
Check(notificationReadHandler.Contains("BlackOperationsPermissions.HasAsync", StringComparison.Ordinal) &&
      notificationReadHandler.Contains("black_ops_operation_members", StringComparison.Ordinal) &&
      notificationReadHandler.Contains("n.account=$2", StringComparison.Ordinal),
      "Marking notifications read requires ownership and current BLACK OPS access");
var manifestFixture = JsonSerializer.SerializeToUtf8Bytes(new { format = EvidenceManifest.Format,
    entries = new[] { new { recordId = "one", name = "original", expectedSha256 = new string('a', 64), recordedSizeBytes = 10 } } });
try
{
    var manifestText = Encoding.UTF8.GetString(manifestFixture);
    var field = (char)34;
    var ambiguousManifest = manifestText.Replace($"{field}recordId{field}:", $"{field}recordId{field}:null,{field}RecordId{field}:", StringComparison.Ordinal);
    EvidenceManifest.Parse(Encoding.UTF8.GetBytes(ambiguousManifest));
    throw new InvalidOperationException("Duplicate manifest field accepted.");
}
catch (InvalidDataException) { }
var manifestEntries = EvidenceManifest.Parse(manifestFixture);
var manifestCurrent = new Dictionary<string, EvidenceManifestEntry> {
    ["one"] = new("one", "renamed", new string('A', 64), 11),
    ["two"] = new("two", "new", null, null)
};
var manifestChanges = EvidenceManifest.Compare(manifestEntries, manifestCurrent);
Check(manifestChanges.Count == 2 && manifestChanges[0].Description.Contains("размер") &&
    !manifestChanges[0].Description.Contains("SHA-256"), "Evidence manifest compares metadata without hash case differences");
Check(EvidenceManifest.Compare(manifestCurrent, manifestEntries).Any(x => x.RecordId == "two" && x.Description == "Запись отсутствует"),
    "Evidence manifest identifies missing records");
bool duplicateManifestRejected = false;
try { EvidenceManifest.Parse(JsonSerializer.SerializeToUtf8Bytes(new { format = EvidenceManifest.Format,
    entries = new[] { new { recordId = "x", name = "a" }, new { recordId = "x", name = "b" } } })); }
catch (InvalidDataException) { duplicateManifestRejected = true; }
Check(duplicateManifestRejected, "Evidence manifest rejects duplicate IDs");

var reportFixture = JsonSerializer.SerializeToUtf8Bytes(new
{
    format = EvidenceVerificationReport.Format, total = 1, matched = 1,
    results = new[] { new EvidenceVerificationResult("one", DateTimeOffset.UnixEpoch, true, "fixture") }
});
using (var duplicateFieldsDoc = JsonDocument.Parse("""{"outer":[{"id":1,"ID":2}]}"""))
    Check(!UniqueJsonFields.AreUnique(duplicateFieldsDoc.RootElement), "Nested duplicate fields are rejected");
    using var deepFields = System.Text.Json.JsonDocument.Parse(
        new string('[', 2000) + "{\"key\":1,\"KEY\":2}" + new string(']', 2000),
        new System.Text.Json.JsonDocumentOptions { MaxDepth = 2100 });
    Check(!UniqueJsonFields.AreUnique(deepFields.RootElement), "Deep nested duplicate fields are rejected without recursion");
    using var deepUnique = System.Text.Json.JsonDocument.Parse(
        new string('[', 2000) + "null" + new string(']', 2000),
        new System.Text.Json.JsonDocumentOptions { MaxDepth = 2100 });
    Check(UniqueJsonFields.AreUnique(deepUnique.RootElement), "Deep unique JSON is accepted without recursion");
try
{
    var field = (char)34;
    var duplicateReport = Encoding.UTF8.GetString(reportFixture).Replace(
        $"{field}total{field}:1", $"{field}total{field}:1,{field}TOTAL{field}:2", StringComparison.Ordinal);
    EvidenceVerificationReport.Parse(Encoding.UTF8.GetBytes(duplicateReport));
    throw new InvalidOperationException("Duplicate report field accepted.");
}
catch (InvalidDataException) { }
foreach (var malformed in new[]
{
    "null", "[]", "{}", """{"format":3,"results":[]}""",
    """{"format":"astatradon-local-evidence-verification-v1","results":[null],"total":1,"matched":0}""",
    """{"format":"astatradon-local-evidence-verification-v1","results":[{"RecordId":"one","Result":"x","CheckedAtUtc":"2026-01-01T00:00:00+02:00","Match":true}],"total":1,"matched":1}""",
    """{"format":"astatradon-local-evidence-verification-v1","results":[],"total":"0","matched":0}"""
})
{
    bool rejected = false;
    try { EvidenceVerificationReport.Parse(Encoding.UTF8.GetBytes(malformed)); }
    catch (InvalidDataException) { rejected = true; }
    Check(rejected, "Evidence report rejects malformed structure or non-UTC timestamps");
}
var parsedReport = EvidenceVerificationReport.Parse(reportFixture);
Check(parsedReport.Count == 1 && EvidenceVerificationReport.Compare(parsedReport,
    [new("one", DateTimeOffset.UnixEpoch, false, "changed"), new("two", DateTimeOffset.UnixEpoch, true, "new")])
    .Contains("Изменился результат: 1"), "Evidence reports compare by record identity and outcome");
try
{
    EvidenceVerificationReport.Parse(JsonSerializer.SerializeToUtf8Bytes(new
    {
        format = EvidenceVerificationReport.Format, total = 2, matched = 1,
        results = new[] { new EvidenceVerificationResult("one", DateTimeOffset.UnixEpoch, true, "fixture") }
    }));
    throw new InvalidOperationException("Inconsistent report accepted");
}
catch (InvalidDataException) { }
Check(EvidenceVerificationReport.DescribeChanges(
    new Dictionary<string, EvidenceVerificationResult> { ["one"] = new("one", DateTimeOffset.UnixEpoch, true, "fixture") },
    [new("one", DateTimeOffset.UnixEpoch, false, "changed"), new("two", DateTimeOffset.UnixEpoch, true, "new")]).Count == 2 &&
    EvidenceVerificationReport.DescribeChanges(
    new Dictionary<string, EvidenceVerificationResult> { ["one"] = new("one", DateTimeOffset.UnixEpoch, true, "fixture") }, []).Count == 1,
    "Evidence comparison identifies changed, added and missing records");
bool invalidBatchOpened = false;
try
{
    await EvidenceVerificationBatch.RunAsync(["same", "same"], (_, _) =>
    {
        invalidBatchOpened = true;
        return Task.FromResult((true, "fixture"));
    });
    throw new InvalidOperationException("Duplicate selection accepted");
}
catch (ArgumentException) { }
Check(!invalidBatchOpened, "Evidence batch rejects duplicate IDs before opening files");
var batchResults = await EvidenceVerificationBatch.RunAsync(["match", "missing", "mismatch"], (id, _) =>
{
    if (id == "missing") throw new IOException("fixture");
    return Task.FromResult((id == "match", "fixture"));
});
Check(batchResults.Count == 3 && batchResults[0].Match && !batchResults[1].Match && !batchResults[2].Match,
    "Batch evidence verification preserves failures and continues through remaining records");
using (var batchCancellation = new CancellationTokenSource())
{
    batchCancellation.Cancel();
    try
    {
        await EvidenceVerificationBatch.RunAsync(["one"], (_, _) => Task.FromResult((true, "fixture")), cancellationToken: batchCancellation.Token);
        throw new InvalidOperationException("Cancelled evidence verification unexpectedly completed");
    }
    catch (OperationCanceledException) { }
}
var deadlineNow = DateTimeOffset.Parse("2026-12-24T12:00:00Z");
Check(TaskDeadlineAssessment.Evaluate("open", deadlineNow, deadlineNow) == TaskDeadlineState.Overdue &&
    TaskDeadlineAssessment.Evaluate("open", deadlineNow.AddHours(24), deadlineNow) == TaskDeadlineState.DueSoon &&
    TaskDeadlineAssessment.Evaluate("open", deadlineNow.AddHours(25), deadlineNow) == TaskDeadlineState.Scheduled &&
    TaskDeadlineAssessment.Evaluate("done", deadlineNow.AddDays(-1), deadlineNow) == TaskDeadlineState.Finished &&
    TaskDeadlineAssessment.Evaluate("open", null, deadlineNow) == TaskDeadlineState.Unscheduled,
    "Task deadlines distinguish overdue, upcoming, finished and unscheduled tasks");

var deadlineTasks = new[] { ("later", (DateTimeOffset?)deadlineNow.AddDays(3), "open"),
    ("finished", (DateTimeOffset?)deadlineNow.AddDays(-2), "done"), ("late", (DateTimeOffset?)deadlineNow.AddDays(-1), "open"),
    ("soon", (DateTimeOffset?)deadlineNow.AddHours(1), "open"), ("none", (DateTimeOffset?)null, "open") };
Check(TaskDeadlineAssessment.MatchesFilter("open", deadlineNow.AddHours(-1), 1, "open", 1, true, deadlineNow) &&
      !TaskDeadlineAssessment.MatchesFilter("done", deadlineNow.AddHours(-1), 1, null, null, true, deadlineNow) &&
      !TaskDeadlineAssessment.MatchesFilter("open", null, 2, null, 1, false, deadlineNow) &&
      !TaskDeadlineAssessment.MatchesFilter("open", null, 1, "in_progress", null, false, deadlineNow),
    "Task filters combine status, priority and overdue state");
var deadlineSummaryTest = TaskDeadlineAssessment.Summarize(deadlineTasks, t => t.Item3, t => t.Item2, deadlineNow);
Check(deadlineSummaryTest.Overdue == 1 && deadlineSummaryTest.Finished == 1 &&
      deadlineSummaryTest.Unscheduled == 1 && TaskDeadlineAssessment.PriorityLabel(1) == "Высокий" &&
      TaskDeadlineAssessment.PriorityLabel(99) == "Неизвестный", "Deadline summary and priority labels");
Check(TaskDeadlineAssessment.Order(deadlineTasks, t => t.Item3, t => t.Item2, _ => 2, deadlineNow)
    .Select(t => t.Item1).SequenceEqual(["late", "soon", "later", "none", "finished"]),
    "Task deadline ordering keeps finished tasks last");

{
    var a = Guid.NewGuid(); var b = Guid.NewGuid(); var c = Guid.NewGuid();
    WorkflowTask[] tasks = [new(a, "done", [], true, "approved"), new(b, "open", [a], false, null), new(c, "open", [b], false, null)];
    var due = DateTimeOffset.UnixEpoch;
    var deadlines = new Dictionary<Guid, DateTimeOffset?> { [a] = due.AddHours(2), [b] = due, [c] = due.AddHours(1) };
    var conflictingTasks = new WorkflowTask[] { new(a, "open", [], false, null), tasks[1], tasks[2] };
    Check(OperationWorkflowAnalysis.RemainingChain(conflictingTasks, c).SequenceEqual(new[] { a, b, c }) &&
          OperationWorkflowAnalysis.RemainingChain(tasks, c).SequenceEqual(new[] { b, c }),
        "Workflow remaining chain excludes approved prerequisites");
    bool missingChainRejected = false;
    try { _ = OperationWorkflowAnalysis.RemainingChain([new(c, "open", [Guid.NewGuid()], false, null)], c); }
    catch (InvalidOperationException) { missingChainRejected = true; }
    Check(missingChainRejected, "Workflow remaining chain rejects missing prerequisites");
    var conflicts = OperationWorkflowAnalysis.DeadlineConflicts(conflictingTasks, deadlines);
    Check(conflicts.Count == 2 && conflicts.Any(x => x.Task == b && x.Prerequisite == a) &&
        conflicts.All(x => x.PrerequisiteDue > x.TaskDue), "Workflow flags prerequisites scheduled after dependent tasks");
    Check(OperationWorkflowAnalysis.DeadlineConflicts(tasks, deadlines).Count == 0 &&
        OperationWorkflowAnalysis.DeadlineConflicts(conflictingTasks, new Dictionary<Guid, DateTimeOffset?>()).Count == 0,
        "Workflow ignores completed prerequisites and missing deadlines");
    var transitive = OperationWorkflowAnalysis.DeadlineConflicts(conflictingTasks, deadlines);
    Check(transitive.Any(conflict => conflict.Task == c && conflict.Prerequisite == a) &&
        !transitive.Any(conflict => conflict.Task == c && conflict.Prerequisite == b),
        "Workflow detects late indirect prerequisites without flagging earlier deadlines");
    var operationId = Guid.NewGuid();
    var report = WorkflowDeadlineReport.Export(operationId, conflictingTasks, deadlines, true);
    Check(WorkflowDeadlineReport.Verify(report, operationId, conflictingTasks, deadlines, true) &&
        !WorkflowDeadlineReport.Verify(report, operationId, conflictingTasks, deadlines, false) &&
        !WorkflowDeadlineReport.Verify(report, Guid.NewGuid(), conflictingTasks, deadlines, true),
        "Workflow deadline report binds operation and completeness");
    Check(!WorkflowDeadlineReport.Verify(report.Replace("astatradon.workflow.deadlines.v2", "modified"),
        operationId, conflictingTasks, deadlines, true), "Workflow deadline report rejects altered schema");
    var reordered = conflictingTasks.Reverse().Select(t => t with { Prerequisites = t.Prerequisites.Reverse().ToArray() }).ToArray();
    Check(WorkflowDeadlineReport.Verify(report, operationId, reordered, deadlines, true),
        "Workflow deadline report is independent of task and prerequisite order");
    WorkflowTask[] branching = [new(a, "open", [], false, null), new(b, "open", [], false, null), new(c, "open", [a, b], false, null)];
    var branchReport = WorkflowDeadlineReport.Export(operationId, branching, deadlines, false);
    var branchReordered = branching.Reverse().Select(t => t with { Prerequisites = t.Prerequisites.Reverse().ToArray() }).ToArray();
    Check(WorkflowDeadlineReport.Verify(branchReport, operationId, branchReordered, deadlines, false),
        "Workflow deadline report is stable across branching prerequisite permutations");
    var changedSnapshot = branching.Select(t => t.Id == a ? t with { Status = "in_progress" } : t).ToArray();
    Check(!WorkflowDeadlineReport.Verify(branchReport, operationId, changedSnapshot, deadlines, false),
        "Workflow deadline report binds task state even when conflicts do not change");
    var changedDates = new Dictionary<Guid, DateTimeOffset?>(deadlines) { [a] = due.AddHours(3) };
    Check(!WorkflowDeadlineReport.Verify(branchReport, operationId, branching, changedDates, false),
        "Workflow deadline report binds exact deadlines");
    var columns = OperationWorkflowAnalysis.GraphColumns(tasks.Reverse().ToArray());
    Check(columns[a] == 0 && columns[b] == 1 && columns[c] == 2, "Workflow graph columns follow dependencies regardless of input order");
    var cycleColumns = OperationWorkflowAnalysis.GraphColumns([new(a, "open", [b], false, null), new(b, "open", [a], false, null), new(c, "open", [], false, null)]);
    Check(cycleColumns[c] == 0 && cycleColumns[a] == 1 && cycleColumns[b] == 1, "Workflow graph groups unresolved cycles");
    Check(OperationWorkflowAnalysis.MissingPrerequisites([new(a, "open", [b], false, null)]).SequenceEqual(new[] { b }), "Workflow identifies missing prerequisite IDs");
    var result = OperationWorkflowAnalysis.Analyze(tasks);
    Check(!result.HasCycle && result.LongestChain.SequenceEqual(new[] { a, b, c }) &&
        result.Tasks.Single(t => t.Id == b).Ready && result.Tasks.Single(t => t.Id == c).Blocking.Contains(b),
        "Workflow identifies ready tasks and longest dependency chain");
    Check(OperationWorkflowAnalysis.CountDownstream(tasks, a) == 2 &&
        OperationWorkflowAnalysis.CountDownstream(tasks, c) == 0, "Workflow counts downstream unfinished tasks");
    WorkflowTask[] diamond = [new(a, "open", [], false, null),
        new(b, "open", [a], false, null), new(c, "open", [a], false, null),
        new(Guid.Empty, "open", [b, c], false, null)];
    Check(OperationWorkflowAnalysis.CountDownstream(diamond, a) == 3, "Workflow counts shared descendants once");
    var shortcut = Guid.NewGuid();
    WorkflowTask[] uneven = [new(a, "open", [], false, null), new(b, "open", [a], false, null),
        new(c, "done", [b], false, null), new(shortcut, "open", [a, c], false, null)];
    Check(OperationWorkflowAnalysis.DownstreamTasks(uneven, a).SequenceEqual(new[] { b, shortcut }),
        "Workflow orders dependencies before tasks with shortcut edges");
    var affected = OperationWorkflowAnalysis.DownstreamTasks(diamond, a);
    Check(affected.Count == 3 && affected.Distinct().Count() == 3 && affected[^1] == Guid.Empty,
        "Workflow lists affected tasks breadth-first without duplicates");
    Check(OperationWorkflowAnalysis.DownstreamTasks(tasks, a).SequenceEqual(new[] { b, c }),
        "Workflow returns affected tasks in dependency order");
    Check(OperationWorkflowAnalysis.UnresolvedPrerequisites(diamond, Guid.Empty).SequenceEqual(new[] { a, b, c }),
        "Workflow orders unresolved prerequisites and deduplicates shared ancestors");
    Check(OperationWorkflowAnalysis.UnresolvedPrerequisites(tasks, c).SequenceEqual(new[] { b }),
        "Workflow excludes completed approved prerequisites");
    Check(OperationWorkflowAnalysis.UnresolvedPrerequisites([new(a, "open", [b], false, null)], a).SequenceEqual(new[] { b }),
        "Workflow includes missing prerequisite identifiers");
    Check(OperationWorkflowAnalysis.UnresolvedPrerequisites([new(a, "open", [b], false, null), new(b, "open", [a], false, null)], a).SequenceEqual(new[] { b }),
        "Workflow prerequisite traversal terminates on cycles");
    var rejected = OperationWorkflowAnalysis.Analyze([new(a, "done", [], true, "rejected"), tasks[1]]);
    Check(!rejected.Tasks.Single(t => t.Id == b).Ready, "Workflow requires approved independent review");
    var cyclic = OperationWorkflowAnalysis.Analyze([new(a, "open", [b], false, null), new(b, "open", [a], false, null)]);
    Check(cyclic.HasCycle && cyclic.LongestChain.Count == 0, "Workflow detects cycles");
    var cyclePath = OperationWorkflowAnalysis.FindCycle([new(a, "open", [b], false, null), new(b, "open", [a], false, null)]);
    Check(cyclePath.Count == 3 && cyclePath[0] == cyclePath[^1] && cyclePath.Contains(a) && cyclePath.Contains(b),
        "Workflow returns a closed path for a dependency cycle");
    Check(OperationWorkflowAnalysis.FindCycle(tasks).Count == 0 &&
        OperationWorkflowAnalysis.FindCycle([new(a, "open", [a], false, null)]).SequenceEqual(new[] { a, a }) &&
        OperationWorkflowAnalysis.FindCycle([new(a, "open", [b], false, null)]).Count == 0,
        "Workflow distinguishes self cycles, missing tasks and acyclic dependencies");
    using var fields = JsonDocument.Parse("""[{"status":"open","requiresIndependentReview":false,"reviewDecision":null,"dependsOn":[],"dueAt":null},{"status":"open","requiresIndependentReview":false,"reviewDecision":null,"dependsOn":[],"dueAt":"2026-01-01T12:00:00"},{"status":"open","requiresIndependentReview":false,"reviewDecision":null,"dependsOn":["bad"],"dueAt":null}]""");
    var fieldRows = fields.RootElement.EnumerateArray().ToArray();
    Check(WorkflowTaskFields.IsValid(fieldRows[0]) && !WorkflowTaskFields.IsValid(fieldRows[1]) &&
          !WorkflowTaskFields.IsValid(fieldRows[2]), "Workflow analysis rejects ambiguous deadlines and invalid dependencies");
    var pages = new WorkflowTaskPageAccumulator<Guid>(id => id, 4);
    pages.AddPage(new[] { a, b }, 2);
    pages.AddPage(new[] { b, c }, 2);
    Check(pages.HasDuplicates && pages.MayHaveMore && pages.Items.SequenceEqual(new[] { a, b, c }),
        "Workflow task paging detects concurrent duplicates and preserves unique tasks");
    var completePages = new WorkflowTaskPageAccumulator<Guid>(id => id, 4);
    completePages.AddPage(new[] { a, b }, 2);
    completePages.AddPage(new[] { c }, 2);
    Check(!completePages.MayHaveMore && !completePages.HasDuplicates && completePages.Items.Count == 3,
        "Workflow task paging recognizes a complete final page");
    var boundedPages = new WorkflowTaskPageAccumulator<Guid>(id => id, 3);
    boundedPages.AddPage(new[] { a, b }, 2);
    boundedPages.AddPage(new[] { c, Guid.NewGuid() }, 2);
    Check(boundedPages.Items.Count == 3 && boundedPages.LimitReached && boundedPages.MayHaveMore,
        "Workflow task paging reports a capped incomplete result");
    var invalidPages = new WorkflowTaskPageAccumulator<Guid>(id => id);
    try { invalidPages.AddPage(new[] { a, Guid.Empty }, 2); throw new Exception("Empty task ID accepted"); }
    catch (InvalidDataException) { }
    Check(invalidPages.Items.Count == 0 && invalidPages.MayHaveMore,
        "Workflow task paging rejects invalid pages atomically");
    var independent = Guid.NewGuid(); var dependent = Guid.NewGuid();
    var mixed = OperationWorkflowAnalysis.Analyze([new(a, "open", [b], false, null), new(b, "open", [a], false, null),
        new(independent, "open", [], false, null), new(dependent, "open", [a], false, null)]);
    Check(mixed.HasCycle && mixed.Tasks.Single(t => t.Id == independent).Ready &&
        !mixed.Tasks.Single(t => t.Id == dependent).Ready, "Unrelated tasks remain ready when another component has a cycle");
    var independentChild = Guid.NewGuid();
    var partialChain = OperationWorkflowAnalysis.Analyze([new(a, "open", [b], false, null),
        new(b, "open", [a], false, null), new(independent, "open", [], false, null),
        new(independentChild, "open", [independent], false, null), new(dependent, "open", [a], false, null)]);
    Check(partialChain.HasCycle && partialChain.LongestChain.SequenceEqual(new[] { independent, independentChild }),
        "Workflow preserves valid chains outside cyclic components");
    var missing = OperationWorkflowAnalysis.Analyze([new(a, "open", [b], false, null)]);
    Check(!missing.Tasks[0].Ready, "Workflow treats missing prerequisites as blockers");
    Check(!missing.HasCycle && missing.LongestChain.Count == 0,
        "Missing prerequisites do not produce a valid chain or a cycle");
    var missingChild = Guid.NewGuid();
    var incomplete = OperationWorkflowAnalysis.Analyze([new(a, "open", [b], false, null),
        new(missingChild, "open", [a], false, null), new(c, "open", [], false, null)]);
    Check(!incomplete.HasCycle && incomplete.LongestChain.SequenceEqual(new[] { c }) &&
        !incomplete.Tasks.Single(t => t.Id == missingChild).Ready,
        "Missing prerequisites block downstream chains while independent tasks remain visible");

}
{
    Check(!ReportPreflight.IsValidReason("Причина\n") && !ReportPreflight.IsValidReason("Причина\u0085") &&
        !ReportPreflight.IsValidReason("\tПричина"), "Reasons reject surrounding line separators and tabs");
    Check(ReportPreflight.IsValidReason("Проверены источники") &&
        !ReportPreflight.IsValidReason("Проверка\nподмена") &&
        !ReportPreflight.IsValidReason("Проверка\u202Eподмена"),
        "Task status reasons reject multiline and hidden formatting");
    Check(ReportPreflight.IsValidReason(new string('x', 800), 800) &&
        !ReportPreflight.IsValidReason(new string('x', 801), 800) &&
        !ReportPreflight.IsValidReason("Rekey\nreason", 800) &&
        !ReportPreflight.IsValidReason("Rekey\u202Ereason", 800),
        "Vault rekey reasons enforce length and safe single-line text");
    var operationReceiptId = Guid.NewGuid();
    var workflowRequestId = Guid.NewGuid();
    var boundReceipt = JsonSerializer.SerializeToElement(new { operationId = operationReceiptId, requestId = workflowRequestId });
    Check(WorkflowCreationReceipt.MatchesRequest(boundReceipt, operationReceiptId, workflowRequestId) &&
        !WorkflowCreationReceipt.MatchesRequest(boundReceipt, Guid.NewGuid(), workflowRequestId) &&
        !WorkflowCreationReceipt.MatchesRequest(boundReceipt, operationReceiptId, Guid.NewGuid()) &&
        !WorkflowCreationReceipt.MatchesRequest(boundReceipt, Guid.Empty, workflowRequestId),
        "Workflow receipt binds operation and request identifiers");
    var receiptIds = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
    var receipt = JsonSerializer.SerializeToElement(new
    {
        templateId = "evidence_intake_v1",
        tasks = receiptIds.Select((id, i) => new { id, title = AstatRadon.Core.Tools.WorkflowTemplates.Get("evidence_intake_v1")[i].Title, description = AstatRadon.Core.Tools.WorkflowTemplates.Get("evidence_intake_v1")[i].Description, priority = AstatRadon.Core.Tools.WorkflowTemplates.Get("evidence_intake_v1")[i].Priority, requiresIndependentReview = i == 3,
            dependsOn = i == 0 ? Array.Empty<Guid>() : new[] { receiptIds[i - 1] } })
    });
    Check(WorkflowCreationReceipt.MatchesLinearTemplate(receipt, "evidence_intake_v1", 4) &&
        !WorkflowCreationReceipt.MatchesLinearTemplate(receipt, "evidence_intake_v1", 3) &&
        !WorkflowCreationReceipt.MatchesLinearTemplate(receipt, "unknown", 4),
        "Template receipts require registered size, dependencies and independent review");
    var duplicateReceiptText = receipt.GetRawText().Replace("\"templateId\":", "\"templateId\":\"evidence_intake_v1\",\"templateId\":", StringComparison.Ordinal);
    using (var duplicateReceipt = JsonDocument.Parse(duplicateReceiptText))
        Check(!WorkflowCreationReceipt.MatchesLinearTemplate(duplicateReceipt.RootElement, "evidence_intake_v1", 4),
            "Workflow receipts reject duplicate JSON fields");
    var workflowBytes = CustomWorkflowDefinition.Export([new("Sources", "Record source details", 1, [], false),
        new("Review", "Review source details", 2, [0], true)]);
    Check(CustomWorkflowDefinition.Import(workflowBytes).Length == 2, "Custom workflow JSON round trips");
    var duplicateWorkflow = Encoding.UTF8.GetString(workflowBytes).Replace("\"Priority\":", "\"Priority\": 1, \"Priority\":", StringComparison.Ordinal);
    try { CustomWorkflowDefinition.Import(Encoding.UTF8.GetBytes(duplicateWorkflow)); throw new Exception("Duplicate workflow fields accepted"); }
    catch (InvalidDataException) { }
    try { CustomWorkflowDefinition.Import(new byte[CustomWorkflowDefinition.MaximumJsonBytes + 1]); throw new Exception("Oversized workflow accepted"); }
    catch (InvalidDataException) { }
    var quote = (char)34;
    var unexpectedWorkflow = Encoding.UTF8.GetString(workflowBytes).Replace($"{quote}Title{quote}:", $"{quote}Unexpected{quote}: 1, {quote}Title{quote}:", StringComparison.Ordinal);
    try { CustomWorkflowDefinition.Import(Encoding.UTF8.GetBytes(unexpectedWorkflow)); throw new Exception("Unknown workflow fields accepted"); }
    catch (JsonException) { }
    CustomWorkflowStep[] valid = [new("Sources", "Record source details", 1, [], false),
        new("Review", "Independent review", 2, [0], true)];
    Check(CustomWorkflowDefinition.Validate([valid[0], valid[1] with { Title = "", Priority = 9 }]).Count == 2,
        "Custom workflow validation identifies step errors");
    Check(CustomWorkflowDefinition.IsValid(valid), "Custom workflow accepts ordered review steps");
    Check(!CustomWorkflowDefinition.IsValid([valid[0] with { Title = "Bad\0title" }, valid[1]]) &&
          !CustomWorkflowDefinition.IsValid([valid[0] with { Description = "Bad\u001bdescription" }, valid[1]]) &&
          CustomWorkflowDefinition.IsValid([valid[0] with { Description = "First line\nSecond line" }, valid[1]]),
        "Custom workflow rejects control characters while preserving multiline descriptions");
    Check(!CustomWorkflowDefinition.IsValid([valid[0] with { Title = "Hidden\u202Etitle" }, valid[1]]) &&
          !CustomWorkflowDefinition.IsValid([valid[0] with { Description = "Hidden\u202Edescription" }, valid[1]]) &&
          !CustomWorkflowDefinition.IsValid([valid[0] with { Title = "Bad\uD800title" }, valid[1]]) &&
          CustomWorkflowDefinition.IsValid([valid[0] with { Description = "Valid \uD83D\uDE00 description" }, valid[1]]),
        "Custom workflow rejects hidden formatting and invalid UTF-16");
    Check(!CustomWorkflowDefinition.IsValid([valid[0], valid[1] with { DependsOn = [1] }]),
        "Custom workflow rejects cyclic dependencies");
    Check(!CustomWorkflowDefinition.IsValid([valid[0], valid[1] with { DependsOn = [0, 0] }]),
        "Custom workflow rejects duplicate dependencies");
    var draft = new[] { valid[0] with { Title = "", Description = "" }, valid[1] };
    var draftBytes = CustomWorkflowDefinition.ExportDraft(draft);
    Check(CustomWorkflowDefinition.ImportDraft(draftBytes)[0].Title == "" &&
          !CustomWorkflowDefinition.IsValid(CustomWorkflowDefinition.ImportDraft(draftBytes)),
        "Incomplete workflow drafts round trip without becoming valid submissions");
    try { CustomWorkflowDefinition.Import(draftBytes); throw new Exception("Incomplete submission accepted"); }
    catch (InvalidDataException) { }
    try { CustomWorkflowDefinition.ExportDraft([draft[0] with { DependsOn = [0] }, draft[1]]); throw new Exception("Invalid draft graph accepted"); }
    catch (InvalidDataException) { }
    try { CustomWorkflowDefinition.ExportDraft([draft[0] with { Title = "Bad\u202Etitle" }, draft[1]]); throw new Exception("Unsafe draft accepted"); }
    catch (InvalidDataException) { }
    var graph = new[] { valid[0], valid[1], valid[1] with { DependsOn = [0, 1] } };
    Check(CustomWorkflowDefinition.TryDuplicate(graph, 0, out var duplicated) &&
          duplicated.Length == 4 && duplicated[3].DependsOn!.SequenceEqual(new[] { 0, 2 }) &&
          duplicated[1].DependsOn!.Length == 0,
        "Duplicating workflow steps preserves original references");
    Check(CustomWorkflowDefinition.TryDuplicate(graph, 1, out var linkedCopy) &&
          linkedCopy[2].DependsOn!.SequenceEqual(new[] { 0 }) &&
          !ReferenceEquals(linkedCopy[1].DependsOn, linkedCopy[2].DependsOn),
        "Duplicated dependency arrays are independent");
    Check(!CustomWorkflowDefinition.TryDuplicate(graph, -1, out _) &&
          !CustomWorkflowDefinition.TryDuplicate(Enumerable.Repeat(valid[0], 20).ToArray(), 0, out _),
        "Workflow duplication respects bounds");
    var movable = new CustomWorkflowStep[] { valid[0], valid[1] with { DependsOn = [] }, valid[1] with { DependsOn = [0] } };
    Check(CustomWorkflowDefinition.TryMove(movable, 0, 1, out var moved) &&
          moved[2].DependsOn!.SequenceEqual(new[] { 1 }) && moved[1].Title == movable[0].Title,
        "Custom workflow reorders steps and preserves dependencies");
    var unfinished = new[] { movable[0] with { Title = "", Description = "" }, movable[1] };
    Check(CustomWorkflowDefinition.TryMove(unfinished, 0, 1, out var unfinishedMoved) &&
          unfinishedMoved[1].Title == "",
        "Custom workflow can reorder incomplete drafts");
    Check(!CustomWorkflowDefinition.IsValid(unfinishedMoved) &&
          !CustomWorkflowDefinition.TryMove([movable[0], movable[1] with { DependsOn = [1] }], 0, 1, out _),
        "Incomplete drafts still require validation and invalid dependency graphs cannot move");
    Check(!CustomWorkflowDefinition.TryMove(movable, 0, 2, out _) &&
          !CustomWorkflowDefinition.TryMove(movable, 0, -1, out _),
        "Custom workflow rejects moves across dependencies and boundaries");
    Check(!CustomWorkflowDefinition.IsValid([valid[0], valid[1] with { Priority = 4 }]),
        "Custom workflow rejects invalid priority");
}
Check(RoomHistoryGap.MayHaveGap(0, 100, 200) && !RoomHistoryGap.MayHaveGap(-1, 100, 200) && !RoomHistoryGap.MayHaveGap(50, 99, 60) &&
      !RoomHistoryGap.MayHaveGap(50, 100, 50) && RoomHistoryGap.MayHaveGap(50, 100, 60),
    "Room history detects a possible gap only after a full newer page");
Check(!RoomHistoryGap.ReachedPrevious(0, 100, 60) && RoomHistoryGap.ReachedPrevious(0, 20, 60) &&
      !RoomHistoryGap.ReachedPrevious(50, 100, 60) && RoomHistoryGap.ReachedPrevious(50, 100, 50) &&
      RoomHistoryGap.ReachedPrevious(50, 20, 60), "Room history resolves gaps on overlap or end of history");
var difference = ReportVersionComparison.Compare("a\r\nb\r\nc", "a\nx\nc");
Check(difference.FirstChangedLine == 2 && difference.Removed.SequenceEqual(new[] { "b" }) &&
    difference.Added.SequenceEqual(new[] { "x" }), "Report version comparison identifies changed lines");
var identical = ReportVersionComparison.Compare("a\r\nb", "a\nb");
Check(identical.Removed.Count == 0 && identical.Added.Count == 0, "Report comparison normalizes line endings");
var appended = ReportVersionComparison.Compare("a", "a\nb");
Check(appended.FirstChangedLine == 2 && appended.Removed.Count == 0 && appended.Added.Single() == "b", "Report comparison detects appended lines");

Check(ReportVersionComparison.OnlyLineEndingsChanged("a\r\nb", "a\nb") &&
      ReportVersionComparison.OnlyLineEndingsChanged("a\u2028b", "a\nb") &&
      !ReportVersionComparison.OnlyLineEndingsChanged("a\nb", "a\nb") &&
      !ReportVersionComparison.OnlyLineEndingsChanged("a\r\nb", "a\nc"),
    "Report comparison distinguishes separator-only changes from content changes");
var separated = ReportVersionComparison.CompareChanges("a\nb\nc\nd", "A\nb\nc\nD");
Check(!separated.UsedSingleRangeFallback && separated.Changes.Count == 2 &&
    separated.Changes[1].BeforeLine == 4 && separated.Changes[1].Added.Single() == "D",
    "Report comparison separates changes around unchanged lines");
var largeComparison = ReportVersionComparison.CompareChanges(string.Concat(Enumerable.Repeat("a\n", 1100)), string.Concat(Enumerable.Repeat("b\n", 1100)));
Check(largeComparison.UsedSingleRangeFallback && largeComparison.Changes.Count == 1,
    "Report comparison bounds memory for large line counts");

{
    var id = Guid.NewGuid();
    const string before = "a\nb";
    const string after = "a\nx";
    static string HashReport(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    var diff = ReportVersionComparison.CompareChanges(before, after);
    var artifact = System.Text.Json.JsonSerializer.Serialize(new
    {
        format = "astatradon-report-comparison-v1", comparedAtUtc = DateTimeOffset.UtcNow, operationId = id,
        before = new { version = 1, sha256 = HashReport(before) },
        after = new { version = 2, sha256 = HashReport(after) },
        diff.UsedSingleRangeFallback, diff.Changes
    });
    bool VerifyArtifact(string value) => ReportComparisonArtifact.Verify(value, id, 1, before, HashReport(before), 2, after, HashReport(after));
    Check(!VerifyArtifact(null!), "Report comparison rejects missing JSON");
    var endingArtifact = ReportComparisonArtifact.Create(id, 1, "a\r\nb", HashReport("a\r\nb"),
        2, "a\nb", HashReport("a\nb"), DateTimeOffset.UtcNow);
    var endingNode = JsonNode.Parse(endingArtifact)!;
    Check(endingNode["onlyLineEndingsChanged"]!.GetValue<bool>() &&
        ReportComparisonArtifact.Verify(endingArtifact, id, 1, "a\r\nb", HashReport("a\r\nb"),
            2, "a\nb", HashReport("a\nb")), "Report comparison preserves line ending changes");
    endingNode["onlyLineEndingsChanged"] = false;
    Check(!ReportComparisonArtifact.Verify(endingNode.ToJsonString(), id, 1, "a\r\nb", HashReport("a\r\nb"),
        2, "a\nb", HashReport("a\nb")), "Report comparison rejects altered line ending flag");
    var serverResponse = System.Text.Json.JsonSerializer.SerializeToElement(new
    {
        operationId = id, before = new { version = 1, sha256 = HashReport(before) },
        after = new { version = 2, sha256 = HashReport(after) }, comparison = diff, onlyLineEndingsChanged = ReportVersionComparison.OnlyLineEndingsChanged(before, after)
    }, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
    Check(ReportComparisonResponse.Verify(serverResponse, id, 1, before, HashReport(before), 2, after, HashReport(after)) &&
          !ReportComparisonResponse.Verify(serverResponse, Guid.NewGuid(), 1, before, HashReport(before), 2, after, HashReport(after)) &&
          !ReportComparisonResponse.Verify(serverResponse, id, 1, before, HashReport(before), 2, "modified", HashReport(after)),
        "Server comparison is bound to the operation, hashes and source content");
    var changedResponse = System.Text.Json.Nodes.JsonNode.Parse(serverResponse.GetRawText())!;
    changedResponse["comparison"]!["usedSingleRangeFallback"] = true;
    Check(!ReportComparisonResponse.Verify(System.Text.Json.JsonSerializer.SerializeToElement(changedResponse),
        id, 1, before, HashReport(before), 2, after, HashReport(after)), "Server comparison rejects altered differences");
    var alteredEndings = JsonNode.Parse(serverResponse.GetRawText())!;
    alteredEndings["onlyLineEndingsChanged"] = !ReportVersionComparison.OnlyLineEndingsChanged(before, after);
    Check(!ReportComparisonResponse.Verify(System.Text.Json.JsonSerializer.SerializeToElement(alteredEndings),
        id, 1, before, HashReport(before), 2, after, HashReport(after)), "Server comparison rejects altered line ending flag");
    var extraResponse = System.Text.Json.Nodes.JsonNode.Parse(serverResponse.GetRawText())!;
    extraResponse["unexpected"] = true;
    Check(!ReportComparisonResponse.Verify(System.Text.Json.JsonSerializer.SerializeToElement(extraResponse),
        id, 1, before, HashReport(before), 2, after, HashReport(after)), "Server comparison rejects unexpected fields");
    var extraVersion = System.Text.Json.Nodes.JsonNode.Parse(serverResponse.GetRawText())!;
    extraVersion["before"]!["unexpected"] = true;
    Check(!ReportComparisonResponse.Verify(System.Text.Json.JsonSerializer.SerializeToElement(extraVersion),
        id, 1, before, HashReport(before), 2, after, HashReport(after)), "Server comparison rejects unexpected version fields");
    var duplicateResponse = "{\"operationId\":\"00000000-0000-0000-0000-000000000000\"," + serverResponse.GetRawText()[1..];
    using (var duplicateDoc = System.Text.Json.JsonDocument.Parse(duplicateResponse))
        Check(!ReportComparisonResponse.Verify(duplicateDoc.RootElement, id, 1, before, HashReport(before), 2, after, HashReport(after)),
            "Server comparison rejects duplicate fields");
    using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(artifact)))
        Check(await ReportContentIntegrity.VerifyExportAsync(stream, HashReport(artifact), maximumBytes: ReportComparisonArtifact.MaximumBytes),
            "Comparison export verifies complete UTF-8 bytes");
    using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(artifact)))
        Check(!await ReportContentIntegrity.VerifyExportAsync(stream, HashReport(artifact), maximumBytes: 2),
            "Comparison export respects explicit byte limit");
    using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(artifact + " ")))
        Check(!await ReportContentIntegrity.VerifyExportAsync(stream, HashReport(artifact), maximumBytes: ReportComparisonArtifact.MaximumBytes),
            "Comparison export rejects changed bytes");
    var createdArtifact = ReportComparisonArtifact.Create(id, 1, before, HashReport(before), 2, after, HashReport(after), DateTimeOffset.UtcNow);
    Check(VerifyArtifact(createdArtifact), "Exported report comparison verifies against original versions");
    try { ReportComparisonArtifact.Create(id, 2, after, HashReport(after), 1, before, HashReport(before), DateTimeOffset.UtcNow); throw new Exception("Reversed versions accepted"); }
    catch (ArgumentException) { }
    Check(VerifyArtifact(artifact), "Report comparison artifact verifies against source versions");
    var extra = System.Text.Json.Nodes.JsonNode.Parse(artifact)!;
    extra["unverifiedClaim"] = "verified";
    Check(!VerifyArtifact(extra.ToJsonString()), "Report comparison rejects unverified top-level claims");
    extra = System.Text.Json.Nodes.JsonNode.Parse(artifact)!;
    extra["before"]!["unverifiedClaim"] = "verified";
    Check(!VerifyArtifact(extra.ToJsonString()), "Report comparison rejects unverified version claims");
    var utcTimestamp = System.Text.Json.Nodes.JsonNode.Parse(artifact)!["comparedAtUtc"]!.GetValue<string>();
    var withoutOffset = System.Text.Json.Nodes.JsonNode.Parse(artifact)!;
    withoutOffset["comparedAtUtc"] = utcTimestamp[..^6];
    Check(!VerifyArtifact(withoutOffset.ToJsonString()), "Report comparison rejects timestamps without an offset");
    var nonUtc = System.Text.Json.Nodes.JsonNode.Parse(artifact)!;
    nonUtc["comparedAtUtc"] = "2026-12-28T12:00:00+02:00";
    Check(!VerifyArtifact(nonUtc.ToJsonString()), "Report comparison rejects non-UTC timestamps");
    var zulu = System.Text.Json.Nodes.JsonNode.Parse(artifact)!;
    zulu["comparedAtUtc"] = "2026-12-28T12:00:00Z";
    Check(VerifyArtifact(zulu.ToJsonString()), "Report comparison accepts explicit UTC timestamps");
    Check(!VerifyArtifact(artifact.Replace("\"Added\":[\"x\"]", "\"Added\":[\"y\"]")), "Report comparison rejects altered changes");
    Check(!ReportComparisonArtifact.Verify(artifact, Guid.NewGuid(), 1, before, HashReport(before), 2, after, HashReport(after)), "Report comparison rejects another operation");
    Check(!ReportComparisonArtifact.Verify(artifact, Guid.Empty, 1, before, HashReport(before), 2, after, HashReport(after)) &&
          !ReportComparisonArtifact.Verify(artifact, id, 0, before, HashReport(before), 2, after, HashReport(after)) &&
          !ReportComparisonArtifact.Verify(artifact, id, 2, after, HashReport(after), 1, before, HashReport(before)),
        "Report comparison requires an operation and ascending positive versions");
    Check(!VerifyArtifact("{"), "Report comparison rejects malformed JSON");
    Check(!VerifyArtifact(artifact + new string('\u3000', 2_700_000)),
        "Report comparison enforces the UTF-8 byte limit");
}

{
    var t = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
    using var messageFixture = JsonDocument.Parse("""[{"id":12,"createdAt":"2026-12-01T10:00:00Z","body":"private message"}]""");
    var roomEntry = ReportTimeline.ReadRoomMessages(messageFixture.RootElement.EnumerateArray(), "coordination").Single();
    Check(roomEntry.Kind == "MESSAGE" && roomEntry.Id == "12" && roomEntry.Label == "coordination",
        "Report timeline includes room metadata without message content");
    using var invalidDates = JsonDocument.Parse("""[{"id":1,"createdAt":"2026-01-01T10:00:00Z"},{"id":2,"createdAt":"2026-01-01T10:00:00"},{"id":0,"createdAt":"2026-01-01T10:00:00Z"},{"id":3,"createdAt":null},null]""");
    Check(ReportTimeline.CountInvalidDatedRecords(invalidDates.RootElement.EnumerateArray(), "EVENT", "createdAt", "action", true) == 3,
        "Report timeline counts malformed dated records without counting optional missing events");
    foreach (var unsafeLabel in new[] { "line\nnext", "hidden\u202Etext", "separator\u2028text", "tab\tvalue" })
{
    bool rejected = false;
    try { _ = ReportTimelineCsv.Export([new(t, "TASK", "id", unsafeLabel)]); }
    catch (ArgumentException) { rejected = true; }
    Check(rejected, "Timeline CSV rejects unsafe labels");
}
var reportTimelineCsv = ReportTimelineCsv.Export([new(t, "TASK", "id", "=SUM(\"x\")")]);
    Check(reportTimelineCsv.Contains("\"'=SUM(\"\"x\"\")\"") && reportTimelineCsv.StartsWith("time_utc,kind,id,label\n"),
        "Report timeline CSV escapes spreadsheet formulas and quotes");

    var original = new ReportTimelineEntry(t, "TASK", "a", "first");
    var conflicting = new ReportTimelineEntry(t, "TASK", "b", "second");
    var result = ReportTimeline.Reconcile([original, original, conflicting, conflicting with { Label = "changed" },
        new(t, "MATERIAL", "b", "independent")]);
    Check(result.Entries.Count == 2 && result.Conflicts.SequenceEqual(["TASK b"]) &&
        result.Entries.All(x => x.Kind != "TASK" || x.Id != "b"),
        "Report timeline collapses duplicate records and excludes conflicting identities");
}
Check(ReportCitationValidator.ExtractReferences("[MESSAGE 00042] [MESSAGE 42]").SequenceEqual(new[] { "MESSAGE|42" }) &&
      ReportCitationValidator.Validate(["[MESSAGE 42]"], ["MESSAGE|42"]).Unknown.Count == 0 &&
      ReportCitationValidator.Validate(["[MESSAGE 43]"], ["MESSAGE|42"]).Unknown.Count == 1 &&
      ReportCitationValidator.FindMalformedReportReferences("[MESSAGE 0] [MESSAGE invalid]").Count == 2,
    "Report message citations normalize numeric IDs and reject invalid references");
using (var messageFields = JsonDocument.Parse("""[{"id":1,"body":"Example","author":"Analyst","createdAt":"2026-01-01T00:00:00Z","materialId":null},{"id":2,"body":"Example","author":"Analyst","createdAt":"2026-01-01T00:00:00","materialId":null},{"id":3}]"""))
{
    var rows = messageFields.RootElement.EnumerateArray().ToArray();
    Check(ReportMessagePage.HasReportFields(rows[0]) && !ReportMessagePage.HasReportFields(rows[1]) &&
          !ReportMessagePage.HasReportFields(rows[2]), "Room report requires complete fields and UTC timestamps");
}
using (var pages = System.Text.Json.JsonDocument.Parse("""[{"id":7},{"id":9},{"id":9},{"id":0}]"""))
{
    var rows = pages.RootElement.EnumerateArray().ToArray();
    Check(ReportMessagePage.TryGetNextCursor(rows[..2], 10, out var cursor) && cursor == 7,
        "Room report accepts ascending pages and uses the oldest ID");
    Check(ReportMessagePage.TryGetNextCursor(Array.Empty<System.Text.Json.JsonElement>(), null, out var emptyCursor) && emptyCursor is null &&
        !ReportMessagePage.TryGetNextCursor(rows[..1], 0, out _) &&
        !ReportMessagePage.TryGetNextCursor(Enumerable.Repeat(rows[0], 101).ToArray(), null, out _),
        "Room report rejects invalid cursors and oversized pages");
    using var duplicateMessage = JsonDocument.Parse("""{"id":7,"id":8}""");
    Check(!ReportMessagePage.TryGetNextCursor([rows[0], duplicateMessage.RootElement], 10, out var rejectedCursor) &&
          rejectedCursor == 10, "Rejected message pages leave the cursor unchanged");
    Check(!ReportMessagePage.TryGetNextCursor(rows[..3], 10, out _) &&
        !ReportMessagePage.TryGetNextCursor(rows[..2], 9, out _) &&
        !ReportMessagePage.TryGetNextCursor(rows[3..], null, out _),
        "Room report rejects duplicate, overlapping and invalid message IDs");
}
var reportText = "Отчёт\nEvidence";
var reportHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(reportText)));
using (var zoneTest = System.Text.Json.JsonDocument.Parse("""[{"id":1,"createdAt":"2026-01-01T12:00:00"},{"id":2,"createdAt":"2026-01-01T12:00:00Z"},{"id":3,"createdAt":"2026-01-01T12:00:00-03:00"}]"""))
{
    var entries = ReportTimeline.Read(zoneTest.RootElement.EnumerateArray(), "EVENT", "createdAt", "action", true).ToArray();
    Check(entries.Length == 2 && entries.All(x => x.Time.Offset == TimeSpan.Zero) && entries[0].Id == "2",
        "Report timeline rejects ambiguous local timestamps");
}
{
    using var timelineJson = System.Text.Json.JsonDocument.Parse("""[{"id":2,"createdAt":"2026-01-01T04:00:00+02:00","action":"later"},{"id":1,"createdAt":"2026-01-01T01:00:00Z","action":"earlier"},{"id":0,"createdAt":"2026-01-01T00:00:00Z"},{"id":3,"createdAt":"invalid"},null]""");
    var timelineEntries = ReportTimeline.Order(ReportTimeline.Read(timelineJson.RootElement.EnumerateArray(), "EVENT", "createdAt", "action", true)).ToArray();
    Check(timelineEntries.Length == 2 && timelineEntries[0].Id == "1" && timelineEntries[1].Time.Offset == TimeSpan.Zero && timelineEntries[1].Id == "2",
        "Report timeline orders UTC timestamps and skips invalid records");
}
using (var reviewTimeline = System.Text.Json.JsonDocument.Parse("""[{"id":"00000000-0000-0000-0000-000000000001","submittedAt":"2026-01-01T00:00:00Z","reviewedAt":"2026-01-02T00:00:00Z","title":"Material","reviewStatus":"accepted"},{"id":"00000000-0000-0000-0000-000000000002","submittedAt":"2026-01-01T00:00:00Z","reviewedAt":null}]"""))
{
    var items = reviewTimeline.RootElement.EnumerateArray().ToArray();
    var entries = ReportTimeline.Order(ReportTimeline.Read(items, "MATERIAL", "submittedAt", "title")
        .Concat(ReportTimeline.Read(items, "MATERIAL_REVIEW", "reviewedAt", "reviewStatus"))).ToArray();
    Check(entries.Length == 3 && entries[2].Kind == "MATERIAL_REVIEW" && entries[2].Label == "accepted",
        "Report timeline includes recorded reviews and skips undecided materials");
}
{
    var operation = Guid.NewGuid();
    var material = Guid.NewGuid();
    var valid = System.Text.Json.JsonSerializer.Serialize(new { operationId = operation, materialId = material, reason = "Review source" });
    Check(ReportTransferMetadata.Parse(valid) is { } transfer && transfer.OperationId == operation &&
          transfer.MaterialId == material && transfer.Reason == "Review source", "Report transfer metadata preserves source identifiers");
    foreach (var reason in new[] { "short", " invalid reason", "invalid\nreason", "hidden\u202Ereason", new string('x', 501) })
    {
        var invalid = System.Text.Json.JsonSerializer.Serialize(new { operationId = operation, materialId = material, reason });
        Check(ReportTransferMetadata.Parse(invalid) is null, "Report rejects invalid transfer reasons");
    }
    Check(ReportTransferMetadata.Parse("[]") is null && ReportTransferMetadata.Parse("{") is null &&
          ReportTransferMetadata.Parse("{\"operationId\":1}") is null &&
          ReportTransferMetadata.Parse(new string('x', 16385)) is null,
        "Report transfer metadata rejects malformed and oversized records");
}
Check(!ReportContentIntegrity.Verify(new string((char)0xD800, 1), reportHash) &&
    !await ReportContentIntegrity.VerifyExportAsync(null!, reportHash), "Report integrity rejects invalid UTF-16 and missing streams");
Check(ReportContentIntegrity.Verify(reportText, reportHash.ToLowerInvariant()) &&
    !ReportContentIntegrity.Verify(reportText + "!", reportHash) &&
    !ReportContentIntegrity.Verify(reportText, reportHash[..62]) &&
    !ReportContentIntegrity.Verify(reportText, reportHash + "00") &&
    !ReportContentIntegrity.Verify(reportText, new string('Z', 64)) &&
    !ReportContentIntegrity.Verify(reportText, null), "Report content integrity validates UTF-8 and rejects tampering");
{
    var maximum = new string('я', 250000);
    var maximumHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(maximum)));
    var oversized = maximum + "я";
    var oversizedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(oversized)));
    Check(ReportContentIntegrity.Verify(maximum, maximumHash) &&
          !ReportContentIntegrity.Verify(oversized, oversizedHash),
        "Report integrity enforces the comparison size limit before hashing");
}

using (var exportedReport = new MemoryStream(Encoding.UTF8.GetBytes(reportText)))
    Check(await ReportContentIntegrity.VerifyExportAsync(exportedReport, reportHash), "Export verification checks exact UTF-8 bytes");
using (var alteredReport = new MemoryStream(Encoding.UTF8.GetBytes(reportText + "!")))
    Check(!await ReportContentIntegrity.VerifyExportAsync(alteredReport, reportHash), "Export verification rejects altered bytes");
using (var oversizedReport = new MemoryStream(new byte[1_000_001]))
    Check(!await ReportContentIntegrity.VerifyExportAsync(oversizedReport, reportHash), "Export verification bounds streamed bytes");

var protocolTimeline = new PcapTrafficTimeline();
var tsharkSummary = TsharkMetadataImport.Analyze("0\t192.0.2.1\t192.0.2.2\t\t\tTCP\n60.5\t\t\t2001:db8::1\t2001:db8::2\tUDP\ninvalid");
var tsharkNames = TsharkMetadataImport.Analyze("0\t192.0.2.1\t192.0.2.2\t\t\tTLS 1.3\n0\t2001:db8::1\t\t\t\tTCP");
var tsharkExport = TsharkMetadataImport.ExportSummary(tsharkNames, new string('a', 64));
var tsharkChanges = TsharkMetadataImport.Compare(tsharkNames, TsharkMetadataImport.Analyze("0\t\t\t\t\tUDP"));
var tsharkComparisonJson = TsharkMetadataImport.ExportComparison(tsharkNames, new string('a', 64),
    TsharkMetadataImport.Analyze("0\t\t\t\t\tUDP"), new string('b', 64));
var duplicateTsharkComparison = tsharkComparisonJson.Replace("\"schema\":", "\"schema\": \"duplicate\", \"schema\":");
Check(!TsharkMetadataImport.VerifyComparison(duplicateTsharkComparison, tsharkNames, new string('a', 64),
    TsharkMetadataImport.Analyze("0\t\t\t\t\tUDP"), new string('b', 64)),
    "TShark comparison rejects duplicate JSON fields");
Check(TsharkMetadataImport.VerifyComparison(tsharkComparisonJson, tsharkNames, new string('a', 64),
    TsharkMetadataImport.Analyze("0\t\t\t\t\tUDP"), new string('b', 64)) &&
    !TsharkMetadataImport.VerifyComparison(tsharkComparisonJson, tsharkNames, new string('c', 64),
        TsharkMetadataImport.Analyze("0\t\t\t\t\tUDP"), new string('b', 64)), "TShark comparison verifies both source hashes");
using (var comparisonDoc = System.Text.Json.JsonDocument.Parse(tsharkComparisonJson))
{
    Check(comparisonDoc.RootElement.GetProperty("baselineSha256").GetString() == new string('A', 64) &&
          comparisonDoc.RootElement.GetProperty("currentSha256").GetString() == new string('B', 64) &&
          comparisonDoc.RootElement.GetProperty("changes").GetArrayLength() == 2, "TShark comparison export binds both source hashes");
}
Check(tsharkChanges.Count == 2 && tsharkChanges.Single(c => c.Protocol == "UDP").Difference == 1 &&
    tsharkChanges.Single(c => c.Protocol == "TLS 1.3").Difference == -1, "TShark comparison detects added and removed protocols");
Check(tsharkExport.Contains("astatradon.tshark.summary.v1") && !tsharkExport.Contains("192.0.2.1") &&
    tsharkExport.Contains(new string('A', 64)), "TShark summary exports a fingerprint without addresses");
var bomTshark = System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes("0\t192.0.2.1\t192.0.2.2\t\t\tTCP")).ToArray();
Check(TsharkMetadataImport.AnalyzeUtf8(bomTshark).Rows == 1, "TShark import accepts UTF-8 BOM");
try { _ = TsharkMetadataImport.AnalyzeUtf8([0xFF, 0xFE, 0x00]); throw new Exception("Invalid UTF-8 accepted"); }
catch (System.Text.DecoderFallbackException) { }
Check(tsharkNames.Rows == 1 && tsharkNames.InvalidRows == 1 && tsharkNames.Protocols.ContainsKey("TLS 1.3"), "TShark protocol names with spaces and address families are handled");
Check(tsharkSummary is { Rows: 2, InvalidRows: 1 } && tsharkSummary.Protocols["TCP"] == 1 &&
    tsharkSummary.FirstUtc == DateTimeOffset.UnixEpoch && tsharkSummary.LastUtc == DateTimeOffset.UnixEpoch.AddSeconds(60.5),
    "Offline TShark import validates rows and summarizes timestamps and protocols");
try { _ = TsharkMetadataImport.Analyze(new string('x', TsharkMetadataImport.MaxBytes + 1)); throw new Exception("Oversized TShark export accepted"); }
catch (InvalidDataException) { }
protocolTimeline.Add(DateTimeOffset.UnixEpoch, "TCP");
protocolTimeline.Add(DateTimeOffset.UnixEpoch.AddSeconds(5), "UDP");
protocolTimeline.Add(DateTimeOffset.UnixEpoch, "IP protocol 99");
protocolTimeline.Add(DateTimeOffset.UnixEpoch.AddMinutes(1), "TCP");
var protocolMinutes = protocolTimeline.Snapshot();
Check(protocolMinutes.Count == 2 && protocolMinutes[0].Packets == 3 &&
      protocolMinutes[0].Protocols.GetValueOrDefault("TCP") == 1 &&
      protocolMinutes[0].Protocols.GetValueOrDefault("UDP") == 1 &&
      protocolMinutes[0].Protocols.GetValueOrDefault("Other") == 1 &&
      PcapTrafficTimeline.ExportProtocolCsv(protocolMinutes).Contains("1970-01-01T00:01:00Z,TCP,1"),
    "SPECTRE exports bounded per-protocol minute counts without arbitrary CSV fields");
try
{
    PcapTrafficTimeline.ExportProtocolCsv([new(DateTimeOffset.UnixEpoch, 1)
        { Protocols = new Dictionary<string, int> { ["=formula"] = 1 } }]);
    throw new Exception("Unsafe protocol accepted");
}
catch (ArgumentException) { }
var bursts = PcapTrafficTimeline.FindBursts([
    new(DateTimeOffset.UnixEpoch, 10), new(DateTimeOffset.UnixEpoch.AddMinutes(1), 12),
    new(DateTimeOffset.UnixEpoch.AddMinutes(2), 120)]);
Check(bursts.Count == 1 && bursts[0].Packets == 120 && bursts[0].Ratio == 10,
    "SPECTRE flags bounded traffic bursts against observed-minute median");
Check(PcapTrafficTimeline.FindBursts([new(DateTimeOffset.UnixEpoch, 1000)]).Count == 0,
    "SPECTRE does not infer a baseline from insufficient minutes");
try { _ = PcapTrafficTimeline.FindBursts([new(DateTimeOffset.UnixEpoch, -1)]); throw new Exception("Negative packet count accepted"); }
catch (ArgumentException) { }

var burstReport = new PcapMetadataReport("PCAP", "Ethernet", 142, 0, 0, null, null,
    new Dictionary<string, int>(), [], [], [], "") { TrafficTimeline = [
        new(DateTimeOffset.UnixEpoch, 10), new(DateTimeOffset.UnixEpoch.AddMinutes(1), 12),
        new(DateTimeOffset.UnixEpoch.AddMinutes(2), 120)] };
var burstHash = new string('a', 64);
var burstJson = PcapTrafficTimeline.ExportBurstReview(burstReport, burstHash, 100, 3, DateTimeOffset.UnixEpoch);
Check(PcapTrafficTimeline.VerifyBurstReview(burstJson, burstReport, burstHash, 100, 3) &&
    !PcapTrafficTimeline.VerifyBurstReview(burstJson, burstReport, burstHash, 101, 3) &&
    !PcapTrafficTimeline.VerifyBurstReview(burstJson, burstReport, new string('b', 64), 100, 3),
    "SPECTRE burst review binds thresholds and capture hash");

var cerberusFixture = new CerberusObservationSummary(3, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddSeconds(2),
    new Dictionary<string, int> { ["monitor started"] = 1, ["process added"] = 1, ["monitor ended"] = 1 },
    true, new string('c', 64), []);
var cerberusLead = CerberusObservationReport.CreateMaterial(cerberusFixture);
Check(cerberusLead.Classification == "lead" && cerberusLead.Sha256 == new string('c', 64) &&
    cerberusLead.Summary.Contains("process added"), "CERBERUS lead retains log hash and event counts");
try { _ = CerberusObservationReport.CreateMaterial(cerberusFixture with { SourceSha256 = "invalid" }); throw new Exception("Invalid log hash accepted"); }
catch (ArgumentException) { }

var signalFixture = new PcapMetadataReport("PCAP", "Ethernet", 4, 0, 0, null, null,
    new Dictionary<string, int>(), [], [], [new("DNS response", "example.org · A · NXDOMAIN · 2 пак."),
    new("HTTP response", "503 · 1 пак."), new("HTTP response", "200 · 3 пак.")], "bounded");
var signalLead = SpectreMaterialSummary.Create(signalFixture, new string('b', 64));
Check(signalLead.Summary.Contains("Ошибка DNS") && signalLead.Summary.Contains("Ошибка HTTP") &&
    !signalLead.Summary.Contains("example.org"), "SPECTRE lead includes signal categories without queried names");
var assessmentJson = SpectreObservedSignals.ExportAssessment(signalFixture, new string('b', 64), DateTimeOffset.UnixEpoch);
Check(assessmentJson.Contains("Ошибка DNS") == false && !assessmentJson.Contains("example.org") &&
    assessmentJson.Contains(new string('B', 64)), "SPECTRE assessment exports hash without queried names");
using (var assessmentDoc = JsonDocument.Parse(assessmentJson))
    Check(assessmentDoc.RootElement.GetProperty("categories").GetArrayLength() == 2 &&
        assessmentDoc.RootElement.GetProperty("schema").GetString() == "astatradon.spectre.assessment.v3",
        "SPECTRE assessment exports aggregate categories");
var observedSignals = SpectreObservedSignals.Evaluate(signalFixture);
Check(observedSignals.Count == 2 && observedSignals.All(s => s.Limitation.Length > 0),
    "SPECTRE flags observed DNS and HTTP errors with explicit limitations");
var weightedSignals = SpectreObservedSignals.Evaluate(signalFixture with
{
    ApplicationMetadata = [
        new("DNS response", "NXDOMAIN.example · A · NOERROR · 4 пак.") { PacketOccurrences = 4 },
        new("DNS response", "example.org · A · SERVFAIL · 7 пак.") { PacketOccurrences = 7 },
        new("HTTP response", "503 · 12 пак.") { PacketOccurrences = 12 },
        new("HTTP response", "5xx · 1 пак.")
    ]
});
Check(weightedSignals.Count == 2 && weightedSignals.Single(s => s.Category == "Ошибка DNS").PacketOccurrences == 7 &&
      weightedSignals.Single(s => s.Category == "Ошибка HTTP").PacketOccurrences == 12,
    "SPECTRE distinguishes response codes from names and preserves packet counts");
var spectreFixture = new PcapMetadataReport("PCAP", "Ethernet", 3, 0, 0, DateTimeOffset.UnixEpoch,
    DateTimeOffset.UnixEpoch.AddMinutes(2), new Dictionary<string, int> { ["TCP"] = 3 },
    [new("192.0.2.1", 3)], [], [], "bounded") { SummaryPacketCount = 3,
        FirstSummaryPacketUtc = DateTimeOffset.UnixEpoch, LastSummaryPacketUtc = DateTimeOffset.UnixEpoch.AddMinutes(2) };
var spectreLead = SpectreMaterialSummary.Create(spectreFixture, new string('a', 64));
Check(spectreLead.Classification == "lead" && spectreLead.Sha256 == new string('a', 64) &&
    !spectreLead.Summary.Contains("192.0.2.1") && spectreLead.Summary.Contains("TCP"),
    "SPECTRE operation summary preserves capture hash without endpoint addresses");
var limitedLead = SpectreMaterialSummary.Create(spectreFixture with { UnclassifiedPacketCount = 4, SummaryTimestampsIncomplete = true }, new string('a',64));
Check(limitedLead.Summary.Contains("Неклассифицировано пакетов: 4") && limitedLead.Summary.Contains("неполные"),
    "SPECTRE material includes capture quality limitations");
try { _ = SpectreMaterialSummary.Create(spectreFixture, "invalid"); throw new Exception("Invalid capture hash accepted"); }
catch (ArgumentException) { }

var comparison = SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with {
    ProtocolCounts = new Dictionary<string, int> { ["UDP"] = 2 }, SummaryPacketCount = 2, TruncatedPacketCount = 1 });
Check(comparison.Protocols.Single(p => p.Protocol == "TCP").Difference == -3 &&
    comparison.Protocols.Single(p => p.Protocol == "UDP").Difference == 2 &&
    comparison.BeforePackets == 3 && comparison.AfterPackets == 2 && comparison.Limited,
    "SPECTRE compares protocol totals and flags incomplete captures");
Check(SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { TrafficTimelineTruncated = true }).Limitations.Count == 1 &&
      SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { TrafficTimelineTruncated = true }).Limited &&
      SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { TrafficTimelineTruncated = true }).BeforePackets == 3,
    "SPECTRE marks comparisons with truncated timelines as limited");
Check(SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { TcpReassemblyLimited = true }).Limitations.Count == 1 &&
      SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { TcpReassemblyLimited = true }).Limited,
    "SPECTRE propagates TCP reassembly limitations into comparisons.");
Check(comparison.BeforePacketsPerSecond == 3.0 / 120 && comparison.AfterPacketsPerSecond == 2.0 / 120,
    "SPECTRE normalizes observed packet rates by each capture span");
var spectreAssessmentJson = SpectreObservedSignals.ExportAssessment(spectreFixture, new string('a',64), DateTimeOffset.UnixEpoch);
var tcpAssessment = SpectreObservedSignals.ExportAssessment(spectreFixture with { TcpReassemblyLimited = true }, new string('a',64), DateTimeOffset.UnixEpoch);
Check(SpectreObservedSignals.VerifyAssessment(tcpAssessment, spectreFixture with { TcpReassemblyLimited = true }, new string('a',64)) &&
      !SpectreObservedSignals.VerifyAssessment(tcpAssessment, spectreFixture, new string('a',64)),
    "SPECTRE assessment binds TCP limitations.");
var legacyNode = System.Text.Json.Nodes.JsonNode.Parse(SpectreObservedSignals.ExportAssessment(spectreFixture, new string('a',64), DateTimeOffset.UnixEpoch))!.AsObject();
legacyNode["schema"] = "astatradon.spectre.assessment.v2";
legacyNode.Remove("TcpReassemblyLimited");
Check(SpectreObservedSignals.VerifyAssessment(legacyNode.ToJsonString(), spectreFixture, new string('a',64)) &&
      !SpectreObservedSignals.VerifyAssessment(legacyNode.ToJsonString(), spectreFixture with { TcpReassemblyLimited = true }, new string('a',64)),
    "Legacy SPECTRE assessments cannot hide TCP limitations.");
var limitedAssessment = SpectreObservedSignals.ExportAssessment(spectreFixture with { TruncatedPacketCount = 2, UnclassifiedPacketCount = 3, SummaryTimestampsIncomplete = true }, new string('a',64), DateTimeOffset.UnixEpoch);
Check(limitedAssessment.Contains("\"TruncatedPacketCount\": 2") && limitedAssessment.Contains("\"UnclassifiedPacketCount\": 3") &&
      limitedAssessment.Contains("\"SummaryTimestampsIncomplete\": true") &&
      !SpectreObservedSignals.VerifyAssessment(limitedAssessment, spectreFixture, new string('a',64)),
    "SPECTRE assessment includes capture quality limitations");
Check(SpectreObservedSignals.VerifyAssessment(spectreAssessmentJson, spectreFixture, new string('a',64)) &&
      !SpectreObservedSignals.VerifyAssessment(spectreAssessmentJson.Replace("astatradon.spectre.assessment.v3","modified"), spectreFixture, new string('a',64)) &&
      !SpectreObservedSignals.VerifyAssessment(spectreAssessmentJson, spectreFixture, new string('b',64)),
    "SPECTRE verifies assessment contents and capture hash");
using (var bounded = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("{}")))
    Check(await BoundedJsonReader.ReadAsync(bounded) == "{}", "Bounded JSON reads UTF-8");
using (var bom = new MemoryStream(new byte[] { 0xef, 0xbb, 0xbf, 0x7b, 0x7d }))
    Check(await BoundedJsonReader.ReadAsync(bom) == "{}", "Bounded JSON accepts UTF-8 BOM");
using (var customLimit = new MemoryStream(new byte[2]))
{
    try { _ = await BoundedJsonReader.ReadAsync(customLimit, maximumBytes: 1); throw new Exception("Custom limit ignored"); }
    catch (InvalidDataException) { }
}
using (var larger = new MemoryStream(new byte[BoundedJsonReader.MaximumExportBytes + 1]))
    Check((await BoundedJsonReader.ReadAsync(larger, maximumBytes: 300000)).Length == BoundedJsonReader.MaximumExportBytes + 1,
        "Bounded JSON respects a larger explicitly selected limit");
try { _ = await BoundedJsonReader.ReadAsync(Stream.Null, maximumBytes: 4_000_001); throw new Exception("Unbounded read accepted"); }
catch (ArgumentOutOfRangeException) { }
using (var oversized = new MemoryStream(new byte[BoundedJsonReader.MaximumExportBytes + 1]))
{
    try { _ = await BoundedJsonReader.ReadAsync(oversized); throw new Exception("Oversized JSON accepted"); }
    catch (InvalidDataException) { }
}
using (var invalidUtf8 = new MemoryStream(new byte[] { 0xff }))
{
    try { _ = await BoundedJsonReader.ReadAsync(invalidUtf8); throw new Exception("Invalid UTF-8 accepted"); }
    catch (System.Text.DecoderFallbackException) { }
}
using (var cancelled = new CancellationTokenSource())
{
    cancelled.Cancel();
    try { _ = await BoundedJsonReader.ReadAsync(Stream.Null, cancelled.Token); throw new Exception("Cancellation ignored"); }
    catch (OperationCanceledException) { }
}
var comparisonExport = SpectreComparisonExport.Create(spectreFixture, spectreFixture,
    new string('a', 64), new string('b', 64), DateTimeOffset.UnixEpoch);
Check(comparisonExport.Contains("astatradon.spectre.comparison.v1") &&
    comparisonExport.Contains(new string('a', 64).ToUpperInvariant()) &&
    !comparisonExport.Contains("192.0.2.1"), "SPECTRE exports hash-bound aggregate comparison without endpoints");
Check(SpectreComparisonExport.Verify(comparisonExport, spectreFixture, spectreFixture, new string('a',64), new string('b',64)) &&
      !SpectreComparisonExport.Verify(comparisonExport.Replace("astatradon.spectre.comparison.v1","modified"), spectreFixture, spectreFixture, new string('a',64), new string('b',64)) &&
      !SpectreComparisonExport.Verify(comparisonExport, spectreFixture, spectreFixture, new string('c',64), new string('b',64)),
    "SPECTRE verifies comparison contents and source hashes");
try { _ = SpectreComparisonExport.Create(spectreFixture, spectreFixture, "invalid", new string('b', 64), DateTimeOffset.UnixEpoch); throw new Exception("Invalid comparison hash accepted"); }
catch (ArgumentException) { }
var noSpan = SpectreCaptureComparer.Compare(spectreFixture,
    spectreFixture with { LastSummaryPacketUtc = spectreFixture.FirstSummaryPacketUtc });
Check(noSpan.AfterPacketsPerSecond is null, "SPECTRE does not invent a rate for zero duration");
var missingTimes = SpectreCaptureComparer.Compare(spectreFixture,
    spectreFixture with { SummaryTimestampsIncomplete = true });
Check(missingTimes.AfterPacketsPerSecond is null && missingTimes.Limited,
    "SPECTRE suppresses rates when matching packets lack timestamps");
try { _ = SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { AppliedPortFilter = 443 }); throw new Exception("Mismatched filters accepted"); }
catch (ArgumentException) { }
try { _ = SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { LinkType = "Raw IP" }); throw new Exception("Mismatched link types accepted"); }
catch (ArgumentException) { }
try { _ = SpectreCaptureComparer.Compare(spectreFixture, spectreFixture with { SummaryPacketCount = -1 }); throw new Exception("Negative count accepted"); }
catch (ArgumentException) { }
var csvTimeline = PcapTrafficTimeline.ExportCsv([new(DateTimeOffset.UnixEpoch.AddMinutes(1), 2), new(DateTimeOffset.UnixEpoch, 3)]);
Check(csvTimeline == "minute_utc,packets\n1970-01-01T00:00:00Z,3\n1970-01-01T00:01:00Z,2\n", "Capture timeline CSV exports all buckets in UTC order");

var capturedText = await BoundedTextCapture.ReadAsync(new StringReader(new string('x', 10000)), 10);
Check(capturedText.StartsWith(new string('x', 10) + "\n") && capturedText.Contains("вывод сокращён"), "Process output capture retains a bounded prefix");
Check(await BoundedTextCapture.ReadAsync(new StringReader("abc"), 3) == "abc", "Process output at exact limit is not marked truncated");
using (var captureCancellation = new CancellationTokenSource())
{
    captureCancellation.Cancel();
    try { _ = await BoundedTextCapture.ReadAsync(new StringReader("abc"), 3, captureCancellation.Token); throw new InvalidOperationException("Cancellation ignored."); }
    catch (OperationCanceledException) { }
}

Check(ReportMarkdown.Inline("hello\r\n# forged [link](url)<tag>") == @"hello  \# forged \[link\]\(url\)\<tag\>", "Report record fields cannot introduce Markdown blocks or links");
Check(ReportMarkdown.Inline("a\u2028b\u2029c\u202Etxt\u2069") == "a b ctxt", "Report fields remove Unicode direction controls and line separators");
Check(ReportMarkdown.Inline("a\u0085b") == "a b", "Report fields preserve separation across Unicode next-line");
Check(ReportMarkdown.Inline(null) == "—" && ReportMarkdown.Inline("a\0b") == "ab", "Report record fields handle missing and control characters");

var linkCitation = Guid.NewGuid().ToString("D");
Check(ReportCitationValidator.ExtractReferences($"[LINK {linkCitation}]").Contains($"LINK|{linkCitation}"), "Report references support entity links");
var citationId = Guid.NewGuid().ToString("D");
var citationCheck = AstatRadon.Core.Diagnostics.ReportCitationValidator.Validate(
    [$"[MATERIAL {citationId}]", "[EVENT 42] [TASK invalid]", "[EVENT 99]"],
    [$"MATERIAL|{citationId}", "EVENT|42"]);
Check(citationCheck.Unknown.SequenceEqual(new[] { "EVENT|99" }) && citationCheck.Malformed.Contains("[TASK invalid]"),
    "Report citations validate all sections and distinguish unknown and malformed references");

var referenceLimitText = string.Join(" ", Enumerable.Range(1, ReportCitationValidator.MaximumReferences)
    .Select(n => $"[EVENT {n}]"));
Check(ReportPreflight.Inspect(referenceLimitText).CanSave &&
      ReportPreflight.Inspect(referenceLimitText + " [EVENT 1]").CanSave &&
      ReportPreflight.Inspect(referenceLimitText + " [EVENT 2001]").TooManyReferences &&
      !ReportPreflight.Inspect(referenceLimitText + " [EVENT 2001]").CanSave,
    "Report preflight bounds distinct references and permits duplicates");
var findingMap = ReportCitationValidator.MapFindingReferences("[EVENT 42] known\n[EVENT 43] unknown\nUnreferenced", ["EVENT|42"]);
Check(ReportPreflight.Inspect(new string('x', ReportPreflight.MaximumCharacters + 1) + "[EVENT invalid]").TooLong && !ReportPreflight.Inspect(new string('x', ReportPreflight.MaximumCharacters + 1)).CanSave, "Oversized reports fail preflight before parsing");
using (var transferPage = JsonDocument.Parse("""[{"destinationMaterial":"11111111-1111-4111-8111-111111111111"},{"destinationMaterial":"22222222-2222-4222-8222-222222222222"}]"""))
{
    var rows = transferPage.RootElement.EnumerateArray().ToArray();
    var seen = new HashSet<Guid>();
    Check(ReportTransferPage.TryAccept(seen, [rows[0]]) &&
          !ReportTransferPage.TryAccept(seen, rows) && seen.Count == 1 &&
          ReportTransferPage.TryAccept(seen, [rows[1]]) && seen.Count == 2,
          "Transfer report rejects overlapping pages without partially accepting them");
}
using (var reviewPage = JsonDocument.Parse("""[{"destinationOperation":"11111111-1111-4111-8111-111111111111","destinationMaterial":"22222222-2222-4222-8222-222222222222","reason":"Valid reason","createdAt":"2026-01-01T00:00:00Z","reviewStatus":"pending","reviewReason":null,"reviewedAt":null}]"""))
{
    var rows = reviewPage.RootElement.EnumerateArray().ToArray();
    var seen = new HashSet<Guid>();
    Check(ReportTransferPage.TryAcceptReviewPage(seen, rows) && !ReportTransferPage.TryAcceptReviewPage(seen, rows),
        "Transfer review validates pending state and rejects duplicates");
    var invalidTime = JsonNode.Parse(rows[0].GetRawText())!;
    invalidTime["createdAt"] = "2026-01-01T00:00:00";
    using var unzoned = JsonDocument.Parse(invalidTime.ToJsonString());
    Check(!ReportTransferPage.TryAcceptReviewPage(new HashSet<Guid>(), [unzoned.RootElement]),
        "Transfer review rejects timestamps without UTC offset");
    var altered = JsonNode.Parse(rows[0].GetRawText())!;
    altered["reviewStatus"] = "accepted";
    using var invalid = JsonDocument.Parse(altered.ToJsonString());
    Check(!ReportTransferPage.TryAcceptReviewPage(new HashSet<Guid>(), [invalid.RootElement]),
        "Transfer review rejects decisions without review evidence");
}
using (var custodyBinding = JsonDocument.Parse("""[{"title":"Test material","reason":"Review scheduled","materialId":"11111111-1111-4111-8111-111111111111","verified":true,"events":[]},{"title":"Test material","reason":"Review scheduled","materialId":"11111111-1111-4111-8111-111111111111","verified":true,"events":[],"events":[]}]"""))
{
    var rows = custodyBinding.RootElement.EnumerateArray().ToArray();
    var material = Guid.Parse("11111111-1111-4111-8111-111111111111");
    Check(CustodyResponseBinding.Matches(rows[0], material) &&
          !CustodyResponseBinding.Matches(rows[0], Guid.NewGuid()) &&
          !CustodyResponseBinding.Matches(rows[1], material), "Custody response must match material and have unique fields");
}
using (var historyPage = JsonDocument.Parse("""[{"id":12},{"id":9},{"id":3},{"id":null}]"""))
{
    var rows = historyPage.RootElement.EnumerateArray().ToArray();
    using var duplicate = JsonDocument.Parse("""{"id":12,"ID":11}""");
    Check(!ReportHistoryPage.TryAccept(null, [duplicate.RootElement]) &&
          !ReportHistoryPage.TryAccept(0, []) &&
          !ReportHistoryPage.TryAccept(null, Enumerable.Repeat(rows[0], 201).ToArray()),
          "Report history rejects ambiguous fields and invalid page bounds");
    Check(ReportHistoryPage.TryAccept(null, [rows[0], rows[1]]) &&
          ReportHistoryPage.TryAccept(9, [rows[2]]) &&
          !ReportHistoryPage.TryAccept(12, [rows[0]]) &&
          !ReportHistoryPage.TryAccept(null, [rows[1], rows[0]]) &&
          !ReportHistoryPage.TryAccept(null, [rows[3]]), "Report history requires descending valid IDs");
}
using (var reviewPage = JsonDocument.Parse("""[{"title":"Test material","reason":"Review scheduled","materialId":"11111111-1111-4111-8111-111111111111","reviewDueAt":"2026-01-01T00:00:00Z"},{"title":"Test material","reason":"Review scheduled","materialId":"22222222-2222-4222-8222-222222222222","reviewDueAt":"2026-01-01T00:00:00Z"},{"title":"Test material","reason":"Review scheduled","materialId":"33333333-3333-4333-8333-333333333333","reviewDueAt":"2025-01-01T00:00:00Z"}]"""))
{
    var rows = reviewPage.RootElement.EnumerateArray().ToArray();
    var time = rows[0].GetProperty("reviewDueAt").GetDateTimeOffset();
    var id = rows[0].GetProperty("materialId").GetGuid();
    using var incomplete = JsonDocument.Parse("""{"materialId":"11111111-1111-4111-8111-111111111111","reviewDueAt":"2026-01-01T00:00:00Z"}""");
    Check(!RetentionReviewPage.TryAccept(null, null, [incomplete.RootElement]), "Retention pages require display fields");
    Check(RetentionReviewPage.TryAccept(null, null, [rows[0], rows[1]]) &&
          RetentionReviewPage.TryAccept(time, id, [rows[1]]) &&
          !RetentionReviewPage.TryAccept(time, id, [rows[0]]) &&
          !RetentionReviewPage.TryAccept(null, null, [rows[1], rows[2]]), "Retention pages require ordered unique timestamps and IDs");
}
using (var matrixPages = JsonDocument.Parse("""[{"entities":[],"links":[]},{"entities":[]},{"entities":[],"links":null},{"entities":[],"links":[],"links":[]}]"""))
{
    var pages = matrixPages.RootElement.EnumerateArray().ToArray();
    Check(ReportGuidPage.TryReadMatrix(pages[0], out var entities, out var links) && entities.Length == 0 && links.Length == 0 &&
          !ReportGuidPage.TryReadMatrix(pages[1], out _, out _) &&
          !ReportGuidPage.TryReadMatrix(pages[2], out _, out _) &&
          !ReportGuidPage.TryReadMatrix(pages[3], out _, out _), "Report matrix rejects malformed page envelopes");
}
using (var revisionPage = JsonDocument.Parse("""[{"id":10},{"id":11},{"id":9},{"id":null},{"id":12,"id":13}]"""))
{
    var rows = revisionPage.RootElement.EnumerateArray().ToArray();
    Check(SurfaceRevisionPage.TryAccept(null, [rows[0], rows[1]], out var cursor) && cursor == 11 &&
          !SurfaceRevisionPage.TryAccept(cursor, [rows[2]], out _) &&
          !SurfaceRevisionPage.TryAccept(cursor, [rows[1]], out _) &&
          !SurfaceRevisionPage.TryAccept(null, [rows[3]], out _) &&
          !SurfaceRevisionPage.TryAccept(null, [rows[4]], out _), "Surface revision pages require increasing unique IDs");
}
using (var assetBinding = JsonDocument.Parse("""[{"surfaceAssetId":"11111111-1111-4111-8111-111111111111"},{"surfaceAssetId":null},{"surfaceAssetId":"22222222-2222-4222-8222-222222222222"}]"""))
{
    var rows = assetBinding.RootElement.EnumerateArray().ToArray();
    var asset = Guid.Parse("11111111-1111-4111-8111-111111111111");
    Check(MaterialCursorPage.MatchesAsset([rows[0]], asset) &&
          !MaterialCursorPage.MatchesAsset([rows[1]], asset) &&
          !MaterialCursorPage.MatchesAsset([rows[2]], asset) &&
          !MaterialCursorPage.MatchesAsset([rows[0]], Guid.Empty), "Asset material pages require matching asset IDs");
}
using (var materialPage = JsonDocument.Parse("""[{"id":"11111111-1111-4111-8111-111111111111","submittedAt":"2026-01-02T00:00:00Z"},{"id":"22222222-2222-4222-8222-222222222222","submittedAt":"2026-01-02T00:00:00Z"},{"id":"33333333-3333-4333-8333-333333333333","submittedAt":"2026-01-01T00:00:00Z"},{"id":"44444444-4444-4444-8444-444444444444"}]"""))
{
    var rows = materialPage.RootElement.EnumerateArray().ToArray();
    Check(MaterialCursorPage.TryAccept([rows[0]], [rows[1], rows[2]]) &&
          !MaterialCursorPage.TryAccept([rows[1]], [rows[0]]) &&
          !MaterialCursorPage.TryAccept([rows[2]], [rows[0]]) &&
          !MaterialCursorPage.TryAccept([], [rows[3]]), "Material cursor requires descending time and ascending ID for ties");
}
using (var approvalPage = JsonDocument.Parse("""[{"id":"11111111-1111-4111-8111-111111111111"},{"id":"22222222-2222-4222-8222-222222222222"},{"id":null}]"""))
{
    var rows = approvalPage.RootElement.EnumerateArray().ToArray();
    Check(ReportGuidPage.TryAccept([rows[0]], [rows[1]]) &&
          !ReportGuidPage.TryAccept([rows[0]], [rows[0]]) &&
          !ReportGuidPage.TryAccept([], [rows[1], rows[1]]) &&
          !ReportGuidPage.TryAccept([], [rows[2]]), "Report approval pagination rejects repeated or missing IDs");
}
Check(ReportPreflight.MalformedReferenceLines("ok [EVENT 42]\n[EVENT invalid]\r\n[ENTITY").SequenceEqual(new[] { 2, 3 }) &&
      ReportPreflight.MalformedReferenceLines(@"literal \[EVENT invalid]").Count == 0,
      "Report preflight identifies malformed citation lines without exposing text");
Check(ReportPreflight.IsValidReason("Reviewed source") && !ReportPreflight.IsValidReason("Reviewed\u202Esource") && !ReportPreflight.IsValidReason("Reviewed\nsource") && !ReportPreflight.IsValidReason("short"), "Report version reasons reject hidden controls and line breaks");
Check(ReportPreflight.Inspect("valid \uD83D\uDE00").CanSave && !ReportPreflight.Inspect("bad \uD800").CanSave && !ReportPreflight.Inspect("bad \uDC00").CanSave, "Report preflight rejects invalid UTF-16 while allowing valid surrogate pairs");
Check(!ReportPreflight.Inspect("abc\u202Etxt").CanSave && ReportPreflight.Inspect("a\n\tb").CanSave, "Report preflight rejects hidden formatting controls");
Check(ReportPreflight.Inspect("Valid [EVENT 42]").CanSave &&
    !ReportPreflight.Inspect(" ").CanSave && !ReportPreflight.Inspect("bad\0text").CanSave &&
    !ReportPreflight.Inspect("[EVENT invalid]").CanSave &&
    ReportPreflight.Inspect(new string('x', 250001)).TooLong,
    "Report preflight checks empty, malformed, null and oversized content");
Check(findingMap.Count == 3 && findingMap[0].Known.SequenceEqual(["EVENT|42"]) &&
    findingMap[1].Unknown.SequenceEqual(["EVENT|43"]) && findingMap[2].Known.Count == 0,
    "Report maps known and unknown references to individual finding lines");
Check(ReportCitationValidator.FindUnreferencedFindingLines("first\u2028second\u2029third\u0085fourth", []).SequenceEqual(new[] { 1, 2, 3, 4 }), "Finding line checks recognize Unicode line separators");
Check(ReportCitationValidator.MapFindingReferences("first\u2028second", []).Count == 2, "Finding reference maps recognize Unicode line separators");
Check(ReportVersionComparison.CompareChanges("a\u2028b", "a\nb").Changes.Count == 0 && ReportVersionComparison.Compare("a\u2029b", "a\nb").Removed.Count == 0, "Report comparisons normalize Unicode line separators");
var missingFindingRefs = ReportCitationValidator.FindUnreferencedFindingLines(
    $"[MATERIAL {citationId}] Supported\nUnreferenced\n[EVENT 99] Unknown\n[EVENT 42] Known", [$"MATERIAL|{citationId}", "EVENT|42"]);
Check(missingFindingRefs.SequenceEqual(new[] { 2, 3 }), "Report finding lines require references to known export records");
var extractedReportRefs = ReportCitationValidator.ExtractReferences($"[MATERIAL {citationId}] [EVENT 42] [EVENT 42] [TASK invalid]");
Check(extractedReportRefs.Count == 2 && extractedReportRefs.Contains("EVENT|42") && extractedReportRefs.Contains($"MATERIAL|{citationId}"),
    "Server report reference extraction deduplicates valid typed references");
Check(ReportCitationValidator.FindMalformedReportReferences("[EVENT 42] [TASK invalid]\n[ENTITY").Count == 2,
    "Server rejects malformed and incomplete report references");
using (var reviewMaterials = System.Text.Json.JsonDocument.Parse($$"""[{"id":"{{citationId}}","reviewStatus":"accepted"},{"id":"{{citationId}}","reviewStatus":"rejected"}]"""))
{
    var reviews = ReportCitationValidator.GetCitedMaterialReviews($"[MATERIAL {citationId}] [MATERIAL 00000000-0000-0000-0000-000000000001]", reviewMaterials.RootElement.EnumerateArray());
    var conflicting = ReportCitationValidator.GetCitedMaterialReviews($"[MATERIAL {citationId}]", reviewMaterials.RootElement.EnumerateArray());
    var acrossSections = ReportCitationValidator.GetCitedMaterialReviews(
        [new string('x', 7900), new string('y', 7900), new string('z', 7900) + $"\n[MATERIAL {citationId}]"], reviewMaterials.RootElement.EnumerateArray());
    Check(ReportCitationValidator.FindMaterialReviewWarnings(
        [new string('x', 7900), new string('y', 7900), $"[MATERIAL {citationId}]"], reviewMaterials.RootElement.EnumerateArray()).Count <= 1,
        "Material warnings accept separate full report sections");
    Check(acrossSections.Accepted + acrossSections.Pending + acrossSections.Rejected + acrossSections.Unknown == 1,
        "Report material review includes citations across combined analyst sections");
    Check(conflicting.Unknown == 1 && conflicting.Accepted == 0 &&
          ReportCitationValidator.FindMaterialReviewWarnings($"[MATERIAL {citationId}]", reviewMaterials.RootElement.EnumerateArray()).Single().Contains("unknown"),
        "Conflicting material review statuses remain unknown");
    var warnings = ReportCitationValidator.FindMaterialReviewWarnings($"[MATERIAL {citationId}] [MATERIAL 00000000-0000-0000-0000-000000000001]", reviewMaterials.RootElement.EnumerateArray());
    Check(warnings.Count == 2 && warnings.Any(w => w.Contains("00000000-0000-0000-0000-000000000001") && w.Contains("unknown")),
        "Report warnings identify missing cited materials");
    Check(reviews.Accepted == 0 && reviews.Rejected == 0 && reviews.Unknown == 2,
        "Report distinguishes cited material review status and missing records");
}
var reportCoverage = ReportCitationValidator.GetFindingCoverage($"[MATERIAL {citationId}] [MATERIAL {citationId}] [EVENT 99]", [$"MATERIAL|{citationId}", "EVENT|42"]);
var combinedReportCoverage = ReportCitationValidator.GetSectionCoverage(
    [$"[MATERIAL {citationId}] [EVENT 0042]", $"[MATERIAL {citationId}] [EVENT 99]", "[EVENT 42]"],
    [$"MATERIAL|{citationId}", "EVENT|42", "EVENT|43"]);
Check(combinedReportCoverage.KnownCount == 3 && combinedReportCoverage.ReferencedCount == 2 &&
      combinedReportCoverage.Unreferenced.SequenceEqual(new[] { "EVENT|43" }),
    "Report section coverage counts distinct known references across sections");
Check(reportCoverage.KnownCount == 2 && reportCoverage.ReferencedCount == 1 && reportCoverage.Unreferenced.SequenceEqual(new[] { "EVENT|42" }),
    "Report coverage counts distinct known references only");
var normalizedReferences = ReportCitationValidator.ExtractReferences("[EVENT 0042] [EVENT 42]");
Check(normalizedReferences.SequenceEqual(new[] { "EVENT|42" }) &&
    ReportCitationValidator.Validate(["[EVENT 0042]"], ["EVENT|42"]).Unknown.Count == 0 &&
    ReportCitationValidator.FindUnreferencedFindingLines("[EVENT 0042] Finding", ["EVENT|42"]).Count == 0 &&
    ReportCitationValidator.GetFindingCoverage("[EVENT 0042]", ["EVENT|42"]).ReferencedCount == 1,
    "Report citations normalize numeric event identifiers consistently");
var incompleteCitations = ReportCitationValidator.Validate(["[EVENT 42\n[TASK unfinished", "[ENTITY"], []);
using (var linkedMessage = JsonDocument.Parse("""{"materialId":"11111111-1111-1111-1111-111111111111"}"""))
using (var hiddenMessage = JsonDocument.Parse("""{"materialId":null}"""))
using (var invalidMessage = JsonDocument.Parse("""{"materialId":"[EVENT 1]"}"""))
{
    Check(ReportMessageReference.Read(linkedMessage.RootElement) == "[MATERIAL 11111111-1111-1111-1111-111111111111]" &&
          ReportMessageReference.Read(hiddenMessage.RootElement) is null &&
          ReportMessageReference.Read(invalidMessage.RootElement) is null,
        "Room report includes only visible valid material references");
}
var literalCitation = ReportMarkdown.Inline("[TASK invalid]");
Check(ReportCitationValidator.ExtractReferences(@"\[TASK literal [EVENT 42]").Contains("EVENT|42") &&
      ReportCitationValidator.FindMalformedReportReferences("[TASK [EVENT 42]").Count == 1,
    "Report citations recognize nested starts without consuming subsequent references");
Check(ReportCitationValidator.FindMalformedReportReferences(literalCitation).Count == 0 &&
      ReportCitationValidator.ExtractReferences(ReportMarkdown.Inline("[EVENT 42]")).Count == 0 &&
      ReportCitationValidator.ExtractReferences(@"\\[EVENT 42]").Contains("EVENT|42"),
    "Report citations ignore escaped Markdown labels and respect escaped backslashes");
Check(incompleteCitations.Malformed.Count == 3 && incompleteCitations.Unknown.Count == 0,
    "Report citations detect missing closing brackets across lines");

var custodyMaterial = Guid.NewGuid();
Check(ReportVersionPage.IsCompletePage([3, 2, 1]) &&
      ReportVersionPage.IsCompletePage([], 1) &&
      !ReportVersionPage.IsCompletePage([42, 41, 40]) &&
      !ReportVersionPage.IsCompletePage([19, 18], 20) &&
      ReportVersionPage.IsCompletePage(Enumerable.Range(21, 20).Reverse().ToArray()),
    "Report version pages reject truncated history");
Check(ReportVersionPage.IsValid([42, 41, 40]) && ReportVersionPage.IsValid([39, 38], 40) &&
      ReportVersionPage.IsValid([], 1) && !ReportVersionPage.IsValid([39, 39], 40) &&
      !ReportVersionPage.IsValid([38], 40) && !ReportVersionPage.IsValid([0]) &&
      !ReportVersionPage.IsValid(Enumerable.Range(1, 21).Reverse().ToArray()),
    "Report version pages reject duplicates, gaps and invalid cursors");
var custodyActor = Guid.NewGuid();
var custodyAt = DateTimeOffset.FromUnixTimeMilliseconds(1700000000000);
var custodyGenesis = new string('0', 64);
var custodyCanonical = string.Join('\n', custodyGenesis, custodyMaterial.ToString("N"), "1", "submitted",
    custodyActor.ToString("N"), custodyAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture), "source");
var custodyHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(custodyCanonical)));
var invalidCustodyCanonical = string.Join('\n', custodyGenesis, custodyMaterial.ToString("N"), "1", "submitted",
    Guid.Empty.ToString("N"), custodyAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture), "source");
var invalidCustodyHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(invalidCustodyCanonical)));
using (var invalidCustody = JsonDocument.Parse(JsonSerializer.Serialize(new
{
    format = "astatradon-black-vault-custody-v1", materialId = custodyMaterial,
    events = new[] { new { sequence = 1, action = "submitted", actorId = Guid.Empty, detail = "source",
        occurredAt = custodyAt, previousHash = custodyGenesis, eventHash = invalidCustodyHash } }
})))
    Check(!CustodyExportVerifier.Verify(invalidCustody.RootElement, out _),
        "Custody export rejects empty actor even with a matching hash");
using (var custodyDoc = JsonDocument.Parse(JsonSerializer.Serialize(new
{
    format = "astatradon-black-vault-custody-v1", materialId = custodyMaterial,
    events = new[] { new { sequence = 1, action = "submitted", actorId = custodyActor, detail = "source",
        occurredAt = custodyAt, previousHash = custodyGenesis, eventHash = custodyHash } }
})))
{
    var boundResponse = JsonSerializer.SerializeToElement(new { materialId = custodyMaterial, verified = true,
        events = custodyDoc.RootElement.GetProperty("events") });
    var alteredResponse = JsonSerializer.SerializeToElement(new { materialId = custodyMaterial, verified = true,
        events = new[] { new { sequence = 1, action = "submitted", actorId = custodyActor, detail = "altered",
            occurredAt = custodyAt, previousHash = custodyGenesis, eventHash = custodyHash } } });
    Check(CustodyResponseBinding.VerifyChain(boundResponse, custodyMaterial, out _) &&
          !CustodyResponseBinding.VerifyChain(boundResponse, Guid.NewGuid(), out _) &&
          !CustodyResponseBinding.VerifyChain(alteredResponse, custodyMaterial, out _),
        "Desktop recomputes custody hashes for the selected material despite server verification flag");
    JsonElement MakeDecisionResponse(Guid reviewer, string decision)
    {
        var canonical = string.Join('\n', custodyHash, custodyMaterial.ToString("N"), "2", decision,
            reviewer.ToString("N"), custodyAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture), "reason");
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
        return JsonSerializer.SerializeToElement(new { materialId = custodyMaterial, verified = true, events = new object[] {
            custodyDoc.RootElement.GetProperty("events")[0],
            new { sequence = 2, action = decision, actorId = reviewer, detail = "reason", occurredAt = custodyAt, previousHash = custodyHash, eventHash = hash }
        } });
    }
    Check(CustodyResponseBinding.VerifyAcceptedChain(MakeDecisionResponse(Guid.NewGuid(), "accepted"), custodyMaterial, out _) &&
          !CustodyResponseBinding.VerifyAcceptedChain(MakeDecisionResponse(custodyActor, "accepted"), custodyMaterial, out _) &&
          !CustodyResponseBinding.VerifyAcceptedChain(MakeDecisionResponse(Guid.NewGuid(), "rejected"), custodyMaterial, out _) &&
          !CustodyResponseBinding.VerifyAcceptedChain(boundResponse, custodyMaterial, out _),
        "Custody acceptance requires an independent reviewer and exactly one accepted decision");
    Check(CustodyExportVerifier.VerifyForMaterial(custodyDoc.RootElement, custodyMaterial, custodyHash, out _) &&
          !CustodyExportVerifier.VerifyForMaterial(custodyDoc.RootElement, Guid.NewGuid(), custodyHash, out _) &&
          !CustodyExportVerifier.VerifyForMaterial(custodyDoc.RootElement, Guid.Empty, null, out _),
        "Custody verification binds exports to independently specified material identity");
    Check(AstatRadon.Core.Diagnostics.CustodyExportVerifier.Verify(custodyDoc.RootElement, custodyHash, out _) &&
          !AstatRadon.Core.Diagnostics.CustodyExportVerifier.Verify(custodyDoc.RootElement, new string('0', 64), out _) &&
          !AstatRadon.Core.Diagnostics.CustodyExportVerifier.Verify(custodyDoc.RootElement, "invalid", out _),
        "Custody verification checks independently recorded terminal hashes");
    var secondCanonical = string.Join('\n', custodyHash, custodyMaterial.ToString("N"), "2", "file_downloaded",
        custodyActor.ToString("N"), custodyAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture), "download");
    var secondHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secondCanonical)));
    using var extended = JsonDocument.Parse(JsonSerializer.Serialize(new
    {
        format = "astatradon-black-vault-custody-v1", materialId = custodyMaterial,
        events = new[] {
            new { sequence = 1, action = "submitted", actorId = custodyActor, detail = "source", occurredAt = custodyAt, previousHash = custodyGenesis, eventHash = custodyHash },
            new { sequence = 2, action = "file_downloaded", actorId = custodyActor, detail = "download", occurredAt = custodyAt, previousHash = custodyHash, eventHash = secondHash }
        }
    }));
    Check(CustodyExportVerifier.CompareHistory(custodyDoc.RootElement, extended.RootElement, custodyMaterial, out _) &&
          !CustodyExportVerifier.CompareHistory(extended.RootElement, custodyDoc.RootElement, custodyMaterial, out _) &&
          !CustodyExportVerifier.CompareHistory(custodyDoc.RootElement, extended.RootElement, Guid.NewGuid(), out _),
        "Custody history comparison verifies prefix, ordering and material identity");
    var earlierWithOperation = System.Text.Json.Nodes.JsonNode.Parse(custodyDoc.RootElement.GetRawText())!;
    var laterWithOperation = System.Text.Json.Nodes.JsonNode.Parse(extended.RootElement.GetRawText())!;
    var custodyOperation = Guid.NewGuid();
    earlierWithOperation["operationId"] = custodyOperation;
    laterWithOperation["operationId"] = custodyOperation;
    using var earlierOperationDoc = JsonDocument.Parse(earlierWithOperation.ToJsonString());
    using var laterOperationDoc = JsonDocument.Parse(laterWithOperation.ToJsonString());
    Check(CustodyExportVerifier.CompareHistory(earlierOperationDoc.RootElement, laterOperationDoc.RootElement, custodyMaterial, out _) &&
          !CustodyExportVerifier.CompareHistory(custodyDoc.RootElement, laterOperationDoc.RootElement, custodyMaterial, out _),
        "Custody history comparison checks operation metadata");
    laterWithOperation["operationId"] = Guid.NewGuid();
    using var differentOperationDoc = JsonDocument.Parse(laterWithOperation.ToJsonString());
    Check(!CustodyExportVerifier.CompareHistory(earlierOperationDoc.RootElement, differentOperationDoc.RootElement, custodyMaterial, out _),
        "Custody history comparison rejects different operations");
    Check(CustodyExportVerifier.CompareForOperation(earlierOperationDoc.RootElement, laterOperationDoc.RootElement, custodyMaterial, custodyOperation, out _) &&
          !CustodyExportVerifier.CompareForOperation(earlierOperationDoc.RootElement, laterOperationDoc.RootElement, custodyMaterial, Guid.NewGuid(), out _) &&
          !CustodyExportVerifier.CompareForOperation(custodyDoc.RootElement, extended.RootElement, custodyMaterial, custodyOperation, out _),
        "Custody comparison requires the selected operation in both exports");
    laterWithOperation["operationId"] = custodyOperation;
    using var boundLater = JsonDocument.Parse(laterWithOperation.ToJsonString());
    var boundReceipt = CustodyHistoryReceipt.CreateForOperation(earlierOperationDoc.RootElement, boundLater.RootElement, custodyMaterial, custodyOperation, DateTimeOffset.UtcNow);
    using var boundReceiptDoc = JsonDocument.Parse(boundReceipt);
    Check(CustodyHistoryReceipt.VerifyForOperation(boundReceiptDoc.RootElement, earlierOperationDoc.RootElement, boundLater.RootElement, custodyMaterial, custodyOperation) &&
          !CustodyHistoryReceipt.VerifyForOperation(boundReceiptDoc.RootElement, earlierOperationDoc.RootElement, boundLater.RootElement, custodyMaterial, Guid.NewGuid()),
        "Custody receipt binds selected operation");
    var receiptJson = CustodyHistoryReceipt.Create(custodyDoc.RootElement, extended.RootElement, custodyMaterial, DateTimeOffset.UtcNow);
    using var receiptDoc = JsonDocument.Parse(receiptJson);
    Check(CustodyHistoryReceipt.Verify(receiptDoc.RootElement, custodyDoc.RootElement, extended.RootElement, custodyMaterial) &&
          !CustodyHistoryReceipt.Verify(receiptDoc.RootElement, extended.RootElement, custodyDoc.RootElement, custodyMaterial),
        "Custody comparison receipt binds both ordered exports");
    var alteredReceipt = System.Text.Json.Nodes.JsonNode.Parse(receiptJson)!;
    alteredReceipt["later"]!["count"] = 999;
    using var alteredDoc = JsonDocument.Parse(alteredReceipt.ToJsonString());
    Check(!CustodyHistoryReceipt.Verify(alteredDoc.RootElement, custodyDoc.RootElement, extended.RootElement, custodyMaterial),
        "Custody comparison receipt rejects changed counts");
}

using (var oldValues = JsonDocument.Parse("""[{"id":"CVE-2025-1234","score":4.2,"epss":null,"cvssSource":"old"}]"""))
using (var newValues = JsonDocument.Parse("""[{"id":"CVE-2025-1234","score":8.1,"epss":0.4,"cvssSource":null}]"""))
{
    var details = VulnerabilitySnapshotComparison.DescribeChanges(oldValues.RootElement, newValues.RootElement);
    Check(details.Length == 3 && details.Any(d => d.Field == "score" && d.Before == "4.2" && d.After == "8.1") &&
        details.Any(d => d.Field == "epss" && d.Before == "—" && d.After == "0.4") &&
        details.Any(d => d.Field == "cvssSource" && d.Before == "old" && d.After == "—"),
        "Vulnerability comparison displays old and new values including unavailable data");
}
var snapshotOperation = Guid.NewGuid();
var snapshotAsset = Guid.NewGuid();
var scopeA = VulnerabilitySnapshotFile.CreateScope(snapshotOperation, snapshotAsset, "cpe:test");
Check(scopeA == VulnerabilitySnapshotFile.CreateScope(snapshotOperation, snapshotAsset, " CPE:TEST ") &&
      scopeA != VulnerabilitySnapshotFile.CreateScope(snapshotOperation, snapshotAsset, "cpe:other") &&
      scopeA != VulnerabilitySnapshotFile.CreateScope(snapshotOperation, Guid.NewGuid(), "cpe:test") &&
      scopeA != VulnerabilitySnapshotFile.CreateScope(Guid.NewGuid(), snapshotAsset, "cpe:test"),
    "Vulnerability snapshot cache isolates operation, asset and CPE");
var snapshotJson = JsonSerializer.Serialize(new VulnerabilitySnapshotFile.Snapshot(1, snapshotOperation, snapshotAsset, "cpe:test", DateTimeOffset.UtcNow, JsonSerializer.SerializeToElement(Array.Empty<object>())));
Check(VulnerabilitySnapshotFile.Read(Encoding.UTF8.GetBytes(snapshotJson), snapshotOperation, snapshotAsset, "cpe:test").Version == 1, "Valid vulnerability snapshot imports");
var snapshotQuote = (char)34;
var ambiguousSnapshot = snapshotJson.Replace($"{snapshotQuote}Version{snapshotQuote}:1", $"{snapshotQuote}Version{snapshotQuote}:1,{snapshotQuote}version{snapshotQuote}:2", StringComparison.Ordinal);
try
{
    VulnerabilitySnapshotFile.Read(Encoding.UTF8.GetBytes(ambiguousSnapshot), snapshotOperation, snapshotAsset, "cpe:test");
    throw new InvalidOperationException("Duplicate snapshot field accepted.");
}
catch (InvalidDataException) { }
var integrityFixture = Encoding.UTF8.GetBytes("forensic fixture");
var integrityHash = Convert.ToHexString(SHA256.HashData(integrityFixture));
using (var bounded = new MemoryStream(integrityFixture))
{
    var exact = await ForensicIntegrityComparison.CompareAsync(bounded, integrityHash, maximumBytes: integrityFixture.Length);
    Check(exact.Matches, "Integrity comparison accepts exact remaining budget");
    bounded.Position = 0;
    try { await ForensicIntegrityComparison.CompareAsync(bounded, integrityHash, maximumBytes: integrityFixture.Length - 1); throw new Exception("Budget exceeded."); }
    catch (InvalidDataException) { }
}
var forensicBatchResults = await ForensicIntegrityBatch.CompareAsync([
    new("match.txt", integrityHash, () => Task.FromResult<Stream>(new MemoryStream(integrityFixture))),
    new("different.txt", new string('0', 64), () => Task.FromResult<Stream>(new MemoryStream(integrityFixture))),
    new("invalid.txt", "invalid", () => throw new InvalidOperationException("Invalid reference must be rejected before opening.")),
    new("oversize.txt", integrityHash, () => Task.FromException<Stream>(new InvalidDataException("Fixture failure.")))
]);
Check(forensicBatchResults.Count == 4 && forensicBatchResults[0].Comparison?.Matches == true &&
      forensicBatchResults[1].Comparison?.Matches == false && forensicBatchResults[2].Error is not null && forensicBatchResults[3].Error is not null,
    "Forensic batch preserves per-file matches, mismatches and errors");
var batchJsonBytes = Encoding.UTF8.GetBytes(ForensicIntegrityBatch.Export(forensicBatchResults, DateTimeOffset.UnixEpoch));
var parsedBatch = ForensicIntegrityBatch.Parse(batchJsonBytes);
Check(parsedBatch.Records.Count == 4 && parsedBatch.Records[0].Comparison?.Matches == true &&
      parsedBatch.Records[2].Error == "comparison_failed", "Batch integrity report round trips");
var rechecks = await ForensicIntegrityBatch.RecheckAsync(parsedBatch.Records, [
    new("match.txt", "", () => Task.FromResult<Stream>(new MemoryStream(integrityFixture))),
    new("different.txt", "", () => Task.FromResult<Stream>(new MemoryStream(new byte[] { 1 })))
]);
Check(rechecks[0].Status == "matches_report" && rechecks[1].Status == "differs_from_report" &&
      rechecks[2].Status == "no_recorded_hash", "Rechecking files detects changes and missing hashes");
var recheckReportHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(batchJsonBytes));
using (var recheckExport = System.Text.Json.JsonDocument.Parse(ForensicIntegrityBatch.ExportRecheck(rechecks, recheckReportHash, DateTimeOffset.UnixEpoch)))
{
    Check(recheckExport.RootElement.GetProperty("sourceReportSha256").GetString() == recheckReportHash &&
          recheckExport.RootElement.GetProperty("records")[0].GetProperty("status").GetString() == "matches_report" &&
          recheckExport.RootElement.GetProperty("records")[0].GetProperty("recordedSha256").GetString() == integrityHash &&
          recheckExport.RootElement.GetProperty("records")[0].GetProperty("observedSha256").GetString() == integrityHash &&
          recheckExport.RootElement.GetProperty("records")[1].GetProperty("observedBytes").GetInt64() == 1,
        "Recheck export binds results to the supplied report hash");
}
var recheckBytes = Encoding.UTF8.GetBytes(ForensicIntegrityBatch.ExportRecheck(rechecks, recheckReportHash, DateTimeOffset.UnixEpoch));
var importedRecheck = ForensicIntegrityBatch.ParseRecheck(recheckBytes);
try
{
    var altered = Encoding.UTF8.GetString(recheckBytes).Replace("Unsigned comparison with the supplied report.", "Altered limitation.");
    ForensicIntegrityBatch.ParseRecheck(Encoding.UTF8.GetBytes(altered));
    throw new Exception("Altered recheck accepted.");
}
catch (ArgumentException) { }

Check(importedRecheck.SourceReportSha256 == recheckReportHash &&
      importedRecheck.Records[0].ObservedSha256 == integrityHash && importedRecheck.Records[1].Status == "differs_from_report",
    "Forensic recheck report round trips with recorded and observed hashes");
try
{
    ForensicIntegrityBatch.ParseRecheck(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(recheckBytes)
        .Replace("\"status\":", "\"status\":\"matches_report\",\"status\":")));
    throw new Exception("Duplicate recheck fields accepted.");
}
catch (ArgumentException) { }
try
{
    ForensicIntegrityBatch.ExportRecheck([new("file.txt", "unknown")], recheckReportHash, DateTimeOffset.UnixEpoch);
    throw new Exception("Invalid recheck status accepted.");
}
catch (ArgumentException) { }
try
{
    ForensicIntegrityBatch.ExportRecheck([new("file.txt", "file_missing")], recheckReportHash, DateTimeOffset.UnixEpoch);
    throw new Exception("Missing recorded hash accepted for a missing file.");
}
catch (ArgumentException) { }
try
{
    ForensicIntegrityBatch.ExportRecheck([new("file.txt", "differs_from_report")
        { RecordedSha256 = integrityHash, ObservedSha256 = integrityHash.ToLowerInvariant(), ObservedBytes = 1 }],
        recheckReportHash, DateTimeOffset.UnixEpoch);
    throw new Exception("Contradictory integrity status accepted.");
}
catch (ArgumentException) { }
try
{
    ForensicIntegrityBatch.ExportRecheck([new("file.txt", "not_in_report") { RecordedSha256 = integrityHash }], recheckReportHash, DateTimeOffset.UnixEpoch);
    throw new Exception("Recorded hash accepted for an unreported file.");
}
catch (ArgumentException) { }
var missingRechecks = await ForensicIntegrityBatch.RecheckAsync(parsedBatch.Records, []);
Check(missingRechecks[0].Status == "file_missing", "Rechecking reports unselected files");
var extraRechecks = await ForensicIntegrityBatch.RecheckAsync(parsedBatch.Records, [
    new("unexpected.txt", "", () => throw new Exception("Unrecorded files must not be opened"))
]);
Check(extraRechecks.Last() == new ForensicIntegrityBatch.RecheckResult("unexpected.txt", "not_in_report"),
    "Rechecking identifies selected files absent from the report without reading them");
try
{
    await ForensicIntegrityBatch.RecheckAsync(parsedBatch.Records, [
        new("../match.txt", "", () => Task.FromResult<Stream>(new MemoryStream(integrityFixture)))
    ]);
    throw new Exception("Path in recheck selection accepted");
}
catch (ArgumentException) { }
var tamperedBatch = Encoding.UTF8.GetString(batchJsonBytes).Replace("\"matches\": true", "\"matches\": false");
try { ForensicIntegrityBatch.Parse(Encoding.UTF8.GetBytes(tamperedBatch)); throw new Exception("Tampered report accepted."); }
catch (ArgumentException) { }
var duplicateBatch = Encoding.UTF8.GetString(batchJsonBytes).Replace("\"format\":", "\"format\":\"duplicate\", \"format\":");
try { ForensicIntegrityBatch.Parse(Encoding.UTF8.GetBytes(duplicateBatch)); throw new Exception("Duplicate field accepted."); }
catch (ArgumentException) { }
using (var batchExport = System.Text.Json.JsonDocument.Parse(ForensicIntegrityBatch.Export(forensicBatchResults, DateTimeOffset.UnixEpoch)))
{
    var records = batchExport.RootElement.GetProperty("records");
    Check(records.GetArrayLength() == 4 && records[0].GetProperty("matches").GetBoolean() &&
          !records[1].GetProperty("matches").GetBoolean() &&
          records[2].GetProperty("error").GetString() == "comparison_failed",
        "Batch export preserves comparisons and omits raw exception messages");
}
try
{
    await ForensicIntegrityBatch.CompareAsync([
        new("a", integrityHash, () => Task.FromResult<Stream>(new MemoryStream())),
        new("A", integrityHash, () => Task.FromResult<Stream>(new MemoryStream()))]);
    throw new InvalidOperationException("Duplicate batch names accepted.");
}
catch (ArgumentException) { }
using (var integrityStream = new MemoryStream(integrityFixture))
{
    var match = await ForensicIntegrityComparison.CompareAsync(integrityStream, integrityHash.ToLowerInvariant());
    Check(match.Matches && match.BytesRead == integrityFixture.Length, "Forensics compares local SHA-256 with reference");
    using (var manifest = System.Text.Json.JsonDocument.Parse(ForensicIntegrityManifest.Export("fixture.txt", match, DateTimeOffset.UnixEpoch)))
    {
        Check(manifest.RootElement.GetProperty("matches").GetBoolean() &&
              manifest.RootElement.GetProperty("actualSha256").GetString() == integrityHash &&
              manifest.RootElement.GetProperty("fileName").GetString() == "fixture.txt",
            "Forensics exports a local unsigned integrity record");
    }
    try { ForensicIntegrityManifest.Export("../fixture.txt", match, DateTimeOffset.UnixEpoch); throw new InvalidOperationException("Path accepted."); }
    catch (ArgumentException) { }
    try { ForensicIntegrityManifest.Export("fixture.txt", match with { Matches = false }, DateTimeOffset.UnixEpoch); throw new InvalidOperationException("Inconsistent result accepted."); }
    catch (ArgumentException) { }
    using var cancelled = new CancellationTokenSource();
    cancelled.Cancel();
    try { await ForensicIntegrityComparison.CompareAsync(integrityStream, integrityHash, cancelled.Token); throw new InvalidOperationException("Cancellation ignored."); }
    catch (OperationCanceledException) { }
    integrityStream.Position = 0;
    var mismatch = await ForensicIntegrityComparison.CompareAsync(integrityStream, new string('0', 64));
    Check(!mismatch.Matches, "Forensics reports mismatched reference");
    try { await ForensicIntegrityComparison.CompareAsync(integrityStream, "invalid"); throw new InvalidOperationException("Invalid hash accepted."); }
    catch (ArgumentException) { }
}
var timelineFixture = Encoding.UTF8.GetBytes("""{"format":"astatradon-local-forensic-timeline-v1","events":[{"eventTimeAsEntered":"2026-01-02T00:00:00Z","summary":"Second","detailsAndSourceReference":"source B"},{"eventTimeAsEntered":"2026-01-01T00:00:00Z","summary":"First","detailsAndSourceReference":"source A"}]}""");
try
{
    ForensicTimelineImport.Parse(Encoding.UTF8.GetBytes("""{"format":"astatradon-local-forensic-timeline-v1","events":[{"eventTimeAsEntered":"2026-01-01T00:00:00Z","summary":"A","Summary":"B","detailsAndSourceReference":"source"}]}"""));
    throw new InvalidOperationException("Duplicate timeline property accepted.");
}
catch (ArgumentException) { }
var timelineEvents = ForensicTimelineImport.Parse(timelineFixture);
Check(timelineEvents.Count == 2 && timelineEvents[0].Summary == "First" && timelineEvents[0].Details == "source A", "Timeline import preserves sources and sorts event times");
var offsetEvent = new ImportedTimelineEvent(DateTimeOffset.Parse("2026-01-01T10:00:00+05:30"), "offset", "source",
    DateTimeOffset.Parse("2026-01-02T10:00:00-04:00"));
var offsetRoundTrip = ForensicTimelineImport.Parse(Encoding.UTF8.GetBytes(
    ForensicTimelineImport.Export([offsetEvent], DateTimeOffset.UnixEpoch))).Single();
Check(offsetRoundTrip.EventTime.EqualsExact(offsetEvent.EventTime) &&
      offsetRoundTrip.NoteSavedAtUtc == offsetEvent.NoteSavedAtUtc &&
      offsetRoundTrip.NoteSavedAtUtc?.Offset == TimeSpan.Zero &&
      ForensicTimelineImport.ExportCsv([offsetEvent]).Contains("2026-01-01T04:30:00", StringComparison.Ordinal),
    "Forensic timeline preserves entered offset in JSON and exports UTC in CSV");
var savedTimeline = new[] { new ImportedTimelineEvent(DateTimeOffset.UnixEpoch, "fixture", "source", DateTimeOffset.UnixEpoch.AddDays(1)) };
Check(ForensicTimelineImport.Parse(Encoding.UTF8.GetBytes(ForensicTimelineImport.Export(savedTimeline, DateTimeOffset.UnixEpoch))).SequenceEqual(savedTimeline),
    "Forensic timeline preserves recorded note time separately from event time");
Check(ForensicTimelineImport.NewEvents([timelineEvents[0], timelineEvents[0] with { Details = "different" },
    timelineEvents[0] with { EventTime = timelineEvents[0].EventTime.ToOffset(TimeSpan.FromHours(2)), Details = "different" }],
    [timelineEvents[0]]).Count == 1, "Timeline import skips exact duplicates and normalizes time zones");
Check(ForensicTimelineImport.HasConflictingDetails(timelineEvents[0] with { Details = "different" }, timelineEvents) &&
    !ForensicTimelineImport.HasConflictingDetails(timelineEvents[0], timelineEvents), "Timeline review flags differing details without flagging exact matches");
var windowsEventXml = """
<Event xmlns="http://schemas.microsoft.com/win/2004/08/events/event"><System><Provider Name="Fixture"/><EventID>4625</EventID><TimeCreated SystemTime="2026-01-01T10:00:00Z"/><EventRecordID>42</EventRecordID></System><EventData><Data>private-content</Data></EventData></Event>
""";
var windowsEvents = ForensicTimelineImport.ParseWindowsEvents(Encoding.UTF8.GetBytes(windowsEventXml));
Check(windowsEvents.Count == 1 && windowsEvents[0].Summary.Contains("4625") &&
    !windowsEvents[0].Details.Contains("private-content"), "Windows event XML imports system metadata only");
var enrichedWindowsXml = windowsEventXml.Replace("</System>", "<Channel>Security</Channel><Computer>lab.example</Computer><Level>2</Level></System>");
var enrichedWindowsEvent = ForensicTimelineImport.ParseWindowsEvents(Encoding.UTF8.GetBytes(enrichedWindowsXml)).Single();
Check(enrichedWindowsEvent.Details.Contains("Channel=Security") && enrichedWindowsEvent.Details.Contains("Computer=lab.example") &&
    enrichedWindowsEvent.Details.Contains("Level=2") && !enrichedWindowsEvent.Details.Contains("private-content"),
    "Windows event XML retains channel, computer and level without event payload");
bool invalidLevelRejected = false;
try { ForensicTimelineImport.ParseWindowsEvents(Encoding.UTF8.GetBytes(enrichedWindowsXml.Replace("<Level>2</Level>", "<Level>invalid</Level>"))); }
catch (ArgumentException) { invalidLevelRejected = true; }
Check(invalidLevelRejected, "Windows event XML rejects invalid severity level");
bool xmlDtdRejected = false;
try { ForensicTimelineImport.ParseWindowsEvents(Encoding.UTF8.GetBytes("<!DOCTYPE Event [<!ENTITY x SYSTEM 'file:///invalid'>]>" + windowsEventXml)); }
catch (ArgumentException) { xmlDtdRejected = true; }
Check(xmlDtdRejected, "Windows event XML rejects DTDs");
var csvEvents = new[] { new ImportedTimelineEvent(DateTimeOffset.UnixEpoch, "Event", "line 1, \"quoted\"\nline 2", DateTimeOffset.UnixEpoch) };
Check(ForensicTimelineImport.TryParseManualTime("2026-01-01T04:30:00+01:00", out var manualTime) &&
      manualTime.UtcDateTime.Hour == 3 && ForensicTimelineImport.TryParseManualTime("2026-01-01T03:30:00Z", out _) &&
      !ForensicTimelineImport.TryParseManualTime("2026-01-01T04:30:00", out _) &&
      !ForensicTimelineImport.TryParseManualTime("01/02/2026", out _) &&
      !ForensicTimelineImport.TryParseManualTime("2026-02-30T04:30:00Z", out _),
    "Manual timeline requires an explicit timezone and valid ISO timestamp");
var manualEvent = ForensicTimelineImport.CreateManual(DateTimeOffset.UnixEpoch, " Event ", "source");
Check(manualEvent.Summary == "Event" && manualEvent.Details == "source", "Manual timeline normalizes title");
try { ForensicTimelineImport.CreateManual(DateTimeOffset.UnixEpoch, "Bad\nTitle", ""); throw new Exception("Unsafe title accepted"); }
catch (ArgumentException) { }
try { ForensicTimelineImport.CreateManual(DateTimeOffset.UnixEpoch, "Event", new string('x', 4001)); throw new Exception("Long details accepted"); }
catch (ArgumentException) { }
var csvRoundTrip = ForensicTimelineImport.ParseCsv(Encoding.UTF8.GetBytes(ForensicTimelineImport.ExportCsv(csvEvents)));
Check(csvRoundTrip.SequenceEqual(csvEvents), "Forensic CSV round trip preserves quoted multiline details and UTC timestamps");
bool badCsvRejected = false;
try { ForensicTimelineImport.ParseCsv(Encoding.UTF8.GetBytes("wrong,header\n")); }
catch (ArgumentException) { badCsvRejected = true; }
Check(badCsvRejected, "Forensic CSV rejects unknown headers");
var timelineCsv = ForensicTimelineImport.ExportCsv([new ImportedTimelineEvent(DateTimeOffset.UnixEpoch, "=formula", "a, \"quoted\"", null)]);
Check(timelineCsv.Contains("\"'=formula\"", StringComparison.Ordinal) && timelineCsv.Contains("\"a, \"\"quoted\"\"\"", StringComparison.Ordinal) &&
    timelineCsv.StartsWith("event_time_utc,summary_escaped,details_and_source_escaped,note_saved_at_utc", StringComparison.Ordinal),
    "Timeline CSV escapes fields and prevents spreadsheet formula evaluation");
var formulaEvents = new[] { new ImportedTimelineEvent(DateTimeOffset.UnixEpoch, "=formula", "'original", null),
    new ImportedTimelineEvent(DateTimeOffset.UnixEpoch.AddSeconds(1), "'literal", "  @formula", null) };
Check(ForensicTimelineImport.ParseCsv(Encoding.UTF8.GetBytes(ForensicTimelineImport.ExportCsv(formulaEvents))).SequenceEqual(formulaEvents),
    "Timeline CSV reverses spreadsheet escaping without changing original text");
var ambiguousTimelineRejected = false;
try
{
    ForensicTimelineImport.Parse(Encoding.UTF8.GetBytes("""{"format":"astatradon-local-forensic-timeline-v1","events":[{"eventTimeAsEntered":"2026-01-01T10:00:00","summary":"x","detailsAndSourceReference":""}]}"""));
}
catch (ArgumentException) { ambiguousTimelineRejected = true; }
Check(ambiguousTimelineRejected, "Forensic timeline rejects timestamps without explicit time zones");
var reviewEvents = new[] {
    new ImportedTimelineEvent(DateTimeOffset.UnixEpoch, "A", "source 1"),
    new ImportedTimelineEvent(DateTimeOffset.UnixEpoch, "A", "source 1"),
    new ImportedTimelineEvent(DateTimeOffset.UnixEpoch, "A", "source 2"),
    new ImportedTimelineEvent(DateTimeOffset.UnixEpoch.AddHours(2), "B", "source 3") };
foreach (var hidden in new[] { "\u202E", "\u0000", "\u200B" })
{
    var csvUnsafe = "event_time_utc,summary,details_and_source,note_saved_at_utc\n" +
        $"2000-01-01T00:00:00.0000000+00:00,Title,source{hidden},\n";
    var jsonUnsafe = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new {
        format = "astatradon-local-forensic-timeline-v1",
        events = new[] { new { eventTimeAsEntered = "2000-01-01T00:00:00Z", summary = "Title", detailsAndSourceReference = "source" + hidden } }
    });
    bool csvRejected = false, jsonRejected = false;
    try { ForensicTimelineImport.ParseCsv(System.Text.Encoding.UTF8.GetBytes(csvUnsafe)); } catch (ArgumentException) { csvRejected = true; }
    try { ForensicTimelineImport.Parse(jsonUnsafe); } catch (ArgumentException) { jsonRejected = true; }
    Check(csvRejected && jsonRejected, "Timeline imports reject hidden control characters");
}
var preparedCsv = "timestamp,summary,source\n2025-01-01T12:00:00+02:00,Login,log.txt\n";
var preparedEvents = ForensicTimelineImport.ParseCsv(System.Text.Encoding.UTF8.GetBytes(preparedCsv));
Check(preparedEvents.Count == 1 && preparedEvents[0].EventTime.Offset == TimeSpan.FromHours(2) &&
    preparedEvents[0].Details == "log.txt", "Prepared timeline CSV preserves offset and source");
foreach (var invalid in new[] { preparedCsv.Replace("+02:00", ""), preparedCsv.Replace("log.txt", ""), preparedCsv.Replace("Login", "Log\u202Ein") })
{
    bool rejected = false;
    try { ForensicTimelineImport.ParseCsv(System.Text.Encoding.UTF8.GetBytes(invalid)); } catch (ArgumentException) { rejected = true; }
    Check(rejected, "Prepared timeline CSV rejects invalid time, source or hidden formatting");
}
var timelineReview = ForensicTimelineReview.Analyze(reviewEvents, TimeSpan.FromHours(1));
var completeReport = "## Краткое резюме\nТекст\n## Выводы аналитика\nФакт [EVENT 42]\n## Методика и ограничения\nТекст\n## Цель и разрешённая область\nТекст\n## Материалы и источники\nТекст\n## Сводная временная линия\nТекст";
Check(ReportStructureReview.HasFinalReportStructure(completeReport) &&
      !ReportStructureReview.HasFinalReportStructure(completeReport.Replace("[EVENT 42]", "")) &&
      !ReportStructureReview.HasFinalReportStructure(completeReport + "\n## Краткое резюме\nПовтор"),
    "Final reports require complete unique sections and cited findings.");
Check(ReportStructureReview.InspectFindingReferences("## Выводы аналитика\n`[EVENT 42]`").WithoutReference == 1 &&
      ReportStructureReview.InspectFindingReferences("## Выводы аналитика\nОшибка входа `пример` [EVENT 42]").WithoutReference == 0,
    "Inline code cannot supply a finding citation");
Check(ReportStructureReview.InspectFindingReferences("## Выводы аналитика\n- [EVENT 42]").WithoutReference == 1 &&
      ReportStructureReview.InspectFindingReferences("## Выводы аналитика\nОшибка входа [EVENT 42]").WithoutReference == 0,
    "A citation without finding text cannot complete a report");
var findingReviewTest = ReportStructureReview.InspectFindingReferences(
    "## Выводы аналитика\nФакт [EVENT 42]\nБез ссылки\n\u2028~~~\nпример\n~~~\n## Другое\nТекст");
Check(findingReviewTest.Lines == 2 && findingReviewTest.WithoutReference == 1 && !findingReviewTest.Limited,
    "Report finding review counts only prose inside the findings section.");
Check(ReportStructureReview.Inspect("## Краткое резюме\u2028Текст\u0085## Краткое резюме\u2029Повтор")[0].Repeated,
    "Report sections recognize Unicode line separators");
var structureReview = ReportStructureReview.Inspect("## Краткое резюме\nТекст\n## Выводы аналитика\n## Методика и ограничения\n```\n## Материалы и источники\n```");
Check(ReportStructureReview.Inspect("## Краткое резюме\nПервый текст\n## Краткое резюме\nВторой текст")[0].Repeated &&
      !ReportStructureReview.Inspect("## Краткое резюме\n```\n## Краткое резюме\n```")[0].Repeated,
    "Report structure identifies repeated headings outside code fences");
Check(!ReportStructureReview.Inspect("## Краткое резюме\n````\n```\nскрытый текст\n````")[0].HasContent &&
      ReportStructureReview.Inspect("## Краткое резюме\n```\nпример\n```\nТекст")[0].HasContent,
    "Report structure ignores content inside longer code fences");
Check(!ReportStructureReview.Inspect("## Краткое резюме\n####Заголовок")[0].HasContent,
    "Nested headings do not count as report section content");
Check(!ReportStructureReview.Inspect("## Краткое резюме\n###Подзаголовок")[0].HasContent,
    "Report structure review does not count compact subheadings as content");
Check(!ReportStructureReview.Inspect("## Краткое резюме\nНе заполнено.")[0].HasContent,
    "Report structure review treats generated placeholders as incomplete");
Check(structureReview.Single(s => s.Title == "Краткое резюме").HasContent &&
      !structureReview.Single(s => s.Title == "Выводы аналитика").HasContent &&
      !structureReview.Single(s => s.Title == "Материалы и источники").Present,
    "Report structure review recognizes empty sections and ignores fenced headings");
var comparisonCurrent = reviewEvents.Skip(1).ToArray();
var comparisonReport = ForensicTimelineComparisonExport.Create(reviewEvents, comparisonCurrent, DateTimeOffset.UnixEpoch);
Check(ForensicTimelineComparisonExport.Verify(comparisonReport, reviewEvents, comparisonCurrent) &&
      !ForensicTimelineComparisonExport.Verify(comparisonReport, comparisonCurrent, reviewEvents) &&
      !ForensicTimelineComparisonExport.Verify(comparisonReport.Replace("astatradon-timeline-comparison-v1", "modified"), reviewEvents, comparisonCurrent),
    "Timeline comparison export verifies both source serializations and rejects tampering");
var timelineChanges = ForensicTimelineComparison.Compare(reviewEvents, reviewEvents.Skip(1).Append(
    new ImportedTimelineEvent(DateTimeOffset.UnixEpoch.AddHours(3), "C", "source 4")));
Check(timelineChanges.Count == 2 && timelineChanges.Any(d => d.PreviousCount == 2 && d.CurrentCount == 1) &&
      timelineChanges.Any(d => d.PreviousCount == 0 && d.CurrentCount == 1) &&
      ForensicTimelineComparison.Compare(reviewEvents, reviewEvents.Reverse()).Count == 0,
    "Timeline comparison preserves duplicate counts and ignores ordering");
Check(timelineReview.DuplicateCount == 1 && timelineReview.Conflicts.Count == 1 &&
      timelineReview.Conflicts[0].Variants == 2 && timelineReview.Gaps.Single().Duration == TimeSpan.FromHours(2),
    "Forensic timeline identifies duplicate entries, conflicting sources and gaps");
var reviewExport = ForensicTimelineReviewExport.Create(reviewEvents, TimeSpan.FromHours(1), DateTimeOffset.UnixEpoch);
Check(ForensicTimelineReviewExport.Verify(reviewExport, reviewEvents, TimeSpan.FromHours(1)) &&
      !ForensicTimelineReviewExport.Verify(reviewExport, reviewEvents, TimeSpan.FromHours(3)) &&
      !ForensicTimelineReviewExport.Verify(reviewExport.Replace("astatradon-timeline-review-v1", "modified"), reviewEvents, TimeSpan.FromHours(1)),
    "Timeline review verifies exported findings against source events and gap");

using (var reviewJson = JsonDocument.Parse(reviewExport))
    Check(reviewJson.RootElement.GetProperty("DuplicateCount").GetInt32() == 1 &&
          reviewJson.RootElement.GetProperty("conflicts").GetArrayLength() == 1 &&
          reviewJson.RootElement.GetProperty("serializedTimelineSha256").GetString()?.Length == 64 &&
          !reviewExport.Contains("source 1") && !reviewExport.Contains("source 2"),
        "Timeline review export binds aggregate findings without source notes");
var timelineExport = ForensicTimelineImport.Export(timelineEvents, DateTimeOffset.UnixEpoch);
Check(ForensicTimelineImport.Parse(Encoding.UTF8.GetBytes(timelineExport)).SequenceEqual(timelineEvents),
    "Timeline export round trips event times, summaries and sources");
try { ForensicTimelineImport.Export(Array.Empty<ImportedTimelineEvent>(), DateTimeOffset.UnixEpoch); throw new InvalidOperationException("Empty timeline exported."); }
catch (ArgumentException) { }
bool timelineRejected = false;
try { ForensicTimelineImport.Parse(new byte[ForensicTimelineImport.MaximumBytes + 1]); } catch (ArgumentException) { timelineRejected = true; }
Check(timelineRejected, "Timeline import rejects oversized input");
timelineRejected = false;
try { ForensicTimelineImport.Parse(Encoding.UTF8.GetBytes("""{"format":"other","events":[]}""")); } catch (ArgumentException) { timelineRejected = true; }
Check(timelineRejected, "Timeline import rejects unknown formats");
timelineRejected = false;
try { ForensicTimelineImport.Parse(Encoding.UTF8.GetBytes("""{"format":"astatradon-local-forensic-timeline-v1","events":[{"eventTimeAsEntered":"invalid","summary":"x","detailsAndSourceReference":""}]}""")); } catch (ArgumentException) { timelineRejected = true; }
Check(timelineRejected, "Timeline import rejects invalid timestamps");

var vaultFixture = Encoding.UTF8.GetBytes("Black Vault backup test");
var vaultDigest = Convert.ToHexString(SHA256.HashData(vaultFixture));
var vaultBackupOperation = Guid.NewGuid();
var vaultMaterial = Guid.NewGuid();
var vaultBackup = BlackVaultBackup.Create(vaultBackupOperation, vaultMaterial, "fixture.txt", vaultFixture, vaultDigest, "long test password");
try { BlackVaultBackup.Open(vaultBackup, "short"); throw new InvalidOperationException("Short backup password accepted."); }
catch (ArgumentException) { }
foreach (var unsafeName in new[] { "../fixture.txt", "folder\\fixture.txt", "C:fixture.txt", "bad?.txt", "..", "trailing.", "CON.txt", "lpt1.log", "COM¹.dat", "NUL", "CONOUT$" })
{
    bool rejectedName = false;
    try { BlackVaultBackup.Create(vaultBackupOperation, vaultMaterial, unsafeName, vaultFixture, vaultDigest, "long test password"); }
    catch (ArgumentException) { rejectedName = true; }
    Check(rejectedName, "Black Vault rejects unsafe backup filename");
}
using (var backupStream = new MemoryStream(vaultBackup))
{
    var streamed = await BlackVaultBackup.OpenAsync(backupStream, "long test password");
    Check(streamed.Operation == vaultBackupOperation && streamed.Material == vaultMaterial && streamed.Content.SequenceEqual(vaultFixture),
        "Black Vault bounded stream restores verified content");
    CryptographicOperations.ZeroMemory(streamed.Content);
}
using (var unreadBackup = new MemoryStream(vaultBackup))
{
    try { await BlackVaultBackup.OpenAsync(unreadBackup, "short"); throw new InvalidOperationException("Short stream password accepted."); }
    catch (ArgumentException) { }
    Check(unreadBackup.Position == 0, "Invalid password rejected before reading backup");
    using var cancelledBackup = new CancellationTokenSource();
    cancelledBackup.Cancel();
    try { await BlackVaultBackup.OpenAsync(unreadBackup, "long test password", cancelledBackup.Token); throw new InvalidOperationException("Cancelled import accepted."); }
    catch (OperationCanceledException) { }
    Check(unreadBackup.Position == 0, "Cancelled import does not read backup");
}
using (var oversizedBackup = new MemoryStream(new byte[BlackVaultBackup.MaximumArchiveBytes + 1]))
{
    try { await BlackVaultBackup.OpenAsync(oversizedBackup, "long test password"); throw new InvalidOperationException("Oversized backup accepted."); }
    catch (InvalidDataException) { }
}
var duplicateVaultEnvelope = Encoding.UTF8.GetString(vaultBackup).Replace("\"Version\":1", "\"Version\":1,\"version\":1", StringComparison.Ordinal);
Check(duplicateVaultEnvelope != Encoding.UTF8.GetString(vaultBackup), "Backup fixture includes version");
try
{
    BlackVaultBackup.Open(Encoding.UTF8.GetBytes(duplicateVaultEnvelope), "long test password");
    throw new InvalidOperationException("Duplicate backup fields accepted.");
}
catch (InvalidDataException) { }
var extraVaultEnvelope = JsonNode.Parse(vaultBackup)!.AsObject();
extraVaultEnvelope["unexpected"] = true;
try
{
    BlackVaultBackup.Open(Encoding.UTF8.GetBytes(extraVaultEnvelope.ToJsonString()), "long test password");
    throw new InvalidOperationException("Unexpected backup fields accepted.");
}
catch (InvalidDataException) { }

using (var receipt = System.Text.Json.JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(new { operationId = vaultBackupOperation, materialId = vaultMaterial, sha256 = vaultDigest, bytes = vaultFixture.Length, encryptedAtRest = true, encryptionKeyId = "legacy-v1" })))
{
    using var malformedReceipt = System.Text.Json.JsonDocument.Parse("""{"materialId":"00000000-0000-0000-0000-000000000001","sha256":"abc","bytes":"invalid"}""");
    Check(VaultRestoreReceipt.MatchesListedDigest(vaultDigest.ToLowerInvariant(), vaultDigest) &&
          VaultRestoreReceipt.MatchesListedDigest(null, vaultDigest) &&
          !VaultRestoreReceipt.MatchesListedDigest(new string('0', 64), vaultDigest) &&
          !VaultRestoreReceipt.MatchesListedDigest("invalid", vaultDigest),
          "Vault restoration compares backup digest with the material listing");
    Check(!VaultRestoreReceipt.Matches(malformedReceipt.RootElement, vaultBackupOperation, vaultMaterial, null!, vaultFixture.Length) &&
          !VaultRestoreReceipt.Matches(malformedReceipt.RootElement, vaultBackupOperation, vaultMaterial, vaultDigest, vaultFixture.Length),
        "Vault restore rejects malformed receipt values");
    Check(!VaultRestoreReceipt.Matches(receipt.RootElement, Guid.NewGuid(), vaultMaterial, vaultDigest, vaultFixture.Length), "Vault rejects another operation receipt");
    Check(AstatRadon.Core.Tools.VaultRestoreReceipt.Matches(receipt.RootElement, vaultBackupOperation, vaultMaterial, vaultDigest, vaultFixture.Length), "Vault restore receipt matches content");
    Check(!AstatRadon.Core.Tools.VaultRestoreReceipt.Matches(receipt.RootElement, vaultBackupOperation, Guid.NewGuid(), vaultDigest, vaultFixture.Length), "Vault restore rejects wrong material receipt");
    Check(!AstatRadon.Core.Tools.VaultRestoreReceipt.Matches(receipt.RootElement, vaultBackupOperation, vaultMaterial, vaultDigest, vaultFixture.Length + 1), "Vault restore rejects wrong size receipt");
}
using (var firstAudit = new MemoryStream(vaultBackup))
using (var duplicateAudit = new MemoryStream(vaultBackup))
using (var invalidAudit = new MemoryStream(Encoding.UTF8.GetBytes("{}")))
{
    var audit = await AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryAudit.VerifyAsync(
        [("first", firstAudit), ("duplicate", duplicateAudit), ("invalid", invalidAudit)], "long test password");
    try
    {
        await BlackVaultRecoveryAudit.VerifyAsync([(@"C:\\private\\archive", firstAudit)], "long test password");
        throw new Exception("Recovery audit accepted a local path.");
    }
    catch (ArgumentException) { }
    var report = AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryReport.Export(audit, DateTimeOffset.UnixEpoch);
    using var reportJson = JsonDocument.Parse(report);
    Check(reportJson.RootElement.GetProperty("Results").GetArrayLength() == 3, "Vault recovery report exports all checked archives");
    var restoredReport = AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryReport.Read(report);
    try
    {
        var unsafeNames = audit.ToArray();
        unsafeNames[0] = unsafeNames[0] with { Archive = @"C:\private\archive" };
        AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryReport.Export(unsafeNames, DateTimeOffset.UnixEpoch);
        throw new Exception("Path accepted as archive name.");
    }
    catch (ArgumentException) { }
    Check(AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryReport.Compare(restoredReport, audit).Count == 0,
        "Vault recovery report round-trips and compares unchanged verified copies");
    Check(AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryReport.Compare(restoredReport, []).Single().Change == "missing",
        "Vault recovery comparison identifies missing verified copies");
    Check(AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryReport.Compare(restoredReport, [audit[2]]).Single().Change == "unresolved",
        "Failed archives prevent a definitive missing-copy conclusion");
    var invalidReport = audit.ToArray();
    invalidReport[0] = invalidReport[0] with { Status = "duplicate" };
    try { AstatRadon.Infrastructure.Persistence.BlackVaultRecoveryReport.Export(invalidReport, DateTimeOffset.UnixEpoch); throw new Exception("Invalid duplicate accepted."); }
    catch (ArgumentException) { }
    Check(audit.Count == 3 && audit[0].Status == "verified" && audit[0].Material == vaultMaterial &&
          audit[1].Status == "duplicate" && audit[2].Status == "failed",
        "Vault recovery audit verifies backups, detects duplicate identities and isolates invalid archives");
}
var conflictingContent = Encoding.UTF8.GetBytes("different evidence");
var conflictingBackup = BlackVaultBackup.Create(vaultBackupOperation, vaultMaterial, "evidence.txt", conflictingContent,
    Convert.ToHexString(SHA256.HashData(conflictingContent)), "long test password");
using (var originalCopy = new MemoryStream(vaultBackup))
using (var conflictingCopy = new MemoryStream(conflictingBackup))
{
    var conflictingAudit = await BlackVaultRecoveryAudit.VerifyAsync(
        [("original", originalCopy), ("conflicting", conflictingCopy)], "long test password");
    Check(conflictingAudit[1].Status == "conflict", "Vault detects conflicting content under the same identity");
    var conflictReport = BlackVaultRecoveryReport.Read(BlackVaultRecoveryReport.Export(conflictingAudit, DateTimeOffset.UtcNow));
    try { BlackVaultRecoveryReport.Compare(conflictReport, conflictingAudit); throw new Exception("Conflict accepted."); }
    catch (ArgumentException) { }
}
var vaultOpened = BlackVaultBackup.Open(vaultBackup, "long test password");
Check(vaultOpened.Operation == vaultBackupOperation && vaultOpened.Material == vaultMaterial && vaultOpened.Content.SequenceEqual(vaultFixture) && vaultOpened.Sha256 == vaultDigest, "Black Vault backup round-trips identity and verified content");
CryptographicOperations.ZeroMemory(vaultOpened.Content);
bool vaultRejected = false;
try { BlackVaultBackup.Open(vaultBackup, "incorrect password"); } catch (CryptographicException) { vaultRejected = true; }
Check(vaultRejected, "Black Vault backup rejects an incorrect password");
vaultRejected = false;
var damagedVaultBackup = vaultBackup.ToArray();
var damagedEnvelope = JsonNode.Parse(damagedVaultBackup)!;
var damagedCipher = Convert.FromBase64String(damagedEnvelope["Ciphertext"]!.GetValue<string>());
damagedCipher[0] ^= 1;
damagedEnvelope["Ciphertext"] = Convert.ToBase64String(damagedCipher);
try { BlackVaultBackup.Open(Encoding.UTF8.GetBytes(damagedEnvelope.ToJsonString()), "long test password"); } catch (CryptographicException) { vaultRejected = true; }
Check(vaultRejected, "Black Vault backup rejects modified ciphertext");

}

static async Task VerifyLocalStoreFixturesAsync()
{
var directory = Directory.CreateTempSubdirectory("astatradon-smoke-");
try
{
    if (OperatingSystem.IsWindows())
    {
        var pathVault = Directory.CreateDirectory(Path.Combine(directory.FullName, "path-vault")).FullName;
        var pathFixture = Path.Combine(pathVault, "fixture.arve");
        await File.WriteAllTextAsync(pathFixture, "fixture");
        Check(EvidenceVaultPaths.ValidateExistingFile(pathVault, pathFixture) == pathFixture, "Evidence path accepts a regular vault file");
        bool outsideRejected = false;
        try { EvidenceVaultPaths.ValidateExistingFile(pathVault, Path.Combine(pathVault, "..", "outside.arve")); }
        catch (InvalidDataException) { outsideRejected = true; }
        Check(outsideRejected, "Evidence path rejects traversal outside the vault");
        var linkedVault = Path.Combine(directory.FullName, "linked-vault");
        var junctionStart = new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c mklink /J \"{linkedVault}\" \"{pathVault}\"")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        using (var junction = System.Diagnostics.Process.Start(junctionStart)!)
        {
            await junction.WaitForExitAsync();
            if (junction.ExitCode != 0) throw new Exception("Could not create test junction");
        }
        try
        {
            bool linkRejected = false;
            try { EvidenceVaultPaths.ValidateExistingFile(linkedVault, Path.Combine(linkedVault, "fixture.arve")); }
            catch (InvalidDataException) { linkRejected = true; }
            Check(linkRejected, "Evidence path rejects redirected parent directories");
        }
        finally { Directory.Delete(linkedVault); }
        var evidenceSource = Path.Combine(directory.FullName, "evidence-source.bin");
        var evidenceEncrypted = Path.Combine(directory.FullName, "evidence.arve");
        var evidenceTampered = Path.Combine(directory.FullName, "evidence-tampered.arve");
        var evidenceBytes = Enumerable.Range(0, 180_000).Select(i => (byte)((i * 31 + 17) & 255)).ToArray();
        await File.WriteAllBytesAsync(evidenceSource, evidenceBytes);
        var cancelledDestination = Path.Combine(directory.FullName, "cancelled.arve");
        using (var cancelledSave = new CancellationTokenSource())
        {
            cancelledSave.Cancel();
            try { await EvidenceVaultStore.SaveEncryptedCopyAsync(evidenceSource, cancelledDestination, cancelledSave.Token); throw new Exception("Cancelled save accepted"); }
            catch (OperationCanceledException) { }
            Check(!File.Exists(cancelledDestination), "Cancelled evidence save creates no destination");
        }
        var oversizedSource = Path.Combine(directory.FullName, "oversized-source.bin");
        using (var oversizedFile = new FileStream(oversizedSource, FileMode.CreateNew, FileAccess.Write))
            oversizedFile.SetLength(EvidenceVaultStore.MaxEvidenceBytes + 1);
        try { await EvidenceVaultStore.SaveEncryptedCopyAsync(oversizedSource, cancelledDestination); throw new Exception("Oversized source accepted"); }
        catch (InvalidDataException) { }
        Check(!File.Exists(cancelledDestination), "Oversized evidence save creates no destination");
        var savedEvidence = await EvidenceVaultStore.SaveEncryptedCopyAsync(evidenceSource, evidenceEncrypted);
        bool existingEvidenceRejected = false;
        try { await EvidenceVaultStore.SaveEncryptedCopyAsync(evidenceSource, evidenceEncrypted); }
        catch (IOException) { existingEvidenceRejected = true; }
        Check(existingEvidenceRejected && File.Exists(evidenceEncrypted),
            "Evidence Vault never deletes an existing destination when CreateNew fails");
        Check(!Directory.EnumerateFiles(directory.FullName, ".*.arve.tmp").Any(),
            "Evidence Vault removes temporary copies after a failed publish");
        Check(savedEvidence.Size == evidenceBytes.Length && savedEvidence.Sha256 == Convert.ToHexString(SHA256.HashData(evidenceBytes)) && EvidenceVaultStore.IsEncryptedCopy(evidenceEncrypted), "Evidence Vault encrypts local copies with DPAPI and records the source SHA-256");
        var encryptedFileBytes = await File.ReadAllBytesAsync(evidenceEncrypted);
        Check(encryptedFileBytes.AsSpan().IndexOf(evidenceBytes) < 0, "Evidence Vault files do not contain the plaintext source bytes");
        bool invalidDigestRejected = false;
        try { await EvidenceVaultStore.VerifyEncryptedCopyAsync(evidenceEncrypted, "invalid"); }
        catch (ArgumentException) { invalidDigestRejected = true; }
        Check(invalidDigestRejected, "Evidence Vault rejects invalid expected SHA-256");
        using (var canceledVerification = new CancellationTokenSource())
        {
            canceledVerification.Cancel();
            bool canceled = false;
            try { await EvidenceVaultStore.VerifyEncryptedCopyAsync(evidenceEncrypted, savedEvidence.Sha256, canceledVerification.Token); }
            catch (OperationCanceledException) { canceled = true; }
            Check(canceled, "Evidence Vault honors cancellation before reading");
        }
        var oversizedEvidence = Path.Combine(directory.FullName, "oversized.arve");
        using (var oversizedFile = new FileStream(oversizedEvidence, FileMode.CreateNew, FileAccess.Write))
            oversizedFile.SetLength(EvidenceVaultStore.MaxEncryptedBytes + 1);
        bool oversizedEvidenceRejected = false;
        try { await EvidenceVaultStore.VerifyEncryptedCopyAsync(oversizedEvidence, savedEvidence.Sha256); }
        catch (InvalidDataException) { oversizedEvidenceRejected = true; }
        Check(oversizedEvidenceRejected, "Evidence Vault rejects oversized encrypted files before decoding");
        var verifiedEvidence = await EvidenceVaultStore.VerifyEncryptedCopyAsync(evidenceEncrypted, savedEvidence.Sha256);
        Check(verifiedEvidence.Match && verifiedEvidence.Size == evidenceBytes.Length, "Evidence Vault verifies encrypted content without writing plaintext copies");
        var emptyEvidence = Path.Combine(directory.FullName, "empty.bin");
        var emptyEncrypted = Path.Combine(directory.FullName, "empty.arve");
        await File.WriteAllBytesAsync(emptyEvidence, []);
        var savedEmpty = await EvidenceVaultStore.SaveEncryptedCopyAsync(emptyEvidence, emptyEncrypted);
        var verifiedEmpty = await EvidenceVaultStore.VerifyEncryptedCopyAsync(emptyEncrypted, savedEmpty.Sha256);
        Check(verifiedEmpty.Match && verifiedEmpty.Size == 0, "Evidence Vault handles empty files");
        File.Copy(evidenceEncrypted, evidenceTampered);
        var tamperedBytes = await File.ReadAllBytesAsync(evidenceTampered);
        tamperedBytes[200] ^= 0x40;
        await File.WriteAllBytesAsync(evidenceTampered, tamperedBytes);
        var tamperingRejected = false;
        try { tamperingRejected = !(await EvidenceVaultStore.VerifyEncryptedCopyAsync(evidenceTampered, savedEvidence.Sha256)).Match; }
        catch (CryptographicException) { tamperingRejected = true; }
        Check(tamperingRejected, "Evidence Vault rejects modified DPAPI-protected chunks");

        var archiveVault = Path.Combine(directory.FullName, "archive-vault");
        var restoredVault = Path.Combine(directory.FullName, "restored-vault");
        Directory.CreateDirectory(archiveVault);
        var archiveBlob = Path.Combine(archiveVault, "0123456789abcdef0123456789abcdef.arve");
        File.Copy(evidenceEncrypted, archiveBlob);
        var archiveSource = new LocalStore(Path.Combine(directory.FullName, "archive-source.sqlite"));
        await archiveSource.InitializeAsync();
        await archiveSource.SaveNoteAsync(new Note("archive-case", "Portable case", "Case data", false, false, DateTimeOffset.UtcNow, "Case", "Active", "High", "backup"));
        await archiveSource.SaveNoteAsync(new Note("archive-evidence", "Evidence · sample", $"SHA-256: {savedEvidence.Sha256}\nЛокальная копия: {archiveBlob}", false, false, DateTimeOffset.UtcNow, "Evidence"));
        var archivePath = Path.Combine(directory.FullName, "investigation.arvbackup");
        await InvestigationArchiveStore.ExportAsync(archiveSource, archivePath, archiveVault);
        var readOnlyArchiveSource = new LocalStore(Path.Combine(directory.FullName, "archive-source.sqlite"), readOnly: true);
        Check((await readOnlyArchiveSource.SearchNotesAsync()).Count == 2, "Read-only archive snapshot can be inspected");
        bool readOnlyWriteRejected = false;
        try { await readOnlyArchiveSource.SetSettingAsync("test-write", "blocked"); }
        catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode == 8) { readOnlyWriteRejected = true; }
        Check(readOnlyWriteRejected, "Read-only archive snapshot rejects writes");
        Check(await InvestigationArchiveStore.ValidateAsync(archivePath) == 1, "Investigation archive validates without importing");
        Check(await InvestigationArchiveStore.PreviewAsync(archivePath) is { Notes: 0, Cases: 1, Evidence: 1, HasDatabaseHash: true }, "Archive preview reports validated record counts and database hash");
        var tamperedDatabaseArchive = Path.Combine(directory.FullName, "tampered-database.arvbackup");
        using (var original = ZipFile.OpenRead(archivePath))
        using (var altered = ZipFile.Open(tamperedDatabaseArchive, ZipArchiveMode.Create))
        {
            foreach (var entry in original.Entries)
            {
                using var input = entry.Open();
                using var output = altered.CreateEntry(entry.FullName).Open();
                input.CopyTo(output);
                if (entry.FullName == "database.sqlite") output.WriteByte(42);
            }
        }
        bool databaseTamperRejected = false;
        try { await InvestigationArchiveStore.ValidateAsync(tamperedDatabaseArchive); }
        catch (InvalidDataException ex) { databaseTamperRejected = ex.Message.Contains("SHA-256 базы"); }
        Check(databaseTamperRejected, "Investigation archive rejects modified database before opening it");
        var archiveTarget = new LocalStore(Path.Combine(directory.FullName, "archive-target.sqlite"));
        await archiveTarget.InitializeAsync();
        await archiveTarget.SaveNoteAsync(new Note("archive-case", "Local case", "Keep this version", false, false, DateTimeOffset.UtcNow, "Case"));
        Check(await InvestigationArchiveStore.ImportAsync(archiveTarget, archivePath, restoredVault) == 1, "Investigation archive restores only non-conflicting records");
        var malformedArchive = Path.Combine(directory.FullName, "duplicate-entry.arvbackup");
        using (var originalZip = System.IO.Compression.ZipFile.OpenRead(archivePath))
        using (var invalidZip = System.IO.Compression.ZipFile.Open(malformedArchive, System.IO.Compression.ZipArchiveMode.Create))
        {
            foreach (var entry in originalZip.Entries)
            {
                var copy = invalidZip.CreateEntry(entry.FullName);
                using var output = copy.Open();
                using var input = entry.Open();
                if (entry.FullName == "manifest.json")
                {
                    var node = System.Text.Json.Nodes.JsonNode.Parse(input)!;
                    var evidence = node["Evidence"]!.AsArray();
                    var duplicate = evidence[0]!.DeepClone();
                    duplicate["NoteId"] = "another-record";
                    evidence.Add(duplicate);
                    System.Text.Json.JsonSerializer.Serialize(output, node);
                }
                else input.CopyTo(output);
            }
        }
        bool invalidPreviewRejected = false;
        try { await InvestigationArchiveStore.ValidateAsync(malformedArchive); }
        catch (InvalidDataException ex) { invalidPreviewRejected = ex.Message.Contains("один файл архива"); }
        Check(invalidPreviewRejected, "Archive preview rejects duplicate evidence references");
        bool duplicateArchiveRejected = false;
        try { await InvestigationArchiveStore.ImportAsync(archiveTarget, malformedArchive, restoredVault); }
        catch (InvalidDataException ex) { duplicateArchiveRejected = ex.Message.Contains("один файл архива"); }
        Check(duplicateArchiveRejected, "Investigation archive rejects shared evidence entries before restoring");
        var restoredEvidence = (await archiveTarget.SearchNotesAsync()).Single(note => note.Id == "archive-evidence");
        var restoredEvidencePath = restoredEvidence.Content.Split('\n').Single(line => line.StartsWith("Локальная копия: ", StringComparison.Ordinal))["Локальная копия: ".Length..];
        var restoredVerification = await EvidenceVaultStore.VerifyEncryptedCopyAsync(restoredEvidencePath, savedEvidence.Sha256);
        Check(File.Exists(restoredEvidencePath) && restoredVerification.Match && (await archiveTarget.SearchNotesAsync()).Single(note => note.Id == "archive-case").Content == "Keep this version", "Investigation archive remaps authenticated encrypted evidence and preserves ID conflicts");
    }

    var path = Path.Combine(directory.FullName, "test.sqlite");
    var store = new LocalStore(path);
    await store.InitializeAsync();
    await store.SetSettingAsync("smoke", "saved");
    await store.SaveNoteAsync(new Note("smoke", "Test title", "Test note", false, false, DateTimeOffset.UtcNow));
    await store.SetSettingAsync("backup-only", "imported");
    await store.SaveNoteAsync(new Note("backup-only", "Backup note", "From the backup", false, false, DateTimeOffset.UtcNow));
    await store.SaveNoteAsync(new Note("case-1", "Case · DNS review", "Case notes", false, false, DateTimeOffset.UtcNow, "Case", "Active", "High", "osint, dns"));
    var reopened = new LocalStore(path);
    Check(await reopened.GetSettingAsync("smoke") == "saved", "SQLite setting persistence");
    var persistedNotes = await reopened.SearchNotesAsync();
    Check(persistedNotes.Count == 3 && persistedNotes.Single(n => n.Id == "case-1") is { Kind: "Case", Status: "Active", Priority: "High", Tags: "osint, dns" }, "SQLite note and case metadata persistence");
    var batchNote = new Note("batch-new", "Timeline", "Source", false, false, DateTimeOffset.UtcNow);
    bool batchRejected = false;
    try { await store.SaveNewNotesAsync([batchNote, batchNote]); }
    catch (Microsoft.Data.Sqlite.SqliteException) { batchRejected = true; }
    Check(batchRejected && !(await store.SearchNotesAsync()).Any(n => n.Id == batchNote.Id),
        "Batch note insert rolls back every row on an ID conflict");
    await store.SaveNewNotesAsync([batchNote, batchNote with { Id = "batch-second" }]);
    Check((await store.SearchNotesAsync()).Count == 5, "Batch note insert commits all rows");
    // Keep the existing backup fixture independent of the batch.
    await store.DeleteNoteAsync("batch-new");
    await store.DeleteNoteAsync("batch-second");
    var backupPath = Path.Combine(directory.FullName, "backup.db");
    await reopened.BackupAsync(backupPath);
    var targetPath = Path.Combine(directory.FullName, "target.db");
    var target = new LocalStore(targetPath);
    await target.InitializeAsync();
    await target.SetSettingAsync("smoke", "keep-local");
    await target.SaveNoteAsync(new Note("smoke", "Local title", "Local version", false, false, DateTimeOffset.UtcNow));
    await target.SaveNoteAsync(new Note("local-only", "Local note", "Preserve this", false, false, DateTimeOffset.UtcNow));
    Check(await target.ImportBackupAsync(backupPath) == 2, "Backup import adds only non-conflicting notes");
    var mergedNotes = await target.SearchNotesAsync();
    Check(mergedNotes.Count == 4 && mergedNotes.Single(n => n.Id == "smoke").Content == "Local version" && mergedNotes.Any(n => n.Id == "backup-only") && mergedNotes.Any(n => n.Id == "local-only") && mergedNotes.Single(n => n.Id == "case-1") is { Kind: "Case", Status: "Active", Priority: "High", Tags: "osint, dns" }, "Backup import preserves case metadata and local notes on ID conflicts");
    Check(await target.GetSettingAsync("smoke") == "keep-local" && await target.GetSettingAsync("backup-only") == "imported", "Backup import preserves local settings and restores missing settings");

    var legacyPath = Path.Combine(directory.FullName, "legacy.sqlite");
    using (var legacy = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={legacyPath}"))
    {
        legacy.Open();
        using var command = legacy.CreateCommand();
        command.CommandText = "CREATE TABLE schema_version(version INTEGER PRIMARY KEY); INSERT INTO schema_version VALUES(1); CREATE TABLE settings(key TEXT PRIMARY KEY,value TEXT NOT NULL); CREATE TABLE notes(id TEXT PRIMARY KEY,title TEXT NOT NULL,content TEXT NOT NULL,pinned INTEGER NOT NULL DEFAULT 0,favorite INTEGER NOT NULL DEFAULT 0,updated TEXT NOT NULL); INSERT INTO notes VALUES('legacy','Old note','Keep this record',0,0,'2026-01-01T00:00:00.0000000+00:00');";
        command.ExecuteNonQuery();
    }
    var legacyBackupPath = Path.Combine(directory.FullName, "legacy-backup.sqlite");
    File.Copy(legacyPath, legacyBackupPath);
    await new LocalStore(legacyBackupPath, readOnly: true).CheckIntegrityAsync();
    using (var cancelledCheck = new CancellationTokenSource())
    {
        cancelledCheck.Cancel();
        bool cancelled = false;
        try { await new LocalStore(legacyBackupPath, readOnly: true).CheckIntegrityAsync(cancelledCheck.Token); }
        catch (OperationCanceledException) { cancelled = true; }
        Check(cancelled, "Cancelled integrity checks stop before opening the database");
    }
    var corruptPath = Path.Combine(directory.FullName, "corrupt.sqlite");
    File.WriteAllBytes(corruptPath, new byte[4096]);
    bool corruptRejected = false;
    try { await new LocalStore(corruptPath, readOnly: true).CheckIntegrityAsync(); }
    catch (InvalidDataException) { corruptRejected = true; }
    catch (Microsoft.Data.Sqlite.SqliteException) { corruptRejected = true; }
    Check(corruptRejected, "Integrity check rejects corrupt database");
    var legacyReadOnly = new LocalStore(legacyBackupPath, readOnly: true);
    Check((await legacyReadOnly.SearchNotesAsync()).Single() is { Id: "legacy", Kind: "Note", Status: "Open", Priority: "Normal", Tags: "" }, "Legacy snapshots can be inspected without migration");
    using (var legacyCheck = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={legacyBackupPath};Mode=ReadOnly;Pooling=False"))
    {
        legacyCheck.Open();
        using var version = legacyCheck.CreateCommand();
        version.CommandText = "SELECT MAX(version) FROM schema_version";
        Check(Convert.ToInt32(version.ExecuteScalar()) == 1, "Read-only inspection leaves legacy schema unchanged");
    }
    var migrated = new LocalStore(legacyPath);
    await migrated.InitializeAsync();
    var migratedNote = (await migrated.SearchNotesAsync()).Single();
    Check(migratedNote is { Id: "legacy", Content: "Keep this record", Kind: "Note", Status: "Open", Priority: "Normal", Tags: "" }, "Additive SQLite migration preserves legacy notes and supplies default case fields");
    var legacyBackupTarget = new LocalStore(Path.Combine(directory.FullName, "legacy-target.sqlite"));
    await legacyBackupTarget.InitializeAsync();
    Check(await legacyBackupTarget.ImportBackupAsync(legacyBackupPath) == 1 && (await legacyBackupTarget.SearchNotesAsync()).Single() is { Id: "legacy", Kind: "Note", Status: "Open" }, "Legacy version-1 backup imports without losing note records");
}
finally
{
    Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
    directory.Delete(recursive: true);
}


}

static async Task VerifyLocalAnalysisFixturesAsync(string mainWindowSource, string yaraEnginePath)
{
var yaraSmokeRoot = Path.Combine(Path.GetTempPath(), "astatradon-yara-smoke-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(yaraSmokeRoot);
try
{
    var terminalRoot = Path.Combine(yaraSmokeRoot, "restricted-terminal-lab");
    Directory.CreateDirectory(terminalRoot);
    await File.WriteAllTextAsync(Path.Combine(terminalRoot, "notes.txt"), "Synthetic lab note", new UTF8Encoding(false));
    var terminal = new RestrictedLabTerminal(terminalRoot);
    var terminalHelp = terminal.Execute("help");
    var terminalList = terminal.Execute("ls");
    var terminalText = terminal.Execute("cat notes.txt");
    var terminalHash = terminal.Execute("sha256 notes.txt");
    var terminalEscape = terminal.Execute("cat ../outside.txt");
    var terminalShell = terminal.Execute("powershell.exe -Command whoami");
    var terminalOversize = terminal.Execute(new string('x', 1025));
    var terminalOversizeLogged = terminal.History.Last().Outcome == "rejected" && terminal.History.Last().Command.Length == 1024;
    for (var index = 0; index < 106; index++) terminal.Execute("pwd");
    Check(terminal.Execute("pwd") == Path.GetFullPath(terminalRoot) &&
          terminalHelp.Contains("Shell", StringComparison.Ordinal) &&
          terminalList.Contains("notes.txt", StringComparison.Ordinal) &&
          terminalText == "Synthetic lab note" &&
          terminalHash.Contains(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("Synthetic lab note"))), StringComparison.Ordinal) &&
          terminalEscape.Contains("запрещены", StringComparison.Ordinal) &&
          terminalShell.Contains("не входит", StringComparison.Ordinal) &&
          terminalOversize.Contains("слишком длинная", StringComparison.Ordinal) && terminalOversizeLogged &&
          terminal.History.Count == 100 && terminal.History.All(item => item.Outcome is "ok" or "rejected") &&
          terminal.History.All(item => item.OutputCharacters <= 8192) &&
          mainWindowSource.Contains("ASTAT Terminal · локальная лаборатория", StringComparison.Ordinal) &&
          mainWindowSource.Contains("new RestrictedLabTerminal(folder.Path)", StringComparison.Ordinal) &&
          mainWindowSource.Contains("local-folder-sha256:{fingerprint}", StringComparison.Ordinal) &&
          mainWindowSource.Contains("Копировать токен папки для области операции", StringComparison.Ordinal) &&
          mainWindowSource.Contains("scope операции до одобрения", StringComparison.Ordinal) &&
          mainWindowSource.Contains("AuthorizeBlackOperationsTerminalCommandAsync", StringComparison.Ordinal) &&
          mainWindowSource.Contains("Сервер не авторизовал команду; локальное выполнение не запускалось", StringComparison.Ordinal) &&
          mainWindowSource.Contains("terminalScopeToken?.Split(':', 2)", StringComparison.Ordinal),
        "ASTAT Terminal stays within the selected lab folder, requires its exact SHA-256 token in the approved operation scope, and records a bounded local session journal");
    var listingRoot = Path.Combine(terminalRoot, "listing");
    Directory.CreateDirectory(listingRoot);
    for (var index = 149; index >= 0; index--)
        await File.WriteAllTextAsync(Path.Combine(listingRoot, $"entry-{index:D3}.txt"), "");
    var listing = terminal.Execute("ls listing");
    Check(listing.Contains("entry-000.txt", StringComparison.Ordinal) &&
          listing.Contains("entry-099.txt", StringComparison.Ordinal) &&
          !listing.Contains("entry-100.txt", StringComparison.Ordinal) &&
          listing.Contains("список ограничен", StringComparison.Ordinal),
        "ASTAT Terminal returns the first sorted page of large directories");
    var detachedTerminalRoot = Path.Combine(yaraSmokeRoot, "detached-terminal-lab");
    Directory.CreateDirectory(detachedTerminalRoot);
    var detachedTerminal = new RestrictedLabTerminal(detachedTerminalRoot);
    Directory.Delete(detachedTerminalRoot);
    Check(detachedTerminal.Execute("pwd").Contains("больше не существует", StringComparison.Ordinal),
        "ASTAT Terminal revalidates that its selected root still exists before each local command");
    var terminalBoundaryPath = Path.Combine(terminalRoot, "terminal-text-boundary.txt");
    await File.WriteAllBytesAsync(terminalBoundaryPath, Enumerable.Repeat((byte)'A', 64 * 1024).ToArray());
    var terminalExactTextLimit = terminal.Execute("cat terminal-text-boundary.txt");
    await File.WriteAllBytesAsync(terminalBoundaryPath, Enumerable.Repeat((byte)'A', 64 * 1024 + 1).ToArray());
    var terminalBeyondTextLimit = terminal.Execute("cat terminal-text-boundary.txt");
    Check(terminalExactTextLimit.Contains("вывод ограничен", StringComparison.Ordinal) &&
          terminalBeyondTextLimit.Contains("превышает лимит 64 КиБ", StringComparison.Ordinal),
        "ASTAT Terminal allows the exact UTF-8 byte limit and rejects an additional byte during bounded reads");
    var yaraRule = Path.Combine(yaraSmokeRoot, "smoke.yar");
    var yaraMatch = Path.Combine(yaraSmokeRoot, "match.bin");
    var yaraNoMatch = Path.Combine(yaraSmokeRoot, "no-match.bin");
    await File.WriteAllTextAsync(yaraRule, "rule AstatRadonSmoke { strings: $marker = \"ASTATRADON_YARA_SMOKE_MARKER\" condition: $marker }", new UTF8Encoding(false));
    await File.WriteAllTextAsync(yaraMatch, "synthetic ASTATRADON_YARA_SMOKE_MARKER", new UTF8Encoding(false));
    await File.WriteAllTextAsync(yaraNoMatch, "synthetic benign fixture", new UTF8Encoding(false));
    var yaraPositive = await YaraStaticScanner.ScanAsync(yaraEnginePath, yaraRule, yaraMatch, CancellationToken.None);
    var yaraNegative = await YaraStaticScanner.ScanAsync(yaraEnginePath, yaraRule, yaraNoMatch, CancellationToken.None);
    Check(yaraPositive.Matched && yaraPositive.Output.Contains("AstatRadonSmoke", StringComparison.Ordinal) &&
          !yaraNegative.Matched && yaraNegative.Output.Contains("Совпадений не найдено", StringComparison.Ordinal) &&
          yaraPositive.SampleSha256 == Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(yaraMatch))) &&
          yaraPositive.RulesSha256 == Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(yaraRule))),
        "YARA reports synthetic match/no-match outcomes with sample and source-rule SHA-256 without network or sample execution");
    await File.WriteAllTextAsync(yaraRule, "include \"external.yar\"\nrule Blocked { condition: true }", new UTF8Encoding(false));
    try { await YaraStaticScanner.ScanAsync(yaraEnginePath, yaraRule, yaraMatch, CancellationToken.None); throw new InvalidOperationException("YARA include was accepted."); }
    catch (InvalidDataException ex) when (ex.Message.Contains("include", StringComparison.OrdinalIgnoreCase)) { }
    Console.WriteLine("PASS YARA scanner rejects rule includes before starting the engine");
    Check(CerberusSandboxMonitorScript.Content.Contains("$script:eventCount -ge ($script:maxEvents - 1)") &&
        CerberusSandboxMonitorScript.Content.Contains("$eventCount -ge ($maxEvents - 1)"),
        "CERBERUS reserves space for the termination marker at the event limit");
    var sandboxProbeDirectory = Path.Combine(yaraSmokeRoot, "sandbox-probe");
    Directory.CreateDirectory(sandboxProbeDirectory);
    using (var reportStream = new MemoryStream(Encoding.UTF8.GetBytes("""
        {"atUtc":"2026-12-25T10:00:00Z","kind":"monitor started","data":{}}
        {"atUtc":"2026-12-25T10:00:00Z","kind":"sample process started in sandbox","data":{}}
        {"atUtc":"2026-12-25T10:00:01Z","kind":"process added","data":{"name":"fixture"}}
        {"atUtc":"2026-12-25T10:00:02Z","kind":"monitor ended","data":{}}
        """)))
    {
        var summary = await CerberusObservationReport.ReadAsync(reportStream);
        Check(CerberusObservationReport.ObservationState(summary) == "Завершение наблюдения отмечено" &&
            CerberusObservationReport.ObservationState(summary with { EndObserved = false }) == "Запуск отмечен, завершение отсутствует" &&
            CerberusObservationReport.ObservationState(summary with { Counts = new Dictionary<string, int> { ["sample not started"] = 1 } }) == "Запуск отменён пользователем" &&
            CerberusObservationReport.ObservationState(summary with { Counts = new Dictionary<string, int> { ["sample start failed in sandbox"] = 1 } }) == "Запуск завершился ошибкой",
            "CERBERUS observation state distinguishes completion, interruption and failed starts");
        using var export = System.Text.Json.JsonDocument.Parse(CerberusObservationReport.ExportJson(summary, DateTimeOffset.UnixEpoch));
        var exported = export.RootElement;
        Check(CerberusObservationReport.ObservationsPerMinute(summary) == 30 &&
            CerberusObservationReport.ObservationsPerMinute(summary with { EndObserved = false }) is null &&
            CerberusObservationReport.ObservationsPerMinute(summary with { LastUtc = summary.FirstUtc }) is null,
            "CERBERUS rates require completed observations and a positive interval");
        var exportedJson = export.RootElement.GetRawText();
        Check(CerberusObservationReport.VerifyExport(exportedJson, summary) &&
            !CerberusObservationReport.VerifyExport(exportedJson.Replace("astatradon.cerberus.summary.v1", "modified"), summary) &&
            !CerberusObservationReport.VerifyExport(exportedJson, summary with { Events = summary.Events + 1 }),
            "CERBERUS verifies exported summary against imported observations");

        Check(exported.GetProperty("schema").GetString() == "astatradon.cerberus.summary.v1" &&
            !exported.GetProperty("provenanceVerified").GetBoolean() &&
            exported.GetProperty("omittedTimelineEvents").GetInt32() == 0 &&
            !exported.GetRawText().Contains("fixture"), "CERBERUS export is versioned and excludes raw event data");
        Check(summary.Timeline.Count == 4 && summary.Timeline[2].Kind == "process added", "CERBERUS timeline preserves event order");
        Check(summary.Events == 4 && summary.EndObserved && summary.Counts["process added"] == 1 &&
            summary.SourceSha256 == Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(reportStream.ToArray())), "CERBERUS imports bounded guest observations with source hash");
    }
    var longReport = "{\"atUtc\":\"2026-12-25T10:00:00Z\",\"kind\":\"monitor started\",\"data\":{}}\n" +
        "{\"atUtc\":\"2026-12-25T10:00:00Z\",\"kind\":\"sample process started in sandbox\",\"data\":{}}\n" +
        string.Concat(Enumerable.Repeat("{\"atUtc\":\"2026-12-25T10:00:00Z\",\"kind\":\"file added\",\"data\":{}}\n", 205));
    using (var longStream = new MemoryStream(Encoding.UTF8.GetBytes(longReport)))
    {
        var limited = await CerberusObservationReport.ReadAsync(longStream);
        Check(limited.Events == 207 && limited.Timeline.Count == CerberusObservationReport.TimelineLimit, "CERBERUS timeline is bounded");
        Check(limited.ActivityMinutes.Count == 1 && limited.ActivityMinutes[0].Observations == 205 &&
            limited.OmittedActivityEvents == 0, "CERBERUS activity includes observations beyond the timeline limit");
    }
    var minuteReport = string.Join("\n", new[] {
        System.Text.Json.JsonSerializer.Serialize(new { atUtc = DateTimeOffset.UnixEpoch, kind = "monitor started", data = new { } }),
        System.Text.Json.JsonSerializer.Serialize(new { atUtc = DateTimeOffset.UnixEpoch, kind = "sample process started in sandbox", data = new { } })
    }.Concat(Enumerable.Range(0, 121).Select(i =>
        System.Text.Json.JsonSerializer.Serialize(new { atUtc = DateTimeOffset.UnixEpoch.AddMinutes(i), kind = "file added", data = new { } }))));
    using (var minuteStream = new MemoryStream(Encoding.UTF8.GetBytes(minuteReport)))
    {
        var activity = await CerberusObservationReport.ReadAsync(minuteStream);
        Check(activity.ActivityMinutes.Count == 120 && activity.OmittedActivityEvents == 1,
            "CERBERUS activity limits distinct minutes and counts omitted observations");
    }
    using (var cancellationAtEnd = new CancellationTokenSource())
    using (var cancelledStream = new CancelAtEndStream(Encoding.UTF8.GetBytes("""{"atUtc":"2026-12-25T10:00:00Z","kind":"monitor started","data":{}}"""), cancellationAtEnd))
    {
        bool cancelledImport = false;
        try { await CerberusObservationReport.ReadAsync(cancelledStream, cancellationAtEnd.Token); }
        catch (OperationCanceledException) { cancelledImport = true; }
        Check(cancelledImport, "CERBERUS import observes cancellation at end of stream");
    }
    foreach (var invalidLifecycle in new[] {
        """{"atUtc":"2026-12-25T10:00:00Z","kind":"monitor started","data":{"name":1,"Name":2}}""",
        """{"atUtc":"2026-12-25T10:00:00Z","kind":"monitor started","Kind":"monitor started","data":{}}""",
        "{\"atUtc\":\"2026-12-25T10:00:00Z\",\"kind\":\"monitor started\",\"data\":{}}\n{\"atUtc\":\"2026-12-25T10:00:01Z\",\"kind\":\"file added\",\"data\":{}}",
        "{\"atUtc\":\"2026-12-25T10:00:00Z\",\"kind\":\"monitor started\",\"data\":{}}\n{\"atUtc\":\"2026-12-25T10:00:01Z\",\"kind\":\"sample not started\",\"data\":{}}\n{\"atUtc\":\"2026-12-25T10:00:02Z\",\"kind\":\"monitor ended\",\"data\":{}}"
    })
    {
        using var lifecycleStream = new MemoryStream(Encoding.UTF8.GetBytes(invalidLifecycle));
        try { await CerberusObservationReport.ReadAsync(lifecycleStream); throw new InvalidOperationException("Invalid lifecycle accepted."); }
        catch (InvalidDataException) { }
    }
    foreach (var invalidSequence in new[] {
        "{\"atUtc\":\"2026-12-25T10:00:01Z\",\"kind\":\"process added\",\"data\":{}}",
        "{\"atUtc\":\"2026-12-25T10:00:01Z\",\"kind\":\"monitor started\",\"data\":{}}\n{\"atUtc\":\"2026-12-25T10:00:00Z\",\"kind\":\"monitor ended\",\"data\":{}}",
        "{\"atUtc\":\"2026-12-25T10:00:00Z\",\"kind\":\"monitor started\",\"data\":{}}\n{\"atUtc\":\"2026-12-25T10:00:01Z\",\"kind\":\"monitor ended\",\"data\":{}}\n{\"atUtc\":\"2026-12-25T10:00:02Z\",\"kind\":\"file added\",\"data\":{}}"
    })
    {
        using var sequenceStream = new MemoryStream(Encoding.UTF8.GetBytes(invalidSequence));
        try { await CerberusObservationReport.ReadAsync(sequenceStream); throw new InvalidOperationException("Invalid sequence accepted."); }
        catch (InvalidDataException) { }
    }
    foreach (var invalid in new[] { "{}", """{"atUtc":"2026-12-25T10:00:00Z","kind":"unknown","data":{}}""", "not json" })
    {
        using var invalidStream = new MemoryStream(Encoding.UTF8.GetBytes(invalid));
        try { await CerberusObservationReport.ReadAsync(invalidStream); throw new InvalidOperationException("Invalid report accepted."); }
        catch (InvalidDataException) { }
    }
    Check(!CerberusSandboxAvailability.IsAvailable(sandboxProbeDirectory),
        "CERBERUS reports Windows Sandbox unavailable when its executable is missing");
    await File.WriteAllBytesAsync(Path.Combine(sandboxProbeDirectory, CerberusSandboxAvailability.ExecutableName), [0x4D, 0x5A]);
    Check(CerberusSandboxAvailability.IsAvailable(sandboxProbeDirectory) &&
          mainWindowSource.Contains("На этом компьютере WindowsSandbox.exe не обнаружен", StringComparison.Ordinal) &&
          mainWindowSource.Contains("CerberusSandboxAvailability.IsAvailable", StringComparison.Ordinal),
        "CERBERUS detects the local Sandbox executable and warns when this computer cannot open the profile");
    var cerberusProfilePath = Path.Combine(yaraSmokeRoot, "offline-lab.wsb");
    var cerberus = await CerberusSandboxProfileBuilder.PrepareAsync(
        yaraMatch, cerberusProfilePath, Path.Combine(yaraSmokeRoot, "cerberus-stage"), CancellationToken.None);
    var sandboxConfig = System.Xml.Linq.XDocument.Load(cerberus.ProfilePath);
    Check(File.Exists(cerberus.StagedSamplePath) &&
          cerberus.SampleSha256 == Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(cerberus.StagedSamplePath))) &&
          sandboxConfig.Root?.Element("ProtectedClient")?.Value == "Enable" &&
          sandboxConfig.Root?.Element("Networking")?.Value == "Disable" &&
          sandboxConfig.Root?.Element("ClipboardRedirection")?.Value == "Disable" &&
          sandboxConfig.Root?.Element("LogonCommand")?.Element("Command")?.Value.Contains("-File C:\\Samples\\monitor.ps1", StringComparison.Ordinal) == true &&
          sandboxConfig.Descendants("ReadOnly").Single().Value == "true" &&
          sandboxConfig.Descendants("SandboxFolder").Single().Value == @"C:\Samples" &&
          File.Exists(Path.Combine(Path.GetDirectoryName(cerberus.StagedSamplePath)!, CerberusSandboxMonitorScript.FileName)) &&
          (await File.ReadAllBytesAsync(Path.Combine(Path.GetDirectoryName(cerberus.StagedSamplePath)!, CerberusSandboxMonitorScript.FileName))).Take(3).SequenceEqual(new byte[] { 0xEF, 0xBB, 0xBF }) &&
          CerberusSandboxMonitorScript.Content.Contains("$maxEvents = 10000", StringComparison.Ordinal) &&
          CerberusSandboxMonitorScript.Content.Contains("$limit = 5 * 60", StringComparison.Ordinal) &&
          CerberusSandboxMonitorScript.Content.Contains("Select-Object -First 512", StringComparison.Ordinal) &&
          CerberusSandboxMonitorScript.Content.Contains("Select-Object -First 256", StringComparison.Ordinal) &&
          CerberusSandboxMonitorScript.Content.Contains("$answer -cne 'RUN'", StringComparison.Ordinal) &&
          CerberusSandboxMonitorScript.Content.Contains("HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\RunOnce", StringComparison.Ordinal) &&
          !CerberusSandboxMonitorScript.Content.Contains("Invoke-WebRequest", StringComparison.OrdinalIgnoreCase),
        "CERBERUS prepares a hash-verified read-only sample and bounded, guest-only monitor with explicit RUN confirmation and networking disabled");
    var boundedFixture = Path.Combine(yaraSmokeRoot, "bounded-fixture.bin");
    using (var fixture = new FileStream(boundedFixture, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
    {
        fixture.SetLength(CerberusSandboxProfileBuilder.MaximumSampleBytes + 1);
        fixture.Position = 0;
        var rejected = false;
        try { await CerberusSandboxProfileBuilder.CopyAndHashAsync(fixture); }
        catch (InvalidDataException) { rejected = true; }
        Check(rejected, "CERBERUS bounds actual stream bytes even without a length precheck");
    }
    using (var cancelled = new CancellationTokenSource())
    {
        cancelled.Cancel();
        try { await CerberusSandboxProfileBuilder.CopyAndHashAsync(new MemoryStream([1]), cancellationToken: cancelled.Token); throw new InvalidOperationException("Cancellation ignored."); }
        catch (OperationCanceledException) { }
    }
    var rejectedCerberusProfile = false;
    try { await CerberusSandboxProfileBuilder.PrepareAsync(yaraMatch, Path.Combine(yaraSmokeRoot, "unsafe.txt"), Path.Combine(yaraSmokeRoot, "cerberus-stage"), CancellationToken.None); }
    catch (ArgumentException) { rejectedCerberusProfile = true; }
    Check(rejectedCerberusProfile && !File.Exists(Path.Combine(yaraSmokeRoot, "unsafe.txt")),
        "CERBERUS rejects non-WSB output paths before creating a profile");
    var samePathSample = Path.Combine(yaraSmokeRoot, "source.wsb");
    await File.WriteAllTextAsync(samePathSample, "sample bytes must not be overwritten");
    var samePathRejected = false;
    try { await CerberusSandboxProfileBuilder.PrepareAsync(samePathSample, samePathSample, Path.Combine(yaraSmokeRoot, "cerberus-stage"), CancellationToken.None); }
    catch (ArgumentException) { samePathRejected = true; }
    Check(samePathRejected && await File.ReadAllTextAsync(samePathSample) == "sample bytes must not be overwritten",
        "CERBERUS prevents a selected profile path from overwriting the source sample");
}
finally { Directory.Delete(yaraSmokeRoot, recursive: true); }
}

static async Task VerifyShadowAndVaultReceiptsAsync()
{
    var indices = new List<int>();
    var intervals = new List<TimeSpan>();
    using var keyUsageJson = System.Text.Json.JsonDocument.Parse("""{"activeKeyId":"new","keys":[{"keyId":"new","configured":true,"active":true,"fileCount":2},{"keyId":"old","configured":true,"active":false,"fileCount":0}]}""");
    var usage = VaultKeyUsage.Parse(keyUsageJson.RootElement);
    using var retirementInventory = JsonDocument.Parse(usage.Export(DateTimeOffset.UnixEpoch));
    Check(usage.AssessRetirement("new", null).Status == "active" &&
          usage.AssessRetirement("old", null).Status == "backup_inventory_required" &&
          usage.AssessRetirement("old", retirementInventory.RootElement).Status == "independent_recovery_check_required" &&
          new VaultKeyUsage("new", [new("new", true, true, 0), new("old", true, false, 1)])
              .AssessRetirement("old", keyUsageJson.RootElement).Status == "live_files",
        "Key retirement assessment never authorizes removal from inventory alone");
    using var usageExport = System.Text.Json.JsonDocument.Parse(usage.Export(DateTimeOffset.UnixEpoch));
    bool duplicateBackupRejected = false;
    try { _ = usage.AssessBackupSet([usageExport.RootElement, usageExport.RootElement]); }
    catch (InvalidDataException) { duplicateBackupRejected = true; }
    Check(duplicateBackupRejected, "Black Vault rejects duplicate backup inventory exports");
    var reordered = System.Text.Json.Nodes.JsonNode.Parse(usage.Export(DateTimeOffset.UnixEpoch))!;
    var reorderedKeys = reordered["keys"]!.AsArray();
    var firstKey = reorderedKeys[0]!.DeepClone();
    reorderedKeys.RemoveAt(0);
    reorderedKeys.Add(firstKey);
    using var reorderedInventory = JsonDocument.Parse(reordered.ToJsonString());
    bool reorderedRejected = false;
    try { _ = usage.AssessBackupSet([usageExport.RootElement, reorderedInventory.RootElement]); }
    catch (InvalidDataException) { reorderedRejected = true; }
    Check(reorderedRejected, "Black Vault rejects duplicate inventories with reordered keys");
    var duplicateFieldJson = usage.Export(DateTimeOffset.UnixEpoch).Replace("\"format\":", "\"format\":\"astatradon-black-vault-key-usage-v1\",\"format\":");
    using var duplicateFieldInventory = JsonDocument.Parse(duplicateFieldJson);
    bool duplicateFieldRejected = false;
    try { _ = usage.AssessBackupSet([duplicateFieldInventory.RootElement]); }
    catch (InvalidDataException) { duplicateFieldRejected = true; }
    Check(duplicateFieldRejected, "Black Vault rejects ambiguous inventory fields");
    var missingBackupTime = System.Text.Json.Nodes.JsonNode.Parse(usage.Export(DateTimeOffset.UnixEpoch))!;
    missingBackupTime.AsObject().Remove("observedAtUtc");
    using var missingBackupTimeJson = JsonDocument.Parse(missingBackupTime.ToJsonString());
    bool missingBackupTimeRejected = false;
    try { _ = usage.AssessBackupSet([missingBackupTimeJson.RootElement]); }
    catch (InvalidDataException) { missingBackupTimeRejected = true; }
    Check(missingBackupTimeRejected, "Black Vault requires a UTC observation time for backup inventories");
    var changedInventory = new VaultKeyUsage("next", [new("next", true, true, 1), new("new", true, false, 1)]);
    using var changedExport = System.Text.Json.JsonDocument.Parse(changedInventory.Export(DateTimeOffset.UnixEpoch.AddDays(1)));
    bool reversedInventoryRejected = false;
    try { VaultKeyUsage.CompareInventories(changedExport.RootElement, usageExport.RootElement); }
    catch (InvalidDataException) { reversedInventoryRejected = true; }
    Check(reversedInventoryRejected, "Black Vault rejects reversed inventory timestamps");
    bool missingTimeRecoveryRejected = false;
    try { usage.CheckRecoveryInventory(missingBackupTimeJson.RootElement); }
    catch (InvalidDataException) { missingTimeRecoveryRejected = true; }
    Check(missingTimeRecoveryRejected, "Black Vault recovery requires a timestamped export");
    var countChanges = VaultKeyUsage.CompareInventories(usageExport.RootElement, changedExport.RootElement);
    Check(countChanges.Count == 3 && countChanges.Single(c => c.KeyId == "new").LaterCount == 1 &&
          countChanges.Single(c => c.KeyId == "old").LaterCount is null &&
          countChanges.Single(c => c.KeyId == "next").EarlierCount is null &&
          VaultKeyUsage.CompareInventories(usageExport.RootElement, usageExport.RootElement).Count == 0,
        "Black Vault inventory comparison distinguishes absent keys from zero counts");
    var changedUsage = new VaultKeyUsage("next", [new("next", true, true, 0), new("new", false, false, 2)]);
    var recovery = changedUsage.CheckRecoveryInventory(usageExport.RootElement);
    using (var duplicateInventory = JsonDocument.Parse("""{"format":"astatradon-black-vault-key-usage-v1","format":"astatradon-black-vault-key-usage-v1"}"""))
    {
        try { changedUsage.CheckRecoveryInventory(duplicateInventory.RootElement); throw new Exception("Duplicate fields accepted."); }
        catch (InvalidDataException) { }
        try { usage.AssessRetirement("old", duplicateInventory.RootElement); throw new Exception("Duplicate fields accepted."); }
        catch (InvalidDataException) { }
    }
    Check(recovery.Count == 1 && recovery[0].KeyId == "new" && recovery[0].BackupFiles == 2 && !recovery[0].AvailableForRecovery &&
          usage.CheckRecoveryInventory(usageExport.RootElement).Single().AvailableForRecovery,
        "Black Vault recovery inventory identifies missing configured keys for historical files");
    try { changedUsage.CheckRecoveryInventory(keyUsageJson.RootElement); throw new Exception("Unidentified inventory accepted"); }
    catch (InvalidDataException) { }
    Check(usageExport.RootElement.GetProperty("format").GetString() == "astatradon-black-vault-key-usage-v1" &&
          usageExport.RootElement.GetProperty("keys").GetArrayLength() == 2 &&
          usageExport.RootElement.GetProperty("limitation").GetString()!.Contains("backups"),
        "Black Vault usage export includes counts and backup limitations");
    Check(usage.Keys.Count == 2 && usage.RetirementStatus(usage.Keys[1]).Contains("резервные копии"),
        "Black Vault key usage does not treat zero live references as retirement approval");
    using var invalidUsage = System.Text.Json.JsonDocument.Parse("""{"activeKeyId":"new","keys":[{"keyId":"new","configured":false,"active":true,"fileCount":0}]}""");
    try { VaultKeyUsage.Parse(invalidUsage.RootElement); throw new Exception("Invalid key usage accepted"); }
    catch (InvalidDataException) { }
    using var duplicateUsage = System.Text.Json.JsonDocument.Parse("""{"activeKeyId":"new","keys":[{"keyId":"new","configured":true,"active":true,"fileCount":0,"FileCount":2}]}""");
    try { VaultKeyUsage.Parse(duplicateUsage.RootElement); throw new Exception("Duplicate key usage field accepted"); }
    catch (InvalidDataException) { }
    using var receiptJson = System.Text.Json.JsonDocument.Parse(
        """{"observedAt":"2026-12-28T12:00:00Z","changeKind":"unchanged","contentHash":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""");
    var receipt = ShadowObservationReceipt.Parse(receiptJson.RootElement);
    var seriesJson = ShadowSeriesSummary.Export("example.org", "A", [receipt]);
    Check(ShadowSeriesSummary.Verify(seriesJson, "example.org", "A", [receipt]) &&
        !ShadowSeriesSummary.Verify(seriesJson, "other.org", "A", [receipt]) &&
        !ShadowSeriesSummary.Verify(seriesJson.Replace("astatradon.shadow.series.v1", "modified"), "example.org", "A", [receipt]),
        "SHADOW verifies exported series against target and receipts");

    using (var seriesExport = System.Text.Json.JsonDocument.Parse(ShadowSeriesSummary.Export("EXAMPLE.ORG.", "A", [receipt])))
    {
        Check(seriesExport.RootElement.GetProperty("domain").GetString() == "example.org" &&
            seriesExport.RootElement.GetProperty("observations").GetArrayLength() == 1 &&
            seriesExport.RootElement.GetProperty("recordType").GetString() == "A",
            "SHADOW series exports normalized target and receipts");
    }
    try { ShadowSeriesSummary.Export("example.org", "INVALID", [receipt]); throw new Exception("Invalid series type accepted"); }
    catch (ArgumentException) { }
    try { ShadowSeriesSummary.Describe([receipt with { ChangeKind = "invalid" }]); throw new Exception("Invalid series state accepted"); }
    catch (ArgumentException) { }

    Check(ShadowSeriesSummary.Describe([receipt, receipt with { ObservedAt = receipt.ObservedAt.AddMinutes(15), ContentHash = new string('B', 64), ChangeKind = "changed" }])
        .Contains("переходов с изменением хеша: 1"), "SHADOW series counts changes between consecutive observations");
    try { ShadowSeriesSummary.Describe([receipt, receipt with { ObservedAt = receipt.ObservedAt.AddMinutes(15), ChangeKind = "changed" }]); throw new Exception("Inconsistent change kind accepted"); }
    catch (ArgumentException) { }
    try { ShadowSeriesSummary.Describe([receipt, receipt]); throw new Exception("Duplicate observation time accepted"); }
    catch (ArgumentException) { }
    try { ShadowSeriesSummary.Describe([receipt, receipt with { ObservedAt = receipt.ObservedAt.AddMinutes(-1) }]); throw new Exception("Unordered series accepted"); }
    catch (ArgumentException) { }
    try { ShadowSeriesSummary.Describe([receipt with { ContentHash = "invalid" }]); throw new Exception("Invalid series hash accepted"); }
    catch (ArgumentException) { }
    try { ShadowSeriesSummary.Describe([receipt with { ObservedAt = default }]); throw new Exception("Missing series timestamp accepted"); }
    catch (ArgumentException) { }
    using var targetReceipt = System.Text.Json.JsonDocument.Parse(
        """{"domain":"example.org","type":"A","observedAt":"2026-12-28T12:00:00Z","changeKind":"baseline","contentHash":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""");
    Check(ShadowObservationReceipt.ParseForTarget(targetReceipt.RootElement, "EXAMPLE.ORG", "A").ChangeKind == "baseline",
        "SHADOW receipt matches requested target");
    try { ShadowObservationReceipt.ParseForTarget(targetReceipt.RootElement, "example.org", "CT"); throw new Exception("DNS accepted as CT"); }
    catch (InvalidDataException) { }
    try { ShadowObservationReceipt.ParseForTarget(targetReceipt.RootElement, "example.org", "INVALID"); throw new Exception("Invalid target type accepted"); }
    catch (ArgumentException) { }
    using var emptyTime = System.Text.Json.JsonDocument.Parse(targetReceipt.RootElement.GetRawText().Replace("2026-12-28T12:00:00Z", "0001-01-01T00:00:00Z"));
    try { ShadowObservationReceipt.Parse(emptyTime.RootElement); throw new Exception("Default timestamp accepted"); }
    catch (InvalidDataException) { }
    using var ctReceipt = System.Text.Json.JsonDocument.Parse(
        """{"domain":"example.org","results":[],"observedAt":"2026-12-28T12:00:00Z","changeKind":"baseline","contentHash":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""");
    Check(ShadowObservationReceipt.ParseForTarget(ctReceipt.RootElement, "example.org", "CT").ChangeKind == "baseline",
        "SHADOW CT receipt matches requested kind");
    try { ShadowObservationReceipt.ParseForTarget(targetReceipt.RootElement, "other.org", "A"); throw new Exception("Wrong domain accepted"); }
    catch (InvalidDataException) { }
    try { ShadowObservationReceipt.ParseForTarget(targetReceipt.RootElement, "example.org", "AAAA"); throw new Exception("Wrong type accepted"); }
    catch (InvalidDataException) { }
    using var badKind = System.Text.Json.JsonDocument.Parse(
        """{"observedAt":"2026-12-28T12:00:00Z","changeKind":"unexpected","contentHash":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""");
    try { ShadowObservationReceipt.Parse(badKind.RootElement); throw new Exception("Unknown change kind accepted"); }
    catch (InvalidDataException) { }
    Check(receipt.ContentHash == new string('A', 64),
        "SHADOW receipts normalize valid hashes");
    using var invalidReceipt = System.Text.Json.JsonDocument.Parse("""{"observedAt":"2026-12-28T12:00:00Z","changeKind":"unchanged","contentHash":"invalid"}""");
    try { ShadowObservationReceipt.Parse(invalidReceipt.RootElement); throw new Exception("Invalid receipt accepted"); }
    catch (InvalidDataException) { }
    using var duplicateReceipt = System.Text.Json.JsonDocument.Parse(
        """{"observedAt":"2026-12-28T12:00:00Z","changeKind":"unchanged","ChangeKind":"changed","contentHash":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""");
    try { ShadowObservationReceipt.Parse(duplicateReceipt.RootElement); throw new Exception("Duplicate receipt field accepted"); }
    catch (InvalidDataException) { }
    await ShadowObservationSeries.RunAsync((index, token) =>
    {
        indices.Add(index);
        return Task.CompletedTask;
    }, CancellationToken.None, (interval, token) =>
    {
        intervals.Add(interval);
        return Task.CompletedTask;
    });
    Check(indices.SequenceEqual(new[] { 0, 1, 2, 3 }) && intervals.Count == 3 &&
        intervals.All(x => x == TimeSpan.FromMinutes(15)), "SHADOW series bounds observations and intervals");
    using var cancellation = new CancellationTokenSource();
    int calls = 0;
    try
    {
        await ShadowObservationSeries.RunAsync((index, token) =>
        {
            calls++;
            cancellation.Cancel();
            return Task.CompletedTask;
        }, cancellation.Token, (interval, token) => Task.CompletedTask);
        throw new InvalidOperationException("Cancelled series continued.");
    }
    catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
    Check(calls == 1, "SHADOW series stops immediately after cancellation");
}

sealed class SmokeAccount(SessionResponse? initialSession) : IAccountGateway
{
    public SessionResponse? Session { get; private set; } = initialSession;
    public int ProfileCalls { get; private set; }
    public void Restore(SessionResponse? session) => Session = session;
    public Task RegisterAsync(RegisterRequest request, CancellationToken ct = default) => Task.CompletedTask;
    public Task LoginAsync(LoginRequest request, CancellationToken ct = default) => Task.CompletedTask;
    public Task LogoutAsync(CancellationToken ct = default) => Task.CompletedTask;
    public Task RequestResetAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task ResendAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task<ProfileResponse> ProfileAsync(CancellationToken ct = default)
    {
        ProfileCalls++;
        throw new InvalidOperationException("Profile should not be requested during startup.");
    }
}

sealed class SmokeSessionVault(SessionResponse? storedSession) : ISessionVault
{
    public SessionResponse? StoredSession { get; private set; } = storedSession;
    public int LoadCalls { get; private set; }
    public Task<SessionResponse?> LoadAsync()
    {
        LoadCalls++;
        return Task.FromResult(StoredSession);
    }
    public Task SaveAsync(SessionResponse? session)
    {
        StoredSession = session;
        return Task.CompletedTask;
    }
}

sealed class InlineProgress<T>(Action<T> report) : IProgress<T>
{
    public void Report(T value) => report(value);
}

sealed class DelegateHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => send(request, cancellationToken);
}

sealed class HangingReadStream : Stream
{
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() => throw new NotSupportedException();
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        return 0;
    }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}

sealed class CancelAtEndStream(byte[] data, CancellationTokenSource cancellation) : MemoryStream(data)
{
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        int count = Read(buffer.Span);
        if (count == 0) cancellation.Cancel();
        return ValueTask.FromResult(count);
    }
}