using System.Buffers.Binary;
using System.Net;

namespace AstatRadon.Core.Tools;

/// <summary>Reassembles contiguous TCP payload prefixes from an offline capture without retaining packet bodies.</summary>
internal sealed class PcapTcpStreamAssembler
{
    private const int MaximumStreams = 256;
    private const int MaximumBytesPerStream = 16 * 1024;
    private const int MaximumBlockedStreams = 256;
    private const int MaximumPendingSegments = 8;
    private readonly Dictionary<Flow, StreamState> _streams = [];
    private readonly HashSet<Flow> _blocked = [];
    private readonly Dictionary<Flow, uint?> _completed = [];
    private bool _saturated;
    public bool Limited { get; private set; }

    public bool TryAnalyze(ReadOnlySpan<byte> frame, uint linkType, out PcapApplicationMetadata? metadata)
    {
        metadata = null;
        if (!TryReadTcp(frame, linkType, out var flow, out var sequence, out var syn, out var fin, out var rst, out var sourcePort, out var destinationPort, out var payload))
            return false;
        if (!IsAnalyzedPort(sourcePort) && !IsAnalyzedPort(destinationPort)) return true;

        if (_completed.TryGetValue(flow, out var completedSyn))
        {
            // A completed prefix must not be interpreted again as a new stream.
            if (!syn || completedSyn == sequence)
                return true;
            _completed.Remove(flow);
        }

        if (syn && (!_streams.TryGetValue(flow, out var existing) || existing.SynSequence != sequence))
        {
            _blocked.Remove(flow);
            _streams.Remove(flow);
        }
        if (_blocked.Contains(flow)) return true;

        if (!_streams.TryGetValue(flow, out var state))
        {
            if (_saturated) return true;
            if (payload.IsEmpty && !syn) return true;
            if (_streams.Count >= MaximumStreams) { Limited = true; return true; }
            state = new StreamState { NextSequence = unchecked(sequence + (syn ? 1u : 0u)), SynSequence = syn ? sequence : null };
            _streams.Add(flow, state);
        }

        var dataSequence = unchecked(sequence + (syn ? 1u : 0u));
        if (!payload.IsEmpty)
        {
            if (!state.AgreesWithPending(dataSequence, payload))
            {
                Block(flow);
                return true;
            }
            var delta = unchecked((int)(dataSequence - state.NextSequence));
            if (delta > 0)
            {
                // Captures can arrive out of order. Buffer only a small bounded
                // window and reject conflicting segments instead of guessing.
                if (delta > MaximumBytesPerStream || payload.Length > MaximumBytesPerStream - delta ||
                    !state.Queue(dataSequence, payload))
                    Block(flow);
                return true;
            }
            // Accept an overlapping retransmission only when its captured bytes agree.
            // Sequence arithmetic is valid within the bounded prefix, including wraparound.
            var overlap = delta < 0 ? -(long)delta : 0L;
            if (overlap > state.Bytes.Count)
            {
                Block(flow);
                return true;
            }
            var overlapCount = (int)Math.Min(overlap, payload.Length);
            var start = state.Bytes.Count - (int)overlap;
            for (var i = 0; i < overlapCount; i++)
            {
                if (state.Bytes[start + i] != payload[i])
                {
                    Block(flow);
                    return true;
                }
            }
            var remaining = payload[overlapCount..];
            if (!remaining.IsEmpty)
            {
                if (state.Bytes.Count + remaining.Length > MaximumBytesPerStream)
                {
                    Block(flow);
                    return true;
                }
                foreach (var value in remaining) state.Bytes.Add(value);
                state.NextSequence = unchecked(state.NextSequence + (uint)remaining.Length);
                metadata = PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(sourcePort, destinationPort, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(state.Bytes));
                while (metadata is null && state.Pending.Count > 0)
                {
                    var index = state.Pending.FindIndex(p => unchecked((int)(p.Sequence - state.NextSequence)) <= 0);
                    if (index < 0) break;
                    var pending = state.Pending[index];
                    state.Pending.RemoveAt(index);
                    var behind = -(long)unchecked((int)(pending.Sequence - state.NextSequence));
                    if (behind > state.Bytes.Count || pending.Bytes.Length > MaximumBytesPerStream)
                    {
                        Block(flow);
                        return true;
                    }
                    var shared = (int)Math.Min(behind, pending.Bytes.Length);
                    var offset = state.Bytes.Count - (int)behind;
                    if (!System.Runtime.InteropServices.CollectionsMarshal.AsSpan(state.Bytes).Slice(offset, shared).SequenceEqual(pending.Bytes.AsSpan(0, shared)) ||
                        state.Bytes.Count + pending.Bytes.Length - shared > MaximumBytesPerStream)
                    {
                        Block(flow);
                        return true;
                    }
                    state.Bytes.AddRange(pending.Bytes.AsSpan(shared).ToArray());
                    state.NextSequence = unchecked(state.NextSequence + (uint)(pending.Bytes.Length - shared));
                    metadata = PcapApplicationHeaderAnalyzer.AnalyzeTcpPayload(sourcePort, destinationPort, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(state.Bytes));
                }
                if (metadata is not null)
                {
                    _streams.Remove(flow);
                    if (_completed.Count >= MaximumStreams) _completed.Remove(_completed.Keys.First());
                    _completed[flow] = state.SynSequence;
                }
            }
        }

        if (fin || rst) _streams.Remove(flow);
        return true;
    }

