using System.Net.Http;

namespace AstatRadon.Desktop.Services;

public static class PublicFeedHttpHandler
{
    public static HttpClientHandler CreateHandler() => new()
    {
        AllowAutoRedirect = false,
        UseCookies = false
    };
}
