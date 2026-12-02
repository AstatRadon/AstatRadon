using AstatRadon.Application.Authentication;
using AstatRadon.Application.Tools;
using AstatRadon.Core.Models;
using AstatRadon.Core.Tools;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;
using System.Text.RegularExpressions;
using System.Text.Json;

static void Check(bool passed, string test)
{
    if (!passed)
        throw new InvalidOperationException(test);
    Console.WriteLine($"PASS {test}");
}

var desktopSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "MainWindow.cs"));
Check(desktopSource.Contains("PlaceholderText = \"Электронная почта\"", StringComparison.Ordinal) &&
      !desktopSource.Contains("PlaceholderText = \"Email\"", StringComparison.Ordinal),
    "Native Desktop sign-in, registration, and recovery email field is Russian");
Check(desktopSource.Contains("Prompt(\"Официальный email поддержки\"", StringComparison.Ordinal) &&
      desktopSource.Contains("Prompt(\"Официальный URL GitHub\"", StringComparison.Ordinal) &&
      desktopSource.Contains("Prompt(\"URL официального сайта\"", StringComparison.Ordinal) &&
      desktopSource.Contains("Prompt(\"Название платформы\"", StringComparison.Ordinal) &&
      !desktopSource.Contains("Prompt(\"Support email\"", StringComparison.Ordinal),
    "Owner platform-contact prompts are Russian");

Check(desktopSource.Contains("private static string SupportStatusLabel(", StringComparison.Ordinal) &&
      desktopSource.Contains("\"Waiting for User\" => \"Ожидает ответа пользователя\"", StringComparison.Ordinal) &&
      desktopSource.Contains("private static string SupportPriorityLabel(", StringComparison.Ordinal) &&
      desktopSource.Contains("private static string SupportCategoryLabel(", StringComparison.Ordinal) &&
      desktopSource.Contains("SupportCategoryLabel(ticket.Category)", StringComparison.Ordinal) &&
      desktopSource.Contains("Content = SupportStatusLabel(state), Tag = state", StringComparison.Ordinal) &&
      desktopSource.Contains("Content=SupportPriorityLabel(priority),Tag=priority", StringComparison.Ordinal) &&
      desktopSource.Contains("var selectedStatus=(states.SelectedItem as ComboBoxItem)?.Tag as string??ticket.Status", StringComparison.Ordinal) &&
      desktopSource.Contains("var selectedPriority=(priorities.SelectedItem as ComboBoxItem)?.Tag as string??ticket.Priority", StringComparison.Ordinal),
    "Support workflow displays Russian status and priority labels while preserving backend values");

Check(desktopSource.Contains("CornerRadius = new CornerRadius(8)", StringComparison.Ordinal) &&
      desktopSource.Contains("MinHeight = 36", StringComparison.Ordinal) &&
      desktopSource.Contains("button.PointerEntered", StringComparison.Ordinal) &&
      desktopSource.Contains("button.PointerExited", StringComparison.Ordinal),
    "Shared Desktop cards and buttons use rounded surfaces, accessible hit height, and hover feedback");

Check(desktopSource.Contains("РАБОЧАЯ СРЕДА", StringComparison.Ordinal) &&
      desktopSource.Contains("СООБЩЕСТВО", StringComparison.Ordinal) &&
      desktopSource.Contains("РАЗВИТИЕ", StringComparison.Ordinal) &&
      desktopSource.Contains("АДМИНИСТРИРОВАНИЕ", StringComparison.Ordinal) &&
      desktopSource.Contains("Поиск по разделам", StringComparison.Ordinal) &&
      desktopSource.Contains("ui:navigation-collapsed", StringComparison.Ordinal) &&
      desktopSource.Contains("SetNavigationCollapsed", StringComparison.Ordinal) &&
      desktopSource.Contains("AutomationProperties.SetName(button, NavigationLabel(item))", StringComparison.Ordinal),
    "Desktop navigation is grouped, searchable, keyboard-accessible, and remembers collapsed state");

Check(desktopSource.Contains("ApplyResponsiveShellLayout", StringComparison.Ordinal) &&
      desktopSource.Contains("width < 1220", StringComparison.Ordinal) &&
      desktopSource.Contains("width < 960", StringComparison.Ordinal) &&
      desktopSource.Contains("width < 800", StringComparison.Ordinal) &&
      desktopSource.Contains("VirtualKey.K", StringComparison.Ordinal) &&
      desktopSource.Contains("Modifiers = Windows.System.VirtualKeyModifiers.Control", StringComparison.Ordinal),
    "Desktop shell adapts its panels and navigation to window width and exposes Ctrl+K search");

