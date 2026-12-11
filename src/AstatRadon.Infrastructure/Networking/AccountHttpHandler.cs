using System.Net.Http;

namespace AstatRadon.Infrastructure.Networking;

/// <summary>HTTP transport policy for requests that may contain account credentials or tokens.</summary>
public static class AccountHttpHandler
{
    public static HttpClientHandler CreateHandler() => new()
    {
        AllowAutoRedirect = false,
        UseCookies = false
    };
}
