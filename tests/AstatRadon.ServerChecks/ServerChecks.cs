using System.Net;
using AstatRadon.Core.Models;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Server.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

internal static class ServerChecks
{
    private static async Task Main()
    {
        var vectorSecret = System.Text.Encoding.ASCII.GetBytes("12345678901234567890");
        if (TotpService.ToBase32(vectorSecret) != "GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ" ||
            TotpService.CodeFor(vectorSecret, 1) != "287082" ||
            TotpService.FindMatchingStep(vectorSecret, "287082", DateTimeOffset.FromUnixTimeSeconds(59)) != 1 ||
            TotpService.FindMatchingStep(vectorSecret, "00000x", DateTimeOffset.FromUnixTimeSeconds(59)) is not null)
            throw new InvalidOperationException("RFC 6238 TOTP verification failed");
        Console.WriteLine("PASS RFC 6238 TOTP vector and malformed-code rejection");
        if (RolePermissions.Has("Member", PlatformPermission.ManageRoles) ||
            RolePermissions.Has("Analyst", PlatformPermission.ManageAccounts) ||
            !RolePermissions.Has("Moderator", PlatformPermission.ModerateCommunity) ||
            RolePermissions.Has("Moderator", PlatformPermission.ManageRoles) ||
            !RolePermissions.Has("Admin", PlatformPermission.ManageRoles) ||
            RolePermissions.Has("Admin", PlatformPermission.ManagePlatform) ||
            RolePermissions.Has("Owner", PlatformPermission.ManagePlatform) ||
            !RolePermissions.Has("Owner", PlatformPermission.ManagePlatform, isConfiguredOwner: true))
            throw new InvalidOperationException("Built-in role permission policy is inconsistent.");
        Console.WriteLine("PASS built-in role permissions are explicit and Owner identity is verified");
        try
        {
            _ = TotpService.Protect(vectorSecret, null);
            throw new InvalidOperationException("TOTP secret protection succeeded without a configured key");
        }
        catch (InvalidOperationException error) when (error.Message.Contains("not configured", StringComparison.Ordinal)) { }
        Console.WriteLine("PASS TOTP secret protection fails closed without server key");
        var encryptionKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        var encryptedSecret = TotpService.Protect(vectorSecret, encryptionKey);
        var decryptedSecret = TotpService.Unprotect(encryptedSecret, encryptionKey);
        if (!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(vectorSecret, decryptedSecret))
            throw new InvalidOperationException("TOTP secret encryption round-trip failed");
        encryptedSecret[12] ^= 0xff;
        try
        {
            _ = TotpService.Unprotect(encryptedSecret, encryptionKey);
            throw new InvalidOperationException("Tampered TOTP ciphertext was accepted");
        }
        catch (System.Security.Cryptography.CryptographicException) { }
        Console.WriteLine("PASS AES-GCM TOTP secret protection");

        using var challengeHttp = new HttpClient(new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("{\"code\":\"totp_required\",\"message\":\"Введите код второго фактора.\"}", System.Text.Encoding.UTF8, "application/json")
            }));
        var challengeClient = new AccountClient(challengeHttp);
        challengeClient.Configure("https://localhost/");
        try
        {
            await challengeClient.LoginAsync(new LoginRequest("mfa@example.test", "password"));
            throw new InvalidOperationException("MFA challenge response was treated as a successful login");
        }
        catch (AccountApiException error) when (error.StatusCode == HttpStatusCode.Unauthorized && error.Message == "Введите код второго фактора.") { }
        if (challengeClient.Session is not null) throw new InvalidOperationException("MFA challenge unexpectedly created a client session");
        Console.WriteLine("PASS API client exposes MFA login challenge and stays signed out");

        await using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(
            builder => builder.UseContentRoot(Path.GetFullPath("../../../../../src/AstatRadon.Server", AppContext.BaseDirectory)).UseSetting("ConnectionStrings:Accounts", ""));
        using var http = host.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using var health = await http.GetAsync("/health");
        if (health.StatusCode != HttpStatusCode.ServiceUnavailable)
            throw new InvalidOperationException($"Health returned {health.StatusCode}");
        Console.WriteLine("PASS health returns 503 without database");

        var client = new AccountClient(http);
        client.Configure(http.BaseAddress!.AbsoluteUri);
        var registration = new RegisterRequest("check_user", "check@example.test", "Example-Only-92!", true);
        await Expect(HttpStatusCode.BadRequest, () => client.RegisterAsync(registration with { AcceptedTerms = false }));
        await Expect(HttpStatusCode.ServiceUnavailable, () => client.RegisterAsync(registration));
        await Expect(HttpStatusCode.ServiceUnavailable, () => client.LoginAsync(new LoginRequest(registration.Email, registration.Password)));
        await Expect(HttpStatusCode.ServiceUnavailable, () => client.RequestResetAsync(registration.Email));
        if (client.Session is not null) throw new InvalidOperationException("Unexpected session");
        Console.WriteLine("PASS rejected login leaves client signed out");
    }

    private static async Task Expect(HttpStatusCode expected, Func<Task> action)
    {
        try { await action(); }
        catch (AccountApiException error) when (error.StatusCode == expected)
        {
            Console.WriteLine($"PASS client receives {(int)expected}");
            return;
        }
        throw new InvalidOperationException($"Expected {expected}");
    }

    private sealed class StaticResponseHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(response);
    }
}

