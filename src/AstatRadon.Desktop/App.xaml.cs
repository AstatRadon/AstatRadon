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
        services.AddSingleton(_ => new AccountClient(new HttpClient { Timeout = TimeSpan.FromSeconds(20) }));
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
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        window = Services.GetRequiredService<MainWindow>();
        window.Activate();
        _ = ((MainWindow)window).InitializeWorkspaceAsync();
    }
}
