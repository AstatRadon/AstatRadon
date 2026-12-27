using System.Net;
using System.Net.Sockets;

namespace AstatRadon.Core.Tools;

public static class NetworkAddressClassification
{
    public sealed record Result(string Address, string Family, bool Loopback, bool PrivateOrUniqueLocal, bool LinkLocal, bool Multicast);

    public static Result Classify(IPAddress address)
    {
        var normalized = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
        var bytes = normalized.GetAddressBytes();
        var ipv4 = normalized.AddressFamily == AddressFamily.InterNetwork;
        var privateAddress = ipv4
            ? bytes[0] == 10 || bytes[0] == 172 && bytes[1] is >= 16 and <= 31 || bytes[0] == 192 && bytes[1] == 168
            : normalized.IsIPv6UniqueLocal;
        var linkLocal = ipv4 ? bytes[0] == 169 && bytes[1] == 254 : normalized.IsIPv6LinkLocal;
        var multicast = ipv4 ? bytes[0] is >= 224 and <= 239 : normalized.IsIPv6Multicast;
        return new(address.ToString(), address.AddressFamily.ToString(), IPAddress.IsLoopback(normalized), privateAddress, linkLocal, multicast);
    }
}
