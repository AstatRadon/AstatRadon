using System.Net;
using System.Net.Sockets;

namespace AstatRadon.Infrastructure.Networking;

/// <summary>
/// Resolves a host once and connects to one of those exact addresses, avoiding a second DNS lookup at connect time.
/// </summary>
public static class PinnedHostConnection
{
    public static async Task<TcpClient> ConnectAsync(
        string host,
        int port,
        Func<string, CancellationToken, Task<IPAddress[]>> resolveHost,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(host);
        ArgumentNullException.ThrowIfNull(resolveHost);
        if (port is < IPEndPoint.MinPort or > IPEndPoint.MaxPort)
            throw new ArgumentOutOfRangeException(nameof(port));

        var addresses = await resolveHost(host, cancellationToken);
        if (addresses.Length == 0)
            throw new HttpRequestException("The target hostname did not resolve to an IP address.");

        Exception? lastError = null;
        foreach (var address in addresses.Distinct())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var client = new TcpClient(address.AddressFamily) { NoDelay = true };
            try
            {
                await client.ConnectAsync(address, port, cancellationToken);
                return client;
            }
            catch (SocketException error)
            {
                client.Dispose();
                lastError = error;
            }
            catch
            {
                client.Dispose();
                throw;
            }
        }

        throw new HttpRequestException("The target hostname could not be reached at any resolved address.", lastError);
    }
}
