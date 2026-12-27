using System.Net;
using System.Net.Sockets;

namespace AstatRadon.Core.Tools;

public static class NetworkPrefix
{
    public static string Calculate(IPAddress address, int prefixLength)
    {
        var bytes = address.GetAddressBytes();
        var bits = address.AddressFamily switch
        {
            AddressFamily.InterNetwork => 32,
            AddressFamily.InterNetworkV6 => 128,
            _ => throw new ArgumentException("Expected an IP address.", nameof(address))
        };
        if (prefixLength < 0 || prefixLength > bits) throw new ArgumentOutOfRangeException(nameof(prefixLength));
        for (var index = 0; index < bytes.Length; index++)
        {
            var remaining = Math.Clamp(prefixLength - index * 8, 0, 8);
            bytes[index] &= (byte)(0xff << (8 - remaining));
        }
        // Scope IDs identify interfaces, and are not part of the network prefix.
        return new IPAddress(bytes) + "/" + prefixLength;
    }
}
