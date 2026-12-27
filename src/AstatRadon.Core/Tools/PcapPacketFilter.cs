using System.Net;
using System.Text.RegularExpressions;

namespace AstatRadon.Core.Tools;

/// <summary>Restricts local PCAP summaries to one recognized network transport protocol.</summary>
public sealed record PcapPacketFilter(string? Protocol = null, string? Address = null, ushort? Port = null)
{
    public void Validate()
    {
        if (Protocol is null && Address is null && Port is null) throw new ArgumentException("Укажите хотя бы один параметр фильтра.");
        if (Protocol is not null && Protocol is not ("TCP" or "UDP" or "ICMPv4" or "ICMPv6") &&
            !(Regex.IsMatch(Protocol, @"^IP protocol (?:0|[1-9][0-9]{0,2})$", RegexOptions.CultureInvariant) &&
              byte.TryParse(Protocol.AsSpan("IP protocol ".Length), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out _)))
            throw new ArgumentException("Фильтр протокола должен быть TCP, UDP, ICMPv4, ICMPv6 или IP protocol 0–255.", nameof(Protocol));
        if (Address is not null && !IPAddress.TryParse(Address, out _))
            throw new ArgumentException("Введите корректный IPv4 или IPv6 адрес.", nameof(Address));
    }

    public bool Matches(string protocol, IReadOnlyList<string> endpoints) =>
        (Protocol is null || string.Equals(Protocol, protocol, StringComparison.Ordinal)) &&
        (Address is null && Port is null || endpoints.Any(EndpointMatches));

    private bool EndpointMatches(string endpoint)
    {
        var annotation = endpoint.IndexOf(" (", StringComparison.Ordinal);
        if (annotation >= 0) endpoint = endpoint[..annotation];
        ushort? endpointPort = null;
        var endpointAddress = endpoint;
        if (endpoint.StartsWith('['))
        {
            var end = endpoint.IndexOf(']');
            if (end < 0) return false;
            endpointAddress = endpoint[1..end];
            if (end + 1 < endpoint.Length)
            {
                if (endpoint[end + 1] != ':' || !ushort.TryParse(endpoint.AsSpan(end + 2), out var port)) return false;
                endpointPort = port;
            }
        }
        else
        {
            // Bare IPv6 addresses have no port. IPv6 endpoints use brackets.
            var separator = endpoint.LastIndexOf(':');
            if (separator > 0 && endpoint.IndexOf(':') == separator &&
                ushort.TryParse(endpoint.AsSpan(separator + 1), out var port))
            {
                endpointAddress = endpoint[..separator];
                endpointPort = port;
            }
        }
        return (Address is null || IPAddress.TryParse(Address, out var address) && IPAddress.TryParse(endpointAddress, out var candidate) && address.Equals(candidate)) &&
               (Port is null || Port == endpointPort);
    }
}
