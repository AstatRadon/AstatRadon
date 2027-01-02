using System.Buffers.Binary;

namespace AstatRadon.Core.Tools;

/// <summary>Reads bounded PCAP-NG section, interface, and packet blocks without retaining packet payloads.</summary>
public static class PcapNgMetadataAnalyzer
{
    private const int MaximumCaptureBytes = 100 * 1024 * 1024;
    private const int MaximumPackets = 1_000_000;
    private const int MaximumBlockBytes = 2 * 1024 * 1024;
    private const int PrefixBytes = 1024 * 1024;
    private const int MaximumUniqueEndpoints = 20_000;
    public const int MaximumInterfacesPerSection = 4096;
    private const uint SectionHeader = 0x0A0D0D0A;

    private sealed record Interface(uint LinkType, uint SnapLength, ulong TimestampDenominator, long TimestampOffsetSeconds);

    public static PcapMetadataReport Analyze(Stream input, CancellationToken cancellationToken = default, PcapPacketFilter? filter = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        filter?.Validate();
        if (!input.CanRead) throw new ArgumentException("Поток не поддерживает чтение.", nameof(input));
        if (input.CanSeek && input.Length - input.Position > MaximumCaptureBytes)
            throw new InvalidDataException("PCAP-NG превышает локальный лимит 100 МиБ.");

        var budget = MaximumCaptureBytes;
        var protocols = new Dictionary<string, int>(StringComparer.Ordinal);
        var endpoints = new Dictionary<string, int>(StringComparer.Ordinal);
        var connections = new Dictionary<(string Protocol, string Source, string Destination), int>();
        var applicationMetadata = new Dictionary<(string Kind, string Value), int>();
        var limits = new PcapSummaryLimits();
        var timeline = new PcapTrafficTimeline();
        var interfaceStreams = new Dictionary<uint, PcapTcpStreamAssembler>();
        bool tcpReassemblyLimited = false;
        PcapTcpStreamAssembler? StreamsFor(uint id)
        {
            if (interfaceStreams.TryGetValue(id, out var streams)) return streams;
            // Bound aggregate memory even when a capture declares many interfaces.
            if (interfaceStreams.Count >= 16) { tcpReassemblyLimited = true; return null; }
            interfaceStreams[id] = streams = new PcapTcpStreamAssembler();
            return streams;
        }
        var interfaces = new List<Interface>();
        var packetCount = 0;
        var truncatedCount = 0;
        var unclassifiedCount = 0;
        var summaryPacketCount = 0;
        DateTimeOffset? first = null;
        DateTimeOffset? last = null;
        DateTimeOffset? firstSummary = null, lastSummary = null;
        bool summaryTimestampsIncomplete = false;
        var linkNames = new HashSet<string>(StringComparer.Ordinal);
        var hasSection = false;
        var littleEndian = true;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var firstByte = input.ReadByte();
            if (firstByte < 0) break;
            budget--;
            if (budget < 0) throw new InvalidDataException("PCAP-NG превышает локальный лимит 100 МиБ.");
            var blockHead = new byte[8];
            blockHead[0] = (byte)firstByte;
            ReadExactInto(input, blockHead.AsSpan(1), ref budget, cancellationToken);
            var rawType = BinaryPrimitives.ReadUInt32BigEndian(blockHead.AsSpan(0, 4));
            if (rawType == SectionHeader)
            {
                var sectionTail = new byte[4];
                ReadExactInto(input, sectionTail, ref budget, cancellationToken);
                littleEndian = sectionTail.SequenceEqual(new byte[] { 0x4D, 0x3C, 0x2B, 0x1A });
                if (!littleEndian && !sectionTail.SequenceEqual(new byte[] { 0x1A, 0x2B, 0x3C, 0x4D }))
                    throw new InvalidDataException("PCAP-NG содержит неверный byte-order magic.");
                var sectionLength = ReadU32(blockHead.AsSpan(4, 4), littleEndian);
                if (sectionLength < 28 || sectionLength > MaximumBlockBytes || sectionLength - 12 > budget)
                    throw new InvalidDataException("Размер section header PCAP-NG недопустим.");
                var sectionRest = ReadExact(input, (int)sectionLength - 12, ref budget, cancellationToken);
                if (ReadU32(sectionRest.AsSpan(sectionRest.Length - 4), littleEndian) != sectionLength)
                    throw new InvalidDataException("Длина PCAP-NG section header не совпадает.");
                var major = ReadU16(sectionRest.AsSpan(0, 2), littleEndian);
                if (major != 1) throw new InvalidDataException("Поддерживается только PCAP-NG версии 1.x.");
                interfaces.Clear();
                tcpReassemblyLimited |= interfaceStreams.Values.Any(s => s.Limited);
                interfaceStreams.Clear();
                hasSection = true;
                continue;
            }
            if (!hasSection) throw new InvalidDataException("PCAP-NG должен начинаться с section header.");
            var blockType = ReadU32(blockHead.AsSpan(0, 4), littleEndian);
            var totalLength = ReadU32(blockHead.AsSpan(4, 4), littleEndian);
            if (totalLength < 12 || totalLength > MaximumBlockBytes || totalLength - 8 > budget)
                throw new InvalidDataException("Размер блока PCAP-NG превышает допустимый предел.");
            var body = ReadExact(input, (int)totalLength - 8, ref budget, cancellationToken);
            if (ReadU32(body.AsSpan(body.Length - 4), littleEndian) != totalLength)
                throw new InvalidDataException("Длины блока PCAP-NG не совпадают.");
            var bodyData = body.AsSpan(0, body.Length - 4);

            if (blockType == 1) // Interface Description Block
            {
                if (interfaces.Count >= MaximumInterfacesPerSection)
                    throw new InvalidDataException("Число интерфейсов в секции PCAP-NG превышает допустимый предел.");
                if (bodyData.Length < 8) throw new InvalidDataException("Interface block PCAP-NG обрезан.");
                var linkType = ReadU16(bodyData[..2], littleEndian);
                var snapLength = ReadU32(bodyData[4..8], littleEndian);
                if (snapLength == 0 || snapLength > 1024 * 1024 || PcapMetadataAnalyzer.LinkTypeName(linkType) is not { } linkName)
                    throw new InvalidDataException("PCAP-NG использует неподдерживаемый link type или snap length.");
                var denominator = 1_000_000UL;
                long timestampOffset = 0;
                var hasResolution = false;
                var hasOffset = false;
                var optionOffset = 8;
                while (optionOffset + 4 <= bodyData.Length)
                {
                    var code = ReadU16(bodyData.Slice(optionOffset, 2), littleEndian);
                    var length = ReadU16(bodyData.Slice(optionOffset + 2, 2), littleEndian);
                    optionOffset += 4;
                    if (code == 0)
                    {
                        if (length != 0) throw new InvalidDataException("Конец списка параметров PCAP-NG имеет неверную длину.");
                        break;
                    }
                    var padded = (length + 3) & ~3;
                    if (optionOffset + padded > bodyData.Length) throw new InvalidDataException("PCAP-NG interface option обрезан.");
                    if (code == 9 && (length != 1 || hasResolution)) throw new InvalidDataException("Разрешение времени PCAP-NG имеет неверную длину или повторяется.");
                    if (code == 9 && length == 1)
                    {
                        hasResolution = true;
                        var resolution = bodyData[optionOffset];
                        var exponent = resolution & 0x7F;
                        if ((resolution & 0x80) == 0 && exponent <= 9) denominator = Pow10(exponent);
                        else if ((resolution & 0x80) != 0 && exponent <= 30) denominator = 1UL << exponent;
                        else throw new InvalidDataException("Разрешение временных меток PCAP-NG слишком велико.");
                    }
                    if (code == 14)
                    {
                        if (length != 8 || hasOffset) throw new InvalidDataException("Смещение времени PCAP-NG имеет неверную длину или повторяется.");
                        hasOffset = true;
                        timestampOffset = littleEndian
                            ? BinaryPrimitives.ReadInt64LittleEndian(bodyData.Slice(optionOffset, 8))
                            : BinaryPrimitives.ReadInt64BigEndian(bodyData.Slice(optionOffset, 8));
                    }
                    optionOffset += padded;
                }
                interfaces.Add(new(linkType, snapLength, denominator, timestampOffset));
                linkNames.Add(linkName);
            }
            else if (blockType == 6) // Enhanced Packet Block
            {
                if (bodyData.Length < 20) throw new InvalidDataException("Enhanced packet block PCAP-NG обрезан.");
                if (packetCount >= MaximumPackets) throw new InvalidDataException("Количество записей PCAP-NG превышает локальный предел 1 000 000.");
                var interfaceId = ReadU32(bodyData[..4], littleEndian);
                if (interfaceId >= interfaces.Count) throw new InvalidDataException("PCAP-NG ссылается на отсутствующий интерфейс.");
                var capturedLength = ReadU32(bodyData[12..16], littleEndian);
                var originalLength = ReadU32(bodyData[16..20], littleEndian);
                var iface = interfaces[(int)interfaceId];
                var paddedLength = ((ulong)capturedLength + 3) & ~3UL;
                if (capturedLength > iface.SnapLength || capturedLength > 1024 * 1024 || originalLength < capturedLength || 20 + paddedLength > (ulong)bodyData.Length)
                    throw new InvalidDataException("Длина пакета PCAP-NG недопустима или выходит за блок.");
                var timestampValue = ((ulong)ReadU32(bodyData[4..8], littleEndian) << 32) | ReadU32(bodyData[8..12], littleEndian);
                var seconds = timestampValue / iface.TimestampDenominator;
                if (seconds > long.MaxValue) throw new InvalidDataException("Временная метка PCAP-NG вне диапазона.");
                DateTimeOffset timestamp;
                try { timestamp = DateTimeOffset.FromUnixTimeSeconds(checked((long)seconds + iface.TimestampOffsetSeconds)).AddTicks((long)((timestampValue % iface.TimestampDenominator) * (ulong)TimeSpan.TicksPerSecond / iface.TimestampDenominator)); }
                catch (Exception ex) when (ex is ArgumentOutOfRangeException or OverflowException) { throw new InvalidDataException("Временная метка PCAP-NG вне диапазона.", ex); }
                ProcessPacket(bodyData.Slice(20, (int)Math.Min(capturedLength, PrefixBytes)), capturedLength, originalLength, iface.LinkType,
                    timestamp, protocols, endpoints, connections, applicationMetadata, StreamsFor(interfaceId), limits, timeline, filter, ref packetCount, ref truncatedCount, ref unclassifiedCount, ref summaryPacketCount, ref first, ref last, ref firstSummary, ref lastSummary, ref summaryTimestampsIncomplete);
            }
            else if (blockType == 3) // Simple Packet Block, section interface 0, timestamp unavailable
            {
                if (bodyData.Length < 4 || interfaces.Count == 0) throw new InvalidDataException("Simple packet block PCAP-NG не имеет интерфейса.");
                if (packetCount >= MaximumPackets) throw new InvalidDataException("Количество записей PCAP-NG превышает локальный предел 1 000 000.");
                var originalLength = ReadU32(bodyData[..4], littleEndian);
                var capturedLength = Math.Min(originalLength, interfaces[0].SnapLength);
                var paddedLength = ((ulong)capturedLength + 3) & ~3UL;
                if (capturedLength > 1024 * 1024 || 4 + paddedLength > (ulong)bodyData.Length)
                    throw new InvalidDataException("Simple packet block PCAP-NG обрезан.");
                ProcessPacket(bodyData.Slice(4, (int)Math.Min(capturedLength, PrefixBytes)), capturedLength, originalLength, interfaces[0].LinkType,
                    null, protocols, endpoints, connections, applicationMetadata, StreamsFor(0), limits, timeline, filter, ref packetCount, ref truncatedCount, ref unclassifiedCount, ref summaryPacketCount, ref first, ref last, ref firstSummary, ref lastSummary, ref summaryTimestampsIncomplete);
            }
        }

