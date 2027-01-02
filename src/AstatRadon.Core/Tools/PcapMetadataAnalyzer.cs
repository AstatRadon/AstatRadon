using System.Buffers.Binary;
using System.Net;

namespace AstatRadon.Core.Tools;

public sealed record PcapEndpointSummary(string Endpoint, int Packets);
public sealed record PcapConnectionSummary(string Protocol, string Source, string Destination, int Packets);

public sealed record PcapMetadataReport(
    string Format,
    string LinkType,
    int PacketCount,
    int TruncatedPacketCount,
    int UnclassifiedPacketCount,
    DateTimeOffset? FirstPacketUtc,
    DateTimeOffset? LastPacketUtc,
    IReadOnlyDictionary<string, int> ProtocolCounts,
    IReadOnlyList<PcapEndpointSummary> TopEndpoints,
    IReadOnlyList<PcapConnectionSummary> TopConnections,
    IReadOnlyList<PcapApplicationMetadata> ApplicationMetadata,
    string Limitations)
{
    public string? AppliedProtocolFilter { get; init; }
    public string? AppliedAddressFilter { get; init; }
    public ushort? AppliedPortFilter { get; init; }
    public int SummaryPacketCount { get; init; }
    public DateTimeOffset? FirstSummaryPacketUtc { get; init; }
    public DateTimeOffset? LastSummaryPacketUtc { get; init; }
    public bool SummaryTimestampsIncomplete { get; init; }
    public bool DistinctSummaryLimitReached { get; init; }
    public IReadOnlyList<PcapTrafficMinute> TrafficTimeline { get; init; } = [];
    public bool TrafficTimelineTruncated { get; init; }
    public bool TcpReassemblyLimited { get; init; }
}

/// <summary>Reads classic PCAP record headers and bounded packet prefixes. Packet payloads are never retained.</summary>
public static class PcapMetadataAnalyzer
{
    public const int MaximumCaptureBytes = 100 * 1024 * 1024;
    public const int MaximumPackets = 1_000_000;
    private const int MaximumCapturedPacketBytes = 1024 * 1024;
    private const int PacketPrefixBytes = MaximumCapturedPacketBytes;
    private const int MaximumUniqueEndpoints = 20_000;