Check(desktopSource.Contains("ArsenalToolLabels", StringComparison.Ordinal) &&
      desktopSource.Contains("Расследования", StringComparison.Ordinal) &&
      desktopSource.Contains("Требуется API-ключ", StringComparison.Ordinal) &&
      desktopSource.Contains("Источники с API-ключом", StringComparison.Ordinal) &&
      !desktopSource.Contains("API Required / Coming Soon", StringComparison.Ordinal) &&
      !desktopSource.Contains("BuildComingSoon(", StringComparison.Ordinal),
    "Desktop Arsenal localizes visible categories, tools, and availability while keeping unavailable-source messaging truthful");

var arsenalCatalogStart = desktopSource.IndexOf("var catalog = new Dictionary", StringComparison.Ordinal);
var arsenalCatalogEnd = desktopSource.IndexOf("var toolDescriptions =", arsenalCatalogStart, StringComparison.Ordinal);
var arsenalLabelsStart = desktopSource.IndexOf("ArsenalToolLabels =", StringComparison.Ordinal);
var arsenalLabelsEnd = desktopSource.IndexOf("private readonly ShellViewModel", arsenalLabelsStart, StringComparison.Ordinal);
var arsenalCatalog = desktopSource[arsenalCatalogStart..arsenalCatalogEnd];
var arsenalLabelMap = desktopSource[arsenalLabelsStart..arsenalLabelsEnd];
var catalogLabels = Regex.Matches(arsenalCatalog, "\\(\"([^\"]+)\",\\s*\"[^\"]+\"")
    .Cast<Match>().Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).ToArray();
var translatedLabels = Regex.Matches(arsenalLabelMap, "\\[\"([^\"]+)\"\\]\\s*=")
    .Cast<Match>().Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
Check(catalogLabels.Length >= 50 && catalogLabels.All(translatedLabels.Contains),
    "Every current Desktop Arsenal tool has a Russian display label");

Check(desktopSource.Contains("var catalogHost = new Grid { ColumnSpacing = 12, RowSpacing = 12 }", StringComparison.Ordinal) &&
      desktopSource.Contains("catalogHost.ActualWidth < 620", StringComparison.Ordinal) &&
      desktopSource.Contains("categoriesBar.Children.Add(tab)", StringComparison.Ordinal) &&
      desktopSource.Contains("AutomationProperties.SetName(previousCategoryButton, \"Прокрутить категории влево\")", StringComparison.Ordinal) &&
      desktopSource.Contains("AutomationProperties.SetName(nextCategoryButton, \"Прокрутить категории вправо\")", StringComparison.Ordinal) &&
      desktopSource.Contains("HorizontalScrollMode = ScrollMode.Enabled", StringComparison.Ordinal) &&
      desktopSource.Contains("categoryScroller.ChangeView", StringComparison.Ordinal) &&
      desktopSource.Contains("cardContent.Children.Add(actions)", StringComparison.Ordinal) &&
      desktopSource.Contains("ToolTipService.SetToolTip(info", StringComparison.Ordinal) &&
      desktopSource.Contains("Сетевой запрос. Передаются только данные", StringComparison.Ordinal) &&
      desktopSource.Contains("Перед запуском нужно подтвердить владение целью", StringComparison.Ordinal) &&
      desktopSource.Contains("var category = new ComboBox { Visibility = Visibility.Collapsed", StringComparison.Ordinal) &&
      desktopSource.Contains("var tool = new ComboBox { Visibility = Visibility.Collapsed", StringComparison.Ordinal),
    "Desktop Arsenal uses responsive visual cards, scrollable accessible category controls, Russian labels, per-tool details, and explicit network-permission guidance");

Check(desktopSource.Contains("private async Task OpenGlobalSearchAsync()", StringComparison.Ordinal) &&
      desktopSource.Contains("private async Task<(List<GlobalSearchHit> Hits, List<string> Failures)> SearchGlobalSourcesAsync", StringComparison.Ordinal) &&
      desktopSource.Contains("Title = \"Общий поиск\", Content = content, PrimaryButtonText = \"Закрыть\", DefaultButton = ContentDialogButton.Primary, RequestedTheme = ElementTheme.Dark", StringComparison.Ordinal) &&
      desktopSource.Contains("api.GetForumTopicsAsync(term)", StringComparison.Ordinal) &&
      desktopSource.Contains("api.SearchMessagesAsync(term, channelInfo.Slug, \"all\")", StringComparison.Ordinal) &&
      desktopSource.Contains("api.GetNewsAsync()", StringComparison.Ordinal) &&
      desktopSource.Contains("store.SearchNotesAsync(term)", StringComparison.Ordinal) &&
      desktopSource.Contains("pendingNexusSearch = term", StringComparison.Ordinal) &&
      desktopSource.Contains("pendingForumSearch = term", StringComparison.Ordinal),
    "Desktop common search queries authorized server modules and local data, then opens the matching channel or section");

