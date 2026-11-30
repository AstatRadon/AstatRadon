using AstatRadon.Application.Tools;
using AstatRadon.Application.Authentication;
using AstatRadon.Core.Models;
using AstatRadon.Core.Tools;
using AstatRadon.Infrastructure.Persistence;

static void Check(bool passed, string test)
{
    if (!passed)
        throw new InvalidOperationException(test);
    Console.WriteLine($"PASS {test}");
}

Check(ToolEngine.Execute("sha256", "abc").Contains(
    "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
    StringComparison.OrdinalIgnoreCase), "SHA-256");

var model = new ToolViewModel
{
    Input = "AstatRadon",
    SelectedOperation = ToolEngine.Operations.Single(operation => operation.Id == "base64.encode"),
};
await model.RunCommand.ExecuteAsync(null);
Check(model.Output == "QXN0YXRSYWRvbg==", "MVVM Base64 command");

var passwords = PasswordGenerator.Generate(new PasswordOptions(24, 3));
Check(passwords.Length == 3 && passwords.All(password => password.Length == 24),
    "Password generation");

var savedSession = new SessionResponse("access", "refresh", DateTimeOffset.UtcNow.AddHours(1));
var account = new SmokeAccount(savedSession);
var vault = new SmokeSessionVault(savedSession);
var gateway = new GatewayViewModel(account, vault);
Check(!gateway.RememberMe, "Remembered sign-in is opt-in by default");
await gateway.RestoreRememberedSessionAsync();
Check(account.Session is null && vault.StoredSession is null && vault.LoadCalls == 0,
    "Startup requires fresh sign-in and clears a legacy saved session");
Check(account.ProfileCalls == 0, "Startup does not validate a stored refresh token");

var launcherSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Startup.cs"));
var launcherGatewaySource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Gateway.cs"));
var handoffSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Infrastructure", "Networking", "LoginHandoff.cs"));
var shellSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "ViewModels", "ShellViewModel.cs"));
Check(launcherSource.Contains("ClearLegacySession();", StringComparison.Ordinal) &&
      !launcherSource.Contains("TryRestoreGatewaySessionAsync", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("SaveGatewaySessionAsync", StringComparison.Ordinal) &&
      !launcherGatewaySource.Contains("TryRestoreGatewaySessionAsync", StringComparison.Ordinal),
    "Windows launcher clears legacy auth and never saves or restores a session");
Check(launcherGatewaySource.Contains("LoginHandoff.WriteAsync", StringComparison.Ordinal) &&
      shellSource.Contains("LoginHandoff.TakeAsync", StringComparison.Ordinal) &&
      handoffSource.Contains("ProtectedData.Protect", StringComparison.Ordinal) &&
      handoffSource.Contains("ProtectedData.Unprotect", StringComparison.Ordinal) &&
      handoffSource.Contains("MaximumAge", StringComparison.Ordinal) &&
      handoffSource.Contains("File.Move(PathName, ClaimPath, overwrite: false)", StringComparison.Ordinal) &&
      handoffSource.IndexOf("File.Delete(ClaimPath)", StringComparison.Ordinal) < handoffSource.IndexOf("ProtectedData.Unprotect", StringComparison.Ordinal),
    "Gateway transfers one short-lived DPAPI session that Desktop consumes once");

var directory = Directory.CreateTempSubdirectory("astatradon-smoke-");
try
{
    var path = Path.Combine(directory.FullName, "test.sqlite");
    var store = new LocalStore(path);
    await store.InitializeAsync();
    await store.SetSettingAsync("smoke", "saved");
    await store.SaveNoteAsync(new Note("smoke", "Test title", "Test note", false, false, DateTimeOffset.UtcNow));
    var reopened = new LocalStore(path);
    Check(await reopened.GetSettingAsync("smoke") == "saved", "SQLite setting persistence");
    Check((await reopened.SearchNotesAsync()).Single().Content == "Test note", "SQLite note persistence");
}
finally
{
    Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
    directory.Delete(recursive: true);
}

sealed class SmokeAccount(SessionResponse? initialSession) : IAccountGateway
{
    public SessionResponse? Session { get; private set; } = initialSession;
    public int ProfileCalls { get; private set; }
    public void Restore(SessionResponse? session) => Session = session;
    public Task RegisterAsync(RegisterRequest request, CancellationToken ct = default) => Task.CompletedTask;
    public Task LoginAsync(LoginRequest request, CancellationToken ct = default) => Task.CompletedTask;
    public Task LogoutAsync(CancellationToken ct = default) => Task.CompletedTask;
    public Task RequestResetAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task ResendAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task<ProfileResponse> ProfileAsync(CancellationToken ct = default)
    {
        ProfileCalls++;
        throw new InvalidOperationException("Profile should not be requested during startup.");
    }
}

sealed class SmokeSessionVault(SessionResponse? storedSession) : ISessionVault
{
    public SessionResponse? StoredSession { get; private set; } = storedSession;
    public int LoadCalls { get; private set; }
    public Task<SessionResponse?> LoadAsync()
    {
        LoadCalls++;
        return Task.FromResult(StoredSession);
    }
    public Task SaveAsync(SessionResponse? session)
    {
        StoredSession = session;
        return Task.CompletedTask;
    }
}
