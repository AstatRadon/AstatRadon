using System.Net;
using System.Text.Json;
using AstatRadon.Server;
using AstatRadon.Core.Models;
using AstatRadon.Infrastructure.Networking;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using AstatRadon.Server.Security;
using Microsoft.Extensions.Logging;

internal static class ServerChecks
{
    private static async Task Main()
    {
        var startupLookupAttempts = 0;
        var expectedOwnerId = Guid.NewGuid();
        using (var startupLoggerFactory = LoggerFactory.Create(_ => { }))
        {
            var resolvedOwnerId = await StartupDatabase.ResolveOwnerAccountIdAsync(_ =>
            {
                if (Interlocked.Increment(ref startupLookupAttempts) == 1)
                    throw new Npgsql.PostgresException("simulated database recovery", "ERROR", "ERROR", "57P03");
                return Task.FromResult<Guid?>(expectedOwnerId);
            }, startupLoggerFactory.CreateLogger("StartupDatabaseChecks"), CancellationToken.None, TimeSpan.FromMilliseconds(1));
            if (resolvedOwnerId != expectedOwnerId || startupLookupAttempts != 2)
                throw new InvalidOperationException("Transient PostgreSQL startup recovery was not retried safely");

            var permanentErrorAttempts = 0;
            try
            {
                await StartupDatabase.ResolveOwnerAccountIdAsync(_ =>
                {
                    permanentErrorAttempts++;
                    throw new Npgsql.PostgresException("simulated invalid database credentials", "FATAL", "FATAL", "28P01");
                }, startupLoggerFactory.CreateLogger("StartupDatabaseChecks"), CancellationToken.None, TimeSpan.FromMilliseconds(1));
                throw new InvalidOperationException("Permanent PostgreSQL authentication error was swallowed");
            }
            catch (Npgsql.PostgresException error) when (error.SqlState == "28P01" && permanentErrorAttempts == 1) { }
        }
        Console.WriteLine("PASS PostgreSQL startup retries transient recovery and surfaces permanent authentication errors");

        CheckKevCatalog();
        var vectorSecret = System.Text.Encoding.ASCII.GetBytes("12345678901234567890");
        if (TotpService.ToBase32(vectorSecret) != "GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ" ||
            TotpService.CodeFor(vectorSecret, 1) != "287082" ||
            TotpService.FindMatchingStep(vectorSecret, "287082", DateTimeOffset.FromUnixTimeSeconds(59)) != 1 ||
            TotpService.FindMatchingStep(vectorSecret, "00000x", DateTimeOffset.FromUnixTimeSeconds(59)) is not null)
            throw new InvalidOperationException("RFC 6238 TOTP verification failed");
        Console.WriteLine("PASS RFC 6238 TOTP vector and malformed-code rejection");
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
        await using (var throttleHost = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Accounts", "");
            builder.UseSetting("RateLimit:RequestsPerMinute", "1");
        }))
        {
            using var throttleHttp = throttleHost.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
            for (var index = 0; index < 3; index++)
            {
                using var asset = await throttleHttp.GetAsync("/workspace/workspace.js");
                if (asset.StatusCode != HttpStatusCode.OK)
                    throw new InvalidOperationException($"Static Workspace asset request {index + 1} returned {asset.StatusCode}");
            }
            Console.WriteLine("PASS static website assets do not consume the API request limit");
            using var limitedHostHealth = await throttleHttp.GetAsync("/health");
            if (limitedHostHealth.StatusCode != HttpStatusCode.ServiceUnavailable)
                throw new InvalidOperationException($"Health returned {limitedHostHealth.StatusCode}");
            using var limitedHealth = await throttleHttp.GetAsync("/health");
            if (limitedHealth.StatusCode != HttpStatusCode.TooManyRequests || !limitedHealth.Headers.Contains("Retry-After"))
                throw new InvalidOperationException($"Rate-limited health returned {limitedHealth.StatusCode} without retry guidance");
            Console.WriteLine("PASS dynamic API request limit returns 429 with Retry-After");
        }

        await using (var authenticationThrottleHost = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Accounts", "");
            builder.UseSetting("RateLimit:RequestsPerMinute", "10");
            builder.UseSetting("AuthenticationRateLimit:RequestsPerMinute", "2");
        }))
        {
            using var authenticationHttp = authenticationThrottleHost.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
            for (var index = 0; index < 2; index++)
            {
                using var content = new StringContent("{\"email\":\"invalid@example.test\",\"password\":\"invalid\"}", System.Text.Encoding.UTF8, "application/json");
                using var response = await authenticationHttp.PostAsync("/auth/login", content);
                if (response.StatusCode != HttpStatusCode.ServiceUnavailable)
                    throw new InvalidOperationException($"Authentication request {index + 1} returned {response.StatusCode} before exhausting its own limit");
            }
            using var blockedContent = new StringContent("{\"email\":\"invalid@example.test\",\"password\":\"invalid\"}", System.Text.Encoding.UTF8, "application/json");
            using var blockedResponse = await authenticationHttp.PostAsync("/auth/login", blockedContent);
            if (blockedResponse.StatusCode != HttpStatusCode.TooManyRequests || !blockedResponse.Headers.Contains("Retry-After"))
                throw new InvalidOperationException("Authentication endpoint limit did not return 429 with Retry-After");
            Console.WriteLine("PASS authentication endpoints enforce their dedicated per-IP request limit");
        }

        await using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(
            builder => builder.UseSetting("ConnectionStrings:Accounts", ""));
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
        if (client.Session is not null) throw new InvalidOperationException("Unexpected session");
        Console.WriteLine("PASS rejected login leaves client signed out");
    }


    private static void CheckKevCatalog()
    {
        using var fixture = JsonDocument.Parse("""
            {"vulnerabilities":[
              {"cveID":"CVE-2025-0001","vendorProject":"Acme","product":"Widget","vulnerabilityName":"Older issue","dateAdded":"2025-01-02","shortDescription":"Old entry"},
              {"cveID":"CVE-2025-0002","vendorProject":"Other","product":"Acme Suite","vulnerabilityName":"Newer issue","dateAdded":"2025-02-03","shortDescription":"New entry"}
            ]}
            """);
        var catalog = KnownExploitedVulnerabilities.NormalizeCatalog(fixture.RootElement);
        var filtered = KnownExploitedVulnerabilities.Filter(catalog, "acme", DateTimeOffset.UtcNow);
        var results = filtered.GetProperty("results");
        if (results.GetArrayLength() != 2 || results[0].GetProperty("id").GetString() != "CVE-2025-0002" ||
            results[1].GetProperty("source").GetString() != "CISA KEV")
            throw new InvalidOperationException("CISA KEV catalog filtering or newest-first ordering failed.");

        var narrowed = KnownExploitedVulnerabilities.Filter(catalog, "older", DateTimeOffset.UtcNow)
            .GetProperty("results");
        if (narrowed.GetArrayLength() != 1 || narrowed[0].GetProperty("id").GetString() != "CVE-2025-0001")
            throw new InvalidOperationException("CISA KEV catalog query filtering failed.");
        Console.WriteLine("PASS CISA KEV normalized catalog query filtering and ordering");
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

