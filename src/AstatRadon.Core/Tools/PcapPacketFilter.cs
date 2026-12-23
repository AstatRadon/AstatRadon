using System.Text.RegularExpressions;

namespace AstatRadon.Core.Tools;

/// <summary>Restricts local PCAP summaries to one recognized network transport protocol.</summary>
public sealed record PcapPacketFilter(string Protocol)
{
    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(Protocol);
        if (Protocol is "TCP" or "UDP" or "ICMPv4" or "ICMPv6") return;
        if (Regex.IsMatch(Protocol, @"^IP protocol (?:0|[1-9][0-9]{0,2})$", RegexOptions.CultureInvariant) &&
            byte.TryParse(Protocol.AsSpan("IP protocol ".Length), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out _)) return;
        throw new ArgumentException("Фильтр протокола должен быть TCP, UDP, ICMPv4, ICMPv6 или IP protocol 0–255.", nameof(Protocol));
    }

    public bool Matches(string protocol) => string.Equals(Protocol, protocol, StringComparison.Ordinal);
}