        if (!hasSection || linkNames.Count == 0) throw new InvalidDataException("PCAP-NG не содержит поддерживаемого интерфейса.");
        return new PcapMetadataReport("PCAP-NG 1.x", string.Join(", ", linkNames.Order(StringComparer.Ordinal)), packetCount, truncatedCount,
            unclassifiedCount, first, last,
            protocols.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Value),
            endpoints.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).Take(20)
                .Select(x => new PcapEndpointSummary(x.Key, x.Value)).ToArray(),
            connections.OrderByDescending(x => x.Value).ThenBy(x => x.Key.Protocol, StringComparer.Ordinal)
                .ThenBy(x => x.Key.Source, StringComparer.Ordinal).ThenBy(x => x.Key.Destination, StringComparer.Ordinal).Take(20)
                .Select(x => new PcapConnectionSummary(x.Key.Protocol, x.Key.Source, x.Key.Destination, x.Value)).ToArray(),
            applicationMetadata.OrderByDescending(x => x.Value).ThenBy(x => x.Key.Kind, StringComparer.Ordinal)
                .ThenBy(x => x.Key.Value, StringComparer.Ordinal).Take(20)
                .Select(x => new PcapApplicationMetadata(x.Key.Kind, $"{x.Key.Value} · {x.Value:N0} пак.") { PacketOccurrences = x.Value }).ToArray(),
            "Локальная сводка заголовков. Проверяются заявленные границы IPv4/IPv6 пакетов; извлекаются только DNS question/response code, HTTP method/Host и response status, TLS ClientHello SNI. TCP-префиксы разделены по секциям и интерфейсам. Состояние сохраняется для первых 16 использованных интерфейсов секции, до 256 потоков на интерфейс и 16 КиБ на поток. Для остальных интерфейсов анализируются отдельные пакеты. IPv6 extension headers и фильтры ограничены. Payload и другие HTTP-заголовки не сохраняются в отчёте; чтение не является захватом трафика или доказательством атрибуции.")
        { AppliedProtocolFilter = filter?.Protocol, AppliedAddressFilter = filter?.Address, AppliedPortFilter = filter?.Port, SummaryPacketCount = summaryPacketCount, FirstSummaryPacketUtc = firstSummary, LastSummaryPacketUtc = lastSummary, SummaryTimestampsIncomplete = summaryTimestampsIncomplete, DistinctSummaryLimitReached = limits.Reached, TrafficTimeline = timeline.Snapshot(), TrafficTimelineTruncated = timeline.Truncated, TcpReassemblyLimited = tcpReassemblyLimited || interfaceStreams.Values.Any(s => s.Limited) };
    }

    private static void ProcessPacket(ReadOnlySpan<byte> prefix, uint capturedLength, uint originalLength, uint linkType,
        DateTimeOffset? timestamp, Dictionary<string, int> protocols, Dictionary<string, int> endpoints,
        Dictionary<(string Protocol, string Source, string Destination), int> connections,
        Dictionary<(string Kind, string Value), int> applicationMetadata, PcapTcpStreamAssembler? tcpStreams, PcapSummaryLimits limits, PcapTrafficTimeline timeline,
        PcapPacketFilter? filter, ref int packetCount, ref int truncatedCount, ref int unclassifiedCount, ref int summaryPacketCount,
        ref DateTimeOffset? first, ref DateTimeOffset? last, ref DateTimeOffset? firstSummary, ref DateTimeOffset? lastSummary, ref bool summaryTimestampsIncomplete)
    {
        if (capturedLength < originalLength) truncatedCount++;
        var packet = PcapMetadataAnalyzer.ClassifyPacket(prefix, linkType);
        var matchesFilter = packet is not null && (filter is null || filter.Matches(packet.Value.Protocol, packet.Value.Endpoints));
        if (matchesFilter || filter is null)
        {
            PcapApplicationMetadata? metadata = null;
            var isTcp = tcpStreams?.TryAnalyze(prefix, linkType, out metadata) ?? false;
            if (!isTcp) metadata = PcapApplicationHeaderAnalyzer.Analyze(prefix, linkType);
            if (metadata is not null)
            {
                var key = (metadata.Kind, metadata.Value);
                limits.Increment(applicationMetadata, key);
            }
        }
        if (packet is null) unclassifiedCount++;
        else if (matchesFilter)
        {
            summaryPacketCount++;
            if (timestamp is null) summaryTimestampsIncomplete = true;
            else
            {
                if (firstSummary is null || timestamp < firstSummary) firstSummary = timestamp;
                if (lastSummary is null || timestamp > lastSummary) lastSummary = timestamp;
            }
            if (timestamp is not null) timeline.Add(timestamp.Value, packet.Value.Protocol);
            protocols[packet.Value.Protocol] = protocols.GetValueOrDefault(packet.Value.Protocol) + 1;
            foreach (var endpoint in packet.Value.Endpoints)
                if (endpoints.Count < MaximumUniqueEndpoints || endpoints.ContainsKey(endpoint))
                    endpoints[endpoint] = endpoints.GetValueOrDefault(endpoint) + 1;
            if (packet.Value.Endpoints.Length == 2)
            {
                var connection = (packet.Value.Protocol, packet.Value.Endpoints[0], packet.Value.Endpoints[1]);
                limits.Increment(connections, connection);
            }
        }
        if (timestamp is not null) { if (first is null || timestamp < first) first = timestamp; if (last is null || timestamp > last) last = timestamp; }
        packetCount++;
    }

    private static byte[] ReadExact(Stream stream, int length, ref int budget, CancellationToken token)
    {
        if (length < 0 || length > budget) throw new InvalidDataException("PCAP-NG превышает локальный лимит 100 МиБ.");
        var result = new byte[length];
        ReadExactInto(stream, result, ref budget, token);
        return result;
    }

    private static void ReadExactInto(Stream stream, Span<byte> output, ref int budget, CancellationToken token)
    {
        if (output.Length > budget) throw new InvalidDataException("PCAP-NG превышает локальный лимит 100 МиБ.");
        var offset = 0;
        while (offset < output.Length)
        {
            token.ThrowIfCancellationRequested();
            var count = stream.Read(output[offset..]);
            if (count == 0) throw new InvalidDataException("PCAP-NG обрывается внутри блока.");
            offset += count;
            budget -= count;
        }
    }

    private static ushort ReadU16(ReadOnlySpan<byte> data, bool littleEndian) => littleEndian
        ? BinaryPrimitives.ReadUInt16LittleEndian(data) : BinaryPrimitives.ReadUInt16BigEndian(data);
    private static uint ReadU32(ReadOnlySpan<byte> data, bool littleEndian) => littleEndian
        ? BinaryPrimitives.ReadUInt32LittleEndian(data) : BinaryPrimitives.ReadUInt32BigEndian(data);
    private static ulong Pow10(int exponent) { ulong value = 1; for (var i = 0; i < exponent; i++) value *= 10; return value; }
}
