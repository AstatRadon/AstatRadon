using System.Net;

namespace AstatRadon.Server.Security;

internal static class TrustedDeviceIp
{
    internal static bool SameIp(string? left, string? right)
    {
        if (!IPAddress.TryParse(left, out var a) || !IPAddress.TryParse(right, out var b))
            return false;

        if (a.IsIPv4MappedToIPv6) a = a.MapToIPv4();
        if (b.IsIPv4MappedToIPv6) b = b.MapToIPv4();
        return a.Equals(b);
    }
}
