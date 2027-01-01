using System.Buffers.Binary;
using System.Text;

namespace AstatRadon.Core.Tools;

public sealed record PcapApplicationMetadata(string Kind, string Value)
{
    public int PacketOccurrences { get; init; } = 1;
}

/// <summary>Extracts a small allow-list of application metadata from an in-memory packet prefix.</summary>
public static class PcapApplicationHeaderAnalyzer
{
    private static readonly HashSet<string> HttpMethods = new(StringComparer.Ordinal)
    { "GET", "HEAD", "POST", "PUT", "DELETE", "OPTIONS", "PATCH", "CONNECT" };

    public static PcapApplicationMetadata? Analyze(ReadOnlySpan<byte> frame, uint linkType)
    {
        if (!TryFindNetworkLayer(frame, linkType, out var networkOffset, out var version)) return null;
        byte protocol;
        int transportOffset;
        if (version == 4)
        {
            if (frame.Length < networkOffset + 20 || frame[networkOffset] >> 4 != 4) return null;
            var headerLength = (frame[networkOffset] & 15) * 4;
            if (headerLength < 20 || frame.Length < networkOffset + headerLength) return null;
            var totalLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(networkOffset + 2, 2));
            if (totalLength < headerLength) return null;
            frame = frame[..Math.Min(frame.Length, networkOffset + totalLength)];
            if ((BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(networkOffset + 6, 2)) & 0x3FFF) != 0) return null;
            protocol = frame[networkOffset + 9];
            transportOffset = networkOffset + headerLength;
        }
        else
        {
            if (frame.Length < networkOffset + 40 || frame[networkOffset] >> 4 != 6) return null;
            var payloadLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(networkOffset + 4, 2));
            if (payloadLength == 0) return null;
            frame = frame[..Math.Min(frame.Length, networkOffset + 40 + payloadLength)];
            protocol = frame[networkOffset + 6];
            transportOffset = networkOffset + 40;
            if (!PcapMetadataAnalyzer.TrySkipIpv6Extensions(frame, ref transportOffset, ref protocol, requireComplete: true)) return null;
        }

        int applicationOffset;
        ushort sourcePort;
        ushort destinationPort;
        if (protocol == 17)
        {
            if (frame.Length < transportOffset + 8) return null;
            sourcePort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(transportOffset, 2));
            destinationPort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(transportOffset + 2, 2));
            var udpLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(transportOffset + 4, 2));
            if (udpLength < 8 || udpLength > frame.Length - transportOffset) return null;
            applicationOffset = transportOffset + 8;
            if (sourcePort == 53 || destinationPort == 53)
                return ReadDnsMetadata(frame.Slice(applicationOffset, udpLength - 8));
            return null;
        }
        if (protocol != 6 || frame.Length < transportOffset + 20) return null;
        sourcePort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(transportOffset, 2));
        destinationPort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(transportOffset + 2, 2));
        var tcpHeaderLength = (frame[transportOffset + 12] >> 4) * 4;
        if (tcpHeaderLength < 20 || frame.Length < transportOffset + tcpHeaderLength) return null;
        applicationOffset = transportOffset + tcpHeaderLength;
        return AnalyzeTcpPayload(sourcePort, destinationPort, frame[applicationOffset..]);
    }

    public static PcapApplicationMetadata? AnalyzeTcpPayload(ushort sourcePort, ushort destinationPort, ReadOnlySpan<byte> payload)
    {
        if (sourcePort == 53 || destinationPort == 53)
        {
            var dns = ReadDnsTcpQuestion(payload);
            if (dns is not null) return dns;
        }
        if (sourcePort is 80 or 8080 or 8000 || destinationPort is 80 or 8080 or 8000)
        {
            var response = ReadHttpResponse(payload);
            if (response is not null) return response;
            var http = ReadHttpHost(payload);
            if (http is not null) return http;
        }
        if (sourcePort == 443 || destinationPort == 443) return ReadTlsServerName(payload);
        return null;
    }

    private static bool TryFindNetworkLayer(ReadOnlySpan<byte> frame, uint linkType, out int offset, out int version)
    {
        offset = 0;
        if (linkType == 1)
        {
            if (frame.Length < 14) { version = 0; return false; }
            var etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(12, 2));
            offset = 14;
            for (var depth = 0; depth < 2 && etherType is 0x8100 or 0x88A8 or 0x9100; depth++)
            {
                if (frame.Length < offset + 4) { version = 0; return false; }
                etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(offset + 2, 2));
                offset += 4;
            }
            version = etherType switch { 0x0800 => 4, 0x86DD => 6, _ => 0 };
            return version != 0;
        }
        if (linkType == 113)
        {
            if (frame.Length < 16) { version = 0; return false; }
            var etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(14, 2));
            offset = 16;
            version = etherType switch { 0x0800 => 4, 0x86DD => 6, _ => 0 };
            return version != 0;
        }
        if (linkType is not (101 or 12) || frame.Length == 0) { version = 0; return false; }
        version = frame[0] >> 4;
        return version is 4 or 6;
    }

    private static PcapApplicationMetadata? ReadDnsMetadata(ReadOnlySpan<byte> data)
    {
        if (data.Length < 12) return null;
        if ((data[2] & 0x80) == 0) return ReadDnsQuestion(data);
        // Only standard responses with one uncompressed IN question are supported.
        // Do not retain answer records, addresses or additional sections.
        if (data.Length > 4096 || (data[2] & 0x78) != 0) return null;
        var query = data.ToArray();
        query[2] &= 0x7F;
        var question = ReadDnsQuestion(query);
        if (question is null) return null;
        var code = data[3] & 15;
        var label = code switch { 0 => "NOERROR", 1 => "FORMERR", 2 => "SERVFAIL", 3 => "NXDOMAIN", 4 => "NOTIMP", 5 => "REFUSED", _ => $"RCODE{code}" };
        return new("DNS response", $"{question.Value} · {label}");
    }

    private static PcapApplicationMetadata? ReadDnsQuestion(ReadOnlySpan<byte> data)
    {
        if (data.Length < 17 || (data[2] & 0x80) != 0 || BinaryPrimitives.ReadUInt16BigEndian(data.Slice(4, 2)) == 0) return null;
        // Only standard queries with exactly one question are supported.
        if ((data[2] & 0x78) != 0 || BinaryPrimitives.ReadUInt16BigEndian(data.Slice(4, 2)) != 1) return null;
        var offset = 12;
        var terminated = false;
        var labels = new List<string>(8);
        var total = 0;
        while (offset < data.Length)
        {
            var length = data[offset++];
            if (length == 0) { terminated = true; break; }
            if (length > 63 || offset + length > data.Length || (length & 0xC0) != 0 || labels.Count >= 127) return null;
            var labelBytes = data.Slice(offset, length);
            foreach (var value in labelBytes) if (!IsHostByte(value)) return null;
            var label = Encoding.ASCII.GetString(labelBytes).ToLowerInvariant();
            total += label.Length + (labels.Count == 0 ? 0 : 1);
            if (total > 253) return null;
            labels.Add(label);
            offset += length;
        }
        if (!terminated || labels.Count == 0 || offset + 4 > data.Length) return null;
        if (BinaryPrimitives.ReadUInt16BigEndian(data.Slice(offset + 2, 2)) != 1) return null;
        var type = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(offset, 2));
        var typeName = type switch { 1 => "A", 28 => "AAAA", 5 => "CNAME", 15 => "MX", 16 => "TXT", 33 => "SRV", 65 => "HTTPS", _ => $"TYPE{type}" };
        return new("DNS question", $"{string.Join('.', labels)} · {typeName}");
    }

    private static PcapApplicationMetadata? ReadDnsTcpQuestion(ReadOnlySpan<byte> payload)
    {
        if (payload.Length < 2) return null;
        var messageLength = BinaryPrimitives.ReadUInt16BigEndian(payload[..2]);
        if (messageLength < 12 || messageLength > payload.Length - 2) return null;
        return ReadDnsMetadata(payload.Slice(2, messageLength));
    }

    private static PcapApplicationMetadata? ReadHttpResponse(ReadOnlySpan<byte> data)
    {
        // Only the status line is retained. Headers, cookies and body are excluded.
        var end = FindCrlf(data);
        if (end < 12 || end > 128) return null;
        var line = data[..end];
        if (!(line.StartsWith("HTTP/1.0 "u8) || line.StartsWith("HTTP/1.1 "u8))) return null;
        if (line[9] is < (byte)'1' or > (byte)'5' ||
            line[10] is < (byte)'0' or > (byte)'9' ||
            line[11] is < (byte)'0' or > (byte)'9' ||
            (line.Length > 12 && line[12] != (byte)' ')) return null;
        foreach (var value in line) if (value is < 32 or > 126) return null;
        return new("HTTP response", Encoding.ASCII.GetString(line.Slice(9, 3)));
    }

    private static PcapApplicationMetadata? ReadHttpHost(ReadOnlySpan<byte> data)
    {
        var headerEnd = FindCrlfCrlf(data);
        if (headerEnd < 0 || headerEnd > 16384) return null;
        var firstLineEnd = FindCrlf(data);
        if (firstLineEnd <= 0 || firstLineEnd > 128) return null;
        var firstLine = Encoding.ASCII.GetString(data[..firstLineEnd]);
        var parts = firstLine.Split(' ');
        if (parts.Length != 3 || !HttpMethods.Contains(parts[0]) || parts[1].Length == 0 ||
            parts[2] is not ("HTTP/1.0" or "HTTP/1.1")) return null;
        var offset = firstLineEnd + 2;
        string? host = null;
        while (offset < headerEnd)
        {
            var lineEnd = FindCrlf(data[offset..]);
            if (lineEnd <= 0 || lineEnd > 512 || offset + lineEnd > headerEnd) return null;
            var line = data.Slice(offset, lineEnd);
            if (line[0] is 32 or 9) return null; // Obsolete folded headers are ambiguous.
            if (line.Length > 5 && IsHostHeader(line[..5]))
            {
                if (host is not null) return null;
                host = Encoding.ASCII.GetString(line[5..]).Trim();
                if (!IsValidHost(host, allowPort: true)) return null;
            }
            offset += lineEnd + 2;
        }
        return host is null ? null : new("HTTP request", $"{parts[0]} · {host.ToLowerInvariant()}");
    }

    private static PcapApplicationMetadata? ReadTlsServerName(ReadOnlySpan<byte> data)
    {
        if (data.Length < 9 || data[0] != 22 || data[1] != 3 || data[2] > 4 || data[5] != 1) return null;
        var recordLength = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(3, 2));
        var handshakeLength = (data[6] << 16) | (data[7] << 8) | data[8];
        if (recordLength < 4 || recordLength > 16384 || recordLength > data.Length - 5 ||
            handshakeLength > recordLength - 4 || handshakeLength < 38) return null;
        // Parse only the declared ClientHello body, excluding later records or handshakes.
        var hello = data.Slice(9, handshakeLength);
        if (hello[0] != 3) return null;
        var offset = 34;
        var sessionLength = hello[offset++];
        if (sessionLength > 32 || sessionLength > hello.Length - offset) return null;
        offset += sessionLength;
        if (offset + 2 > hello.Length) return null;
        var cipherLength = BinaryPrimitives.ReadUInt16BigEndian(hello.Slice(offset, 2)); offset += 2;
        if (cipherLength < 2 || cipherLength % 2 != 0 || cipherLength > hello.Length - offset) return null;
        offset += cipherLength;
        if (offset >= hello.Length) return null;
        var compressionLength = hello[offset++];
        if (compressionLength == 0 || compressionLength > hello.Length - offset) return null;
        offset += compressionLength;
        if (offset + 2 > hello.Length) return null;
        var extensionsLength = BinaryPrimitives.ReadUInt16BigEndian(hello.Slice(offset, 2)); offset += 2;
        if (extensionsLength != hello.Length - offset) return null;
        var extensionsEnd = offset + extensionsLength;
        string? serverName = null;
        bool seenSni = false;
        while (offset < extensionsEnd)
        {
            if (extensionsEnd - offset < 4) return null;
            var type = BinaryPrimitives.ReadUInt16BigEndian(hello.Slice(offset, 2));
            var length = BinaryPrimitives.ReadUInt16BigEndian(hello.Slice(offset + 2, 2)); offset += 4;
            if (length > extensionsEnd - offset) return null;
            if (type == 0)
            {
                if (seenSni || length < 5) return null;
                seenSni = true;
                var extension = hello.Slice(offset, length);
                var listLength = BinaryPrimitives.ReadUInt16BigEndian(extension[..2]);
                if (listLength != length - 2 || extension[2] != 0) return null;
                var hostLength = BinaryPrimitives.ReadUInt16BigEndian(extension.Slice(3, 2));
                if (hostLength == 0 || hostLength != length - 5) return null;
                var host = Encoding.ASCII.GetString(extension.Slice(5, hostLength));
                if (!IsValidHost(host, allowPort: false)) return null;
                serverName = host.ToLowerInvariant();
            }
            offset += length;
        }
        return serverName is null ? null : new("TLS SNI", serverName);
    }

    private static int FindCrlf(ReadOnlySpan<byte> data)
    {
        for (var i = 0; i + 1 < data.Length; i++) if (data[i] == 13 && data[i + 1] == 10) return i;
        return -1;
    }

    private static int FindCrlfCrlf(ReadOnlySpan<byte> data)
    {
        for (var i = 0; i + 3 < data.Length; i++) if (data[i] == 13 && data[i + 1] == 10 && data[i + 2] == 13 && data[i + 3] == 10) return i;
        return -1;
    }

    private static bool IsValidHost(string value, bool allowPort)
    {
        if (value.Length is < 1 or > 259) return false;
        if (allowPort && value[0] == '[')
        {
            var end = value.IndexOf(']');
            if (end < 2 || !System.Net.IPAddress.TryParse(value[1..end], out var address) ||
                address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetworkV6) return false;
            return end == value.Length - 1 || value[end + 1] == ':' && ValidPort(value[(end + 2)..]);
        }
        var colon = value.IndexOf(':');
        if (colon >= 0)
        {
            if (!allowPort || !ValidPort(value[(colon + 1)..])) return false;
            value = value[..colon];
        }
        if (value.Length is < 1 or > 253) return false;
        foreach (var label in value.Split('.'))
            if (label.Length is < 1 or > 63 || label[0] == '-' || label[^1] == '-' ||
                !label.All(c => char.IsAsciiLetterOrDigit(c) || c == '-')) return false;
        return true;
    }

    private static bool ValidPort(string port) => port.Length is >= 1 and <= 5 &&
        port.All(char.IsAsciiDigit) && ushort.TryParse(port, out var number) && number != 0;
    private static bool IsHostHeader(ReadOnlySpan<byte> prefix) => prefix.Length == 5 &&
        (prefix[0] is (byte)'H' or (byte)'h') && (prefix[1] is (byte)'O' or (byte)'o') &&
        (prefix[2] is (byte)'S' or (byte)'s') && (prefix[3] is (byte)'T' or (byte)'t') && prefix[4] == (byte)':';
    private static bool IsHostByte(byte value) => value is >= (byte)'a' and <= (byte)'z' or >= (byte)'A' and <= (byte)'Z' or >= (byte)'0' and <= (byte)'9' or (byte)'-' or (byte)'_';
}
