using System.Net;
using System.Net.Sockets;

namespace AstatRadon.Server.Security;

/// <summary>
/// Pins RDAP registry connections to globally routable addresses resolved for the requested host.
/// RDAP URLs are loaded from IANA bootstrap data, so validation must happen at connect time too.
/// </summary>
public static class PublicRdapHttpHandler
{
    public static SocketsHttpHandler CreateHandler(
        Func<string, CancellationToken, Task<IPAddress[]>>? resolveHost = null)
    {
        resolveHost ??= static (host, cancellationToken) => Dns.GetHostAddressesAsync(host, cancellationToken);
        return new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false,
            UseProxy = false,
            PooledConnectionLifetime = TimeSpan.FromMinutes(10),
            ConnectCallback = (context, cancellationToken) => ConnectAsync(context.DnsEndPoint, resolveHost, cancellationToken)
        };
    }

    public static bool IsPublicAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        if (address.AddressFamily == AddressFamily.InterNetworkV6 && address.ScopeId != 0) return false;
        if (IPAddress.IsLoopback(address) || address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any) || address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6Multicast) return false;
        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            var bytes = address.GetAddressBytes();
            if ((bytes[0] & 0xE0) != 0x20) return false; // Global-unicast 2000::/3 only.
            if (bytes[0] == 0x3F && bytes[1] == 0xFF && (bytes[2] & 0xF0) == 0x00) return false; // Documentation 3fff::/20.
            if (bytes[0] == 0x20 && bytes[1] == 0x01 && bytes[2] == 0x00 && (bytes[3] & 0xF0) == 0x10) return false; // Deprecated ORCHIDv1 prefix 2001:10::/28.
            return !(bytes[0] == 0x20 && bytes[1] == 0x01 && (bytes[2] <= 0x01 || (bytes[2] == 0x0D && bytes[3] == 0xB8) || (bytes[2] == 0x00 && bytes[3] == 0x02) || (bytes[2] == 0x00 && (bytes[3] & 0xF0) == 0x20)))
                && !(bytes[0] == 0x20 && bytes[1] == 0x02); // Teredo, documentation, benchmarking, ORCHID and 6to4.
        }
        if (address.AddressFamily != AddressFamily.InterNetwork) return false;

        var bytesV4 = address.GetAddressBytes();
        return bytesV4[0] != 0 && bytesV4[0] != 10 && bytesV4[0] != 127 && bytesV4[0] < 224
            && !(bytesV4[0] == 169 && bytesV4[1] == 254)
            && !(bytesV4[0] == 172 && bytesV4[1] is >= 16 and <= 31)
            && !(bytesV4[0] == 192 && bytesV4[1] == 168)
            // IANA reserves 192.0.0.0/24 for protocol assignments; only .9 and .10
            // are marked globally reachable in the Special-Purpose Address Registry.
            && !(bytesV4[0] == 192 && bytesV4[1] == 0 && bytesV4[2] == 0 && bytesV4[3] is not (9 or 10))
            && !(bytesV4[0] == 100 && bytesV4[1] is >= 64 and <= 127)
            && !(bytesV4[0] == 192 && bytesV4[1] == 0 && bytesV4[2] == 2)
            && !(bytesV4[0] == 192 && bytesV4[1] == 88 && bytesV4[2] == 99)
            && !(bytesV4[0] == 198 && bytesV4[1] is 18 or 19)
            && !(bytesV4[0] == 198 && bytesV4[1] == 51 && bytesV4[2] == 100)
            && !(bytesV4[0] == 203 && bytesV4[1] == 0 && bytesV4[2] == 113);
    }

    private static async ValueTask<Stream> ConnectAsync(
        DnsEndPoint endpoint,
        Func<string, CancellationToken, Task<IPAddress[]>> resolveHost,
        CancellationToken cancellationToken)
    {
        if (endpoint.Port != 443)
            throw new HttpRequestException("RDAP connections are restricted to HTTPS port 443.");

        IPAddress[] resolved;
        try
        {
            resolved = IPAddress.TryParse(endpoint.Host, out var literal)
                ? [literal]
                : await resolveHost(endpoint.Host, cancellationToken);
        }
        catch (SocketException error)
        {
            throw new HttpRequestException("The RDAP registry hostname could not be resolved.", error);
        }

        var candidates = resolved.Where(IsPublicAddress).ToArray();
        if (candidates.Length == 0)
            throw new HttpRequestException("The RDAP registry hostname did not resolve to a globally routable address.");

        Exception? lastError = null;
        foreach (var address in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            try
            {
                await socket.ConnectAsync(new IPEndPoint(address, endpoint.Port), cancellationToken);
                return new NetworkStream(socket, ownsSocket: true);
            }
            catch (SocketException error)
            {
                socket.Dispose();
                lastError = error;
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }

        throw new HttpRequestException("The RDAP registry could not be reached at a public address.", lastError);
    }
}