Check(desktopSource.Contains("private async Task Run(Func<Task> action)", StringComparison.Ordinal) &&
      desktopSource.Contains("Операция не выполнена: \" + Explain(ex)", StringComparison.Ordinal) &&
      desktopSource.Contains("button.Click += (_, _) =>\n        {\n            try { action(); }\n            catch (Exception ex) { status.Text = \"Операция не выполнена: \" + Explain(ex); }", StringComparison.Ordinal) &&
      !desktopSource.Contains("private static async Task Run(Func<Task> action) { try { await action(); } catch { } }", StringComparison.Ordinal),
    "Desktop sync and async button failures are surfaced in the status bar instead of being silently swallowed");

Check(desktopSource.Contains("NavigationLabel(page).ToUpperInvariant()", StringComparison.Ordinal) &&
      desktopSource.Contains("Text = NavigationLabel(page)", StringComparison.Ordinal) &&
      desktopSource.Contains("Text = \"КОНТЕКСТ\"", StringComparison.Ordinal) &&
      desktopSource.Contains("АККАУНТ  •  ", StringComparison.Ordinal) &&
      desktopSource.Contains("/  ВЛАДЕЛЕЦ", StringComparison.Ordinal),
    "Desktop shell headings and account context use Russian display labels without changing route identifiers");

Check(desktopSource.Contains("ИНТЕЛЛЕКТУАЛЬНАЯ ПЛАТФОРМА", StringComparison.Ordinal) &&
      desktopSource.Contains("Text = \"ЗАКРЕПЛЕНО\"", StringComparison.Ordinal) &&
      desktopSource.Contains("◆ ЗАКРЕПЛЕНО", StringComparison.Ordinal) &&
      desktopSource.Contains("Text = \"Академия / курс\"", StringComparison.Ordinal) &&
      !desktopSource.Contains("INTELLIGENCE PLATFORM", StringComparison.Ordinal) &&
      !desktopSource.Contains("PINNED", StringComparison.Ordinal) &&
      !desktopSource.Contains("Academy / курс", StringComparison.Ordinal),
    "Desktop shell, pinned-item, and Academy course labels are Russian");

Check(ToolEngine.Execute("sha256", "abc").Contains(
    "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
    StringComparison.OrdinalIgnoreCase), "SHA-256");

var staleSession = new SessionResponse("old-access", "old-refresh", DateTimeOffset.UtcNow.AddDays(1));
var sessionVault = new SmokeSessionVault { Stored = staleSession };
var accountGateway = new SmokeAccountGateway();
var gateway = new GatewayViewModel(accountGateway, sessionVault);
await gateway.RequireInteractiveSignInAsync();
Check(sessionVault.LoadCount == 0 && sessionVault.Stored is null && accountGateway.Session is null && !gateway.IsAuthenticated,
    "Gateway discards saved sessions and requires interactive sign-in");

gateway.Email = "user@example.com";
await gateway.LoginAsync("Valid-password-123!");
Check(gateway.IsAuthenticated && sessionVault.Stored is null,
    "Gateway keeps authenticated session in memory only");

var shellSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "ViewModels", "ShellViewModel.cs"));
Check(!shellSource.Contains("vault.LoadAsync()", StringComparison.Ordinal) &&
      !shellSource.Contains("vault.SaveAsync(account.Session)", StringComparison.Ordinal) &&
      shellSource.Contains("public async Task RestoreAccountAsync(SessionResponse? startupSession = null)", StringComparison.Ordinal),
    "Desktop startup cannot restore a persistent refresh token");

var startupSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Startup.cs"));
var gatewaySource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Startup", "Gateway.cs"));
Check(startupSource.Contains("PipeOptions.CurrentUserOnly", StringComparison.Ordinal) &&
      startupSource.Contains("--astat-session-pipe", StringComparison.Ordinal) &&
      startupSource.Contains("pendingStartupSession = null", StringComparison.Ordinal) &&
      startupSource.Contains("localReady && toolsReady", StringComparison.Ordinal) &&
      startupSource.Contains(@"artifacts\startup\probe\Probe.exe", StringComparison.Ordinal) &&
      !gatewaySource.Contains("GatewaySessionVault", StringComparison.Ordinal) &&
      gatewaySource.Contains("File.Delete(SessionPath)", StringComparison.Ordinal),
    "Startup transfers the authenticated session once over a local pipe and removes legacy disk sessions");
Check(gatewaySource.Contains("Text = \"AstatRadon · ASTAT Gateway\"", StringComparison.Ordinal),
    "Launcher title changes from loading to Gateway when sign-in is ready");
var desktopProject = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "AstatRadon.Desktop.csproj"));
Check(desktopProject.Contains("<Version>0.5.0</Version>", StringComparison.Ordinal),
    "Desktop development builds default to the current 0.5.0 version");

if (OperatingSystem.IsWindows())
{
    var deviceTrustPath = Path.Combine(Path.GetTempPath(), "AstatRadon-Smoke-" + Guid.NewGuid().ToString("N"));
    var deviceTrustVault = new DeviceTrustVault(deviceTrustPath);
    try
    {
        using var signingKey = deviceTrustVault.CreateKeyPair();
        var challenge = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        var signature = signingKey.SignData(challenge, System.Security.Cryptography.HashAlgorithmName.SHA256);
        var deviceId = Guid.NewGuid();
        await deviceTrustVault.SaveAsync(deviceId, "smoke-only-trust-token", signingKey, "smoke-sid-pseudonym", strictIp: false);
        var savedCredential = await deviceTrustVault.LoadAsync() ?? throw new InvalidOperationException("Device Trust credential was not restored.");
        using var restoredKey = deviceTrustVault.OpenKey(savedCredential);
        Check(savedCredential.DeviceId == deviceId && !savedCredential.TpmProtected &&
              restoredKey.VerifyData(challenge, signature, System.Security.Cryptography.HashAlgorithmName.SHA256),
            "Device Trust software-key fallback round-trips through current-user DPAPI");
        deviceTrustVault.Delete();
    }
    finally
    {
        deviceTrustVault.Delete();
        if (Directory.Exists(deviceTrustPath)) Directory.Delete(deviceTrustPath, recursive: true);
    }
}

var portableReleaseSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "scripts", "Build-PortableRelease.ps1"));
var startupBuildSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "scripts", "Build-Startup.ps1"));
Check(portableReleaseSource.Contains("-r win-x64 --self-contained true", StringComparison.Ordinal) &&
      !portableReleaseSource.Contains("src/AstatRadon.Server", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("src/AstatRadon.Startup/Probe/Probe.csproj", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("src/AstatRadon.Startup/AstatRadon.Startup.csproj", StringComparison.Ordinal) &&
      !portableReleaseSource.Contains("LauncherVersion", StringComparison.Ordinal) &&
      portableReleaseSource.Contains("Join-Path $artifactsRoot $OutputArchive", StringComparison.Ordinal) &&
      startupBuildSource.Contains("Probe -c Release -r win-x64 --self-contained true", StringComparison.Ordinal) &&
      startupBuildSource.Contains("AstatRadon.Startup.csproj -c Release -r win-x64 --self-contained true", StringComparison.Ordinal) &&
      startupSource.Contains("if(!serverIncluded)", StringComparison.Ordinal),
    "Portable Desktop, Startup, and diagnostic probe are self-contained; local server checks are optional");
Check(gatewaySource.Contains("https://astatradon.online/", StringComparison.Ordinal) &&
      startupSource.Contains("new Uri(PublicApi+\"api/health\")", StringComparison.Ordinal) &&
      startupSource.Contains("Публичный API · HTTPS /health", StringComparison.Ordinal),
    "Portable startup reports live public API health without blocking local tools");
Check(gatewaySource.Contains("AddField(loginPage, \"Электронная почта\"", StringComparison.Ordinal) &&
      gatewaySource.Contains("AddField(registerPage, \"Электронная почта\"", StringComparison.Ordinal) &&
      gatewaySource.Contains("AddField(recoveryPage, \"Электронная почта\"", StringComparison.Ordinal),
    "Gateway email field labels are fully localized in Russian");
Check(startupSource.Contains("ВАША БЕЗОПАСНОСТЬ. ВАШ КОНТРОЛЬ.", StringComparison.Ordinal) &&
      !startupSource.Contains("YOUR SECURITY. YOUR CONTROL.", StringComparison.Ordinal) &&
      (await File.ReadAllTextAsync(Path.Combine(Directory.GetCurrentDirectory(), "src", "AstatRadon.Desktop", "MainWindow.cs")))
          .Contains("ВАША БЕЗОПАСНОСТЬ. ВАШ КОНТРОЛЬ.", StringComparison.Ordinal),
    "Desktop and Gateway brand taglines use the Russian interface language");

using var academyCourses = JsonDocument.Parse(File.ReadAllText(Path.Combine(
    Directory.GetCurrentDirectory(), "website", "academy", "courses.json")));
using var academyCtf = JsonDocument.Parse(File.ReadAllText(Path.Combine(
    Directory.GetCurrentDirectory(), "website", "academy", "ctf.json")));
var academyDesktopTitles = academyCourses.RootElement.EnumerateArray().Select(course => course.GetProperty("title").GetString());
var academyCtfTitles = academyCtf.RootElement.EnumerateArray().Select(challenge => challenge.GetProperty("title").GetString());
Check(desktopSource.Contains("private static string AcademyTitle(", StringComparison.Ordinal) &&
      desktopSource.Contains("private static string AcademyLevel(", StringComparison.Ordinal) &&
      desktopSource.Contains("private static string AcademyDifficulty(", StringComparison.Ordinal) &&
      academyDesktopTitles.All(title => desktopSource.Contains($"[\"{title}\"] =", StringComparison.Ordinal)) &&
      academyCtfTitles.All(title => desktopSource.Contains($"[\"{title}\"] =", StringComparison.Ordinal)) &&
      desktopSource.Contains("AcademyLevel(course.GetProperty(\"level\").GetString())", StringComparison.Ordinal) &&
      desktopSource.Contains("AcademyDifficulty(challenge.GetProperty(\"difficulty\").GetString())", StringComparison.Ordinal),
    "Desktop Academy localizes every course and CTF title, level, and difficulty without changing IDs or answer values");

var siteReleaseSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "scripts", "Build-SiteReleaseCandidate.ps1"));
var serverReleaseSource = await File.ReadAllTextAsync(Path.Combine(
    Directory.GetCurrentDirectory(), "scripts", "Prepare-ServerRelease.ps1"));