    public static PcapMetadataReport Analyze(Stream input, CancellationToken cancellationToken = default, PcapPacketFilter? filter = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        filter?.Validate();
        if (!input.CanRead) throw new ArgumentException("Поток не поддерживает чтение.", nameof(input));
        if (input.CanSeek && input.Length - input.Position > MaximumCaptureBytes)
            throw new InvalidDataException("PCAP превышает локальный лимит 100 МиБ.");

        var budget = MaximumCaptureBytes;
        var header = ReadExact(input, 24, ref budget, cancellationToken, allowEmpty: false);
        var magic = BinaryPrimitives.ReadUInt32LittleEndian(header);
        var littleEndian = magic switch
        {
            0xA1B2C3D4 or 0xA1B23C4D => true,
            0xD4C3B2A1 or 0x4D3CB2A1 => false,
            _ => throw new InvalidDataException("Файл не является классическим PCAP с поддерживаемой сигнатурой.")
        };
        var nanosecondResolution = magic is 0xA1B23C4D or 0x4D3CB2A1;
        var major = ReadU16(header.AsSpan(4, 2), littleEndian);
        var minor = ReadU16(header.AsSpan(6, 2), littleEndian);
        if (major != 2 || minor != 4) throw new InvalidDataException("Поддерживается только классический PCAP версии 2.4.");
        var snapLength = ReadU32(header.AsSpan(16, 4), littleEndian);
        var linkType = ReadU32(header.AsSpan(20, 4), littleEndian);
        if (snapLength == 0 || snapLength > MaximumCapturedPacketBytes)
            throw new InvalidDataException("Заявленный snap length PCAP превышает допустимый предел 1 МиБ.");
        var linkName = LinkTypeName(linkType);
        if (linkName is null) throw new InvalidDataException($"Тип канального уровня {linkType} не поддерживается.");

        var protocols = new Dictionary<string, int>(StringComparer.Ordinal);
        var endpoints = new Dictionary<string, int>(StringComparer.Ordinal);
        var connections = new Dictionary<(string Protocol, string Source, string Destination), int>();
        var applicationMetadata = new Dictionary<(string Kind, string Value), int>();
        var limits = new PcapSummaryLimits();
        var timeline = new PcapTrafficTimeline();
        var tcpStreams = new PcapTcpStreamAssembler();
        var packets = 0;
        var truncated = 0;
        var unclassified = 0;
        var summaryPackets = 0;
        DateTimeOffset? first = null;
        DateTimeOffset? last = null;
        DateTimeOffset? firstSummary = null, lastSummary = null;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var firstByte = input.ReadByte();
            if (firstByte < 0) break;
            if (budget <= 0) throw new InvalidDataException("PCAP превышает локальный лимит 100 МиБ.");
            budget--;
            if (packets >= MaximumPackets) throw new InvalidDataException("Количество записей PCAP превышает локальный предел 1 000 000.");
            var packetHeader = new byte[16];
            packetHeader[0] = (byte)firstByte;
            ReadExactInto(input, packetHeader.AsSpan(1), ref budget, cancellationToken);
            var seconds = ReadU32(packetHeader.AsSpan(0, 4), littleEndian);
            var fraction = ReadU32(packetHeader.AsSpan(4, 4), littleEndian);
            var capturedLength = ReadU32(packetHeader.AsSpan(8, 4), littleEndian);
            var originalLength = ReadU32(packetHeader.AsSpan(12, 4), littleEndian);
            var fractionLimit = nanosecondResolution ? 1_000_000_000U : 1_000_000U;
            if (fraction >= fractionLimit || capturedLength > snapLength || capturedLength > MaximumCapturedPacketBytes || originalLength < capturedLength)
                throw new InvalidDataException("Заголовок записи PCAP содержит недопустимое время или длину пакета.");
            DateTimeOffset timestamp;
            try
            {
                var milliseconds = nanosecondResolution ? fraction / 1_000_000U : fraction / 1_000U;
                timestamp = DateTimeOffset.FromUnixTimeSeconds(seconds).AddMilliseconds(milliseconds);
            }
            catch (ArgumentOutOfRangeException ex) { throw new InvalidDataException("Временная метка PCAP находится вне допустимого диапазона.", ex); }

            var prefixLength = (int)Math.Min(capturedLength, PacketPrefixBytes);
            var prefix = ReadExact(input, prefixLength, ref budget, cancellationToken, allowEmpty: true);
            SkipExact(input, capturedLength - (uint)prefixLength, ref budget, cancellationToken);
            if (capturedLength < originalLength) truncated++;

            var packet = ClassifyPacket(prefix, linkType);
            if (packet is null) unclassified++;
            else if (filter is null || filter.Matches(packet.Value.Protocol, packet.Value.Endpoints))
            {
                summaryPackets++;
                if (firstSummary is null || timestamp < firstSummary) firstSummary = timestamp;
                if (lastSummary is null || timestamp > lastSummary) lastSummary = timestamp;
                timeline.Add(timestamp, packet.Value.Protocol);
                protocols[packet.Value.Protocol] = protocols.GetValueOrDefault(packet.Value.Protocol) + 1;
                foreach (var endpoint in packet.Value.Endpoints)
                {
                    if (endpoints.Count < MaximumUniqueEndpoints || endpoints.ContainsKey(endpoint))
                        endpoints[endpoint] = endpoints.GetValueOrDefault(endpoint) + 1;
                }
                if (packet.Value.Endpoints.Length == 2)
                {
                    var connection = (packet.Value.Protocol, packet.Value.Endpoints[0], packet.Value.Endpoints[1]);
                    limits.Increment(connections, connection);
                }
            }
            if (filter is null || packet is not null && filter.Matches(packet.Value.Protocol, packet.Value.Endpoints))
            {
                var isTcp = tcpStreams.TryAnalyze(prefix, linkType, out var metadata);
                if (!isTcp) metadata = PcapApplicationHeaderAnalyzer.Analyze(prefix, linkType);
                if (metadata is not null)
                {
                    var key = (metadata.Kind, metadata.Value);
                    limits.Increment(applicationMetadata, key);
                }
            }
            if (first is null || timestamp < first) first = timestamp;
            if (last is null || timestamp > last) last = timestamp;
            packets++;
        }

