namespace AstatRadon.Server.Security;

public static class PublicIntelHttpHandler
{
    public static HttpClientHandler CreateHandler() => new()
    {
        AllowAutoRedirect = false,
        UseCookies = false
    };
}
