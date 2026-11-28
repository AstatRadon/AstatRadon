using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using AstatRadon.Application.Tools;
using AstatRadon.Desktop.AstatRadon_Desktop_XamlTypeInfo;
using AstatRadon.Desktop.Services;
using AstatRadon.Desktop.ViewModels;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.AstatRadon_DesktopVtableClasses;

namespace AstatRadon.Desktop;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IApplicationOverrides")]
[WinRTExposedType(typeof(AstatRadon_Desktop_AppWinRTTypeDetails))]
public class App : Microsoft.UI.Xaml.Application, IXamlMetadataProvider
{
	private MainWindow? window;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private XamlMetaDataProvider __appProvider;

	public static ServiceProvider Services { get; private set; } = null;

	public static string DataDirectory { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon");

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	private XamlMetaDataProvider _AppProvider
	{
		get
		{
			if (__appProvider == null)
			{
				__appProvider = new XamlMetaDataProvider();
			}
			return __appProvider;
		}
	}

	public App()
	{
		InitializeComponent();
		Directory.CreateDirectory(DataDirectory);
		ServiceCollection services = new ServiceCollection();
		services.AddLogging((ILoggingBuilder b) =>
		{
			b.AddProvider(new SafeLogProvider(Path.Combine(DataDirectory, "events.log")));
		});
		services.AddSingleton(new LocalStore(Path.Combine(DataDirectory, "local.db")));
		services.AddHttpClient<GitHubClient>((HttpClient c) =>
		{
			c.Timeout = TimeSpan.FromSeconds(20L);
		});
		services.AddHttpClient<AccountClient>((HttpClient c) =>
		{
			c.Timeout = TimeSpan.FromSeconds(20L);
		});
		services.AddSingleton((IServiceProvider sp) => new AuthorizedHttpHeaderChecker(new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = false,
			UseCookies = false
		})
		{
			Timeout = TimeSpan.FromSeconds(10L)
		}));
		services.AddSingleton<SessionVault>();
		services.AddSingleton(new ToolPackageStore(DataDirectory));
		services.AddSingleton<LinuxToolRunner>();
		services.AddSingleton(new AvatarStore(DataDirectory));
		services.AddSingleton<ToolViewModel>();
		services.AddSingleton<ShellViewModel>();
		services.AddSingleton<MainWindow>();
		Services = services.BuildServiceProvider();
		UnhandledException += (object _, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e) =>
		{
			Services.GetRequiredService<ILogger<App>>().LogCritical(new EventId(900), e.Exception, "Unhandled UI failure");
		};
		TaskScheduler.UnobservedTaskException += (object? _, UnobservedTaskExceptionEventArgs e) =>
		{
			Services.GetRequiredService<ILogger<App>>().LogError(new EventId(901), "Unobserved task failure");
			e.SetObserved();
		};
		AppDomain.CurrentDomain.UnhandledException += (object _, System.UnhandledExceptionEventArgs _) =>
		{
			Services.GetRequiredService<ILogger<App>>().LogCritical(new EventId(902), "Process failure");
		};
	}

	protected override void OnLaunched(LaunchActivatedEventArgs args)
	{
		window = Services.GetRequiredService<MainWindow>();
		window.Activate();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///App.xaml");
			Microsoft.UI.Xaml.Application.LoadComponent(this, resourceLocator);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(Type type)
	{
		return _AppProvider.GetXamlType(type);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(string fullName)
	{
		return _AppProvider.GetXamlType(fullName);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public XmlnsDefinition[] GetXmlnsDefinitions()
	{
		return _AppProvider.GetXmlnsDefinitions();
	}
}