        return new PcapMetadataReport("Classic PCAP 2.4", linkName, packets, truncated, unclassified, first, last,
            protocols.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
            endpoints.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).Take(20)
                .Select(x => new PcapEndpointSummary(x.Key, x.Value)).ToArray(),
            connections.OrderByDescending(x => x.Value).ThenBy(x => x.Key.Protocol, StringComparer.Ordinal)
                .ThenBy(x => x.Key.Source, StringComparer.Ordinal).ThenBy(x => x.Key.Destination, StringComparer.Ordinal).Take(20)
                .Select(x => new PcapConnectionSummary(x.Key.Protocol, x.Key.Source, x.Key.Destination, x.Value)).ToArray(),
            applicationMetadata.OrderByDescending(x => x.Value).ThenBy(x => x.Key.Kind, StringComparer.Ordinal)
                .ThenBy(x => x.Key.Value, StringComparer.Ordinal).Take(20)
                .Select(x => new PcapApplicationMetadata(x.Key.Kind, $"{x.Key.Value} · {x.Value:N0} пак.") { PacketOccurrences = x.Value }).ToArray(),
            "Локальная сводка заголовков. Проверяются заявленные границы IPv4/IPv6 пакетов; извлекаются только DNS question/response code, HTTP method/Host и response status, TLS ClientHello SNI. Для TCP собираются префиксы до 16 КиБ в пределах до 256 потоков и 8 ожидающих сегментов на поток; конфликтующие перекрытия отклоняются. IPv6 extension headers и фильтры ограничены. Payload и другие HTTP-заголовки не сохраняются в отчёте. Метаданные не доказывают атрибуцию или событие.")
        { AppliedProtocolFilter = filter?.Protocol, AppliedAddressFilter = filter?.Address, AppliedPortFilter = filter?.Port, SummaryPacketCount = summaryPackets, FirstSummaryPacketUtc = firstSummary, LastSummaryPacketUtc = lastSummary, DistinctSummaryLimitReached = limits.Reached, TrafficTimeline = timeline.Snapshot(), TrafficTimelineTruncated = timeline.Truncated, TcpReassemblyLimited = tcpStreams.Limited };
    }

    internal static (string Protocol, string[] Endpoints)? ClassifyPacket(ReadOnlySpan<byte> frame, uint linkType)
    {
        var offset = 0;
        ushort etherType;
        if (linkType == 1)
        {
            if (frame.Length < 14) return null;
            etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(12, 2));
            offset = 14;
            for (var depth = 0; depth < 2 && etherType is 0x8100 or 0x88A8 or 0x9100; depth++)
            {
                if (frame.Length < offset + 4) return null;
                etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 2, 2));
                offset += 4;
            }
        }
        else if (linkType == 113)
        {
            if (frame.Length < 16) return null;
            etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(14, 2));
            offset = 16;
        }
        else
        {
            if (frame.Length == 0) return null;
            etherType = (frame[0] >> 4) switch { 4 => 0x0800, 6 => 0x86DD, _ => (ushort)0 };
        }

        if (etherType == 0x0800)
        {
            if (frame.Length < offset + 20 || frame[offset] >> 4 != 4) return null;
            var headerLength = (frame[offset] & 0x0F) * 4;
            if (headerLength < 20 || frame.Length < offset + headerLength) return null;
            var totalLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 2, 2));
            if (totalLength < headerLength) return null;
            frame = frame[..Math.Min(frame.Length, offset + totalLength)];
            if ((BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 6, 2)) & 0x1FFF) != 0)
                return null; // Non-initial fragments do not contain the transport header.
            var source = new IPAddress(frame.Slice(offset + 12, 4)).ToString();
            var destination = new IPAddress(frame.Slice(offset + 16, 4)).ToString();
            return Transport(frame, offset + headerLength, frame[offset + 9], source, destination);
        }
        if (etherType == 0x86DD)
        {
            if (frame.Length < offset + 40 || frame[offset] >> 4 != 6) return null;
            var payloadLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 4, 2));
            if (payloadLength == 0) return null; // IPv6 jumbograms are outside this bounded parser.
            frame = frame[..Math.Min(frame.Length, offset + 40 + payloadLength)];
            var source = new IPAddress(frame.Slice(offset + 8, 16)).ToString();
            var destination = new IPAddress(frame.Slice(offset + 24, 16)).ToString();
            var nextHeader = frame[offset + 6];
            offset += 40;
            if (!TrySkipIpv6Extensions(frame, ref offset, ref nextHeader)) return null;
            return Transport(frame, offset, nextHeader, source, destination);
        }
        return null;
    }

    internal static bool TrySkipIpv6Extensions(ReadOnlySpan<byte> frame, ref int offset, ref byte nextHeader, bool requireComplete = false)
    {
        var extensionCount = 0;
        var extensionBytes = 0;
        while (nextHeader is 0 or 43 or 44 or 51 or 60)
        {
            if (++extensionCount > 8 || frame.Length < offset + 2) return false;
            var current = nextHeader;
            var following = frame[offset];
            var length = current switch
            {
                44 => 8,
                51 => (frame[offset + 1] + 2) * 4,
                _ => (frame[offset + 1] + 1) * 8
            };
            if (length < 8 || frame.Length < offset + length || extensionBytes + length > 256) return false;
            if (current == 44 && (BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 2, 2)) & (requireComplete ? 0xFFF9 : 0xFFF8)) != 0)
                return false; // Non-initial fragments do not contain the transport header.
            offset += length;
            extensionBytes += length;
            nextHeader = following;
        }
        return true;
    }

    private static (string Protocol, string[] Endpoints)? Transport(ReadOnlySpan<byte> frame, int offset, byte protocol, string source, string destination)
    {
        var label = protocol switch { 6 => "TCP", 17 => "UDP", 1 => "ICMPv4", 58 => "ICMPv6", _ => $"IP protocol {protocol}" };
        if (protocol is 6 or 17)
        {
            if (protocol == 17)
            {
                if (frame.Length < offset + 8) return null;
                var datagramLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 4, 2));
                if (datagramLength < 8) return null;
            }
            else
            {
                if (frame.Length < offset + 20) return null;
                var tcpHeaderLength = (frame[offset + 12] >> 4) * 4;
                if (tcpHeaderLength < 20 || frame.Length < offset + tcpHeaderLength) return null;
            }
            var sourcePort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset, 2));
            var destinationPort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 2, 2));
            static string Endpoint(string address, ushort port) => address.Contains(':') ? $"[{address}]:{port}" : $"{address}:{port}";
            return (label, [Endpoint(source, sourcePort), Endpoint(destination, destinationPort)]);
        }
        if (protocol is 1 or 58) return (label, [$"{source} ({label})", $"{destination} ({label})"]);
        return (label, [$"{source} ({label})", $"{destination} ({label})"]);
    }

    internal static string? LinkTypeName(uint type) => type switch
    {
        1 => "Ethernet",
        101 or 12 => "Raw IP",
        113 => "Linux cooked capture v1",
        _ => null
    };

    private static ushort ReadU16(ReadOnlySpan<byte> data, bool littleEndian) => littleEndian
        ? BinaryPrimitives.ReadUInt16LittleEndian(data) : BinaryPrimitives.ReadUInt16BigEndian(data);
    private static uint ReadU32(ReadOnlySpan<byte> data, bool littleEndian) => littleEndian
        ? BinaryPrimitives.ReadUInt32LittleEndian(data) : BinaryPrimitives.ReadUInt32BigEndian(data);

    private static byte[] ReadExact(Stream stream, int length, ref int budget, CancellationToken cancellationToken, bool allowEmpty)
    {
        if (length == 0 && allowEmpty) return [];
        if (length > budget) throw new InvalidDataException("PCAP превышает локальный лимит 100 МиБ.");
        var result = new byte[length];
        ReadExactInto(stream, result, ref budget, cancellationToken);
        return result;
    }

    private static void ReadExactInto(Stream stream, Span<byte> destination, ref int budget, CancellationToken cancellationToken)
    {
        if (destination.Length > budget) throw new InvalidDataException("PCAP превышает локальный лимит 100 МиБ.");
        var read = 0;
        while (read < destination.Length)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = stream.Read(destination[read..]);
            if (count == 0) throw new InvalidDataException("PCAP обрывается внутри заголовка или записи.");
            read += count;
            budget -= count;
        }
    }

    private static void SkipExact(Stream stream, uint length, ref int budget, CancellationToken cancellationToken)
    {
        if (length > budget) throw new InvalidDataException("PCAP превышает локальный лимит 100 МиБ.");
        Span<byte> discard = stackalloc byte[8192];
        while (length > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = stream.Read(discard[..(int)Math.Min((uint)discard.Length, length)]);
            if (count == 0) throw new InvalidDataException("PCAP содержит неполную запись пакета.");
            length -= (uint)count;
            budget -= count;
        }
    }
}
