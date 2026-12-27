using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace AstatRadon.Server;

public static class PublicReverseDns
{
    public static string GetQueryName(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        var bytes = address.GetAddressBytes();
        return address.AddressFamily switch
        {
            AddressFamily.InterNetwork => string.Join('.', bytes.Reverse()) + ".in-addr.arpa",
            AddressFamily.InterNetworkV6 => string.Join('.', bytes.Reverse()
                .SelectMany(value => new[] { value & 0x0f, value >> 4 })
                .Select(value => value.ToString("x", CultureInfo.InvariantCulture))) + ".ip6.arpa",
            _ => throw new ArgumentException("Reverse DNS supports IPv4 and IPv6 addresses only.", nameof(address))
        };
    }
}
