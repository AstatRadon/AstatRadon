using System.Net;
using System.Text.Json;
using AstatRadon.Server;
using AstatRadon.Core.Models;
using AstatRadon.Infrastructure.Networking;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

internal static class ServerChecks
{
    private static async Task Main()
    {
        CheckKevCatalog();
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
}