Check(siteReleaseSource.Contains("$source=Join-Path $root 'website'", StringComparison.Ordinal) &&
      siteReleaseSource.Contains("if(Test-Path -LiteralPath $existing)", StringComparison.Ordinal) &&
      !siteReleaseSource.Contains("Set-Content -LiteralPath $sourceIndex", StringComparison.Ordinal) &&
      !siteReleaseSource.Contains("Join-Path $source 'download/release.json'", StringComparison.Ordinal),
    "Website release builder packages the tracked source without requiring a missing nested checkout or modifying source files");
Check(serverReleaseSource.Contains("[string]$ArtifactRoot=''", StringComparison.Ordinal) &&
      serverReleaseSource.Contains("$artifactPath=[IO.Path]::GetFullPath($ArtifactRoot)", StringComparison.Ordinal) &&
      serverReleaseSource.Contains("Output archive must stay inside the artifact root.", StringComparison.Ordinal),
    "Server release preparation can use external artifact storage without allowing output paths outside it");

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

sealed class SmokeAccountGateway : IAccountGateway
{
    public SessionResponse? Session { get; private set; }
    public void Restore(SessionResponse? session) => Session = session;
    public Task RegisterAsync(RegisterRequest request, CancellationToken ct = default) => Task.CompletedTask;
    public Task LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        Session = new SessionResponse("in-memory-access", "in-memory-refresh", DateTimeOffset.UtcNow.AddHours(1));
        return Task.CompletedTask;
    }
    public Task LogoutAsync(CancellationToken ct = default) { Session = null; return Task.CompletedTask; }
    public Task RequestResetAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task ResendAsync(string email, CancellationToken ct = default) => Task.CompletedTask;
    public Task<ProfileResponse> ProfileAsync(CancellationToken ct = default) => Task.FromResult(
        new ProfileResponse("smoke", "smoke-user", "user@example.com", true, "Free", DateTimeOffset.UtcNow));
}

sealed class SmokeSessionVault : ISessionVault
{
    public SessionResponse? Stored { get; set; }
    public int LoadCount { get; private set; }
    public Task<SessionResponse?> LoadAsync() { LoadCount++; return Task.FromResult(Stored); }
    public Task SaveAsync(SessionResponse? session) { Stored = session; return Task.CompletedTask; }
}
