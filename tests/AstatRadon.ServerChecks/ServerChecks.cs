using System.Net;
using AstatRadon.Core.Models;
using AstatRadon.Infrastructure.Networking;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

internal static class ServerChecks
{
    private static async Task Main()
    {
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
}