    private void Block(Flow flow)
    {
        Limited = true;
        _streams.Remove(flow);
        if (_blocked.Count < MaximumBlockedStreams) _blocked.Add(flow);
        else _saturated = true;
    }

    private static bool IsAnalyzedPort(ushort port) => port is 53 or 80 or 443 or 8000 or 8080;

    private static bool TryReadTcp(ReadOnlySpan<byte> frame, uint linkType, out Flow flow, out uint sequence,
        out bool syn, out bool fin, out bool rst, out ushort sourcePort, out ushort destinationPort, out ReadOnlySpan<byte> payload)
    {
        flow = default; sequence = 0; syn = fin = rst = false; sourcePort = destinationPort = 0; payload = default;
        var networkOffset = 0;
        ushort etherType;
        if (linkType == 1)
        {
            if (frame.Length < 14) return false;
            etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(12, 2));
            networkOffset = 14;
            for (var depth = 0; depth < 2 && etherType is 0x8100 or 0x88A8 or 0x9100; depth++)
            {
                if (frame.Length < networkOffset + 4) return false;
                etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(networkOffset + 2, 2));
                networkOffset += 4;
            }
        }
        else if (linkType == 113)
        {
            if (frame.Length < 16) return false;
            etherType = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(14, 2));
            networkOffset = 16;
        }
        else if (linkType is 101 or 12)
        {
            if (frame.IsEmpty) return false;
            etherType = (frame[0] >> 4) switch { 4 => (ushort)0x0800, 6 => (ushort)0x86DD, _ => (ushort)0 };
        }
        else return false;

        IPAddress source;
        IPAddress destination;
        byte protocol;
        int transportOffset;
        if (etherType == 0x0800)
        {
            if (frame.Length < networkOffset + 20 || frame[networkOffset] >> 4 != 4) return false;
            var headerLength = (frame[networkOffset] & 15) * 4;
            var totalLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(networkOffset + 2, 2));
            if (headerLength < 20 || totalLength < headerLength || frame.Length < networkOffset + headerLength) return false;
            frame = frame[..Math.Min(frame.Length, networkOffset + totalLength)];
            if ((BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(networkOffset + 6, 2)) & 0x3FFF) != 0) return false;
            source = new IPAddress(frame.Slice(networkOffset + 12, 4));
            destination = new IPAddress(frame.Slice(networkOffset + 16, 4));
            protocol = frame[networkOffset + 9];
            transportOffset = networkOffset + headerLength;
        }
        else if (etherType == 0x86DD)
        {
            if (frame.Length < networkOffset + 40 || frame[networkOffset] >> 4 != 6) return false;
            var payloadLength = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(networkOffset + 4, 2));
            if (payloadLength == 0) return false;
            frame = frame[..Math.Min(frame.Length, networkOffset + 40 + payloadLength)];
            source = new IPAddress(frame.Slice(networkOffset + 8, 16));
            destination = new IPAddress(frame.Slice(networkOffset + 24, 16));
            protocol = frame[networkOffset + 6];
            transportOffset = networkOffset + 40;
            if (!PcapMetadataAnalyzer.TrySkipIpv6Extensions(frame, ref transportOffset, ref protocol, requireComplete: true)) return false;
        }
        else return false;

        if (protocol != 6 || frame.Length < transportOffset + 20) return false;
        sourcePort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(transportOffset, 2));
        destinationPort = BinaryPrimitives.ReadUInt16BigEndian(frame.Slice(transportOffset + 2, 2));
        sequence = BinaryPrimitives.ReadUInt32BigEndian(frame.Slice(transportOffset + 4, 4));
        var tcpHeaderLength = (frame[transportOffset + 12] >> 4) * 4;
        if (tcpHeaderLength < 20 || frame.Length < transportOffset + tcpHeaderLength) return false;
        var flags = frame[transportOffset + 13];
        syn = (flags & 0x02) != 0;
        fin = (flags & 0x01) != 0;
        rst = (flags & 0x04) != 0;
        flow = new(source.ToString(), sourcePort, destination.ToString(), destinationPort);
        payload = frame[(transportOffset + tcpHeaderLength)..];
        return true;
    }

    private readonly record struct Flow(string Source, ushort SourcePort, string Destination, ushort DestinationPort);
    private sealed class StreamState
    {
        public uint NextSequence { get; set; }
        public uint? SynSequence { get; init; }
        public List<byte> Bytes { get; } = new(MaximumBytesPerStream);
        public List<(uint Sequence, byte[] Bytes)> Pending { get; } = [];

        public bool Queue(uint sequence, ReadOnlySpan<byte> payload)
        {
            foreach (var segment in Pending)
                if (sequence == segment.Sequence && payload.SequenceEqual(segment.Bytes)) return true;
            if (Pending.Count >= MaximumPendingSegments) return false;
            Pending.Add((sequence, payload.ToArray()));
            return true;
        }

        public bool AgreesWithPending(uint sequence, ReadOnlySpan<byte> payload)
        {
            foreach (var segment in Pending)
            {
                var delta = (long)unchecked((int)(sequence - segment.Sequence));
                var start = Math.Max(0L, delta);
                var end = Math.Min(segment.Bytes.Length, delta + payload.Length);
                if (end > start && !segment.Bytes.AsSpan((int)start, (int)(end - start))
                    .SequenceEqual(payload.Slice((int)(start - delta), (int)(end - start)))) return false;
            }
            return true;
        }
    }
}
