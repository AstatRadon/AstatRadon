using System.IO;
using AstatRadon.Application.Tools;
using AstatRadon.Desktop.Services;
using AstatRadon.Desktop.ViewModels;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;

namespace AstatRadon.Desktop;

public sealed partial class App : Microsoft.UI.Xaml.Application
{
    private Window? window;
    private static readonly object DiagnosticGate = new();
    public static bool GuestOfflineLaunch { get; private set; }
    public static IServiceProvider Services { get; private set; } = null!;
    public static string DataDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon");

    public App()
    {
        InitializeComponent();
        Directory.CreateDirectory(DataDirectory);
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddProvider(new SafeLogProvider(Path.Combine(DataDirectory, "events.log"))));
        services.AddSingleton(new LocalStore(Path.Combine(DataDirectory, "local.db")));
        services.AddSingleton<DeviceTrustVault>();
        services.AddHttpClient<GitHubClient>(client => client.Timeout = TimeSpan.FromSeconds(20));
        services.AddSingleton(_ => new AccountClient(new HttpClient(AccountHttpHandler.CreateHandler()) { Timeout = TimeSpan.FromSeconds(20) }));
        services.AddSingleton(new AuthorizedHttpHeaderChecker(new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false
        }) { Timeout = TimeSpan.FromSeconds(10) }));
        services.AddSingleton<SessionVault>();
        services.AddSingleton(new ToolPackageStore(DataDirectory));
        services.AddSingleton<LinuxToolRunner>();
        services.AddSingleton(new AvatarStore(DataDirectory));
        services.AddSingleton<ToolViewModel>();
        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<CommunityApiClient>();
        services.AddSingleton<MainWindow>();
        Services = services.BuildServiceProvider();
        UnhandledException += (_, e) =>
        {
            try { Services.GetRequiredService<ILogger<App>>().LogCritical(e.Exception, "Unhandled UI failure"); }
            catch { }
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) => WriteCrashDiagnostic(e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) => WriteCrashDiagnostic(e.Exception);
    }

    public static void RecordDiagnosticStage(string stage)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(stage) || stage.Length > 80 || stage.Any(c =>
                    !(c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or ':' or '-' or '_')))
                return;
            lock (DiagnosticGate)
            {
                var path = Path.Combine(DataDirectory, "diagnostics.log");
                Directory.CreateDirectory(DataDirectory);
                if (File.Exists(path) && new FileInfo(path).Length > 128_000)
                    File.Move(path, path + ".1", overwrite: true);
                File.AppendAllText(path, $"{DateTimeOffset.UtcNow:O} {stage}{Environment.NewLine}");
            }
        }
        catch { }
    }

    private static void WriteCrashDiagnostic(Exception? exception)
    {
        try
        {
            Directory.CreateDirectory(DataDirectory);
            var stack = exception?.StackTrace;
            if (stack?.Length > 12000) stack = stack[..12000] + " [truncated]";
            BoundedDiagnosticFile.Append(Path.Combine(DataDirectory, "crashes.log"),
                $"{DateTimeOffset.UtcNow:O} Exception={exception?.GetType().FullName ?? "unknown"}{Environment.NewLine}{stack}{Environment.NewLine}");
        }
        catch { }
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        RecordDiagnosticStage("desktop:launched");
        // WinUI activation arguments can be empty for an ordinary process launch.
        // Include the process arguments so the Startup Gateway's explicit guest route survives handoff.
        GuestOfflineLaunch = Environment.GetCommandLineArgs().Skip(1).Concat(
                args.Arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Any(argument => string.Equals(argument, "--guest-offline", StringComparison.Ordinal));
        if (GuestOfflineLaunch) LoginHandoff.ClearPending();
        window = Services.GetRequiredService<MainWindow>();
        window.Activate();
        _ = ((MainWindow)window).InitializeWorkspaceAsync();
    }
}
