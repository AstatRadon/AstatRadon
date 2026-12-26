using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using AstatRadon.Desktop.ViewModels;
using AstatRadon.Desktop.Services;
using AstatRadon.Desktop.Localization;
using AstatRadon.Core.Models;
using AstatRadon.Core.Tools;
using AstatRadon.Infrastructure.Networking;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Ellipse = Microsoft.UI.Xaml.Shapes.Ellipse;
using Line = Microsoft.UI.Xaml.Shapes.Line;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Windows.Graphics;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;
using Windows.Storage;
using Windows.Security.Credentials;
using WinRT.Interop;

namespace AstatRadon.Desktop;

public sealed class MainWindow : Window
{
    private static class UiTokens
    {
        public const string BlackOpsCrimson = "#C1121F";
        public const string BlackOpsText = "#F5F5F7";
        public const string Canvas = "#090B10";
        public const string Rail = "#10131A";
        public const string Card = "#151922";
        public const string CardBorder = "#292F3A";
        public const string Accent = "#FF5722";
        public const string Text = "#F1F3F5";
        public const string MutedText = "#929BAD";
        public const string Surface = "#111218";
        public const string SurfaceRaised = "#1A1B22";
        public const string BorderSubtle = "#292B35";
        public const string AccentDeep = "#FF4D0D";
        public const string AccentBright = "#FF7040";
        public const string AccentHover = "#FF7849";
        public const string Success = "#32D583";
        public const string SuccessBright = "#22C55E";
        public const string Warning = "#F59E0B";
        public const string WarningBright = "#FBBF24";
        public const string WarningSoft = "#FFB020";
        public const string Error = "#F04438";
        public const string ErrorSoft = "#FF5364";
        public const string Info = "#38BDF8";
        public const string InfoCyan = "#22D3EE";
        public const string TextPrimary = "#F1F3F8";
        public const string TextHigh = "#E9EBF2";
        public const string TextBody = "#CDD1DC";
        public const string TextSecondary = "#AEB4C3";
        public const string TextMuted = "#9299AA";
        public const string TextMutedSecondary = "#A4A9B8";
        public const string TextQuiet = "#737B8F";
        public const string TextSubtle = "#8991A4";
        public const string TextCaption = "#8B93A7";
        public const string TextSlate = "#94A3B8";
        public const string TextSoft = "#9A9EAA";
        public const string TextBright = "#C1C5CF";
        public const string AccentViolet = "#A78BFA";

        // Retained palette shades used by specialized cards and visualizations.
        public const string BrandWordmark = "#FF4B16";
        public const string NavigationSurface = "#17181F";
        public const string NavigationText = "#E5E8F0";
        public const string HeaderSurface = "#0E0F14";
        public const string ContextSurface = "#101116";
        public const string ContextHeading = "#E8EAF1";
        public const string ContextMuted = "#9BA2B2";
        public const string ContextQuiet = "#777F92";
        public const string MutedLegacy = "#858C9E";
        public const string BorderLegacy = "#333641";
        public const string MapMarker = "#F5F5F7";
        public const string MapLabelSurface = "#CC101116";
        public const string MapStroke = "#414653";
        public const string ForumCard = "#191B23";
        public const string ForumBorder = "#343744";
        public const string AccentCard = "#241812";
        public const string ForumText = "#C7CBD6";
        public const string ForumTitle = "#F2F4F8";
        public const string ForumTag = "#FF8059";
        public const string ForumSurface = "#111217";
        public const string ForumAccent = "#FF7548";
        public const string MessageText = "#D5D8E0";
        public const string MessageHighlight = "#E2E5ED";
        public const string NewsText = "#C3C7D2";
        public const string LabelMuted = "#B7BDCC";
        public const string ToolTitle = "#F5F7FA";
        public const string ToolCard = "#15161C";
        public const string ToolBorder = "#30313A";
        public const string SummaryText = "#B4BAC8";
        public const string AcademyText = "#D1D5DF";
        public const string AlertSurface = "#1B1715";
        public const string AlertText = "#D4D7DF";
        public const string ButtonHover = "#252833";
        public const string TagSurface = "#191A20";
    }

    private static string ProductUserAgent => $"AstatRadon/{typeof(MainWindow).Assembly.GetName().Version?.ToString(3) ?? "dev"}";
    private static readonly ReleasePackageDownloader ReleaseDownloader = new(new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = Timeout.InfiniteTimeSpan });
    private static readonly SemaphoreSlim AbuseChRequestGate = new(1, 1);
    private static DateTimeOffset lastAbuseChRequest = DateTimeOffset.MinValue;
    private static readonly SemaphoreSlim SourceVerificationGate = new(1, 1);
    private static DateTimeOffset lastSourceVerification = DateTimeOffset.MinValue;
    private static readonly (string Heading, string[] Items)[] NavigationGroups =
    [
        ("NavigationGroup.Workspace", ["Workspace", "Arsenal", "Investigations", "Intelligence Map", "BLACK OPS"]),
        ("NavigationGroup.Community", ["Nexus", "Forum", "Dispatch"]),
        ("NavigationGroup.Development", ["Academy", "Achievements", "Leaderboard"]),
        ("NavigationGroup.Account", ["Identity", "Security", "Account Security", "Plans", "Support"]),
        ("NavigationGroup.System", ["Releases", "GitHub", "Roadmap", "System Status", "Settings", "Local Storage", "API Integrations", "Release Management"]),
        ("NavigationGroup.Admin", ["Admin Overview", "Users", "Roles & Permissions", "BLACK OPS Access", "Professional Statuses", "Security Policies", "Community Settings", "Moderation", "Audit Logs", "Platform Admin", "Official Contacts"])
    ];
    private static readonly (string Key, string Label)[] OverviewWidgets =
    [
        ("local-investigations", "Локальные расследования"),
        ("active-cases", "Активные расследования"),
        ("recent-tools", "Недавние инструменты"),
        ("favorite-tools", "Избранные инструменты"),
        ("account", "Аккаунт"),
        ("rank", "ASTAT Rank и прогресс"),
        ("achievements", "Последние достижения"),
        ("news", "Последние новости"),
        ("forum", "Последние темы форума"),
        ("notifications", "Уведомления о входах"),
        ("updates", "Обновления"),
        ("api-status", "Состояние API")
    ];
    private readonly ShellViewModel vm;
    private readonly AccountClient account;
    private readonly DeviceTrustVault deviceTrustVault;
    private readonly CommunityApiClient api;
    private readonly StackPanel body = new();
    private readonly Grid bodyHost = new();
    private ScrollViewer? bodyScrollViewer;
    private string? lastRenderedPage;
    private bool? lastRenderedGatewayScreen;
    private readonly TextBlock status = new() { Text = "Подключение…", Foreground = Brush(UiTokens.TextCaption), Margin = new Thickness(12, 4, 12, 10) };
    private readonly TextBlock toastText;
    private readonly Border toast;
    private readonly Button accountIdentity = new() { Foreground = Brush(UiTokens.Accent), Background = Brush(UiTokens.Card), BorderBrush = Brush(UiTokens.CardBorder), Padding = new Thickness(10, 7, 10, 7), VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock contextSession = new() { Foreground = Brush(UiTokens.AccentBright), TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock pageHeading = new() { Foreground = Brush(UiTokens.TextSecondary), FontSize = 13, VerticalAlignment = VerticalAlignment.Center };
    private string page = "Обзор", channel = "general", roleFilter = "all";
    private long? activeDirectDialogId;
    private readonly RenderGeneration renderGeneration = new();
    private Border? overviewLoadingPlaceholder;
    private Grid? overviewCardsGrid;
    private long? replyId;
    private string? requestedProfile;
    private DispatcherQueueTimer? refreshTimer;
    private DispatcherQueueTimer? toastTimer;
    private CancellationTokenSource? shadowSessionCts;
    private Guid? requestedBlackOperationsOperation;
    private CancellationTokenSource? nexusEventsCts;
    private CancellationTokenSource? releaseDownloadCts;
    private DispatcherQueueTimer? constellationTimer;
    private DispatcherQueueTimer? windowSizeSaveTimer;
    private bool rememberWindowSize = true;
    private bool windowSizeSettingsLoaded;
    private Grid? shellRoot;
    private ColumnDefinition? shellContextColumn;
    private Grid? shellHeader;
    private StackPanel? shellRail;
    private StackPanel? shellContext;
    private Button? navigationToggle;
    private Button? loginNotificationButton;
    private int unreadLoginCount;
    private int unreadSupportCount;
    private bool securityNotificationsEnabled;
    private bool navigationCollapsed;
    private Canvas? constellationCanvas;
    private readonly List<(Ellipse Dot, double X, double Y, double Phase)> constellationNodes = [];
    private readonly List<(Line Stroke, int A, int B)> constellationLinks = [];
    private bool reducedMotion;
    private double constellationTime;
    private bool loading;
    private int nexusReconnectFailures;
    private bool nexusSearchActive;
    private string nexusSearchQuery = "";
    private bool refreshingDirectDialogs;
    private bool guestMode;
    private bool blackOperationsEnabled;
    private string? pendingNexusSearch;
    private string? pendingForumSearch;
    private string? pendingDispatchSearch;
    private string? pendingInvestigationSearch;
    private string? pendingAcademyCourseId;
    private string? pendingAdminSearch;

    public MainWindow(ShellViewModel vm, AccountClient account, DeviceTrustVault deviceTrustVault, CommunityApiClient api)
    {
        this.vm = vm; this.account = account; this.deviceTrustVault = deviceTrustVault; this.api = api;
        vm.SetUiDispatcher(DispatcherQueue);
        toastText = new TextBlock { Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap, MaxWidth = 410 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetLiveSetting(toastText, Microsoft.UI.Xaml.Automation.Peers.AutomationLiveSetting.Polite);
        toast = new Border
        {
            Background = Brush(UiTokens.SurfaceRaised), BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1),
            Padding = new Thickness(14, 10, 14, 10), MaxWidth = 440, HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 20, 46), Visibility = Visibility.Collapsed,
            IsHitTestVisible = false, Child = toastText
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(toast, "Уведомление");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetLiveSetting(status, Microsoft.UI.Xaml.Automation.Peers.AutomationLiveSetting.Polite);
        Closed += (_, _) => shadowSessionCts?.Cancel();
        Title = "AstatRadon";
        windowSizeSaveTimer = DispatcherQueue.CreateTimer();
        windowSizeSaveTimer.Interval = TimeSpan.FromMilliseconds(700);
        windowSizeSaveTimer.Tick += async (_, _) =>
        {
            windowSizeSaveTimer.Stop();
            if (!windowSizeSettingsLoaded || !rememberWindowSize) return;
            try
            {
                var scale = Content?.XamlRoot?.RasterizationScale ?? 1d;
                if (!double.IsFinite(scale) || scale <= 0) scale = 1d;
                var widthDip = (int)Math.Round(AppWindow.Size.Width / scale);
                var heightDip = (int)Math.Round(AppWindow.Size.Height / scale);
                if (widthDip < ShellLayoutPolicy.MinimumWindowWidthDip || heightDip < 480) return;
                var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
                await localStore.SetSettingAsync("ui:window-width-dip", widthDip.ToString(System.Globalization.CultureInfo.InvariantCulture));
                await localStore.SetSettingAsync("ui:window-height-dip", heightDip.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
            catch (Exception ex) { status.Text = "Не удалось сохранить размер окна: " + Safe(ex.Message); }
        };
        AppWindow.Changed += (_, args) =>
        {
            if (args.DidPositionChange)
                DispatcherQueue.TryEnqueue(ApplyMinimumWindowWidth);
            if (!windowSizeSettingsLoaded || !rememberWindowSize || !args.DidSizeChange || windowSizeSaveTimer is null) return;
            windowSizeSaveTimer.Stop();
            windowSizeSaveTimer.Start();
        };
        var root = new Grid { Background = Brush(UiTokens.Canvas), RequestedTheme = ElementTheme.Dark };
        // WinUI's focused text controls use separate theme resources. Keep them
        // on the same dark surface as the rest of the app instead of flashing
        // to the system's light focused-input color.
        root.Resources["TextControlBackground"] = Brush(UiTokens.Surface);
        root.Resources["TextControlBackgroundPointerOver"] = Brush(UiTokens.SurfaceRaised);
        root.Resources["TextControlBackgroundFocused"] = Brush(UiTokens.Surface);
        root.Resources["TextControlForeground"] = Brush(UiTokens.TextPrimary);
        root.Resources["TextControlForegroundPointerOver"] = Brush(UiTokens.TextPrimary);
        root.Resources["TextControlForegroundFocused"] = Brush(UiTokens.TextPrimary);
        root.Resources["TextControlPlaceholderForeground"] = Brush(UiTokens.TextMuted);
        root.Resources["TextControlPlaceholderForegroundFocused"] = Brush(UiTokens.TextMuted);
        shellRoot = root;
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(236) });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        shellContextColumn = new ColumnDefinition { Width = new GridLength(236) };
        root.ColumnDefinitions.Add(shellContextColumn);
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var constellation = new Canvas { IsHitTestVisible = false, Opacity = 0.28 };
        constellationCanvas = constellation;
        Grid.SetColumnSpan(constellation, 3); Grid.SetRowSpan(constellation, 2); root.Children.Add(constellation);
        CreateConstellation(constellation);
        root.SizeChanged += (_, _) =>
        {
            RenderConstellation();
            ApplyResponsiveShellLayout(root.ActualWidth);
        };
        var rail = new StackPanel { Background = Brush(UiTokens.Rail), Padding = new Thickness(14, 20, 12, 12), Spacing = 7 };
        shellRail = rail;
        rail.Children.Add(new TextBlock { Text = "AstatRadon", FontSize = 24, FontWeight = Microsoft.UI.Text.FontWeights.Bold, Foreground = Brush(UiTokens.BrandWordmark), Margin = new Thickness(6, 0, 0, 14) });
        rail.Children.Add(new TextBlock { Text = "ИНТЕЛЛЕКТУАЛЬНАЯ ПЛАТФОРМА", FontSize = 10, Foreground = Brush(UiTokens.TextQuiet), Margin = new Thickness(7, 0, 0, 12) });
        navigationToggle = new Button { Content = "☰", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Background = Brush(UiTokens.NavigationSurface), Foreground = Brush(UiTokens.Text), Padding = new Thickness(12, 8, 10, 8), BorderBrush = Brush(UiTokens.CardBorder) };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(navigationToggle, DesktopText.Get("Shell.CollapseNavigation"));
        navigationToggle.Click += (_, _) => _ = Run(async () =>
        {
            navigationCollapsed = !navigationCollapsed;
            ApplyNavigationLayout();
            await App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>().SetSettingAsync("ui:navigation-collapsed", navigationCollapsed ? "true" : "false");
        });
        rail.Children.Add(navigationToggle);
        foreach (var group in NavigationGroups)
        {
            var groupLabel = new TextBlock { Text = DesktopText.Get(group.Heading), FontSize = 9, CharacterSpacing = 110, Foreground = Brush(UiTokens.MutedText), Margin = new Thickness(6, 10, 4, 1), Tag = group.Heading == "NavigationGroup.Admin" ? "AdminHeading" : null };
            rail.Children.Add(groupLabel);
            foreach (var item in group.Items)
            {
                var b = new Button { Content = NavigationLabel(item), HorizontalContentAlignment = HorizontalAlignment.Left, HorizontalAlignment = HorizontalAlignment.Stretch, Background = Brush(UiTokens.NavigationSurface), Foreground = Brush(UiTokens.NavigationText), Padding = new Thickness(12, 9, 10, 9), BorderBrush = Brush(UiTokens.BorderSubtle) };
                ToolTipService.SetToolTip(b, NavigationLabel(item));
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(b, NavigationLabel(item));
                b.Click += (_, _) => _ = Run(() =>
                {
                    App.RecordDiagnosticStage("navigation:click");
                    page = item switch { "Workspace" => "Обзор", "Settings" => "Настройки", "Account Security" => "Безопасность аккаунта", "Local Storage" => "Локальное хранилище", "API Integrations" => "Интеграции API", "Release Management" => "Управление выпусками", "Official Contacts" => "Официальные контакты", "Security Policies" => "Политики безопасности", "Moderation" => "Модерация", "Admin Overview" => "Панель управления", "Users" => "Пользователи", "Roles & Permissions" => "Роли и разрешения", "BLACK OPS Access" => "Доступ BLACK OPS", "Professional Statuses" => "Профессиональные статусы", "Community Settings" => "Настройки сообщества", "Audit Logs" => "Журнал аудита", "Platform Admin" => "Управление платформой", _ => item };
                    RenderPage();
                    return Task.CompletedTask;
                });
                if (IsAdminNavigationItem(item)) b.Visibility = Visibility.Collapsed;
                b.Tag = item;
                rail.Children.Add(b);
            }
        }
        rail.Children.Add(new Border { Height = 1, Background = Brush(UiTokens.BorderSubtle), Margin = new Thickness(4, 12, 4, 8) });
        rail.Children.Add(new TextBlock { Text = DesktopText.Get("Shell.Tagline"), FontSize = 10, Foreground = Brush(UiTokens.TextQuiet), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6) });
        var railScroll = new ScrollViewer { Content = rail, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        Grid.SetRow(railScroll, 0); root.Children.Add(railScroll);
        var main = new Grid(); main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var header = new Grid { Padding = new Thickness(24, 18, 24, 14), Background = Brush(UiTokens.HeaderSurface) };
        shellHeader = header;
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.Children.Add(pageHeading);
        var headerActions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        headerActions.Children.Add(Button("⌕ Общий поиск", async () => await OpenGlobalSearchAsync()));
        loginNotificationButton = Button("◷ Уведомления", ShowNotificationCenterAsync);
        ToolTipService.SetToolTip(loginNotificationButton, "Новые уведомления безопасности и поддержки");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(loginNotificationButton, "Центр уведомлений аккаунта");
        headerActions.Children.Add(loginNotificationButton);
        var accountMenu = new MenuFlyout();
        var myProfileItem = new MenuFlyoutItem { Text = "Мой профиль" };
        myProfileItem.Click += (_, _) => { requestedProfile = vm.UserName; page = "Identity"; RenderPage(); };
        var securityItem = new MenuFlyoutItem { Text = "Безопасность аккаунта" };
        securityItem.Click += (_, _) => { page = "Security"; RenderPage(); };
        var loginHistoryItem = new MenuFlyoutItem { Text = "История входов" };
        loginHistoryItem.Click += (_, _) => _ = Run(ShowLoginHistoryAsync);
        var signOutItem = new MenuFlyoutItem { Text = "Выйти из аккаунта" };
        signOutItem.Click += (_, _) => _ = Run(async () =>
        {
            try { await vm.LogoutCommand.ExecuteAsync(null); }
            finally
            {
                // Local credentials are cleared even when server revocation fails. Always
                // rebuild the page so an old privileged view cannot remain on screen.
                await OnUiThreadAsync(() =>
                {
                    guestMode = false;
                    page = "Обзор";
                    RenderPage();
                });
            }
        });
        accountMenu.Items.Add(myProfileItem);
        accountMenu.Items.Add(securityItem);
        accountMenu.Items.Add(loginHistoryItem);
        accountMenu.Items.Add(new MenuFlyoutSeparator());
        accountMenu.Items.Add(signOutItem);
        accountIdentity.Click += (_, _) => accountMenu.ShowAt(accountIdentity);
        ToolTipService.SetToolTip(accountIdentity, "Профиль, безопасность и выход");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(accountIdentity, DesktopText.Get("Shell.AccountMenu"));
        headerActions.Children.Add(accountIdentity);
        Grid.SetColumn(headerActions, 1); header.Children.Add(headerActions); Grid.SetRow(header, 0); main.Children.Add(header);
        bodyHost.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bodyHost.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bodyHost.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(body, 0);
        Grid.SetColumnSpan(body, 3);
        bodyHost.Children.Add(body);
        bodyScrollViewer = new ScrollViewer { Content = bodyHost, Padding = new Thickness(24), VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; Grid.SetRow(bodyScrollViewer, 1); main.Children.Add(bodyScrollViewer);
        Grid.SetColumn(main, 1); Grid.SetRow(main, 0); root.Children.Add(main);
        var context = new StackPanel { Background = Brush(UiTokens.ContextSurface), Padding = new Thickness(14, 22, 12, 12), Spacing = 8 };
        shellContext = context;
        root.SizeChanged += (_, args) => ApplyResponsiveShellLayout(args.NewSize.Width);
        context.Children.Add(new TextBlock { Text = DesktopText.Get("Shell.Context"), FontSize = 11, Foreground = Brush(UiTokens.TextQuiet) });
        context.Children.Add(new TextBlock { Text = DesktopText.Get("Shell.Platform"), FontSize = 18, Foreground = Brush(UiTokens.ContextHeading) });
        context.Children.Add(new TextBlock { Text = "API · astatradon.online", Foreground = Brush(UiTokens.ContextMuted), TextWrapping = TextWrapping.Wrap });
        context.Children.Add(new TextBlock { Text = DesktopText.Get("Shell.ConnectionDescription"), Foreground = Brush(UiTokens.ContextQuiet), TextWrapping = TextWrapping.Wrap });
        context.Children.Add(new Border { Height = 1, Background = Brush(UiTokens.BorderSubtle), Margin = new Thickness(0, 8, 0, 8) });
        context.Children.Add(new TextBlock { Text = DesktopText.Get("Shell.Session"), FontSize = 11, Foreground = Brush(UiTokens.TextQuiet) });
        context.Children.Add(contextSession);
        context.Children.Add(new TextBlock { Text = DesktopText.Get("Shell.Arsenal"), FontSize = 11, Foreground = Brush(UiTokens.TextQuiet), Margin = new Thickness(0, 12, 0, 0) });
        context.Children.Add(new TextBlock { Text = DesktopText.Get("Shell.LocalOperations"), Foreground = Brush(UiTokens.ContextMuted), TextWrapping = TextWrapping.Wrap });
        Grid.SetColumn(context, 2); Grid.SetRow(context, 0); root.Children.Add(context);
        Grid.SetColumn(status, 1); Grid.SetRow(status, 1); root.Children.Add(status);
        Grid.SetColumn(toast, 1); Grid.SetRow(toast, 0); root.Children.Add(toast);
        Content = root;
        ApplyMinimumWindowWidth();
        root.Loaded += (_, _) =>
        {
            ApplyMinimumWindowWidth();
            if (root.XamlRoot is { } xamlRoot)
                xamlRoot.Changed += (_, _) => ApplyMinimumWindowWidth();
        };
        RenderPage();
        toastTimer = DispatcherQueue.CreateTimer(); toastTimer.Interval = TimeSpan.FromSeconds(6);
        toastTimer.Tick += (_, _) => { toast.Visibility = Visibility.Collapsed; toastTimer.Stop(); };
        refreshTimer = DispatcherQueue.CreateTimer(); refreshTimer.Interval = TimeSpan.FromSeconds(30); refreshTimer.Tick += (_, _) => _ = Run(async () => { if (page == "Nexus" && !nexusSearchActive) await LoadMessages(false, preserveHistory: true); if (vm.HasProfileAccount) await RefreshNotificationSummaryAsync(); }); refreshTimer.Start();
    }

    public async Task InitializeWorkspaceAsync()
    {
        App.RecordDiagnosticStage("workspace:init-start");
        try
        {
            var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
            // The first settings reads happen here, before ShellViewModel initialization.
            // Ensure a clean install creates the SQLite schema before any UI reads it.
            await localStore.InitializeAsync();
            rememberWindowSize = !string.Equals(await localStore.GetSettingAsync("ui:remember-window-size"), "false", StringComparison.OrdinalIgnoreCase);
            var widthDip = 1440;
            var heightDip = 920;
            if (rememberWindowSize)
            {
                var savedWidth = await localStore.GetSettingAsync("ui:window-width-dip");
                var savedHeight = await localStore.GetSettingAsync("ui:window-height-dip");
                if (int.TryParse(savedWidth, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var savedWidthDip) &&
                    int.TryParse(savedHeight, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var savedHeightDip) &&
                    savedWidthDip >= ShellLayoutPolicy.MinimumWindowWidthDip && savedHeightDip >= 480)
                {
                    widthDip = savedWidthDip;
                    heightDip = savedHeightDip;
                }
                else { widthDip = 1440; heightDip = 920; }
            }
            var scale = Content?.XamlRoot?.RasterizationScale ?? 1d;
            var display = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Nearest);
            var pixelSize = WindowSizePolicy.ResolvePixelSize(widthDip, heightDip, scale,
                display?.WorkArea.Width ?? 0, display?.WorkArea.Height ?? 0);
            var workArea = display?.WorkArea;
            var pixelPosition = workArea is null
                ? (AppWindow.Position.X, AppWindow.Position.Y)
                : WindowSizePolicy.ResolvePixelPosition(AppWindow.Position.X, AppWindow.Position.Y,
                    pixelSize.Width, pixelSize.Height, workArea.Value.X, workArea.Value.Y,
                    workArea.Value.Width, workArea.Value.Height);
            AppWindow.MoveAndResize(new Windows.Graphics.RectInt32
            {
                X = pixelPosition.Item1,
                Y = pixelPosition.Item2,
                Width = pixelSize.Width,
                Height = pixelSize.Height
            });
            await vm.InitializeAsync();
            windowSizeSettingsLoaded = true;
            securityNotificationsEnabled = string.Equals(await localStore.GetSettingAsync("notifications:login-history-auto-refresh"), "true", StringComparison.OrdinalIgnoreCase);
            var motionSetting = await localStore.GetSettingAsync("ui:reduced-motion");
            reducedMotion = bool.TryParse(motionSetting, out var reduce) && reduce;
            navigationCollapsed = await localStore.GetSettingAsync("ui:navigation-collapsed") == "true";
            ApplyNavigationLayout();
            if (Uri.TryCreate(vm.ApiUrl, UriKind.Absolute, out var configuredApi) && configuredApi.IdnHost.Equals("astatradon.control", StringComparison.OrdinalIgnoreCase))
            {
                vm.ApiUrl = "https://astatradon.online/";
                await localStore.SetSettingAsync("api", vm.ApiUrl);
                status.Text = "Сохранённый адрес API astatradon.control обновлён на официальный astatradon.online";
            }
            else if (Uri.TryCreate(vm.ApiUrl, UriKind.Absolute, out configuredApi) &&
                     (configuredApi.IdnHost.Equals("astatradon.online", StringComparison.OrdinalIgnoreCase) || configuredApi.IdnHost.Equals("api.astatradon.online", StringComparison.OrdinalIgnoreCase)) &&
                     configuredApi.AbsolutePath.TrimEnd('/').Equals("/api", StringComparison.OrdinalIgnoreCase))
            {
                vm.ApiUrl = $"{configuredApi.GetLeftPart(UriPartial.Authority)}/";
                await localStore.SetSettingAsync("api", vm.ApiUrl);
                status.Text = "Устаревший префикс /api удалён: API доступен на официальном корневом адресе";
            }
            if (string.IsNullOrWhiteSpace(vm.ApiUrl))
            {
                vm.ApiUrl = "https://astatradon.online/";
                await localStore.SetSettingAsync("api", vm.ApiUrl);
            }
            account.Configure(vm.ApiUrl);
            if (App.GuestOfflineLaunch)
            {
                guestMode = true;
                page = "Arsenal";
                status.Text = "Гостевой режим • серверный вход не выполнен; доступны локальные инструменты";
                App.RecordDiagnosticStage("workspace:offline-guest");
                RenderPage();
                return;
            }
            App.RecordDiagnosticStage("workspace:restore-start");
            await vm.RestoreAccountAsync(PromptTrustedDeviceSecondFactorAsync);
            await RefreshBlackOperationsAccessAsync();
            App.RecordDiagnosticStage("workspace:restore-complete");
            status.Text = vm.HasProfileAccount ? "Сессия приложения загружена" : "Войдите в аккаунт ASTAT Gateway";
        }
        catch (Exception ex) { status.Text = "Локальная инициализация: " + Safe(ex.Message); }
        RenderPage();
    }

    private void RenderPage()
    {
        shadowSessionCts?.Cancel();
        App.RecordDiagnosticStage("page:render-start");
        var currentGeneration = renderGeneration.Begin();
        if (page != "Nexus") { nexusEventsCts?.Cancel(); nexusEventsCts?.Dispose(); nexusEventsCts = null; }
        pageHeading.Text = "ASTATRADON  /  " + NavigationLabel(page).ToUpperInvariant();
        accountIdentity.Content = DesktopText.Get("Shell.Account") + "  •  " + (string.IsNullOrWhiteSpace(vm.UserName) || !vm.HasProfileAccount ? DesktopText.Get("Shell.Unauthenticated") : vm.UserName + (vm.IsOwner ? "  /  " + DesktopText.Get("Shell.Owner") : "") + "  ▾");
        accountIdentity.IsEnabled = vm.HasProfileAccount;
        if (loginNotificationButton is not null)
        {
            loginNotificationButton.Visibility = vm.HasProfileAccount ? Visibility.Visible : Visibility.Collapsed;
            if (!vm.HasProfileAccount)
            {
                unreadLoginCount = 0;
                unreadSupportCount = 0;
                UpdateNotificationButton();
            }
        }
        contextSession.Text = !vm.HasProfileAccount ? DesktopText.Get("Shell.SignInRequired") : vm.UserName + " • " + vm.ProfileRoleName;
        UpdateAdminNavigationVisibility();
        App.RecordDiagnosticStage("page:admin-nav-updated");
        var gatewayScreen = !vm.HasProfileAccount && !guestMode;
        if (shellRoot is not null)
        {
            if (shellRoot.ColumnDefinitions.Count >= 3)
            {
                shellRoot.ColumnDefinitions[0].Width = new GridLength(gatewayScreen ? 0 : navigationCollapsed ? 64 : 236);
            }
            if (shellRail is not null) shellRail.Visibility = gatewayScreen ? Visibility.Collapsed : Visibility.Visible;
            ApplyResponsiveShellLayout(shellRoot.ActualWidth);
            if (shellHeader is not null) shellHeader.Visibility = gatewayScreen ? Visibility.Collapsed : Visibility.Visible;
            status.Visibility = gatewayScreen ? Visibility.Collapsed : Visibility.Visible;
            Grid.SetColumn(body, gatewayScreen ? 1 : 0);
            Grid.SetColumnSpan(body, gatewayScreen ? 1 : 3);
            body.MaxWidth = gatewayScreen ? 540 : double.PositiveInfinity;
            if (constellationCanvas is not null) constellationCanvas.Visibility = gatewayScreen ? Visibility.Visible : Visibility.Collapsed;
            UpdateConstellationAnimation(gatewayScreen);
        }
        App.RecordDiagnosticStage("page:shell-layout-updated");
        if (!string.Equals(lastRenderedPage, page, StringComparison.Ordinal) || lastRenderedGatewayScreen != gatewayScreen)
            bodyScrollViewer?.ChangeView(null, 0, null, true);
        lastRenderedPage = page;
        lastRenderedGatewayScreen = gatewayScreen;
        body.Children.Clear();
        overviewCardsGrid = null;
        App.RecordDiagnosticStage("page:body-cleared");
        overviewLoadingPlaceholder = null;
        if (gatewayScreen)
        {
            BuildGateway();
            App.RecordDiagnosticStage("page:gateway-built");
            return;
        }
        body.Children.Add(new TextBlock { Text = NavigationLabel(page), FontSize = 30, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.TextPrimary), Margin = new Thickness(0, 0, 0, 6) });
        body.Children.Add(new TextBlock { Text = "Интеллектуальная платформа AstatRadon • ваше рабочее пространство", Foreground = Brush(UiTokens.MutedLegacy), Margin = new Thickness(0, 0, 0, 20) });
        App.RecordDiagnosticStage("page:heading-built");
        switch (page)
        {
            case "Nexus": if (RequireAccount()) BuildNexus(); break;
            case "Forum": if (RequireAccount()) _ = Run(BuildForumAsync); break;
            case "Dispatch": _ = Run(() => BuildDispatchAsync(currentGeneration)); break;
            case "Identity": if (RequireAccount()) _ = Run(() => BuildIdentityAsync(currentGeneration)); break;
            case "Security": if (RequireAccount()) _ = Run(BuildSecurityAsync); break;
            case "Arsenal": _ = Run(BuildArsenalPageAsync); break;
            case "Настройки": _ = Run(BuildSettingsAsync); break;
            case "Безопасность аккаунта":
            case "Локальное хранилище":
            case "Интеграции API":
            case "Управление выпусками": _ = Run(BuildSettingsAsync); break;
            case "Модерация": if (RequireAccount()) _ = Run(BuildModerationAsync); break;
            case "Панель управления": if (RequireAccount()) _ = Run(BuildAdminOverviewAsync); break;
            case "Пользователи": if (RequireAccount()) _ = Run(BuildAdminUsersAsync); break;
            case "Роли и разрешения": if (RequireAccount()) _ = Run(BuildAdminRolesAsync); break;
            case "Доступ BLACK OPS": if (RequireAccount() && vm.IsOwner) _ = Run(BuildBlackOperationsAccessAsync); break;
            case "Профессиональные статусы": if (RequireAccount()) _ = Run(BuildProfessionalStatusesAsync); break;
            case "Настройки сообщества": if (RequireAccount()) _ = Run(BuildCommunitySettingsAsync); break;
            case "Политики безопасности": if (RequireAccount()) _ = Run(BuildAdminSecurityPoliciesAsync); break;
            case "Журнал аудита": if (RequireAccount()) _ = Run(BuildAdminAuditAsync); break;
            case "Управление платформой": if (RequireAccount() && vm.IsOwner) _ = Run(BuildPlatformAdminAsync); break;
            case "Официальные контакты": if (RequireAccount() && vm.IsOwner) _ = Run(BuildSettingsAsync); break;
            case "Investigations": _ = Run(BuildInvestigationsAsync); break;
            case "BLACK OPS": if (blackOperationsEnabled && RequireAccount()) _ = Run(BuildBlackOperationsWorkspaceAsync); break;
            case "Intelligence Map": _ = Run(BuildIntelligenceMapAsync); break;
            case "Academy": _ = Run(BuildAcademyAsync); break;
            case "Achievements": if (RequireAccount()) _ = Run(BuildAchievementsAsync); break;
            case "Leaderboard": if (RequireAccount()) _ = Run(BuildRankAsync); break;
            case "Releases": _ = Run(BuildReleasesAsync); break;
            case "Roadmap": _ = Run(BuildRoadmapAsync); break;
            case "System Status": _ = Run(BuildSystemStatusAsync); break;
            case "Обзор":
                App.RecordDiagnosticStage("overview:skeleton-start");
                overviewLoadingPlaceholder = BuildOverviewSkeleton();
                body.Children.Add(overviewLoadingPlaceholder);
                App.RecordDiagnosticStage("overview:skeleton-built");
                _ = Run(() => BuildOverviewAsync(currentGeneration));
                break;
            case "Plans": BuildPlans(); break;
            case "Support": if (RequireAccount()) _ = Run(BuildSupportAsync); break;
            case "GitHub": _ = Run(BuildGitHubAsync); break;
            default: _ = Run(() => BuildOverviewAsync(currentGeneration)); break;
        }
        App.RecordDiagnosticStage("page:content-built");
    }

    private bool IsCurrentOverviewRender(int generation) =>
        renderGeneration.IsCurrent(generation) && page == "Обзор";

    private bool IsCurrentIdentityRender(int generation) =>
        renderGeneration.IsCurrent(generation) && page == "Identity";

    private bool IsCurrentDispatchRender(int generation) =>
        renderGeneration.IsCurrent(generation) && page == "Dispatch";

    private Border BuildOverviewSkeleton()
    {
        var loadingText = new TextBlock
        {
            Text = "Загружаем обзор…",
            Foreground = Brush(UiTokens.MutedText),
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(16)
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(loadingText, "Загрузка обзора");
        return new Border
        {
            Background = Brush(UiTokens.Card),
            BorderBrush = Brush(UiTokens.CardBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Child = loadingText
        };
    }

    private bool RequireAccount()
    {
        if (vm.HasProfileAccount) return true;
        Card("Нужен аккаунт ASTAT", "Войдите, чтобы синхронизировать эту страницу с общей платформой.");
        body.Children.Add(Button("Открыть Gateway", () => { guestMode = false; RenderPage(); }));
        return false;
    }

    private async Task BuildReleasesAsync()
    {
        App.RecordDiagnosticStage("releases:build-start");
        var currentVersion = typeof(MainWindow).Assembly.GetName().Version?.ToString(3) ?? "неизвестна";
        var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var selectedChannel = await localStore.GetSettingAsync("updates:channel") ?? "Stable";
        if (selectedChannel is not ("Stable" or "Beta" or "Alpha")) selectedChannel = "Stable";
        App.RecordDiagnosticStage("releases:channel-loaded");
        Card("ASTAT Releases", $"Текущая версия настольного приложения: {currentVersion}. Для проверки обновлений выбран канал: {LocalizeReleaseChannel(selectedChannel)}. Загрузка проверяет размер и SHA-256 по HTTPS-манифесту. Проверка RSA-подписи доступна после настройки доверенного ключа издателя; пока ключ не настроен, автоматическая установка отключена.");
        body.Children.Add(Button("Проверить обновления", () => { page = "Releases"; RenderPage(); }));
        try
        {
            var releases = await api.GetPublicReleasesAsync();
            App.RecordDiagnosticStage("releases:api-loaded");
            if (releases.Count == 0) Card("Нет опубликованных записей API", "Сервер не вернул историю релизов. Проверю отдельный HTTPS-манифест сайта, если он доступен.");
            ReleasePackageManifest? websitePackage = null;
            Uri? downloadRoot = null;
            try
            {
                if (!Uri.TryCreate(vm.ApiUrl, UriKind.Absolute, out var apiUri) || apiUri.Scheme != Uri.UriSchemeHttps ||
                    !(apiUri.IdnHost.Equals("astatradon.online", StringComparison.OrdinalIgnoreCase) || apiUri.IdnHost.Equals("api.astatradon.online", StringComparison.OrdinalIgnoreCase) || apiUri.IsLoopback))
                    throw new InvalidOperationException("Манифест релизов загружается только с официального HTTPS-хоста.");
                downloadRoot = apiUri.IsLoopback ? new Uri(apiUri, "download/") : new Uri("https://astatradon.online/download/");
                websitePackage = await ReleaseDownloader.GetManifestAsync(downloadRoot);
                App.RecordDiagnosticStage("releases:manifest-loaded");
            }
            catch (Exception ex) { Card("Манифест загрузки недоступен", Explain(ex)); }

            if (websitePackage is not null && downloadRoot is not null)
            {
                var matchingApiRelease = releases.Any(release =>
                    release.TryGetProperty("version", out var version) && string.Equals(version.GetString()?.TrimStart('v', 'V'), websitePackage.Version.TrimStart('v', 'V'), StringComparison.OrdinalIgnoreCase) &&
                    release.TryGetProperty("channel", out var channel) && string.Equals(channel.GetString(), websitePackage.Channel, StringComparison.Ordinal) &&
                    release.TryGetProperty("sha256", out var hash) && string.Equals(hash.GetString(), websitePackage.Sha256, StringComparison.OrdinalIgnoreCase) &&
                    release.TryGetProperty("sizeBytes", out var size) && size.TryGetInt64(out var bytes) && bytes == websitePackage.Size);
                var selectedChannelMatches = string.Equals(websitePackage.Channel, selectedChannel, StringComparison.Ordinal);
                Card("Текущий публичный пакет", $"{websitePackage.Version} · {LocalizeReleaseChannel(websitePackage.Channel)} · {websitePackage.Size / 1048576d:F1} MiB\nSHA-256: {websitePackage.Sha256}\n{(matchingApiRelease ? "Каталог API и сайт совпадают." : "Каталог API и манифест сайта расходятся.")} {(selectedChannelMatches ? "Канал соответствует выбору." : $"Выбран канал «{LocalizeReleaseChannel(selectedChannel)}»; пакет относится к другому каналу.")} Подпись издателя не проверяется; автоматической установки нет.");
                App.RecordDiagnosticStage("releases:manifest-card-built");
                if (matchingApiRelease && selectedChannelMatches)
                    AddReleaseDownloadControls(downloadRoot, websitePackage);
                else
                    Card("Загрузка недоступна", "Скачивание включается только при совпадении канала, версии, размера и SHA-256 в каталоге API и манифесте сайта.");
            }

            string? latestVersionLabel = null; Version? latestVersion = null;
            foreach (var release in releases)
            {
                if (!release.TryGetProperty("channel", out var channelNode) || channelNode.GetString() != selectedChannel || !release.TryGetProperty("version", out var versionNode) || versionNode.ValueKind != JsonValueKind.String) continue;
                var candidateName = versionNode.GetString(); var normalized = candidateName?.TrimStart('v', 'V');
                if (Version.TryParse(normalized, out var candidateVersion) && (latestVersion is null || candidateVersion > latestVersion)) { latestVersion = candidateVersion; latestVersionLabel = candidateName; }
            }
            var updateAvailable = Version.TryParse(currentVersion, out var current) && latestVersion is not null && latestVersion.CompareTo(current) > 0;
            var displayChannel = LocalizeReleaseChannel(selectedChannel);
            Card(updateAvailable ? $"Доступно обновление · {displayChannel}" : "Проверка завершена", updateAvailable ? $"Опубликована версия {latestVersionLabel}. Канал: {displayChannel}. Скачайте её и сверьте SHA-256 перед заменой приложения." : latestVersionLabel is null ? $"В выбранном канале «{displayChannel}» пока нет версий." : $"Установленная версия {currentVersion}; последняя версия канала «{displayChannel}»: {latestVersionLabel}.");
            foreach (var release in releases)
            {
                static string Read(JsonElement item, string key) => item.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                var version = Read(release, "version"); var channel = Read(release, "channel"); var title = Read(release, "title"); var notes = Read(release, "notes"); var hash = Read(release, "sha256"); var minOs = Read(release, "minOs");
                if (!string.Equals(channel, selectedChannel, StringComparison.Ordinal)) continue;
                long expectedSize = -1;
                var hasSize = release.TryGetProperty("sizeBytes", out var bytes) && bytes.TryGetInt64(out expectedSize) && expectedSize >= 0;
                var size = hasSize ? $"{expectedSize / 1048576d:F1} MiB" : "размер недоступен";
                var date = "дата не указана";
                if (release.TryGetProperty("publishedAt", out var published) && published.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(published.GetString(), out var parsed)) date = parsed.ToLocalTime().ToString("g");
                Card($"{LocalizeReleaseChannel(channel)} · {version} · {title}", $"{notes}\nWindows · {minOs} · {size}\nОпубликовано: {date}\nSHA-256: {hash}");
                if (release.TryGetProperty("downloadUrl", out var download) && download.ValueKind == JsonValueKind.String && Uri.TryCreate(download.GetString(), UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.IdnHost.Equals("astatradon.online", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(uri.UserInfo))
                {
                    var releaseUri = uri;
                    body.Children.Add(Button($"Открыть источник загрузки · {releaseUri.IdnHost}", async () => await Windows.System.Launcher.LaunchUriAsync(releaseUri)));
                }
                body.Children.Add(Button("Проверить SHA-256 загруженного файла", async () =>
                {
                    if (hash.Length != 64 || !hash.All(Uri.IsHexDigit))
                    {
                        Card("Проверка невозможна", $"Для выпуска {version} сервер не опубликовал корректную SHA-256.");
                        return;
                    }

                    var picker = new FileOpenPicker();
                    picker.FileTypeFilter.Add("*");
                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                    var selectedFile = await picker.PickSingleFileAsync();
                    if (selectedFile is null) return;

                    try
                    {
                        var info = new FileInfo(selectedFile.Path);
                        if (hasSize && info.Length != expectedSize)
                        {
                            Card("Размер не совпадает", $"Файл: {info.Length:N0} байт · опубликовано: {expectedSize:N0} байт. SHA-256 не проверена.");
                            return;
                        }

                        await using var stream = new FileStream(selectedFile.Path, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
                        var actualHash = Convert.ToHexString(await SHA256.HashDataAsync(stream));
                        var matches = CryptographicOperations.FixedTimeEquals(Convert.FromHexString(actualHash), Convert.FromHexString(hash));
                        Card(matches ? "SHA-256 совпадает" : "SHA-256 не совпадает", $"Выпуск {version} · {selectedFile.Name}\nВычислено: {actualHash}\nОпубликовано: {hash.ToUpperInvariant()}\nСовпадение хеша подтверждает целостность относительно каталога релизов; без настроенного доверенного ключа подпись издателя не подтверждена.");
                    }
                    catch (Exception ex)
                    {
                        Card("Не удалось проверить файл", Explain(ex));
                    }
                }));
            }
            App.RecordDiagnosticStage("releases:cards-built");
        }
        catch (Exception ex) { Card("Каталог релизов недоступен", Explain(ex)); }
    }

    private void AddReleaseDownloadControls(Uri downloadRoot, ReleasePackageManifest manifest)
    {
        var progress = new ProgressBar { Minimum = 0, Maximum = 100, Value = 0, Visibility = Visibility.Collapsed, Height = 8 };
        var progressText = new TextBlock { Foreground = Brush(UiTokens.TextMuted), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
        Button? start = null;
        Button? cancel = null;
        start = Button("Скачать и проверить пакет", async () =>
        {
            if (releaseDownloadCts is not null) return;
            var cancellation = new CancellationTokenSource();
            releaseDownloadCts = cancellation;
            start!.IsEnabled = false;
            cancel!.IsEnabled = true;
            progress.Visibility = Visibility.Visible;
            progressText.Visibility = Visibility.Visible;
            progressText.Text = "Подготовка загрузки…";
            var finished = false;
            try
            {
                var directory = GetReleaseDownloadDirectory();
                var reporter = new Progress<ReleaseDownloadProgress>(snapshot => DispatcherQueue.TryEnqueue(() =>
                {
                    if (finished) return;
                    progress.Value = snapshot.Percentage;
                    progressText.Text = $"{snapshot.Percentage:F0}% · {snapshot.BytesReceived:N0} / {snapshot.TotalBytes:N0} байт · часть {snapshot.PartNumber}/{snapshot.PartCount}";
                }));
                var savedPath = await ReleaseDownloader.DownloadAndVerifyAsync(downloadRoot, manifest, directory, reporter, cancellation.Token);
                finished = true;
                progress.Value = 100;
                progressText.Text = $"SHA-256 совпадает. Сохранено: {Path.GetFileName(savedPath)}. Подпись не проверена; пакет не установлен.";
                status.Text = "Пакет загружен и проверен по SHA-256; установите его вручную после проверки источника.";
            }
            catch (OperationCanceledException) { finished = true; progressText.Text = "Загрузка отменена; временный файл удалён."; }
            catch (Exception ex) { finished = true; progressText.Text = "Загрузка или проверка не выполнена: " + Explain(ex); }
            finally
            {
                releaseDownloadCts = null;
                cancel!.IsEnabled = false;
                start!.IsEnabled = true;
                cancellation.Dispose();
            }
        });
        cancel = Button("Отменить загрузку", () => releaseDownloadCts?.Cancel());
        cancel.IsEnabled = false;
        var openFolder = Button("Открыть папку загрузок", () =>
        {
            var directory = GetReleaseDownloadDirectory();
            Directory.CreateDirectory(directory);
            Process.Start(new ProcessStartInfo { FileName = directory, UseShellExecute = true });
        });
        body.Children.Add(progress);
        body.Children.Add(progressText);
        body.Children.Add(start);
        body.Children.Add(cancel);
        body.Children.Add(openFolder);
    }

    private static string GetReleaseDownloadDirectory()
    {
        var knownFolder = new Guid("374DE290-123F-4565-9164-39C4925E467B");
        var result = SHGetKnownFolderPath(ref knownFolder, 0, IntPtr.Zero, out var pathPointer);
        if (result < 0) Marshal.ThrowExceptionForHR(result);
        try
        {
            var downloads = Marshal.PtrToStringUni(pathPointer);
            if (string.IsNullOrWhiteSpace(downloads)) throw new IOException("Windows не вернул путь к папке загрузок.");
            return Path.Combine(downloads, "AstatRadon");
        }
        finally { if (pathPointer != IntPtr.Zero) Marshal.FreeCoTaskMem(pathPointer); }
    }

    [DllImport("shell32.dll", PreserveSig = true)]
    private static extern int SHGetKnownFolderPath(ref Guid rfid, uint dwFlags, IntPtr hToken, out IntPtr ppszPath);

    private async Task BuildRoadmapAsync()
    {
        Card("ASTAT Roadmap", "Опубликованные этапы общей платформы. Состояние загружается из той же серверной части, что и сайт.");
        body.Children.Add(Button("Обновить", () => { page = "Roadmap"; RenderPage(); }));
        try
        {
            var rows = await api.GetRoadmapAsync();
            if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() == 0)
            {
                Card("Пунктов пока нет", "Сервер не опубликовал элементы дорожной карты.");
                return;
            }
            foreach (var item in rows.EnumerateArray())
            {
                static string Read(JsonElement row, string key) => row.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                var title = Read(item, "title");
                var description = Read(item, "description");
                var status = Read(item, "status");
                var category = Read(item, "category");
                var priority = Read(item, "priority");
                var updated = item.TryGetProperty("updatedAt", out var date) && date.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(date.GetString(), out var parsed)
                    ? parsed.ToLocalTime().ToString("g") : "дата обновления недоступна";
                Card($"{title} · {RoadmapDisplayText.Status(status)}", $"{RoadmapDisplayText.Category(category)} · Приоритет: {RoadmapDisplayText.Priority(priority)} · Обновлено: {updated}\n{description}");
            }
        }
        catch (Exception ex) { Card("Roadmap временно недоступен", Explain(ex)); }
    }

    private async Task BuildIntelligenceMapAsync()
    {
        Card("ASTAT Intelligence Map", "Общие CVE и IOC поступают из NIST NVD, CISA KEV и настроенных серверных источников. Геометки разрешены только по проверенной записи RDAP после отдельного согласия.");

        var providerState = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 12) };
        body.Children.Add(providerState);
        try
        {
            var providers = await api.GetIntelligenceProvidersAsync();
            if (providers.TryGetProperty("providers", out var providerRows) && providerRows.ValueKind == JsonValueKind.Array)
            {
                var states = providerRows.EnumerateArray().Select(x =>
                {
                    var id = x.TryGetProperty("id", out var name) ? name.GetString() ?? "Источник" : "Источник";
                    var state = x.TryGetProperty("state", out var statusNode) ? statusNode.GetString() ?? "unknown" : "unknown";
                    return $"{id}: {ToolAvailabilityDisplayText.Label(state)}";
                });
                providerState.Text = string.Join("   ·   ", states);
            }
            else providerState.Text = "Сервер не перечислил доступность threat feeds.";
        }
        catch (Exception ex) { providerState.Text = "Статус IOC-источников недоступен: " + Safe(ex.Message); }

        var cveQuery = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Идентификатор CVE или ключевые слова", MaxLength = 120, Width = 320 };
        var sourceFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 170, PlaceholderText = "Источник" };
        foreach (var value in new[] { "Все источники", "NIST NVD", "CISA KEV" }) sourceFilter.Items.Add(value);
        sourceFilter.SelectedIndex = 0;
        var severityFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 160, PlaceholderText = "Критичность" };
        severityFilter.Items.Add(new ComboBoxItem { Content = "Все уровни", Tag = "all" });
        foreach (var value in new[] { "Critical", "High", "Medium", "Low", "Unknown" }) severityFilter.Items.Add(new ComboBoxItem { Content = CommunityDisplayText.Severity(value), Tag = value });
        severityFilter.SelectedIndex = 0;
        var cveStatus = new TextBlock { Foreground = Brush(UiTokens.TextCaption), TextWrapping = TextWrapping.Wrap };
        var cveRows = new List<(string Source, JsonElement Data)>();
        string nvdUpdated = "";
        string kevUpdated = "";
        var cveCards = new StackPanel { Spacing = 6 };
        var cveControls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        void RenderCveCards()
        {
            cveCards.Children.Clear();
            var selectedSource = sourceFilter.SelectedItem?.ToString() ?? "Все источники";
            var selectedSeverity = (severityFilter.SelectedItem as ComboBoxItem)?.Tag as string ?? "all";
            var visible = cveRows.Where(row => selectedSource == "Все источники" || row.Source == selectedSource)
                .Where(row =>
                {
                    var severity = row.Data.TryGetProperty("severity", out var node) && node.ValueKind == JsonValueKind.String ? node.GetString() ?? "Unknown" : "Unknown";
                    return selectedSeverity == "all" || StringComparer.OrdinalIgnoreCase.Equals(severity, selectedSeverity);
                }).Take(12).ToArray();
            if (visible.Length == 0) cveCards.Children.Add(new TextBlock { Text = "Нет публичных записей для выбранных фильтров.", Foreground = Brush(UiTokens.TextSecondary) });
            foreach (var row in visible)
            {
                string Read(string key) => row.Data.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                var score = row.Data.TryGetProperty("score", out var scoreNode) && scoreNode.ValueKind == JsonValueKind.Number ? scoreNode.ToString() : "";
                var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(14), Spacing = 5 };
                var severity = Read("severity");
                card.Children.Add(new TextBlock { Text = $"{Read("id")} · {row.Source} · {CommunityDisplayText.Severity(severity.Length == 0 ? "Unknown" : severity)}{(score.Length == 0 ? "" : " · CVSS " + score)}", Foreground = Brush(UiTokens.AccentBright), FontSize = 16 });
                card.Children.Add(new TextBlock { Text = Read("description").Length == 0 ? Read("vulnerability") : Read("description"), Foreground = Brush(UiTokens.TextBody), TextWrapping = TextWrapping.Wrap });
                var date = Read("published");
                card.Children.Add(new TextBlock { Text = date.Length == 0 ? "Дата не указана" : date, Foreground = Brush(UiTokens.TextCaption), FontSize = 12 });
                var sourceLink = row.Source == "NIST NVD" ? Read("url") : row.Source == "CISA KEV" ? "https://www.cisa.gov/known-exploited-vulnerabilities-catalog" : "";
                if (Uri.TryCreate(sourceLink, UriKind.Absolute, out var sourceUri) && sourceUri.Scheme == Uri.UriSchemeHttps &&
                    (sourceUri.IdnHost.Equals("nvd.nist.gov", StringComparison.OrdinalIgnoreCase) || sourceUri.IdnHost.Equals("www.cisa.gov", StringComparison.OrdinalIgnoreCase)))
                {
                    var safeSourceUri = sourceUri;
                    card.Children.Add(Button("Открыть первоисточник", () => _ = Windows.System.Launcher.LaunchUriAsync(safeSourceUri)));
                }
                cveCards.Children.Add(card);
            }
        }
        var refreshCves = new Button { Content = "Загрузить CVE / KEV", Background = Brush(UiTokens.SurfaceRaised), Foreground = Brush(UiTokens.TextHigh), BorderBrush = Brush(UiTokens.BorderLegacy), Padding = new Thickness(11, 7, 11, 7) };
        async Task LoadCvesAsync()
        {
            cveStatus.Text = "Запрос NIST NVD и CISA KEV…";
            cveRows.Clear();
            try
            {
                var nvd = await api.GetCveFeedAsync(cveQuery.Text);
                nvdUpdated = nvd.TryGetProperty("updatedAt", out var nvdDate) ? nvdDate.GetString() ?? "" : "";
                if (nvd.TryGetProperty("results", out var nvdRows) && nvdRows.ValueKind == JsonValueKind.Array)
                    cveRows.AddRange(nvdRows.EnumerateArray().Select(x => ("NIST NVD", x.Clone())));
            }
            catch (Exception ex) { cveStatus.Text = "NIST NVD недоступен: " + Safe(ex.Message); }
            try
            {
                var kev = await api.GetKevFeedAsync(cveQuery.Text);
                kevUpdated = kev.TryGetProperty("updatedAt", out var kevDate) ? kevDate.GetString() ?? "" : "";
                if (kev.TryGetProperty("results", out var kevRows) && kevRows.ValueKind == JsonValueKind.Array)
                    cveRows.AddRange(kevRows.EnumerateArray().Select(x => ("CISA KEV", x.Clone())));
            }
            catch (Exception ex) { cveStatus.Text += (cveStatus.Text.Length == 0 ? "" : "\n") + "CISA KEV недоступен: " + Safe(ex.Message); }

            RenderCveCards();
            if (cveRows.Count > 0) cveStatus.Text = $"Получено записей: {cveRows.Count} · NVD: {nvdUpdated} · CISA: {kevUpdated} · серверное кеширование.";
        }
        cveControls.Children.Add(cveQuery); cveControls.Children.Add(refreshCves); cveControls.Children.Add(sourceFilter); cveControls.Children.Add(severityFilter);
        body.Children.Add(new TextBlock { Text = "Публичные CVE", FontSize = 21, Foreground = Brush(UiTokens.TextPrimary), Margin = new Thickness(0, 14, 0, 5) });
        body.Children.Add(cveControls); body.Children.Add(cveStatus); body.Children.Add(cveCards);
        refreshCves.Click += (_, _) => _ = Run(LoadCvesAsync);
        sourceFilter.SelectionChanged += (_, _) => RenderCveCards();
        severityFilter.SelectionChanged += (_, _) => RenderCveCards();
        _ = LoadCvesAsync();

        var iocProvider = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 200 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(iocProvider, "Провайдер для проверки IOC");
        iocProvider.Items.Add("URLhaus"); iocProvider.Items.Add("ThreatFox"); iocProvider.SelectedIndex = 0;
        var iocInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Публичный URL, SHA-256 или точный IOC", MaxLength = 2048, Width = 340 };
        var iocTypeFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 180, PlaceholderText = "Тип угрозы" };
        iocTypeFilter.Items.Add("Все типы угрозы"); iocTypeFilter.SelectedIndex = 0;
        var iocConsent = new CheckBox { Content = "Согласен отправить этот IOC выбранному внешнему источнику", Foreground = Brush(UiTokens.WarningBright) };
        var iocResult = new TextBlock { Foreground = Brush(UiTokens.TextBody), TextWrapping = TextWrapping.Wrap };
        var iocRows = new List<JsonElement>();
        var iocCards = new StackPanel { Spacing = 6 };
        void RenderIocRows()
        {
            iocCards.Children.Clear();
            var selectedType = iocTypeFilter.SelectedItem?.ToString() ?? "Все типы угрозы";
            var visibleRows = iocRows.Where(row =>
            {
                var value = row.TryGetProperty("threatType", out var threat) && threat.ValueKind == JsonValueKind.String ? threat.GetString() : null;
                value ??= row.TryGetProperty("iocType", out var kind) && kind.ValueKind == JsonValueKind.String ? kind.GetString() : null;
                return selectedType == "Все типы угрозы" || StringComparer.OrdinalIgnoreCase.Equals(selectedType, value);
            }).Take(12);
            foreach (var row in visibleRows)
            {
                var fields = new[] { "ioc", "iocType", "threatType", "malware", "confidence", "firstSeen", "lastSeen", "reference" }
                    .Where(key => row.TryGetProperty(key, out var value) && value.ValueKind is JsonValueKind.String or JsonValueKind.Number)
                    .Select(key => $"{key}: {row.GetProperty(key).ToString()}");
                iocCards.Children.Add(new Border { Background = Brush(UiTokens.Surface), Padding = new Thickness(12), Child = new TextBlock { Text = string.Join("\n", fields), Foreground = Brush(UiTokens.TextBody), TextWrapping = TextWrapping.Wrap } });
            }
            if (iocRows.Count > 0 && iocCards.Children.Count == 0) iocCards.Children.Add(new TextBlock { Text = "Совпадений для выбранного типа нет.", Foreground = Brush(UiTokens.TextSecondary) });
        }
        body.Children.Add(new TextBlock { Text = "Проверка IOC", FontSize = 21, Foreground = Brush(UiTokens.TextPrimary), Margin = new Thickness(0, 18, 0, 5) });
        var iocControls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        iocControls.Children.Add(iocProvider); iocControls.Children.Add(iocInput); iocControls.Children.Add(iocTypeFilter); iocControls.Children.Add(Button("Искать", async () =>
        {
            if (iocConsent.IsChecked != true) { iocResult.Text = "Для отправки IOC сначала отметьте согласие."; return; }
            if (string.IsNullOrWhiteSpace(iocInput.Text)) { iocResult.Text = "Введите один публичный индикатор."; return; }
            iocResult.Text = "Отправка указанного IOC выбранному провайдеру…";
            iocRows.Clear(); iocCards.Children.Clear(); iocTypeFilter.Items.Clear(); iocTypeFilter.Items.Add("Все типы угрозы"); iocTypeFilter.SelectedIndex = 0;
            try
            {
                var provider = iocProvider.SelectedItem?.ToString();
                var response = provider == "ThreatFox" ? await api.LookupThreatFoxAsync(iocInput.Text.Trim()) : await api.LookupUrlhausAsync(iocInput.Text.Trim());
                var source = response.TryGetProperty("source", out var src) ? src.GetString() ?? provider ?? "IOC" : provider ?? "IOC";
                var state = response.TryGetProperty("state", out var stateNode) ? stateNode.GetString() ?? "unknown" : "unknown";
                var message = response.TryGetProperty("message", out var messageNode) ? messageNode.GetString() : null;
                if (response.TryGetProperty("results", out var results) && results.ValueKind == JsonValueKind.Array)
                {
                    iocRows.AddRange(results.EnumerateArray().Take(30).Select(item => item.Clone()));
                    var types = iocRows.Select(row => row.TryGetProperty("threatType", out var threat) && threat.ValueKind == JsonValueKind.String ? threat.GetString() : null)
                        .Concat(iocRows.Select(row => row.TryGetProperty("iocType", out var kind) && kind.ValueKind == JsonValueKind.String ? kind.GetString() : null))
                        .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value, StringComparer.OrdinalIgnoreCase);
                    foreach (var type in types) iocTypeFilter.Items.Add(type);
                    iocTypeFilter.SelectedIndex = 0;
                    iocResult.Text = $"{source} · {state} · совпадений: {iocRows.Count}" + (message is null ? "" : "\n" + message);
                    RenderIocRows();
                }
                else
                {
                    var fields = new[] { "queryStatus", "urlStatus", "url", "host", "threat", "dateAdded", "payloadHash" }
                        .Where(key => response.TryGetProperty(key, out var value) && value.ValueKind is JsonValueKind.String or JsonValueKind.Number)
                        .Select(key => $"{key}: {response.GetProperty(key).ToString()}");
                    iocResult.Text = $"{source} · {state}" + (message is null ? "" : "\n" + message) + "\n" + string.Join("\n", fields.DefaultIfEmpty("Источник не вернул совпадение."));
                }
            }
            catch (Exception ex) { iocResult.Text = "Источник недоступен: " + Safe(ex.Message); }
            finally { iocConsent.IsChecked = false; }
        }));
        iocTypeFilter.SelectionChanged += (_, _) => RenderIocRows();
        body.Children.Add(iocControls); body.Children.Add(iocConsent); body.Children.Add(iocResult); body.Children.Add(iocCards);
        Card("Передача данных", "Только после отдельного согласия указанный IP отправляется в RDAP, а IOC — в выбранный ThreatFox или URLhaus. Ключи источников остаются на сервере. Не вводите частные данные.");

        var countryAddress = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Публичный глобальный IP-адрес", MaxLength = 64, Width = 320 };
        var countryConsent = new CheckBox { Content = "Согласен отправить этот IP в RDAP для определения страны регистрации", Foreground = Brush(UiTokens.WarningBright) };
        var countryStatus = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
        var countryDetail = new TextBlock { Foreground = Brush(UiTokens.TextBody), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 6) };
        var mapCanvas = new Canvas { Background = Brush(UiTokens.ContextSurface), Width = 900, Height = 420 };
        var mapImage = new Image { Width = 900, Height = 420, Stretch = Microsoft.UI.Xaml.Media.Stretch.Fill, Opacity = 0.82 };
        mapCanvas.Children.Add(mapImage);
        var mapFrame = new Border { BorderBrush = Brush(UiTokens.BorderSubtle), BorderThickness = new Thickness(1), Child = mapCanvas, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 8, 0, 10) };
        var geoControls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        geoControls.Children.Add(countryAddress); geoControls.Children.Add(Button("Определить страну", async () =>
        {
            if (countryConsent.IsChecked != true) { countryStatus.Text = "Сначала подтвердите передачу IP в RDAP."; return; }
            var rawAddress = countryAddress.Text.Trim();
            if (!IPAddress.TryParse(rawAddress.Trim('[', ']'), out _)) { countryStatus.Text = "Введите IP-адрес, не домен."; return; }
            countryStatus.Text = "Запрос авторитетного RDAP…"; mapCanvas.Children.Clear(); mapCanvas.Children.Add(mapImage); countryDetail.Text = "";
            try
            {
                var response = await api.LookupRegistrationCountryAsync(rawAddress);
                var state = response.TryGetProperty("state", out var stateNode) ? stateNode.GetString() : null;
                if (state != "ready")
                {
                    countryStatus.Text = response.TryGetProperty("message", out var message) ? message.GetString() ?? "RDAP не вернул страну." : "RDAP не вернул страну.";
                    countryConsent.IsChecked = false;
                    return;
                }
                var code = response.TryGetProperty("countryCode", out var codeNode) ? codeNode.GetString() ?? "" : "";
                var sourceUrl = response.TryGetProperty("sourceUrl", out var sourceNode) ? sourceNode.GetString() ?? "" : "";
                if (!System.Text.RegularExpressions.Regex.IsMatch(code, "^[A-Z]{2}$", RegexOptions.CultureInvariant) || !Uri.TryCreate(sourceUrl, UriKind.Absolute, out var sourceUri) || sourceUri.Scheme != Uri.UriSchemeHttps)
                    throw new InvalidDataException("Ответ RDAP не содержит допустимый код страны и HTTPS источник.");
                var labelsPath = Path.Combine(AppContext.BaseDirectory, "Intelligence", "world-country-labels.json");
                using var labels = JsonDocument.Parse(await File.ReadAllTextAsync(labelsPath));
                if (!labels.RootElement.TryGetProperty("points", out var points) || points.ValueKind != JsonValueKind.Array || points.GetArrayLength() > 300)
                    throw new InvalidDataException("Файл координат Natural Earth имеет неверный формат.");
                var country = points.EnumerateArray().FirstOrDefault(x => x.TryGetProperty("code", out var c) && c.GetString() == code);
                if (country.ValueKind != JsonValueKind.Object || !country.TryGetProperty("longitude", out var lonNode) || !lonNode.TryGetDouble(out var longitude) || !country.TryGetProperty("latitude", out var latNode) || !latNode.TryGetDouble(out var latitude))
                {
                    countryStatus.Text = $"RDAP сообщил {code}, но для страны нет точки Natural Earth. Маркер не добавлен.";
                    countryConsent.IsChecked = false;
                    return;
                }
                var name = country.TryGetProperty("name", out var nameNode) ? nameNode.GetString() ?? code : code;
                var marker = new Ellipse { Width = 15, Height = 15, Fill = Brush(UiTokens.AccentDeep), Stroke = Brush(UiTokens.MapMarker), StrokeThickness = 2 };
                Canvas.SetLeft(marker, Math.Clamp((longitude + 180) / 360 * mapCanvas.Width - 7.5, 0, mapCanvas.Width - 15));
                Canvas.SetTop(marker, Math.Clamp((90 - latitude) / 180 * mapCanvas.Height - 7.5, 0, mapCanvas.Height - 15));
                mapCanvas.Children.Add(marker);
                var label = new Border { Background = Brush(UiTokens.MapLabelSurface), Padding = new Thickness(5, 2, 5, 2), Child = new TextBlock { Text = name, Foreground = Brush(UiTokens.MapMarker) } };
                Canvas.SetLeft(label, Math.Clamp((longitude + 180) / 360 * mapCanvas.Width + 9, 0, mapCanvas.Width - 140));
                Canvas.SetTop(label, Math.Clamp((90 - latitude) / 180 * mapCanvas.Height - 12, 0, mapCanvas.Height - 24));
                mapCanvas.Children.Add(label);
                countryStatus.Text = $"RDAP · {code} · страна регистрации диапазона";
                countryDetail.Text = $"{response.GetProperty("address").GetString()} зарегистрирован в {name}. Точка Natural Earth служит справочным ориентиром, а не точной геолокацией узла или пользователя. Источник RDAP: {sourceUri.AbsoluteUri}";
                countryConsent.IsChecked = false;
            }
            catch (Exception ex) { countryStatus.Text = "RDAP недоступен: " + Safe(ex.Message); countryConsent.IsChecked = false; }
        }));
        body.Children.Add(new TextBlock { Text = "Страна регистрации IP · RDAP", FontSize = 21, Foreground = Brush(UiTokens.TextPrimary), Margin = new Thickness(0, 18, 0, 5) });
        body.Children.Add(geoControls); body.Children.Add(countryConsent); body.Children.Add(countryStatus); body.Children.Add(countryDetail); body.Children.Add(mapFrame);
        try
        {
            var mapPath = Path.Combine(AppContext.BaseDirectory, "Intelligence", "world-map.svg");
            var file = await StorageFile.GetFileFromPathAsync(mapPath);
            using var stream = await file.OpenReadAsync();
            var svg = new SvgImageSource();
            await svg.SetSourceAsync(stream);
            mapImage.Source = svg;
        }
        catch (Exception ex) { countryStatus.Text = "Основа карты не загрузилась: " + Safe(ex.Message); }
    }

    private async Task BuildSystemStatusAsync()
    {
        Card("Состояние системы ASTAT", "Актуальные измерения сервера. Технические работы отражают запланированное обслуживание; сведения о недоступности всегда отображаются.");
        body.Children.Add(Button("Обновить", () => { page = "System Status"; RenderPage(); }));
        try
        {
            var response = await api.GetPublicSystemHealthAsync();
            var checkedAt = response.TryGetProperty("checkedAt", out var checkedNode) && checkedNode.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(checkedNode.GetString(), out var checkedDate)
                ? checkedDate.ToLocalTime().ToString("g") : "время проверки недоступно";
            Card("Последний снимок", checkedAt);
            if (!response.TryGetProperty("components", out var components) || components.ValueKind != JsonValueKind.Array || components.GetArrayLength() == 0)
            {
                Card("Компоненты не перечислены", "Health API не вернул измерения.");
                return;
            }
            foreach (var component in components.EnumerateArray())
            {
                static string Read(JsonElement row, string key) => row.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                var name = Read(component, "name");
                var state = Read(component, "status");
                var message = Read(component, "message");
                var color = state switch
                {
                    "Operational" => UiTokens.Success,
                    "Maintenance" => UiTokens.WarningSoft,
                    "Degraded" => UiTokens.AccentBright,
                    "Outage" => "#FF4D5E",
                    _ => "#9999AA"
                };
                var panel = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(16), Spacing = 7, Margin = new Thickness(0, 5, 0, 8) };
                panel.Children.Add(new TextBlock { Text = $"{HealthDisplayText.Component(name)} · {HealthDisplayText.Status(state)}", FontSize = 17, Foreground = Brush(color) });
                panel.Children.Add(new TextBlock { Text = string.IsNullOrWhiteSpace(message) ? "Подробности не опубликованы." : message, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextBody) });
                body.Children.Add(panel);
            }

            Card("Сохранённая история", "Последние сохранённые измерения за 7 дней. Это выборка проверок, не расчёт uptime.");
            try
            {
                var history = await api.GetPublicSystemHealthHistoryAsync(7);
                if (!history.TryGetProperty("samples", out var samples) || samples.ValueKind != JsonValueKind.Array || samples.GetArrayLength() == 0)
                {
                    Card("История накапливается", "За выбранный период сервер ещё не сохранил измерения.");
                    return;
                }
                var entries = samples.EnumerateArray()
                    .Where(x => x.TryGetProperty("component", out var componentName) && componentName.ValueKind == JsonValueKind.String &&
                                x.TryGetProperty("status", out var sampleState) && sampleState.ValueKind == JsonValueKind.String &&
                                x.TryGetProperty("checkedAt", out var sampleDate) && sampleDate.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(sampleDate.GetString(), out _))
                    .Select(x => new
                    {
                        Component = x.GetProperty("component").GetString()!,
                        State = x.GetProperty("status").GetString()!,
                        At = DateTimeOffset.Parse(x.GetProperty("checkedAt").GetString()!)
                    })
                    .GroupBy(x => x.Component, StringComparer.Ordinal)
                    .OrderBy(x => x.Key, StringComparer.Ordinal);
                foreach (var componentHistory in entries)
                {
                    var lines = componentHistory.OrderByDescending(x => x.At).Take(5)
                        .Select(x => $"{x.At.ToLocalTime():g} · {HealthDisplayText.Status(x.State)}");
                    Card(HealthDisplayText.Component(componentHistory.Key), string.Join("\n", lines));
                }
            }
            catch (Exception ex) { Card("История проверок недоступна", Explain(ex)); }
        }
        catch (Exception ex) { Card("Статус платформы недоступен", Explain(ex)); }
    }

    private void BuildPlans()
    {
        Card("Тарифы ASTAT", vm.HasProfileAccount
            ? $"Текущий план аккаунта: {vm.AccountPlan}. План получен из подтверждённого профиля на сервере."
            : "Войдите, чтобы получить текущий план аккаунта с сервера.");
        Card("Платёжная система", "В текущем API нет подключённого каталога тарифов или обработки платежей. Поэтому здесь не показываются вымышленные цены и не предлагается неработающая оплата.");
        Card("Доступ аккаунта", vm.HasProfileAccount
            ? $"{vm.UserName} · административная роль: {vm.ProfileRoleName}. Возможности ниже вычислены сервером и могут не зависеть от тарифа."
            : "Гостевой режим. Войдите, чтобы увидеть фактические возможности аккаунта.");
        if (vm.HasProfileAccount)
        {
            var permissions = new StackPanel { Spacing = 6, Background = Brush(UiTokens.Surface), Padding = new Thickness(14) };
            foreach (var capability in new[]
            {
                ("Управление пользователями", vm.CanManageUsers),
                ("Управление ролями", vm.CanManageRoles),
                ("Профессиональные статусы", vm.CanManageProfessionalStatuses),
                ("Модерация сообщества", vm.CanModerateCommunity),
                ("Техническая поддержка", vm.CanManageSupport),
                ("Просмотр журнала аудита", vm.CanViewAuditLogs)
            })
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                row.Children.Add(new TextBlock { Text = capability.Item2 ? "●" : "○", Foreground = Brush(capability.Item2 ? UiTokens.SuccessBright : UiTokens.MutedText) });
                row.Children.Add(new TextBlock { Text = capability.Item1, Foreground = Brush(UiTokens.Text) });
                row.Children.Add(new TextBlock { Text = capability.Item2 ? "Доступно" : "Не выдано", Foreground = Brush(capability.Item2 ? UiTokens.SuccessBright : UiTokens.MutedText) });
                permissions.Children.Add(row);
            }
            body.Children.Add(permissions);
        }
    }

    private async Task BuildInvestigationsAsync()
    {
        var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        Card("Локальная область исследований", "Кейсы и заметки остаются на устройстве. Новые копии Evidence Vault шифруются Windows DPAPI и доступны только текущему профилю Windows. Файлы хранятся отдельно от SQLite-резервной копии; сохраните их отдельно. Ранее сохранённые незашифрованные копии остаются на месте и проверяются как раньше.");
        var search = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Поиск по локальным кейсам и заметкам", Text = pendingInvestigationSearch ?? "" };
        pendingInvestigationSearch = null;
        var list = new StackPanel { Spacing = 8 };
        body.Children.Add(search);
        var actions = new StackPanel { Spacing = 8, Margin = new Thickness(0, 8, 0, 12) };
        var primaryActions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        primaryActions.Children.Add(Button("＋ Новый кейс", async () => await EditLocalNoteAsync("Case · ", null)));
        primaryActions.Children.Add(Button("＋ Исследовательская заметка", async () => await EditLocalNoteAsync("Research · ", null)));
        primaryActions.Children.Add(Button("Связи в заметках", async () => await BuildLocalLinkGraphAsync(store)));
        actions.Children.Add(primaryActions);
        var secondaryActions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        secondaryActions.Children.Add(Button("Лента событий", async () => await BuildLocalTimelineAsync(store)));
        secondaryActions.Children.Add(Button("Сущности", async () => await BuildLocalEntityManagerAsync(store)));
        secondaryActions.Children.Add(Button("＋ Добавить доказательство", async () =>
        {
            string? destination = null;
            var noteSaved = false;
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add("*");
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var selected = await picker.PickSingleFileAsync();
                if (selected is null) return;
                var file = new FileInfo(selected.Path);
                if (file.Length > AstatRadon.Infrastructure.Persistence.EvidenceVaultStore.MaxEvidenceBytes) { status.Text = "Доказательство больше лимита локального хранилища: 100 МиБ."; return; }
                var vault = Path.Combine(App.DataDirectory, "EvidenceVault");
                Directory.CreateDirectory(vault);
                destination = Path.Combine(vault, Guid.NewGuid().ToString("N") + ".arve");
                var storedEvidence = await AstatRadon.Infrastructure.Persistence.EvidenceVaultStore.SaveEncryptedCopyAsync(selected.Path, destination);
                var note = new Note(Guid.NewGuid().ToString("N"), "Evidence · " + file.Name,
                    $"SHA-256: {storedEvidence.Sha256}\nРазмер: {storedEvidence.Size} байт\nШифрование: Windows DPAPI · текущий профиль\nДобавлено (UTC): {DateTimeOffset.UtcNow:O}\nЛокальная копия: {destination}\nДоступ привязан к профилю Windows; файл не включается в SQLite-резервную копию.\n\nИсходный файл не изменялся.", false, false, DateTimeOffset.UtcNow, "Evidence");
                await store.SaveNoteAsync(note);
                noteSaved = true;
                status.Text = "Доказательство зашифровано DPAPI и сохранено локально; SHA-256 рассчитан по исходным байтам.";
                await Refresh();
            }
            catch (Exception ex)
            {
                if (!noteSaved && destination is not null && File.Exists(destination))
                    try { File.Delete(destination); } catch { }
                status.Text = "Не удалось зашифровать или сохранить доказательство: " + Explain(ex);
            }
        }));
        actions.Children.Add(secondaryActions);
        body.Children.Add(actions);

        body.Children.Add(list);

        async Task Refresh()
        {
            if (page != "Investigations") return;
            list.Children.Clear();
            var notes = await store.SearchNotesAsync(search.Text);
            foreach (var note in notes)
            {
                var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(14), Spacing = 7 };
                card.Children.Add(new TextBlock { Text = LocalNoteDisplayText.Title(note.Title), FontSize = 17, Foreground = Brush(UiTokens.AccentBright) });
                if (note.Kind == "Case") card.Children.Add(new TextBlock { Text = $"Кейс · {note.Status switch { "Active" => "В работе", "On Hold" => "Приостановлен", "Closed" => "Закрыт", _ => "Открыт" }} · приоритет {note.Priority switch { "Low" => "Низкий", "High" => "Высокий", "Critical" => "Критический", _ => "Обычный" }}", Foreground = Brush(note.Priority == "Critical" ? "#EF4444" : note.Priority == "High" ? UiTokens.Warning : UiTokens.MutedText), FontSize = 12 });
                if (!string.IsNullOrWhiteSpace(note.Tags)) card.Children.Add(new TextBlock { Text = "Теги · " + note.Tags, Foreground = Brush(UiTokens.Info), FontSize = 12 });
                card.Children.Add(new TextBlock { Text = note.Content, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextBody), MaxHeight = 110 });
                card.Children.Add(new TextBlock { Text = $"Локально · обновлено {note.UpdatedAt.ToLocalTime():g} · SHA-256 можно посчитать в Arsenal", Foreground = Brush(UiTokens.MutedLegacy), FontSize = 12 });
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                row.Children.Add(Button("Экспорт отчёта…", async () =>
                {
                    var displayTitle = LocalNoteDisplayText.Title(note.Title);
                    var picker = new FileSavePicker { SuggestedFileName = string.Concat(displayTitle.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Trim().TrimEnd('.') };
                    if (string.IsNullOrWhiteSpace(picker.SuggestedFileName)) picker.SuggestedFileName = "astatradon-case-report";
                    picker.FileTypeChoices.Add("Текстовый отчёт", [".txt"]);
                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                    var file = await picker.PickSaveFileAsync();
                    if (file is null) return;
                    var report = $"ASTATRADON · ЛОКАЛЬНЫЙ ОТЧЁТ\nТип: {LocalNoteDisplayText.Kind(note.Kind)}\nНазвание: {displayTitle}\nСтатус: {LocalNoteDisplayText.Status(note.Status)}\nПриоритет: {LocalNoteDisplayText.Priority(note.Priority)}\nТеги: {note.Tags}\nОбновлено: {note.UpdatedAt:O}\n\nСодержание\n{note.Content}\n\nЭкспорт создан на устройстве; синхронизации с сервером нет.\n";
                    await FileIO.WriteTextAsync(file, report);
                    status.Text = "Локальный отчёт сохранён.";
                }));
                row.Children.Add(Button("Редактировать", async () => await EditLocalNoteAsync("", note)));
                row.Children.Add(Button("Удалить", async () =>
                {
                    var confirmation = note.Kind == "Evidence"
                        ? $"{LocalNoteDisplayText.Title(note.Title)}\n\nБудет удалена только запись с контрольной суммой. Зашифрованная копия останется в локальном Evidence Vault, чтобы случайно не потерять данные."
                        : LocalNoteDisplayText.Title(note.Title);
                    var ok = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Удалить локальную запись?", Content = confirmation, PrimaryButtonText = "Удалить запись", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot }.ShowAsync();
                    if (ok == ContentDialogResult.Primary) { await store.DeleteNoteAsync(note.Id); await Refresh(); }
                }));
                card.Children.Add(row); list.Children.Add(card);
            }
            if (list.Children.Count == 0) list.Children.Add(new TextBlock { Text = "Пока нет локальных кейсов и заметок.", Foreground = Brush(UiTokens.TextSubtle) });
        }
        search.TextChanged += (_, _) => _ = Run(Refresh);
        await Refresh();

        async Task EditLocalNoteAsync(string prefix, Note? existing)
        {
            var title = await Prompt(existing is null ? "Название локального кейса" : "Название записи", existing?.Title ?? prefix);
            if (string.IsNullOrWhiteSpace(title)) return;
            var content = await Prompt("Содержание и исследовательские заметки", existing?.Content);
            if (content is null) return;
            var isCase = existing?.Kind == "Case" || (existing is null && prefix == "Case · ");
            var kind = isCase ? "Case" : existing?.Kind ?? "Note";
            var caseStatus = existing?.Status switch { "Active" => "В работе", "On Hold" => "Приостановлен", "Closed" => "Закрыт", "Open" => "Открыт", _ => "Открыт" };
            var casePriority = existing?.Priority switch { "Low" => "Низкий", "High" => "Высокий", "Critical" => "Критический", "Normal" => "Обычный", _ => "Обычный" };
            if (isCase)
            {
                caseStatus = await Prompt("Статус кейса: Открыт / В работе / Приостановлен / Закрыт", caseStatus);
                if (caseStatus is null) return;
                casePriority = await Prompt("Приоритет: Низкий / Обычный / Высокий / Критический", casePriority);
                if (casePriority is null) return;
                if (caseStatus is not ("Открыт" or "В работе" or "Приостановлен" or "Закрыт")) { status.Text = "Выберите один из предложенных статусов кейса."; return; }
                if (casePriority is not ("Низкий" or "Обычный" or "Высокий" or "Критический")) { status.Text = "Выберите один из предложенных приоритетов."; return; }
            }
            var tags = await Prompt("Теги через запятую (необязательно)", existing?.Tags);
            if (tags is null) return;
            tags = string.Join(", ", tags.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.OrdinalIgnoreCase).Take(20));
            var storedStatus = isCase ? caseStatus switch { "В работе" => "Active", "Приостановлен" => "On Hold", "Закрыт" => "Closed", _ => "Open" } : existing?.Status ?? "Open";
            var storedPriority = isCase ? casePriority switch { "Низкий" => "Low", "Высокий" => "High", "Критический" => "Critical", _ => "Normal" } : existing?.Priority ?? "Normal";
            var updated = new Note(existing?.Id ?? Guid.NewGuid().ToString("N"), title.Trim(), content, existing?.Pinned ?? false, existing?.Favorite ?? false, DateTimeOffset.UtcNow, kind, storedStatus, storedPriority, tags);
            await store.SaveNoteAsync(updated);
            await Refresh();
            status.Text = "Запись сохранена локально на устройстве";
        }
    }

    private async Task BuildLocalLinkGraphAsync(AstatRadon.Infrastructure.Persistence.LocalStore store)
    {
        body.Children.Clear();
        body.Children.Add(new TextBlock { Text = "Локальный граф связей", FontSize = 28, Foreground = Brush(UiTokens.TextPrimary) });
        Card("Источники", "Связи строятся только из URL и CVE ID, явно записанных в локальных кейсах и заметках. Данные не отправляются в сеть; найденная связь не означает причинность.");
        var notes = await store.SearchNotesAsync();
        var links = new SortedDictionary<string, List<Note>>(StringComparer.OrdinalIgnoreCase);
        var pattern = new Regex(@"https?://[^\s<>""']+|\bCVE-\d{4}-\d{4,}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
        foreach (var note in notes)
        {
            foreach (Match match in pattern.Matches(note.Title + "\n" + note.Content))
            {
                var indicator = match.Value.TrimEnd('.', ',', ';', ')', ']', '}');
                if (indicator.Length > 512) continue;
                if (!links.TryGetValue(indicator, out var relatedNotes)) links[indicator] = relatedNotes = [];
                if (!relatedNotes.Any(existing => existing.Id == note.Id)) relatedNotes.Add(note);
            }
        }
        if (links.Count == 0)
        {
            Card("Пока нет узлов", "Добавьте URL или идентификатор CVE в локальную заметку, чтобы увидеть связи.");
            body.Children.Add(Button("К кейсам и заметкам", () => { page = "Investigations"; RenderPage(); }));
            return;
        }
        var visibleLinks = links.Take(30).ToArray();
        var visibleNotes = visibleLinks.SelectMany(x => x.Value).DistinctBy(n => n.Id).Take(30).ToArray();
        var noteIndex = visibleNotes.Select((note, index) => (note.Id, index)).ToDictionary(x => x.Id, x => x.index, StringComparer.Ordinal);
        var graphWidth = 1080d;
        var graphHeight = Math.Max(440d, Math.Max(visibleNotes.Length, visibleLinks.Length) * 72d + 32d);
        var graphCanvas = new Canvas { Background = Brush(UiTokens.Rail), Width = graphWidth, Height = graphHeight };
        void DrawGraph(double scale)
        {
            graphCanvas.Children.Clear();
            graphCanvas.Width = graphWidth * scale;
            graphCanvas.Height = graphHeight * scale;
            const double noteX = 28, indicatorX = 650, nodeWidth = 395, nodeHeight = 48, rowGap = 72;
            for (var indicatorIndex = 0; indicatorIndex < visibleLinks.Length; indicatorIndex++)
            {
                foreach (var note in visibleLinks[indicatorIndex].Value)
                {
                    if (!noteIndex.TryGetValue(note.Id, out var index)) continue;
                    var edge = new Line
                    {
                        X1 = (noteX + nodeWidth) * scale,
                        Y1 = (index * rowGap + nodeHeight / 2) * scale,
                        X2 = indicatorX * scale,
                        Y2 = (indicatorIndex * rowGap + nodeHeight / 2) * scale,
                        Stroke = Brush(UiTokens.MapStroke), StrokeThickness = Math.Max(1, scale), Opacity = 0.75
                    };
                    graphCanvas.Children.Add(edge);
                }
            }
            for (var index = 0; index < visibleNotes.Length; index++)
            {
                var note = visibleNotes[index];
                var node = new Border
                {
                    Width = nodeWidth * scale, Height = nodeHeight * scale, Padding = new Thickness(10 * scale, 6 * scale, 10 * scale, 6 * scale),
                    Background = Brush(UiTokens.ForumCard), BorderBrush = Brush(UiTokens.ForumBorder), BorderThickness = new Thickness(1),
                    Child = new TextBlock { Text = LocalNoteDisplayText.Title(note.Title), Foreground = Brush(UiTokens.TextPrimary), TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, FontSize = 13 * scale }
                };
                Canvas.SetLeft(node, noteX * scale); Canvas.SetTop(node, (index * rowGap) * scale); graphCanvas.Children.Add(node);
            }
            for (var index = 0; index < visibleLinks.Length; index++)
            {
                var indicator = visibleLinks[index].Key;
                var node = new Border
                {
                    Width = nodeWidth * scale, Height = nodeHeight * scale, Padding = new Thickness(10 * scale, 6 * scale, 10 * scale, 6 * scale),
                    Background = Brush(UiTokens.AccentCard), BorderBrush = Brush(UiTokens.Accent), BorderThickness = new Thickness(1),
                    Child = new TextBlock { Text = indicator, Foreground = Brush(UiTokens.AccentHover), TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, FontSize = 13 * scale }
                };
                Canvas.SetLeft(node, indicatorX * scale); Canvas.SetTop(node, (index * rowGap) * scale); graphCanvas.Children.Add(node);
            }
        }
        var zoom = new Slider { Minimum = 0.7, Maximum = 1.6, Value = 1, Width = 220, StepFrequency = 0.1 };
        var graphHeader = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Margin = new Thickness(0, 4, 0, 8) };
        graphHeader.Children.Add(new TextBlock { Text = $"{visibleNotes.Length} записей · {visibleLinks.Length} URL/CVE узлов", Foreground = Brush(UiTokens.TextMutedSecondary), VerticalAlignment = VerticalAlignment.Center });
        graphHeader.Children.Add(new TextBlock { Text = "Масштаб", Foreground = Brush(UiTokens.TextMutedSecondary), VerticalAlignment = VerticalAlignment.Center }); graphHeader.Children.Add(zoom);
        body.Children.Add(graphHeader);
        var graphScroll = new ScrollViewer { HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 620, Content = graphCanvas };
        body.Children.Add(graphScroll);
        DrawGraph(zoom.Value);
        zoom.ValueChanged += (_, args) => DrawGraph(args.NewValue);
        if (links.Count > visibleLinks.Length || links.Values.SelectMany(x => x).Select(n => n.Id).Distinct(StringComparer.Ordinal).Count() > visibleNotes.Length)
            Card("Ограниченный обзор", "В текущем представлении показаны до 30 URL/CVE и до 30 локальных записей. Сами записи не изменены.");
        body.Children.Add(Button("К кейсам и заметкам", () => { page = "Investigations"; RenderPage(); }));
    }

    private async Task ShowCaptureGraphAsync(CaptureGraph graph)
    {
        body.Children.Clear();
        body.Children.Add(new TextBlock { Text = "SPECTRE · граф соединений", FontSize = 28, Foreground = Brush(UiTokens.TextPrimary) });
        Card("Предоставленный захват", "Направление соединений указано в списке под графом. Показаны до 20 наиболее частых связей; координаты служат только для отображения.");
        var graphView = new StackPanel { Spacing = 8 };
        var selection = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.TextPrimary), BorderBrush = Brush(UiTokens.CardBorder), Header = "Показать связи узла", MinWidth = 240 };
        selection.Items.Add("Все узлы");
        foreach (var node in graph.Nodes) selection.Items.Add(node.Endpoint);
        selection.SelectedIndex = 0;
        var protocolFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.TextPrimary), BorderBrush = Brush(UiTokens.CardBorder), Header = "Протокол", MinWidth = 160 };
        protocolFilter.Items.Add("Все протоколы");
        foreach (var protocol in graph.Edges.Select(e => e.Protocol).Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase))
            protocolFilter.Items.Add(protocol);
        protocolFilter.SelectedIndex = 0;
        var filters = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
        filters.Children.Add(selection); filters.Children.Add(protocolFilter);
        body.Children.Add(filters);
        body.Children.Add(graphView);
        void DrawGraph(int selected)
        {
            graphView.Children.Clear();
            var canvas = new Canvas { Width = 900, Height = Math.Max(100, 40 + Math.Ceiling(graph.Nodes.Count / 4.0) * 64), Background = Brush(UiTokens.Rail) };
            var protocol = protocolFilter.SelectedIndex > 0 ? protocolFilter.SelectedItem as string : null;
            var edges = CaptureConnectionGraph.Filter(graph, selected < 0 ? null : selected, protocol);
            foreach (var edge in edges)
            {
                var a = graph.Nodes[edge.SourceIndex]; var b = graph.Nodes[edge.DestinationIndex];
                canvas.Children.Add(new Line { X1 = a.X + 100, Y1 = a.Y + 20, X2 = b.X + 100, Y2 = b.Y + 20,
                    Stroke = Brush(UiTokens.Accent), StrokeThickness = Math.Min(5, 1 + Math.Log10(edge.Packets)), Opacity = 0.65 });
            }
            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                var node = graph.Nodes[i];
                var box = new Border { Width = 200, Height = 40, Background = Brush(UiTokens.ForumCard), BorderBrush = Brush(i == selected ? UiTokens.Accent : UiTokens.ForumBorder),
                    BorderThickness = new Thickness(i == selected ? 2 : 1), Child = new TextBlock { Text = node.Endpoint, Foreground = Brush(UiTokens.TextPrimary), TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center } };
                Canvas.SetLeft(box, node.X); Canvas.SetTop(box, node.Y); canvas.Children.Add(box);
            }
            graphView.Children.Add(new ScrollViewer { Content = canvas, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 620 });
            if (edges.Count == 0) graphView.Children.Add(new TextBlock { Text = "Связей для выбранных фильтров нет.", Foreground = Brush(UiTokens.TextSecondary) });
            foreach (var edge in edges)
                graphView.Children.Add(new TextBlock { Text = $"{graph.Nodes[edge.SourceIndex].Endpoint} → {graph.Nodes[edge.DestinationIndex].Endpoint} · {edge.Protocol} · {edge.Packets} пак.", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
        }
        selection.SelectionChanged += (_, _) => DrawGraph(selection.SelectedIndex - 1);
        protocolFilter.SelectionChanged += (_, _) => DrawGraph(selection.SelectedIndex - 1);
        DrawGraph(-1);
        body.Children.Add(Button("Экспортировать граф JSON", async () =>
        {
            try
            {
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-spectre-graph" };
                picker.FileTypeChoices.Add("JSON файл", [".json"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var destination = await picker.PickSaveFileAsync();
                if (destination is null) return;
                var json = JsonSerializer.Serialize(new
                {
                    format = "astatradon-spectre-graph-v1",
                    exportedAtUtc = DateTimeOffset.UtcNow,
                    nodes = graph.Nodes,
                    edges = graph.Edges,
                    limitation = "До 20 наиболее частых направленных связей из сводки. Координаты условны. Пакеты не доказывают принадлежность узла."
                }, new JsonSerializerOptions { WriteIndented = true });
                await FileIO.WriteTextAsync(destination, json);
            }
            catch (Exception ex) { body.Children.Add(new TextBlock { Text = "Ошибка экспорта: " + Explain(ex), TextWrapping = TextWrapping.Wrap }); }
        }));
        body.Children.Add(Button("Вернуться в Arsenal", () => { page = "Arsenal"; RenderPage(); }));
    }

    private async Task BuildLocalTimelineAsync(AstatRadon.Infrastructure.Persistence.LocalStore store)
    {
        body.Children.Clear();
        body.Children.Add(new TextBlock { Text = "Локальная лента событий", FontSize = 28, Foreground = Brush(UiTokens.TextPrimary) });
        Card("Временные метки", "Лента содержит даты, введённые вами вручную. Время изменения заметки не выдаётся за время события. Данные не покидают устройство.");
        body.Children.Add(Button("＋ Добавить событие", async () =>
        {
            var rawDate = await Prompt("Дата и время события (ISO 8601)", DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz"));
            if (rawDate is null) return;
            if (!DateTimeOffset.TryParse(rawDate, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeLocal, out var eventTime))
            { status.Text = "Не удалось распознать дату. Укажите ISO 8601, например 2026-11-29T14:30:00+01:00."; return; }
            var summary = await Prompt("Название события");
            if (string.IsNullOrWhiteSpace(summary)) return;
            var details = await Prompt("Описание или ссылка на источник (необязательно)");
            await store.SaveNoteAsync(new Note(Guid.NewGuid().ToString("N"), $"Timeline · {eventTime:O} · {summary.Trim()}", details ?? "", false, false, DateTimeOffset.UtcNow));
            await BuildLocalTimelineAsync(store);
            status.Text = "Событие сохранено локально с введённой временной меткой.";
        }));
        body.Children.Add(Button("Импортировать временную шкалу JSON", async () =>
        {
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add(".json");
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSingleFileAsync();
                if (file is null) return;
                using var stream = await file.OpenStreamForReadAsync();
                using var buffer = new MemoryStream();
                var chunk = new byte[8192];
                int read;
                while ((read = await stream.ReadAsync(chunk)) > 0)
                {
                    if (buffer.Length + read > ForensicTimelineImport.MaximumBytes) throw new ArgumentException("JSON превышает 1 МиБ.");
                    buffer.Write(chunk, 0, read);
                }
                var parsed = ForensicTimelineImport.Parse(buffer.ToArray());
                var existing = new List<ImportedTimelineEvent>();
                foreach (var note in await store.SearchNotesAsync("Timeline · "))
                {
                    var parts = note.Title.Split(" · ", 3, StringSplitOptions.TrimEntries);
                    if (parts.Length == 3 && DateTimeOffset.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.RoundtripKind, out var time))
                        existing.Add(new(time, parts[2], note.Content, note.UpdatedAt));
                }
                var imported = ForensicTimelineImport.NewEvents(parsed, existing);
                if (imported.Count == 0) { status.Text = "Все события уже присутствуют в локальной шкале."; return; }
                var reviewed = new List<ImportedTimelineEvent>(existing);
                var previewLines = new List<string>();
                foreach (var item in imported)
                {
                    var conflict = ForensicTimelineImport.HasConflictingDetails(item, reviewed);
                    previewLines.Add($"{(conflict ? "⚠ Различаются сведения · " : "")}{item.EventTime:O} · {item.Summary}\n{item.Details}");
                    reviewed.Add(item);
                }
                var preview = new ScrollViewer { MaxHeight = 300, Content = new TextBlock
                {
                    Text = string.Join("\n\n", previewLines),
                    TextWrapping = TextWrapping.Wrap
                }};
                var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = $"Импорт событий · {imported.Count}", Content = preview,
                    PrimaryButtonText = "Сохранить локально", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                var notes = imported.Select(item => new Note(Guid.NewGuid().ToString("N"),
                    $"Timeline · {item.EventTime:O} · {item.Summary}", item.Details, false, false, item.NoteSavedAtUtc ?? DateTimeOffset.UtcNow)).ToArray();
                await store.SaveNewNotesAsync(notes);
                await BuildLocalTimelineAsync(store);
                status.Text = $"Импортировано событий: {imported.Count}. Даты и источники требуют проверки.";
            }
            catch (Exception ex) { status.Text = "Не удалось импортировать шкалу: " + Explain(ex); }
        }));
        var events = new List<(DateTimeOffset Time, Note Note)>();
        foreach (var note in await store.SearchNotesAsync("Timeline · "))
        {
            var parts = note.Title.Split(" · ", 3, StringSplitOptions.TrimEntries);
            if (parts.Length == 3 && DateTimeOffset.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out var at)) events.Add((at, note));
        }
        body.Children.Add(Button("Экспортировать временную шкалу JSON", async () =>
        {
            try
            {
                var report = ForensicTimelineImport.Export(events.Select(x => new ImportedTimelineEvent(
                    x.Time, x.Note.Title.Split(" · ", 3, StringSplitOptions.TrimEntries)[2], x.Note.Content, x.Note.UpdatedAt)), DateTimeOffset.UtcNow);
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-forensic-timeline" };
                picker.FileTypeChoices.Add("JSON файл", [".json"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var destination = await picker.PickSaveFileAsync();
                if (destination is null) return;
                await FileIO.WriteTextAsync(destination, report);
                status.Text = "Временная шкала сохранена локально. Время событий и источники введены исследователем и не подтверждены независимо.";
            }
            catch (Exception ex) { status.Text = "Не удалось экспортировать временную шкалу: " + Explain(ex); }
        }));
        body.Children.Add(Button("Экспортировать временную шкалу CSV", async () =>
        {
            try
            {
                var report = ForensicTimelineImport.ExportCsv(events.Select(x => new ImportedTimelineEvent(
                    x.Time, x.Note.Title.Split(" · ", 3, StringSplitOptions.TrimEntries)[2], x.Note.Content, x.Note.UpdatedAt)));
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-forensic-timeline" };
                picker.FileTypeChoices.Add("CSV файл", [".csv"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var destination = await picker.PickSaveFileAsync();
                if (destination is null) return;
                await FileIO.WriteTextAsync(destination, report);
                status.Text = "CSV сохранён локально. Время приведено к UTC; источники введены исследователем.";
            }
            catch (Exception ex) { status.Text = "Не удалось экспортировать CSV: " + Explain(ex); }
        }));
        if (events.Count == 0) Card("Событий пока нет", "Добавьте событие с датой, полученной из вашего источника.");
        foreach (var (at, note) in events.OrderByDescending(x => x.Time))
        {
            var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(12), Spacing = 5, Margin = new Thickness(0, 3, 0, 3) };
            card.Children.Add(new TextBlock { Text = at.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss zzz"), Foreground = Brush(UiTokens.AccentBright) });
            card.Children.Add(new TextBlock { Text = note.Title.Split(" · ", 3)[2], Foreground = Brush(UiTokens.TextPrimary), FontSize = 17 });
            if (!string.IsNullOrWhiteSpace(note.Content)) card.Children.Add(new TextBlock { Text = note.Content, Foreground = Brush(UiTokens.ForumText), TextWrapping = TextWrapping.Wrap });
            body.Children.Add(card);
        }
        body.Children.Add(Button("К кейсам и заметкам", () => { page = "Investigations"; RenderPage(); }));
    }

    private async Task BuildLocalEntityManagerAsync(AstatRadon.Infrastructure.Persistence.LocalStore store)
    {
        body.Children.Clear();
        body.Children.Add(new TextBlock { Text = "Локальный менеджер сущностей", FontSize = 28, Foreground = Brush(UiTokens.TextPrimary) });
        Card("Приватность", "Сущности — введённые вами исследовательские заметки. Они хранятся только в локальном SQLite; скрытого сбора и сетевой синхронизации нет.");
        body.Children.Add(Button("＋ Добавить сущность", async () =>
        {
            var kind = await Prompt("Тип сущности (например, домен, организация, узел)", "Индикатор");
            if (string.IsNullOrWhiteSpace(kind)) return;
            var name = await Prompt("Имя или публичный идентификатор сущности");
            if (string.IsNullOrWhiteSpace(name)) return;
            var details = await Prompt("Источник и контекст (необязательно)");
            await store.SaveNoteAsync(new Note(Guid.NewGuid().ToString("N"), $"Entity · {kind.Trim()} · {name.Trim()}", details ?? "", false, false, DateTimeOffset.UtcNow));
            await BuildLocalEntityManagerAsync(store);
            status.Text = "Сущность сохранена только локально.";
        }));
        var entities = (await store.SearchNotesAsync("Entity · ")).Where(n => n.Title.StartsWith("Entity · ", StringComparison.OrdinalIgnoreCase)).OrderBy(n => n.Title, StringComparer.OrdinalIgnoreCase).ToArray();
        if (entities.Length == 0) Card("Сущностей пока нет", "Добавьте домен, публичный идентификатор или другую сущность и укажите источник в заметке.");
        foreach (var entity in entities)
        {
            var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(12), Spacing = 6, Margin = new Thickness(0, 3, 0, 3) };
            card.Children.Add(new TextBlock { Text = LocalNoteDisplayText.Title(entity.Title), Foreground = Brush(UiTokens.AccentBright), FontSize = 17, TextWrapping = TextWrapping.Wrap });
            if (!string.IsNullOrWhiteSpace(entity.Content)) card.Children.Add(new TextBlock { Text = entity.Content, Foreground = Brush(UiTokens.ForumText), TextWrapping = TextWrapping.Wrap });
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            row.Children.Add(Button("Изменить", async () =>
            {
                var title = await Prompt("Тип · имя сущности", entity.Title["Entity · ".Length..]);
                if (string.IsNullOrWhiteSpace(title)) return;
                var details = await Prompt("Источник и контекст", entity.Content);
                if (details is null) return;
                await store.SaveNoteAsync(entity with { Title = "Entity · " + title.Trim(), Content = details, UpdatedAt = DateTimeOffset.UtcNow });
                await BuildLocalEntityManagerAsync(store);
            }));
            row.Children.Add(Button("Удалить", async () =>
            {
                var answer = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Удалить локальную сущность?", Content = LocalNoteDisplayText.Title(entity.Title), PrimaryButtonText = "Удалить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot }.ShowAsync();
                if (answer == ContentDialogResult.Primary) { await store.DeleteNoteAsync(entity.Id); await BuildLocalEntityManagerAsync(store); }
            }));
            card.Children.Add(row); body.Children.Add(card);
        }
        body.Children.Add(Button("К кейсам и заметкам", () => { page = "Investigations"; RenderPage(); }));
    }

    private async Task BuildEvidenceVerificationAsync(AstatRadon.Infrastructure.Persistence.LocalStore store)
    {
        body.Children.Clear();
        body.Children.Add(new TextBlock { Text = "Проверка целостности Evidence Vault", FontSize = 28, Foreground = Brush(UiTokens.TextPrimary) });
        Card("Локальная проверка", "Новые копии расшифровываются потоково через Windows DPAPI только для пересчёта SHA-256. Старые незашифрованные копии тоже поддерживаются. Файлы за пределами каталога Evidence Vault не открываются.");
        var records = (await store.SearchNotesAsync("Evidence · ")).Where(n => n.Title.StartsWith("Evidence · ", StringComparison.OrdinalIgnoreCase)).ToArray();
        body.Children.Add(Button("Экспортировать манифест JSON…", async () =>
        {
            try
            {
                var manifest = new
                {
                    format = "astatradon-local-evidence-manifest-v1",
                    exportedAtUtc = DateTimeOffset.UtcNow,
                    entries = records.Select(record =>
                    {
                        var hash = Regex.Match(record.Content, "(?m)^SHA-256: ([A-Fa-f0-9]{64})$");
                        var size = Regex.Match(record.Content, "(?m)^Размер: ([0-9]+) байт$");
                        var added = Regex.Match(record.Content, "(?m)^Добавлено \\(UTC\\): (.+)$");
                        return new
                        {
                            recordId = record.Id,
                            name = record.Title["Evidence · ".Length..],
                            expectedSha256 = hash.Success ? hash.Groups[1].Value.ToUpperInvariant() : null,
                            recordedSizeBytes = size.Success && long.TryParse(size.Groups[1].Value, out var bytes) ? bytes : (long?)null,
                            recordedAtUtc = added.Success ? added.Groups[1].Value : null,
                            protection = record.Content.Contains("Windows DPAPI", StringComparison.Ordinal) ? "Windows DPAPI · current user" : "legacy or unspecified",
                            hasVaultCopyReference = Regex.IsMatch(record.Content, "(?m)^Локальная копия: ")
                        };
                    }).ToArray(),
                    limitation = "Это перечень метаданных, записанных при добавлении доказательств. Текущие файлы хранилища не открывались и не проверялись; происхождение и цепочка хранения не удостоверены цифровой подписью. Запустите отдельную проверку SHA-256."
                };
                var json = JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true });
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-evidence-manifest" };
                picker.FileTypeChoices.Add("JSON файл", [".json"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var destination = await picker.PickSaveFileAsync();
                if (destination is null) return;
                await FileIO.WriteTextAsync(destination, json);
                status.Text = $"Манифест сохранён · записей {records.Length}. Текущая целостность файлов в этом экспорте не проверялась.";
            }
            catch (Exception ex) { status.Text = "Не удалось экспортировать манифест: " + Explain(ex); }
        }));
        body.Children.Add(Button("Сравнить манифест с локальными записями…", async () =>
        {
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add(".json");
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSingleFileAsync();
                if (file is null) return;
                await using var stream = await file.OpenStreamForReadAsync();
                using var buffer = new MemoryStream();
                var chunk = new byte[8192];
                int read;
                while ((read = await stream.ReadAsync(chunk)) > 0)
                {
                    if (buffer.Length + read > AstatRadon.Core.Diagnostics.EvidenceManifest.MaximumBytes)
                        throw new InvalidDataException("Манифест превышает предел 8 МБ.");
                    buffer.Write(chunk, 0, read);
                }
                var previous = AstatRadon.Core.Diagnostics.EvidenceManifest.Parse(buffer.ToArray());
                var current = records.ToDictionary(record => record.Id, record =>
                {
                    var hash = Regex.Match(record.Content, "(?m)^SHA-256: ([A-Fa-f0-9]{64})$");
                    var size = Regex.Match(record.Content, "(?m)^Размер: ([0-9]+) байт$");
                    return new AstatRadon.Core.Diagnostics.EvidenceManifestEntry(record.Id, record.Title["Evidence · ".Length..],
                        hash.Success ? hash.Groups[1].Value.ToUpperInvariant() : null,
                        size.Success && long.TryParse(size.Groups[1].Value, out var bytes) ? bytes : null);
                });
                var changes = AstatRadon.Core.Diagnostics.EvidenceManifest.Compare(previous, current);
                var panel = new StackPanel { Spacing = 6 };
                panel.Children.Add(new TextBlock { Text = $"Изменений метаданных: {changes.Count}. Файлы не проверялись.", TextWrapping = TextWrapping.Wrap });
                foreach (var change in changes.Take(200))
                    panel.Children.Add(new TextBlock { Text = $"{change.RecordId} · {change.Description}", TextWrapping = TextWrapping.Wrap });
                if (changes.Count > 200) panel.Children.Add(new TextBlock { Text = $"Ещё изменений: {changes.Count - 200}." });
                await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Сравнение манифеста", Content = new ScrollViewer { Content = panel, MaxHeight = 480 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
            }
            catch (Exception ex) when (ex is IOException or JsonException or InvalidOperationException or FormatException or ArgumentException)
            { status.Text = "Не удалось сравнить манифест: " + Explain(ex); }
        }));
        string? batchReport = null;
        CancellationTokenSource? batchCancellation = null;
        var batchStatus = new TextBlock { Text = "Пакетная проверка не запускалась.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) };
        var exportBatch = Button("Экспортировать результат проверки…", async () =>
        {
            try
            {
                if (batchReport is null) return;
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-evidence-verification" };
                picker.FileTypeChoices.Add("JSON файл", [".json"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var destination = await picker.PickSaveFileAsync();
                if (destination is null) return;
                await FileIO.WriteTextAsync(destination, batchReport);
                status.Text = "Отчёт проверки сохранён.";
            }
            catch (Exception ex) { status.Text = "Не удалось сохранить отчёт: " + Explain(ex); }
        });
        body.Children.Add(Button("Проверить все копии SHA-256", async () =>
        {
            if (batchCancellation is not null) return;
            using var cancellation = new CancellationTokenSource();
            batchCancellation = cancellation;
            batchReport = null;
            try
            {
                var byId = records.ToDictionary(record => record.Id);
                var progress = new Progress<int>(count => batchStatus.Text = $"Проверено {count} из {records.Length}…");
                var results = await AstatRadon.Core.Diagnostics.EvidenceVerificationBatch.RunAsync(
                    records.Select(record => record.Id), async (id, token) => await VerifyEvidenceCopyAsync(byId[id], token), progress, cancellation.Token);
                var matched = results.Count(result => result.Match);
                batchReport = JsonSerializer.Serialize(new
                {
                    format = "astatradon-local-evidence-verification-v1",
                    exportedAtUtc = DateTimeOffset.UtcNow,
                    matched,
                    total = records.Length,
                    results,
                    limitation = "Проверка сравнивает содержимое с сохранённой суммой. Подлинность источника и время получения не удостоверены."
                }, new JsonSerializerOptions { WriteIndented = true });
                batchStatus.Text = $"Проверено {results.Count} · совпало {matched} · требуют внимания {results.Count - matched}.";
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                batchStatus.Text = "Проверка отменена. Полный отчёт не создан.";
            }
            finally { batchCancellation = null; }
        }));
        body.Children.Add(Button("Отменить пакетную проверку", () => { batchCancellation?.Cancel(); }));
        body.Children.Add(Button("Сравнить с предыдущим отчётом…", async () =>
        {
            if (batchReport is null) { status.Text = "Сначала выполните пакетную проверку."; return; }
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add(".json");
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSingleFileAsync();
                if (file is null) return;
                await using var stream = await file.OpenStreamForReadAsync();
                using var buffer = new MemoryStream();
                var chunk = new byte[8192];
                int read;
                while ((read = await stream.ReadAsync(chunk)) > 0)
                {
                    if (buffer.Length + read > AstatRadon.Core.Diagnostics.EvidenceVerificationReport.MaximumBytes)
                        throw new InvalidDataException("Отчёт превышает предел 8 МБ.");
                    buffer.Write(chunk, 0, read);
                }
                var previous = AstatRadon.Core.Diagnostics.EvidenceVerificationReport.Parse(buffer.ToArray());
                var current = AstatRadon.Core.Diagnostics.EvidenceVerificationReport.Parse(Encoding.UTF8.GetBytes(batchReport));
                var summary = AstatRadon.Core.Diagnostics.EvidenceVerificationReport.Compare(previous, current.Values.ToArray());
                var changes = AstatRadon.Core.Diagnostics.EvidenceVerificationReport.DescribeChanges(previous, current.Values.ToArray());
                var details = new StackPanel { Spacing = 6 };
                details.Children.Add(new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap });
                foreach (var change in changes.Take(200))
                    details.Children.Add(new TextBlock { Text = change, TextWrapping = TextWrapping.Wrap });
                if (changes.Count > 200) details.Children.Add(new TextBlock { Text = $"Ещё изменений: {changes.Count - 200}." });
                batchStatus.Text = summary;
                await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Изменения результатов проверки",
                    Content = new ScrollViewer { Content = details, MaxHeight = 480 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
            }
            catch (Exception ex) when (ex is IOException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
            { status.Text = "Не удалось сравнить отчёты: " + Explain(ex); }
        }));
        body.Children.Add(batchStatus);
        body.Children.Add(exportBatch);
        if (records.Length == 0) Card("Хранилище пусто", "Добавьте файл через Investigations → Добавить доказательство.");
        foreach (var record in records)
        {
            var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(12), Spacing = 6, Margin = new Thickness(0, 3, 0, 3) };
            card.Children.Add(new TextBlock { Text = record.Title, Foreground = Brush(UiTokens.AccentBright), FontSize = 17 });
            var result = new TextBlock { Text = "Проверка ещё не запускалась.", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
            card.Children.Add(result);
            card.Children.Add(Button("Проверить SHA-256", async () =>
            {
                result.Text = "Проверка…"; result.Foreground = Brush(UiTokens.TextSecondary);
                var verification = await VerifyEvidenceCopyAsync(record);
                result.Text = verification.Message;
                result.Foreground = Brush(verification.Match ? UiTokens.Success : UiTokens.ErrorSoft);
            }));
            body.Children.Add(card);
        }
        body.Children.Add(Button("К расследованиям", () => { page = "Investigations"; RenderPage(); }));
    }

    private static async Task<(bool Match, string Message)> VerifyEvidenceCopyAsync(Note record, CancellationToken cancellationToken = default)
    {
        var expectedMatch = Regex.Match(record.Content, "(?m)^SHA-256: ([A-Fa-f0-9]{64})$");
        var pathMatch = Regex.Match(record.Content, "(?m)^Локальная копия: (.+)$");
        if (!expectedMatch.Success || !pathMatch.Success) return (false, "Запись не содержит корректной контрольной суммы или пути.");
        var root = Path.GetFullPath(Path.Combine(App.DataDirectory, "EvidenceVault")) + Path.DirectorySeparatorChar;
        var path = Path.GetFullPath(pathMatch.Groups[1].Value.Trim());
        if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return (false, "Путь выходит за пределы локального Evidence Vault; файл не открывался.");
        if (!File.Exists(path)) return (false, "Локальная копия не найдена.");
        if (AstatRadon.Infrastructure.Persistence.EvidenceVaultStore.IsEncryptedCopy(path))
        {
            try
            {
                var encrypted = await AstatRadon.Infrastructure.Persistence.EvidenceVaultStore.VerifyEncryptedCopyAsync(path, expectedMatch.Groups[1].Value, cancellationToken);
                if (!encrypted.Match) return (false, $"НЕ СОВПАДАЕТ · ожидаемая SHA-256 {expectedMatch.Groups[1].Value.ToUpperInvariant()}, получено {encrypted.Sha256}");
                return (true, $"Совпадает · SHA-256 {encrypted.Sha256} · {encrypted.Size:N0} байт · DPAPI");
            }
            catch (CryptographicException) { return (false, "Не удалось расшифровать копию текущей учётной записью Windows или данные повреждены."); }
            catch (InvalidDataException ex) { return (false, "Зашифрованная копия повреждена: " + Safe(ex.Message)); }
            catch (IOException ex) { return (false, "Не удалось прочитать зашифрованную копию: " + Safe(ex.Message)); }
        }
        var info = new FileInfo(path);
        if (info.Length > 100L * 1024 * 1024) return (false, "Копия превышает допустимый размер проверки 100 МиБ.");
        await using var stream = File.OpenRead(path);
        var actual = await SHA256.HashDataAsync(stream, cancellationToken);
        var expected = Convert.FromHexString(expectedMatch.Groups[1].Value);
        var matches = CryptographicOperations.FixedTimeEquals(actual, expected);
        return matches
            ? (true, $"Совпадает · SHA-256 {Convert.ToHexString(actual)} · {info.Length:N0} байт")
            : (false, $"НЕ СОВПАДАЕТ · ожидалось {expectedMatch.Groups[1].Value.ToUpperInvariant()}, получено {Convert.ToHexString(actual)}");
    }

    private async Task BuildGitHubAsync()
    {
        try
        {
            var settings = await account.GetPlatformSettingsAsync();
            const string projectRepository = "https://github.com/AstatRadon/AstatRadon";
            var configuredUrl = settings?.OfficialGitHubUrl?.Trim();
            var url = string.IsNullOrWhiteSpace(configuredUrl) ? projectRepository : configuredUrl;
            Card("Официальный GitHub", string.IsNullOrWhiteSpace(configuredUrl)
                ? $"Ссылка не указана в настройках платформы. Репозиторий проекта: {projectRepository}"
                : url);
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps &&
                uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) && uri.IsDefaultPort &&
                string.IsNullOrEmpty(uri.UserInfo) && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment))
                body.Children.Add(Button("Открыть официальный GitHub", async () => await Windows.System.Launcher.LaunchUriAsync(uri)));
        }
        catch (Exception ex) { Card("GitHub недоступен", Explain(ex)); }
    }

    private void BuildGateway()
    {
        body.Children.Add(new Border { Height = 55 });
        body.Children.Add(new TextBlock { Text = "AstatRadon", FontSize = 44, FontWeight = Microsoft.UI.Text.FontWeights.Bold, Foreground = Brush(UiTokens.AccentDeep), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 16) });
        Card("ASTAT GATEWAY · ВХОД", "Войдите или создайте аккаунт. Имя пользователя закрепляется за ASTAT ID.");
        Card("Доверие устройства", "Автоматический вход по умолчанию отключён. Его можно отдельно включить в Настройки после входа: устройство подписывает одноразовый вызов, а ключ хранится через DPAPI. При включённом MFA приложение запросит свежий TOTP или одноразовый резервный код.");
        Card("Адрес API", vm.ApiUrl+"\nИспользуйте официальный astatradon.online. Вход отправляет электронную почту и пароль на указанный сервер.");
        body.Children.Add(Button("Настроить API адрес", async () =>
        {
            var value=await Prompt("HTTPS адрес API",vm.ApiUrl);
            if(value is null)return;
            try
            {
                if(!Uri.TryCreate(value.Trim(),UriKind.Absolute,out var parsed)||parsed.Scheme!="https"||!string.IsNullOrEmpty(parsed.UserInfo)||!string.IsNullOrEmpty(parsed.Query)||!string.IsNullOrEmpty(parsed.Fragment)||!(parsed.IdnHost.Equals("astatradon.online",StringComparison.OrdinalIgnoreCase)||parsed.IdnHost.Equals("api.astatradon.online",StringComparison.OrdinalIgnoreCase)||parsed.IsLoopback))
                    throw new ArgumentException("Разрешены только HTTPS astatradon.online, api.astatradon.online или localhost для разработки.");
                var normalizedApi = value.Trim();
                if ((parsed.IdnHost.Equals("astatradon.online", StringComparison.OrdinalIgnoreCase) || parsed.IdnHost.Equals("api.astatradon.online", StringComparison.OrdinalIgnoreCase)) && parsed.AbsolutePath.TrimEnd('/').Equals("/api", StringComparison.OrdinalIgnoreCase))
                    normalizedApi = parsed.GetLeftPart(UriPartial.Authority) + "/";
                account.Configure(normalizedApi);vm.ApiUrl=normalizedApi.TrimEnd('/')+"/";
                await App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>().SetSettingAsync("api",vm.ApiUrl);
                status.Text="API адрес сохранён на этом устройстве";RenderPage();
            }
            catch(Exception ex){status.Text="API адрес не изменён: "+Safe(ex.Message);}
        }));
        var modes = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 260, SelectedIndex = 0 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(modes, "Режим ASTAT Gateway");
        foreach (var mode in new[] { "Вход", "Регистрация", "Восстановление" }) modes.Items.Add(mode);
        body.Children.Add(modes);
        var username = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Имя пользователя" };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(username, "Имя пользователя");
        body.Children.Add(username);
        var email = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Электронная почта", Text = vm.Email };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(email, "Электронная почта");
        email.Loaded += (_, _) => DispatcherQueue.TryEnqueue(() =>
        {
            if (email.XamlRoot is not null && email.Visibility == Visibility.Visible)
                email.Focus(FocusState.Keyboard);
        });
        body.Children.Add(email);
        var password = new PasswordBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Пароль" };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(password, "Пароль");
        body.Children.Add(password);
        var visiblePassword = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Пароль", Visibility = Visibility.Collapsed };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(visiblePassword, "Пароль");
        body.Children.Add(visiblePassword);
        var showPassword = new CheckBox { Content = "Показать пароль", Foreground = Brush(UiTokens.TextBody) };
        body.Children.Add(showPassword);
        var passwordStrength = new TextBlock { Foreground = Brush(UiTokens.MutedText), Visibility = Visibility.Collapsed };
        body.Children.Add(passwordStrength);
        void UpdatePasswordStrength(string value)
        {
            if (string.IsNullOrEmpty(value)) { passwordStrength.Text = "Введите пароль для оценки его сложности."; return; }
            var score = (value.Length >= 12 ? 1 : 0)
                + (value.Any(char.IsLower) && value.Any(char.IsUpper) ? 1 : 0)
                + (value.Any(char.IsDigit) ? 1 : 0)
                + (value.Any(c => !char.IsLetterOrDigit(c)) ? 1 : 0);
            passwordStrength.Text = value.Length < 8 || score <= 1 ? "Сложность: низкая · используйте не менее 8 символов и сочетайте разные типы символов."
                : score < 3 ? "Сложность: средняя · добавьте длину и другие типы символов."
                : "Сложность: хорошая · оценка локальная и не гарантирует безопасность пароля.";
        }
        UpdatePasswordStrength(password.Password);
        password.PasswordChanged += (_, _) => { if (showPassword.IsChecked != true) UpdatePasswordStrength(password.Password); };
        visiblePassword.TextChanged += (_, _) => { if (showPassword.IsChecked == true) UpdatePasswordStrength(visiblePassword.Text); };
        showPassword.Checked += (_, _) => { visiblePassword.Text = password.Password; visiblePassword.Visibility = Visibility.Visible; password.Visibility = Visibility.Collapsed; UpdatePasswordStrength(visiblePassword.Text); };
        showPassword.Unchecked += (_, _) => { password.Password = visiblePassword.Text; password.Visibility = Visibility.Visible; visiblePassword.Visibility = Visibility.Collapsed; UpdatePasswordStrength(password.Password); };
        var confirm = new PasswordBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Повторите пароль" };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(confirm, "Повторите пароль");
        body.Children.Add(confirm);
        var terms = new CheckBox { Content = "Принимаю условия использования", Foreground = Brush(UiTokens.TextBody) };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(terms, "Согласие с условиями использования");
        body.Children.Add(terms);
        var privacy = new CheckBox { Content = "Принимаю политику конфиденциальности", Foreground = Brush(UiTokens.TextBody) };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(privacy, "Согласие с политикой конфиденциальности");
        body.Children.Add(privacy);
        body.Children.Add(Button("Открыть условия использования", async () => await Windows.System.Launcher.LaunchUriAsync(new Uri("https://astatradon.online/terms/"))));
        body.Children.Add(Button("Открыть политику конфиденциальности", async () => await Windows.System.Launcher.LaunchUriAsync(new Uri("https://astatradon.online/privacy/"))));
        body.Children.Add(Button("Проверить ограничение или подать апелляцию", async () => await Windows.System.Launcher.LaunchUriAsync(new Uri("https://astatradon.online/moderation-appeals/"))));
        var action = Button("Войти", async () =>
        {
            App.RecordDiagnosticStage("auth:desktop-submit");
            vm.Email = email.Text.Trim(); vm.UserName = username.Text.Trim();
            try
            {
                account.Configure(vm.ApiUrl);
                var enteredPassword = showPassword.IsChecked == true ? visiblePassword.Text : password.Password;
                if (modes.SelectedIndex == 1) await vm.RegisterAsync(enteredPassword, confirm.Password, terms.IsChecked == true, privacy.IsChecked == true);
                else if (modes.SelectedIndex == 2) await vm.ForgotCommand.ExecuteAsync(null);
                else await vm.LoginAsync(enteredPassword);
                App.RecordDiagnosticStage(vm.HasProfileAccount ? "auth:desktop-success" : "auth:desktop-rejected");
                if (vm.HasProfileAccount)
                {
                    await RefreshBlackOperationsAccessAsync();
                    guestMode = false;
                    status.Text = "Сессия аккаунта подключена";
                    page = "Обзор";
                    RenderPage();
                }
                else status.Text = vm.Status;
            }
            catch (Exception ex) { status.Text = Safe(ex.Message); }
        }); body.Children.Add(action);
        body.Children.Add(Button("Отправить письмо подтверждения повторно", async () =>
        {
            vm.Email = email.Text.Trim();
            try { await vm.ResendCommand.ExecuteAsync(null); status.Text = vm.Status; }
            catch (Exception ex) { status.Text = Safe(ex.Message); }
        }));
        body.Children.Add(Button("Продолжить как гость · локальные инструменты", () =>
        {
            guestMode = true;
            page = "Arsenal";
            status.Text = "Гостевой режим • локальные инструменты остаются на устройстве";
            RenderPage();
        }));
        AddMotionPreference();
        modes.SelectionChanged += (_, _) =>
        {
            var register = modes.SelectedIndex == 1; var reset = modes.SelectedIndex == 2;
            username.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            password.Visibility = reset || showPassword.IsChecked == true ? Visibility.Collapsed : Visibility.Visible;
            visiblePassword.Visibility = reset || showPassword.IsChecked != true ? Visibility.Collapsed : Visibility.Visible;
            showPassword.Visibility = reset ? Visibility.Collapsed : Visibility.Visible;
            passwordStrength.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            confirm.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            terms.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            privacy.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            foreach (var legalButton in body.Children.OfType<Button>().Where(button => button.Content?.ToString()?.StartsWith("Открыть ", StringComparison.Ordinal) == true))
                legalButton.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            var actionText = reset ? "Отправить письмо" : register ? "Зарегистрироваться" : "Войти";
            action.Content = actionText;
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(action, actionText);
        };
        username.Visibility = Visibility.Collapsed; confirm.Visibility = Visibility.Collapsed; terms.Visibility = Visibility.Collapsed; privacy.Visibility = Visibility.Collapsed;
        foreach (var legalButton in body.Children.OfType<Button>().Where(button => button.Content?.ToString()?.StartsWith("Открыть ", StringComparison.Ordinal) == true))
            legalButton.Visibility = Visibility.Collapsed;
    }

    private void CreateConstellation(Canvas canvas)
    {
        var random = new Random(86421);
        for (var i = 0; i < 58; i++)
        {
            var dot = new Ellipse { Width = i % 7 == 0 ? 4 : 2, Height = i % 7 == 0 ? 4 : 2, Fill = Brush(i % 4 == 0 ? "#FFFF4D0D" : "#FFD3294B") };
            constellationNodes.Add((dot, random.NextDouble(), random.NextDouble(), random.NextDouble() * Math.PI * 2));
        }
        for (var i = 0; i < constellationNodes.Count; i++)
            foreach (var j in new[] { i + 1, i + 6, i + 13 })
            {
                if (j >= constellationNodes.Count || random.NextDouble() > 0.48) continue;
                var line = new Line { Stroke = Brush(i % 3 == 0 ? "#24FF4D0D" : "#20D3294B"), StrokeThickness = 0.65, IsHitTestVisible = false };
                constellationLinks.Add((line, i, j)); canvas.Children.Add(line);
            }
        foreach (var node in constellationNodes) canvas.Children.Add(node.Dot);
        for (var x = 0; x < 32; x++)
        {
            var line = new Line { Stroke = Brush("#0DADB4C4"), StrokeThickness = 0.35, IsHitTestVisible = false };
            line.Tag = ("grid-v", x / 31d); canvas.Children.Insert(0, line);
        }
        for (var y = 0; y < 20; y++)
        {
            var line = new Line { Stroke = Brush("#0DADB4C4"), StrokeThickness = 0.35, IsHitTestVisible = false };
            line.Tag = ("grid-h", y / 19d); canvas.Children.Insert(0, line);
        }
    }

    private void RenderConstellation()
    {
        if (constellationCanvas is not { } canvas) return;
        var width = shellRoot?.ActualWidth ?? 0; var height = shellRoot?.ActualHeight ?? 0;
        if (width < 1 || height < 1) return;
        canvas.Width = width; canvas.Height = height;
        foreach (var line in canvas.Children.OfType<Line>().Where(x => x.Tag is ValueTuple<string, double>))
        {
            var grid = ((string Axis, double Fraction))line.Tag!;
            if (grid.Axis == "grid-v") { var x = grid.Fraction * width; line.X1 = x; line.X2 = x; line.Y1 = 0; line.Y2 = height; line.Width = width; line.Height = height; }
            else if (grid.Axis == "grid-h") { var y = grid.Fraction * height; line.X1 = 0; line.X2 = width; line.Y1 = y; line.Y2 = y; line.Width = width; line.Height = height; }
        }
        Windows.Foundation.Point GetPoint(int index)
        {
            var node = constellationNodes[index];
            var driftX = reducedMotion ? 0 : Math.Sin(constellationTime * 0.48 + node.Phase) * 0.0025;
            var driftY = reducedMotion ? 0 : Math.Cos(constellationTime * 0.38 + node.Phase) * 0.0025;
            return new Windows.Foundation.Point(Math.Clamp(node.X + driftX, 0, 1) * width, Math.Clamp(node.Y + driftY, 0, 1) * height);
        }
        foreach (var (stroke, a, b) in constellationLinks)
        {
            var p1 = GetPoint(a); var p2 = GetPoint(b);
            stroke.X1 = p1.X; stroke.Y1 = p1.Y; stroke.X2 = p2.X; stroke.Y2 = p2.Y; stroke.Width = width; stroke.Height = height;
            stroke.Opacity = 0.35 + 0.55 * (0.5 + 0.5 * Math.Sin(constellationTime * 0.7 + a));
        }
        for (var index = 0; index < constellationNodes.Count; index++)
        {
            var (dot, _, _, phase) = constellationNodes[index]; var point = GetPoint(index);
            Canvas.SetLeft(dot, point.X - dot.Width / 2); Canvas.SetTop(dot, point.Y - dot.Height / 2);
            dot.Opacity = reducedMotion ? 0.55 : 0.45 + 0.55 * (0.5 + 0.5 * Math.Sin(constellationTime + phase));
        }
    }

    private void UpdateConstellationAnimation(bool gatewayScreen)
    {
        if (gatewayScreen && !reducedMotion)
        {
            if (constellationTimer is null)
            {
                constellationTimer = DispatcherQueue.CreateTimer(); constellationTimer.Interval = TimeSpan.FromMilliseconds(100);
                constellationTimer.Tick += (_, _) => { constellationTime += 0.12; RenderConstellation(); };
            }
            constellationTimer.Start();
        }
        else if (constellationTimer is not null) constellationTimer.Stop();
        RenderConstellation();
    }

    private void AddMotionPreference()
    {
        var checkbox = new CheckBox { Content = "Снизить нагрузку · отключить движение фоновой сети", IsChecked = reducedMotion, Foreground = Brush(UiTokens.TextSecondary), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 8, 0, 18) };
        checkbox.Checked += (_, _) => _ = Run(() => SetReducedMotionAsync(true));
        checkbox.Unchecked += (_, _) => _ = Run(() => SetReducedMotionAsync(false));
        body.Children.Add(checkbox);
    }

    private async Task AddWindowSizePreferenceAsync()
    {
        var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var checkbox = new CheckBox
        {
            Content = new TextBlock { Text = "Запоминать размер окна на этом устройстве", TextWrapping = TextWrapping.Wrap },
            IsChecked = rememberWindowSize,
            Foreground = Brush(UiTokens.TextSecondary),
            Margin = new Thickness(4, 4, 4, 12)
        };

        async Task Persist(bool enabled)
        {
            rememberWindowSize = enabled;
            await localStore.SetSettingAsync("ui:remember-window-size", enabled ? "true" : "false");
            if (!enabled) windowSizeSaveTimer?.Stop();
            status.Text = enabled
                ? "Размер окна будет сохраняться локально после изменения."
                : "Запоминание размера окна выключено.";
        }

        checkbox.Checked += (_, _) => _ = Run(() => Persist(true));
        checkbox.Unchecked += (_, _) => _ = Run(() => Persist(false));
        body.Children.Add(checkbox);
    }

    private async Task SetReducedMotionAsync(bool enabled)
    {
        reducedMotion = enabled;
        await App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>().SetSettingAsync("ui:reduced-motion", enabled.ToString());
        UpdateConstellationAnimation(!vm.HasProfileAccount && !guestMode);
    }

    private async Task BuildOverviewAsync(int generation)
    {
        App.RecordDiagnosticStage("overview:load-start");
        var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var visibleWidgets = await LoadOverviewWidgetsAsync(store);
        App.RecordDiagnosticStage("overview:widgets-loaded");
        if (!IsCurrentOverviewRender(generation)) return;
        if (overviewLoadingPlaceholder is not null)
        {
            body.Children.Remove(overviewLoadingPlaceholder);
            overviewLoadingPlaceholder = null;
        }
        Card($"Добро пожаловать{(string.IsNullOrWhiteSpace(vm.UserName) ? "" : ", " + vm.UserName)}", vm.HasProfileAccount
            ? $"{vm.ProfileRoleName} · подключение к серверному аккаунту активно. Локальные расследования остаются на этом устройстве."
            : "Войдите через ASTAT Gateway, чтобы открыть синхронизированные функции. Локальные инструменты и расследования доступны на этом устройстве.");
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 0, 0, 12), HorizontalAlignment = HorizontalAlignment.Stretch };
        actions.SizeChanged += (_, args) =>
            actions.Orientation = OverviewCardLayoutPolicy.ShouldStackQuickActions(args.NewSize.Width)
                ? Orientation.Vertical
                : Orientation.Horizontal;
        actions.Children.Add(Button("Арсенал", () => { page = "Arsenal"; RenderPage(); }));
        actions.Children.Add(Button("Расследования", () => { page = "Investigations"; RenderPage(); }));
        actions.Children.Add(Button("Академия", () => { page = "Academy"; RenderPage(); }));
        actions.Children.Add(Button("Сообщество", () => { page = "Nexus"; RenderPage(); }));
        actions.Children.Add(Button("Настроить виджеты", () => _ = ConfigureOverviewWidgetsAsync(visibleWidgets)));
        body.Children.Add(actions);

        overviewCardsGrid = new Grid { HorizontalAlignment = HorizontalAlignment.Stretch };
        overviewCardsGrid.SizeChanged += (_, args) => ArrangeOverviewCards(overviewCardsGrid, args.NewSize.Width);
        body.Children.Add(overviewCardsGrid);
        ArrangeOverviewCards(overviewCardsGrid, bodyScrollViewer?.ViewportWidth ?? 0);

        List<Note>? localNotes = null;
        if (visibleWidgets.Contains("local-investigations") || visibleWidgets.Contains("active-cases"))
        {
            try
            {
                localNotes = await store.SearchNotesAsync();
            }
            catch { /* Local workspace widgets below show a clear unavailable state. */ }
            if (!IsCurrentOverviewRender(generation)) return;
        }
        if (visibleWidgets.Contains("local-investigations"))
            OverviewCard("Локальные расследования", localNotes is null ? "Локальное хранилище сейчас недоступно." : localNotes.Count == 0 ? "Кейсов и заметок пока нет." : $"Локальных записей: {localNotes.Count}. Их содержимое не синхронизируется с сервером.");
        if (visibleWidgets.Contains("active-cases"))
        {
            var activeCases = localNotes?.Where(note => note.Kind == "Case" && note.Status != "Closed").OrderByDescending(note => note.UpdatedAt).Take(3).ToArray();
            OverviewCard("Активные расследования", activeCases is null ? "Локальное хранилище сейчас недоступно." : activeCases.Length == 0 ? "Активных кейсов пока нет." : string.Join("\n", activeCases.Select(note => $"{LocalNoteDisplayText.Title(note.Title)} · {LocalNoteDisplayText.Status(note.Status)}")));
        }
        if (visibleWidgets.Contains("recent-tools") || visibleWidgets.Contains("favorite-tools"))
        {
            List<string>? recentTools = null;
            List<string>? favoriteTools = null;
            try
            {
                recentTools = (await store.GetSettingAsync("arsenal:recent") ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries).Take(5).Select(OverviewToolLabel).Where(label => label.Length > 0).ToList();
                favoriteTools = (await store.GetSettingAsync("arsenal:favorites") ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(OverviewToolLabel).Where(label => label.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Take(5).ToList();
            }
            catch { /* Preserve the rest of the Overview if local preferences cannot be read. */ }
            if (!IsCurrentOverviewRender(generation)) return;
            if (visibleWidgets.Contains("recent-tools"))
                OverviewCard("Недавние инструменты", recentTools is null ? "Локальные настройки Arsenal сейчас недоступны." : recentTools.Count == 0 ? "История запусков пуста или отключена в настройках." : string.Join("\n", recentTools));
            if (visibleWidgets.Contains("favorite-tools"))
                OverviewCard("Избранные инструменты", favoriteTools is null ? "Локальные настройки Arsenal сейчас недоступны." : favoriteTools.Count == 0 ? "Избранные инструменты пока не выбраны." : string.Join("\n", favoriteTools));
        }

        if (!vm.HasProfileAccount)
        {
            if (visibleWidgets.Contains("account")) OverviewCard("Аккаунт", "Подключите аккаунт через Gateway для сообщества, прогресса и уведомлений.");
            if (visibleWidgets.Contains("notifications")) OverviewCard("Уведомления", "Войдите в аккаунт, чтобы просматривать уведомления безопасности и поддержки.");
            if (visibleWidgets.Contains("updates"))
            {
                var updateSummary = await GetOverviewUpdateSummaryAsync();
                if (!IsCurrentOverviewRender(generation)) return;
                OverviewCard("Обновления", updateSummary);
            }
            if (visibleWidgets.Contains("api-status")) OverviewCard("Состояние API", status.Text);
            return;
        }

        if (visibleWidgets.Contains("rank") || visibleWidgets.Contains("achievements")) try
        {
            App.RecordDiagnosticStage("overview:progress-request-start");
            var progress = await api.GetProgressionAsync();
            App.RecordDiagnosticStage("overview:progress-request-complete");
            if (!IsCurrentOverviewRender(generation)) return;
            if (visibleWidgets.Contains("rank"))
            {
                OverviewCard("ASTAT Rank", $"{LocalizeRank(progress.Rank)} · уровень {progress.Level} · {progress.Xp} XP · ещё {progress.XpToNextLevel} XP до следующего уровня");
            }
            var recentAwards = progress.Achievements.Take(3).ToArray();
            if (visibleWidgets.Contains("achievements")) OverviewCard("Последние достижения", recentAwards.Length == 0 ? "Подтверждённых достижений пока нет." : string.Join("\n", recentAwards.Select(x => AchievementDisplayText.Title(x.Title))));
        }
        catch (Exception ex)
        {
            if (!IsCurrentOverviewRender(generation)) return;
            var failureCode = ex is AccountApiException apiError
                ? "http-" + (int)apiError.StatusCode
                : ex.GetType().Name + "-" + ex.HResult.ToString("X8", System.Globalization.CultureInfo.InvariantCulture);
            App.RecordDiagnosticStage("overview:progress-failed-" + failureCode);
            if (visibleWidgets.Contains("rank") || visibleWidgets.Contains("achievements"))
                OverviewCard("Прогресс аккаунта", ex is AccountApiException
                    ? "Сервер временно не предоставил данные прогресса. Обновите обзор позднее."
                    : "Не удалось обработать данные прогресса. Повторите загрузку обзора.");
        }

        if (visibleWidgets.Contains("news")) try
        {
            var news = (await api.GetNewsAsync()).Take(3).ToArray();
            if (!IsCurrentOverviewRender(generation)) return;
            OverviewCard("Последние новости", news.Length == 0 ? "Опубликованных новостей пока нет." : string.Join("\n", news.Select(x => $"{x.Title} · {x.CreatedAt.ToLocalTime():d}")));
        }
        catch { if (!IsCurrentOverviewRender(generation)) return; OverviewCard("Последние новости", "Новости временно недоступны."); }
        if (visibleWidgets.Contains("forum")) try
        {
            var topics = (await api.GetForumTopicsAsync()).Take(3).ToArray();
            if (!IsCurrentOverviewRender(generation)) return;
            OverviewCard("Последние темы форума", topics.Length == 0 ? "Тем форума пока нет." : string.Join("\n", topics.Select(x => $"{x.Title} · {x.Replies} ответов")));
        }
        catch { if (!IsCurrentOverviewRender(generation)) return; OverviewCard("Последние темы форума", "Форум временно недоступен."); }
        await RefreshNotificationSummaryAsync();
        if (!IsCurrentOverviewRender(generation)) return;
        if (visibleWidgets.Contains("notifications"))
        {
            var loginSummary = securityNotificationsEnabled
                ? unreadLoginCount == 0 ? "Непросмотренных успешных входов нет." : $"Непросмотренных успешных входов: {unreadLoginCount}."
                : "Автообновление отключено. Историю входов можно открыть вручную.";
            var supportSummary = unreadSupportCount == 0 ? "Новых уведомлений поддержки нет." : $"Новых уведомлений поддержки: {unreadSupportCount}.";
            OverviewCard("Уведомления", $"{loginSummary} {supportSummary}");
            body.Children.Add(Button("Открыть уведомления", ShowNotificationCenterAsync));
        }
        if (visibleWidgets.Contains("updates"))
        {
            var updateSummary = await GetOverviewUpdateSummaryAsync();
            if (!IsCurrentOverviewRender(generation)) return;
            OverviewCard("Обновления", updateSummary);
        }
        if (visibleWidgets.Contains("api-status")) OverviewCard("Состояние API", status.Text);
        App.RecordDiagnosticStage("overview:load-complete");
    }

    private async Task<string> GetOverviewUpdateSummaryAsync()
    {
        var currentVersion = typeof(MainWindow).Assembly.GetName().Version?.ToString(3) ?? "неизвестна";
        try
        {
            var releases = await api.GetPublicReleasesAsync();
            var stable = releases
                .Where(release => release.TryGetProperty("channel", out var channelNode) && channelNode.ValueKind == JsonValueKind.String && string.Equals(channelNode.GetString(), "Stable", StringComparison.OrdinalIgnoreCase))
                .Select(release => release.TryGetProperty("version", out var versionNode) && versionNode.ValueKind == JsonValueKind.String ? versionNode.GetString()?.TrimStart('v', 'V') : null)
                .Where(version => Version.TryParse(version, out _))
                .Select(version => Version.Parse(version!))
                .OrderByDescending(version => version)
                .FirstOrDefault();
            if (Version.TryParse(currentVersion, out var current) && stable is not null && stable > current)
                return $"Установлена версия {currentVersion}. Доступно стабильное обновление {stable}; проверьте SHA-256 в разделе Releases перед установкой.";
            if (stable is not null)
                return $"Установлена версия {currentVersion}. Последняя опубликованная стабильная версия: {stable}; обновления новее установленной версии нет.";
            var latest = releases.FirstOrDefault();
            if (latest.ValueKind == JsonValueKind.Object)
            {
                var channel = latest.TryGetProperty("channel", out var channelNode) ? channelNode.ToString() : "";
                var version = latest.TryGetProperty("version", out var versionNode) ? versionNode.ToString() : "";
                return $"Установлена версия {currentVersion}. Стабильный выпуск не опубликован; каталог API сообщает {channel} {version}. Проверьте раздел Releases.";
            }
            return $"Установлена версия {currentVersion}. В каталоге API пока нет опубликованных выпусков.";
        }
        catch { return $"Установлена версия {currentVersion}. Не удалось проверить каталог API; откройте раздел Releases для повторной проверки."; }
    }

    private static async Task<HashSet<string>> LoadOverviewWidgetsAsync(AstatRadon.Infrastructure.Persistence.LocalStore store)
    {
        var defaults = OverviewWidgets.Select(widget => widget.Key).ToHashSet(StringComparer.Ordinal);
        try
        {
            var raw = await store.GetSettingAsync("ui:overview-widgets");
            if (string.IsNullOrWhiteSpace(raw)) return defaults;
            var saved = JsonSerializer.Deserialize<string[]>(raw);
            return saved is null ? defaults : saved.Where(key => defaults.Contains(key)).ToHashSet(StringComparer.Ordinal);
        }
        catch { return defaults; }
    }

    private static string OverviewToolLabel(string key)
    {
        var separator = key.IndexOf("::", StringComparison.Ordinal);
        return separator >= 0 && separator + 2 < key.Length ? key[(separator + 2)..].Trim() : "";
    }

    private async Task ConfigureOverviewWidgetsAsync(HashSet<string> current)
    {
        var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var checks = OverviewWidgets.Select(widget => (widget.Key, Check: new CheckBox
        {
            Content = widget.Label,
            IsChecked = current.Contains(widget.Key),
            Margin = new Thickness(0, 3, 0, 3)
        })).ToArray();
        var panel = new StackPanel { Spacing = 3 };
        foreach (var item in checks) panel.Children.Add(item.Check);
        var dialog = new ContentDialog
        {
            RequestedTheme = ElementTheme.Dark,
            Title = "Виджеты обзора",
            Content = panel,
            PrimaryButtonText = "Сохранить",
            CloseButtonText = "Отмена",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Content.XamlRoot
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
        var selected = checks.Where(item => item.Check.IsChecked == true).Select(item => item.Key).ToArray();
        try
        {
            await store.SetSettingAsync("ui:overview-widgets", JsonSerializer.Serialize(selected));
            RenderPage();
        }
        catch (Exception ex) { status.Text = "Не удалось сохранить виджеты обзора: " + Explain(ex); }
    }

    private async Task OpenGlobalSearchAsync()
    {
        var query = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Слова для поиска (2–100 символов)", MinWidth = 480, MaxLength = 100 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(query, "Общий поиск по доступным разделам и локальным заметкам");
        var state = new TextBlock { Text = "Поиск охватывает доступные разделы, темы, сообщения, новости, курсы и локальные заметки.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap };
        var hitsPanel = new StackPanel { Spacing = 8 };
        ContentDialog dialog = null!;
        async Task SearchAsync()
        {
            var term = query.Text.Trim();
            hitsPanel.Children.Clear();
            if (term.Length is < 2 or > 100) { state.Text = "Введите от 2 до 100 символов."; return; }
            state.Text = "Ищем в доступных источниках…";
            var hits = new List<GlobalSearchHit>();
            var failures = new List<string>();
            foreach (var button in shellRail?.Children.OfType<Button>() ?? Enumerable.Empty<Button>())
            {
                if (button.Visibility != Visibility.Visible || button.Tag is not string item)
                    continue;
                var label = NavigationLabel(item);
                if (!(item + " " + label).Contains(term, StringComparison.OrdinalIgnoreCase))
                    continue;

                var destination = item switch
                {
                    "Workspace" => "Обзор",
                    "Settings" => "Настройки",
                    "Moderation" => "Модерация",
                    "Admin Overview" => "Панель управления",
                    "Users" => "Пользователи",
                    "Roles & Permissions" => "Роли и разрешения",
                    "Professional Statuses" => "Профессиональные статусы",
                    "Community Settings" => "Настройки сообщества",
                    "Audit Logs" => "Журнал аудита",
                    "Platform Admin" => "Управление платформой",
                    _ => item
                };
                hits.Add(new("Раздел", label, "Раздел приложения, доступный текущей учётной записи.", async () =>
                {
                    page = destination;
                    dialog.Hide();
                    RenderPage();
                    await Task.CompletedTask;
                }));
            }
            if (vm.HasProfileAccount)
            {
                try
                {
                    foreach (var topic in await api.GetForumTopicsAsync(term))
                        hits.Add(new("Форум", topic.Title, $"{CommunityDisplayText.ForumCategory(topic.Category)} · {topic.Author} · {topic.Replies} ответов", async () =>
                        {
                            pendingForumSearch = term; page = "Forum"; dialog.Hide(); RenderPage(); await Task.CompletedTask;
                        }));
                }
                catch { failures.Add("Форум"); }
                try
                {
                    foreach (var message in await api.SearchMessagesAsync(term))
                        hits.Add(new("Nexus", message.Author + " · #" + message.AstatId.ToString("D15"), message.Body, async () =>
                        {
                            channel = message.Channel ?? "general"; pendingNexusSearch = term; page = "Nexus"; dialog.Hide(); RenderPage(); await Task.CompletedTask;
                        }));
                }
                catch { failures.Add("Nexus"); }
                try
                {
                    foreach (var news in (await api.GetNewsAsync()).Where(n => (n.Title + " " + n.Summary + " " + n.Body).Contains(term, StringComparison.OrdinalIgnoreCase)))
                        hits.Add(new("Новости", news.Title, news.Summary, async () =>
                        {
                            pendingDispatchSearch = term; page = "Dispatch"; dialog.Hide(); RenderPage(); await Task.CompletedTask;
                        }));
                }
                catch { failures.Add("Новости"); }
            }
            try
            {
                var coursePath = Path.Combine(AppContext.BaseDirectory, "Academy", "courses.json");
                if (File.Exists(coursePath))
                {
                    using var courseDoc = JsonDocument.Parse(await File.ReadAllTextAsync(coursePath));
                    var courseIndex = 0;
                    foreach (var course in courseDoc.RootElement.EnumerateArray())
                    {
                        var title = course.TryGetProperty("title", out var titleNode) ? titleNode.GetString() ?? "Курс" : "Курс";
                        var summary = course.TryGetProperty("summary", out var summaryNode) ? summaryNode.GetString() ?? "" : "";
                        var courseId = course.TryGetProperty("id", out var courseIdNode) ? courseIdNode.GetString() : null;
                        courseId ??= courseIndex.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        courseIndex++;
                        if ((title + " " + summary).Contains(term, StringComparison.OrdinalIgnoreCase))
                            hits.Add(new("Академия", title, summary, async () => { pendingAcademyCourseId = courseId; page = "Academy"; dialog.Hide(); RenderPage(); await Task.CompletedTask; }));
                    }
                }
                else failures.Add("каталог Академии");
            }
            catch { failures.Add("каталог Академии"); }
            try
            {
                var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
                foreach (var note in await store.SearchNotesAsync(term))
                    hits.Add(new("Локальная заметка", LocalNoteDisplayText.Title(note.Title), note.Content, async () =>
                    {
                        pendingInvestigationSearch = term; page = "Investigations"; dialog.Hide(); RenderPage(); await Task.CompletedTask;
                    }));
            }
            catch { failures.Add("локальные заметки"); }

            foreach (var hit in hits.Take(60))
            {
                var card = new StackPanel { Spacing = 4, Padding = new Thickness(10), Background = Brush(UiTokens.Card) };
                card.Children.Add(new TextBlock { Text = hit.Source.ToUpperInvariant(), FontSize = 10, Foreground = Brush(UiTokens.Accent) });
                card.Children.Add(new TextBlock { Text = hit.Title, FontSize = 15, Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap });
                card.Children.Add(new TextBlock { Text = hit.Summary, Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap, MaxLines = 3 });
                card.Children.Add(Button("Открыть раздел", hit.Open));
                hitsPanel.Children.Add(new Border { Child = card, BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8) });
            }
            var accountSearchHint = vm.HasProfileAccount ? "" : " Войдите, чтобы искать по форуму, Nexus и новостям.";
            var resultSummary = hits.Count > 60
                ? $"Показано 60 из {hits.Count} результатов."
                : $"Результатов: {hits.Count}.";
            state.Text = hits.Count == 0
                ? "Совпадений не найдено." + (failures.Count == 0 ? "" : " Недоступны: " + string.Join(", ", failures) + ".") + accountSearchHint
                : resultSummary + $" Источники с ошибкой: {(failures.Count == 0 ? "нет" : string.Join(", ", failures))}." + accountSearchHint;
        }
        var runSearch = Button("Найти", SearchAsync);
        query.KeyDown += (_, args) =>
        {
            if (args.Key != Windows.System.VirtualKey.Enter) return;
            args.Handled = true;
            _ = Run(SearchAsync);
        };
        var searchHeader = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        searchHeader.Children.Add(query); searchHeader.Children.Add(runSearch);
        var content = new StackPanel { Spacing = 10 };
        content.Children.Add(searchHeader); content.Children.Add(state);
        content.Children.Add(new ScrollViewer { Content = hitsPanel, MaxHeight = 420, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Общий поиск", Content = content, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
        dialog.Opened += (_, _) => query.Focus(FocusState.Programmatic);
        await dialog.ShowAsync();
    }

    private void BuildNexus()
    {
        var directBar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 0, 0, 12) };
        directBar.Children.Add(new TextBlock { Text = "Личные сообщения", VerticalAlignment = VerticalAlignment.Center, Foreground = Brush(UiTokens.TextSubtle) });
        var recipient = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 150, PlaceholderText = "ASTAT ID" };
        var dialogs = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 260, PlaceholderText = "Выберите диалог" };
        dialogs.SelectionChanged += (_, _) =>
        {
            if (!refreshingDirectDialogs && (dialogs.SelectedItem as ComboBoxItem)?.Tag is long id)
                _ = Run(async () => await OpenDirectDialog(id));
        };
        directBar.Children.Add(recipient);
        directBar.Children.Add(Button("Открыть", async () =>
        {
            if (!long.TryParse(recipient.Text, out var astatId) || astatId <= 0) { status.Text = "Введите корректный ASTAT ID."; return; }
            try { var opened = await api.OpenDirectDialogAsync(astatId); await LoadDirectDialogs(dialogs, opened.Id); await OpenDirectDialog(opened.Id); }
            catch (Exception ex) { status.Text = Safe(ex.Message); }
        }));
        directBar.Children.Add(dialogs);
        directBar.Children.Add(Button("Обновить диалоги", async () => await LoadDirectDialogs(dialogs, activeDirectDialogId)));
        body.Children.Add(directBar);
        _ = LoadDirectDialogs(dialogs, activeDirectDialogId);

        var bar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var channelBox = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 190, PlaceholderText = "Канал" };
        var roleBox = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 220, PlaceholderText = "Фильтр ролей и статусов" };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(roleBox, "Фильтр ролей и профессиональных статусов");
        roleBox.Items.Add(new ComboBoxItem { Content = "Все пользователи", Tag = "all" });
        roleBox.SelectedIndex = 0; roleBox.SelectionChanged += (_, _) => _ = Run(async () => { roleFilter = (roleBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "all"; nexusSearchActive = false; nexusSearchQuery = ""; messageList.Clear(); await LoadMessages(false); });
        var search = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 240, PlaceholderText = "Поиск в Nexus (2–100 символов)", MaxLength = 100 };
        var find = Button("Поиск", async () => await SearchMessages(search.Text));
        var reload = Button("Обновить", async () => { nexusSearchActive = false; nexusSearchQuery = ""; await LoadMessages(false); });
        bar.Children.Add(channelBox); bar.Children.Add(roleBox); bar.Children.Add(search); bar.Children.Add(find); bar.Children.Add(reload); body.Children.Add(bar);
        var messages = new StackPanel { Spacing = 8, Margin = new Thickness(0, 14, 0, 10) }; body.Children.Add(messages);
        var input = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Surface), Foreground = Brush(UiTokens.TextPrimary), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Сообщение… (Enter не отправляет автоматически)", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 70 };
        var bottom = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 8, 0, 0) };
        var send = Button("Отправить", async () => { try { if (activeDirectDialogId is long dialogId) await api.SendDirectMessageAsync(dialogId, input.Text); else await api.SendMessageAsync(channel, input.Text, replyId); input.Text = ""; replyId = null; nexusSearchActive = false; nexusSearchQuery = ""; messageList.Clear(); await LoadMessages(false); status.Text = activeDirectDialogId is null ? "Сообщение опубликовано" : "Личное сообщение отправлено"; } catch (Exception ex) { status.Text = Safe(ex.Message); } });
        var older = Button("Загрузить старые", async () => await LoadMessages(true)); bottom.Children.Add(send); bottom.Children.Add(older);
        body.Children.Add(input); body.Children.Add(bottom);
        _ = LoadChannels(channelBox, messages, roleBox);
    }

    private async Task LoadChannels(ComboBox box, StackPanel messages, ComboBox roleBox)
    {
        try
        {
            try
            {
                foreach (var role in await api.GetCommunityRoleCatalogAsync())
                    roleBox.Items.Add(new ComboBoxItem { Content = $"Только {role.Title}", Tag = $"role:{role.Key}" });
                foreach (var status in await api.GetProfessionalStatusCatalogAsync())
                    roleBox.Items.Add(new ComboBoxItem { Content = $"Статус: {status.Title}", Tag = $"status:{status.Key}" });
            }
            catch { status.Text = "Каталог ролей и профессиональных статусов недоступен; доступен общий фильтр."; }
            var channels = await api.GetChannelsAsync(); box.Items.Clear();
            foreach (var c in channels) box.Items.Add(new ComboBoxItem { Content = c.IsClosed ? $"🔒 {c.Title}" : c.Title, Tag = c.Slug });
            var index = channels.ToList().FindIndex(c => c.Slug == channel); box.SelectedIndex = Math.Max(0, index);
            box.SelectionChanged += (_, _) => _ = Run(async () => { activeDirectDialogId = null; channel = (box.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "general"; nexusSearchActive = false; nexusSearchQuery = ""; messageList.Clear(); messages.Children.Clear(); await LoadMessages(false); StartNexusEventStream(); });
            await LoadMessages(false);
            if (activeDirectDialogId is null) StartNexusEventStream();
            if (!string.IsNullOrWhiteSpace(pendingNexusSearch))
            {
                var searchTerm = pendingNexusSearch;
                pendingNexusSearch = null;
                await SearchMessages(searchTerm);
            }
        }
        catch (Exception ex) { status.Text = "Nexus недоступен: " + Explain(ex); }
    }

    private async Task LoadDirectDialogs(ComboBox selector, long? selectedId)
    {
        try
        {
            var rows = await api.GetDirectDialogsAsync();
            refreshingDirectDialogs = true;
            try
            {
                selector.Items.Clear();
                foreach (var dialog in rows)
                    selector.Items.Add(new ComboBoxItem { Content = $"{dialog.Username} · #{dialog.AstatId:D15}", Tag = dialog.Id });
                selector.SelectedIndex = rows.ToList().FindIndex(dialog => dialog.Id == selectedId);
            }
            finally { refreshingDirectDialogs = false; }
        }
        catch (Exception ex) { status.Text = "Личные сообщения недоступны: " + Explain(ex); }
    }

    private async Task OpenDirectDialog(long id)
    {
        activeDirectDialogId = id;
        nexusSearchActive = false;
        nexusSearchQuery = "";
        messageList.Clear();
        nexusEventsCts?.Cancel();
        await LoadMessages(false);
    }

    private void StartNexusEventStream()
    {
        nexusEventsCts?.Cancel();
        nexusEventsCts?.Dispose();
        var cancellation = new CancellationTokenSource();
        nexusEventsCts = cancellation;
        var selectedChannel = channel;
        var dispatcher = DispatcherQueue.GetForCurrentThread();
        _ = api.ListenForMessageEventsAsync(selectedChannel, messageId =>
        {
            dispatcher.TryEnqueue(() =>
            {
                if (page == "Nexus" && !nexusSearchActive && channel == selectedChannel)
                    _ = LoadMessages(false, preserveHistory: true);
            });
        }, cancellation.Token);
    }

    private async Task BuildForumAsync()
    {
        Card("ASTAT Forum", "Общие темы, ответы, поиск и подписки связаны с той же учётной записью и PostgreSQL, что и сайт.");
        var query=new TextBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),Width=260,PlaceholderText="Поиск по темам (до 100 символов)",MaxLength=100,Text=pendingForumSearch??""};pendingForumSearch=null;var category=new ComboBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),Width=190,PlaceholderText="Все категории"};var savedFilter=new ComboBox{RequestedTheme=ElementTheme.Dark,Background=Brush(UiTokens.Canvas),Foreground=Brush(UiTokens.Text),BorderBrush=Brush(UiTokens.CardBorder),Width=170};
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(savedFilter,"Фильтр тем форума по закладкам");savedFilter.Items.Add(new ComboBoxItem{Content="Все темы",Tag=false});savedFilter.Items.Add(new ComboBoxItem{Content="Мои закладки",Tag=true});savedFilter.SelectedIndex=0;var results=new StackPanel{Spacing=8};
        category.Items.Add(new ComboBoxItem { Content = "Все категории", Tag = "" });
        foreach(var value in new[]{"General","OSINT Research","Red Team","Blue Team","Digital Forensics","Programming","Tool Requests","Bug Reports","Showcase"})category.Items.Add(new ComboBoxItem { Content = CommunityDisplayText.ForumCategory(value), Tag = value });category.SelectedIndex=0;
        var toolbar=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8};toolbar.Children.Add(query);toolbar.Children.Add(category);toolbar.Children.Add(savedFilter);toolbar.Children.Add(Button("Обновить",async()=>await LoadTopics()));toolbar.Children.Add(Button("Новая тема",async()=>await CreateTopic()));body.Children.Add(toolbar);body.Children.Add(results);
        async Task LoadTopics()
        {
            results.Children.Clear();try
            {
                var selectedCategory=(category.SelectedItem as ComboBoxItem)?.Tag as string;var bookmarkedOnly=(savedFilter.SelectedItem as ComboBoxItem)?.Tag is true;var rows=await api.GetForumTopicsAsync(query.Text,string.IsNullOrEmpty(selectedCategory)?null:selectedCategory,bookmarkedOnly);
                foreach(var topic in rows)
                {
                    var card=new StackPanel{Spacing=5};var summary=new TextBlock{Text=$"{(topic.Pinned?"◆ ":"")}{CommunityDisplayText.ForumCategory(topic.Category)} · {topic.Replies} ответов · {topic.Views} просмотров · {topic.UpdatedAt.LocalDateTime:g}",Foreground=Brush(UiTokens.TextSoft),TextWrapping=TextWrapping.Wrap};
                    card.Children.Add(new TextBlock{Text=topic.Title,FontSize=17,FontWeight=Microsoft.UI.Text.FontWeights.SemiBold,Foreground=Brush(UiTokens.ForumTitle),TextWrapping=TextWrapping.Wrap});var author=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6};author.Children.Add(Button(topic.Author,async()=>await ShowProfile(topic.Author)));author.Children.Add(new TextBlock{Text=$"#{topic.AstatId:D15}",Foreground=Brush(UiTokens.TextSoft),VerticalAlignment=VerticalAlignment.Center});card.Children.Add(author);card.Children.Add(summary);card.Children.Add(new TextBlock{Text=topic.Body,Foreground=Brush(UiTokens.TextBright),TextWrapping=TextWrapping.Wrap,MaxLines=4});if(topic.Tags is {Length:>0})card.Children.Add(new TextBlock{Text=string.Join("   ",topic.Tags.Select(x=>"#"+x)),Foreground=Brush(UiTokens.ForumTag),TextWrapping=TextWrapping.Wrap});
                    var votes=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6};votes.Children.Add(Button($"{(topic.MyVote==true?"✓ ":"")}Полезно · {topic.Helpful}",async()=>{try{await api.VoteForumTopicAsync(topic.Id,topic.MyVote==true?null:true);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));votes.Children.Add(Button($"{(topic.MyVote==false?"✓ ":"")}Не полезно · {topic.NotHelpful}",async()=>{try{await api.VoteForumTopicAsync(topic.Id,topic.MyVote==false?null:false);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));card.Children.Add(votes);
                    card.Children.Add(Button(topic.Bookmarked?"★ В закладках":"☆ В закладки",async()=>{try{await api.BookmarkForumTopicAsync(topic.Id,!topic.Bookmarked);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
                    var reactions=new StackPanel{Orientation=Orientation.Horizontal,Spacing=5};foreach(var emoji in new[]{"👍","❤️","😂","🎉","👀","🙏"}){var reaction=topic.Reactions?.FirstOrDefault(x=>x.Emoji==emoji);reactions.Children.Add(Button($"{(reaction?.Reacted==true?"✓ ":"")}{emoji} {reaction?.Count??0}",async()=>{try{await api.ReactForumTopicAsync(topic.Id,emoji);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));}card.Children.Add(reactions);
                    if(topic.Own&&!topic.Locked)card.Children.Add(Button("Изменить тему",async()=>{var title=await Prompt("Заголовок темы",topic.Title);if(title is null)return;var text=await Prompt("Текст темы · безопасный Markdown",topic.Body);if(text is null)return;var tags=await Prompt("Теги через запятую",string.Join(", ",topic.Tags??[]));if(tags is null)return;try{await api.UpdateForumTopicAsync(topic.Id,topic.Category,title,text,tags.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Take(8).ToArray());await LoadTopics();status.Text="Тема обновлена.";}catch(Exception ex){status.Text=Safe(ex.Message);}}));
                    card.Children.Add(Button("Открыть тему",async()=>await OpenTopic(topic,card)));results.Children.Add(new Border{Child=card,Background=Brush(UiTokens.ForumSurface),BorderBrush=Brush(UiTokens.BorderSubtle),BorderThickness=new Thickness(1),Padding=new Thickness(14)});
                }
                if(rows.Count==0)Card("Темы не найдены","Создайте первую тему или измените фильтр.");
            }
            catch(Exception ex){Card("Форум пока недоступен",Safe(ex.Message));}
        }
        async Task CreateTopic()
        {
            var selectedCategory=await Prompt("Категория: Общие темы, Исследования OSINT, Красная команда, Синяя команда, Цифровая криминалистика, Программирование, Запросы инструментов, Сообщения об ошибках или Витрина работ","Общие темы");if(selectedCategory is null)return;selectedCategory=CommunityDisplayText.ForumCategoryValue(selectedCategory);
            var title=await Prompt("Заголовок темы","");if(string.IsNullOrWhiteSpace(title))return;var text=await Prompt("Текст темы · безопасный Markdown","\n");if(string.IsNullOrWhiteSpace(text))return;var tagsText=await Prompt("Теги через запятую (необязательно)","");
            try{await api.CreateForumTopicAsync(selectedCategory,title,text,(tagsText??"").Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Take(8).ToArray());await LoadTopics();}catch(Exception ex){Card("Не удалось создать тему",Safe(ex.Message));}
        }
        async Task OpenTopic(ForumTopicDto topic,StackPanel card)
        {
            try{var view=await api.RecordForumTopicViewAsync(topic.Id);status.Text=$"Просмотров: {view.Views}";}catch(Exception ex){status.Text=Safe(ex.Message);}
            card.Children.Add(new TextBlock{Text="Ответы · текст отображается безопасно, Markdown/HTML не исполняется",FontWeight=Microsoft.UI.Text.FontWeights.SemiBold,Foreground=Brush(UiTokens.ForumAccent)});
            IReadOnlyList<ForumPostDto> posts=[];try{posts=await api.GetForumPostsAsync(topic.Id);foreach(var post in posts){var postCard=new StackPanel{Spacing=4,Margin=new Thickness(0,3,0,8)};var header=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6};header.Children.Add(Button(post.Author,async()=>await ShowProfile(post.Author)));header.Children.Add(new TextBlock{Text=$"#{post.AstatId:D15} · {post.CreatedAt.LocalDateTime:g}{(post.EditedAt is null?"":" · изменено")}",Foreground=Brush(UiTokens.TextSoft),VerticalAlignment=VerticalAlignment.Center});postCard.Children.Add(header);postCard.Children.Add(new TextBlock{Text=post.Body,TextWrapping=TextWrapping.Wrap,Foreground=Brush(UiTokens.MessageText)});if(post.Own&&!topic.Locked)postCard.Children.Add(Button("Изменить ответ",async()=>{var text=await Prompt("Текст ответа · безопасный Markdown",post.Body);if(text is null)return;try{await api.UpdateForumReplyAsync(topic.Id,post.Id,text);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));card.Children.Add(postCard);}}catch{}
            card.Children.Add(Button(topic.Subscribed?"Отписаться":"Следить за темой",async()=>{try{await api.SubscribeForumTopicAsync(topic.Id,!topic.Subscribed);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            if(!topic.Locked)card.Children.Add(Button("Ответить",async()=>{var text=await Prompt("Ответ","\n");if(string.IsNullOrWhiteSpace(text))return;try{await api.PostForumReplyAsync(topic.Id,text);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            if(!topic.Locked&&posts.Count>0)card.Children.Add(Button("Цитировать последний ответ",async()=>{var quote=string.Join("\n",posts[^1].Body.Split('\n').Select(x=>"> "+x));var text=await Prompt("Ответ с цитатой",quote+"\n\n");if(string.IsNullOrWhiteSpace(text))return;try{await api.PostForumReplyAsync(topic.Id,text);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            card.Children.Add(Button("Пожаловаться",async()=>{var reason=await Prompt("Причина жалобы","");if(string.IsNullOrWhiteSpace(reason))return;try{await api.ReportForumTopicAsync(topic.Id,reason);status.Text="Жалоба отправлена модераторам.";}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            if(vm.CanModerateCommunity)
            {
                card.Children.Add(Button(topic.Pinned?"Открепить тему":"Закрепить тему",async()=>{var reason=await Prompt("Причина закрепления","Модерация в настольном приложении");if(string.IsNullOrWhiteSpace(reason))return;try{await api.ModerateForumTopicAsync(topic.Id,!topic.Pinned,topic.Locked,false,reason);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
                card.Children.Add(Button(topic.Locked?"Открыть тему":"Закрыть тему",async()=>{var reason=await Prompt("Причина изменения статуса","Модерация в настольном приложении");if(string.IsNullOrWhiteSpace(reason))return;try{await api.ModerateForumTopicAsync(topic.Id,topic.Pinned,!topic.Locked,false,reason);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
                card.Children.Add(Button("Удалить тему",async()=>{var reason=await Prompt("Причина удаления","Нарушение правил сообщества");if(string.IsNullOrWhiteSpace(reason))return;try{await api.ModerateForumTopicAsync(topic.Id,topic.Pinned,topic.Locked,true,reason);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            }
        }
        query.TextChanged+=(_,_)=>_ = Run(LoadTopics);category.SelectionChanged+=(_,_)=>_ = Run(LoadTopics);savedFilter.SelectionChanged+=(_,_)=>_ = Run(LoadTopics);await LoadTopics();
    }

    private async Task LoadMessages(bool older, bool preserveHistory = false)
    {
        if (loading || page != "Nexus") return; loading = true;
        try
        {
            var rows = activeDirectDialogId is long dialogId
                ? (await api.GetDirectMessagesAsync(dialogId, older ? messageList.LastOrDefault()?.Id : null))
                    .Select(m => new MessageDto(m.Id, null, m.Body, m.CreatedAt, null, false, m.Author, m.AstatId, m.Role, m.Own, null, "direct", []))
                    .ToArray()
                : await api.GetMessagesAsync(channel, roleFilter, older ? messageList.LastOrDefault()?.Id : null);
            if (!older && !preserveHistory) { nexusSearchActive = false; nexusSearchQuery = ""; }
            if (!older && !preserveHistory) messageList.Clear();
            foreach (var m in rows)
            {
                var existing = messageList.FindIndex(x => x.Id == m.Id);
                if (existing >= 0) messageList[existing] = m;
                else messageList.Add(m);
            }
            messageList.Sort((left, right) => { var order = right.CreatedAt.CompareTo(left.CreatedAt); return order != 0 ? order : right.Id.CompareTo(left.Id); });
            RenderMessages();
            if (preserveHistory) { nexusReconnectFailures = 0; if (refreshTimer is not null) refreshTimer.Interval = TimeSpan.FromSeconds(30); }
            status.Text = activeDirectDialogId is null
                ? $"Nexus • #{channel} • {messageList.Count} сообщений • синхронизировано"
                : $"Личный диалог • {messageList.Count} сообщений • синхронизировано";
        }
        catch (Exception ex)
        {
            if (preserveHistory)
            {
                nexusReconnectFailures = Math.Min(nexusReconnectFailures + 1, 4);
                var seconds = Math.Min(120, 30 * (1 << Math.Min(nexusReconnectFailures - 1, 2)));
                if (refreshTimer is not null) refreshTimer.Interval = TimeSpan.FromSeconds(seconds);
                status.Text = $"Nexus не синхронизирован · повтор через {seconds} с · {Explain(ex)}";
            }
            else status.Text = "Nexus: " + Explain(ex);
        }
        finally { loading = false; }
    }
    private readonly List<MessageDto> messageList = [];
    private void RenderMessages()
    {
        var panel = FindMessagesPanel(); if (panel is null) return; panel.Children.Clear();
        foreach (var m in messageList)
        {
            var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(14), Spacing = 6 };
            var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            if (m.Avatar is { Length: < 2_000_000 } avatar && avatar.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(avatar, UriKind.Absolute, out var avatarUri))
                head.Children.Add(new Image { Source = new BitmapImage(avatarUri), Width = 30, Height = 30, Stretch = Stretch.UniformToFill });
            var user = new Button { Content = m.Author, Background = new SolidColorBrush(Colors.Transparent), Foreground = Brush(UiTokens.AccentBright), Padding = new Thickness(0) }; user.Click += (_, _) => _ = Run(() => ShowProfile(m.Author));
            head.Children.Add(user); head.Children.Add(new TextBlock { Text = $"#{m.AstatId:D15}  {RoleCatalog.RussianName(m.Role)}  {m.CreatedAt.ToLocalTime():g}" , Foreground = Brush(UiTokens.TextSubtle), VerticalAlignment = VerticalAlignment.Center });
            if (m.Pinned) head.Children.Add(new TextBlock { Text = "ЗАКРЕПЛЕНО", Foreground = Brush(UiTokens.AccentBright) });
            card.Children.Add(head); card.Children.Add(new TextBlock { Text = m.Body, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MessageHighlight) });
            if (m.Channel == "direct")
            {
                card.Children.Add(new TextBlock { Text = "ЛИЧНОЕ СООБЩЕНИЕ", Foreground = Brush(UiTokens.AccentBright), FontSize = 10 });
                panel.Children.Add(card);
                continue;
            }
            var reactions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5 };
            foreach (var emoji in new[] { "👍", "❤️", "😂", "🎉", "👀", "🙏" })
            {
                var reaction = m.Reactions?.FirstOrDefault(item => item.Emoji == emoji);
                var reactionButton = Button(reaction is null ? emoji : $"{emoji} {reaction.Count}", async () =>
                {
                    try
                    {
                        await api.ToggleMessageReactionAsync(m.Id, emoji);
                        if (nexusSearchActive) await SearchMessages(nexusSearchQuery);
                        else await LoadMessages(false, preserveHistory: true);
                    }
                    catch (Exception ex) { status.Text = Safe(ex.Message); }
                });
                if (reaction?.Reacted == true) reactionButton.Foreground = Brush(UiTokens.AccentHover);
                reactionButton.Padding = new Thickness(8, 3, 8, 3);
                reactions.Children.Add(reactionButton);
            }
            card.Children.Add(reactions);
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            actions.Children.Add(Button("Ответить", () => { replyId = m.Id; status.Text = $"Ответ на #{m.Id}: введите сообщение ниже"; }));
            actions.Children.Add(Button("Жалоба", async () => { var reason = await Prompt("Причина жалобы"); if (!string.IsNullOrWhiteSpace(reason)) try { await api.ReportMessageAsync(m.Id, reason); status.Text = "Жалоба отправлена модераторам"; } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            if (m.Own) actions.Children.Add(Button("Изменить", async () => { var value = await Prompt("Изменить сообщение", m.Body); if (!string.IsNullOrWhiteSpace(value)) try { await api.EditMessageAsync(m.Id, value); await LoadMessages(false); } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            if (m.Own || vm.CanModerateCommunity) actions.Children.Add(Button("Удалить", async () => { try { await api.DeleteMessageAsync(m.Id, "Moderation"); await LoadMessages(false); } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            if (vm.CanModerateCommunity) actions.Children.Add(Button(m.Pinned ? "Открепить" : "Закрепить", async () => { try { await api.PinMessageAsync(m.Id, !m.Pinned); await LoadMessages(false); } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            card.Children.Add(actions); panel.Children.Add(card);
        }
    }
    private StackPanel? FindMessagesPanel() => body.Children.OfType<StackPanel>().FirstOrDefault(s => s.Margin.Top == 14);
    private async Task SearchMessages(string query)
    {
        if (activeDirectDialogId is not null) { status.Text = "Поиск пока доступен только в каналах Nexus."; return; }
        query = query.Trim();
        if (query.Length is > 0 and < 2) { status.Text = "Поиск Nexus требует от 2 до 100 символов."; return; }
        if (query.Length > 100) { status.Text = "Поиск Nexus ограничен 100 символами."; return; }
        if (query.Length == 0) { nexusSearchActive = false; nexusSearchQuery = ""; await LoadMessages(false); return; }
        try { var results = await api.SearchMessagesAsync(query, channel, roleFilter); nexusSearchActive = true; nexusSearchQuery = query; messageList.Clear(); messageList.AddRange(results.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)); RenderMessages(); status.Text = $"Результаты поиска: {results.Count} · автообновление приостановлено"; }
        catch (Exception ex) { status.Text = Safe(ex.Message); }
    }

    private async Task BuildDispatchAsync(int generation)
    {
        if (!IsCurrentDispatchRender(generation)) return;
        var loading = BuildDispatchSkeleton();
        body.Children.Add(loading);
        try
        {
            var authenticated = vm.HasProfileAccount;
            var items = new List<(long Id, string Title, string Summary, string Body, string Category, string? ImageUrl, string? AppVersion, DateTimeOffset CreatedAt, string Author, long? AstatId, bool Pinned, bool Read)>();
            var authenticatedNews = new Dictionary<long, NewsDto>();
            if (authenticated)
            {
                foreach (var item in await api.GetNewsAsync())
                {
                    authenticatedNews[item.Id] = item;
                    items.Add((item.Id, item.Title, item.Summary, item.Body, item.Category, item.ImageUrl, item.AppVersion, item.CreatedAt, item.Author, item.AstatId, item.Pinned, item.Read));
                }
            }
            else
            {
                foreach (var item in await api.GetPublicNewsAsync())
                    items.Add((item.Id, item.Title, item.Summary, "", item.Category, item.ImageUrl, null, item.CreatedAt, item.Author, null, item.Pinned, false));
            }
            if (!IsCurrentDispatchRender(generation)) return;
            body.Children.Remove(loading);
            var unread = authenticated ? items.Count(x => !x.Read) : 0;
            Card("Официальные новости", authenticated
                ? $"Публикаций: {items.Count} • непрочитанных: {unread}"
                : $"Последние публичные публикации: {items.Count}");
            if (!authenticated) Card("Публичный архив", "Гостям доступны последние объявления. Войдите, чтобы сохранять отметки прочтения и открыть полный архив.");
            if (vm.IsOwner) body.Children.Add(Button("＋ Новое объявление", async () => await EditNews(null)));
            var controls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            var query = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 300, PlaceholderText = "Поиск по новостям", Text = pendingDispatchSearch ?? "" };
            pendingDispatchSearch = null;
            var filter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 230, SelectedIndex = 0 }; filter.Items.Add(new ComboBoxItem { Content = "Все категории", Tag = "" }); foreach (var category in new[] { "Platform Update", "Security Advisory", "Announcement", "New Tools", "Maintenance", "Research" }) filter.Items.Add(new ComboBoxItem { Content = CommunityDisplayText.NewsCategory(category), Tag = category });
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(filter, "Фильтр категорий новостей");
            controls.Children.Add(query); controls.Children.Add(filter); body.Children.Add(controls);
            var list = new StackPanel { Spacing = 4 }; body.Children.Add(list);
            void Draw()
            {
                list.Children.Clear();
                var selectedCategory = (filter.SelectedItem as ComboBoxItem)?.Tag as string ?? "";
                var found = items.Where(n => (string.IsNullOrEmpty(selectedCategory) || n.Category == selectedCategory) && (string.IsNullOrWhiteSpace(query.Text) || (n.Title + " " + n.Summary + " " + n.Body).Contains(query.Text, StringComparison.OrdinalIgnoreCase))).ToArray();
                foreach (var n in found)
                {
                    var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(16), Spacing = 8, Margin = new Thickness(0, 6, 0, 6) };
                    card.Children.Add(new TextBlock { Text = $"{(n.Pinned ? "◆ ЗАКРЕПЛЕНО   " : "")}{CommunityDisplayText.NewsCategory(n.Category).ToUpperInvariant()}  •  {n.CreatedAt.ToLocalTime():g}" , Foreground = Brush(UiTokens.AccentBright) });
                    card.Children.Add(new TextBlock { Text = n.Title, FontSize = 21, Foreground = Brush(UiTokens.TextPrimary) });
                    if (Uri.TryCreate(n.ImageUrl, UriKind.Absolute, out var imageUri) && imageUri.Scheme == "https") card.Children.Add(new Image { Source = new BitmapImage(imageUri), Width = 620, Height = 230, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Left });
                    card.Children.Add(new TextBlock { Text = string.IsNullOrWhiteSpace(n.Body) ? n.Summary : n.Summary + "\n\n" + n.Body, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.NewsText) });
                    card.Children.Add(Button(n.AstatId is long astatId ? $"{n.Author}  •  #{astatId:D15}" : n.Author, async () => await ShowProfile(n.Author)));
                    if (authenticated && !n.Read) card.Children.Add(Button("Отметить прочитанным", async () => { await api.MarkNewsReadAsync(n.Id); page = "Dispatch"; RenderPage(); }));
                    if (vm.IsOwner) { card.Children.Add(Button("Редактировать", async () => await EditNews(authenticatedNews[n.Id]))); card.Children.Add(Button("Удалить", async () => { var credentials=await PromptAdminReauthenticationAsync("Подтвердите удаление официальной новости");if(credentials is null)return;try { await api.DeleteNewsAsync(n.Id,new AdminReauthenticationRequest(credentials.Value.Password,credentials.Value.TotpCode)); page = "Dispatch"; RenderPage(); } catch (Exception ex) { status.Text = Safe(ex.Message); } })); }
                    list.Children.Add(card);
                }
                if (found.Length == 0) list.Children.Add(new TextBlock { Text = "Нет совпадающих публикаций.", Foreground = Brush(UiTokens.TextSubtle), Margin = new Thickness(0, 16, 0, 0) });
            }
            query.TextChanged += (_, _) => Draw(); filter.SelectionChanged += (_, _) => Draw(); Draw();
        }
        catch (Exception ex)
        {
            if (!IsCurrentDispatchRender(generation)) return;
            body.Children.Remove(loading);
            Card("Dispatch недоступен", Safe(ex.Message));
        }
    }

    private Border BuildDispatchSkeleton()
    {
        var loadingText = new TextBlock
        {
            Text = "Загружаем новости…",
            Foreground = Brush(UiTokens.MutedText),
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(16)
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(loadingText, "Загрузка новостей");
        return new Border
        {
            Background = Brush(UiTokens.Card),
            BorderBrush = Brush(UiTokens.CardBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Child = loadingText
        };
    }
    private async Task EditNews(NewsDto? item)
    {
        var title = await Prompt("Заголовок", item?.Title); if (string.IsNullOrWhiteSpace(title)) return;
        var summary = await Prompt("Краткое описание", item?.Summary); if (string.IsNullOrWhiteSpace(summary)) return;
        var text = await Prompt("Текст публикации", item?.Body); if (string.IsNullOrWhiteSpace(text)) return;
        var cat = await Prompt("Категория: Обновление платформы, Предупреждение безопасности, Объявление, Новые инструменты, Технические работы или Исследования", CommunityDisplayText.NewsCategory(item?.Category ?? "Platform Update")); if (string.IsNullOrWhiteSpace(cat)) return; cat = CommunityDisplayText.NewsCategoryValue(cat);
        var image = await Prompt("URL изображения (только HTTPS)", item?.ImageUrl); var version = await Prompt("Версия приложения, если относится", item?.AppVersion);
        var pinned = await Prompt("Закрепить? yes/no", item?.Pinned == true ? "yes" : "no");
        var credentials=await PromptAdminReauthenticationAsync("Подтвердите публикацию официальной новости");if(credentials is null)return;
        var req = new NewsWriteRequest(title, summary, text, cat, image, version, string.Equals(pinned, "yes", StringComparison.OrdinalIgnoreCase), credentials.Value.Password, credentials.Value.TotpCode);
        try { if (item is null) await api.CreateNewsAsync(req); else await api.UpdateNewsAsync(item.Id, req); RenderPage(); } catch (Exception ex) { status.Text = Safe(ex.Message); }
    }

    private async Task BuildIdentityAsync(int generation)
    {
        var username = requestedProfile ?? (string.IsNullOrWhiteSpace(vm.UserName) ? await Prompt("Имя пользователя профиля") : vm.UserName);
        requestedProfile = null;
        if (!IsCurrentIdentityRender(generation)) return;
        if (string.IsNullOrWhiteSpace(username)) { Card("Identity", "Для просмотра профиля укажите имя пользователя."); return; }
        var loading = BuildIdentitySkeleton();
        body.Children.Add(loading);
        try
        {
            var p = await api.GetProfileAsync(username);
            if (!IsCurrentIdentityRender(generation)) return;
            body.Children.Remove(loading);
            if (p.BannerData is { Length: < 1_500_000 } banner && banner.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(banner, UriKind.Absolute, out var bannerUri)) body.Children.Add(new Image { Source = new BitmapImage(bannerUri), Height = 150, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Stretch });
            Card(p.DisplayName ?? p.Username, $"@{p.Username}    •    {RoleCatalog.RussianName(p.Role)}    •    зарегистрирован {p.CreatedAt:yyyy-MM-dd}");
            if (p.AvatarData is { Length: < 2_000_000 } avatar && avatar.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(avatar, UriKind.Absolute, out var avatarUri)) body.Children.Add(new Image { Source = new BitmapImage(avatarUri), Width = 128, Height = 128, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Left });
            var astatId = $"#{p.AstatId:D15}"; Card("ASTAT ID", astatId);
            if (p.Level is int level) Card("ASTAT Rank", $"{LocalizeRank(p.Rank ?? "Recruit")} · уровень {level} · {p.Xp ?? 0} XP");
            if (p.Achievements is { Length: > 0 }) foreach (var badge in p.Achievements) Card($"⬡ {AchievementDisplayText.Title(badge.Title)} · {AchievementDisplayText.Rarity(badge.Rarity)}", badge.Description);
            if (p.Activity is { Length: > 0 })
            {
                Card("Публичная активность форума", $"Владелец профиля разрешил показывать последние {p.Activity.Length} активных тем и ответов.");
                foreach (var item in p.Activity.Take(20)) Card($"{item.Kind} · {item.Category} · {item.CreatedAt.ToLocalTime():d}", item.Title);
            }
            if (p.CourseCount is int courseCount && p.CtfCount is int ctfCount)
            {
                Card("Академия и CTF", $"Завершено курсов: {courseCount} · решено заданий CTF: {ctfCount}");
                if (p.CompletedCourses is { Length: > 0 }) Card("Последние курсы", string.Join(" · ", p.CompletedCourses));
                if (p.CtfCompletions is { Length: > 0 }) Card("Последние CTF-задания", string.Join(" · ", p.CtfCompletions));
            }
            body.Children.Add(Button("Копировать ASTAT ID", () => { var data = new DataPackage(); data.SetText(astatId); Clipboard.SetContent(data); status.Text = "ASTAT ID скопирован"; }));
            if (!string.IsNullOrWhiteSpace(p.Specialization)) Card("Специализация", p.Specialization);
            if (!string.IsNullOrWhiteSpace(p.About)) Card("О себе", p.About);
            TagLine("Навыки", p.Skills, UiTokens.AccentDeep); TagLine("Языки программирования", p.Languages, UiTokens.InfoCyan); TagLine("Операционные системы", p.OperatingSystems, UiTokens.Info); TagLine("Профессиональные интересы", p.Interests, UiTokens.AccentViolet);
            if (Uri.TryCreate(p.Github, UriKind.Absolute, out var githubUri) && githubUri.Scheme == Uri.UriSchemeHttps && githubUri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(githubUri.UserInfo))
            {
                Card("GitHub", "Публичная ссылка владельца профиля.");
                body.Children.Add(new HyperlinkButton { Content = p.Github, NavigateUri = githubUri, HorizontalAlignment = HorizontalAlignment.Left });
            }
            var safeLinks = (p.CustomLinks ?? []).Where(value => Uri.TryCreate(value, UriKind.Absolute, out var linkUri) && linkUri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(linkUri.UserInfo)).Take(5).ToArray();
            if (safeLinks.Length > 0)
            {
                Card("Пользовательские ссылки", "Ссылки, добавленные владельцем профиля.");
                foreach (var link in safeLinks) body.Children.Add(new HyperlinkButton { Content = link, NavigateUri = new Uri(link), HorizontalAlignment = HorizontalAlignment.Left });
            }
            if (string.Equals(p.Username, vm.UserName, StringComparison.OrdinalIgnoreCase))
            {
                body.Children.Add(Button("Редактировать публичный профиль", async () => await EditProfile(p)));
                var images = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                images.Children.Add(Button("Загрузить аватар", async () => await UpdateProfileImageAsync(p, false)));
                images.Children.Add(Button("Загрузить баннер", async () => await UpdateProfileImageAsync(p, true)));
                images.Children.Add(Button("Удалить аватар", async () => await ClearProfileImageAsync(p, false)));
                images.Children.Add(Button("Удалить баннер", async () => await ClearProfileImageAsync(p, true)));
                body.Children.Add(images);
            }
            if (p.Level is null && (p.Achievements is null || p.Achievements.Length == 0)) Card("Уровень и достижения", "Поля скрыты владельцем профиля или пока не подтверждены сервером.");
        }
        catch (Exception ex)
        {
            if (!IsCurrentIdentityRender(generation)) return;
            body.Children.Remove(loading);
            Card("Профиль не найден", Safe(ex.Message));
        }
    }

    private Border BuildIdentitySkeleton()
    {
        var loadingText = new TextBlock
        {
            Text = "Загружаем профиль…",
            Foreground = Brush(UiTokens.MutedText),
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(16)
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(loadingText, "Загрузка профиля");
        return new Border
        {
            Background = Brush(UiTokens.Card),
            BorderBrush = Brush(UiTokens.CardBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Child = loadingText
        };
    }
    private async Task ShowProfile(string username)
    {
        try
        {
            var profile = await api.GetProfileAsync(username);
            var content = new StackPanel { Spacing = 10, MaxWidth = 520 };
            if (profile.BannerData is { Length: < 1_500_000 } banner && banner.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(banner, UriKind.Absolute, out var bannerUri))
                content.Children.Add(new Image { Source = new BitmapImage(bannerUri), Height = 110, Stretch = Stretch.UniformToFill });
            if (profile.AvatarData is { Length: < 2_000_000 } avatar && avatar.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(avatar, UriKind.Absolute, out var avatarUri))
                content.Children.Add(new Image { Source = new BitmapImage(avatarUri), Width = 72, Height = 72, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Left });
            content.Children.Add(new TextBlock { Text = $"@{profile.Username} · #{profile.AstatId:D15}", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) });
            content.Children.Add(new TextBlock { Text = RoleCatalog.RussianName(profile.Role), Foreground = Brush(RoleCatalog.Color(profile.Role)) });
            if (profile.Level is int level) content.Children.Add(new TextBlock { Text = $"{LocalizeRank(profile.Rank ?? "Recruit")} · уровень {level} · {profile.Xp ?? 0} XP", Foreground = Brush(UiTokens.Text) });
            if (!string.IsNullOrWhiteSpace(profile.About)) content.Children.Add(new TextBlock { Text = profile.About, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text), MaxLines = 5 });
            if (profile.Achievements is { Length: > 0 } && profile.FeaturedAchievements is { Length: > 0 })
                foreach (var badge in profile.Achievements.Where(b => profile.FeaturedAchievements.Contains(b.Code)).Take(3)) content.Children.Add(new TextBlock { Text = $"⬡ {AchievementDisplayText.Title(badge.Title)} · {AchievementDisplayText.Rarity(badge.Rarity)}", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Accent) });

            var dialog = new ContentDialog
            {
                RequestedTheme = ElementTheme.Dark,
                Title = profile.DisplayName ?? profile.Username,
                Content = new ScrollViewer { Content = content, MaxHeight = 420, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
                PrimaryButtonText = "Открыть полный профиль",
                CloseButtonText = "Закрыть",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = Content.XamlRoot
            };
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                requestedProfile = profile.Username;
                page = "Identity";
                RenderPage();
            }
        }
        catch (Exception ex) { status.Text = "Карточка профиля: " + Explain(ex); }
    }
    private async Task EditProfile(PublicProfileDto p)
    {
        var visibility = p.Visibility?.ToDictionary(k => k.Key, v => v.Value) ?? new Dictionary<string, bool>();
        var fields = new StackPanel { Spacing = 10, Margin = new Thickness(4, 2, 12, 12) };
        fields.Children.Add(new TextBlock { Text = $"Имя пользователя: {p.Username} · ASTAT ID: #{p.AstatId:D15}\nИмя пользователя и ASTAT ID изменить нельзя.", Foreground = Brush(UiTokens.TextMuted), TextWrapping = TextWrapping.Wrap });

        TextBox AddField(string label, string? initial, bool multiline = false)
        {
            var group = new StackPanel { Spacing = 4 };
            group.Children.Add(new TextBlock { Text = label, Foreground = Brush(UiTokens.LabelMuted) });
            var editor = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Text = initial ?? "", AcceptsReturn = multiline, TextWrapping = TextWrapping.Wrap, MinHeight = multiline ? 72 : 38 };
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(editor, label);
            // ContentDialog content lives in a separate popup tree. Scope the focused
            // state brushes to each editor so WinUI cannot fall back to a light input.
            editor.Resources["TextControlBackgroundFocused"] = Brush(UiTokens.Surface);
            editor.Resources["TextControlForegroundFocused"] = Brush(UiTokens.TextPrimary);
            editor.Resources["TextControlPlaceholderForegroundFocused"] = Brush(UiTokens.TextMuted);
            editor.Resources["TextControlBorderBrushFocused"] = Brush(UiTokens.Accent);
            group.Children.Add(editor);
            fields.Children.Add(group);
            return editor;
        }

        var display = AddField("Отображаемое имя", p.DisplayName);
        var about = AddField("О себе", p.About, true);
        var specialization = AddField("Специализация", p.Specialization);
        var skills = AddField("Навыки · через запятую", string.Join(", ", p.Skills ?? []));
        var languages = AddField("Языки программирования · через запятую", string.Join(", ", p.Languages ?? []));
        var systems = AddField("Операционные системы · через запятую", string.Join(", ", p.OperatingSystems ?? []));
        var interests = AddField("Профессиональные интересы · через запятую", string.Join(", ", p.Interests ?? []));
        var github = AddField("Личный GitHub URL", p.Github);
        var customLinks = AddField("Дополнительные ссылки · до пяти HTTPS-адресов, по одному на строку", string.Join(Environment.NewLine, p.CustomLinks ?? []), true);
        var experience = AddField("Опыт", p.Experience, true);

        fields.Children.Add(new TextBlock { Text = "Публичная видимость", FontSize = 17, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.AccentBright), Margin = new Thickness(0, 8, 0, 0) });
        fields.Children.Add(new TextBlock { Text = "Выберите, какие дополнительные поля будут доступны другим пользователям. Закрытые поля не передаются в публичную карточку.", Foreground = Brush(UiTokens.TextMuted), TextWrapping = TextWrapping.Wrap });
        var visibilityControls = new Dictionary<string, CheckBox>(StringComparer.Ordinal)
        {
            ["displayName"] = new() { Content = "Отображаемое имя", IsChecked = visibility.GetValueOrDefault("displayName", true) },
            ["about"] = new() { Content = "О себе", IsChecked = visibility.GetValueOrDefault("about") },
            ["specialization"] = new() { Content = "Специализация", IsChecked = visibility.GetValueOrDefault("specialization") },
            ["skills"] = new() { Content = "Навыки", IsChecked = visibility.GetValueOrDefault("skills") },
            ["languages"] = new() { Content = "Языки программирования", IsChecked = visibility.GetValueOrDefault("languages") },
            ["operatingSystems"] = new() { Content = "Операционные системы", IsChecked = visibility.GetValueOrDefault("operatingSystems") },
            ["interests"] = new() { Content = "Профессиональные интересы", IsChecked = visibility.GetValueOrDefault("interests") },
            ["github"] = new() { Content = "GitHub", IsChecked = visibility.GetValueOrDefault("github") },
            ["customLinks"] = new() { Content = "Дополнительные ссылки", IsChecked = visibility.GetValueOrDefault("customLinks") },
            ["experience"] = new() { Content = "Опыт", IsChecked = visibility.GetValueOrDefault("experience") },
            ["avatar"] = new() { Content = "Аватар", IsChecked = visibility.GetValueOrDefault("avatar") },
            ["banner"] = new() { Content = "Баннер", IsChecked = visibility.GetValueOrDefault("banner") },
            ["achievements"] = new() { Content = "Уровень и достижения", IsChecked = visibility.GetValueOrDefault("achievements") },
            ["activity"] = new() { Content = "Публичная активность форума", IsChecked = visibility.GetValueOrDefault("activity") }
        };
        var visibilityGrid = new Grid { ColumnSpacing = 20, RowSpacing = 2 };
        visibilityGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        visibilityGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var row = 0; row < (visibilityControls.Count + 1) / 2; row++) visibilityGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var index = 0;
        foreach (var control in visibilityControls.Values)
        {
            Grid.SetRow(control, index / 2);
            Grid.SetColumn(control, index % 2);
            visibilityGrid.Children.Add(control);
            index++;
        }
        fields.Children.Add(visibilityGrid);

        fields.Children.Add(new TextBlock { Text = "Значки в компактной карточке", FontSize = 17, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.Accent), Margin = new Thickness(0, 8, 0, 0) });
        fields.Children.Add(new TextBlock { Text = "Выберите до трёх полученных достижений. Они появятся в компактной карточке, только если включена публичная видимость достижений.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
        var selectedFeatured = (p.FeaturedAchievements ?? []).ToHashSet(StringComparer.Ordinal);
        var featuredControls = new List<CheckBox>();
        foreach (var badge in p.Achievements ?? [])
        {
            var check = new CheckBox { Content = $"{AchievementDisplayText.Title(badge.Title)} · {AchievementDisplayText.Rarity(badge.Rarity)}", Tag = badge.Code, IsChecked = selectedFeatured.Contains(badge.Code) };
            check.Checked += (_, _) =>
            {
                var checkedControls = featuredControls.Where(x => x.IsChecked == true).ToArray();
                if (checkedControls.Length > 3) { check.IsChecked = false; status.Text = "В компактной карточке можно показать не более трёх достижений."; }
            };
            featuredControls.Add(check);
            fields.Children.Add(check);
        }

        var dialog = new ContentDialog
        {
            RequestedTheme = ElementTheme.Dark,
            Title = "Редактирование ASTAT Identity",
            Content = new ScrollViewer { Content = fields, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 620 },
            PrimaryButtonText = "Сохранить профиль",
            CloseButtonText = "Отмена",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Content.XamlRoot
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;

        foreach (var (key, control) in visibilityControls) visibility[key] = control.IsChecked == true;
        var featuredAchievements = featuredControls.Where(x => x.IsChecked == true).Select(x => x.Tag as string).Where(x => !string.IsNullOrWhiteSpace(x)).Cast<string>().Take(3).ToArray();
        try
        {
            await api.UpdateProfileAsync(new ProfileWriteRequest(
                display.Text, about.Text, specialization.Text, Split(skills.Text), Split(languages.Text),
                Split(systems.Text), Split(interests.Text), github.Text, experience.Text,
                p.AvatarData, visibility, p.BannerData, featuredAchievements,
                customLinks.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.OrdinalIgnoreCase).Take(5).ToArray()));
            status.Text = "Профиль и настройки видимости сохранены.";
            RenderPage();
        }

        catch (Exception ex) { status.Text = "Профиль: " + Explain(ex); }
    }
    private async Task UpdateProfileImageAsync(PublicProfileDto p, bool banner)
    {
        try
        {
            var data = await PickProfileImageAsync(banner ? 1_000_000 : 360_000);
            if (data is null) return;
            await api.UpdateProfileAsync(new ProfileWriteRequest(p.DisplayName, p.About, p.Specialization, p.Skills, p.Languages, p.OperatingSystems, p.Interests, p.Github, p.Experience, banner ? p.AvatarData : data, p.Visibility ?? new Dictionary<string, bool>(), banner ? data : p.BannerData, p.FeaturedAchievements, p.CustomLinks));
            status.Text = banner ? "Баннер профиля обновлён" : "Аватар профиля обновлён"; RenderPage();
        }
        catch (Exception ex) { status.Text = "Изображение профиля: " + Safe(ex.Message); }
    }
    private async Task ClearProfileImageAsync(PublicProfileDto p, bool banner)
    {
        var answer = await new ContentDialog
        {
            RequestedTheme = ElementTheme.Dark,
            Title = banner ? "Удалить баннер профиля?" : "Удалить аватар профиля?",
            Content = "Изображение будет удалено из общего профиля сайта и приложения.",
            PrimaryButtonText = "Удалить",
            CloseButtonText = "Отмена",
            XamlRoot = Content.XamlRoot
        }.ShowAsync();
        if (answer != ContentDialogResult.Primary) return;
        try
        {
            await api.UpdateProfileAsync(new ProfileWriteRequest(p.DisplayName, p.About, p.Specialization, p.Skills, p.Languages, p.OperatingSystems, p.Interests, p.Github, p.Experience, banner ? p.AvatarData : null, p.Visibility ?? new Dictionary<string, bool>(), banner ? null : p.BannerData, p.FeaturedAchievements, p.CustomLinks));
            status.Text = banner ? "Баннер удалён из общего профиля" : "Аватар удалён из общего профиля";
            RenderPage();
        }
        catch (Exception ex) { status.Text = "Удаление изображения: " + Explain(ex); }
    }
    private async Task<string?> PickProfileImageAsync(int maxBytes)
    {
        var picker = new FileOpenPicker();
        foreach (var extension in new[] { ".png", ".jpg", ".jpeg", ".webp" }) picker.FileTypeFilter.Add(extension);
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
        var file = await picker.PickSingleFileAsync();
        if (file is null) return null;
        var properties = await file.GetBasicPropertiesAsync();
        if (properties.Size is 0 || properties.Size > (ulong)maxBytes) throw new InvalidDataException($"Изображение должно быть меньше {maxBytes / 1024} КБ.");
        var buffer = await FileIO.ReadBufferAsync(file);
        var bytes = new byte[checked((int)buffer.Length)]; using (var reader = Windows.Storage.Streams.DataReader.FromBuffer(buffer)) reader.ReadBytes(bytes);
        var mime = Path.GetExtension(file.Name).ToLowerInvariant() switch { ".png" => "image/png", ".webp" => "image/webp", _ => "image/jpeg" };
        return $"data:{mime};base64,{Convert.ToBase64String(bytes)}";
    }
    private void TagLine(string title, string[]? values, string color)
    {
        var panel = new StackPanel { Spacing = 6, Margin = new Thickness(0, 6, 0, 8) }; panel.Children.Add(new TextBlock { Text = title, Foreground = Brush(UiTokens.TextMuted) });
        var tags = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var value in (values ?? []).Take(12)) tags.Children.Add(new Border { Background = Brush(UiTokens.TagSurface), BorderBrush = Brush(color), BorderThickness = new Thickness(1), Padding = new Thickness(8, 4, 8, 4), Child = new TextBlock { Text = value, Foreground = Brush(color), FontSize = 12 } });
        if (tags.Children.Count == 0) tags.Children.Add(new TextBlock { Text = "Не указано", Foreground = Brush(UiTokens.TextQuiet) }); panel.Children.Add(tags); body.Children.Add(panel);
    }

    private async Task BuildArsenalAsync()
    {
        Card("ASTAT Arsenal", "Локальные операции выполняются встроенным механизмом инструментов. Внешние источники без интеграции API явно помечены.");
        var category = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 260, PlaceholderText = "Категория" };
        var tool = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 360, PlaceholderText = "Инструмент" };
        var viewFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 150, PlaceholderText = "Показать" };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(category, "Категория инструментов");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(tool, "Выбранный инструмент");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(viewFilter, "Фильтр отображения инструментов");
        foreach (var option in new[] { "Все", "Избранное", "Недавно" }) viewFilter.Items.Add(option);
        viewFilter.SelectedIndex = 0;
        var categoryNames = new (string Key, string Label)[]
        {
            ("OSINT Intelligence", "OSINT · открытые источники"), ("Network Diagnostics", "Сетевая диагностика"),
            ("Domain Analysis", "Анализ доменов"), ("IP and ASN Analysis", "Анализ IP и ASN"),
            ("Threat Intelligence", DesktopText.Get("Arsenal.ThreatIntelligence")), ("Digital Forensics", "Цифровая криминалистика"),
            ("Cryptography", "Криптография"), ("File Analysis", "Анализ файлов"),
            ("Text Analysis", "Анализ текста"), ("Log Analysis", "Анализ журналов"),
            ("Web Security", "Веб-безопасность"), ("Programming", "Программирование"),
            ("Converters", "Конвертеры"), ("Privacy Protection", "Защита конфиденциальности"),
            ("Training Tools", "Учебные инструменты")
        };
        foreach (var c in categoryNames) category.Items.Add(new ComboBoxItem { Content = c.Label, Tag = c.Key });
        category.SelectedIndex = 0;
        string SelectedCategoryKey() => (category.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "OSINT Intelligence";
        var categoryColors = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["OSINT Intelligence"] = UiTokens.AccentDeep, ["Network Diagnostics"] = UiTokens.Info, ["Domain Analysis"] = UiTokens.AccentViolet,
            ["IP and ASN Analysis"] = UiTokens.InfoCyan, ["Web Security"] = UiTokens.AccentViolet, ["Digital Forensics"] = UiTokens.WarningBright,
            ["Threat Intelligence"] = UiTokens.Error, ["Cryptography"] = UiTokens.Success, ["File Analysis"] = UiTokens.Warning,
            ["Text Analysis"] = UiTokens.TextSlate, ["Log Analysis"] = "#D3294B", ["Programming"] = UiTokens.InfoCyan,
            ["Converters"] = "#06B6D4", ["Privacy Protection"] = "#8B5CF6", ["Training Tools"] = UiTokens.AccentHover
        };
        var categoryAccent = new TextBlock { FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Visibility = Visibility.Collapsed };
        var statusLabel = new TextBlock { Foreground = Brush(UiTokens.Success), VerticalAlignment = VerticalAlignment.Center };
        category.Visibility = Visibility.Collapsed;
        tool.Visibility = Visibility.Collapsed;
        statusLabel.Visibility = Visibility.Collapsed;
        var selector = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 }; selector.Children.Add(viewFilter); body.Children.Add(selector);
        var categoryCards = new ResponsiveWrapPanel { Spacing = 8, MinimumItemWidth = 185, MaximumItemWidth = 220, Margin = new Thickness(0, 0, 0, 10) };
        body.Children.Add(categoryCards);
        var toolDescription = new TextBlock { Foreground = Brush(UiTokens.TextMutedSecondary), TextWrapping = TextWrapping.Wrap, FontSize = 13, Margin = new Thickness(2, 2, 2, 8) }; body.Children.Add(toolDescription);
        var search = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Поиск по каталогу" }; body.Children.Add(search);
        var toolCards = new StackPanel { Spacing = 8, Margin = new Thickness(0, 8, 0, 12) }; body.Children.Add(toolCards);
        var input = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Входные данные", AcceptsReturn = true, MinHeight = 90, TextWrapping = TextWrapping.Wrap }; body.Children.Add(input);
        var authorization = new CheckBox { Content = "Подтверждаю, что владею целью или имею явное разрешение на сетевую проверку", Foreground = Brush(UiTokens.WarningBright), Visibility = Visibility.Collapsed };
        body.Children.Add(authorization);
        var output = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Результат", AcceptsReturn = true, MinHeight = 120, IsReadOnly = true, TextWrapping = TextWrapping.Wrap }; body.Children.Add(output);
        ToolExecutionResult? latestStructuredResult = null;
        var runProgress = new ProgressBar { IsIndeterminate = true, Visibility = Visibility.Collapsed, Height = 4, Margin = new Thickness(0, 4, 0, 2) };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(runProgress, "Выполняется операция Arsenal");
        body.Children.Add(runProgress);
        var runIndicator = new TextBlock { Text = "● Выполняется…", Foreground = Brush(UiTokens.Info), Visibility = Visibility.Collapsed, Margin = new Thickness(0, 4, 0, 4) };
        body.Children.Add(runIndicator);
        CancellationTokenSource? activeRun = null;
        YaraStaticScanner.ScanResult? latestYaraScan = null;
        string? latestYaraRulesName = null;
        var cancelRun = Button("Отменить выполнение", () => activeRun?.Cancel());
        cancelRun.Visibility = Visibility.Collapsed;
        body.Children.Add(cancelRun);
        CerberusObservationSummary? latestCerberusReport = null;
        CaptureGraph? latestCaptureGraph = null;
        PcapMetadataReport? latestCaptureReport = null;
        string? latestCaptureSha256 = null;
        var captureGraphButton = Button("Показать граф соединений", async () => { if (latestCaptureGraph is { } graph) await ShowCaptureGraphAsync(graph); });
        captureGraphButton.Visibility = Visibility.Collapsed;
        var resultActions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 6, 0, 12) };
        resultActions.Children.Add(Button("Копировать результат", () =>
        {
            if (string.IsNullOrWhiteSpace(output.Text)) { status.Text = "Пока нет результата для копирования."; return; }
            var data = new DataPackage(); data.SetText(output.Text); Clipboard.SetContent(data); status.Text = "Результат скопирован.";
        }));
        resultActions.Children.Add(Button("Сохранить результат…", async () =>
        {
            if (string.IsNullOrWhiteSpace(output.Text)) { status.Text = "Пока нет результата для сохранения."; return; }
            var picker = new FileSavePicker(); picker.SuggestedFileName = "astatradon-result"; picker.FileTypeChoices.Add("Текстовый файл", [".txt"]);
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSaveFileAsync();
            if (file is null) return;
            await FileIO.WriteTextAsync(file, output.Text); status.Text = "Результат сохранён локально.";
        }));
        resultActions.Children.Add(Button("Экспорт JSON…", async () =>
        {
            if (latestStructuredResult is null) { status.Text = "JSON-экспорт доступен после завершения Arsenal-операции с результатом."; return; }
            var picker = new FileSavePicker(); picker.SuggestedFileName = $"astatradon-{latestStructuredResult.OperationId}-result"; picker.FileTypeChoices.Add("JSON", [".json"]);
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSaveFileAsync();
            if (file is null) return;
            await FileIO.WriteTextAsync(file, JsonSerializer.Serialize(latestStructuredResult, new JsonSerializerOptions { WriteIndented = true })); status.Text = "Структурированный результат сохранён локально; исходный ввод не включён.";
        }));
        resultActions.Children.Add(Button("В расследование", async () =>
        {
            if (string.IsNullOrWhiteSpace(output.Text)) { status.Text = "Сначала получите результат инструмента."; return; }
            if (output.Text.Length > 1_900_000) { status.Text = "Результат слишком велик для заметки; сохраните его в файл."; return; }
            var selectedLabel = (tool.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Результат Arsenal";
            var title = await Prompt("Название заметки расследования", $"Arsenal · {selectedLabel}");
            if (string.IsNullOrWhiteSpace(title)) return;
            var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
            await store.SaveNoteAsync(new Note(Guid.NewGuid().ToString("N"), title.Trim(), $"Инструмент: {selectedLabel}\nСоздано: {DateTimeOffset.UtcNow:O}\nИсточник данных и ограничения указаны в результате.\n\n{output.Text}", false, false, DateTimeOffset.UtcNow, "Note", "Open", "Normal", "Arsenal"));
            status.Text = "Результат добавлен в локальные расследования.";
        }));
        var shareYaraButton = Button("В материал BLACK OPS…", async () =>
        {
            if (latestYaraScan is not { } scan)
            {
                status.Text = "Сначала завершите локальный YARA-анализ.";
                return;
            }

            try
            {
                var account = App.Services.GetRequiredService<AstatRadon.Infrastructure.Networking.AccountClient>();
                var operations = await account.GetBlackOperationsAsync();
                var activeOperations = operations.Where(operation => string.Equals(operation.Status, "active", StringComparison.OrdinalIgnoreCase)).ToArray();
                if (activeOperations.Length == 0)
                {
                    status.Text = "Нет доступных активных операций BLACK OPS для добавления материала.";
                    return;
                }

                var operationPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Операция BLACK OPS", MinWidth = 360, HorizontalAlignment = HorizontalAlignment.Stretch };
                foreach (var operation in activeOperations)
                    operationPicker.Items.Add(new ComboBoxItem { Content = $"{operation.Title} · {operation.MemberRole}", Tag = operation.Id });
                operationPicker.SelectedIndex = 0;
                var disclosure = new StackPanel { Spacing = 8, MaxWidth = 560 };
                disclosure.Children.Add(new TextBlock { Text = "Отчёт будет передан серверу выбранной операции и станет доступен её участникам с правом добавления материалов. Сервер применит ролевую проверку и запишет действие в аудит.", TextWrapping = TextWrapping.Wrap });
                disclosure.Children.Add(new TextBlock { Text = "Передаются: версия YARA, хеш образца SHA-256, хеш и имя rules-файла, совпадение и ограниченный вывод правил. Сам образец и его локальный путь не передаются. Это наблюдение, не подтверждённый вердикт о вредоносности.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) });
                disclosure.Children.Add(operationPicker);
                var confirm = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Отправить YARA-отчёт в BLACK OPS?", Content = disclosure, PrimaryButtonText = "Отправить отчёт", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot }.ShowAsync();
                if (confirm != ContentDialogResult.Primary) return;
                var selectedId = (operationPicker.SelectedItem as ComboBoxItem)?.Tag;
                if (selectedId is not Guid operationId) { status.Text = "Выберите активную операцию."; return; }

                var summary = $"Local YARA {scan.EngineVersion} static analysis. Sample SHA-256: {scan.SampleSha256}. Sample size: {scan.SampleBytes} bytes. Source rules: {latestYaraRulesName ?? "selected rules"}; SHA-256: {scan.RulesSha256}. Match: {(scan.Matched ? "yes" : "no")}. {scan.Output}\n\nThis is a rule observation only, not a malware verdict. The sample was not executed or uploaded.";
                if (summary.Length > 6000) summary = summary[..6000] + "\n[report truncated]";
                await account.SubmitBlackOperationsMaterialAsync(operationId,
                    new BlackOperationsMaterialCreateRequest($"YARA {scan.EngineVersion} static triage · {scan.SampleSha256[..12]}", "Local YARA 4.6.0", $"YARA source rules {latestYaraRulesName ?? "selected rules"}; SHA-256 {scan.RulesSha256}", summary, 1, "hypothesis", scan.SampleSha256));
                status.Text = "YARA-отчёт добавлен в материалы операции как гипотеза; образец не передавался.";
            }
            catch (Exception ex) { status.Text = "Сервер не принял материал или проверка доступа не пройдена: " + Explain(ex); }
        });
        shareYaraButton.Visibility = Visibility.Collapsed;
        resultActions.Children.Add(shareYaraButton);
        resultActions.Children.Add(Button("Экспорт SPECTRE…", async () =>
        {
            if (latestCaptureReport is not { } report) { status.Text = "Сначала проанализируйте PCAP или PCAP-NG."; return; }
            var json = JsonSerializer.Serialize(new { schema = "astatradon.spectre.capture.v1", exportedAtUtc = DateTimeOffset.UtcNow, captureSha256 = latestCaptureSha256, report },
                new JsonSerializerOptions { WriteIndented = true });
            var picker = new FileSavePicker { SuggestedFileName = "astatradon-spectre-capture" };
            picker.FileTypeChoices.Add("JSON", [".json"]);
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSaveFileAsync();
            if (file is null) return;
            await FileIO.WriteTextAsync(file, json);
            status.Text = "Сводка SPECTRE сохранена локально. Пакеты и имя исходного файла не включены.";
        }));
        resultActions.Children.Add(Button("Экспорт хронологии SPECTRE (CSV)", async () =>
        {
            if (latestCaptureReport is not { } report) { status.Text = "Сначала проанализируйте захват."; return; }
            try
            {
                var csv = AstatRadon.Core.Tools.PcapTrafficTimeline.ExportCsv(report.TrafficTimeline);
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-spectre-timeline" };
                picker.FileTypeChoices.Add("CSV", [".csv"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSaveFileAsync();
                if (file is null) return;
                await FileIO.WriteTextAsync(file, csv);
                status.Text = $"Экспортировано минут: {report.TrafficTimeline.Count}. {(report.TrafficTimelineTruncated ? "Сводка ограничена 1440 минутами." : "")}";
            }
            catch (Exception ex) { status.Text = "Не удалось экспортировать хронологию: " + Explain(ex); }
        }));
        resultActions.Children.Add(Button("Оценить признаки SPECTRE", async () =>
        {
            if (latestCaptureReport is not { } report) { status.Text = "Сначала проанализируйте захват."; return; }
            try
            {
                var signals = SpectreObservedSignals.Evaluate(report);
                var details = signals.Count == 0 ? "В доступной сводке признаки не найдены." :
                    string.Join("\n\n", signals.Select(signal => $"{signal.Category} · {signal.Observation}\n{signal.Limitation}"));
                await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Наблюдаемые признаки",
                    Content = new ScrollViewer { MaxHeight = 440, Content = new TextBlock {
                        Text = details + "\n\nПроверены только доступные метаданные. Признаки требуют ручной проверки.",
                        TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) } }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
            }
            catch (Exception ex) { status.Text = "Не удалось оценить признаки: " + Explain(ex); }
        }));
        resultActions.Children.Add(Button("Проверить всплески SPECTRE", async () =>
        {
            if (latestCaptureReport is not { } report) { status.Text = "Сначала проанализируйте захват."; return; }
            try
            {
                var bursts = PcapTrafficTimeline.FindBursts(report.TrafficTimeline);
                var details = bursts.Count == 0 ? "Всплесков по заданному порогу нет." :
                    string.Join("\n", bursts.Select(b => $"{b.MinuteUtc:u} · {b.Packets} пакетов · {b.Ratio:F1}× медианы"));
                var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Всплески трафика",
                    Content = new ScrollViewer { MaxHeight = 420, Content = new TextBlock { Text =
                        $"Порог: от 100 пакетов и 3× медианы наблюдаемых минут. Найдено: {bursts.Count}.\n" +
                        $"Фильтры захвата сохраняются. {(report.TrafficTimelineTruncated ? "Хронология неполная. " : "")}Всплеск сам по себе не доказывает инцидент.\n\n" + details,
                        TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) } }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
                await dialog.ShowAsync();
            }
            catch (Exception ex) { status.Text = "Не удалось оценить всплески: " + Explain(ex); }
        }));
        resultActions.Children.Add(Button("Экспорт соединений SPECTRE (CSV)", async () =>
        {
            if (latestCaptureReport is not { } report) { status.Text = "Сначала проанализируйте захват."; return; }
            try
            {
                var csv = CaptureConnectionGraph.ExportConnectionsCsv(report.TopConnections);
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-spectre-connections" };
                picker.FileTypeChoices.Add("CSV", [".csv"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSaveFileAsync();
                if (file is null) return;
                await FileIO.WriteTextAsync(file, csv);
                status.Text = $"Экспортировано направленных соединений: {report.TopConnections.Count}.";
            }
            catch (Exception ex) { status.Text = "Не удалось экспортировать соединения: " + Explain(ex); }
        }));
        resultActions.Children.Add(Button("Передать сводку SPECTRE в операцию", async () =>
        {
            if (latestCaptureReport is not { } report || latestCaptureSha256 is not { } hash)
            { status.Text = "Сначала проанализируйте захват."; return; }
            try
            {
                var lead = SpectreMaterialSummary.Create(report, hash);
                var account = App.Services.GetRequiredService<AstatRadon.Infrastructure.Networking.AccountClient>();
                var operations = (await account.GetBlackOperationsAsync()).Where(o => o.Status == "active").ToArray();
                if (operations.Length == 0) { status.Text = "Нет активных доступных операций."; return; }
                var picker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Операция" };
                foreach (var operation in operations) picker.Items.Add(new ComboBoxItem { Content = operation.Title, Tag = operation.Id });
                var preview = new StackPanel { Spacing = 10 };
                preview.Children.Add(picker);
                preview.Children.Add(new TextBlock { Text = lead.Summary, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) });
                var confirm = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Передать сводку на проверку?", Content = new ScrollViewer { Content = preview, MaxHeight = 440 },
                    PrimaryButtonText = "Отправить", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                if (await confirm.ShowAsync() != ContentDialogResult.Primary) return;
                if (picker.SelectedItem is not ComboBoxItem { Tag: Guid operationId }) { status.Text = "Выберите операцию."; return; }
                await account.SubmitBlackOperationsMaterialAsync(operationId, lead);
                status.Text = "Сводка SPECTRE отправлена на независимую проверку.";
            }
            catch (Exception ex) { status.Text = "Не удалось передать сводку: " + Explain(ex); }
        }));
        resultActions.Children.Add(Button("SPECTRE в расследование", async () =>
        {
            if (latestCaptureReport is not { } report) { status.Text = "Сначала проанализируйте PCAP или PCAP-NG."; return; }
            var title = await Prompt("Название заметки расследования", "SPECTRE · сводка трафика");
            if (string.IsNullOrWhiteSpace(title)) return;
            var summary = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
            await store.SaveNoteAsync(new Note(Guid.NewGuid().ToString("N"), title.Trim(),
                $"SPECTRE · локальная сводка UTC {DateTimeOffset.UtcNow:O}\nSHA-256 захвата: {latestCaptureSha256 ?? "не вычислен"}\nИсходные пакеты не включены. Проверьте происхождение захвата отдельно.\n\n{summary}",
                false, false, DateTimeOffset.UtcNow, "Note", "Open", "Normal", "SPECTRE"));
            status.Text = "Сводка добавлена в локальные расследования. Исходные пакеты не передавались.";
        }));
        resultActions.Children.Add(Button("Экспорт CERBERUS…", async () =>
        {
            if (latestCerberusReport is not { } report) { status.Text = "Сначала импортируйте отчёт CERBERUS."; return; }
            var picker = new FileSavePicker { SuggestedFileName = "astatradon-cerberus-summary" };
            picker.FileTypeChoices.Add("JSON", [".json"]);
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSaveFileAsync();
            if (file is null) return;
            await FileIO.WriteTextAsync(file, CerberusObservationReport.ExportJson(report, DateTimeOffset.UtcNow));
            status.Text = "Сводка CERBERUS сохранена локально. Поля data и имя файла не включены.";
        }));
        resultActions.Children.Add(Button("CERBERUS в расследование", async () =>
        {
            if (latestCerberusReport is not { } report) { status.Text = "Сначала импортируйте отчёт CERBERUS."; return; }
            var title = await Prompt("Название заметки расследования", "CERBERUS · наблюдения");
            if (string.IsNullOrWhiteSpace(title)) return;
            var summary = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
            await store.SaveNoteAsync(new Note(Guid.NewGuid().ToString("N"), title.Trim(),
                $"CERBERUS · локальная сводка\nSHA-256 исходного JSONL: {report.SourceSha256}\nПодлинность и полнота наблюдений не подтверждены. Исходные события не включены.\n\n{summary}",
                false, false, DateTimeOffset.UtcNow, "Note", "Open", "Normal", "CERBERUS"));
            status.Text = "Сводка и хеш добавлены в локальные расследования.";
        }));
        resultActions.Children.Add(captureGraphButton);
        body.Children.Add(resultActions);
        Card("Публичные источники", "Запрошенный IOC передаётся выбранному URLhaus/ThreatFox; введённый публичный IP — RIPEstat для сведений о маршрутизации. Не отправляйте секреты или частные данные. RIPEstat не используется для геолокации или атрибуции.");
        var urlhausReady = HasCredential(CredentialResource("URLhaus"));
        var threatFoxReady = HasCredential(CredentialResource("ThreatFox"));
        var catalog = new Dictionary<string, (string Label, string? Id, string State)[]>
        {
            ["OSINT Intelligence"] = [("Анализ домена · DNS", "dns.lookup", "Установлено"), ("Анализ IP · маршруты RIPEstat", "ripe.ip", "Установлено · публичный RIPEstat"), ("Поиск ASN · обзор RIPEstat", "ripe.asn", "Установлено · публичный RIPEstat"), ("Поиск домена RDAP · открытые данные", "rdap.lookup", "Установлено · RDAP"), ("Анализ DNS", "dns.lookup", "Установлено"), ("Поиск сертификатов · crt.sh", "cert.search", "Установлено · CT"), ("Поиск открытого профиля по имени", "profile.lookup", "Установлено · публичные поля"), ("Проверка метаданных файла", "file.inspect", "Установлено"), ("Проверка источника · HTTPS / TLS", "source.verify", "Установлено · публичный хост")],
            ["Network Diagnostics"] = [("Сетевые интерфейсы", "network.interfaces", "Установлено · локально"), ("Поиск DNS", "dns.lookup", "Установлено · сетевой запрос"), ("Проверка разрешённых портов", "port.audit", "Установлено · только по разрешению"), ("Анализ служб · только баннер", "service.inspect", "Установлено · явное разрешение"), ("Мониторинг Ping · 4 пробы", "ping.monitor", "Установлено · с разрешением"), ("Маршрут сети · до 20 переходов", "network.trace", "Установлено · с разрешением"), ("Nmap · проверка разрешённых портов", null, "nmap_oem_required")],
            ["Domain Analysis"] = [("Анализ DNS", "dns.lookup", "Установлено · системный DNS"), ("Поиск домена RDAP", "rdap.lookup", "Установлено · RDAP"), ("Поиск сертификатов", "cert.search", "Установлено · Certificate Transparency"), ("Проверка HTTPS/TLS", "source.verify", "Установлено · публичный хост")],
            ["IP and ASN Analysis"] = [("Маршруты публичного IP", "ripe.ip", "Установлено · RIPEstat"), ("Обзор ASN", "ripe.asn", "Установлено · RIPEstat")],
            ["Web Security"] = [("Анализ HTTP · разрешённый домен", "http.inspect", "Установлено · с разрешением"), ("Заголовки безопасности", "headers.inspect", "Установлено · ручной ввод"), ("Анализ TLS · разрешённый домен", "tls.inspect", "Установлено · с разрешением"), ("Анализ Cookie", "cookies.inspect", "Установлено · ручной ввод"), ("Анализ URL", "url.inspect", "Установлено"), ("Проверка конфигурации сайта", "web.audit", "Установлено · с разрешением")],
            ["Digital Forensics"] = [("Сравнение SHA-256 с эталоном", "forensic.compare", "Установлено · локально"), ("Анализ файла · локально", "file.inspect", "Установлено · локально"), ("Хеш файла · SHA-256", "file.hash", "Установлено"), ("Проверка сигнатуры файла", "file.signature", "Установлено"), ("YARA · статический анализ", "yara.scan", "Установлено · локально"), ("CERBERUS · профиль изолированной лаборатории", "cerberus.prepare", "Экспериментально · Windows Sandbox"), ("CERBERUS · импорт наблюдений", "cerberus.report", "Установлено · локально"), ("Анализ EXIF · JPEG", "file.exif", "Установлено"), ("Анализ PCAP · локально", "pcap.analyze", "Частично · PCAP и PCAP-NG"), ("Анализ журналов", "logs.file", "Установлено · локально"), ("Проверка доказательств · хранилище", "evidence.verify", "Установлено · локально")],
            ["File Analysis"] = [("Метаданные файла", "file.inspect", "Установлено · локально"), ("SHA-256 файла", "file.hash", "Установлено · локально"), ("Сигнатура файла", "file.signature", "Установлено · локально"), ("YARA · статический анализ", "yara.scan", "Установлено · локально"), ("CERBERUS · изолированная лаборатория", "cerberus.prepare", "Экспериментально · Windows Sandbox"), ("EXIF JPEG", "file.exif", "Установлено · локально")],
            ["Log Analysis"] = [("Локальный анализ журнала", "logs.file", "Установлено · только локально")],
            ["Text Analysis"] = [("Анализ текста", "analyze", "Установлено · локально"), ("Проверка регулярного выражения", "regex.test", "Установлено · локально"), ("Кодировка UTF-8", "utf8", "Установлено · локально")],
            ["Threat Intelligence"] = [("Поиск IOC · ThreatFox", "threatfox.lookup", threatFoxReady ? "Установлено · ThreatFox" : "API Required"), ("Репутация IP · ThreatFox", "threatfox.lookup", threatFoxReady ? "Установлено · ThreatFox" : "API Required"), ("Репутация домена · ThreatFox", "threatfox.lookup", threatFoxReady ? "Установлено · ThreatFox" : "API Required"), ("Репутация URL · URLhaus", "urlhaus.lookup", urlhausReady ? "Установлено · URLhaus" : "API Required"), ("Репутация хеша · URLhaus", "urlhaus.lookup", urlhausReady ? "Установлено · URLhaus" : "API Required"), ("Обзор CVE · NVD", "cve.search", "Установлено · NVD"), ("CVE по точному CPE · NVD", "cpe.lookup", "Установлено · NVD CPE"), ("EPSS · вероятность эксплуатации", "epss.lookup", "Установлено · FIRST EPSS"), ("Лента угроз · CISA KEV", "kev.feed", "Установлено · CISA")],
            ["Cryptography"] = [("Генератор паролей · CSPRNG", "password.generate", "Установлено"), ("SHA-256", "sha256", "Установлено"), ("SHA-512", "sha512", "Установлено"), ("Кодирование Base64", "base64.encode", "Установлено"), ("Декодирование Base64", "base64.decode", "Установлено"), ("Генератор UUID", "uuid", "Установлено"), ("Проверка кодировки текста", "utf8", "Установлено")],
            ["Programming"] = [("Форматирование JSON", "json.pretty", "Установлено · локально"), ("Форматирование XML", "xml.pretty", "Установлено · локально"), ("Шаблоны кода", "code.template", "Установлено · локально"), ("Обзор локальных процессов", "system.processes", "Установлено · локально")],
            ["Converters"] = [("Кодирование URL", "url.encode", "Установлено · локально"), ("Декодирование URL", "url.decode", "Установлено · локально"), ("Base64", "base64.encode", "Установлено · локально"), ("Преобразование времени", "timestamp.convert", "Установлено · локально"), ("Генератор UUID", "uuid", "Установлено · локально")],
            ["Privacy Protection"] = [("Анализ URL", "url.inspect", "Установлено · локально"), ("Анализ Cookie", "cookies.inspect", "Установлено · локально"), ("Проверка заголовков", "headers.inspect", "Установлено · локально"), ("Локальный аудит Defender и Firewall", "system.security.audit", "Установлено · только чтение"), ("Генератор паролей", "password.generate", "Установлено · CSPRNG")],
            ["Training Tools"] = [("Академия и изолированные учебные задачи", "academy.local", "Установлено · обучение")]
        };
        var legacyToolLabels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Анализ домена · DNS"] = "Domain Intelligence · DNS", ["Анализ IP · маршруты RIPEstat"] = "IP Intelligence · RIPEstat routing", ["Поиск ASN · обзор RIPEstat"] = "ASN Lookup · RIPEstat AS Overview", ["Поиск домена RDAP · открытые данные"] = "RDAP Domain Lookup · public", ["Анализ DNS"] = "DNS Intelligence", ["Поиск сертификатов · crt.sh"] = "Certificate Search · crt.sh (best effort)", ["Поиск открытого профиля по имени"] = "Public Profile Research · точное имя", ["Проверка метаданных файла"] = "Metadata Inspector", ["Проверка источника · HTTPS / TLS"] = "Source Verification · HTTPS / TLS / headers",
            ["Менеджер кейсов · локально"] = "Case Manager · локально", ["Хранилище доказательств · локально"] = "Evidence Vault · локально", ["Граф связей · локальные заметки"] = "Link Graph · локальные заметки", ["Хронология событий · локально"] = "Timeline Builder · локально", ["Менеджер сущностей · локально"] = "Entity Manager · локально", ["Исследовательские заметки · локально"] = "Research Notes · локально", ["Целостность доказательств · SHA-256"] = "Evidence Integrity · SHA-256",
            ["Сетевые интерфейсы"] = "Network Interfaces", ["Поиск DNS"] = "DNS Lookup", ["Проверка разрешённых портов"] = "Authorized Port Audit · explicit ports", ["Анализ служб · только баннер"] = "Service Inspector · banner read only", ["Мониторинг Ping · 4 пробы"] = "Ping Monitor · 4 пробы", ["Маршрут сети · до 20 переходов"] = "Traceroute · до 20 переходов",
            ["Анализ HTTP · разрешённый домен"] = "HTTP Inspector · разрешённый домен", ["Заголовки безопасности"] = "Security Headers", ["Анализ TLS · разрешённый домен"] = "TLS Inspector · разрешённый домен", ["Анализ Cookie"] = "Cookie Analyzer", ["Анализ URL"] = "URL Analyzer", ["Проверка конфигурации сайта"] = "Web Configuration Audit",
            ["Анализ файла · локально"] = "File Inspector · локально", ["Хеш файла · SHA-256"] = "File Hash Analyzer · SHA-256", ["Проверка сигнатуры файла"] = "File Signature Inspector", ["YARA · статический анализ"] = "YARA · static analysis", ["CERBERUS · профиль изолированной лаборатории"] = "CERBERUS · isolated lab profile", ["CERBERUS · изолированная лаборатория"] = "CERBERUS · isolated lab", ["Анализ EXIF · JPEG"] = "EXIF Inspector · JPEG", ["Анализ журналов"] = "Log Analyzer", ["Проверка доказательств · хранилище"] = "Evidence Verification · Vault",
            ["Поиск IOC · ThreatFox"] = "IOC Lookup · ThreatFox", ["Репутация IP · ThreatFox"] = "IP Reputation · ThreatFox", ["Репутация домена · ThreatFox"] = "Domain Reputation · ThreatFox", ["Репутация URL · URLhaus"] = "URL Reputation · URLhaus", ["Репутация хеша · URLhaus"] = "Hash Reputation · URLhaus", ["Обзор CVE · NVD"] = "CVE Explorer · NVD", ["Лента угроз · CISA KEV"] = "Threat Feed Viewer · CISA KEV",
            ["Генератор паролей · CSPRNG"] = "Password Generator · CSPRNG", ["Кодирование Base64"] = "Base64 Encode", ["Декодирование Base64"] = "Base64 Decode", ["Генератор UUID"] = "UUID Generator", ["Проверка кодировки текста"] = "Encoding Inspector",
            ["Сведения о системе"] = "System Information", ["Обзор процессов"] = "Process Inspector", ["Локальная проверка защиты · Defender и Firewall"] = "Local Security Audit · Defender + Firewall", ["Настройки сети"] = "Network Configuration", ["Журналы системы · локальный файл"] = "System Logs · выбранный локальный файл",
            ["Форматирование JSON"] = "JSON Formatter", ["Форматирование XML"] = "XML Formatter", ["Проверка регулярных выражений"] = "Regex Tester", ["Преобразование временных меток"] = "Timestamp Converter", ["Шаблоны кода"] = "Code Templates", ["Анализ текста"] = "Text Analyzer", ["Кодирование URL"] = "URL Encode", ["Декодирование URL"] = "URL Decode"
        };
        var toolDescriptions = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["dns.lookup"] = "Разрешает доменное имя через системный DNS-резолвер Windows. Результат может зависеть от DNS-настроек и локального кэша; общий API не используется.",
            ["ripe.ip"] = "Показывает публичный маршрут и объявляющие ASN по RIPEstat. Данные не являются геолокацией или атрибуцией.",
            ["ripe.asn"] = "Показывает публичные сведения RIPEstat об ASN и наблюдаемости его маршрутов.",
            ["rdap.lookup"] = "Получает публичные сведения о регистрации домена по IANA RDAP bootstrap; персональные контактные поля скрыты.",
            ["cert.search"] = "Ищет публичные записи Certificate Transparency для домена; результаты могут быть неполными.",
            ["profile.lookup"] = "Проверяет только публичный профиль по точному имени пользователя AstatRadon.",
            ["source.verify"] = "Проверяет разрешённый публичный HTTPS-хост, TLS и выбранные заголовки; тело ответа не читается.",
            ["file.inspect"] = "Читает выбранный файл локально и показывает ограниченные метаданные; файл не загружается.",
            ["yara.scan"] = "Локальный YARA 4.6.0 проверяет один выбранный файл по отдельным исходным правилам .yar/.yara. Лимиты: образец 100 МиБ, правила 1 МиБ, 20 секунд. Скомпилированные правила и include запрещены; файл не запускается и не отправляется.",
            ["cerberus.prepare"] = "Подготавливает локальную копию образца и Windows Sandbox профиль с отключёнными сетью, буфером обмена, принтером, аудио/видео и GPU. Проверяет WindowsSandbox.exe и предупреждает, если этот компьютер не может открыть профиль. Образец не запускается приложением; копия и наблюдатель смонтированы только для чтения. Гостевой монитор ограничен пятью минутами/10 000 событиями; VM snapshots отсутствуют.",
            ["pcap.analyze"] = "Локально анализирует classic PCAP и PCAP-NG в пределах 100 МиБ; извлекает только DNS question, HTTP method/Host и TLS ClientHello SNI из доступного префикса, не сохраняет payload или прочие HTTP-заголовки. TCP-потоки не собираются; перехват трафика не выполняется.",
            ["case.manager"] = "Открывает локальные дела и заметки в существующем хранилище приложения.",
            ["evidence.vault"] = "Сохраняет локальную копию материала, зашифрованную Windows DPAPI для текущей учётной записи, и SHA-256.",
            ["link.graph"] = "Строит локальный граф связей из объектов и ссылок материалов расследования.",
            ["timeline.local"] = "Формирует временную шкалу по датам, указанным исследователем.",
            ["entities.local"] = "Создаёт и связывает сущности локального исследования.",
            ["research.notes"] = "Хранит исследовательские заметки локально, не отправляя их внешнему источнику.",
            ["evidence.verify"] = "Сверяет целостность сохранённых материалов по SHA-256.",
            ["file.hash"] = "Вычисляет SHA-256 выбранного файла локально.",
            ["file.signature"] = "Показывает сигнатуру и начальные байты выбранного файла.",
            ["file.exif"] = "Читает поддерживаемые JPEG EXIF-поля локально; GPS-координаты не извлекаются.",
            ["logs.file"] = "Подсчитывает типы событий выбранного журнала; содержимое не отправляется и не выводится.",
            ["port.audit"] = "Проверяет только явно перечисленные TCP-порты после подтверждения разрешения владельца цели.",
            ["service.inspect"] = "Считывает ограниченный баннер сервиса на явно разрешённом порту без отправки протокольных команд.",
            ["ping.monitor"] = "Выполняет четыре ограниченные ICMP-пробы выбранной цели после подтверждения разрешения.",
            ["network.trace"] = "Строит ограниченный IPv4 traceroute до 20 переходов после подтверждения разрешения.",
            ["network.interfaces"] = "Показывает сетевые интерфейсы локального устройства.",
            ["http.inspect"] = "Запрашивает только HTTP-заголовки у публичного разрешённого хоста; содержимое страницы не читается.",
            ["headers.inspect"] = "Анализирует вручную введённые заголовки безопасности без сетевого запроса.",
            ["tls.inspect"] = "Считывает сведения TLS-сертификата у публичного разрешённого хоста.",
            ["cookies.inspect"] = "Проверяет атрибуты cookie в предоставленном вручную тексте.",
            ["url.inspect"] = "Разбирает структуру URL локально; репутация назначения не проверяется.",
            ["web.audit"] = "Проверяет ограниченный набор публичных настроек только с явным разрешением владельца.",
            ["threatfox.lookup"] = "Ищет точный IOC в ThreatFox; необходим сохранённый API-ключ.",
            ["urlhaus.lookup"] = "Проверяет точный IOC через URLhaus; необходим сохранённый API-ключ.",
            ["cve.search"] = "Ищет уязвимости по NVD и отображает опубликованные исходные сведения.",
            ["cpe.lookup"] = "Отправляет точный CPE 2.3 в NVD и получает CVE, которые NVD помечает как уязвимое совпадение по applicability statement.",
            ["epss.lookup"] = "Показывает публичную оценку вероятности эксплуатации FIRST EPSS для одного или нескольких CVE ID.",
            ["kev.feed"] = "Показывает уязвимости из каталога CISA Known Exploited Vulnerabilities.",
            ["password.generate"] = "Создаёт случайный пароль средствами криптографического генератора системы.",
            ["sha256"] = "Вычисляет SHA-256 для введённых данных локально.", ["sha512"] = "Вычисляет SHA-512 для введённых данных локально.",
            ["base64.encode"] = "Кодирует введённый текст в Base64 локально.", ["base64.decode"] = "Декодирует корректный Base64 в UTF-8 локально.",
            ["uuid"] = "Генерирует UUID средствами криптографического генератора.", ["utf8"] = "Проверяет и показывает представление текста в UTF-8.",
            ["system.info"] = "Показывает сведения об операционной системе и среде приложения.",
            ["system.processes"] = "Показывает локальные процессы без передачи списка на сервер.",
            ["system.security.audit"] = "Читает состояние Microsoft Defender и активного Windows Firewall без изменений конфигурации.",
            ["json.pretty"] = "Проверяет и форматирует JSON локально.", ["xml.pretty"] = "Проверяет и форматирует XML локально.",
            ["regex.test"] = "Выполняет регулярное выражение в изолированном процессе с ограничением времени.",
            ["timestamp.convert"] = "Преобразует Unix timestamp и дату ISO-8601 локально.", ["code.template"] = "Создаёт шаблон кода локально без сетевого запроса.",
            ["analyze"] = "Считает характеристики и безопасные шаблоны в тексте локально.",
            ["url.encode"] = "Кодирует строку для безопасного использования в URL.", ["url.decode"] = "Декодирует URL-кодированную строку локально."
        };
        var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var favorites = new HashSet<string>(StringComparer.Ordinal);
        var recent = new List<string>();
        var historyEnabled = false;
        try
        {
            foreach (var key in (await localStore.GetSettingAsync("arsenal:favorites") ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries)) favorites.Add(key);
            recent.AddRange((await localStore.GetSettingAsync("arsenal:recent") ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries));
            historyEnabled = string.Equals(await localStore.GetSettingAsync("arsenal:history-enabled"), "true", StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex)
        {
            status.Text = "Локальные избранное и история Arsenal недоступны; каталог останется доступен в текущем сеансе. " + Explain(ex);
        }
        string Key((string Label, string? Id, string State) item) => SelectedCategoryKey() + "::" + item.Label;
        string LegacyKey((string Label, string? Id, string State) item) => SelectedCategoryKey() + "::" + legacyToolLabels.GetValueOrDefault(item.Label, item.Label);
        bool IsFavorite((string Label, string? Id, string State) item) => favorites.Contains(Key(item)) || favorites.Contains(LegacyKey(item));
        bool RequiresAuthorization(string? id) => id is "port.audit" or "service.inspect" or "http.inspect" or "tls.inspect" or "web.audit" or "source.verify" or "ping.monitor" or "network.trace";
        bool IsNetworkOperation(string? id) => id is "dns.lookup" or "ripe.ip" or "ripe.asn" or "rdap.lookup" or "cert.search" or "profile.lookup" or "source.verify" or "port.audit" or "service.inspect" or "ping.monitor" or "network.trace" or "http.inspect" or "tls.inspect" or "web.audit" or "cve.search" or "cpe.lookup" or "epss.lookup" or "kev.feed" or "threatfox.lookup" or "urlhaus.lookup";
        Func<Task> runSelectedToolAsync = () => Task.CompletedTask;
        async Task ToggleFavoriteAsync((string Label, string? Id, string State) item)
        {
            var key = Key(item); var oldKey = LegacyKey(item);
            var wasFavorite = favorites.Contains(key) || favorites.Contains(oldKey);
            favorites.Remove(key); favorites.Remove(oldKey);
            if (!wasFavorite) favorites.Add(key);
            try { await localStore.SetSettingAsync("arsenal:favorites", string.Join('\n', favorites)); }
            catch (Exception ex) { status.Text = "Избранное действует только до закрытия приложения: " + Explain(ex); }
            RefreshCatalog(); UpdateToolStatus();
        }
        Button? favoriteButton = null;
        favoriteButton = Button("☆ Избранное", async () =>
        {
            if (tool.SelectedItem is not ComboBoxItem selected || selected.Tag is not ValueTuple<string, string?, string> entry) return;
            await ToggleFavoriteAsync(entry);
        });
        selector.Children.Add(favoriteButton);
        async Task ShowToolHelpAsync((string Label, string? Id, string State) item)
        {
            var id = item.Id ?? "";
            var categoryLabel = categoryNames.FirstOrDefault(x => x.Key == SelectedCategoryKey()).Label ?? "Инструменты";
            var isNetwork = IsNetworkOperation(id);
            var sourceName = id switch
            {
                "ripe.ip" or "ripe.asn" => "RIPEstat",
                "rdap.lookup" => "авторитетный RDAP-реестр через IANA bootstrap",
                "cert.search" => "crt.sh / Certificate Transparency",
                "profile.lookup" => "публичный API AstatRadon",
                "threatfox.lookup" => "ThreatFox",
                "urlhaus.lookup" => "URLhaus",
                "cve.search" => "NIST NVD",
                "cpe.lookup" => "NIST NVD (CPE 2.3 applicability)",
                "epss.lookup" => "FIRST EPSS",
                "kev.feed" => "CISA KEV",
                "dns.lookup" => "системный DNS-резолвер",
                _ => "указанный публичный узел"
            };
            var example = id switch
            {
                "dns.lookup" or "rdap.lookup" or "cert.search" => "example.com",
                "ripe.ip" => "8.8.8.8",
                "ripe.asn" => "AS3333",
                "cve.search" => "CVE-2024-0001 или короткий поисковый запрос",
                "cpe.lookup" => "cpe:2.3:a:apache:tomcat:9.0.0:*:*:*:*:*:*:*",
                "epss.lookup" => "CVE-2024-0001,CVE-2023-0002",
                "kev.feed" => "CVE-2024-0001 или пустой фильтр",
                "profile.lookup" => "точное имя пользователя",
                "sha256" or "sha512" => "любая строка или текст для анализа",
                "base64.decode" => "SGVsbG8=",
                "json.pretty" => "{\"ok\":true}",
                "code.template" => "Python",
                "timestamp.convert" => "1700000000",
                "url.encode" => "текст с пробелами",
                "password.generate" => "длина 24 (спрашивается перед созданием)",
                _ => "смотрите placeholder в поле ввода; для файлов выберите локальный файл"
            };
            var apiRequirement = item.State == "API Required"
                ? "Требуется личный ключ источника, сохранённый локально в Settings."
                : id is "threatfox.lookup" or "urlhaus.lookup" ? "Ключ проверяется локально; сам ключ не передаётся в запросе как значение IOC." : "Отдельный API-ключ не требуется.";
            var permissionText = RequiresAuthorization(id)
                ? "Перед запуском установите флажок разрешения и укажите только hostname/IP и порты в согласованной области. Сетевой payload для service.inspect не отправляется."
                : "Специальное подтверждение владения целью не требуется для этой операции.";
            var dataText = isNetwork
                ? $"Запрос использует интернет и отправляет введённый идентификатор источнику: {sourceName}. Не вводите пароли, закрытые токены или материалы частного расследования."
                : "Обработка выполняется локально на этом устройстве; введённые данные не отправляются внешнему источнику.";
            var details = $"{toolDescriptions.GetValueOrDefault(id, "Инструмент обрабатывает данные выбранным способом.")}\n\nКатегория: {categoryLabel}\nДоступность: {ToolAvailabilityDisplayText.Label(item.State)}\nОперация: {(isNetwork ? "Сетевая" : "Локальная")}\n\nПример ввода: {example}\n\nЧто означает результат: результат описывает только проверенные данные и источник; он не доказывает личность, причинность или безопасность цели.\n\nОграничения: {permissionText}\n{apiRequirement}\n{dataText}";
            var dialog = new ContentDialog
            {
                RequestedTheme = ElementTheme.Dark,
                Title = "Справка · " + item.Label,
                Background = Brush(UiTokens.Card),
                Content = new ScrollViewer { Content = new TextBlock { Text = details, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) }, MaxHeight = 560 },
                CloseButtonText = "Закрыть",
                XamlRoot = Content.XamlRoot
            };
            await dialog.ShowAsync();
        }
        foreach (var item in categoryNames)
        {
            var categoryButton = Button(item.Label, () =>
            {
                var index = Array.FindIndex(categoryNames, c => c.Key == item.Key);
                if (index >= 0) category.SelectedIndex = index;
            });
            categoryButton.Content = new TextBlock { Text = item.Label, FontSize = 13, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, MaxLines = 2 };
            categoryButton.MinWidth = 0;
            categoryButton.HorizontalAlignment = HorizontalAlignment.Stretch;
            categoryButton.Foreground = Brush(categoryColors.GetValueOrDefault(item.Key, UiTokens.TextSlate));
            categoryCards.Children.Add(categoryButton);
        }
        void RefreshCatalog()
        {
            var items = catalog[SelectedCategoryKey()]
                .Where(x => string.IsNullOrWhiteSpace(search.Text) || x.Label.Contains(search.Text, StringComparison.OrdinalIgnoreCase))
                .Where(x => viewFilter.SelectedIndex switch { 1 => IsFavorite(x), 2 => recent.Contains(Key(x)) || recent.Contains(LegacyKey(x)), _ => true }).ToArray();
            tool.Items.Clear(); toolCards.Children.Clear();
            foreach (var item in items)
            {
                tool.Items.Add(new ComboBoxItem { Content = item.Label, Tag = item });
                var index = tool.Items.Count - 1;
                var description = item.Id is null ? ToolAvailabilityDisplayText.Label(item.State) : toolDescriptions.GetValueOrDefault(item.Id, "Операция в выбранной категории.");
                var modeLabel = IsNetworkOperation(item.Id) ? "Сетевая операция" : "Локальная операция";
                var statusText = ToolAvailabilityDisplayText.Label(item.State);
                var titleRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                titleRow.Children.Add(new TextBlock { Text = IsNetworkOperation(item.Id) ? "◎" : "◇", Foreground = Brush(categoryColors.GetValueOrDefault(SelectedCategoryKey(), UiTokens.Accent)), FontSize = 16, VerticalAlignment = VerticalAlignment.Center });
                titleRow.Children.Add(new TextBlock { Text = item.Label, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.ToolTitle), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
                var detail = new TextBlock { Text = description, Foreground = Brush(UiTokens.TextMutedSecondary), TextWrapping = TextWrapping.Wrap, FontSize = 12, Margin = new Thickness(0, 4, 0, 6) };
                var state = new TextBlock { Text = $"{categoryNames.FirstOrDefault(x => x.Key == SelectedCategoryKey()).Label} · {modeLabel} · {statusText}", Foreground = Brush(item.State is "API Required" or "nmap_oem_required" ? UiTokens.WarningBright : UiTokens.Success), FontSize = 11, TextWrapping = TextWrapping.Wrap };
                var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 8, 0, 0) };
                actions.Children.Add(Button("Запустить", async () => { tool.SelectedIndex = index; UpdateToolStatus(); await runSelectedToolAsync(); }));
                actions.Children.Add(Button(IsFavorite(item) ? "★ В избранном" : "☆ В избранное", async () => await ToggleFavoriteAsync(item)));
                actions.Children.Add(Button("i · Справка", async () => await ShowToolHelpAsync(item)));
                var content = new StackPanel { Spacing = 2 }; content.Children.Add(titleRow); content.Children.Add(detail); content.Children.Add(state); content.Children.Add(actions);
                toolCards.Children.Add(new Border { Background = Brush(UiTokens.ToolCard), BorderBrush = Brush(UiTokens.ToolBorder), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Child = content });
            }
            if (items.Length == 0) toolCards.Children.Add(new TextBlock { Text = "Инструменты не найдены. Измените поиск или фильтр.", Foreground = Brush(UiTokens.TextMuted), Margin = new Thickness(4, 8, 4, 8) });
            if (tool.Items.Count > 0) tool.SelectedIndex = 0;
        }
        void UpdateCategoryAccent()
        {
            var selectedCategory = SelectedCategoryKey();
            categoryAccent.Text = "●";
            categoryAccent.Foreground = Brush(categoryColors.GetValueOrDefault(selectedCategory, UiTokens.TextSlate));
        }
        category.SelectionChanged += (_, _) => { RefreshCatalog(); UpdateCategoryAccent(); }; search.TextChanged += (_, _) => RefreshCatalog(); viewFilter.SelectionChanged += (_, _) => RefreshCatalog(); RefreshCatalog(); UpdateCategoryAccent();
        void UpdateToolStatus()
        {
            if (tool.SelectedItem is ComboBoxItem i && i.Tag is ValueTuple<string, string?, string> tuple)
            {
                statusLabel.Text = ToolAvailabilityDisplayText.Label(tuple.Item3);
                statusLabel.Foreground = Brush(tuple.Item3.StartsWith("Установлено", StringComparison.Ordinal) ? UiTokens.Success : tuple.Item3.StartsWith("API Required", StringComparison.Ordinal) || tuple.Item3 == "nmap_oem_required" ? UiTokens.WarningBright : UiTokens.TextSlate);
                toolDescription.Text = tuple.Item2 is null ? ToolAvailabilityDisplayText.Label(tuple.Item3) : toolDescriptions.GetValueOrDefault(tuple.Item2, "Инструмент обрабатывает данные в рамках выбранной категории.");
                authorization.Visibility = RequiresAuthorization(tuple.Item2) ? Visibility.Visible : Visibility.Collapsed;
                var engineOperation = ToolEngine.Operations.FirstOrDefault(item => item.Id == tuple.Item2);
                if (engineOperation is not null)
                {
                    var guide = ToolInputGuides.For(engineOperation);
                    toolDescription.Text += $" {guide.Description} Лимит {guide.MaximumCharacters:N0} символов." +
                        (string.IsNullOrEmpty(guide.Example) ? "" : $" Пример: {guide.Example}");
                }
                input.PlaceholderText = tuple.Item2 switch
                {
                    "http.inspect" => "HTTPS URL и разрешённый hostname, по одной строке",
                    "tls.inspect" => "Hostname цели и тот же разрешённый hostname, по одной строке",
                    "web.audit" => "Hostname цели и тот же разрешённый hostname, по одной строке",
                    "port.audit" => "Hostname/IP, затем явный список TCP-портов через запятую",
                    "service.inspect" => "Hostname/IP, затем явный список TCP-портов (максимум 16); сетевой payload не отправляется",
                    "ping.monitor" or "network.trace" => "Один IP-адрес или hostname, на проверку которого есть разрешение",
                    "ripe.ip" => "Публичный IP-адрес; он будет отправлен в RIPEstat",
                    "ripe.asn" => "Номер публичной AS, например AS3333; запрос RIPEstat покажет holder и статус объявления",
                    "profile.lookup" => "Точное имя пользователя AstatRadon; проверяется только публичный профиль",
                    "source.verify" => "HTTPS URL и точное имя публичного hostname, по одной строке; один GET без чтения содержимого",
                    "code.template" => "Язык шаблона: Python, C#, C++, JavaScript, Java, Go, Rust, PHP, Ruby, Bash, PowerShell или HTML",
                    "logs.file" => "Выберите локальный .log, .txt или .csv до 5 МиБ; строки не загружаются в сеть",
                    _ => "Входные данные"
                };
                if (favoriteButton is not null) favoriteButton.Content = IsFavorite(tuple) ? "★ В избранном" : "☆ Избранное";
            }
        }
        tool.SelectionChanged += (_, _) => UpdateToolStatus();
        UpdateToolStatus();
        static bool RequiresTextInput(string id) => id is
            "dns.lookup" or "rdap.lookup" or "ripe.ip" or "ripe.asn" or "cert.search" or "cve.search" or "cpe.lookup" or "epss.lookup" or
            "threatfox.lookup" or "urlhaus.lookup" or "profile.lookup" or "source.verify" or "ping.monitor" or
            "network.trace" or "port.audit" or "service.inspect" or "http.inspect" or "tls.inspect" or
            "web.audit" or "analyze" or "regex.test" or "utf8" or "sha256" or "sha512" or "url.inspect" or "code.template" or
            "headers.inspect" or "cookies.inspect" or "timestamp.convert" or "json.pretty" or "xml.pretty" or
            "url.encode" or "url.decode" or "base64.encode" or "base64.decode";
        runSelectedToolAsync = async () =>
        {
            if (activeRun is not null) { status.Text = "Дождитесь завершения или отмените текущую операцию."; return; }
            if (tool.SelectedItem is not ComboBoxItem selected || selected.Tag is not ValueTuple<string, string?, string> entry) { status.Text = "Выберите инструмент из каталога."; return; }
            if (entry.Item2 is null) { status.Text = "Этот инструмент пока обозначен как «" + ToolAvailabilityDisplayText.Label(entry.Item3) + "»."; return; }
            if (entry.Item3 == "API Required") { status.Text = "Сохраните локальный ключ источника в разделе «Настройки», чтобы использовать этот инструмент."; return; }
            if (ToolEngine.Operations.Any(operation => operation.Id == entry.Item2))
            {
                var validation = ToolEngine.ValidateInput(entry.Item2, entry.Item2 == "bytes" && string.IsNullOrWhiteSpace(input.Text) ? "32" : input.Text);
                if (!validation.IsValid)
                {
                    input.StartBringIntoView();
                    input.Focus(FocusState.Programmatic);
                    status.Text = validation.Message;
                    return;
                }
            }
            if (RequiresTextInput(entry.Item2) && string.IsNullOrWhiteSpace(input.Text))
            {
                input.StartBringIntoView();
                input.Focus(FocusState.Programmatic);
                status.Text = "Введите данные в поле ниже, затем запустите выбранный инструмент.";
                return;
            }
            if (entry.Item2 == "link.graph") { await BuildLocalLinkGraphAsync(App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>()); return; }
            if (entry.Item2 == "timeline.local") { await BuildLocalTimelineAsync(App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>()); return; }
            if (entry.Item2 == "entities.local") { await BuildLocalEntityManagerAsync(App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>()); return; }
            if (entry.Item2 == "forensic.compare")
            {
                try
                {
                    var expected = await Prompt("Ожидаемый SHA-256 из независимого источника");
                    if (expected is null) return;
                    var picker = new FileOpenPicker();
                    picker.FileTypeFilter.Add("*");
                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                    var file = await picker.PickSingleFileAsync();
                    if (file is null) return;
                    using var stream = await file.OpenStreamForReadAsync();
                    var comparison = await ForensicIntegrityComparison.CompareAsync(stream, expected);
                    output.Text = $"Проверка целостности · {file.Name}\nБайт: {comparison.BytesRead}\nОжидаемый SHA-256: {comparison.ExpectedSha256}\nВычисленный SHA-256: {comparison.ActualSha256}\nСовпадает: {(comparison.Matches ? "да" : "нет")}\nИсточник ожидаемого хеша независимо не проверен.";
                    status.Text = "Сравнение выполнено локально.";
                }
                catch (Exception ex) { status.Text = "Не удалось сравнить хеш: " + Explain(ex); }
                return;
            }
            if (entry.Item2 == "evidence.verify") { await BuildEvidenceVerificationAsync(App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>()); return; }
            if (entry.Item2 == "academy.local") { page = "Academy"; RenderPage(); return; }
            if (RequiresAuthorization(entry.Item2))
            {
                if (authorization.IsChecked != true) { status.Text = "Для сетевой проверки подтвердите владение целью или явное разрешение."; return; }
                authorization.IsChecked = false;
            }
            if (entry.Item2 is "case.manager" or "research.notes" or "evidence.vault") { page = "Investigations"; RenderPage(); status.Text = entry.Item2 == "evidence.vault" ? "Локальный Evidence Vault: добавьте доказательство, чтобы сохранить копию и контрольную сумму." : "Открыты локальные кейсы и исследовательские заметки."; return; }
            activeRun = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            var runToken = activeRun.Token;
            var runStartedAt = DateTimeOffset.UtcNow;
            output.Text = "";
            latestStructuredResult = null;
            latestCerberusReport = null;
            latestCaptureReport = null;
            latestCaptureSha256 = null;
            latestCaptureGraph = null; captureGraphButton.Visibility = Visibility.Collapsed;
            latestYaraScan = null;
            latestYaraRulesName = null;
            shareYaraButton.Visibility = Visibility.Collapsed;
            runProgress.Visibility = Visibility.Visible;
            runIndicator.Visibility = Visibility.Visible;
            cancelRun.Visibility = Visibility.Visible;
            status.Text = "Выполняется… Максимальное время — 2 минуты.";
            try
            {
                if (entry.Item2 == "password.generate")
                {
                    var lengthText = await Prompt("Длина пароля (8–128)", string.IsNullOrWhiteSpace(input.Text) ? "24" : input.Text.Trim());
                    if (!int.TryParse(lengthText, out var length) || length is < 8 or > 128) throw new ArgumentException("Введите целую длину от 8 до 128 символов.");
                    output.Text = PasswordGenerator.Generate(new PasswordOptions(length, Count: 1))[0];
                }
                else if (entry.Item2 == "cerberus.report")
                {
                    var picker = new FileOpenPicker();
                    picker.FileTypeFilter.Add(".jsonl");
                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                    var file = await picker.PickSingleFileAsync();
                    if (file is null) return;
                    using var stream = await file.OpenStreamForReadAsync();
                    var report = await CerberusObservationReport.ReadAsync(stream, runToken);
                    latestCerberusReport = report;
                    output.Text = $"CERBERUS · импорт наблюдений\nЗаписей: {report.Events}\nUTC: {report.FirstUtc:O} — {report.LastUtc:O}\nЗавершение отмечено: {(report.EndObserved ? "да" : "нет")}\n" +
                        string.Join("\n", report.Counts.OrderBy(pair => pair.Key).Select(pair => $"{pair.Key}: {pair.Value}")) +
                        "\n\nВременная шкала (UTC):\n" +
                        string.Join("\n", report.Timeline.Select(item => $"{item.AtUtc:O} · {item.Kind}")) +
                        (report.Events > report.Timeline.Count ? $"\nСкрыто записей: {report.Events - report.Timeline.Count}" : "") +
                        "\nФайл предоставлен вручную. Подлинность и полнота наблюдений не подтверждены.";
                }
                else if (entry.Item2 == "cerberus.prepare")
                {
                    var samplePicker = new FileOpenPicker();
                    samplePicker.FileTypeFilter.Add("*");
                    InitializeWithWindow.Initialize(samplePicker, WindowNative.GetWindowHandle(this));
                    var sampleFile = await samplePicker.PickSingleFileAsync();
                    if (sampleFile is null) return;
                    var sandboxAvailable = CerberusSandboxAvailability.IsAvailable(Environment.GetFolderPath(Environment.SpecialFolder.System));
                    var sandboxAvailabilityText = sandboxAvailable
                        ? "WindowsSandbox.exe обнаружен на этом компьютере."
                        : "На этом компьютере WindowsSandbox.exe не обнаружен; профиль можно открыть только на совместимом компьютере с установленной Windows Sandbox.";
                    var consent = await new ContentDialog
                    {
                        RequestedTheme = ElementTheme.Dark,
                        Title = "CERBERUS · подготовка Windows Sandbox",
                        Content = new TextBlock { Text = $"{sandboxAvailabilityText} Будет создана локальная копия выбранного файла и профиль Windows Sandbox. Приложение образец не запускает. В профиль попадёт только отдельная копия, смонтированная для чтения; сеть, буфер обмена, принтер, аудио, видео и GPU будут отключены. При открытии профиля гостевой наблюдатель запросит команду RUN внутри Sandbox, затем будет снимать до 512 процессов и до 256 файлов верхнего уровня в каждой из папок Temp/LocalAppData/AppData/ProgramData, а также четыре ключа Run/RunOnce. Сбор ограничен пятью минутами или 10 000 событий. Отчёт остаётся внутри гостевой системы; при закрытии Sandbox он удаляется. Наблюдения периодические и неполные; снимки виртуальной машины не реализованы.", TextWrapping = TextWrapping.Wrap, MaxWidth = 520 },
                        PrimaryButtonText = "Выбрать место профиля",
                        CloseButtonText = "Отмена",
                        DefaultButton = ContentDialogButton.Primary,
                        XamlRoot = Content.XamlRoot
                    }.ShowAsync();
                    if (consent != ContentDialogResult.Primary) return;
                    var profilePicker = new FileSavePicker();
                    profilePicker.FileTypeChoices.Add("Профиль Windows Sandbox", new List<string> { ".wsb" });
                    profilePicker.SuggestedFileName = "AstatRadon-CERBERUS-Offline-Lab";
                    InitializeWithWindow.Initialize(profilePicker, WindowNative.GetWindowHandle(this));
                    var profileFile = await profilePicker.PickSaveFileAsync();
                    if (profileFile is null) return;
                    runToken.ThrowIfCancellationRequested();
                    var stageRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon", "CERBERUS", "Samples");
                    var prepared = await CerberusSandboxProfileBuilder.PrepareAsync(sampleFile.Path, profileFile.Path, stageRoot, runToken);
                    output.Text = $"CERBERUS · профиль подготовлен\n{sandboxAvailabilityText}\nОбразец не запускался приложением.\nSHA-256: {prepared.SampleSha256}\nРазмер: {prepared.SampleBytes:N0} байт\nКопия и наблюдатель для read-only mount: {Path.GetDirectoryName(prepared.StagedSamplePath)}\nПрофиль Windows Sandbox: {prepared.ProfilePath}\n\nОткройте .wsb вручную только на компьютере с Windows Sandbox. В Sandbox наблюдатель запросит точную команду RUN, затем будет снимать до 512 процессов, до 256 файлов верхнего уровня в каждой из папок Temp/LocalAppData/AppData/ProgramData и четыре ключа Run/RunOnce. Запуск копии происходит только внутри Sandbox. Наблюдение ограничено пятью минутами или 10 000 событиями и не является полным монитором. Отчёт остаётся внутри гостя и уничтожается при закрытии Sandbox. Сеть и host clipboard отключены. Не используйте для реальных инцидентов без отдельной проверенной лабораторной политики. VM snapshots не реализованы.";
                }
                else if (entry.Item2 == "yara.scan")
                {
                    var rulesPicker = new FileOpenPicker();
                    rulesPicker.FileTypeFilter.Add(".yar");
                    rulesPicker.FileTypeFilter.Add(".yara");
                    InitializeWithWindow.Initialize(rulesPicker, WindowNative.GetWindowHandle(this));
                    var rulesFile = await rulesPicker.PickSingleFileAsync();
                    if (rulesFile is null) return;
                    var samplePicker = new FileOpenPicker();
                    samplePicker.FileTypeFilter.Add("*");
                    InitializeWithWindow.Initialize(samplePicker, WindowNative.GetWindowHandle(this));
                    var sampleFile = await samplePicker.PickSingleFileAsync();
                    if (sampleFile is null) return;
                    runToken.ThrowIfCancellationRequested();
                    var enginePath = Path.Combine(AppContext.BaseDirectory, "Assets", "Tools", "YARA", "yara64.exe");
                    var scan = await YaraStaticScanner.ScanAsync(enginePath, rulesFile.Path, sampleFile.Path, runToken);
                    latestYaraScan = scan;
                    latestYaraRulesName = rulesFile.Name;
                    shareYaraButton.Visibility = Visibility.Visible;
                    output.Text = $"YARA {scan.EngineVersion} · локальный статический анализ\nПравила: {rulesFile.Name}\nSHA-256 правил: {scan.RulesSha256}\nОбразец: {sampleFile.Name}\nРазмер: {scan.SampleBytes:N0} байт\nSHA-256 образца: {scan.SampleSha256}\nСовпадение: {(scan.Matched ? "да" : "нет") }\n{scan.Output}\n\nРезультат правила не является окончательным выводом о вредоносности. Образец не запускался и не отправлялся.";
                }
                else if (entry.Item2 is "file.inspect" or "file.hash" or "file.signature" or "file.exif" or "pcap.analyze")
                {
                    var picker = new FileOpenPicker();
                    if (entry.Item2 == "pcap.analyze") { picker.FileTypeFilter.Add(".pcap"); picker.FileTypeFilter.Add(".pcapng"); picker.FileTypeFilter.Add(".cap"); }
                    else picker.FileTypeFilter.Add("*");
                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                    var file = await picker.PickSingleFileAsync(); if (file is null) return;
                    runToken.ThrowIfCancellationRequested();
                    var fileInfo = new FileInfo(file.Path); const long maxAnalysisBytes = 100L * 1024 * 1024;
                    if (fileInfo.Length > maxAnalysisBytes) throw new InvalidDataException("Для локального анализа поддерживаются файлы до 100 МиБ.");
                    if (entry.Item2 == "file.exif" && fileInfo.Length > 20L * 1024 * 1024) throw new InvalidDataException("Для анализа EXIF поддерживаются JPEG размером до 20 МиБ.");
                    if (entry.Item2 == "pcap.analyze")
                    {
                        var protocolSelector = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.TextPrimary), BorderBrush = Brush(UiTokens.CardBorder), ItemsSource = new[] { "Все протоколы", "TCP", "UDP", "ICMPv4", "ICMPv6" }, SelectedIndex = 0, MinWidth = 280 };
                        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(protocolSelector, "Фильтр протокола PCAP");
                        var addressSelector = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.TextPrimary), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "IPv4 или IPv6 адрес (необязательно)" };
                        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(addressSelector, "Фильтр IP адреса PCAP");
                        var portSelector = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.TextPrimary), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Порт 0–65535 (необязательно)" };
                        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(portSelector, "Фильтр порта PCAP");
                        var filterPanel = new StackPanel { Spacing = 8, Children = { protocolSelector, addressSelector, portSelector } };
                        var filterChoice = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Фильтр сводки SPECTRE", Content = filterPanel, PrimaryButtonText = "Анализировать", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot }.ShowAsync();
                        if (filterChoice != ContentDialogResult.Primary) return;
                        var selectedProtocol = protocolSelector.SelectedItem as string;
                        var address = string.IsNullOrWhiteSpace(addressSelector.Text) ? null : addressSelector.Text.Trim();
                        ushort? port = null;
                        if (!string.IsNullOrWhiteSpace(portSelector.Text))
                        {
                            if (!ushort.TryParse(portSelector.Text.Trim(), out var parsedPort)) throw new ArgumentException("Порт должен быть числом от 0 до 65535.");
                            port = parsedPort;
                        }
                        var protocol = selectedProtocol is null or "Все протоколы" ? null : selectedProtocol;
                        var packetFilter = protocol is null && address is null && port is null ? null : new PcapPacketFilter(protocol, address, port);
                        await using var capture = new FileStream(file.Path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.SequentialScan);
                        var captureMagic = new byte[4];
                        var magicRead = capture.Read(captureMagic);
                        capture.Position = 0;
                        if (magicRead != captureMagic.Length) throw new InvalidDataException("Файл слишком короткий для заголовка PCAP.");
                        var isPcapNg = captureMagic.AsSpan().SequenceEqual(new byte[] { 0x0A, 0x0D, 0x0D, 0x0A });
                        var captureHash = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(capture, runToken));
                        capture.Position = 0;
                        var report = await Task.Run(() => isPcapNg
                            ? PcapNgMetadataAnalyzer.Analyze(capture, runToken, packetFilter)
                            : PcapMetadataAnalyzer.Analyze(capture, runToken, packetFilter), runToken);
                        latestCaptureReport = report;
                        latestCaptureSha256 = captureHash;
                        latestCaptureGraph = CaptureConnectionGraph.Build(report.TopConnections);
                        captureGraphButton.Visibility = latestCaptureGraph.Edges.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
                        var protocolLines = report.ProtocolCounts.Count == 0 ? "нет распознанных пакетов" : string.Join("\n", report.ProtocolCounts.Select(item => $"  {item.Key}: {item.Value:N0}"));
                        var endpointLines = report.TopEndpoints.Count == 0 ? "нет" : string.Join("\n", report.TopEndpoints.Select(item => $"  {item.Endpoint} · {item.Packets:N0}"));
                        var connectionLines = report.TopConnections.Count == 0 ? "нет распознанных соединений" : string.Join("\n", report.TopConnections.Select(item => $"  {item.Protocol}: {item.Source} → {item.Destination} · {item.Packets:N0}"));
                        var applicationLines = report.ApplicationMetadata.Count == 0 ? "не распознаны" : string.Join("\n", report.ApplicationMetadata.Select(item => $"  {item.Kind}: {item.Value}"));
                        var timelineLines = report.TrafficTimeline.Count == 0 ? "нет датированных пакетов" : string.Join("\n", report.TrafficTimeline.Take(60).Select(item => $"  {item.MinuteUtc:yyyy-MM-dd HH:mm} UTC · {item.Packets:N0} пак."));
                        var timelineNote = report.TrafficTimelineTruncated || report.TrafficTimeline.Count > 60 ? "Показаны первые 60 доступных минут; сводка ограничена 1440 уникальными минутами." : "";
                        output.Text = $"Файл: {file.Name}\nФормат: {report.Format}\nКанальный уровень: {report.LinkType}\nПакетов в файле: {report.PacketCount:N0}\nФильтр протокола: {report.AppliedProtocolFilter ?? "все протоколы"}\nФильтр адреса: {report.AppliedAddressFilter ?? "любой"}\nФильтр порта: {report.AppliedPortFilter?.ToString() ?? "любой"}\nПакетов в сводке: {report.SummaryPacketCount:N0}\nОбрезанных записей: {report.TruncatedPacketCount:N0}\nНераспознанных заголовков: {report.UnclassifiedPacketCount:N0}\nПервый пакет UTC: {report.FirstPacketUtc?.ToString("O") ?? "нет"}\nПоследний пакет UTC: {report.LastPacketUtc?.ToString("O") ?? "нет"}\nАктивность по минутам UTC (отфильтрованные распознанные пакеты):\n{timelineLines}\n{timelineNote}\nПротоколы:\n{protocolLines}\nЧастые адреса/порты:\n{endpointLines}\nСоединения:\n{connectionLines}\nВыбранные поля DNS/HTTP/TLS:\n{applicationLines}\n{(report.DistinctSummaryLimitReached ? "Достигнут предел 20 000 уникальных соединений или полей приложения. Новые значения исключены из сводки." : "")}\n\n{report.Limitations}";
                    }
                    else if (entry.Item2 == "file.hash")
                    {
                        var (hash, byteCount) = await HashLocalFileBoundedAsync(file.Path, maxAnalysisBytes, runToken);
                        output.Text = $"Файл: {file.Name}\nРазмер: {byteCount:N0} байт\nSHA-256: {hash}";
                    }
                    else if (entry.Item2 == "file.inspect")
                    {
                        var (hash, byteCount) = await HashLocalFileBoundedAsync(file.Path, maxAnalysisBytes, runToken);
                        var currentInfo = new FileInfo(file.Path);
                        var binarySummary = "";
                        const long maxBinaryReviewBytes = 16L * 1024 * 1024;
                        if (byteCount <= maxBinaryReviewBytes)
                        {
                            var bytes = await ReadLocalFileBoundedAsync(file.Path, maxBinaryReviewBytes, runToken);
                            try
                            {
                                // Bind the displayed digest to the exact snapshot passed to the parser.
                                hash = Convert.ToHexString(SHA256.HashData(bytes));
                                byteCount = bytes.LongLength;
                                var report = BinaryArtifactInspector.Inspect(bytes);
                                if (report is not null)
                                    binarySummary = $"\n\nСтатический разбор {report.Format} · файл не запускался\nАрхитектура: {report.Architecture}\nМетаданные: {(report.Metadata is null || report.Metadata.Count == 0 ? "не найдены" : string.Join("; ", report.Metadata))}\nСекции: {(report.Sections.Count == 0 ? "не найдены" : string.Join(", ", report.Sections))}\nИмпортируемые библиотеки: {(report.Imports.Count == 0 ? "не найдены или не прочитаны" : string.Join(", ", report.Imports))}\nПервые печатные строки: {(report.PrintableStrings.Count == 0 ? "не найдены" : string.Join(" | ", report.PrintableStrings))}\nПодпись: {report.SignatureInfo}{(report.ParseNote is null ? "" : "\nПримечание: " + report.ParseNote)}";
                            }
                            finally { CryptographicOperations.ZeroMemory(bytes); }
                        }
                        else binarySummary = "\n\nСтруктурный разбор PE/ELF пропущен: для него поддерживаются файлы до 16 МиБ. Файл не запускался и не отправлялся.";
                        output.Text = $"Имя: {file.Name}\nРасширение: {currentInfo.Extension}\nРазмер: {byteCount:N0} байт\nСоздан: {currentInfo.CreationTimeUtc:O}\nИзменён: {currentInfo.LastWriteTimeUtc:O}\nSHA-256: {hash}{binarySummary}";
                    }
                    else if (entry.Item2 == "file.signature")
                    {
                        output.Text = await InspectLocalFileSignatureAsync(file.Name, file.Path, maxAnalysisBytes, runToken);
                    }
                    else
                    {
                        var data = await ReadLocalFileBoundedAsync(file.Path, 20L * 1024 * 1024, runToken);
                        try
                        {
                            output.Text = $"SHA-256: {Convert.ToHexString(SHA256.HashData(data))}\n{JpegExifInspector.InspectJpegExif(file.Name, data)}";
                        }
                        finally { CryptographicOperations.ZeroMemory(data); }
                    }
                }
                else if (entry.Item2 == "logs.file")
                {
                    var picker = new FileOpenPicker(); foreach (var extension in new[] { ".log", ".txt", ".csv" }) picker.FileTypeFilter.Add(extension);
                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this)); var file = await picker.PickSingleFileAsync(); if (file is null) return;
                    runToken.ThrowIfCancellationRequested();
                    byte[] logBytes = await ReadLocalFileBoundedAsync(file.Path, 5L * 1024 * 1024, runToken);
                    long logByteCount = logBytes.LongLength;
                    string text;
                    try { text = Encoding.UTF8.GetString(logBytes); }
                    finally { CryptographicOperations.ZeroMemory(logBytes); }
                    var (lineCount, blankLineCount) = CountLogLines(text);
                    static int Count(string source, string pattern)
                    {
                        var expression = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));
                        int count = 0;
                        for (var match = expression.Match(source); match.Success; match = match.NextMatch()) count++;
                        return count;
                    }
                    output.Text = $"Локальный журнал: {file.Name}\nСтрок: {lineCount:N0}\nРазмер: {logByteCount:N0} байт\nCritical/Fatal: {Count(text, @"\b(critical|fatal|emergency|alert)\b")}\nErrors: {Count(text, @"\b(error|err|failed|failure)\b")}\nWarnings: {Count(text, @"\b(warn|warning)\b")}\nПустых строк: {blankLineCount:N0}\nАнализ выполнялся локально. Содержимое и отдельные строки не показаны и не отправлены.";
                }
                else if (entry.Item2 == "cve.search")
                    output.Text = await SearchNvdAsync(input.Text, runToken);
                else if (entry.Item2 == "cpe.lookup")
                {
                    var cpeResult = await account.LookupCpeVulnerabilitiesAsync(input.Text.Trim(), runToken);
                    var cpeRows = cpeResult.TryGetProperty("results", out var cpeRecords) && cpeRecords.ValueKind == JsonValueKind.Array
                        ? cpeRecords.EnumerateArray().Select(x => $"{(x.TryGetProperty("id", out var id) ? id.GetString() : "CVE неизвестен")} · CVSS {(x.TryGetProperty("score", out var score) ? score.GetString() : "н/д")} {(x.TryGetProperty("severity", out var severity) ? severity.GetString() : "") }\n{(x.TryGetProperty("description", out var description) ? description.GetString() : "Описание отсутствует")}").ToArray()
                        : Array.Empty<string>();
                    output.Text = cpeRows.Length == 0
                        ? "NIST NVD не вернул CVE с applicability match для этого точного CPE. Отсутствие результата не доказывает отсутствие уязвимостей."
                        : $"Источник: NIST NVD · {cpeResult.GetProperty("cpe").GetString()}\nСовпадение: NVD пометил CPE как уязвимый в applicability statement. Проверьте конфигурацию и условия версии вручную.\n\n" + string.Join("\n\n", cpeRows);
                }
                else if (entry.Item2 == "epss.lookup")
                {
                    var epss = await account.LookupEpssAsync(input.Text.Trim(), runToken);
                    var results = epss.TryGetProperty("results", out var records) && records.ValueKind == JsonValueKind.Array
                        ? records.EnumerateArray().Select(x => $"{(x.TryGetProperty("cve", out var id) ? id.GetString() : "CVE неизвестен")} · EPSS {(x.TryGetProperty("epss", out var score) ? score.GetString() : "н/д")} · percentile {(x.TryGetProperty("percentile", out var percentile) ? percentile.GetString() : "н/д")} · дата {(x.TryGetProperty("date", out var date) ? date.GetString() : "н/д")}").ToArray()
                        : Array.Empty<string>();
                    output.Text = results.Length == 0 ? "FIRST EPSS: оценки для указанных CVE не найдены." : "Источник: FIRST EPSS. Оценка описывает вероятность наблюдения эксплуатации, а не критичность и не подтверждение применимости CVE к активу.\n\n" + string.Join("\n", results);
                }
                else if (entry.Item2 == "rdap.lookup")
                    output.Text = await SearchRdapAsync(input.Text, runToken);
                else if (entry.Item2 == "ripe.ip")
                    output.Text = await SearchRipeNetworkAsync(input.Text, runToken);
                else if (entry.Item2 == "ripe.asn")
                    output.Text = await SearchRipeAsnAsync(input.Text, runToken);
                else if (entry.Item2 == "cert.search")
                    output.Text = await SearchCertificatesAsync(input.Text, runToken);
                else if (entry.Item2 == "kev.feed")
                    output.Text = await SearchCisaKevAsync(input.Text, runToken);
                else if (entry.Item2 == "threatfox.lookup")
                    output.Text = await SearchThreatFoxAsync(input.Text, runToken);
                else if (entry.Item2 == "urlhaus.lookup")
                    output.Text = await SearchUrlhausAsync(input.Text, runToken);
                else if (entry.Item2 == "system.security.audit")
                    output.Text = await RunWindowsSecurityAuditAsync(runToken);
                else if (entry.Item2 == "profile.lookup")
                    output.Text = await ReadPublicProfileAsync(input.Text, runToken);
                else if (entry.Item2 == "source.verify")
                    output.Text = await VerifyPublicSourceAsync(input.Text, runToken);
                else if (entry.Item2 == "ping.monitor")
                    output.Text = await PingMonitorAsync(input.Text, runToken);
                else if (entry.Item2 == "network.trace")
                    output.Text = await TraceRouteAsync(input.Text, runToken);
                else if (entry.Item2 == "port.audit")
                    output.Text = await AuthorizedPortAuditAsync(input.Text, runToken);
                else if (entry.Item2 == "service.inspect")
                    output.Text = await InspectAuthorizedServicesAsync(input.Text, runToken);
                else if (entry.Item2 == "http.inspect")
                    output.Text = await App.Services.GetRequiredService<AuthorizedHttpHeaderChecker>().InspectAsync(input.Text, runToken);
                else if (entry.Item2 == "tls.inspect")
                    output.Text = await App.Services.GetRequiredService<AuthorizedHttpHeaderChecker>().InspectTlsAsync(input.Text, runToken);
                else if (entry.Item2 == "web.audit")
                {
                    var checker = App.Services.GetRequiredService<AuthorizedHttpHeaderChecker>();
                    var scope = input.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    if (scope.Length != 2) throw new ArgumentException("Укажите HTTPS URL и точный разрешённый hostname, каждый на отдельной строке.");
                    var headers = await checker.InspectAsync(input.Text, runToken);
                    var tls = await checker.InspectTlsAsync(scope[1] + "\n" + scope[1], runToken);
                    output.Text = "Параметры HTTPS · заголовки ответа\n" + headers + "\n\nСертификат TLS\n" + tls;
                }
                else if (entry.Item2 is "system.info" or "system.processes" or "regex.test" or "timestamp.convert" or "dns.lookup" or "url.inspect" or "headers.inspect" or "cookies.inspect")
                {
                    var localInput = input.Text;
                    output.Text = await Task.Run(() => RunLocalArsenal(entry.Item2, localInput), runToken);
                }
                else
                {
                    var source = entry.Item2 == "bytes" && string.IsNullOrWhiteSpace(input.Text) ? "32" : input.Text;
                    var progress = new Progress<ToolRunProgress>(step =>
                    {
                        if (activeRun is not null && !runToken.IsCancellationRequested)
                            runIndicator.Text = $"● {step.Message} · этапы {step.CompletedStages}/{ToolRunProgress.TotalStages}" + (step.IsIndeterminate ? " · объём работы неизвестен" : "");
                    });
                    latestStructuredResult = await ToolExecutionSession.RunAsync(entry.Item2, source, progress, runToken);
                    output.Text = latestStructuredResult.Result;
                }
                runToken.ThrowIfCancellationRequested();
                if (latestStructuredResult is null && !string.IsNullOrWhiteSpace(output.Text))
                    latestStructuredResult = ToolExecutionResult.FromResult(entry.Item2, input.Text.Length, output.Text, runStartedAt);
                if (historyEnabled)
                {
                    var key = Key(entry); recent.Remove(key); recent.Insert(0, key); if (recent.Count > 20) recent.RemoveRange(20, recent.Count - 20);
                    try { await localStore.SetSettingAsync("arsenal:recent", string.Join('\n', recent)); }
                    catch (Exception ex) { status.Text = "Инструмент выполнен, но история не сохранена: " + Explain(ex); }
                }
                status.Text = entry.Item2 switch { "dns.lookup" => "Готово · системный DNS", "rdap.lookup" => "Готово · публичный RDAP", "ripe.ip" => "Готово · RIPEstat routing", "ripe.asn" => "Готово · RIPEstat AS Overview", "service.inspect" => "Готово · только явные порты", "port.audit" => "Готово · проверка разрешённых портов", "ping.monitor" => "Готово · сетевой Ping", "network.trace" => "Готово · трассировка маршрута", "source.verify" => "Готово · публичный HTTPS/TLS", "http.inspect" or "headers.inspect" => "Готово · HTTP-заголовки", "tls.inspect" => "Готово · TLS-сертификат", "web.audit" => "Готово · проверка веб-безопасности", "threatfox.lookup" => "Готово · ThreatFox", "urlhaus.lookup" => "Готово · URLhaus", "logs.file" => "Готово · локальный журнал", "pcap.analyze" => "Готово · локальный PCAP", "cert.search" => "Готово · Certificate Transparency", "kev.feed" => "Готово · CISA KEV", "cve.search" => "Готово · NIST NVD", "cpe.lookup" => "Готово · NIST NVD CPE", "epss.lookup" => "Готово · FIRST EPSS", _ => "Готово · операция выполнена" };
            }
            catch (OperationCanceledException) { output.Text = ""; status.Text = "Операция отменена или превысила лимит времени. Незавершённый результат не сохранён."; }
            catch (Exception ex)
            {
                output.Text = "";
                status.Text = "Не выполнено: " + ToolExecutionErrorDisplayText.Describe(ex);
            }
            finally
            {
                runProgress.Visibility = Visibility.Collapsed;
                runIndicator.Text = "● Выполняется…";
                runIndicator.Visibility = Visibility.Collapsed;
                cancelRun.Visibility = Visibility.Collapsed;
                activeRun?.Dispose();
                activeRun = null;
            }
        };
        Button? historyButton = null;
        historyButton = Button("", async () =>
        {
            historyEnabled = !historyEnabled;
            try { await localStore.SetSettingAsync("arsenal:history-enabled", historyEnabled ? "true" : "false"); }
            catch (Exception ex) { status.Text = "Настройка истории действует только в этом сеансе: " + Explain(ex); }
            if (!historyEnabled)
            {
                recent.Clear();
                try { await localStore.SetSettingAsync("arsenal:recent", ""); }
                catch (Exception ex) { status.Text = "История очищена в памяти, но её запись в настройки не удалась: " + Explain(ex); }
                status.Text = "История выключена и очищена. В ней были только названия инструментов; ввод и результаты не сохраняются.";
            }
            else status.Text = "Локальная история включена. Сохраняются только названия инструментов, без ввода и результатов.";
            if (historyButton is { } historyToggle) historyToggle.Content = historyEnabled ? "История включена · очистить и выключить" : "История выключена · включить";
            RefreshCatalog();
        });
        historyButton.Content = historyEnabled ? "История включена · очистить и выключить" : "История выключена · включить";
        selector.Children.Add(historyButton);
        body.Children.Add(Button("Выполнить выбранный инструмент", () => runSelectedToolAsync()));

        await BuildImportedLinuxToolsSectionAsync();
    }

    private async Task BuildImportedLinuxToolsSectionAsync()
    {
        Card("Импортированные Linux-инструменты · WSL", "ZIP-пакеты хранятся локально. Импорт не подтверждает безопасность кода. Запуск выполняет выбранный скрипт от имени пользователя WSL; он может читать и изменять файлы дистрибутива и доступные Windows-диски, а также использовать сеть. Ограничение времени не является песочницей. Запускайте только код из источника, которому доверяете.");

        var viewModel = vm;
        await viewModel.LoadImportedPackagesAsync();
        var packagePicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Импортированные ZIP-пакеты", MinWidth = 240 };
        var distroPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Дистрибутив WSL", MinWidth = 180 };
        var entryPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Файл .py или .sh", MinWidth = 240 };
        var runtimePicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 140 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(runtimePicker, "Среда выполнения скрипта WSL");
        var runtimeStatus = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextMuted), VerticalAlignment = VerticalAlignment.Center };
        var output = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Вывод WSL появится здесь", AcceptsReturn = true, IsReadOnly = true, MinHeight = 120, TextWrapping = TextWrapping.Wrap };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(packagePicker, "Импортированный Linux ZIP-пакет");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(distroPicker, "Дистрибутив WSL");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(entryPicker, "Файл запуска Linux-инструмента");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(runtimePicker, "Среда запуска Linux-инструмента");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(output, "Вывод Linux-инструмента");

        packagePicker.ItemsSource = viewModel.ImportedPackages;
        packagePicker.DisplayMemberPath = nameof(ImportedToolPackage.Name);
        distroPicker.ItemsSource = viewModel.LinuxDistros;
        entryPicker.ItemsSource = viewModel.LinuxEntryFiles;
        runtimePicker.Items.Add(new ComboBoxItem { Content = "Python 3", Tag = "python3" });
        runtimePicker.Items.Add(new ComboBoxItem { Content = "Bash", Tag = "bash" });
        runtimePicker.SelectedIndex = viewModel.SelectedLinuxRuntime == "bash" ? 1 : 0;
        runtimeStatus.Text = viewModel.LinuxRuntimeStatus;
        output.Text = viewModel.LinuxToolOutput;

        var refresh = Button("Проверить WSL", async () =>
        {
            await viewModel.RefreshLinuxRuntimeAsync();
            runtimeStatus.Text = viewModel.LinuxRuntimeStatus;
            distroPicker.SelectedItem = viewModel.SelectedLinuxDistro;
        });
        var import = Button("Импортировать ZIP…", async () =>
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".zip");
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSingleFileAsync();
            if (file is null) return;
            await viewModel.ImportToolArchiveAsync(file.Path);
            packagePicker.SelectedItem = viewModel.SelectedImportedPackage;
        });
        var remove = Button("Удалить пакет", async () =>
        {
            if (viewModel.SelectedImportedPackage is not { } selected) return;
            var confirmation = await new ContentDialog
            {
                RequestedTheme = ElementTheme.Dark,
                Title = "Удалить импортированный ZIP?",
                Content = $"Пакет «{selected.Name}» будет удалён из локального каталога.",
                PrimaryButtonText = "Удалить пакет",
                CloseButtonText = "Отмена",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = Content.XamlRoot
            }.ShowAsync();
            if (confirmation != ContentDialogResult.Primary) return;
            await viewModel.RemoveImportedToolCommand.ExecuteAsync(null);
            packagePicker.SelectedItem = null;
        });

        packagePicker.SelectionChanged += async (_, _) =>
        {
            await viewModel.SelectImportedPackageAsync(packagePicker.SelectedItem as ImportedToolPackage);
            entryPicker.SelectedItem = viewModel.SelectedLinuxEntryFile;
        };
        distroPicker.SelectionChanged += (_, _) => viewModel.SelectedLinuxDistro = distroPicker.SelectedItem as string;
        entryPicker.SelectionChanged += (_, _) => viewModel.SelectedLinuxEntryFile = entryPicker.SelectedItem as string;
        runtimePicker.SelectionChanged += (_, _) =>
        {
            if (runtimePicker.SelectedItem is ComboBoxItem selected && selected.Tag is string runtime)
                viewModel.SelectedLinuxRuntime = runtime;
        };

        var launch = Button("Запустить выбранный файл в WSL…", async () =>
        {
            if (viewModel.SelectedImportedPackage is not { } selectedPackage ||
                string.IsNullOrWhiteSpace(viewModel.SelectedLinuxDistro) ||
                string.IsNullOrWhiteSpace(viewModel.SelectedLinuxEntryFile))
            {
                status.Text = "Выберите ZIP-пакет, дистрибутив WSL и файл запуска.";
                return;
            }
            var confirmation = await new ContentDialog
            {
                RequestedTheme = ElementTheme.Dark,
                Title = "Запустить непроверенный код?",
                Content = $"Файл: {viewModel.SelectedLinuxEntryFile}\nПакет: {selectedPackage.Name}\nДистрибутив: {viewModel.SelectedLinuxDistro}\n\nСкрипт получит права пользователя этого WSL-дистрибутива. Он может обращаться к доступным файлам Windows (в том числе через /mnt/c), файлам Linux и сети. AstatRadon не изолирует процесс. Продолжайте только если лично проверили источник и содержимое пакета.",
                PrimaryButtonText = "Всё равно запустить",
                CloseButtonText = "Отмена",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = Content.XamlRoot
            }.ShowAsync();
            if (confirmation != ContentDialogResult.Primary) return;
            await viewModel.RunSelectedLinuxToolAsync();
            output.Text = viewModel.LinuxToolOutput;
        });

        var row = new ResponsiveWrapPanel { Spacing = 8, MinimumItemWidth = 160, MaximumItemWidth = 260 };
        row.Children.Add(import);
        row.Children.Add(packagePicker);
        row.Children.Add(remove);
        body.Children.Add(row);
        body.Children.Add(runtimeStatus);
        var runRow = new ResponsiveWrapPanel { Spacing = 8, MinimumItemWidth = 150, MaximumItemWidth = 260, Margin = new Thickness(0, 8, 0, 8) };
        runRow.Children.Add(refresh);
        runRow.Children.Add(distroPicker);
        runRow.Children.Add(entryPicker);
        runRow.Children.Add(runtimePicker);
        runRow.Children.Add(launch);
        body.Children.Add(runRow);
        body.Children.Add(output);

        if (viewModel.SelectedImportedPackage is { } currentPackage)
            packagePicker.SelectedItem = viewModel.ImportedPackages.FirstOrDefault(item => item.Id == currentPackage.Id);
        else if (viewModel.ImportedPackages.Count > 0)
            packagePicker.SelectedIndex = 0;
        await viewModel.RefreshLinuxRuntimeAsync();
        runtimeStatus.Text = viewModel.LinuxRuntimeStatus;
        distroPicker.SelectedItem = viewModel.SelectedLinuxDistro;
    }

    private async Task BuildArsenalPageAsync()
    {
        try { await BuildArsenalAsync(); }
        catch (Exception ex)
        {
            var detail = $"{ex.GetType().Name} · 0x{ex.HResult:X8} · {Safe(ex.Message)}";
            Card("Arsenal не загрузился", detail);
            status.Text = "Не удалось загрузить каталог Arsenal: " + detail;
        }
    }

    private static string RunLocalArsenal(string operation, string input) => operation switch
    {
        "system.info" => $"ОС: {RuntimeInformation.OSDescription}\nАрхитектура ОС: {RuntimeInformation.OSArchitecture}\nАрхитектура процесса: {RuntimeInformation.ProcessArchitecture}\n.NET: {RuntimeInformation.FrameworkDescription}\nКомпьютер: {Environment.MachineName}\nПроцессоры: {Environment.ProcessorCount}\n64-битная ОС: {Environment.Is64BitOperatingSystem}\nПапка приложения: {AppContext.BaseDirectory}",
        "system.processes" => string.Join(Environment.NewLine, Process.GetProcesses().OrderBy(p => p.ProcessName).Select(p =>
        {
            try { return $"{p.Id,7}  {p.ProcessName,-32}  {p.WorkingSet64 / 1024 / 1024,6:N0} MiB"; }
            catch { return $"{p.Id,7}  {p.ProcessName,-32}  недоступно"; }
            finally { p.Dispose(); }
        }).Take(250)),
        "regex.test" => RunRegexTest(input),
        "timestamp.convert" => ConvertTimestamp(input),
        "dns.lookup" => LookupDns(input),
        "url.inspect" => InspectUrl(input),
        "headers.inspect" => InspectHeaders(input),
        "cookies.inspect" => InspectCookies(input),
        _ => throw new ArgumentException("Неизвестный локальный инструмент.")
    };

    private static async Task<string> RunWindowsSecurityAuditAsync(CancellationToken cancellationToken)
    {
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Проверка состояния Windows доступна только в Windows.");
        cancellationToken.ThrowIfCancellationRequested();
        var powershell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "WindowsPowerShell", "v1.0", "powershell.exe");
        if (!File.Exists(powershell)) throw new FileNotFoundException("Windows PowerShell не найден; состояние защиты не проверено.");

        const string script = @"
$ErrorActionPreference = 'Stop'
$defenderAvailable = $false
$defender = $null
try {
  $d = Get-MpComputerStatus -ErrorAction Stop
  $defenderAvailable = $true
  $defender = [ordered]@{
    antivirusEnabled = [bool]$d.AntivirusEnabled
    realTimeProtectionEnabled = [bool]$d.RealTimeProtectionEnabled
    signaturesUpdated = [bool]$d.AntivirusSignatureVersion
    signatureUpdatedAt = if ($d.AntivirusSignatureLastUpdated) { $d.AntivirusSignatureLastUpdated.ToUniversalTime().ToString('o') } else { $null }
  }
} catch { }
$firewallAvailable = $false
$firewall = @()
try {
  $firewall = @(Get-NetFirewallProfile -PolicyStore ActiveStore -ErrorAction Stop | Select-Object Name, Enabled, DefaultInboundAction, DefaultOutboundAction)
  $firewallAvailable = $firewall.Count -gt 0
} catch { }
[ordered]@{ defenderAvailable = $defenderAvailable; defender = $defender; firewallAvailable = $firewallAvailable; firewall = $firewall } | ConvertTo-Json -Depth 4 -Compress
";
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
        var start = new ProcessStartInfo
        {
            FileName = powershell,
            Arguments = "-NoLogo -NoProfile -NonInteractive -EncodedCommand " + encoded,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using var process = new Process { StartInfo = start };
        if (!process.Start()) throw new InvalidOperationException("Не удалось запустить локальную проверку Windows Security.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch { }
            using var reapTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            try { await process.WaitForExitAsync(reapTimeout.Token); }
            catch (OperationCanceledException) { throw new TimeoutException("Дочерний процесс проверки не завершился после команды остановки; результат не готов."); }
            if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
            throw new TimeoutException("Проверка Defender и Firewall превысила 10 секунд; результат не готов.");
        }
        var json = await process.StandardOutput.ReadToEndAsync();
        _ = await process.StandardError.ReadToEndAsync();
        if (json.Length is 0 or > 16_384) throw new InvalidDataException("Windows Security вернул пустой или слишком большой ответ.");
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        static bool Flag(JsonElement item, string name) => item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;
        var lines = new List<string> { "Локальная проверка Windows Security · только чтение", "Данные не отправлялись в сеть." };
        var defenderAvailable = Flag(root, "defenderAvailable");
        lines.Add(defenderAvailable ? "Microsoft Defender:" : "Microsoft Defender: состояние недоступно (модуль или разрешение Windows отсутствует).");
        if (defenderAvailable && root.TryGetProperty("defender", out var defender) && defender.ValueKind == JsonValueKind.Object)
        {
            lines.Add($"  Антивирус активен: {(Flag(defender, "antivirusEnabled") ? "да" : "нет")}");
            lines.Add($"  Защита в реальном времени: {(Flag(defender, "realTimeProtectionEnabled") ? "да" : "нет")}");
            var updatedAt = defender.TryGetProperty("signatureUpdatedAt", out var updated) && updated.ValueKind == JsonValueKind.String ? updated.GetString() : null;
            lines.Add($"  Обновление сигнатур: {(Flag(defender, "signaturesUpdated") ? "версия доступна" : "нет данных")}{(string.IsNullOrWhiteSpace(updatedAt) ? "" : " · " + updatedAt)}");
        }
        if (Flag(root, "firewallAvailable") && root.TryGetProperty("firewall", out var profiles) && profiles.ValueKind == JsonValueKind.Array)
        {
            lines.Add("Профили Windows Firewall:");
            foreach (var profile in profiles.EnumerateArray())
            {
                var name = profile.TryGetProperty("Name", out var n) ? n.GetString() : "неизвестно";
                var enabled = Flag(profile, "Enabled");
                var inbound = profile.TryGetProperty("DefaultInboundAction", out var i) ? i.ToString() : "неизвестно";
                var outbound = profile.TryGetProperty("DefaultOutboundAction", out var o) ? o.ToString() : "неизвестно";
                lines.Add($"  {name}: {(enabled ? "включён" : "выключен")} · входящие по умолчанию: {inbound} · исходящие: {outbound}");
            }
        }
        else lines.Add("Windows Firewall: состояние профилей недоступно.");
        return string.Join(Environment.NewLine, lines);
    }

    private async Task<string> ReadPublicProfileAsync(string input, CancellationToken cancellationToken)
    {
        var username = input.Trim();
        if (username.Length is < 1 or > 40 || !Regex.IsMatch(username, @"\A[A-Za-z0-9_.-]+\z", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)))
            throw new ArgumentException("Введите точное имя пользователя (1–40 символов: буквы, цифры, точка, дефис или подчёркивание).");
        var profile = await api.GetProfileAsync(username, cancellationToken);
        var lines = new List<string>
        {
            "Публичный профиль AstatRadon · серверные настройки приватности соблюдены",
            $"Имя: {profile.DisplayName ?? profile.Username}",
            $"Имя пользователя: {profile.Username}",
            $"ASTAT ID: #{profile.AstatId:D15}",
            $"Роль: {RoleCatalog.RussianName(profile.Role)}",
            $"Регистрация: {profile.CreatedAt.ToLocalTime():yyyy-MM-dd}"
        };
        static void Add(List<string> target, string label, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) target.Add($"{label}: {value}");
        }
        Add(lines, "О себе", profile.About);
        Add(lines, "Специализация", profile.Specialization);
        Add(lines, "Навыки", profile.Skills is { Length: > 0 } skills ? string.Join(", ", skills) : null);
        Add(lines, "Языки программирования", profile.Languages is { Length: > 0 } languages ? string.Join(", ", languages) : null);
        Add(lines, "Операционные системы", profile.OperatingSystems is { Length: > 0 } systems ? string.Join(", ", systems) : null);
        Add(lines, "Интересы", profile.Interests is { Length: > 0 } interests ? string.Join(", ", interests) : null);
        Add(lines, "GitHub", profile.Github);
        Add(lines, "Опыт", profile.Experience);
        if (profile.Level is int level) lines.Add($"Уровень: {level}{(profile.Rank is null ? "" : " · " + LocalizeRank(profile.Rank))}");
        if (profile.Achievements is { Length: > 0 } achievements)
        {
            lines.Add("Публичные серверные достижения:");
            lines.AddRange(achievements.Take(20).Select(item => $"  • {AchievementDisplayText.Title(item.Title)} · {AchievementDisplayText.Rarity(item.Rarity)}"));
        }
        if (!string.IsNullOrWhiteSpace(profile.AvatarData)) lines.Add("Публичный аватар: доступен");
        if (!string.IsNullOrWhiteSpace(profile.BannerData)) lines.Add("Публичный баннер: доступен");
        return string.Join(Environment.NewLine, lines);
    }

    private static async Task<string> VerifyPublicSourceAsync(string input, CancellationToken cancellationToken)
    {
        var rows = input.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (rows.Length != 2 || !Uri.TryCreate(rows[0], UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || uri.Port != 443 || !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Fragment)
            || !string.Equals(uri.IdnHost.TrimEnd('.'), rows[1].Trim().TrimEnd('.'), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Укажите HTTPS URL на порту 443 и точный hostname на второй строке. Учётные данные и фрагменты URL запрещены.");
        if (!IsPublicLookupHost(uri.IdnHost)) throw new ArgumentException("Source Verification разрешает только публичные DNS-хосты и публичные IP-адреса.");

        await SourceVerificationGate.WaitAsync(cancellationToken);
        try
        {
            var delay = TimeSpan.FromSeconds(3) - (DateTimeOffset.UtcNow - lastSourceVerification);
            if (delay > TimeSpan.Zero) await Task.Delay(delay, cancellationToken);
            lastSourceVerification = DateTimeOffset.UtcNow;

            IPAddress[] addresses = IPAddress.TryParse(uri.IdnHost, out var literal)
                ? [literal]
                : await Dns.GetHostAddressesAsync(uri.IdnHost, cancellationToken);
            if (addresses.Length == 0 || addresses.Any(address => !IsPublicLookupHost(address.ToString())))
                throw new InvalidOperationException("DNS вернул частный, локальный или зарезервированный адрес. Запрос отменён.");
            var pinnedAddress = addresses[0];

            string? certSubject = null, certIssuer = null, certFingerprint = null, certExpiry = null;
            using var handler = new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false, UseProxy = false, ConnectTimeout = TimeSpan.FromSeconds(5) };
            handler.ConnectCallback = async (context, cancellationToken) =>
            {
                if (context.DnsEndPoint.Port != 443) throw new InvalidOperationException("Разрешено соединение только с HTTPS-портом 443.");
                var socket = new TcpClient(pinnedAddress.AddressFamily) { NoDelay = true };
                try
                {
                    await socket.ConnectAsync(pinnedAddress, 443, cancellationToken);
                    return socket.GetStream();
                }
                catch { socket.Dispose(); throw; }
            };
            handler.SslOptions.RemoteCertificateValidationCallback = (_, certificate, _, errors) =>
            {
                if (certificate is not null)
                {
                    using var parsed = new System.Security.Cryptography.X509Certificates.X509Certificate2(certificate);
                    certSubject = parsed.Subject;
                    certIssuer = parsed.Issuer;
                    certFingerprint = parsed.GetCertHashString(HashAlgorithmName.SHA256);
                    certExpiry = parsed.NotAfter.ToUniversalTime().ToString("O");
                }
                return TlsCertificatePolicy.IsTrusted(errors);
            };
            using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(10) };
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.UserAgent.ParseAdd("AstatRadon-Source-Verification/1.0");
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            var headers = new[] { "Strict-Transport-Security", "Content-Security-Policy", "X-Content-Type-Options", "X-Frame-Options", "Referrer-Policy", "Permissions-Policy" }
                .Select(name => new { name, present = response.Headers.Contains(name) || response.Content.Headers.Contains(name) });
            return JsonSerializer.Serialize(new
            {
                source = uri.GetLeftPart(UriPartial.Authority),
                resolvedAddress = pinnedAddress.ToString(),
                dnsAddressesChecked = addresses.Length,
                tlsCertificateTrusted = certFingerprint is not null,
                certificateSubject = certSubject,
                certificateIssuer = certIssuer,
                certificateSha256 = certFingerprint,
                certificateExpiresUtc = certExpiry,
                httpStatus = (int)response.StatusCode,
                redirectFollowed = false,
                securityHeaders = headers,
                responseBodyRead = false,
                notice = "Одна проверка публичного источника. HTTP-тело не загружалось. Сертификат и заголовки не подтверждают достоверность содержания или репутацию владельца домена."
            }, new JsonSerializerOptions { WriteIndented = true });
        }
        finally { SourceVerificationGate.Release(); }
    }

    private static async Task<string> PingMonitorAsync(string input, CancellationToken cancellationToken)
    {
        var host = input.Trim();
        if (host.Length is < 1 or > 253 || host.Any(char.IsWhiteSpace)) throw new ArgumentException("Введите один IP-адрес или доменное имя.");
        using var ping = new System.Net.NetworkInformation.Ping();
        var payload = new byte[32];
        var lines = new List<string>();
        for (var i = 1; i <= 4; i++)
        {
            try
            {
                var reply = await ping.SendPingAsync(host, TimeSpan.FromMilliseconds(1200), payload, null!, cancellationToken);
                lines.Add(reply.Status == System.Net.NetworkInformation.IPStatus.Success
                    ? $"Проба {i}: {reply.Address} · {reply.RoundtripTime} мс"
                    : $"Проба {i}: {reply.Status}");
            }
            catch (Exception ex) when (ex is PingException or TimeoutException or System.Net.Sockets.SocketException)
            { lines.Add($"Проба {i}: тайм-аут или ошибка сети"); }
        }
        return $"Ping · {host} · 4 пробы, тайм-аут 1,2 с\n" + string.Join("\n", lines);
    }

    private static async Task<string> TraceRouteAsync(string input, CancellationToken cancellationToken)
    {
        var host = input.Trim();
        if (host.Length is < 1 or > 253 || host.Any(char.IsWhiteSpace)) throw new ArgumentException("Введите один IP-адрес или доменное имя.");
        IPAddress address;
        if (IPAddress.TryParse(host, out var parsed)) address = parsed;
        else
        {
            var resolved = await Dns.GetHostAddressesAsync(host, cancellationToken);
            address = resolved.FirstOrDefault(x => x.AddressFamily == AddressFamily.InterNetwork)
                ?? throw new InvalidOperationException("Для traceroute сейчас поддерживаются IPv4 адреса; IPv4 для этого имени не найден.");
        }
        if (address.AddressFamily != AddressFamily.InterNetwork) throw new ArgumentException("Traceroute сейчас поддерживает IPv4.");
        using var ping = new System.Net.NetworkInformation.Ping();
        var payload = new byte[32];
        var lines = new List<string> { $"Traceroute · {host} → {address} · максимум 20 переходов" };
        for (var ttl = 1; ttl <= 20; ttl++)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                var reply = await ping.SendPingAsync(address, TimeSpan.FromMilliseconds(1000), payload, new System.Net.NetworkInformation.PingOptions(ttl, true), cancellationToken);
                lines.Add(reply.Status == System.Net.NetworkInformation.IPStatus.TtlExpired
                    ? $"{ttl,2}  {reply.Address}  {watch.ElapsedMilliseconds} мс"
                    : reply.Status == System.Net.NetworkInformation.IPStatus.Success
                        ? $"{ttl,2}  {reply.Address}  {watch.ElapsedMilliseconds} мс · достигнута цель"
                        : $"{ttl,2}  *  {reply.Status}");
                if (reply.Status == System.Net.NetworkInformation.IPStatus.Success) break;
            }
            catch (Exception ex) when (ex is PingException or TimeoutException or System.Net.Sockets.SocketException)
            { lines.Add($"{ttl,2}  *  тайм-аут"); }
        }
        return string.Join("\n", lines);
    }

    private static async Task<string> AuthorizedPortAuditAsync(string input, CancellationToken cancellationToken)
    {
        var lines = input.Split('\n', 2, StringSplitOptions.TrimEntries);
        if (lines.Length != 2) throw new ArgumentException("Первая строка — адрес цели, вторая — явный список портов через запятую (например: 22,80,443).");
        var host = lines[0].TrimEnd('\r');
        if (host.Length is < 1 or > 253 || host.Any(char.IsWhiteSpace)) throw new ArgumentException("Введите один IP-адрес или доменное имя.");
        var ports = lines[1].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(p => int.TryParse(p, out var port) ? port : 0).Distinct().ToArray();
        if (ports.Length is < 1 or > 32 || ports.Any(p => p is < 1 or > 65535)) throw new ArgumentException("Разрешено указать от 1 до 32 явных TCP-портов (1–65535).");
        IPAddress[] addresses;
        if (IPAddress.TryParse(host, out var parsed)) addresses = [parsed];
        else addresses = await Dns.GetHostAddressesAsync(host, cancellationToken);
        var address = addresses.FirstOrDefault(x => x.AddressFamily == AddressFamily.InterNetwork) ?? addresses.FirstOrDefault()
            ?? throw new InvalidOperationException("Имя не разрешилось в IP-адрес.");
        using var gate = new SemaphoreSlim(4, 4);
        var results = await Task.WhenAll(ports.Order().Select(async port =>
        {
            await gate.WaitAsync(cancellationToken);
            try
            {
                using var socket = new TcpClient(address.AddressFamily);
                using var connectTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                connectTimeout.CancelAfter(TimeSpan.FromMilliseconds(900));
                await socket.ConnectAsync(address, port, connectTimeout.Token);
                return $"TCP/{port}: открыт";
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return $"TCP/{port}: тайм-аут / фильтрация"; }
            catch (SocketException ex) { return $"TCP/{port}: {(ex.SocketErrorCode == SocketError.ConnectionRefused ? "закрыт" : "недоступен · " + ex.SocketErrorCode)}"; }
            finally { gate.Release(); }
        }));
        return $"Ограниченный TCP-аудит · {host} ({address}) · {ports.Length} указанных портов · запросы ограничены до 4 одновременно\n" + string.Join("\n", results);
    }

    private static async Task<string> InspectAuthorizedServicesAsync(string input, CancellationToken cancellationToken)
    {
        var lines=input.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
        if(lines.Length!=2)throw new ArgumentException("Первая строка — hostname/IP, вторая — явные TCP-порты через запятую.");
        var host=lines[0];if(host.Length>253||host.Any(char.IsWhiteSpace))throw new ArgumentException("Некорректный hostname/IP.");
        var ports=lines[1].Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(x=>int.TryParse(x,out var n)?n:0).Distinct().ToArray();
        if(ports.Length is <1 or >16||ports.Any(p=>p is <1 or >65535))throw new ArgumentException("Укажите от 1 до 16 явных TCP-портов.");
        IPAddress[] addresses=IPAddress.TryParse(host,out var parsed)?[parsed]:await Dns.GetHostAddressesAsync(host, cancellationToken);
        var address=addresses.FirstOrDefault(x=>x.AddressFamily==AddressFamily.InterNetwork)??addresses.FirstOrDefault()??throw new InvalidOperationException("Имя не разрешилось в IP-адрес.");
        using var gate=new SemaphoreSlim(4,4);
        var results=await Task.WhenAll(ports.Order().Select(async port=>
        {
            await gate.WaitAsync(cancellationToken);
            try
            {
                using var client=new TcpClient(address.AddressFamily);using var connectTimeout=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);connectTimeout.CancelAfter(TimeSpan.FromMilliseconds(900));await client.ConnectAsync(address,port,connectTimeout.Token);
                using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);timeout.CancelAfter(TimeSpan.FromMilliseconds(900));var buffer=new byte[512];
                try{var read=await client.GetStream().ReadAsync(buffer.AsMemory(),timeout.Token);if(read==0)return $"TCP/{port}: соединено; сервер не прислал приветствие.";var banner=Encoding.ASCII.GetString(buffer,0,read);banner=new string(banner.Where(c=>c=='\t'||c=='\r'||c=='\n'||c>=32&&c<=126).Take(220).ToArray()).Trim();return $"TCP/{port}: соединено; начальный баннер: {(banner.Length==0?"нечитаемый/пустой":banner)}";}
                catch(OperationCanceledException) when (!cancellationToken.IsCancellationRequested){return $"TCP/{port}: соединено; баннер не получен за 900 мс.";}
                catch(IOException){return $"TCP/{port}: соединено; баннер недоступен.";}
            }
            catch(OperationCanceledException) when (!cancellationToken.IsCancellationRequested){return $"TCP/{port}: тайм-аут/фильтрация.";}
            catch(SocketException ex){return $"TCP/{port}: {(ex.SocketErrorCode==SocketError.ConnectionRefused?"закрыт":"недоступен · "+ex.SocketErrorCode)}";}
            finally{gate.Release();}
        }));
        return $"Service Inspector · {host} ({address}) · только явные порты · сетевые данные не отправлялись; выполнены TCP connect/read · проверка подтверждена владельцем/оператором\n"+string.Join("\n",results);
    }

    private static string RunRegexTest(string input)
    {
        var separator = input.IndexOf('\n');
        if (separator <= 0) throw new ArgumentException("Первая строка — регулярное выражение, остальные строки — проверяемый текст.");
        var pattern = input[..separator].TrimEnd('\r'); var content = input[(separator + 1)..];
        if (pattern.Length > 512 || content.Length > 50_000) throw new ArgumentException("Лимит: выражение до 512 и текст до 50 000 символов.");
        var matches = Regex.Matches(content, pattern, RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));
        return $"Совпадений: {matches.Count}\n" + string.Join("\n", matches.Cast<Match>().Take(100).Select(m => $"{m.Index}: {m.Value}"));
    }

    private static string ConvertTimestamp(string input)
    {
        var value = input.Trim(); if (value.Length == 0) throw new ArgumentException("Введите Unix timestamp (секунды/миллисекунды) или дату ISO 8601.");
        DateTimeOffset date;
        if (long.TryParse(value, out var number)) date = value.Length >= 13 ? DateTimeOffset.FromUnixTimeMilliseconds(number) : DateTimeOffset.FromUnixTimeSeconds(number);
        else if (!DateTimeOffset.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out date)) throw new FormatException("Не удалось распознать timestamp или дату ISO 8601.");
        return $"UTC: {date.UtcDateTime:O}\nЛокально: {date.ToLocalTime():F}\nUnix (секунды): {date.ToUnixTimeSeconds()}\nUnix (миллисекунды): {date.ToUnixTimeMilliseconds()}";
    }

    private static string LookupDns(string input)
    {
        var host = input.Trim(); if (host.Length is 0 or > 253 || host.Any(char.IsWhiteSpace)) throw new ArgumentException("Введите домен или IP-адрес без пробелов.");
        if (Uri.CheckHostName(host) == UriHostNameType.Unknown) throw new ArgumentException("Некорректное имя хоста.");
        var addresses = Dns.GetHostAddressesAsync(host).WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
        return $"Хост: {host}\nАдресов: {addresses.Length}\n" + string.Join("\n", addresses.Select(a => $"{a.AddressFamily}: {a}"));
    }

    private static string InspectUrl(string input)
    {
        if (!Uri.TryCreate(input.Trim(), UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https")) throw new ArgumentException("Введите полный URL с протоколом http:// или https://.");
        var queryKeys = uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries).Select(q => Uri.UnescapeDataString(q.Split('=', 2)[0])).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        return $"Схема: {uri.Scheme}\nХост: {uri.IdnHost}\nПорт: {uri.Port}\nПуть: {uri.AbsolutePath}\nПараметров запроса: {queryKeys.Length}\nИмена параметров: {(queryKeys.Length == 0 ? "нет" : string.Join(", ", queryKeys))}\nФрагмент: {(string.IsNullOrEmpty(uri.Fragment) ? "нет" : "присутствует")}\nУчетные данные в URL: {(string.IsNullOrEmpty(uri.UserInfo) ? "нет" : "есть — скрыты")}\nСетевой запрос не выполнялся; значения query не раскрываются.";
    }

    private static async Task<byte[]> ReadBoundedContentAsync(HttpContent content, int maxBytes, CancellationToken cancellationToken = default)
    {
        if (content.Headers.ContentLength is long length && length > maxBytes) throw new InvalidDataException($"Ответ превышает {maxBytes / 1024 / 1024} МиБ.");
        await using var source = await content.ReadAsStreamAsync(cancellationToken);
        using var buffer = new MemoryStream(Math.Min(maxBytes, content.Headers.ContentLength is long size ? checked((int)size) : 32 * 1024));
        var chunk = new byte[32 * 1024];
        while (true)
        {
            var read = await source.ReadAsync(chunk.AsMemory(), cancellationToken);
            if (read == 0) return buffer.ToArray();
            if (buffer.Length + read > maxBytes) throw new InvalidDataException($"Ответ превышает {maxBytes / 1024 / 1024} МиБ.");
            await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
        }
    }

    private static string ValidatePublicDomain(string input)
    {
        var host=input.Trim().TrimEnd('.').ToLowerInvariant();
        if(host.Length>253||!host.Contains('.')||IPAddress.TryParse(host,out _)||host.Split('.').Last().Length<2||Regex.IsMatch(host,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||host.Split('.').Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))throw new ArgumentException("Введите корректный публичный домен.");
        return host;
    }

    private static string FormatIntelligenceResult(JsonElement result) => JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

    private async Task<string> SearchRipeNetworkAsync(string input, CancellationToken cancellationToken) => FormatIntelligenceResult(await api.LookupRipeIpAsync(input, cancellationToken));
    private async Task<string> SearchRipeAsnAsync(string input, CancellationToken cancellationToken) => FormatIntelligenceResult(await api.LookupRipeAsnAsync(input, cancellationToken));
    private async Task<string> SearchRdapAsync(string input, CancellationToken cancellationToken)
    {
        var domain = ValidatePublicDomain(input);
        return FormatIntelligenceResult(await api.LookupRdapDomainAsync(domain, cancellationToken));
    }
    private static async Task<string> SearchCertificatesAsync(string input, CancellationToken cancellationToken)
    {
        var host=ValidatePublicDomain(input);using var client=new HttpClient(PublicFeedHttpHandler.CreateHandler()){Timeout=TimeSpan.FromSeconds(12)};client.DefaultRequestHeaders.UserAgent.ParseAdd(ProductUserAgent + " public-intelligence-client");
        var query=Uri.EscapeDataString("%."+host);using var response=await client.GetAsync("https://crt.sh/?q="+query+"&output=json",HttpCompletionOption.ResponseHeadersRead,cancellationToken);if(!response.IsSuccessStatusCode)throw new HttpRequestException("Certificate Transparency временно недоступен (HTTP "+(int)response.StatusCode+").");using var doc=JsonDocument.Parse(await ReadBoundedContentAsync(response.Content,2_000_000,cancellationToken));var lines=new List<string>();
        foreach(var item in doc.RootElement.EnumerateArray().Take(200))
        {
            if(!item.TryGetProperty("name_value",out var namesNode)||namesNode.ValueKind!=JsonValueKind.String)continue;
            var names=namesNode.GetString()!.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(x=>x.TrimStart('*','.').TrimEnd('.').ToLowerInvariant()).Where(name=>name.Length<=253&&(name==host||name.EndsWith("."+host,StringComparison.Ordinal))&&name.Split('.').All(label=>label.Length is >0 and <=63&&Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant))).Distinct().Take(20).ToArray();if(names.Length==0)continue;
            var id=item.TryGetProperty("id",out var idNode)?idNode.ToString():"?";var logged=item.TryGetProperty("entry_timestamp",out var timeNode)?timeNode.ToString():"дата неизвестна";lines.Add($"#{id} · {logged}{Environment.NewLine}  "+string.Join(", ",names));if(lines.Count>=50)break;
        }
        return lines.Count==0?$"crt.sh: сертификатов с DNS-именами для {host} не найдено.":$"Certificate Transparency · crt.sh · {host} · показаны до 50 записей{Environment.NewLine}{Environment.NewLine}"+string.Join(Environment.NewLine,lines)+Environment.NewLine+Environment.NewLine+"Выводит только DNS-имена; персональные контактные поля исключены.";
    }
    private static async Task<string> SearchCisaKevAsync(string input, CancellationToken cancellationToken)
    {
        var query=input.Trim();if(query.Length>120||query.Any(char.IsControl))throw new ArgumentException("Поиск ограничен 120 символами.");
        using var client=new HttpClient(PublicFeedHttpHandler.CreateHandler()){Timeout=TimeSpan.FromSeconds(15)};client.DefaultRequestHeaders.UserAgent.ParseAdd(ProductUserAgent + " public-intelligence-client");
        using var response=await client.GetAsync("https://www.cisa.gov/sites/default/files/feeds/known_exploited_vulnerabilities.json",HttpCompletionOption.ResponseHeadersRead,cancellationToken);if(!response.IsSuccessStatusCode)throw new HttpRequestException("Каталог CISA KEV недоступен (HTTP "+(int)response.StatusCode+").");using var json=JsonDocument.Parse(await ReadBoundedContentAsync(response.Content,5_000_000,cancellationToken));if(!json.RootElement.TryGetProperty("vulnerabilities",out var rows))return "CISA KEV не вернул записи.";
        static string Read(JsonElement item,string name)=>item.TryGetProperty(name,out var value)&&value.ValueKind==JsonValueKind.String?value.GetString()??"":"";
        var results=rows.EnumerateArray().Where(x=>query.Length==0||new[]{"cveID","vendorProject","product","vulnerabilityName","shortDescription"}.Any(field=>Read(x,field).Contains(query,StringComparison.OrdinalIgnoreCase))).OrderByDescending(x=>Read(x,"dateAdded"),StringComparer.Ordinal).Take(25).Select(x=>$"{Read(x,"cveID")} · {Read(x,"dateAdded")} · {Read(x,"vendorProject")} / {Read(x,"product")}{Environment.NewLine}{Read(x,"shortDescription")}{Environment.NewLine}Ransomware campaign: {Read(x,"knownRansomwareCampaignUse")} · remediation due: {Read(x,"dueDate")}").ToArray();
        return results.Length==0?"CISA KEV: совпадений нет.":$"CISA Known Exploited Vulnerabilities · {results.Length} записей{Environment.NewLine}{Environment.NewLine}"+string.Join(Environment.NewLine+Environment.NewLine,results);
    }
    private static async Task<string> SearchThreatFoxAsync(string input, CancellationToken cancellationToken)
    {
        var query = input.Trim();
        if (query.Length is < 3 or > 512 || query.Any(char.IsControl)) throw new ArgumentException("Введите один URL, IP, домен или хэш длиной до 512 символов.");
        var key = ReadCredential(CredentialResource("ThreatFox"));
        if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("Для ThreatFox нужен Auth-Key. Сохраните его в Settings.");
        var body = JsonSerializer.Serialize(new { query = "search_ioc", search_term = query, exact_match = true });
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://threatfox-api.abuse.ch/api/v1/");
        request.Headers.Add("Auth-Key", key);
        request.Headers.UserAgent.ParseAdd(ProductUserAgent + " (ThreatFox IOC lookup)");
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        var (code, bytes) = await SendAbuseChAsync(request, cancellationToken);
        if (code is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) throw new InvalidOperationException("ThreatFox отклонил ключ. Проверьте сохранённый Auth-Key.");
        if ((int)code is < 200 or >= 300) throw new HttpRequestException($"ThreatFox недоступен (HTTP {(int)code}).");
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 48 });
        var root = document.RootElement;
        var state = root.TryGetProperty("query_status", out var statusNode) ? statusNode.GetString() ?? "unknown" : "unknown";
        if (state is "no_result" or "no_results") return "ThreatFox · точных совпадений нет.";
        if (state != "ok") return $"ThreatFox · статус: {state} · провайдер не подтвердил результат.";
        if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array || data.GetArrayLength() == 0) return "ThreatFox · совпадений нет.";
        var records = data.EnumerateArray().Take(20).Select(x => x.GetRawText());
        return $"Источник: ThreatFox · совпадений: {data.GetArrayLength()}\nСверьте тип IOC и дату наблюдения перед выводами.\n\n" + string.Join("\n", records);
    }

    private static async Task<string> SearchUrlhausAsync(string input, CancellationToken cancellationToken)
    {
        var query = input.Trim();
        if (query.Length is < 8 or > 2048 || query.Any(char.IsControl)) throw new ArgumentException("Введите URL (до 2048 символов) или SHA-256 хэш.");
        var key = ReadCredential(CredentialResource("URLhaus"));
        if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("Для URLhaus нужен Auth-Key. Сохраните его в Settings.");
        string endpoint; string field; string value;
        if (Regex.IsMatch(query, "^[A-Fa-f0-9]{64}$", RegexOptions.CultureInvariant))
        {
            endpoint = "https://urlhaus-api.abuse.ch/v1/payload/"; field = "sha256_hash"; value = query.ToLowerInvariant();
        }
        else
        {
            if (!Uri.TryCreate(query, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Fragment))
                throw new ArgumentException("Укажите полный HTTP(S) URL без credentials и фрагмента либо SHA-256.");
            if (!IsPublicLookupHost(uri.Host)) throw new ArgumentException("Нельзя отправлять URL с localhost, частным или зарезервированным IP/hostname.");
            endpoint = "https://urlhaus-api.abuse.ch/v1/url/"; field = "url"; value = query;
        }
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Add("Auth-Key", key);
        request.Headers.UserAgent.ParseAdd(ProductUserAgent + " (URLhaus IOC lookup)");
        request.Content = new FormUrlEncodedContent(new Dictionary<string, string> { [field] = value });
        var (code, bytes) = await SendAbuseChAsync(request, cancellationToken);
        if (code is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) throw new InvalidOperationException("URLhaus отклонил ключ. Проверьте сохранённый Auth-Key.");
        if ((int)code is < 200 or >= 300) throw new HttpRequestException($"URLhaus недоступен (HTTP {(int)code}).");
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 48 });
        var state = document.RootElement.TryGetProperty("query_status", out var statusNode) ? statusNode.GetString() ?? "unknown" : "unknown";
        return state == "no_results" ? "URLhaus · индикатор не найден." : "Источник: URLhaus\n" + document.RootElement.GetRawText();
    }

    private static bool IsPublicLookupHost(string host)
    {
        var normalized = host.Trim('[', ']').TrimEnd('.').ToLowerInvariant();
        if (normalized is "localhost" or "local" || new[] { ".localhost", ".local", ".internal", ".test", ".invalid", ".example" }.Any(suffix => normalized.EndsWith(suffix, StringComparison.Ordinal)) || !normalized.Contains('.')) return false;
        if (!IPAddress.TryParse(normalized, out var address)) return Uri.CheckHostName(normalized) == UriHostNameType.Dns;
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        if (IPAddress.IsLoopback(address) || address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6Multicast || address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any)) return false;
        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            var b = address.GetAddressBytes();
            if (address.ScopeId != 0 || (b[0] & 0xE0) != 0x20) return false;
            if (b[0] == 0x3F && b[1] == 0xFF && (b[2] & 0xF0) == 0x00) return false; // Documentation 3fff::/20.
            return !(b[0] == 0x20 && b[1] == 0x01 && (b[2] <= 0x01 || (b[2] == 0x0D && b[3] == 0xB8) || (b[2] == 0x00 && b[3] == 0x02) || (b[2] == 0x00 && (b[3] & 0xF0) == 0x20)))
                && !(b[0] == 0x20 && b[1] == 0x02); // Teredo, IETF special assignments, benchmark, ORCHID and 6to4.
        }
        var v4 = address.GetAddressBytes();
        return v4[0] != 0 && v4[0] != 10 && v4[0] != 127 && v4[0] < 224
            && !(v4[0] == 169 && v4[1] == 254) && !(v4[0] == 172 && v4[1] is >= 16 and <= 31)
            && !(v4[0] == 192 && v4[1] == 168) && !(v4[0] == 100 && v4[1] is >= 64 and <= 127)
            && !(v4[0] == 192 && v4[1] == 0 && v4[2] == 0) && !(v4[0] == 192 && v4[1] == 0 && v4[2] == 2)
            && !(v4[0] == 198 && v4[1] is 18 or 19) && !(v4[0] == 198 && v4[1] == 51 && v4[2] == 100)
            && !(v4[0] == 192 && v4[1] == 88 && v4[2] == 99)
            && !(v4[0] == 203 && v4[1] == 0 && v4[2] == 113);
    }

    private static async Task<(HttpStatusCode Status, byte[] Body)> SendAbuseChAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await AbuseChRequestGate.WaitAsync(cancellationToken);
        try
        {
            var delay = TimeSpan.FromSeconds(2) - (DateTimeOffset.UtcNow - lastAbuseChRequest);
            if (delay > TimeSpan.Zero) await Task.Delay(delay, cancellationToken);
            lastAbuseChRequest = DateTimeOffset.UtcNow;
            using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = TimeSpan.FromSeconds(15) };
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return (response.StatusCode, await ReadBoundedContentAsync(response.Content, 2_000_000, cancellationToken));
        }
        finally { AbuseChRequestGate.Release(); }
    }

    private static async Task<string> SearchNvdAsync(string input, CancellationToken cancellationToken)
    {
        var query = input.Trim();
        if (query.Length is < 3 or > 120 || query.Any(char.IsControl)) throw new ArgumentException("Введите CVE ID или поисковую фразу длиной 3–120 символов.");
        using var client = new HttpClient(PublicFeedHttpHandler.CreateHandler()) { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd(ProductUserAgent + " (NVD public CVE lookup)");
        var parameter = Regex.IsMatch(query, "^CVE-\\d{4}-\\d{4,}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)
            ? "cveId=" + Uri.EscapeDataString(query.ToUpperInvariant())
            : "keywordSearch=" + Uri.EscapeDataString(query) + "&resultsPerPage=8";
        using var response = await client.GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?" + parameter,HttpCompletionOption.ResponseHeadersRead,cancellationToken);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await ReadBoundedContentAsync(response.Content,2_000_000,cancellationToken),new JsonDocumentOptions { MaxDepth = 48 });
        if (!json.RootElement.TryGetProperty("vulnerabilities", out var vulnerabilities)) return "NVD не вернул список уязвимостей.";
        var results = new List<string>();
        foreach (var item in vulnerabilities.EnumerateArray().Take(8))
        {
            if (!item.TryGetProperty("cve", out var cve)) continue;
            var id = cve.TryGetProperty("id", out var idNode) ? idNode.GetString() : "неизвестно";
            string? description = null;
            if (cve.TryGetProperty("descriptions", out var descriptions) && descriptions.ValueKind == JsonValueKind.Array)
            {
                var values = descriptions.EnumerateArray().ToArray();
                var english = values.FirstOrDefault(x => x.TryGetProperty("lang", out var lang) && lang.GetString() == "en");
                var selected = english.ValueKind == JsonValueKind.Object ? english : values.FirstOrDefault(x => x.ValueKind == JsonValueKind.Object);
                if (selected.ValueKind == JsonValueKind.Object && selected.TryGetProperty("value", out var text)) description = text.GetString();
            }
            var published = cve.TryGetProperty("published", out var date) ? date.GetString() : "";
            results.Add($"{id} · опубликовано {published}\n{description ?? "Описание недоступно."}\nhttps://nvd.nist.gov/vuln/detail/{id}");
        }
        return results.Count == 0 ? "Совпадений нет. Источник: NIST National Vulnerability Database (NVD)." : $"Источник: NIST NVD · результатов в ответе: {results.Count}\n\n" + string.Join("\n\n", results);
    }

    private static string InspectHeaders(string input)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in input.Split('\n'))
        {
            var split = line.TrimEnd('\r').IndexOf(':');
            if (split > 0) headers[line[..split].Trim()] = line[(split + 1)..].Trim();
        }
        if (headers.Count == 0) throw new ArgumentException("Вставьте заголовки HTTP в формате Name: Value (сетевой запрос не выполняется).");
        var checks = new (string Name, string Advice)[]
        {
            ("Strict-Transport-Security", "HSTS"), ("Content-Security-Policy", "CSP"), ("X-Content-Type-Options", "X-Content-Type-Options"),
            ("X-Frame-Options", "X-Frame-Options"), ("Referrer-Policy", "Referrer-Policy"), ("Permissions-Policy", "Permissions-Policy")
        };
        return "Обнаруженные заголовки: " + headers.Count + "\n" + string.Join("\n", checks.Select(c => $"{c.Advice}: {(headers.ContainsKey(c.Name) ? "присутствует" : "не найден")}")) + "\n\nЗначения заголовков не копируются в отчёт.";
    }

    private static async Task<byte[]> ReadLocalFileBoundedAsync(string path, long maximumBytes, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        if (stream.Length > maximumBytes)
            throw new InvalidDataException($"Лимит выбранного файла — {maximumBytes / (1024 * 1024)} МиБ.");
        using var buffer = new MemoryStream((int)Math.Min(stream.Length, maximumBytes));
        var chunk = new byte[81920];
        long total = 0;
        try
        {
            while (true)
            {
                int allowed = (int)Math.Min(chunk.Length, maximumBytes + 1 - total);
                int count = await stream.ReadAsync(chunk.AsMemory(0, allowed), cancellationToken);
                if (count == 0) break;
                total += count;
                if (total > maximumBytes)
                    throw new InvalidDataException($"Лимит выбранного файла — {maximumBytes / (1024 * 1024)} МиБ.");
                buffer.Write(chunk, 0, count);
            }
            byte[] result = buffer.ToArray();
            return result;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(chunk);
            if (buffer.TryGetBuffer(out var stored)) CryptographicOperations.ZeroMemory(stored.AsSpan(0, (int)buffer.Length));
        }
    }

    private static async Task<(string Hash, long ByteCount)> HashLocalFileBoundedAsync(string path, long maximumBytes, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        return await HashLocalStreamBoundedAsync(stream, maximumBytes, cancellationToken);
    }

    private static async Task<string> InspectLocalFileSignatureAsync(string name, string path, long maximumBytes, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        if (stream.Length > maximumBytes)
            throw new InvalidDataException($"Лимит выбранного файла — {maximumBytes / (1024 * 1024)} МиБ.");
        var verification = await Task.Run(() => AuthenticodeVerifier.Verify(path, stream.SafeFileHandle), cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var header = new byte[8];
        try
        {
            int headerLength = 0;
            while (headerLength < header.Length)
            {
                int count = await stream.ReadAsync(header.AsMemory(headerLength), cancellationToken);
                if (count == 0) break;
                headerLength += count;
            }
            var (hash, _) = await HashLocalStreamBoundedAsync(stream, maximumBytes, cancellationToken);
            var signatureBytes = header.AsSpan(0, headerLength).ToArray();
            try { return InspectSignature(name, signatureBytes, hash) + $"\n{verification.Summary}\nКод проверки Windows: 0x{unchecked((uint)verification.StatusCode):X8}"; }
            finally { CryptographicOperations.ZeroMemory(signatureBytes); }
        }
        finally { CryptographicOperations.ZeroMemory(header); }
    }

    private static async Task<(string Hash, long ByteCount)> HashLocalStreamBoundedAsync(FileStream stream, long maximumBytes, CancellationToken cancellationToken)
    {
        if (stream.Length > maximumBytes)
            throw new InvalidDataException($"Лимит выбранного файла — {maximumBytes / (1024 * 1024)} МиБ.");
        stream.Position = 0;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var chunk = new byte[81920];
        long total = 0;
        try
        {
            while (true)
            {
                int allowed = (int)Math.Min(chunk.Length, maximumBytes + 1 - total);
                int count = await stream.ReadAsync(chunk.AsMemory(0, allowed), cancellationToken);
                if (count == 0) break;
                total += count;
                if (total > maximumBytes)
                    throw new InvalidDataException($"Лимит выбранного файла — {maximumBytes / (1024 * 1024)} МиБ.");
                hash.AppendData(chunk, 0, count);
            }
            return (Convert.ToHexString(hash.GetHashAndReset()), total);
        }
        finally { CryptographicOperations.ZeroMemory(chunk); }
    }

    private static (int LineCount, int BlankLineCount) CountLogLines(string text)
    {
        int lines = 0, blankLines = 0, start = 0;
        for (int position = 0; position <= text.Length; position++)
        {
            if (position < text.Length && text[position] != '\n') continue;
            int end = position > start && text[position - 1] == '\r' ? position - 1 : position;
            bool blank = true;
            for (int index = start; index < end; index++)
                if (!char.IsWhiteSpace(text[index])) { blank = false; break; }
            lines++;
            if (blank) blankLines++;
            start = position + 1;
        }
        return (lines, blankLines);
    }

    private static string InspectCookies(string input)
    {
        var line = input.Trim();
        var marker = line.IndexOf("set-cookie:", StringComparison.OrdinalIgnoreCase);
        if (marker >= 0) line = line[(marker + "set-cookie:".Length)..].Trim();
        var attributes = line.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (attributes.Length == 0 || !attributes[0].Contains('=')) throw new ArgumentException("Вставьте один заголовок Set-Cookie; значение cookie будет скрыто.");
        var pairs = attributes.Skip(1).Select(a => a.Split('=', 2)).ToDictionary(p => p[0].Trim(), p => p.Length > 1 ? p[1].Trim() : "", StringComparer.OrdinalIgnoreCase);
        var name = attributes[0].Split('=', 2)[0].Trim();
        var secure = pairs.ContainsKey("Secure"); var httpOnly = pairs.ContainsKey("HttpOnly");
        return $"Имя cookie: {name}\nЗначение: скрыто\nSecure: {(secure ? "да" : "нет")}\nHttpOnly: {(httpOnly ? "да" : "нет")}\nSameSite: {pairs.GetValueOrDefault("SameSite", "не указан")}\nDomain: {pairs.GetValueOrDefault("Domain", "host-only")}\nPath: {pairs.GetValueOrDefault("Path", "не указан")}\nMax-Age/Expires: {(pairs.TryGetValue("Max-Age", out var age) ? age : pairs.GetValueOrDefault("Expires", "не указан"))}";
    }

    private static string InspectSignature(string name, byte[] bytes, string hash)
    {
        var signature = bytes.Length >= 8 ? Convert.ToHexString(bytes.AsSpan(0, 8)) : Convert.ToHexString(bytes);
        var detected = bytes switch
        {
            [0x89, 0x50, 0x4E, 0x47, ..] => "изображение PNG",
            [0xFF, 0xD8, 0xFF, ..] => "изображение JPEG",
            [0x47, 0x49, 0x46, 0x38, ..] => "изображение GIF",
            [0x25, 0x50, 0x44, 0x46, ..] => "документ PDF",
            [0x50, 0x4B, 0x03, 0x04, ..] => "ZIP-архив (включая форматы на его основе)",
            [0x4D, 0x5A, ..] => "исполняемый файл Windows (PE)",
            [0x7F, 0x45, 0x4C, 0x46, ..] => "исполняемый файл Linux/Unix (ELF)",
            [0x52, 0x61, 0x72, 0x21, ..] => "RAR-архив",
            _ => "Неизвестная или не поддержанная сигнатура"
        };
        return $"Имя: {name}\nОпределённый тип: {detected}\nРасширение: {Path.GetExtension(name)}\nПервые байты: {signature}\nSHA-256: {hash}\nТип определён по содержимому; расширению файла не доверяем.";
    }

    private async Task BuildSecurityAsync()
    {
        Card("Безопасность аккаунта", "Управляйте доверенными устройствами и активными сессиями. История входов и действия безопасности загружаются с сервера.");
        await AddLoginHistorySettingsAsync();
        await AddDeviceTrustSettingsAsync();
        await AddSessionSettingsAsync();
        await AddSecurityNotificationSettingsAsync();
    }

    private async Task BuildPlatformAdminAsync()
    {
        if (!vm.IsOwner)
        {
            Card("Недостаточно прав", "Управление платформой доступно только Owner.");
            return;
        }

        Card("Администрирование платформы", "Публичные параметры платформы загружаются с сервера. Их изменение защищено повторной аутентификацией.");
        try
        {
            var settings = await account.GetPlatformSettingsAsync();
            if (settings is null)
            {
                Card("Параметры платформы недоступны", "Сервер не вернул текущую конфигурацию.");
                return;
            }
            Card("Текущая конфигурация", $"Название: {settings.PlatformName}\nСайт: {settings.OfficialWebsiteUrl}\nПоддержка: {settings.SupportEmail}\nGitHub: {settings.OfficialGitHubUrl}");
            body.Children.Add(Button("Официальные контакты", () => { page = "Официальные контакты"; RenderPage(); }));
        }
        catch (Exception ex)
        {
            Card("Не удалось загрузить параметры платформы", Safe(ex.Message));
        }
    }

    private async Task RefreshBlackOperationsAccessAsync()
    {
        blackOperationsEnabled = false;
        if (vm.HasProfileAccount)
        {
            try { blackOperationsEnabled = await account.GetBlackOperationsSelfAccessAsync(); }
            catch { blackOperationsEnabled = false; }
        }
        UpdateBlackOperationsNavigationVisibility();
    }

    private static UIElement BuildBlackOperationsInsignia()
    {
        var canvas = new Canvas { Width = 56, Height = 56, IsHitTestVisible = false };
        var segments = new (double X1, double Y1, double X2, double Y2)[]
        {
            (28,2,52,15),(52,15,52,40),(52,40,28,54),(28,54,4,40),(4,40,4,15),(4,15,28,2),
            (28,10,42,18),(42,18,42,35),(42,35,28,44),(28,44,14,35),(14,35,14,18),(14,18,28,10),
            (20,33,28,17),(28,17,36,33),(23,28,33,28),(24,38,32,38)
        };
        foreach (var s in segments)
            canvas.Children.Add(new Line { X1=s.X1, Y1=s.Y1, X2=s.X2, Y2=s.Y2, Stroke=Brush(UiTokens.BlackOpsCrimson), StrokeThickness=2 });
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(canvas, "Эмблема специалиста BLACK OPS");
        return canvas;
    }

    private async Task BuildBlackOperationsWorkspaceAsync()
    {
        if (!blackOperationsEnabled || !vm.HasProfileAccount)
        {
            Card("Доступ BLACK OPS отсутствует", "Состояние доступа проверяется сервером. Войдите в назначенный аккаунт с включённой MFA.");
            return;
        }

        var insigniaHeader = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Margin = new Thickness(4, 8, 4, 12) };
        insigniaHeader.Children.Add(BuildBlackOperationsInsignia());
        insigniaHeader.Children.Add(new TextBlock { Text = "BOS · Специалист BLACK OPS", FontSize = 20, Foreground = Brush(UiTokens.BlackOpsText), VerticalAlignment = VerticalAlignment.Center });
        body.Children.Add(insigniaHeader);
        Card("ASTAT BLACK OPS · Operation Center", "Создавайте черновики только для разрешённых исследований. Указанная область и основание сохраняются для журнала, но сами по себе не подтверждают разрешение и не запускают сетевые действия.");
        Card("ASTAT HYDRA · редактор защитных tabletop-сценариев", "Сценарии редактируются и сохраняются локально как JSON. Допускаются только текстовые MITRE ID, синтетические события и вопросы для обсуждения; JSON не исполняется, сеть и реальные системы не используются. Это не оценка риска инфраструктуры.");
        var hydraDefinition = new HydraScenarioDefinition("Synthetic ATT&CK tabletop", RedTeamTabletopSimulator.GetScenario());
        var hydraScenarioEditor = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Локальный сценарий JSON (2–12 шагов)", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 220, FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas") };
        hydraScenarioEditor.Text = System.Text.Json.JsonSerializer.Serialize(hydraDefinition, new System.Text.Json.JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase });
        var hydraScenarioStatus = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
        var tabletopStepsPanel = new StackPanel { Spacing = 5 };
        var tabletopFindings = new List<ComboBox>();
        var tabletopResult = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed, Margin = new Thickness(5, 6, 5, 8) };
        var hydraGraph = new StackPanel { Spacing = 6, Visibility = Visibility.Collapsed, Margin = new Thickness(5, 4, 5, 10) };
        body.Children.Add(hydraScenarioEditor);
        var hydraScenarioActions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        hydraScenarioActions.Children.Add(Button("Применить сценарий", () =>
        {
            try
            {
                hydraDefinition = HydraScenarioDefinition.ParseJson(hydraScenarioEditor.Text);
                RenderHydraSteps();
                hydraScenarioStatus.Text = $"Применён локальный сценарий «{hydraDefinition.Name}»: {hydraDefinition.Steps.Count} шагов.";
                hydraScenarioStatus.Foreground = Brush(UiTokens.Success);
                tabletopResult.Visibility = Visibility.Collapsed;
                hydraGraph.Visibility = Visibility.Collapsed;
            }
            catch (ArgumentException ex)
            {
                hydraScenarioStatus.Text = ex.Message;
                hydraScenarioStatus.Foreground = Brush(UiTokens.Error);
            }
        }));
        hydraScenarioActions.Children.Add(Button("Загрузить JSON", async () =>
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".json");
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSingleFileAsync();
            if (file is null) return;
            try
            {
                var json = await File.ReadAllTextAsync(file.Path);
                _ = HydraScenarioDefinition.ParseJson(json);
                hydraScenarioEditor.Text = json;
                hydraScenarioStatus.Text = "JSON загружен локально. Нажмите «Применить сценарий» для проверки и построения шагов.";
                hydraScenarioStatus.Foreground = Brush(UiTokens.TextSecondary);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                hydraScenarioStatus.Text = "Не удалось загрузить сценарий: " + ex.Message;
                hydraScenarioStatus.Foreground = Brush(UiTokens.Error);
            }
        }));
        hydraScenarioActions.Children.Add(Button("Сохранить JSON", async () =>
        {
            try
            {
                var validated = HydraScenarioDefinition.ParseJson(hydraScenarioEditor.Text);
                var picker = new FileSavePicker { SuggestedFileName = "astatradon-hydra-scenario" };
                picker.FileTypeChoices.Add("JSON", [".json"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSaveFileAsync();
                if (file is null) return;
                await FileIO.WriteTextAsync(file, System.Text.Json.JsonSerializer.Serialize(validated, new System.Text.Json.JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase }));
                hydraScenarioStatus.Text = "Сценарий сохранён в выбранный локальный файл.";
                hydraScenarioStatus.Foreground = Brush(UiTokens.Success);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                hydraScenarioStatus.Text = "Не удалось сохранить сценарий: " + ex.Message;
                hydraScenarioStatus.Foreground = Brush(UiTokens.Error);
            }
        }));
        body.Children.Add(hydraScenarioActions);
        body.Children.Add(hydraScenarioStatus);
        body.Children.Add(tabletopStepsPanel);
        void RenderHydraSteps()
        {
            tabletopStepsPanel.Children.Clear();
            tabletopFindings.Clear();
            foreach (var step in hydraDefinition.Steps)
            {
                tabletopStepsPanel.Children.Add(new TextBlock { Text = $"{step.TechniqueId} · {step.TechniqueName}", Foreground = Brush(UiTokens.AccentBright), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Margin = new Thickness(5, 12, 5, 2) });
                tabletopStepsPanel.Children.Add(new TextBlock { Text = step.SyntheticEvent, Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(5, 0, 5, 2) });
                tabletopStepsPanel.Children.Add(new TextBlock { Text = step.ReviewPrompt, Foreground = Brush(UiTokens.TextBody), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(5, 0, 5, 2) });
                tabletopStepsPanel.Children.Add(Button($"Открыть MITRE ATT&CK {step.TechniqueId}", async () => await Windows.System.Launcher.LaunchUriAsync(new Uri($"https://attack.mitre.org/techniques/{step.TechniqueId}/"))));
                var finding = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ручной результат обсуждения", MinWidth = 260 };
                finding.Items.Add(new ComboBoxItem { Content = "Не оценено", Tag = RedTeamTabletopFinding.NotReviewed });
                finding.Items.Add(new ComboBoxItem { Content = "Сценарий обнаружен по имеющимся данным", Tag = RedTeamTabletopFinding.Observed });
                finding.Items.Add(new ComboBoxItem { Content = "Обнаружение не подтверждено", Tag = RedTeamTabletopFinding.NotObserved });
                finding.Items.Add(new ComboBoxItem { Content = "Вне области обсуждения", Tag = RedTeamTabletopFinding.OutOfScope });
                finding.SelectedIndex = 0;
                tabletopFindings.Add(finding);
                tabletopStepsPanel.Children.Add(finding);
            }
        }
        RenderHydraSteps();
        body.Children.Add(Button("Сформировать итог tabletop", () =>
        {
            var findings = tabletopFindings.Select(item => item.SelectedItem is ComboBoxItem selected && selected.Tag is RedTeamTabletopFinding value ? value : RedTeamTabletopFinding.NotReviewed).ToArray();
            var result = RedTeamTabletopSimulator.Assess(hydraDefinition.Steps, findings);
            var hydra = HydraScenarioPlanner.Assess(hydraDefinition, findings);
            hydraGraph.Children.Clear();
            foreach (var node in hydra.Nodes)
            {
                var findingName = node.Finding switch
                {
                    RedTeamTabletopFinding.Observed => "Обнаружено по данным tabletop",
                    RedTeamTabletopFinding.NotObserved => "Обнаружение не подтверждено",
                    RedTeamTabletopFinding.OutOfScope => "Вне области",
                    _ => "Не оценено"
                };
                hydraGraph.Children.Add(new Border
                {
                    Background = Brush(UiTokens.Card), BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), Padding = new Thickness(10),
                    Child = new StackPanel
                    {
                        Children =
                        {
                            new TextBlock { Text = $"{node.TechniqueId} · {node.TechniqueName}  →  {findingName}", Foreground = Brush(UiTokens.Text), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap },
                            new TextBlock { Text = node.DefensivePriority, Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap }
                        }
                    }
                });
            }
            hydraGraph.Children.Add(new TextBlock
            {
                Text = hydra.Edges.Count == 0 ? "Связи не заданы." : "Связи сценария: " + string.Join(" · ", hydra.Edges.Select(edge => edge.FromTechniqueId + " → " + edge.ToTechniqueId)),
                Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true
            });
            var priorityText = hydra.Priorities.Count == 0
                ? "Нет неразобранных пунктов tabletop."
                : "Приоритет обсуждения: " + string.Join(" → ", hydra.Priorities.Select(node => node.TechniqueId));
            tabletopResult.Text = $"Наблюдалось: {result.Observed} · не подтверждено: {result.NotObserved} · вне области: {result.OutOfScope} · не оценено: {result.NotReviewed}. {priorityText} Все связи синтетические; реальная телеметрия и состояние инфраструктуры не проверялись.";
            tabletopResult.Visibility = Visibility.Visible;
            hydraGraph.Visibility = Visibility.Visible;
        }));
        body.Children.Add(tabletopResult);
        body.Children.Add(hydraGraph);
        var shareHydra = Button("Передать итог HYDRA в операцию", async () =>
        {
            try
            {
                var findings = tabletopFindings.Select(item => item.SelectedItem is ComboBoxItem selected && selected.Tag is RedTeamTabletopFinding value ? value : RedTeamTabletopFinding.NotReviewed).ToArray();

                if (findings.All(finding => finding == RedTeamTabletopFinding.NotReviewed))
                { status.Text = "Сначала оцените хотя бы один шаг."; return; }
                var api = App.Services.GetRequiredService<AccountClient>();
                var operations = (await api.GetBlackOperationsAsync()).Where(item => item.Status == "active").ToArray();
                if (operations.Length == 0) { status.Text = "Нет доступных активных операций."; return; }
                var picker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Операция", HorizontalAlignment = HorizontalAlignment.Stretch };
                foreach (var operation in operations) picker.Items.Add(new ComboBoxItem { Content = operation.Title, Tag = operation.Id });
                picker.SelectedIndex = 0;
                var summary = HydraScenarioPlanner.CreateReviewSummary(hydraDefinition, findings);
                var panel = new StackPanel { Spacing = 8 };
                panel.Children.Add(new TextBlock { Text = "Будет передан текст сценария и ручных оценок без локальных файлов. Материал ожидает проверки руководителем.", TextWrapping = TextWrapping.Wrap });
                panel.Children.Add(picker);
                panel.Children.Add(new ScrollViewer { MaxHeight = 300, Content = new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap } });
                var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Передать итог HYDRA?", Content = panel, PrimaryButtonText = "Передать", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                if (await dialog.ShowAsync() != ContentDialogResult.Primary || (picker.SelectedItem as ComboBoxItem)?.Tag is not Guid id) return;
                await api.SubmitBlackOperationsMaterialAsync(id, new BlackOperationsMaterialCreateRequest(
                    "HYDRA · " + hydraDefinition.Name, "Локальное синтетическое обсуждение", "ASTAT HYDRA tabletop",
                    summary, 1, "hypothesis", null));
                status.Text = "Итог передан как гипотеза и ожидает проверки.";
            }
            catch (Exception ex) { status.Text = "Не удалось передать итог HYDRA: " + Explain(ex); }
        });
        body.Children.Add(shareHydra);
        Card("ASTAT NEMESIS · план реагирования", "Запишите варианты для собственных или управляемых активов. План проверяет полноту полей; действия выполняет ответственный отдельно.");
        TextBox ResponseField(string label) => new() { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = label, MaxLength = 300 };
        var incidentName = ResponseField("Название инцидента");
        var responseAsset = ResponseField("Точный объект");
        var responseBasis = ResponseField("Основание полномочий");
        var responseAction = ResponseField("Предлагаемое действие");
        var responseImpact = ResponseField("Ожидаемое влияние");
        var responseRollback = ResponseField("Способ восстановления");
        var responseOwner = ResponseField("Ответственный");
        var responseEvidence = ResponseField("Ссылка на доказательство (необязательно)");
        ComboBox ResponseRating(string label) => new() { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = label, ItemsSource = new[] { "0 · не оценено", "1 · низкая", "2 · средняя", "3 · высокая" }, SelectedIndex = 0 };
        var responseUrgency = ResponseRating("Срочность рассмотрения");
        var responseDisruption = ResponseRating("Ожидаемое нарушение работы");
        var responseAuthorized = new CheckBox { Content = "Полномочия подтверждены вручную" };
        var responseRecovery = new CheckBox { Content = "Способ восстановления проверен вручную" };
        foreach (var field in new UIElement[] { incidentName, responseAsset, responseBasis, responseAction, responseImpact, responseRollback, responseOwner, responseEvidence, responseUrgency, responseDisruption, responseAuthorized, responseRecovery })
            body.Children.Add(field);
        var responseOptions = new List<ResponseOption>();
        var optionList = new StackPanel { Spacing = 6 };
        ResponseOption CurrentResponseOption() => new(responseAsset.Text, responseBasis.Text, responseAction.Text,
            responseImpact.Text, responseRollback.Text, responseOwner.Text,
            responseAuthorized.IsChecked == true, responseRecovery.IsChecked == true, responseUrgency.SelectedIndex, responseDisruption.SelectedIndex, string.IsNullOrWhiteSpace(responseEvidence.Text) ? null : responseEvidence.Text.Trim());
        var decisionPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Решение ответственного", SelectedIndex = 0 };
        var decisionReason = ResponseField("Основание выбора варианта");
        var decisionReview = ResponseField("Повторная проверка UTC (ISO 8601, необязательно)");
        decisionPicker.Items.Add("Решение не принято");
        void RefreshDecisionOptions(ResponseDecision? preserved = null)
        {
            decisionPicker.Items.Clear();
            decisionPicker.Items.Add("Решение не принято");
            for (int i = 0; i < responseOptions.Count; i++)
                decisionPicker.Items.Add($"№{i + 1} · {responseOptions[i].Asset}");
            decisionPicker.SelectedIndex = preserved is null ? 0 : preserved.OptionIndex + 1;
            decisionReason.Text = preserved?.Rationale ?? "";
            decisionReview.Text = preserved?.ReviewAtUtc?.ToUniversalTime().ToString("O") ?? "";
        }
        DateTimeOffset? ParseDecisionReview() => IncidentResponsePlan.ParseReviewTime(decisionReview.Text);
        ResponseDecision? CurrentDecision() => decisionPicker.SelectedIndex > 0
            ? new ResponseDecision(decisionPicker.SelectedIndex - 1, decisionReason.Text, ParseDecisionReview())
            : string.IsNullOrWhiteSpace(decisionReason.Text) && string.IsNullOrWhiteSpace(decisionReview.Text) ? null
            : throw new ArgumentException("Выберите вариант для указанного основания.");
        bool HasResponseDraft() => new[] { responseAsset, responseBasis, responseAction, responseImpact, responseRollback, responseOwner, responseEvidence }
            .Any(field => !string.IsNullOrWhiteSpace(field.Text)) || responseAuthorized.IsChecked == true || responseRecovery.IsChecked == true || responseUrgency.SelectedIndex != 0 || responseDisruption.SelectedIndex != 0;
        string ResponseSummary()
        {
            if (responseOptions.Count > 0 && HasResponseDraft())
                throw new ArgumentException("Добавьте текущий вариант в план или очистите поля перед проверкой и передачей.");
            return IncidentResponsePlan.Summarize(incidentName.Text,
                responseOptions.Count == 0 ? [CurrentResponseOption()] : responseOptions, CurrentDecision());
        }
        ResponseDecision? PendingDecision() => decisionPicker.SelectedIndex > 0
            ? new ResponseDecision(decisionPicker.SelectedIndex - 1, decisionReason.Text, ParseDecisionReview())
            : null;
        var reviewOutcome = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Результат повторной проверки", ItemsSource = new[] { "Не записан", "Подтверждено", "Пересмотреть", "Передать на рассмотрение" }, SelectedIndex = 0 };
        var reviewNotes = ResponseField("Пояснение повторной проверки");
        ResponseReview? recordedReview = null;
        IncidentResponseDocument CurrentPlan() => new(1, incidentName.Text,
            responseOptions.Count == 0 ? new[] { CurrentResponseOption() } : responseOptions.ToArray(), CurrentDecision(), recordedReview);
        var recordedReviewText = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) };
        void ClearRecordedReview()
        {
            recordedReview = null;
            recordedReviewText.Text = "Результат повторной проверки не записан.";
            reviewOutcome.SelectedIndex = 0;
            reviewNotes.Text = "";
        }
        void RenderResponseOptions(ResponseDecision? preserved = null)
        {
            optionList.Children.Clear();
            ClearRecordedReview();
            RefreshDecisionOptions(preserved);
            for (var index = 0; index < responseOptions.Count; index++)
            {
                var optionIndex = index;
                var option = responseOptions[optionIndex];
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                row.Children.Add(new TextBlock { Text = option.Asset + " · " + option.Action, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
                row.Children.Add(Button("Редактировать", () =>
                {
                    if (HasResponseDraft()) { status.Text = "Сначала добавьте или очистите текущий вариант."; return; }
                    responseAsset.Text = option.Asset;
                    responseBasis.Text = option.OwnershipBasis;
                    responseAction.Text = option.Action;
                    responseImpact.Text = option.Impact;
                    responseRollback.Text = option.Rollback;
                    responseOwner.Text = option.Owner;
                    responseEvidence.Text = option.EvidenceReference ?? "";
                    responseUrgency.SelectedIndex = option.Urgency;
                    responseDisruption.SelectedIndex = option.Disruption;
                    responseAuthorized.IsChecked = option.Authorized;
                    responseRecovery.IsChecked = option.RecoveryVerified;
                    var preserved = IncidentResponsePlan.AfterOptionRemoved(PendingDecision(), optionIndex);
                    responseOptions.RemoveAt(optionIndex);
                    RenderResponseOptions(preserved);
                    responseAsset.StartBringIntoView();
                }));
                row.Children.Add(Button("Убрать", () =>
                {
                    var preserved = IncidentResponsePlan.AfterOptionRemoved(PendingDecision(), optionIndex);
                    responseOptions.RemoveAt(optionIndex);
                    RenderResponseOptions(preserved);
                }));
                optionList.Children.Add(row);
            }
        }
        body.Children.Add(Button("Добавить вариант в план", () =>
        {
            try
            {
                var option = CurrentResponseOption();
                _ = IncidentResponsePlan.Summarize(incidentName.Text, responseOptions.Append(option).ToArray());
                var preserved = PendingDecision();
                responseOptions.Add(option);
                foreach (var field in new[] { responseAsset, responseBasis, responseAction, responseImpact, responseRollback, responseOwner, responseEvidence }) field.Text = "";
                responseUrgency.SelectedIndex = 0;
                responseDisruption.SelectedIndex = 0;
                responseAuthorized.IsChecked = false;
                responseRecovery.IsChecked = false;
                RenderResponseOptions(preserved);
                status.Text = "Вариант добавлен в локальный план.";
            }
            catch (ArgumentException ex) { status.Text = ex.Message; }
        }));
        body.Children.Add(optionList);
        body.Children.Add(decisionPicker);
        body.Children.Add(decisionReason);
        body.Children.Add(decisionReview);
        decisionPicker.SelectionChanged += (_, _) => ClearRecordedReview();
        decisionReason.TextChanged += (_, _) => ClearRecordedReview();
        decisionReview.TextChanged += (_, _) => ClearRecordedReview();
        responseAuthorized.Checked += (_, _) => ClearRecordedReview();
        responseAuthorized.Unchecked += (_, _) => ClearRecordedReview();
        responseRecovery.Checked += (_, _) => ClearRecordedReview();
        responseRecovery.Unchecked += (_, _) => ClearRecordedReview();
        responseUrgency.SelectionChanged += (_, _) => ClearRecordedReview();
        responseDisruption.SelectionChanged += (_, _) => ClearRecordedReview();
        foreach (var field in new[] { incidentName, responseAsset, responseBasis, responseAction, responseImpact, responseRollback, responseOwner, responseEvidence })
            field.TextChanged += (_, _) => ClearRecordedReview();
        var reviewStatus = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
        void UpdateReviewStatus()
        {
            try
            {
                var decision = CurrentDecision();
                var now = DateTimeOffset.UtcNow;
                var remaining = IncidentResponsePlan.TimeUntilReview(decision, now);
                reviewStatus.Text = "Повторная проверка · " + IncidentResponsePlan.ReviewStatus(decision, now) +
                    (remaining is { } span ? $" · {Math.Ceiling(Math.Abs(span.TotalMinutes)):N0} мин. {(span > TimeSpan.Zero ? "до срока" : "после срока")}" : "");
            }
            catch (ArgumentException ex) { reviewStatus.Text = ex.Message; }
        }
        decisionReview.TextChanged += (_, _) => UpdateReviewStatus();
        decisionPicker.SelectionChanged += (_, _) => UpdateReviewStatus();
        body.Children.Add(reviewStatus);
        body.Children.Add(reviewOutcome);
        body.Children.Add(reviewNotes);
        body.Children.Add(Button("Записать результат ручной проверки", () =>
        {
            try
            {
                _ = ResponseSummary();
                if (CurrentDecision() is null || reviewOutcome.SelectedIndex is < 1 or > 3)
                    throw new ArgumentException("Сначала укажите решение и результат проверки.");
                var candidate = new ResponseReview(DateTimeOffset.UtcNow,
                    new[] { "", "confirmed", "reconsider", "escalate" }[reviewOutcome.SelectedIndex], reviewNotes.Text);
                var plan = CurrentPlan() with { Review = candidate };
                var description = IncidentResponsePlan.DescribeReview(plan);
                recordedReview = candidate;
                recordedReviewText.Text = description;
            }
            catch (ArgumentException ex) { status.Text = ex.Message; }
        }));
        body.Children.Add(recordedReviewText);
        ClearRecordedReview();
        UpdateReviewStatus();
        body.Children.Add(Button("Сохранить локальный план NEMESIS", async () =>
        {
            try
            {
                _ = ResponseSummary();
                var options = responseOptions.Count == 0 ? new[] { CurrentResponseOption() } : responseOptions.ToArray();
                var json = IncidentResponsePlan.Export(CurrentPlan());
                var picker = new FileSavePicker { SuggestedFileName = "astat-nemesis-plan" };
                picker.FileTypeChoices.Add("JSON", [".json"]);
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSaveFileAsync();
                if (file is null) return;
                await FileIO.WriteTextAsync(file, json);
                status.Text = "План сохранён локально. Файл содержит введённые сведения.";
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            { status.Text = "Не удалось сохранить план: " + ex.Message; }
        }));
        var importedDecisionPreview = new TextBlock { TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Foreground = Brush(UiTokens.TextSecondary), Visibility = Visibility.Collapsed };
        body.Children.Add(importedDecisionPreview);
        body.Children.Add(Button("Загрузить локальный план NEMESIS", async () =>
        {
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add(".json");
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                var file = await picker.PickSingleFileAsync();
                if (file is null) return;
                using var stream = await file.OpenStreamForReadAsync();
                var document = await IncidentResponsePlan.ImportAsync(stream);
                var confirm = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Заменить локальный план?",
                    Content = "Текущие поля и варианты будут заменены содержимым выбранного файла.",
                    PrimaryButtonText = "Загрузить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                if (await confirm.ShowAsync() != ContentDialogResult.Primary) return;
                incidentName.Text = document.Incident;
                responseOptions.Clear();
                responseOptions.AddRange(document.Options.Select(option => option with { Authorized = false, RecoveryVerified = false }));
                foreach (var field in new[] { responseAsset, responseBasis, responseAction, responseImpact, responseRollback, responseOwner, responseEvidence }) field.Text = "";
                responseUrgency.SelectedIndex = 0;
                responseDisruption.SelectedIndex = 0;
                responseAuthorized.IsChecked = false;
                responseRecovery.IsChecked = false;
                RenderResponseOptions();
                ClearRecordedReview();
                // Imported confirmations and decisions require a fresh human review.
                if (document.Decision is { } importedDecision)
                {
                    importedDecisionPreview.Text = $"Решение из файла · вариант №{importedDecision.OptionIndex + 1}\nОснование: {importedDecision.Rationale}\nСрок UTC: {importedDecision.ReviewAtUtc?.ToUniversalTime().ToString("O") ?? "не назначен"}\nПовторно проверьте полномочия и восстановление перед новым решением.";
                    if (document.Review is not null)
                        importedDecisionPreview.Text += "\n" + IncidentResponsePlan.DescribeReview(document);
                    importedDecisionPreview.Visibility = Visibility.Visible;
                }
                else
                {
                    importedDecisionPreview.Text = "";
                    importedDecisionPreview.Visibility = Visibility.Collapsed;
                }
                status.Text = "Локальный план загружен. Подтверждения и решение требуют повторной проверки ответственным.";
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            { status.Text = "Не удалось загрузить план: " + ex.Message; }
        }));
        var responsePreview = new TextBlock { TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Foreground = Brush(UiTokens.TextSecondary) };
        body.Children.Add(Button("Проверить план NEMESIS", () =>
        {
            try
            {
                var summary = ResponseSummary();
                var options = responseOptions.Count == 0 ? new[] { CurrentResponseOption() } : responseOptions.ToArray();
                var checks = IncidentResponsePlan.Readiness(options);
                responsePreview.Text = summary + "\n\nПроверка комплектации\n" +
                    string.Join("\n", checks.Select(item => $"№{item.OptionIndex + 1} · " +
                        (item.MissingChecks.Count == 0 ? "Все поля отмечены" : "Проверить: " + string.Join(", ", item.MissingChecks))));
            }
            catch (ArgumentException ex) { responsePreview.Text = ex.Message; }
        }));
        body.Children.Add(responsePreview);
        body.Children.Add(Button("Передать план NEMESIS в операцию", async () =>
        {
            try
            {
                _ = ResponseSummary();
                var material = IncidentResponsePlan.CreateMaterial(CurrentPlan());
                var summary = material.Summary;
                var api = App.Services.GetRequiredService<AccountClient>();
                var operations = (await api.GetBlackOperationsAsync()).Where(item => item.Status == "active").ToArray();
                if (operations.Length == 0) { status.Text = "Нет доступных активных операций."; return; }
                var picker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Операция" };
                foreach (var operation in operations) picker.Items.Add(new ComboBoxItem { Content = operation.Title, Tag = operation.Id });
                picker.SelectedIndex = 0;
                var panel = new StackPanel { Spacing = 8 };
                panel.Children.Add(new TextBlock { Text = "Проверьте текст перед передачей участникам операции. Материал ожидает независимой проверки.", TextWrapping = TextWrapping.Wrap });
                panel.Children.Add(picker);
                panel.Children.Add(new ScrollViewer { MaxHeight = 300, Content = new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap } });
                var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Передать план NEMESIS?", Content = panel, PrimaryButtonText = "Передать", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                if (await dialog.ShowAsync() != ContentDialogResult.Primary || (picker.SelectedItem as ComboBoxItem)?.Tag is not Guid id) return;
                var currentMaterial = IncidentResponsePlan.CreateMaterial(CurrentPlan());
                if (currentMaterial != material) throw new InvalidOperationException("План изменился во время проверки.");
                await api.SubmitBlackOperationsMaterialAsync(id, material);
                status.Text = "План передан как гипотеза для проверки. Действия не выполнялись.";
            }
            catch (Exception ex) { status.Text = "Не удалось передать план: " + Explain(ex); }
        }));
        Card("Credential Security Lab · локальная проверка", "Проверяйте только собственный пароль. Анализ выполняется на этом устройстве: значение не отправляется по сети, не записывается в файл и очищается из поля после проверки. Это ограниченная проверка шаблонов, а не поиск по утёкшим базам и не гарантия стойкости.");
        var credentialInput = new PasswordBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Собственный пароль для локальной проверки", PlaceholderText = "Не вводите чужой или повторно используемый пароль", MaxLength = 256 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(credentialInput, "Собственный пароль для локальной проверки Credential Security Lab");
        var credentialConsent = new CheckBox { Content = "Подтверждаю, что проверяю только свой пароль", Foreground = Brush(UiTokens.TextBody) };
        var credentialResult = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
        body.Children.Add(credentialInput);
        body.Children.Add(credentialConsent);
        body.Children.Add(Button("Проверить локально и очистить", () =>
        {
            if (credentialConsent.IsChecked != true)
            {
                status.Text = "Подтвердите, что проверяете собственный пароль.";
                return;
            }
            var result = CredentialPolicyAssessment.Assess(credentialInput.Password);
            var diversity = CredentialPolicyAssessment.ObservedCharacterDiversity(credentialInput.Password);
            credentialResult.Text = $"{result.Summary}\nДлина: {result.CharacterCount} символов · локальная рекомендация от 15; порог зависит от MFA и конкретного сервиса.\n" + string.Join("\n", result.Recommendations) + "\nПроверка не оценивает утечки, повторное использование или политику конкретного сервиса.";
            credentialResult.Text += $"\nРазнообразие наблюдаемых символов: {diversity:F1} бит по частотам в этой строке. Это не оценка стойкости к подбору.";
            credentialResult.Visibility = Visibility.Visible;
            credentialInput.Password = string.Empty;
            credentialConsent.IsChecked = false;
        }));
        body.Children.Add(credentialResult);
        body.Children.Add(new TextBlock { Text = "Самооценка политики сервиса · отметьте только то, что проверили", Foreground = Brush(UiTokens.AccentBright), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Margin = new Thickness(0, 14, 0, 4) });
        var policySaltedHash = new CheckBox { Content = "Пароли хранятся как хеш с солью по подходящей схеме", Foreground = Brush(UiTokens.TextBody) };
        var policyRateLimit = new CheckBox { Content = "Повторные неудачные попытки входа ограничиваются", Foreground = Brush(UiTokens.TextBody) };
        var policyBlocklist = new CheckBox { Content = "Проверяется блок-лист распространённых или скомпрометированных паролей", Foreground = Brush(UiTokens.TextBody) };
        var policyManagers = new CheckBox { Content = "Разрешены менеджеры паролей и вставка", Foreground = Brush(UiTokens.TextBody) };
        var policyCost = new CheckBox { Content = "Стоимость хеширования периодически пересматривается", Foreground = Brush(UiTokens.TextBody) };
        var policyMfa = new CheckBox { Content = "Доступна многофакторная аутентификация", Foreground = Brush(UiTokens.TextBody) };
        var policyChecks = new[] { policySaltedHash, policyRateLimit, policyBlocklist, policyManagers, policyCost, policyMfa };
        foreach (var check in policyChecks) body.Children.Add(check);
        var policyResult = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
        body.Children.Add(Button("Сформировать локальную самооценку", () =>
        {
            var review = CredentialPolicyAssessment.AssessStoragePolicy(policySaltedHash.IsChecked == true, policyRateLimit.IsChecked == true, policyBlocklist.IsChecked == true, policyManagers.IsChecked == true, policyCost.IsChecked == true, policyMfa.IsChecked == true);
            policyResult.Text = review.MeetsCoreGuidance
                ? "Все пункты самооценки отмечены. Реальное состояние не проверялось независимо."
                : "Не подтверждены пункты:\n• " + string.Join("\n• ", review.UnverifiedControls) + "\nЭто самооценка, а не технический аудит сервиса.";
            policyResult.Visibility = Visibility.Visible;
        }));
        body.Children.Add(policyResult);
        body.Children.Add(Button("Открыть рекомендации NIST SP 800-63B", async () => await Windows.System.Launcher.LaunchUriAsync(new Uri("https://pages.nist.gov/800-63-4/sp800-63b.html"))));
        Card("Учебная лаборатория метаданных хеш-хранилища", "Вставляйте только синтетические метаданные или сведения о собственной системе. Формат не принимает пароль, hash или digest. Проверка выполняется локально и оценивает только структуру, наличие соли и записи параметра стоимости; она не проверяет KDF и не доказывает безопасность.");
        var trainingHashMetadata = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "JSON метаданных · максимум 64 КиБ и 500 записей", PlaceholderText = "[{\"id\":\"lab-a\",\"scheme\":\"PBKDF2-SHA256\",\"saltHex\":\"0011223344556677\",\"workFactor\":1000}]", MaxLength = 65536, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 120 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(trainingHashMetadata, "JSON синтетических или собственных метаданных password storage");
        var comparisonMetadata = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Второй JSON-набор для сравнения солей (необязательно)", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 110, MaxLength = 65536, FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas") };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(comparisonMetadata, "Второй набор метаданных для сравнения солей");
        var trainingHashConsent = new CheckBox { Content = "Подтверждаю, что данные синтетические или относятся только к моей системе", Foreground = Brush(UiTokens.TextBody) };
        var trainingHashResult = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
        body.Children.Add(trainingHashMetadata);
        body.Children.Add(comparisonMetadata);
        body.Children.Add(trainingHashConsent);
        body.Children.Add(Button("Загрузить небезопасный учебный пример", () =>
        {
            trainingHashMetadata.Text = "[{\"id\":\"training-a\",\"scheme\":\"PBKDF2-SHA256\",\"saltHex\":\"0011\",\"workFactor\":0},{\"id\":\"training-b\",\"scheme\":\"PBKDF2-SHA256\",\"saltHex\":\"0011\",\"workFactor\":1}]";
            trainingHashResult.Visibility = Visibility.Collapsed;
        }));
        body.Children.Add(Button("Проверить метаданные локально и очистить", () =>
        {
            if (trainingHashConsent.IsChecked != true)
            {
                status.Text = "Подтвердите, что метаданные учебные или относятся к вашей системе.";
                return;
            }
            try
            {
                var report = CredentialHashMetadataAssessment.Analyze(trainingHashMetadata.Text);
                var sharedSaltCount = string.IsNullOrWhiteSpace(comparisonMetadata.Text) ? (int?)null
                    : CredentialHashMetadataAssessment.CountSharedSalts(trainingHashMetadata.Text, comparisonMetadata.Text);
                trainingHashResult.Text = $"Записей: {report.EntryCount}.\n" + (report.HasFindings
                    ? "• " + string.Join("\n• ", report.Findings)
                    : "Структурных замечаний не найдено. Это не подтверждает корректность KDF, параметров стоимости или безопасность хранения.");
                if (sharedSaltCount is int count)
                    trainingHashResult.Text += $"\nОбщих непустых солей между наборами: {count}. Значения не отображаются.";
            }
            catch (FormatException exception) { trainingHashResult.Text = exception.Message; }
            finally
            {
                trainingHashMetadata.Text = string.Empty;
                comparisonMetadata.Text = string.Empty;
                trainingHashConsent.IsChecked = false;
                trainingHashResult.Visibility = Visibility.Visible;
            }
        }));
        body.Children.Add(trainingHashResult);
        Card("Упражнение · один встроенный синтетический PBKDF2-SHA256 образец", "Выберите только один из встроенных учебных вариантов. Сравнение выполняется локально с одним фиксированным примером; произвольные хеши, файлы и пароли не принимаются. Это демонстрация проверки кандидата, а не инструмент аудита реальных учётных записей.");
        body.Children.Add(new TextBlock { Text = "Выберите один синтетический вариант. Проверка локально сверит его со скрытым образцом · соль 16 байт · PBKDF2-SHA256 · 120 000 итераций.", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
        var trainingHashCandidate = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Вариант учебной фразы", PlaceholderText = "Выберите вариант", MinWidth = 280 };
        foreach (var item in new[]
        {
            ("Вариант A", "Training-only-Radon-24!"),
            ("Вариант B", "Training-only-Radon-42!"),
            ("Вариант C", "Training-only-BlackOps-42!"),
            ("Вариант D", "Training-only-Radon-42")
        }) trainingHashCandidate.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
        var trainingHashCandidateResult = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
        body.Children.Add(trainingHashCandidate);
        body.Children.Add(Button("Проверить учебный кандидат и очистить", () =>
        {
            var candidate = (trainingHashCandidate.SelectedItem as ComboBoxItem)?.Tag as string;
            if (candidate is null)
            {
                status.Text = "Выберите один из встроенных синтетических вариантов.";
                return;
            }
            var matches = CredentialTrainingHashExercise.VerifyBuiltInTrainingPhrase(candidate);
            trainingHashCandidateResult.Text = matches
                ? "Кандидат совпал со встроенным синтетическим PBKDF2 образцом. Это ничего не говорит о чужих или реальных учётных записях."
                : "Кандидат не совпал со встроенным синтетическим образцом.";
            trainingHashCandidate.SelectedIndex = -1;
            trainingHashCandidateResult.Visibility = Visibility.Visible;
        }));
        body.Children.Add(trainingHashCandidateResult);
        Card("Web Attack Simulator · изолированные учебные модели", "Пять детерминированных сценариев используют только встроенные синтетические варианты. Защищённый и уязвимый режимы показывают условные последствия и контрмеры. SQL, HTML, скрипты, сетевые запросы, cookie и реальные учётные записи не обрабатываются.");
        var webSimulatorScenario = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Класс сценария", MinWidth = 280 };
        foreach (var item in new[]
        {
            (WebAttackSimulatorScenario.SqlInjection, "SQL Injection"),
            (WebAttackSimulatorScenario.CrossSiteScripting, "XSS"),
            (WebAttackSimulatorScenario.ServerSideRequestForgery, "SSRF"),
            (WebAttackSimulatorScenario.InsecureDirectObjectReference, "IDOR"),
            (WebAttackSimulatorScenario.CrossSiteRequestForgery, "CSRF")
        }) webSimulatorScenario.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
        var webSimulatorProbe = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Встроенный синтетический вариант", MinWidth = 320 };
        var webSimulatorMode = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Модель обработки", MinWidth = 280 };
        webSimulatorMode.Items.Add(new ComboBoxItem { Content = "Уязвимая модель (только симуляция)", Tag = false });
        webSimulatorMode.Items.Add(new ComboBoxItem { Content = "Защищённая модель", Tag = true });
        webSimulatorMode.SelectedIndex = 1;
        webSimulatorScenario.SelectionChanged += (_, _) =>
        {
            webSimulatorProbe.Items.Clear();
            if (webSimulatorScenario.SelectedItem is not ComboBoxItem { Tag: WebAttackSimulatorScenario scenario }) return;
            foreach (var probe in WebAttackSimulator.GetProbes(scenario))
                webSimulatorProbe.Items.Add(new ComboBoxItem { Content = probe.Label, Tag = probe.Key });
            webSimulatorProbe.SelectedIndex = webSimulatorProbe.Items.Count > 0 ? 0 : -1;
        };
        webSimulatorScenario.SelectedIndex = 0;
        body.Children.Add(webSimulatorScenario);
        body.Children.Add(webSimulatorProbe);
        body.Children.Add(webSimulatorMode);
        var webSimulatorResult = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
        body.Children.Add(Button("Запустить локальную симуляцию", () =>
        {
            if (webSimulatorScenario.SelectedItem is not ComboBoxItem { Tag: WebAttackSimulatorScenario scenario } ||
                webSimulatorProbe.SelectedItem is not ComboBoxItem { Tag: string probeKey } ||
                webSimulatorMode.SelectedItem is not ComboBoxItem { Tag: bool protectedMode })
            {
                status.Text = "Выберите сценарий, синтетический вариант и режим.";
                return;
            }
            var result = WebAttackSimulator.Run(scenario, protectedMode, probeKey);
            webSimulatorResult.Text = $"Симуляция: {result.SimulatedEffect}\nКонтрмера: {result.DefensiveControl}\nНикакое реальное действие не выполнялось.";
            webSimulatorResult.Visibility = Visibility.Visible;
        }));
        body.Children.Add(webSimulatorResult);
        var webPrediction = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ваш прогноз", MinWidth = 280 };
        webPrediction.Items.Add(new ComboBoxItem { Content = "Опасного действия не будет", Tag = false });
        webPrediction.Items.Add(new ComboBoxItem { Content = "Опасное действие произойдёт", Tag = true });
        body.Children.Add(webPrediction);
        body.Children.Add(Button("Проверить прогноз", () =>
        {
            if (webSimulatorScenario.SelectedItem is not ComboBoxItem { Tag: WebAttackSimulatorScenario scenario } ||
                webSimulatorProbe.SelectedItem is not ComboBoxItem { Tag: string probeKey } ||
                webSimulatorMode.SelectedItem is not ComboBoxItem { Tag: bool protectedMode } ||
                webPrediction.SelectedItem is not ComboBoxItem { Tag: bool prediction })
            {
                status.Text = "Выберите сценарий, вариант, режим и прогноз.";
                return;
            }
            var assessment = WebLabExercise.Assess(scenario, protectedMode, probeKey, prediction);
            webSimulatorResult.Text = $"{(assessment.Correct ? "Верно" : "Попробуйте ещё раз")}. {assessment.Explanation}\n{assessment.Result.SimulatedEffect}\nКонтрмера: {assessment.Result.DefensiveControl}";
            webSimulatorResult.Visibility = Visibility.Visible;
            webPrediction.SelectedIndex = -1;
        }));
        body.Children.Add(Button("Использование ключей Black Vault", async () =>
        {
            try
            {
                var usage = await account.GetBlackVaultKeyUsageAsync();
                var lines = new List<string> { $"Активный ID: {usage.GetProperty("activeKeyId").GetString()}" };
                foreach (var key in usage.GetProperty("keys").EnumerateArray())
                {
                    var keyId = key.GetProperty("keyId").GetString() ?? "—";
                    var configured = key.GetProperty("configured").GetBoolean();
                    var active = key.GetProperty("active").GetBoolean();
                    var count = key.GetProperty("fileCount").GetInt32();
                    lines.Add($"{keyId} · {(active ? "активный" : "сохранённый ключ")} · {(configured ? "настроен" : "НЕТ В КОНФИГУРАЦИИ")} · файлов: {count}");
                }
                var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Использование ключей Black Vault", Content = new TextBlock { Text = string.Join("\n", lines), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
                await dialog.ShowAsync();
            }
            catch (Exception ex) { status.Text = "Сводка ключей недоступна: " + Explain(ex); }
        }));
        var title = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Название операции", Header = "Название операции", MaxLength = 160 };
        var objective = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Цель и ожидаемый результат", Header = "Цель", MaxLength = 4000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 75 };
        var scope = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Точная разрешённая область и исключения", Header = "Разрешённая область", MaxLength = 4000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 75 };
        var basis = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Основание или ссылка на подтверждение разрешения", Header = "Основание разрешения", MaxLength = 2000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 60 };
        var priority = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Приоритет операции", MinWidth = 180 };
        foreach (var item in new[] { (1, "Высокий"), (2, "Обычный"), (3, "Низкий") }) priority.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
        priority.SelectedIndex = 1;
        foreach (var field in new[] { title, objective, scope, basis }) body.Children.Add(field);
        body.Children.Add(priority);
        var operationRows = new StackPanel { Spacing = 8 };
        async Task LoadOperations()
        {
            operationRows.Children.Clear();
            var operations = await account.GetBlackOperationsAsync();
            if (operations.Count == 0) operationRows.Children.Add(new TextBlock { Text = "У вас пока нет назначенных операций.", Foreground = Brush(UiTokens.MutedText) });
            foreach (var operation in operations)
            {
                var row = new StackPanel { Spacing = 6, Padding = new Thickness(14), Background = Brush(UiTokens.Card) };
                row.Children.Add(new TextBlock { Text = $"{operation.Title} · {operation.Status} · приоритет {operation.Priority}", Foreground = Brush(UiTokens.Text), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
                row.Children.Add(new TextBlock { Text = $"Операция {operation.Id:D}\nЦель: {operation.Objective}\nРазрешённая область: {operation.AuthorizedScope}\nОснование: {operation.AuthorizationBasis}\nОтветственный: {operation.Creator} · создано {operation.CreatedAt.ToLocalTime():g}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                var memberRows = new StackPanel { Spacing = 3 };
                var members = await account.GetBlackOperationsMembersAsync(operation.Id);
                foreach (var member in members)
                {
                    var memberName = member.TryGetProperty("userName", out var nameValue) ? nameValue.GetString() ?? "Участник" : "Участник";
                    var memberRole = member.TryGetProperty("role", out var roleValue) ? roleValue.GetString() ?? "specialist" : "specialist";
                    var memberPublicId = member.TryGetProperty("astatId", out var astatIdValue) && astatIdValue.TryGetInt64(out var astatId) ? $" · #{astatId:D15}" : "";
                    memberRows.Children.Add(new TextBlock { Text = $"Команда: {memberName}{memberPublicId} · {memberRole}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                }
                row.Children.Add(memberRows);
                try
                {
                    var messageRows = new StackPanel { Spacing = 3 };
                    messageRows.Children.Add(new TextBlock { Text = "Тактическая связь · комнаты операции", Foreground = Brush(UiTokens.Accent), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
                    var roomSelector = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Комната тактической связи", ItemsSource = new[] { "Общая", "Разведка", "Координация", "Отчёты" }, SelectedIndex = 0, MinWidth = 180 };
                    var roomNames = new[] { "general", "intelligence", "coordination", "reporting" };
                    var messageList = new StackPanel { Spacing = 3 };
                    messageRows.Children.Add(roomSelector);
                    messageRows.Children.Add(messageList);
                    int messageGeneration = 0;
                    var seenByRoom = new Dictionary<string, long>(StringComparer.Ordinal);
                    var cachedByRoom = new Dictionary<string, SortedDictionary<long, JsonElement>>(StringComparer.Ordinal);
                    var roomLifetime = new CancellationTokenSource();
                    var roomToken = roomLifetime.Token;
                    messageRows.Unloaded += (_, _) =>
                    {
                        if (!roomToken.IsCancellationRequested) roomLifetime.Cancel();
                        messageGeneration++;
                    };
                    async Task RefreshMessages()
                    {
                        if (roomToken.IsCancellationRequested) return;
                        var generation = ++messageGeneration;
                        messageList.Children.Clear();
                        var selectedRoom = Math.Clamp(roomSelector.SelectedIndex, 0, roomNames.Length - 1);
                        var messages = await account.GetBlackOperationsMessagesAsync(operation.Id, roomNames[selectedRoom], null, roomToken);
                        if (generation != messageGeneration) return;
                        var roomName = roomNames[selectedRoom];
                        bool previouslyViewed = seenByRoom.TryGetValue(roomName, out long previous);
                        long latest = messages.Count == 0 ? previous : messages[^1].GetProperty("id").GetInt64();
                        var newIds = !previouslyViewed ? Array.Empty<long>() : messages.Select(m => m.GetProperty("id").GetInt64()).Where(id => id > previous).ToArray();
                        seenByRoom[roomName] = Math.Max(previous, latest);
                        if (!cachedByRoom.TryGetValue(roomName, out var cached))
                            cachedByRoom[roomName] = cached = new();
                        foreach (var item in messages) cached[item.GetProperty("id").GetInt64()] = item;
                        while (cached.Count > 1000) cached.Remove(cached.Keys.First());
                        var entries = new StackPanel { Spacing = 3 };
                        messageList.Children.Add(entries);
                        if (cached.Count == 0) entries.Children.Add(new TextBlock { Text = "В этой комнате сообщений пока нет.", Foreground = Brush(UiTokens.MutedText) });
                        void AddMessages(IEnumerable<JsonElement> page, bool prepend)
                        {
                            var index = 0;
                            foreach (var message in page)
                            {
                                var author = message.TryGetProperty("author", out var authorValue) ? authorValue.GetString() ?? "Участник" : "Участник";
                                var text = message.TryGetProperty("body", out var bodyValue) ? bodyValue.GetString() ?? "" : "";
                                var at = message.TryGetProperty("createdAt", out var createdValue) && createdValue.TryGetDateTimeOffset(out var stamp) ? stamp.ToLocalTime().ToString("g") : "";
                                var entry = new TextBlock { Text = $"{author} · {at}\n{text}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
                                if (prepend) entries.Children.Insert(index++, entry);
                                else entries.Children.Add(entry);
                            }
                        }
                        var displayed = cached.Values.ToArray();
                        AddMessages(displayed, false);
                        if (newIds.Length > 0)
                        {
                            int firstNewIndex = Array.FindIndex(displayed, m => m.GetProperty("id").GetInt64() > previous);
                            if (firstNewIndex >= 0)
                                entries.Children.Insert(firstNewIndex, new TextBlock { Text = $"Новых сообщений с последнего просмотра · {newIds.Length}", Foreground = Brush(UiTokens.Accent) });
                        }
                        if (displayed.Length > 0 && (messages.Count == 100 || displayed.Length > messages.Count))
                        {
                            long cursor = displayed[0].GetProperty("id").GetInt64();
                            var older = new Button { Content = "Загрузить предыдущие сообщения" };
                            messageList.Children.Insert(0, older);
                            older.Click += async (_, _) =>
                            {
                                older.IsEnabled = false;
                                try
                                {
                                    var page = await account.GetBlackOperationsMessagesAsync(operation.Id, roomNames[selectedRoom], cursor, roomToken);
                                    if (generation != messageGeneration) return;
                                    var additions = page.Where(item => !cached.ContainsKey(item.GetProperty("id").GetInt64())).ToArray();
                                    foreach (var item in additions) cached[item.GetProperty("id").GetInt64()] = item;
                                    AddMessages(additions, true);
                                    if (page.Count > 0) cursor = page[0].GetProperty("id").GetInt64();
                                    older.Visibility = page.Count == 100 ? Visibility.Visible : Visibility.Collapsed;
                                    while (cached.Count > 1000) cached.Remove(cached.Keys.Last());
                                }
                                catch (OperationCanceledException) when (roomToken.IsCancellationRequested) { }
                                catch (Exception ex) { status.Text = "Не удалось загрузить сообщения: " + Explain(ex); }
                                finally { older.IsEnabled = true; }
                            };
                        }
                    }
                    await RefreshMessages();
                    var refreshRoom = Button("Обновить сообщения комнаты", async () =>
                    {
                        try { await RefreshMessages(); status.Text = "Сообщения комнаты обновлены."; }
                        catch (OperationCanceledException) when (roomToken.IsCancellationRequested) { }
                        catch (Exception ex) { status.Text = "Не удалось обновить комнату: " + Explain(ex); }
                    });
                    messageRows.Children.Insert(2, refreshRoom);
                    var autoRefresh = new CheckBox { Content = "Обновлять комнату каждые 30 секунд", IsChecked = false };
                    var roomTimer = DispatcherQueue.CreateTimer();
                    roomTimer.Interval = TimeSpan.FromSeconds(30);
                    bool refreshingRoom = false;
                    roomTimer.Tick += async (_, _) =>
                    {
                        if (refreshingRoom) return;
                        refreshingRoom = true;
                        try { await RefreshMessages(); }
                        catch (OperationCanceledException) when (roomToken.IsCancellationRequested) { roomTimer.Stop(); }
                        catch (Exception ex) { roomTimer.Stop(); autoRefresh.IsChecked = false; status.Text = "Автообновление остановлено: " + Explain(ex); }
                        finally { refreshingRoom = false; }
                    };
                    autoRefresh.Checked += (_, _) => roomTimer.Start();
                    autoRefresh.Unchecked += (_, _) => roomTimer.Stop();
                    messageRows.Unloaded += (_, _) => { roomTimer.Stop(); roomLifetime.Dispose(); };
                    messageRows.Children.Insert(3, autoRefresh);
                    roomSelector.SelectionChanged += async (_, _) => { try { await RefreshMessages(); } catch (OperationCanceledException) when (roomToken.IsCancellationRequested) { } catch (Exception ex) { status.Text = "Не удалось загрузить комнату: " + Explain(ex); } };
                    var messageInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Сообщение участникам этой операции", PlaceholderText = "Текст до 4000 символов", MaxLength = 4000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 55 };
                    messageRows.Children.Add(messageInput);
                    messageRows.Children.Add(Button("Отправить в операцию", async () =>
                    {
                        if (string.IsNullOrWhiteSpace(messageInput.Text)) { status.Text = "Введите текст сообщения."; return; }
                        var selectedRoom = Math.Clamp(roomSelector.SelectedIndex, 0, roomNames.Length - 1);
                        try { await account.SendBlackOperationsMessageAsync(operation.Id, messageInput.Text, roomNames[selectedRoom]); messageInput.Text = ""; status.Text = "Сообщение отправлено в комнату операции."; await RefreshMessages(); }
                        catch (Exception ex) { status.Text = "Не удалось отправить сообщение: " + Explain(ex); }
                    }));
                    row.Children.Add(messageRows);
                }
                catch (Exception ex) { row.Children.Add(new TextBlock { Text = "Тактическая связь недоступна: " + Explain(ex), Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap }); }
                var approvalRows = new StackPanel { Spacing = 4 };
                try
                {
                    var approvals = await account.GetBlackOperationsApprovalsAsync(operation.Id);
                    if (approvals.Count == 0) approvalRows.Children.Add(new TextBlock { Text = operation.Status == "draft" ? "Перед активацией требуется отдельное одобрение участника." : "Запросов согласования пока нет.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    foreach (var approval in approvals)
                    {
                        var approvalId = approval.TryGetProperty("id", out var approvalIdValue) && approvalIdValue.TryGetGuid(out var parsedApprovalId) ? parsedApprovalId : Guid.Empty;
                        var approvalState = approval.TryGetProperty("status", out var approvalStateValue) ? approvalStateValue.GetString() ?? "requested" : "requested";
                        var requestReason = approval.TryGetProperty("requestReason", out var requestReasonValue) ? requestReasonValue.GetString() ?? "" : "";
                        var requestBy = approval.TryGetProperty("requestedBy", out var requestByValue) ? requestByValue.GetString() ?? "" : "";
                        approvalRows.Children.Add(new TextBlock { Text = $"Согласование · {approvalState} · запросил {requestBy}\n{requestReason}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        if (approvalState == "requested" && approval.TryGetProperty("canDecide", out var canDecideValue) && canDecideValue.ValueKind == JsonValueKind.True && approvalId != Guid.Empty)
                        {
                            var decisionReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина решения", PlaceholderText = "Минимум 8 символов", MaxLength = 1000 };
                            approvalRows.Children.Add(decisionReason);
                            foreach (var choice in new[] { ("approved", "Одобрить запуск"), ("rejected", "Отклонить") })
                            {
                                var decisionKey = choice.Item1;
                                approvalRows.Children.Add(Button(choice.Item2, async () =>
                                {
                                    if (decisionReason.Text.Trim().Length < 8) { status.Text = "Укажите причину решения, минимум 8 символов."; return; }
                                    try { await account.DecideBlackOperationsApprovalAsync(operation.Id, approvalId, decisionKey, decisionReason.Text.Trim()); status.Text = decisionKey == "approved" ? "Одобрение записано. Руководитель может активировать операцию." : "Отклонение записано в историю."; await LoadOperations(); }
                                    catch (Exception ex) { status.Text = "Не удалось сохранить решение: " + Explain(ex); }
                                }));
                            }
                        }
                    }
                }
                catch (Exception ex) { approvalRows.Children.Add(new TextBlock { Text = "Согласования недоступны: " + Explain(ex), Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap }); }
                row.Children.Add(new TextBlock { Text = "Согласование запуска", Foreground = Brush(UiTokens.Accent), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
                row.Children.Add(approvalRows);
                if (operation.MemberRole == "lead" && operation.Status == "paused")
                {
                    var resumeReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Обоснование повторного согласования", MaxLength = 1000 };
                    row.Children.Add(resumeReason);
                    row.Children.Add(Button("Запросить согласование возобновления", async () =>
                    {
                        if (resumeReason.Text.Trim().Length < 8) { status.Text = "Укажите обоснование, минимум 8 символов."; return; }
                        try { await account.RequestBlackOperationsApprovalAsync(operation.Id, resumeReason.Text.Trim()); status.Text = "Запрос повторного согласования отправлен."; await LoadOperations(); }
                        catch (Exception ex) { status.Text = "Не удалось запросить согласование: " + Explain(ex); }
                    }));
                }
                row.Children.Add(Button("Сформировать отчёт операции…", async () =>
                {
                    try
                    {
                        var unavailableSections = new HashSet<string>();
                        async Task<T> ReadSection<T>(string section, Func<Task<T>> read, T fallback)
                        {
                            try { return await read(); }
                            catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or InvalidDataException or TaskCanceledException || ex is AccountApiException api && api.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.InternalServerError or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable)
                            {
                                unavailableSections.Add(section);
                                return fallback;
                            }
                        }
                        var emptyPage = (IReadOnlyList<JsonElement>)Array.Empty<JsonElement>();
                        var materials = new List<JsonElement>();
                        DateTime? materialTime = null;
                        Guid? materialIdCursor = null;
                        bool materialsTruncated = true;
                        while (materialsTruncated && materials.Count < 5000)
                        {
                            var page = await ReadSection("materials", () => account.GetBlackOperationsMaterialPageAsync(operation.Id, materialTime, materialIdCursor), emptyPage);
                            materials.AddRange(page);
                            materialsTruncated = page.Count == 200;
                            if (materialsTruncated)
                            {
                                var last = page[^1];
                                materialTime = last.GetProperty("submittedAt").GetDateTime();
                                materialIdCursor = last.GetProperty("id").GetGuid();
                            }
                        }
                        var tasks = new List<JsonElement>();
                        bool tasksTruncated = true;
                        while (tasksTruncated && tasks.Count < 5000)
                        {
                            var page = await ReadSection("tasks", () => account.GetBlackOperationsTaskPageAsync(operation.Id, tasks.Count), emptyPage);
                            tasks.AddRange(page);
                            tasksTruncated = page.Count == 200;
                        }
                        var history = (await ReadSection("history", () => account.GetBlackOperationsHistoryAsync(operation.Id), emptyPage)).ToList();
                        bool historyTruncated = history.Count == 200;
                        while (historyTruncated && history.Count < 5000)
                        {
                            var cursor = history[^1].GetProperty("id").GetInt64();
                            var page = await ReadSection("history", () => account.GetBlackOperationsHistoryAsync(operation.Id, cursor), emptyPage);
                            history.AddRange(page);
                            historyTruncated = page.Count == 200;
                        }
                        var approvals = new List<JsonElement>();
                        bool approvalsTruncated = true;
                        while (approvalsTruncated && approvals.Count < 5000)
                        {
                            var page = await ReadSection("approvals", () => account.GetBlackOperationsApprovalPageAsync(operation.Id, approvals.Count), emptyPage);
                            approvals.AddRange(page);
                            approvalsTruncated = page.Count == 200;
                        }
                        var reportMembers = await ReadSection("members", () => account.GetBlackOperationsMembersAsync(operation.Id), emptyPage);
                        var allEntities = new List<JsonElement>();
                        var allLinks = new List<JsonElement>();
                        bool matrixTruncated = true;
                        for (int offset = 0; matrixTruncated && offset < 5000; offset += 200)
                        {
                            var page = await ReadSection("matrix", () => account.GetBlackOperationsMatrixPageAsync(operation.Id, offset), JsonSerializer.SerializeToElement(new { entities = Array.Empty<int>(), links = Array.Empty<int>() }));
                            var entitiesPage = page.GetProperty("entities");
                            var linksPage = page.GetProperty("links");
                            allEntities.AddRange(entitiesPage.EnumerateArray());
                            allLinks.AddRange(linksPage.EnumerateArray());
                            matrixTruncated = entitiesPage.GetArrayLength() == 200 || linksPage.GetArrayLength() == 200;
                        }
                        var matrix = JsonSerializer.SerializeToElement(new { entities = allEntities, links = allLinks });
                        var surfaceAssets = new List<JsonElement>();
                        bool surfaceTruncated = true;
                        while (surfaceTruncated && surfaceAssets.Count < 5000)
                        {
                            var page = await ReadSection("surface", () => account.GetBlackOperationsSurfacePageAsync(operation.Id, surfaceAssets.Count), emptyPage);
                            surfaceAssets.AddRange(page);
                            surfaceTruncated = page.Count == 200;
                        }
                        var matrixEntities = matrix.TryGetProperty("entities", out var entityArray) && entityArray.ValueKind == JsonValueKind.Array
                            ? entityArray.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
                        var entityLabels = matrixEntities
                            .Where(item => item.TryGetProperty("id", out var id) && id.TryGetGuid(out _))
                            .ToDictionary(item => item.GetProperty("id").GetGuid(), item => Text(item, "label"));
                        string EntityReference(JsonElement item, string key)
                        {
                            if (!item.TryGetProperty(key, out var value) || !value.TryGetGuid(out var id)) return "—";
                            return entityLabels.TryGetValue(id, out var label) ? $"{label} ({id:D})" : id.ToString("D");
                        }
                        static string Text(JsonElement item, string key, string fallback = "—") =>
                            item.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? fallback : fallback;
                        static string Timestamp(JsonElement item, string key) =>
                            item.TryGetProperty(key, out var value) && value.TryGetDateTimeOffset(out var timestamp) ? timestamp.ToString("O") : "—";
                        var report = new StringBuilder();
                        report.AppendLine("# Отчёт операции BLACK OPS");
                        report.AppendLine();
                        report.AppendLine("> КОНФИДЕНЦИАЛЬНО · предназначено для участников этой операции");
                        report.AppendLine($"Сформирован: {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}");
                        report.AppendLine($"Операция: {operation.Id:D}");
                        report.AppendLine($"Статус: {operation.Status} · приоритет: {operation.Priority}");
                        report.AppendLine($"Название: {operation.Title}");
                        report.AppendLine($"Ответственный: {operation.Creator}");
                        report.AppendLine();
                        if (unavailableSections.Count > 0)
                        {
                            report.AppendLine("> Внимание: часть разделов недоступна или загружена частично. Экспорт неполный.");
                            report.AppendLine();
                        }
                        report.AppendLine("## Цель и разрешённая область");
                        report.AppendLine(operation.Objective);
                        report.AppendLine();
                        report.AppendLine("**Область:** " + operation.AuthorizedScope);
                        report.AppendLine();
                        report.AppendLine("**Основание, указанное при создании:** " + operation.AuthorizationBasis);
                        report.AppendLine();
                        report.AppendLine("## Состав команды на момент экспорта");
                        if (unavailableSections.Contains("members")) report.AppendLine("Раздел недоступен или загружен частично.");
                        if (reportMembers.Count == 0 && !unavailableSections.Contains("members")) report.AppendLine("Состав участников пуст.");
                        foreach (var member in reportMembers)
                            report.AppendLine($"- {Text(member, "userName")} · роль в операции: {Text(member, "role")} · ASTAT ID: {(member.TryGetProperty("astatId", out var memberAstatId) ? "#" + memberAstatId.ToString() : "—")}");
                        report.AppendLine();
                        report.AppendLine("## Тактическая связь");
                        report.AppendLine("Сообщения комнат приведены отдельно в хронологическом порядке. Доступ определяется текущим членством.");
                        foreach (var room in new[] { "general", "intelligence", "coordination", "reporting" })
                        {
                            report.AppendLine($"### {room}");
                            var messages = new List<JsonElement>();
                            long? before = null;
                            bool more = true;
                            bool unavailable = false;
                            try
                            {
                                while (more && messages.Count < 5000)
                                {
                                    var page = await account.GetBlackOperationsMessagesAsync(operation.Id, room, before);
                                    messages.AddRange(page);
                                    more = page.Count == 100;
                                    if (page.Count > 0) before = page[0].GetProperty("id").GetInt64();
                                }
                            }
                            catch (Exception) { unavailable = true; }
                            if (messages.Count == 0 && !unavailable) report.AppendLine("Сообщений нет.");
                            foreach (var message in messages.OrderBy(m => m.GetProperty("id").GetInt64()))
                                report.AppendLine($"- #{message.GetProperty("id")} · {Timestamp(message, "createdAt")} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(message, "author"))}: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(message, "body"))}");
                            if (unavailable) report.AppendLine("История комнаты недоступна или загружена частично.");
                            else if (more) report.AppendLine("История могла быть усечена по пределу 5000 сообщений.");
                            report.AppendLine();
                        }
                        report.AppendLine("## Материалы и источники");
                        if (unavailableSections.Contains("materials")) report.AppendLine("Раздел недоступен или загружен частично.");
                        report.AppendLine("Для ссылок из выводов используйте идентификаторы записей в квадратных скобках; идентификатор связывает текст отчёта с записью этой операции, но не подтверждает достоверность содержания.");
                        if (materials.Count == 0 && !unavailableSections.Contains("materials")) report.AppendLine("Материалы не зарегистрированы.");
                        if (materialsTruncated && !unavailableSections.Contains("materials")) report.AppendLine("История материалов могла быть усечена по пределу 5000 записей.");

                        foreach (var item in materials)
                        {
                            var materialReference = item.TryGetProperty("id", out var referenceId) && referenceId.TryGetGuid(out var parsedReferenceId) ? parsedReferenceId.ToString("D") : "не указан";
                            report.AppendLine($"- [MATERIAL {materialReference}] **{AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "title"))}** · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "classification"))} · проверка: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "reviewStatus"))} · уверенность: {(item.TryGetProperty("confidence", out var confidence) ? confidence.ToString() : "—")}/5 · передал: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "submittedBy"))} · время: {Timestamp(item, "submittedAt")}");
                            report.AppendLine($"  - Источник: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "sourceLabel"))}; ссылка/идентификатор: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "sourceReference"))}");
                            if (item.TryGetProperty("hasFile", out var attachmentValue) && attachmentValue.ValueKind == JsonValueKind.True)
                                report.AppendLine("  - Вложение: зашифрованный файл Black Vault присутствует; его байты не включены в Markdown-экспорт.");
                            report.AppendLine("  - Сводка: " + AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "summary")));
                            if (item.TryGetProperty("surfaceAssetId", out var assetId) && assetId.TryGetGuid(out var linkedAsset))
                                report.AppendLine($"  - Связанный актив: {linkedAsset:D}");
                            var transferJson = Text(item, "sourceTransfer", "");
                            if (!string.IsNullOrEmpty(transferJson))
                            {
                                try
                                {
                                    using var transferDocument = JsonDocument.Parse(transferJson);
                                    var transfer = transferDocument.RootElement;
                                    var sourceOperation = transfer.TryGetProperty("operationId", out var opId) ? opId.ToString() : "—";
                                    var sourceMaterial = transfer.TryGetProperty("materialId", out var matId) ? matId.ToString() : "—";
                                    report.AppendLine($"  - Исходная операция: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(sourceOperation)} · материал: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(sourceMaterial)}");
                                    report.AppendLine($"  - Причина передачи: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(transfer, "reason"))}");
                                }
                                catch (JsonException) { report.AppendLine("  - Метаданные исходной передачи недоступны."); }
                            }
                            if (item.TryGetProperty("transferred", out var transferred) && transferred.ValueKind == JsonValueKind.True)
                                report.AppendLine("  - Материал получен через передачу между операциями.");
                            var hash = Text(item, "sha256", "");
                            if (!string.IsNullOrWhiteSpace(hash)) report.AppendLine("  - SHA-256: " + hash);
                            if (item.TryGetProperty("id", out var materialIdElement) && materialIdElement.TryGetGuid(out var reportMaterialId))
                            {
                                try
                                {
                                    var custody = await account.GetBlackOperationsMaterialCustodyAsync(operation.Id, reportMaterialId);
                                    var verified = custody.TryGetProperty("verified", out var verifiedValue) && verifiedValue.ValueKind == JsonValueKind.True;
                                    var custodyEvents = custody.TryGetProperty("events", out var custodyArray) && custodyArray.ValueKind == JsonValueKind.Array ? custodyArray.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
                                    var finalHash = custodyEvents.Length > 0 ? Text(custodyEvents[^1], "eventHash", "—") : "—";
                                    var localChain = JsonSerializer.SerializeToElement(new
                                    {
                                        format = "astatradon-black-vault-custody-v1",
                                        materialId = reportMaterialId,
                                        events = custodyEvents
                                    });
                                    var locallyConsistent = AstatRadon.Core.Diagnostics.CustodyExportVerifier.Verify(localChain, out var chainMessage);
                                    report.AppendLine($"  - Цепочка хранения SHA-256: сервер {(verified ? "подтвердил" : "не подтвердил")} · локальная проверка {(locallyConsistent ? "пройдена" : "не пройдена")} · событий: {custodyEvents.Length} · последний хеш: {finalHash}");
                                    report.AppendLine("  - " + chainMessage);
                                }
                                catch (Exception) { report.AppendLine("  - Цепочка хранения SHA-256: недоступна; серверную проверку не удалось получить."); }
                                try
                                {
                                    var retention = await account.GetBlackVaultRetentionAsync(operation.Id, reportMaterialId);
                                    if (retention.TryGetProperty("configured", out var configured) && configured.ValueKind == JsonValueKind.True)
                                    {
                                        var hold = retention.TryGetProperty("legalHold", out var held) && held.ValueKind == JsonValueKind.True;
                                        var due = retention.TryGetProperty("reviewDue", out var dueValue) && dueValue.ValueKind == JsonValueKind.True;
                                        report.AppendLine($"  - Пересмотр хранения UTC: {Timestamp(retention, "reviewDueAt")} · юридическое удержание: {(hold ? "да" : "нет")} · пересмотр наступил: {(due ? "да" : "нет")}");
                                        report.AppendLine($"  - Причина: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(retention, "reason"))} · изменено: {Timestamp(retention, "updatedAt")}");
                                    }
                                    else report.AppendLine("  - План пересмотра хранения не задан.");
                                }
                                catch (Exception) { report.AppendLine("  - План пересмотра хранения недоступен."); }
                            }
                            if (item.TryGetProperty("id", out var transferMaterialId) && transferMaterialId.TryGetGuid(out var transferMaterial))
                            {
                                int offset = 0;
                                bool more = true;
                                try
                                {
                                    while (more && offset < 1000)
                                    {
                                        var page = await account.GetBlackOperationsMaterialTransfersAsync(operation.Id, transferMaterial, offset);
                                        foreach (var transfer in page)
                                        {
                                            report.AppendLine($"  - Передача в операцию {Text(transfer, "destinationOperation")} · материал {Text(transfer, "destinationMaterial")} · {Timestamp(transfer, "createdAt")}");
                                            report.AppendLine($"    - Причина: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(transfer, "reason"))}");
                                            report.AppendLine($"    - Проверка: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(transfer, "reviewStatus"))} · {Timestamp(transfer, "reviewedAt")} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(transfer, "reviewReason"))}");
                                        }
                                        offset += page.Count;
                                        more = page.Count == 200;
                                    }
                                    if (more) report.AppendLine("  - История передач ограничена 1000 записями.");
                                }
                                catch (Exception) { report.AppendLine("  - История доступных передач загружена частично или недоступна."); }
                                report.AppendLine("  - История передач содержит только операции с текущим доступом.");
                            }
                            var reviewReason = Text(item, "reviewReason", "");
                            if (!string.IsNullOrWhiteSpace(reviewReason)) report.AppendLine($"  - Проверил: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "reviewer"))} · время: {Timestamp(item, "reviewedAt")} · причина: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(reviewReason)}");
                        }
                        report.AppendLine();
                        report.AppendLine("## Задачи");
                        if (unavailableSections.Contains("tasks")) report.AppendLine("Раздел недоступен или загружен частично.");
                        if (tasks.Count == 0 && !unavailableSections.Contains("tasks")) report.AppendLine("Задачи не зарегистрированы.");
                        if (tasksTruncated && !unavailableSections.Contains("tasks")) report.AppendLine("История задач могла быть усечена по пределу 5000 записей.");

                        foreach (var item in tasks)
                        {
                            var taskDueAt = Timestamp(item, "dueAt");
                            var taskReference = item.TryGetProperty("id", out var taskIdValue) && taskIdValue.TryGetGuid(out var taskId) ? taskId.ToString("D") : "не указан";
                            report.AppendLine($"- [TASK {taskReference}] {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "title"))} · статус: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "status"))} · приоритет: {(item.TryGetProperty("priority", out var taskPriority) ? taskPriority.ToString() : "—")} · срок UTC: {(taskDueAt == "—" ? "не задан" : taskDueAt)} · создано: {Timestamp(item, "createdAt")} · изменено: {Timestamp(item, "updatedAt")} — {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "description"))}");
                            report.AppendLine("  - Исполнитель: " + (string.IsNullOrWhiteSpace(AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "assignee", ""))) ? "не назначен" : AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "assignee"))));
                            if (item.TryGetProperty("assignedTo", out var assignedId) && assignedId.TryGetGuid(out var assignedGuid))
                                report.AppendLine("  - ID исполнителя: " + assignedGuid.ToString("D"));
                            if (item.TryGetProperty("requiresIndependentReview", out var reviewRequired) && reviewRequired.ValueKind == JsonValueKind.True)
                                report.AppendLine("  - Независимая проверка · решение: " + Text(item, "reviewDecision", "не принято") + ". Причина отражается в журнале событий.");
                            if (item.TryGetProperty("dependsOn", out var dependencyIds) && dependencyIds.ValueKind == JsonValueKind.Array && dependencyIds.GetArrayLength() > 0)
                            {
                                var dependencyTitles = dependencyIds.EnumerateArray().Where(x => x.TryGetGuid(out _)).Select(x => tasks.FirstOrDefault(candidate => candidate.TryGetProperty("id", out var candidateId) && candidateId.TryGetGuid(out var candidateGuid) && candidateGuid == x.GetGuid())).Select(candidate => candidate.ValueKind == JsonValueKind.Object && candidate.TryGetProperty("title", out var candidateTitle) ? candidateTitle.GetString() ?? "Задача" : "Задача");
                                report.AppendLine("  - Выполнять после: " + string.Join(", ", dependencyTitles));
                            }
                        }
                        report.AppendLine();
                        report.AppendLine("## Матрица связей");
                        if (unavailableSections.Contains("matrix")) report.AppendLine("Раздел недоступен или загружен частично.");
                        if (matrixTruncated && !unavailableSections.Contains("matrix")) report.AppendLine("Матрица могла быть усечена по пределу 5000 сущностей и 5000 связей.");

                        if (matrixEntities.Length == 0 && !unavailableSections.Contains("matrix")) report.AppendLine("Сущности не зарегистрированы.");
                        else foreach (var item in matrixEntities)
                        {
                            var entityReference = item.TryGetProperty("id", out var entityIdValue) && entityIdValue.TryGetGuid(out var entityId) ? entityId.ToString("D") : "не указан";
                            report.AppendLine($"- [ENTITY {entityReference}] {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "label"))} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "kind"))} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "classification"))} · уверенность {(item.TryGetProperty("confidence", out var entityConfidence) ? entityConfidence.ToString() : "—")}/5 · источник: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "sourceReference"))} · время: {Timestamp(item, "createdAt")} — {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "summary"))}");
                            report.AppendLine($"  - Независимая проверка: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "reviewStatus"))} · время: {Timestamp(item, "reviewedAt")} · ID проверяющего: {(item.TryGetProperty("reviewedBy", out var reviewer) && reviewer.TryGetGuid(out var reviewerId) ? reviewerId.ToString("D") : "—")} · причина: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "reviewReason"))}");
                        }
                        if (matrix.TryGetProperty("links", out var links) && links.ValueKind == JsonValueKind.Array)
                        {
                            report.AppendLine();
                            report.AppendLine("Связи:");
                            if (links.GetArrayLength() == 0 && !unavailableSections.Contains("matrix")) report.AppendLine("Связи между сущностями не зарегистрированы.");
                            foreach (var item in links.EnumerateArray())
                            {
                                var linkReference = item.TryGetProperty("id", out var linkIdValue) && linkIdValue.TryGetGuid(out var linkId) ? linkId.ToString("D") : "?";
                                report.AppendLine($"- [LINK {linkReference}] {EntityReference(item, "fromEntity")} → {EntityReference(item, "toEntity")} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "relation"))} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "classification"))} · уверенность {(item.TryGetProperty("confidence", out var linkConfidence) ? linkConfidence.ToString() : "—")}/5 · время: {Timestamp(item, "createdAt")} — {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "explanation"))}");
                                report.AppendLine($"  - Независимая проверка: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "reviewStatus"))} · время: {Timestamp(item, "reviewedAt")} · ID проверяющего: {(item.TryGetProperty("reviewedBy", out var reviewer) && reviewer.TryGetGuid(out var reviewerId) ? reviewerId.ToString("D") : "—")} · причина: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "reviewReason"))}");
                            }
                        }
                        report.AppendLine();
                        report.AppendLine("## Ручной инвентарь поверхности атаки");
                        if (unavailableSections.Contains("surface")) report.AppendLine("Раздел недоступен или загружен частично.");
                        if (surfaceAssets.Count == 0 && !unavailableSections.Contains("surface")) report.AppendLine("Активы не зарегистрированы.");
                        if (surfaceTruncated && !unavailableSections.Contains("surface")) report.AppendLine("Инвентарь поверхности мог быть усечён по пределу 5000 записей.");

                        foreach (var item in surfaceAssets)
                        {
                            var assetReference = item.TryGetProperty("id", out var assetIdValue) && assetIdValue.TryGetGuid(out var assetId) ? assetId.ToString("D") : "не указан";
                            report.AppendLine($"- [ASSET {assetReference}] {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "assetType"))} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "identifier"))} · scope: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "scopeReference"))} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "classification"))} · уверенность {(item.TryGetProperty("confidence", out var assetConfidence) ? assetConfidence.ToString() : "—")}/5 · источник: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "sourceReference"))} · время: {Timestamp(item, "createdAt")} — {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "details"))}");
                        }
                        report.AppendLine();
                        report.AppendLine("## Согласования");
                        if (unavailableSections.Contains("approvals")) report.AppendLine("Раздел недоступен или загружен частично.");
                        if (approvals.Count == 0 && !unavailableSections.Contains("approvals")) report.AppendLine("Запросы согласования не зарегистрированы.");
                        if (approvalsTruncated && !unavailableSections.Contains("approvals")) report.AppendLine("История согласований могла быть усечена по пределу 5000 записей.");

                        foreach (var item in approvals)
                        {
                            var approvalReference = item.TryGetProperty("id", out var approvalIdValue) && approvalIdValue.TryGetGuid(out var approvalId) ? approvalId.ToString("D") : "не указан";
                            report.AppendLine($"- [APPROVAL {approvalReference}] {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "status"))} · запросил {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "requestedBy"))} · время: {Timestamp(item, "requestedAt")}: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "requestReason"))}. Решение: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "decisionReason"))} · решил {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "decidedBy"))} · время: {Timestamp(item, "decidedAt")}");
                        }
                        report.AppendLine();
                        report.AppendLine("## Сводная временная линия");
                        var timeline = new List<AstatRadon.Core.Diagnostics.ReportTimelineEntry>();
                        void AddTimeline(IEnumerable<JsonElement> items, string kind, string timeKey, string labelKey, bool numeric = false) =>
                            timeline.AddRange(AstatRadon.Core.Diagnostics.ReportTimeline.Read(items, kind, timeKey, labelKey, numeric));
                        AddTimeline(materials, "MATERIAL", "submittedAt", "title");
                        AddTimeline(materials, "MATERIAL_REVIEW", "reviewedAt", "reviewStatus");
                        AddTimeline(tasks, "TASK", "createdAt", "title");
                        AddTimeline(matrixEntities, "ENTITY", "createdAt", "label");
                        if (matrix.TryGetProperty("links", out var timelineLinks) && timelineLinks.ValueKind == JsonValueKind.Array)
                            AddTimeline(timelineLinks.EnumerateArray(), "LINK", "createdAt", "relation");
                        AddTimeline(surfaceAssets, "ASSET", "createdAt", "identifier");
                        AddTimeline(approvals, "APPROVAL", "requestedAt", "status");
                        AddTimeline(approvals, "APPROVAL_DECISION", "decidedAt", "status");
                        AddTimeline(history, "EVENT", "createdAt", "action", true);
                        report.AppendLine("По времени создания, запроса и доступных решений, UTC. Отсутствующие и некорректные даты пропущены. Остальные события изменения приведены в журнале.");
                        foreach (var entry in AstatRadon.Core.Diagnostics.ReportTimeline.Order(timeline))
                            report.AppendLine($"- {entry.Time:O} · [{entry.Kind} {entry.Id}] {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(entry.Label)}");
                        if (timeline.Count == 0) report.AppendLine("Нет доступных записей с датой и идентификатором.");
                        report.AppendLine();
                        report.AppendLine("## Журнал событий");
                        if (unavailableSections.Contains("history")) report.AppendLine("Раздел недоступен или загружен частично.");
                        if (history.Count == 0 && !unavailableSections.Contains("history")) report.AppendLine("События не зарегистрированы.");
                        foreach (var item in history.AsEnumerable().Reverse())
                        {
                            var when = item.TryGetProperty("createdAt", out var date) && date.TryGetDateTimeOffset(out var timestamp) ? timestamp.ToString("O") : "время не указано";
                            var eventReference = item.TryGetProperty("id", out var eventIdValue) && eventIdValue.TryGetInt64(out var eventId) ? eventId.ToString(System.Globalization.CultureInfo.InvariantCulture) : "не указан";
                            report.AppendLine($"- [EVENT {eventReference}] {when} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "actor"))} · {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "action"))}: {AstatRadon.Core.Diagnostics.ReportMarkdown.Inline(Text(item, "detail"))}");
                        }
                        report.AppendLine();
                        var summaryInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Краткое резюме", PlaceholderText = "Что исследовалось и каков результат", MaxLength = 4000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 75 };
                        var findingsInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Выводы аналитика", PlaceholderText = "Ссылайтесь на [MATERIAL ID], [TASK ID], [ENTITY ID], [ASSET ID], [APPROVAL ID] или [EVENT ID]; отделите факты от гипотез", MaxLength = 8000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 110 };
                        var limitationsInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ограничения и методика", PlaceholderText = "Недостающие данные, метод, временные и технические ограничения", MaxLength = 4000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 85 };
                        var reportDraftFields = new StackPanel { Spacing = 10, Children = { summaryInput, findingsInput, limitationsInput } };
                        var reportDraftDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Аналитическая часть отчёта", Content = new ScrollViewer { Content = reportDraftFields, MaxHeight = 560 }, PrimaryButtonText = "Продолжить к сохранению", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot };
                        var knownCitations = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        void RegisterCitations(IEnumerable<JsonElement> records, string kind, bool numericId = false)
                        {
                            foreach (var record in records)
                            {
                                if (!record.TryGetProperty("id", out var recordId)) continue;
                                var value = numericId
                                    ? recordId.TryGetInt64(out var number) ? number.ToString(System.Globalization.CultureInfo.InvariantCulture) : ""
                                    : recordId.TryGetGuid(out var guid) ? guid.ToString("D") : "";
                                if (!string.IsNullOrWhiteSpace(value)) knownCitations.Add($"{kind}|{value}");
                            }
                        }
                        RegisterCitations(materials, "MATERIAL");
                        RegisterCitations(tasks, "TASK");
                        RegisterCitations(matrixEntities, "ENTITY");
                        if (matrix.TryGetProperty("links", out var citationLinks) && citationLinks.ValueKind == JsonValueKind.Array)
                            RegisterCitations(citationLinks.EnumerateArray(), "LINK");
                        RegisterCitations(surfaceAssets, "ASSET");
                        RegisterCitations(approvals, "APPROVAL");
                        RegisterCitations(history, "EVENT", numericId: true);
                        while (true)
                        {
                            if (await reportDraftDialog.ShowAsync() != ContentDialogResult.Primary) return;
                            if (string.IsNullOrWhiteSpace(limitationsInput.Text))
                            {
                                var limitationsReview = await new ContentDialog
                                {
                                    RequestedTheme = ElementTheme.Dark,
                                    Title = "Ограничения отчёта не заполнены",
                                    Content = "Укажите методику, недостающие данные и границы выводов. При продолжении отчёт будет явно помечен как не содержащий описания ограничений.",
                                    PrimaryButtonText = "Продолжить с пометкой",
                                    CloseButtonText = "Заполнить",
                                    DefaultButton = ContentDialogButton.Close,
                                    XamlRoot = Content.XamlRoot
                                }.ShowAsync();
                                if (limitationsReview != ContentDialogResult.Primary) continue;
                            }
                            var citationCheck = AstatRadon.Core.Diagnostics.ReportCitationValidator.Validate(
                                [summaryInput.Text, findingsInput.Text, limitationsInput.Text], knownCitations);
                            var unreferencedLines = AstatRadon.Core.Diagnostics.ReportCitationValidator.FindUnreferencedFindingLines(findingsInput.Text, knownCitations);
                            if (unreferencedLines.Count > 0)
                            {
                                var review = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Выводы без ссылок", Content = $"Строки выводов без ссылки на запись выгрузки: {string.Join(", ", unreferencedLines.Take(20))}. Ссылка помогает найти запись и не подтверждает вывод.", PrimaryButtonText = "Продолжить", CloseButtonText = "Исправить", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot }.ShowAsync();
                                if (review != ContentDialogResult.Primary) continue;
                            }
                            var citedReviews = AstatRadon.Core.Diagnostics.ReportCitationValidator.GetCitedMaterialReviews(findingsInput.Text, materials);
                            var reviewReferences = AstatRadon.Core.Diagnostics.ReportCitationValidator.FindMaterialReviewWarnings(findingsInput.Text, materials);
                            if (citedReviews.Pending + citedReviews.Rejected + citedReviews.Unknown > 0)
                            {
                                var reviewWarning = await new ContentDialog
                                {
                                    RequestedTheme = ElementTheme.Dark,
                                    Title = "Статусы цитируемых материалов",
                                    Content = $"Ожидают проверки: {citedReviews.Pending}, отклонено: {citedReviews.Rejected}, неизвестно: {citedReviews.Unknown}.\n{string.Join("\n", reviewReferences.Take(10))}\nПроверьте основания выводов перед передачей отчёта.",
                                    PrimaryButtonText = "Продолжить",
                                    CloseButtonText = "Исправить",
                                    DefaultButton = ContentDialogButton.Close,
                                    XamlRoot = Content.XamlRoot
                                }.ShowAsync();
                                if (reviewWarning != ContentDialogResult.Primary) continue;
                            }
                            var unknownCitations = citationCheck.Unknown.Concat(citationCheck.Malformed).ToArray();
                            if (unknownCitations.Length == 0) break;
                            var citationWarning = new ContentDialog
                            {
                                RequestedTheme = ElementTheme.Dark,
                                Title = "Ссылки требуют проверки",
                                Content = $"Эти ссылки отсутствуют в выгрузке или имеют неверный формат: {string.Join(", ", unknownCitations.Take(10))}. Всего: {unknownCitations.Length}. Сервер отклонит неверный формат и ссылки вне операции. Можно исправить их или продолжить локальный экспорт. Ссылки не подтверждают достоверность выводов.",
                                PrimaryButtonText = "Продолжить",
                                CloseButtonText = "Исправить",
                                DefaultButton = ContentDialogButton.Close,
                                XamlRoot = Content.XamlRoot
                            };
                            if (await citationWarning.ShowAsync() != ContentDialogResult.Primary) continue;
                            break;
                        }
                        var coverage = AstatRadon.Core.Diagnostics.ReportCitationValidator.GetFindingCoverage(findingsInput.Text, knownCitations);
                        var materialReviews = AstatRadon.Core.Diagnostics.ReportCitationValidator.GetCitedMaterialReviews(findingsInput.Text, materials);
                        report.AppendLine("## Проверка цитируемых материалов");
                        report.AppendLine($"Принято при проверке: {materialReviews.Accepted}; ожидают проверки: {materialReviews.Pending}; отклонено: {materialReviews.Rejected}; статус неизвестен: {materialReviews.Unknown}.");
                        report.AppendLine("Статус проверки материала не подтверждает истинность вывода.");
                        report.AppendLine();
                        report.AppendLine("## Ссылки выводов на записи");
                        report.AppendLine($"Записей в выгрузке: {coverage.KnownCount}; упомянуто в выводах: {coverage.ReferencedCount}.");
                        report.AppendLine("Отсутствие ссылки не означает, что запись не изучалась. Ссылки не подтверждают достоверность выводов.");
                        report.AppendLine();
                        report.AppendLine("## Краткое резюме");
                        report.AppendLine(string.IsNullOrWhiteSpace(summaryInput.Text) ? "Не заполнено." : summaryInput.Text.Trim());
                        report.AppendLine();
                        report.AppendLine("## Выводы аналитика");
                        report.AppendLine(string.IsNullOrWhiteSpace(findingsInput.Text) ? "Не заполнены. Этот отчёт сам по себе не устанавливает личность оператора, причинность или факт правонарушения." : findingsInput.Text.Trim());
                        report.AppendLine();
                        report.AppendLine("## Методика и ограничения");
                        report.AppendLine(string.IsNullOrWhiteSpace(limitationsInput.Text) ? "Методика и ограничения не указаны. Полнота и применимость выводов требуют отдельной проверки." : limitationsInput.Text.Trim());
                        report.AppendLine();
                        report.AppendLine("## Ограничения автоматической выгрузки");
                        var limitedSections = new List<string>();
                        if (materialsTruncated && !unavailableSections.Contains("materials")) limitedSections.Add("материалы");
                        if (tasksTruncated && !unavailableSections.Contains("tasks")) limitedSections.Add("задачи");
                        if (historyTruncated && !unavailableSections.Contains("history")) limitedSections.Add("журнал");
                        if (approvalsTruncated && !unavailableSections.Contains("approvals")) limitedSections.Add("согласования");
                        if (matrixTruncated && !unavailableSections.Contains("matrix")) limitedSections.Add("матрица");
                        if (surfaceTruncated && !unavailableSections.Contains("surface")) limitedSections.Add("инвентарь");
                        if (limitedSections.Count > 0) report.AppendLine("Достигнут предел загрузки для разделов: " + string.Join(", ", limitedSections) + ".");
                        if (unavailableSections.Count > 0) report.AppendLine("Часть разделов не удалось загрузить полностью. Повторите экспорт после восстановления доступа к данным.");

                        report.AppendLine("Это локально сформированный снимок данных, доступных текущему участнику на момент экспорта. История показана в хронологическом порядке и ограничена 5000 событиями. Серверная версия сохраняет переданный текст с SHA-256 и временем приёма, однако не подтверждает полноту, содержание или юридическую силу и не является сертифицированным хранением доказательств. Область и основание сохранены со слов создателя; сервер не проверяет документ разрешения. Отсутствие записи не доказывает отсутствие события. Материалы, задачи, сущности и связи ограничены серверными лимитами выдачи; проверьте исходные записи перед публикацией или передачей отчёта.");
                        if (historyTruncated && !unavailableSections.Contains("history")) report.AppendLine("История могла быть усечена по пределу 5000 событий.");
                        var reportText = report.ToString();
                        IReadOnlyList<JsonElement> latestReportVersions = Array.Empty<JsonElement>();
                        bool versionAvailable = operation.MemberRole == "lead";
                        if (versionAvailable)
                        {
                            try { latestReportVersions = await account.GetBlackOperationsReportVersionsAsync(operation.Id); }
                            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException ||
                                ex is AccountApiException api && api.StatusCode is HttpStatusCode.InternalServerError or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable)
                            {
                                versionAvailable = false;
                            }
                        }
                        var expectedReportVersion = latestReportVersions.Count == 0 ? 0 : latestReportVersions[0].GetProperty("version").GetInt32();
                        bool canSaveToServer = versionAvailable && reportText.Length <= 250000;
                        if (operation.MemberRole == "lead" && !versionAvailable)
                            status.Text = "История серверных версий недоступна. Доступен локальный экспорт.";
                        if (versionAvailable && reportText.Length > 250000)
                            status.Text = "Отчёт превышает предел серверной версии. Доступен локальный экспорт.";
                        var saveReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина сохранения серверной версии", PlaceholderText = "Минимум 8 символов", MaxLength = 500 };
                        var savePanel = new StackPanel { Spacing = 8 };
                        savePanel.Children.Add(new TextBlock { Text = canSaveToServer ? "Сервер создаст новую версию отчёта и сохранит исходный Markdown, SHA-256, автора, время и причину. Версии доступны участникам операции и не редактируются через приложение." : "Экспорт будет сохранён только на этом устройстве." , TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) });
                        if (canSaveToServer) savePanel.Children.Add(saveReason);
                        var saveDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Сохранение отчёта", Content = savePanel, PrimaryButtonText = canSaveToServer ? "Сохранить серверную версию" : "Экспортировать локально", SecondaryButtonText = canSaveToServer ? "Экспортировать локально" : "", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot };
                        var saveChoice = await saveDialog.ShowAsync();
                        if (saveChoice == ContentDialogResult.None) return;
                        if (canSaveToServer && saveChoice == ContentDialogResult.Primary)
                        {
                            if (saveReason.Text.Trim().Length < 8) { status.Text = "Укажите причину сохранения, минимум 8 символов."; return; }
                            try
                            {
                                var saved = await account.CreateBlackOperationsReportVersionAsync(operation.Id, reportText, saveReason.Text.Trim(), expectedReportVersion);
                                status.Text = $"Серверная версия отчёта {saved.GetProperty("version").GetInt32()} сохранена · SHA-256 {saved.GetProperty("sha256").GetString()}";
                                return;
                            }
                            catch (AccountApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
                            {
                                var conflict = new ContentDialog
                                {
                                    RequestedTheme = ElementTheme.Dark, Title = "Конфликт сохранения",
                                    Content = "Сервер отклонил сохранение. Можно экспортировать текущий черновик на устройство и затем проверить актуальную историю отчёта.",
                                    PrimaryButtonText = "Экспортировать черновик", CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot
                                };
                                if (await conflict.ShowAsync() != ContentDialogResult.Primary) { status.Text = Explain(ex); return; }
                            }
                        }
                        var picker = new FileSavePicker { SuggestedFileName = $"black-ops-operation-{operation.Id:N}-report" };
                        picker.FileTypeChoices.Add("Markdown", [".md"]);
                        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                        var file = await picker.PickSaveFileAsync();
                        if (file is null) return;
                        await FileIO.WriteTextAsync(file, reportText);
                        status.Text = "Черновик отчёта сформирован и сохранён локально.";
                    }
                    catch (Exception ex) { status.Text = "Не удалось сформировать отчёт: " + Explain(ex); }
                }));
                row.Children.Add(Button("История серверных версий отчёта", async () =>
                {
                    try
                    {
                        var versions = (await account.GetBlackOperationsReportVersionsAsync(operation.Id)).ToList();
                        var versionsPanel = new StackPanel { Spacing = 8 };
                        versionsPanel.Children.Add(new TextBlock { Text = "История загружается по 20 серверных версий. SHA-256 идентифицирует сохранённый текст, но не подтверждает полноту или юридическую силу отчёта.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) });
                        if (versions.Count == 0) versionsPanel.Children.Add(new TextBlock { Text = "Серверные версии пока не сохранены.", Foreground = Brush(UiTokens.MutedText) });
                        bool historyEnded = false;
                        void RenderVersions()
                        {
                            while (versionsPanel.Children.Count > 1) versionsPanel.Children.RemoveAt(1);
                            if (versions.Count == 0) versionsPanel.Children.Add(new TextBlock { Text = "Серверные версии пока не сохранены.", Foreground = Brush(UiTokens.MutedText) });
                        foreach (var version in versions)
                        {
                            var versionNumber = version.GetProperty("version").GetInt32();
                            var content = version.GetProperty("content").GetString() ?? string.Empty;
                            var hash = version.GetProperty("sha256").GetString() ?? "—";
                            if (!AstatRadon.Core.Diagnostics.ReportContentIntegrity.Verify(content, hash))
                            {
                                versionsPanel.Children.Add(new TextBlock { Text = $"Версия {versionNumber} не прошла локальную проверку SHA-256. Просмотр и экспорт отключены.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) });
                                continue;
                            }
                            var createdAt = version.GetProperty("createdAt").GetDateTimeOffset().ToString("O");
                            versionsPanel.Children.Add(new TextBlock { Text = $"Версия {versionNumber} · {createdAt} · {version.GetProperty("createdBy").GetString()}\nSHA-256: {hash}\nПричина: {version.GetProperty("reason").GetString()}", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) });
                            var preview = new ScrollViewer
                            {
                                Content = new TextBlock { Text = content, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Foreground = Brush(UiTokens.Text) },
                                MaxHeight = 400, Visibility = Visibility.Collapsed
                            };
                            versionsPanel.Children.Add(Button($"Просмотреть версию {versionNumber}", () =>
                            {
                                preview.Visibility = preview.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
                            }));
                            versionsPanel.Children.Add(preview);
                            versionsPanel.Children.Add(Button($"Экспортировать версию {versionNumber}", async () =>
                            {
                                var picker = new FileSavePicker { SuggestedFileName = $"black-ops-operation-{operation.Id:N}-report-v{versionNumber}" };
                                picker.FileTypeChoices.Add("Markdown", [".md"]);
                                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                var file = await picker.PickSaveFileAsync();
                                if (file is null) return;
                                await FileIO.WriteBytesAsync(file, System.Text.Encoding.UTF8.GetBytes(content));
                                using var exported = await file.OpenStreamForReadAsync();
                                if (!await AstatRadon.Core.Diagnostics.ReportContentIntegrity.VerifyExportAsync(exported, hash))
                                {
                                    status.Text = "Экспорт записан, но повторная проверка SHA-256 не пройдена. Не используйте файл как проверенную копию.";
                                    return;
                                }
                                status.Text = $"Серверная версия отчёта {versionNumber} экспортирована и проверена повторным чтением. SHA-256: {hash}";
                            }));
                        }
                        var verifiedVersions = versions.Select(v => (
                            Number: v.GetProperty("version").GetInt32(),
                            Content: v.GetProperty("content").GetString() ?? string.Empty,
                            Hash: v.GetProperty("sha256").GetString()))
                            .Where(v => AstatRadon.Core.Diagnostics.ReportContentIntegrity.Verify(v.Content, v.Hash)).ToArray();
                        if (verifiedVersions.Length >= 2)
                        {
                            var from = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Исходная версия" };
                            var to = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Сравниваемая версия" };
                            foreach (var v in verifiedVersions.OrderBy(v => v.Number)) { from.Items.Add(v.Number.ToString()); to.Items.Add(v.Number.ToString()); }
                            from.SelectedIndex = 0;
                            to.SelectedIndex = verifiedVersions.Length - 1;
                            var diffText = new TextBlock { TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Foreground = Brush(UiTokens.Text) };
                            versionsPanel.Children.Add(from);
                            versionsPanel.Children.Add(to);
                            string? comparisonExport = null;
                            versionsPanel.Children.Add(Button("Сравнить версии", () =>
                            {
                                if (from.SelectedItem is not string a || to.SelectedItem is not string b) return;
                                var before = verifiedVersions.Single(v => v.Number.ToString() == a).Content;
                                var after = verifiedVersions.Single(v => v.Number.ToString() == b).Content;
                                var diff = AstatRadon.Core.Diagnostics.ReportVersionComparison.CompareChanges(before, after);
                                var beforeVersion = verifiedVersions.Single(v => v.Number.ToString() == a);
                                var afterVersion = verifiedVersions.Single(v => v.Number.ToString() == b);
                                comparisonExport = JsonSerializer.Serialize(new
                                {
                                    format = "astatradon-report-comparison-v1", comparedAtUtc = DateTimeOffset.UtcNow,
                                    operationId = operation.Id,
                                    before = new { version = beforeVersion.Number, sha256 = beforeVersion.Hash },
                                    after = new { version = afterVersion.Number, sha256 = afterVersion.Hash },
                                    diff.UsedSingleRangeFallback, diff.Changes,
                                    limitation = "Сравнение показывает изменения текста. Хеши не удостоверяют происхождение отчёта."
                                }, new JsonSerializerOptions { WriteIndented = true });

                                var lines = diff.Changes.SelectMany(change =>
                                    new[] { $"Строки {change.BeforeLine} → {change.AfterLine}" }
                                    .Concat(change.Removed.Select(l => "− " + l))
                                    .Concat(change.Added.Select(l => "+ " + l))).ToArray();
                                diffText.Text = lines.Length == 0 ? "Изменений нет." :
                                    (diff.UsedSingleRangeFallback ? "Большой отчёт · показан общий изменённый диапазон.\n" : "") +
                                    string.Join("\n", lines.Take(200)) +
                                    (lines.Length > 200 ? "\nПоказаны первые 200 строк изменений." : "");
                            }));
                            versionsPanel.Children.Add(diffText);
                            var exportComparison = Button("Экспортировать сравнение JSON", async () =>
                            {
                                if (comparisonExport is null) { status.Text = "Сначала сравните версии."; return; }
                                try
                                {
                                    var picker = new FileSavePicker { SuggestedFileName = $"black-ops-operation-{operation.Id:N}-report-comparison" };
                                    picker.FileTypeChoices.Add("JSON", [".json"]);
                                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                    var file = await picker.PickSaveFileAsync();
                                    if (file is null) return;
                                    await FileIO.WriteTextAsync(file, comparisonExport);
                                    status.Text = "Сравнение версий сохранено локально.";
                                }
                                catch (Exception ex) { status.Text = "Не удалось экспортировать сравнение: " + Explain(ex); }
                            });
                            versionsPanel.Children.Add(exportComparison);
                            versionsPanel.Children.Add(Button("Проверить JSON сравнения", async () =>
                            {
                                if (from.SelectedItem is not string a || to.SelectedItem is not string b) return;
                                var before = verifiedVersions.Single(v => v.Number.ToString() == a);
                                var after = verifiedVersions.Single(v => v.Number.ToString() == b);
                                try
                                {
                                    var picker = new FileOpenPicker();
                                    picker.FileTypeFilter.Add(".json");
                                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                    var file = await picker.PickSingleFileAsync();
                                    if (file is null) return;
                                    using var stream = await file.OpenStreamForReadAsync();
                                    using var buffer = new MemoryStream();
                                    var chunk = new byte[8192];
                                    int count;
                                    while ((count = await stream.ReadAsync(chunk.AsMemory())) > 0)
                                    {
                                        if (buffer.Length + count > AstatRadon.Core.Diagnostics.ReportComparisonArtifact.MaximumBytes)
                                            throw new InvalidDataException("Файл слишком большой.");
                                        buffer.Write(chunk, 0, count);
                                    }
                                    var json = System.Text.Encoding.UTF8.GetString(buffer.ToArray()).TrimStart('\uFEFF');
                                    bool valid = AstatRadon.Core.Diagnostics.ReportComparisonArtifact.Verify(json, operation.Id,
                                        before.Number, before.Content, before.Hash, after.Number, after.Content, after.Hash);
                                    diffText.Text = valid ? "JSON соответствует выбранным серверным версиям и их изменениям." :
                                        "JSON не соответствует выбранным версиям или повреждён.";
                                }
                                catch (Exception ex) { diffText.Text = "Не удалось проверить JSON: " + Explain(ex); }
                            }));

                        }
                            if (!historyEnded && versions.Count > 0 && versions.Count % 20 == 0)
                            {
                                versionsPanel.Children.Add(Button("Загрузить предыдущие версии", async () =>
                                {
                                    try
                                    {
                                        var cursor = versions.Min(v => v.GetProperty("version").GetInt32());
                                        var older = await account.GetOlderBlackOperationsReportVersionsAsync(operation.Id, cursor);
                                        versions.AddRange(older);
                                        historyEnded = older.Count < 20;
                                        RenderVersions();
                                        if (older.Count == 0) status.Text = "Предыдущих версий нет.";
                                    }
                                    catch (Exception ex) { status.Text = "Не удалось загрузить версии: " + Explain(ex); }
                                }));
                            }
                        }
                        RenderVersions();
                        var versionsDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Серверные версии отчёта", Content = new ScrollViewer { Content = versionsPanel, MaxHeight = 560 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
                        await versionsDialog.ShowAsync();
                    }
                    catch (Exception ex) { status.Text = "Не удалось загрузить версии отчёта: " + Explain(ex); }
                }));
                if (operation.MemberRole == "lead" && operation.Status == "draft")
                {
                    row.Children.Add(Button("История черновика", async () =>
                    {
                        try {
                            var revisions = await account.GetBlackOperationsDraftRevisionsAsync(operation.Id);
                            var lines = revisions.Select(r => $"{r.GetProperty("createdAt").GetDateTime():u} · {r.GetProperty("actor").GetString()} · {r.GetProperty("reason").GetString()}\n{r.GetProperty("previous").ToString()}");
                            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Предыдущие версии черновика",
                                Content = new ScrollViewer { MaxHeight = 500, Content = new TextBlock { Text = string.Join("\n\n", lines.DefaultIfEmpty("Изменений пока нет.")), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) } },
                                CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
                            await dialog.ShowAsync();
                        } catch (Exception ex) { status.Text = "История недоступна: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Редактировать черновик", async () =>
                    {
                        var panel = new StackPanel { Spacing = 8 };
                        TextBox Field(string label, string value, int limit) => new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = label, Text = value, MaxLength = limit };
                        var editTitle = Field("Название", operation.Title, 160);
                        var editObjective = Field("Цель", operation.Objective, 4000);
                        var editScope = Field("Разрешённая область", operation.AuthorizedScope, 4000);
                        var editBasis = Field("Основание", operation.AuthorizationBasis, 2000);
                        var editPriority = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Приоритет" };
                        foreach (var level in new[] { 1, 2, 3 }) editPriority.Items.Add(new ComboBoxItem { Content = level.ToString(), Tag = level });
                        editPriority.SelectedIndex = operation.Priority - 1;
                        var editReason = Field("Причина изменения", "", 500);
                        foreach (var field in new UIElement[] { editTitle, editObjective, editScope, editBasis, editPriority, editReason }) panel.Children.Add(field);
                        var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Редактирование черновика",
                            Content = new ScrollViewer { Content = panel, MaxHeight = 500 }, PrimaryButtonText = "Сохранить",
                            CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                        if (editPriority.SelectedItem is not ComboBoxItem { Tag: int priorityValue }) return;
                        try {
                            await account.EditBlackOperationsDraftAsync(operation.Id, new(editTitle.Text.Trim(), editObjective.Text.Trim(), editScope.Text.Trim(), editBasis.Text.Trim(), priorityValue), editReason.Text.Trim(), operation.UpdatedAt);
                            status.Text = "Черновик сохранён. Прежние согласования аннулированы.";
                            await LoadOperations();
                        } catch (Exception ex) { status.Text = "Черновик не сохранён. Обновите список перед повторной попыткой: " + Explain(ex); }
                    }));
                    var approvalReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Обоснование запроса согласования", PlaceholderText = "Минимум 8 символов", MaxLength = 1000 };
                    row.Children.Add(approvalReason);
                    row.Children.Add(Button("Запросить одобрение участника", async () =>
                    {
                        if (approvalReason.Text.Trim().Length < 8) { status.Text = "Укажите обоснование, минимум 8 символов."; return; }
                        try { await account.RequestBlackOperationsApprovalAsync(operation.Id, approvalReason.Text.Trim()); status.Text = "Запрос отправлен участникам операции; руководитель не может одобрить его сам."; await LoadOperations(); }
                        catch (Exception ex) { status.Text = "Не удалось запросить одобрение: " + Explain(ex); }
                    }));
                }
                row.Children.Add(Button("Проверить экспорт цепочки хранения", async () =>
                {
                    try
                    {
                        var picker = new FileOpenPicker(); picker.FileTypeFilter.Add(".json");
                        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                        var file = await picker.PickSingleFileAsync(); if (file is null) return;
                        var bytes = await ReadLocalFileBoundedAsync(file.Path, AstatRadon.Core.Diagnostics.CustodyExportVerifier.MaximumExportBytes, CancellationToken.None);
                        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 16 });
                        var materialText = await Prompt("Ожидаемый UUID материала из независимой записи", "");
                        if (!Guid.TryParse(materialText, out var expectedMaterial) || expectedMaterial == Guid.Empty)
                        { status.Text = "Для проверки укажите корректный UUID материала."; return; }
                        var expected = await Prompt("Доверенный конечный SHA-256 (необязательно)", "");
                        var valid = AstatRadon.Core.Diagnostics.CustodyExportVerifier.VerifyForMaterial(document.RootElement, expectedMaterial,
                            string.IsNullOrWhiteSpace(expected) ? null : expected.Trim(), out var message);
                        status.Text = (valid ? "Цепочка согласована. " : "Проверка не пройдена. ") + message;
                    }
                    catch (Exception ex) { status.Text = "Не удалось проверить экспорт: " + Explain(ex); }
                }));
                row.Children.Add(Button("Материалы к пересмотру", async () =>
                {
                    try
                    {
                        var panel = new StackPanel { Spacing = 8 };
                        DateTimeOffset? afterTime = null;
                        Guid? afterId = null;
                        Button more = null!;
                        var message = new TextBlock { TextWrapping = TextWrapping.Wrap };
                        async Task LoadReviews()
                        {
                            more.IsEnabled = false;
                            try
                            {
                                var reviews = await account.GetBlackVaultDueReviewsAsync(operation.Id, afterTime, afterId);
                                var entries = reviews.GetProperty("items").EnumerateArray().ToArray();
                                if (afterId is null && reviews.TryGetProperty("unconfigured", out var missing))
                                    message.Text = $"Материалов без плана пересмотра: {missing.GetInt64():N0}.";

                                foreach (var entry in entries)
                                    panel.Children.Add(new TextBlock { Text = $"{entry.GetProperty("title").GetString()} · {entry.GetProperty("materialId").GetGuid():D}\n{entry.GetProperty("reviewDueAt").GetDateTimeOffset().ToLocalTime():g} · {entry.GetProperty("reason").GetString()}", TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true });
                                if (entries.Length > 0)
                                {
                                    afterTime = entries[^1].GetProperty("reviewDueAt").GetDateTimeOffset();
                                    afterId = entries[^1].GetProperty("materialId").GetGuid();
                                }
                                else if (afterId is null) message.Text += "\nМатериалов с наступившим сроком нет.";
                                more.Visibility = reviews.GetProperty("truncated").GetBoolean() ? Visibility.Visible : Visibility.Collapsed;
                            }
                            catch (Exception ex) { message.Text = "Не удалось загрузить страницу: " + Explain(ex); }
                            finally { more.IsEnabled = true; }
                        }
                        more = Button("Загрузить ещё", async () => await LoadReviews());
                        await LoadReviews();
                        var layout = new StackPanel { Spacing = 8 };
                        layout.Children.Add(message); layout.Children.Add(panel); layout.Children.Add(more);
                        var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Просроченный пересмотр", Content = new ScrollViewer { Content = layout, MaxHeight = 500 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
                        await dialog.ShowAsync();
                    }
                    catch (Exception ex) { status.Text = "Не удалось загрузить сроки: " + Explain(ex); }
                }));
                row.Children.Add(Button("Материалы без плана хранения", async () =>
                {
                    var layout = new StackPanel { Spacing = 8 };
                    var message = new TextBlock { TextWrapping = TextWrapping.Wrap };
                    var list = new StackPanel { Spacing = 5 };
                    Guid? cursor = null;
                    Button more = null!;
                    async Task LoadMissing()
                    {
                        more.IsEnabled = false;
                        try
                        {
                            var page = await account.GetBlackVaultUnconfiguredAsync(operation.Id, cursor);
                            var entries = page.GetProperty("items").EnumerateArray().ToArray();
                            message.Text = entries.Length == 0 && cursor is null ? "Все материалы имеют план." : "";
                            foreach (var item in entries)
                            {
                                var id = item.GetProperty("materialId").GetGuid();
                                list.Children.Add(new TextBlock { Text = $"{item.GetProperty("title").GetString()} · {id:D}", IsTextSelectionEnabled = true, TextWrapping = TextWrapping.Wrap });
                                cursor = id;
                            }
                            more.Visibility = page.GetProperty("truncated").GetBoolean() ? Visibility.Visible : Visibility.Collapsed;
                        }
                        catch (Exception ex) { message.Text = "Не удалось загрузить список: " + Explain(ex); }
                        finally { more.IsEnabled = true; }
                    }
                    more = Button("Загрузить ещё", async () => await LoadMissing());
                    await LoadMissing();
                    layout.Children.Add(message); layout.Children.Add(list); layout.Children.Add(more);
                    await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Материалы без плана хранения", Content = new ScrollViewer { Content = layout, MaxHeight = 500 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
                }));
                var materialRows = new StackPanel { Spacing = 5 };
                try
                {
                    var materials = await account.GetBlackOperationsMaterialsAsync(operation.Id);
                    if (materials.Count == 0) materialRows.Children.Add(new TextBlock { Text = "Записей пока нет. К материалу можно приложить зашифрованный сервером файл размером до 1,5 МиБ.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    foreach (var material in materials)
                    {
                        string ReadText(string key, string fallback = "") => material.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? fallback : fallback;
                        var materialTitle = ReadText("title", "Запись");
                        var sourceLabel = ReadText("sourceLabel");
                        var sourceReference = ReadText("sourceReference");
                        var summary = ReadText("summary");
                        var classification = ReadText("classification");
                        var reviewStatus = ReadText("reviewStatus", "pending");
                        var confidence = material.TryGetProperty("confidence", out var confidenceValue) && confidenceValue.TryGetInt32(out var confidenceNumber) ? confidenceNumber : 0;
                        var sha256 = ReadText("sha256");
                        var reviewReason = ReadText("reviewReason");
                        var fileEncryptionKeyId = ReadText("fileEncryptionKeyId");
                        var materialId = material.TryGetProperty("id", out var idValue) && idValue.TryGetGuid(out var parsedId) ? parsedId : Guid.Empty;
                        var hasFile = material.TryGetProperty("hasFile", out var fileValue) && fileValue.ValueKind == JsonValueKind.True;
                        materialRows.Children.Add(new TextBlock { Text = $"{materialTitle} · {classification} · уверенность {confidence}/5 · проверка: {reviewStatus}\nИсточник: {sourceLabel}{(string.IsNullOrWhiteSpace(sourceReference) ? "" : " · " + sourceReference)}\n{summary}{(string.IsNullOrWhiteSpace(sha256) ? "" : "\nSHA-256: " + sha256)}{(hasFile && !string.IsNullOrWhiteSpace(fileEncryptionKeyId) ? "\nКлюч шифрования вложения: " + fileEncryptionKeyId : "")}{(string.IsNullOrWhiteSpace(reviewReason) ? "" : "\nРешение: " + reviewReason)}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        if (materialId != Guid.Empty)
                        {
                            if (material.TryGetProperty("surfaceAssetId", out var linkedAsset) && linkedAsset.ValueKind == JsonValueKind.String)
                            materialRows.Children.Add(new TextBlock { Text = $"Связанный актив: {linkedAsset.GetString()}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        if (material.TryGetProperty("transferred", out var transferred) && transferred.ValueKind == JsonValueKind.True)
                            {
                                var origin = ReadText("sourceTransfer");
                                materialRows.Children.Add(new TextBlock { Text = string.IsNullOrEmpty(origin)
                                    ? "Получено из другой операции. Подробности источника ограничены доступом."
                                    : "Происхождение передачи · " + origin, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) });
                            }
                            if (reviewStatus == "accepted")
                            {
                                materialRows.Children.Add(Button("Передать в другую операцию", async () =>
                                {
                                    try {
                                        var destinations = (await account.GetBlackOperationsAsync()).Where(o => o.Id != operation.Id && o.Status != "closed").ToArray();
                                        var picker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Операция назначения", MinWidth = 280 };
                                        foreach (var target in destinations) picker.Items.Add(new ComboBoxItem { Content = target.Title, Tag = target.Id });
                                        var reason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина передачи", MaxLength = 500 };
                                        var panel = new StackPanel { Spacing = 8 };
                                        var includeAttachment = new CheckBox { Content = "Также передать зашифрованную копию вложения", IsChecked = false };
                                        panel.Children.Add(picker); panel.Children.Add(reason);
                                        if (material.TryGetProperty("hasFile", out var hasAttachment) && hasAttachment.ValueKind == JsonValueKind.True)
                                            panel.Children.Add(includeAttachment);
                                        panel.Children.Add(new TextBlock { Text = "По умолчанию передаются метаданные. При выборе вложения сервер проверит хеш и зашифрует копию для новой операции. Обсуждение остаётся в исходной операции.", TextWrapping = TextWrapping.Wrap });
                                        var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Передача материала", Content = panel,
                                            PrimaryButtonText = "Передать", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                                        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                                        if (picker.SelectedItem is not ComboBoxItem { Tag: Guid targetId } || reason.Text.Trim().Length < 8)
                                        { status.Text = "Выберите операцию и укажите причину от 8 символов."; return; }
                                        await account.TransferBlackOperationsMaterialAsync(operation.Id, materialId, targetId, reason.Text.Trim(), includeAttachment.IsChecked == true);
                                        status.Text = "Материал передан на повторную проверку в операции назначения.";
                                        await LoadOperations();
                                    } catch (Exception ex) { status.Text = "Передача не выполнена: " + Explain(ex); }
                                }));
                            }
                            materialRows.Children.Add(Button("Исходящие передачи", async () =>
                            {
                                try
                                {
                                    var panel = new StackPanel { Spacing = 8 };
                                    int offset = 0;
                                    var more = new Button { Content = "Загрузить ещё" };
                                    async Task LoadTransferPage()
                                    {
                                        var transfers = await account.GetBlackOperationsMaterialTransfersAsync(operation.Id, materialId, offset);
                                        if (offset == 0 && transfers.Count == 0)
                                            panel.Children.Add(new TextBlock { Text = "Нет передач в доступные вам операции.", TextWrapping = TextWrapping.Wrap });
                                        foreach (var transfer in transfers)
                                        {
                                            string Field(string key) => transfer.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "—" : "—";
                                            panel.Children.Add(new TextBlock { Text = $"Операция {Field("destinationOperation")} · материал {Field("destinationMaterial")}\nРешение: {Field("reviewStatus")} · передано: {Field("createdAt")}\nПричина передачи: {Field("reason")}\nПричина решения: {Field("reviewReason")} · время: {Field("reviewedAt")}", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) });
                                        }
                                        offset += transfers.Count;
                                        more.Visibility = transfers.Count == 200 ? Visibility.Visible : Visibility.Collapsed;
                                    }
                                    more.Click += async (_, _) =>
                                    {
                                        more.IsEnabled = false;
                                        try { await LoadTransferPage(); }
                                        catch (Exception ex) { status.Text = "Не удалось загрузить передачи: " + Explain(ex); }
                                        finally { more.IsEnabled = true; }
                                    };
                                    await LoadTransferPage();
                                    var content = new StackPanel { Spacing = 8 };
                                    content.Children.Add(panel);
                                    content.Children.Add(more);
                                    await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Исходящие передачи", Content = new ScrollViewer { Content = content, MaxHeight = 520 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
                                }
                                catch (Exception ex) { status.Text = "Не удалось загрузить передачи: " + Explain(ex); }
                            }));
                            materialRows.Children.Add(Button("Обсуждение материала", async () =>
                            {
                                try
                                {
                                    var comments = await account.GetBlackOperationsMaterialCommentsAsync(operation.Id, materialId);
                                    var discussion = new StackPanel { Spacing = 8 };
                                    if (comments.Count == 0) discussion.Children.Add(new TextBlock { Text = "Комментариев пока нет.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                                    foreach (var comment in comments)
                                    {
                                        var author = comment.TryGetProperty("author", out var authorValue) ? authorValue.GetString() ?? "Участник" : "Участник";
                                        var body = comment.TryGetProperty("body", out var bodyValue) ? bodyValue.GetString() ?? "" : "";
                                        var created = comment.TryGetProperty("createdAt", out var createdValue) && createdValue.TryGetDateTimeOffset(out var timestamp) ? timestamp.ToLocalTime().ToString("g") : "";
                                        discussion.Children.Add(new TextBlock { Text = $"{author} · {created}\n{body}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                                    }
                                    var commentInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Новый комментарий", PlaceholderText = "До 3000 символов; автор и время сохраняются", MaxLength = 3000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 90 };
                                    discussion.Children.Add(commentInput);
                                    var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Обсуждение материала · история неизменяема", Content = new ScrollViewer { Content = discussion, MaxHeight = 520 }, PrimaryButtonText = "Добавить комментарий", CloseButtonText = "Закрыть", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot };
                                    if (await dialog.ShowAsync() == ContentDialogResult.Primary)
                                    {
                                        var body = commentInput.Text.Trim();
                                        if (body.Length is < 1 or > 3000) { status.Text = "Комментарий должен содержать от 1 до 3000 символов."; return; }
                                        await account.AddBlackOperationsMaterialCommentAsync(operation.Id, materialId, body);
                                        status.Text = "Комментарий добавлен в историю материала.";
                                        await LoadOperations();
                                    }
                                }
                                catch (Exception ex) { status.Text = "Не удалось открыть обсуждение: " + Explain(ex); }
                            }));
                            if (hasFile)
                            {
                                materialRows.Children.Add(Button("Скачать зашифрованное вложение", async () =>
                                {
                                    try
                                    {
                                        var downloaded = await account.DownloadBlackOperationsMaterialFileAsync(operation.Id, materialId);
                                        var suggestedName = downloaded.TryGetProperty("fileName", out var fileNameValue) ? fileNameValue.GetString() ?? "evidence.bin" : "evidence.bin";
                                        var encodedContent = downloaded.TryGetProperty("contentBase64", out var contentValue) ? contentValue.GetString() : null;
                                        var expectedDigest = downloaded.TryGetProperty("sha256", out var digestValue) ? digestValue.GetString() : null;
                                        if (string.IsNullOrWhiteSpace(encodedContent) || string.IsNullOrWhiteSpace(expectedDigest)) { status.Text = "Сервер вернул неполные данные вложения."; return; }
                                        var bytes = Convert.FromBase64String(encodedContent);
                                        var actualDigest = Convert.ToHexString(SHA256.HashData(bytes));
                                        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(actualDigest), Encoding.ASCII.GetBytes(expectedDigest))) { CryptographicOperations.ZeroMemory(bytes); status.Text = "SHA-256 вложения не совпал; файл не сохранён."; return; }
                                        var picker = new FileSavePicker { SuggestedFileName = Path.GetFileName(suggestedName) };
                                        picker.FileTypeChoices.Add("Файл доказательства", new List<string> { Path.GetExtension(suggestedName) is { Length: > 1 } extension ? extension : ".bin" });
                                        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                        var destination = await picker.PickSaveFileAsync();
                                        if (destination is null) { CryptographicOperations.ZeroMemory(bytes); return; }
                                        try { await FileIO.WriteBytesAsync(destination, bytes); }
                                        finally { CryptographicOperations.ZeroMemory(bytes); }
                                        status.Text = $"Вложение сохранено. SHA-256: {actualDigest}";
                                    }
                                    catch (Exception ex) { status.Text = "Не удалось скачать вложение: " + Explain(ex); }
                                }));
                                if (operation.MemberRole == "lead")
                                {
                                    materialRows.Children.Add(Button("Проверить резервную копию", async () =>
                                    {
                                        byte[]? content = null;
                                        try
                                        {
                                            var picker = new FileOpenPicker(); picker.FileTypeFilter.Add(".arvb");
                                            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                            var file = await picker.PickSingleFileAsync(); if (file is null) return;
                                            var info = new FileInfo(file.Path); if (info.Length > AstatRadon.Infrastructure.Persistence.BlackVaultBackup.MaximumArchiveBytes) { status.Text = "Копия превышает допустимый размер."; return; }
                                            var password = new PasswordBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Пароль копии" };
                                            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Проверка резервной копии", Content = password, PrimaryButtonText = "Проверить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                                            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                                            try
                                            {
                                                using var backupStream = await file.OpenStreamForReadAsync();
                                                var opened = await AstatRadon.Infrastructure.Persistence.BlackVaultBackup.OpenAsync(backupStream, password.Password);
                                                content = opened.Content;
                                                if (opened.Operation != operation.Id || opened.Material != materialId)
                                                { status.Text = "Копия относится к другой операции или материалу."; return; }
                                                var restore = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Копия проверена", Content = $"SHA-256: {opened.Sha256}\nМожно сохранить файл локально или восстановить отсутствующее вложение на сервере. Существующее вложение не перезаписывается.", PrimaryButtonText = "Сохранить локально", SecondaryButtonText = "Восстановить на сервере", CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
                                                var restoreChoice = await restore.ShowAsync();
                                                if (restoreChoice == ContentDialogResult.Secondary)
                                                {
                                                    var approval = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Восстановить вложение?",
                                                        Content = "Проверенная копия будет отправлена в текущую операцию. Сервер отклонит запрос, если вложение уже существует.",
                                                        PrimaryButtonText = "Восстановить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                                                    if (await approval.ShowAsync() != ContentDialogResult.Primary) return;
                                                    await account.UploadBlackOperationsMaterialFileAsync(operation.Id, materialId,
                                                        opened.FileName, Convert.ToBase64String(content), opened.Sha256);
                                                    status.Text = "Вложение восстановлено на сервере. SHA-256: " + opened.Sha256;
                                                    return;
                                                }
                                                if (restoreChoice == ContentDialogResult.Primary)
                                                {
                                                    var destination = new FileSavePicker { SuggestedFileName = "restored-evidence" };
                                                    destination.FileTypeChoices.Add("Файл", [".bin"]);
                                                    InitializeWithWindow.Initialize(destination, WindowNative.GetWindowHandle(this));
                                                    var output = await destination.PickSaveFileAsync();
                                                    if (output is null) return;
                                                    await FileIO.WriteBytesAsync(output, content);
                                                    using var restoredStream = await output.OpenStreamForReadAsync();
                                                    var restoredHash = Convert.ToHexString(await SHA256.HashDataAsync(restoredStream));
                                                    if (!string.Equals(restoredHash, opened.Sha256, StringComparison.OrdinalIgnoreCase))
                                                    { status.Text = "Восстановленный файл записан, но SHA-256 не совпал. Не используйте его как проверенную копию."; return; }
                                                    status.Text = "Файл восстановлен и проверен повторным чтением. SHA-256: " + restoredHash;
                                                    return;
                                                }
                                                status.Text = $"Копия проверена. SHA-256: {opened.Sha256}";
                                            }
                                            finally { password.Password = ""; }
                                        }
                                        catch (Exception ex) { status.Text = "Проверка копии не пройдена: " + Explain(ex); }
                                        finally { if (content is not null) CryptographicOperations.ZeroMemory(content); }
                                    }));
                                    materialRows.Children.Add(Button("Создать защищённую резервную копию", async () =>
                                    {
                                        var password = new PasswordBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Пароль копии, минимум 12 символов" };
                                        var confirm = new PasswordBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Повторите пароль" };
                                        var panel = new StackPanel { Spacing = 8 };
                                        panel.Children.Add(new TextBlock { Text = "Сохраните пароль отдельно. Без него восстановление невозможно.", TextWrapping = TextWrapping.Wrap });
                                        panel.Children.Add(password); panel.Children.Add(confirm);
                                        var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Резервная копия вложения", Content = panel, PrimaryButtonText = "Продолжить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                                        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                                        if (password.Password.Length < 12 || password.Password != confirm.Password) { status.Text = "Пароли должны совпадать и содержать минимум 12 символов."; return; }
                                        byte[]? content = null;
                                        try
                                        {
                                            var downloaded = await account.DownloadBlackOperationsMaterialFileAsync(operation.Id, materialId);
                                            content = Convert.FromBase64String(downloaded.GetProperty("contentBase64").GetString() ?? "");
                                            var backup = AstatRadon.Infrastructure.Persistence.BlackVaultBackup.Create(operation.Id, materialId, downloaded.GetProperty("fileName").GetString() ?? "evidence.bin", content, downloaded.GetProperty("sha256").GetString() ?? "", password.Password);
                                            var picker = new FileSavePicker { SuggestedFileName = $"black-vault-{materialId:N}" };
                                            picker.FileTypeChoices.Add("Защищённая копия", [".arvb"]);
                                            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                            var file = await picker.PickSaveFileAsync(); if (file is null) return;
                                            await FileIO.WriteBytesAsync(file, backup);
                                            using var savedStream = await file.OpenStreamForReadAsync();
                                            var verifiedBackup = await AstatRadon.Infrastructure.Persistence.BlackVaultBackup.OpenAsync(savedStream, password.Password);
                                            try
                                            {
                                                if (verifiedBackup.Operation != operation.Id || verifiedBackup.Material != materialId ||
                                                    !string.Equals(verifiedBackup.Sha256, downloaded.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase))
                                                { status.Text = "Копия сохранена, но её идентификатор или SHA-256 не совпал. Не используйте её как проверенную."; return; }
                                                status.Text = "Защищённая копия сохранена и проверена повторным чтением. SHA-256: " + verifiedBackup.Sha256;
                                            }
                                            finally { CryptographicOperations.ZeroMemory(verifiedBackup.Content); }
                                        }
                                        catch (Exception ex) { status.Text = "Не удалось создать копию: " + Explain(ex); }
                                        finally { if (content is not null) CryptographicOperations.ZeroMemory(content); password.Password = ""; confirm.Password = ""; }
                                    }));
                                }
                                if (operation.MemberRole == "lead")
                                {
                                    var rekeyReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина переупаковки ключа", PlaceholderText = "8–800 символов; будет записана в аудит", MaxLength = 800 };
                                    materialRows.Children.Add(rekeyReason);
                                    materialRows.Children.Add(Button("Переупаковать под активный ключ", async () =>
                                    {
                                        var reason = rekeyReason.Text.Trim();
                                        if (reason.Length is < 8 or > 800) { status.Text = "Укажите причину от 8 до 800 символов."; return; }
                                        try
                                        {
                                            var rekeyed = await account.RekeyBlackOperationsMaterialFileAsync(operation.Id, materialId, reason);
                                            var previousKey = rekeyed.GetProperty("previousKeyId").GetString() ?? "—";
                                            var nextKey = rekeyed.GetProperty("encryptionKeyId").GetString() ?? "—";
                                            var verifiedHash = rekeyed.GetProperty("sha256").GetString() ?? "—";
                                            status.Text = $"Вложение проверено и переупаковано: {previousKey} → {nextKey}. SHA-256: {verifiedHash}";
                                            await LoadOperations();
                                        }
                                        catch (Exception ex) { status.Text = "Не удалось переупаковать вложение: " + Explain(ex); }
                                    }));
                                }
                            }
                            else
                            {
                                materialRows.Children.Add(Button("Прикрепить файл (до 1,5 МиБ)", async () =>
                                {
                                    try
                                    {
                                        var picker = new FileOpenPicker(); picker.FileTypeFilter.Add("*"); InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                        var selected = await picker.PickSingleFileAsync(); if (selected is null) return;
                                        var info = new FileInfo(selected.Path); if (info.Length is < 1 or > 1_572_864) { status.Text = "Файл должен быть от 1 байта до 1,5 МиБ."; return; }
                                        var bytes = await File.ReadAllBytesAsync(selected.Path);
                                        var digest = Convert.ToHexString(SHA256.HashData(bytes));
                                        try { await account.UploadBlackOperationsMaterialFileAsync(operation.Id, materialId, Path.GetFileName(selected.Name), Convert.ToBase64String(bytes), digest); }
                                        finally { CryptographicOperations.ZeroMemory(bytes); }
                                        status.Text = $"Вложение зашифровано и сохранено сервером. SHA-256: {digest}";
                                        await LoadOperations();
                                    }
                                    catch (Exception ex) { status.Text = "Не удалось прикрепить файл: " + Explain(ex); }
                                }));
                            }
                            materialRows.Children.Add(Button("Срок хранения", async () =>
                            {
                                try
                                {
                                    var policy = await account.GetBlackVaultRetentionAsync(operation.Id, materialId);
                                    var configured = policy.GetProperty("configured").GetBoolean();
                                    var due = configured ? policy.GetProperty("reviewDueAt").GetDateTimeOffset().ToLocalTime().ToString("yyyy-MM-dd") : DateTimeOffset.Now.AddDays(90).ToString("yyyy-MM-dd");
                                    var hold = new CheckBox { Content = "Удержание для юридической проверки", IsChecked = configured && policy.GetProperty("legalHold").GetBoolean() };
                                    var date = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Дата пересмотра (ГГГГ-ММ-ДД, местное время)", Text = due };
                                    var reason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина изменения", MaxLength = 800, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true };
                                    var panel = new StackPanel { Spacing = 8 };
                                    panel.Children.Add(new TextBlock { Text = configured ? $"Текущая причина: {policy.GetProperty("reason").GetString()}" : "Срок ещё не задан. Дата предлагается для редактирования.", TextWrapping = TextWrapping.Wrap });
                                    panel.Children.Add(date); panel.Children.Add(hold);
                                    if (operation.MemberRole == "lead") panel.Children.Add(reason);
                                    var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "План пересмотра материала", Content = panel, CloseButtonText = "Закрыть", PrimaryButtonText = operation.MemberRole == "lead" ? "Сохранить" : "", XamlRoot = Content.XamlRoot };
                                    if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                                    if (!DateTime.TryParseExact(date.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var parsed) || reason.Text.Trim().Length < 8)
                                    { status.Text = "Проверьте дату и укажите причину от 8 символов."; return; }
                                    bool confirmRelease = false;
                                    if (configured && policy.GetProperty("legalHold").GetBoolean() && hold.IsChecked != true)
                                    {
                                        var confirmation = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Снять юридическое удержание?", Content = "Снятие будет записано в журнал с указанной причиной.", PrimaryButtonText = "Снять удержание", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                                        if (await confirmation.ShowAsync() != ContentDialogResult.Primary) return;
                                        confirmRelease = true;
                                    }
                                    await account.SetBlackVaultRetentionAsync(operation.Id, materialId, new DateTimeOffset(DateTime.SpecifyKind(parsed, DateTimeKind.Local)).ToUniversalTime(), hold.IsChecked == true, reason.Text.Trim(), confirmRelease, confirmRelease ? policy.GetProperty("updatedAt").GetDateTimeOffset() : null);
                                    status.Text = "План пересмотра сохранён и записан в журнал.";
                                }
                                catch (Exception ex) { status.Text = "Не удалось открыть или сохранить план: " + Explain(ex); }
                            }));                            materialRows.Children.Add(Button("Проверить цепочку хранения", async () =>
                            {
                                try
                                {
                                    var custody = await account.GetBlackOperationsMaterialCustodyAsync(operation.Id, materialId);
                                    var verified = custody.TryGetProperty("verified", out var verifiedValue) && verifiedValue.ValueKind == JsonValueKind.True;
                                    var eventCount = custody.TryGetProperty("events", out var eventsValue) && eventsValue.ValueKind == JsonValueKind.Array ? eventsValue.GetArrayLength() : 0;
                                    status.Text = verified
                                        ? $"Цепочка хранения «{materialTitle}» проверена: {eventCount} событий SHA-256."
                                        : $"Проверка цепочки хранения «{materialTitle}» не пройдена. Не используйте эту запись как подтверждённое доказательство.";
                                }
                                catch (Exception ex) { status.Text = "Не удалось проверить цепочку хранения: " + Explain(ex); }
                            }));
                            materialRows.Children.Add(Button("Экспортировать цепочку хранения JSON", async () =>
                            {
                                try
                                {
                                    var custody = await account.GetBlackOperationsMaterialCustodyAsync(operation.Id, materialId);
                                    var verified = custody.TryGetProperty("verified", out var verifiedValue) && verifiedValue.ValueKind == JsonValueKind.True;
                                    var events = custody.TryGetProperty("events", out var eventsValue) && eventsValue.ValueKind == JsonValueKind.Array
                                        ? eventsValue.Clone()
                                        : JsonSerializer.SerializeToElement(Array.Empty<object>());
                                    var report = JsonSerializer.Serialize(new
                                    {
                                        format = "astatradon-black-vault-custody-v1",
                                        exportedAtUtc = DateTimeOffset.UtcNow,
                                        operationId = operation.Id,
                                        materialId,
                                        serverReportedVerified = verified,
                                        events,
                                        limitation = "This export is not digitally signed by the server and is not an independent forensic attestation. Validate its source and context separately."
                                    }, new JsonSerializerOptions { WriteIndented = true });
                                    var picker = new FileSavePicker { SuggestedFileName = $"black-vault-custody-{materialId:N}" };
                                    picker.FileTypeChoices.Add("JSON файл", new List<string> { ".json" });
                                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                    var destination = await picker.PickSaveFileAsync();
                                    if (destination is null) return;
                                    await FileIO.WriteTextAsync(destination, report);
                                    status.Text = verified
                                        ? "Экспорт сохранён локально. Он не подписан сервером и не является независимым форензик-заключением."
                                        : "Экспорт сохранён локально с отметкой, что проверка цепочки не пройдена.";
                                }
                                catch (Exception ex) { status.Text = "Не удалось экспортировать цепочку хранения: " + Explain(ex); }
                            }));
                        }
                        if (reviewStatus == "pending" && materialId != Guid.Empty && material.TryGetProperty("canReview", out var canReviewValue) && canReviewValue.ValueKind == JsonValueKind.True)
                        {
                            var reviewReasonInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина проверки", PlaceholderText = "Минимум 8 символов", MaxLength = 1000 };
                            materialRows.Children.Add(reviewReasonInput);
                            foreach (var choice in new[] { ("accepted", "Принять запись"), ("rejected", "Отклонить запись") })
                            {
                                var decision = choice.Item1;
                                materialRows.Children.Add(Button(choice.Item2, async () =>
                                {
                                    if (reviewReasonInput.Text.Trim().Length < 8) { status.Text = "Укажите причину проверки, минимум 8 символов."; return; }
                                    try { await account.ReviewBlackOperationsMaterialAsync(operation.Id, materialId, decision, reviewReasonInput.Text.Trim()); status.Text = decision == "accepted" ? "Запись принята с обоснованием." : "Запись отклонена с обоснованием."; await LoadOperations(); }
                                    catch (Exception ex) { status.Text = "Не удалось сохранить проверку: " + Explain(ex); }
                                }));
                            }
                        }
                    }
                    var reviewBriefButton = Button("Tactical AI · подготовить проверяемый разбор…", async () =>
                    {
                        try
                        {
                            var acceptedMaterials = materials.Where(material => string.Equals(ReadMaterialText(material, "reviewStatus"), "accepted", StringComparison.OrdinalIgnoreCase)).Select(material => new TacticalReviewMaterial(
                                material.TryGetProperty("id", out var idValue) && idValue.TryGetGuid(out var id) ? id : Guid.Empty,
                                ReadMaterialText(material, "title"),
                                ReadMaterialText(material, "sourceLabel"),
                                ReadMaterialText(material, "sourceReference"),
                                ReadMaterialText(material, "summary"),
                                ReadMaterialText(material, "classification"),
                                material.TryGetProperty("confidence", out var confidenceValue) && confidenceValue.TryGetInt32(out var confidence) ? confidence : 0,
                                ReadMaterialText(material, "reviewStatus"),
                                ReadMaterialText(material, "sha256"))).Where(material => material.Id != Guid.Empty).ToArray();
                            if (acceptedMaterials.Length == 0) { status.Text = "Нет принятых материалов для разбора."; return; }
                            var selectionCount = new TextBlock { Text = $"Выбрано: 0 / {TacticalReviewPromptBuilder.MaximumMaterials}", Foreground = Brush(UiTokens.TextSecondary) };
                            var selectionList = new StackPanel { Spacing = 6 };
                            var selections = new List<(CheckBox Check, TacticalReviewMaterial Material)>();
                            foreach (var material in acceptedMaterials)
                            {
                                var check = new CheckBox { Content = $"{material.Title} · {material.SourceLabel} · {material.Id:D}", Foreground = Brush(UiTokens.TextBody), Tag = material.Id };
                                check.Checked += (_, _) => { if (selections.Count(item => item.Check.IsChecked == true) > TacticalReviewPromptBuilder.MaximumMaterials) check.IsChecked = false; selectionCount.Text = $"Выбрано: {selections.Count(item => item.Check.IsChecked == true)} / {TacticalReviewPromptBuilder.MaximumMaterials}"; };
                                check.Unchecked += (_, _) => selectionCount.Text = $"Выбрано: {selections.Count(item => item.Check.IsChecked == true)} / {TacticalReviewPromptBuilder.MaximumMaterials}";
                                selections.Add((check, material));
                                selectionList.Children.Add(check);
                            }
                            var selectionContent = new StackPanel { Spacing = 10 };
                            selectionContent.Children.Add(new TextBlock { Text = "Выберите до 25 независимо принятых записей. Вложения не включаются; выберите только сведения, которые допустимо передать на внешний анализ.", Foreground = Brush(UiTokens.WarningBright), TextWrapping = TextWrapping.Wrap });
                            selectionContent.Children.Add(selectionCount);
                            selectionContent.Children.Add(new ScrollViewer { Content = selectionList, MaxHeight = 360, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
                            var selectionDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Tactical AI · выбрать материалы", Content = selectionContent, PrimaryButtonText = "Подготовить предпросмотр", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                            if (await selectionDialog.ShowAsync() != ContentDialogResult.Primary) return;
                            var chosenMaterials = selections.Where(item => item.Check.IsChecked == true).Select(item => item.Material).ToArray();
                            if (chosenMaterials.Length == 0) { status.Text = "Выберите хотя бы одну принятую запись."; return; }
                            var brief = TacticalReviewPromptBuilder.Build(chosenMaterials);
                            var preview = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Подготовленный запрос для просмотра", Text = brief, IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 340, MaxLength = TacticalReviewPromptBuilder.MaximumPromptCharacters };
                            var content = new StackPanel { Spacing = 10 };
                            content.Children.Add(new TextBlock { Text = $"Включены выбранные вами записи: {chosenMaterials.Length}. Вложения и отклонённые/ожидающие материалы не включаются. До выбора действия данные никуда не отправляются. Локальная модель запускается только после подтверждения. При ручном копировании во внешний AI-сервис выбранные сведения покинут устройство.", Foreground = Brush(UiTokens.WarningBright), TextWrapping = TextWrapping.Wrap });
                            content.Children.Add(preview);
                            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Tactical AI · подготовленный запрос", Content = content, PrimaryButtonText = "Скопировать", SecondaryButtonText = "Локальная модель", CloseButtonText = "Закрыть", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                            var choice = await dialog.ShowAsync();
                            if (choice == ContentDialogResult.Primary)
                            {
                                var data = new DataPackage();
                                data.SetText(brief);
                                Clipboard.SetContent(data);
                                status.Text = "Запрос скопирован.";
                            }
                            else if (choice == ContentDialogResult.Secondary)
                            {
                                var model = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Имя установленной модели Ollama", PlaceholderText = "Например, llama3.2" };
                                var localContent = new StackPanel { Spacing = 12 };
                                localContent.Children.Add(new TextBlock { Text = "Выбранный запрос будет передан локальному Ollama на 127.0.0.1:11434. Модель не получает доступ к инструментам. Проверьте материалы перед запуском.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.WarningBright) });
                                localContent.Children.Add(model);
                                var localDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Запустить локальный анализ", Content = localContent, PrimaryButtonText = "Запустить", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                                if (await localDialog.ShowAsync() != ContentDialogResult.Primary) return;
                                if (!LocalTacticalModelClient.IsValidModel(model.Text.Trim())) { status.Text = "Некорректное имя модели."; return; }
                                status.Text = "Выполняется локальный анализ…";
                                var result = await LocalTacticalModelClient.AnalyzeAsync(model.Text.Trim(), brief);
                                var check = TacticalReviewResponseValidator.Validate(result, chosenMaterials.Select(m => m.Id));
                                var output = new StackPanel { Spacing = 10 };
                                output.Children.Add(new TextBlock { Text = $"Структура: {(check.IsStructurallyComplete ? "проверена" : "требует проверки")}. Неизвестных ссылок: {check.UnknownRecordIds.Length}. Выводы требуют проверки человеком.", TextWrapping = TextWrapping.Wrap });
                                output.Children.Add(new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Text = result, IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 300 });
                                var hypotheses = TacticalReviewResponseValidator.ExtractHypotheses(result, chosenMaterials.Select(m => m.Id));
                                var resultDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Результат локального анализа", Content = new ScrollViewer { Content = output, MaxHeight = 460 }, SecondaryButtonText = hypotheses.Count > 0 ? "Выбрать гипотезу" : "", CloseButtonText = "Закрыть", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                                if (await resultDialog.ShowAsync() == ContentDialogResult.Secondary)
                                {
                                    var picker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Строка для проверки", MinWidth = 250 };
                                    foreach (var hypothesis in hypotheses) picker.Items.Add(hypothesis.Text);
                                    var edit = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Проверенная и отредактированная гипотеза", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 120, MaxLength = 4000 };
                                    var references = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.WarningBright) };
                                    picker.SelectionChanged += (_, _) =>
                                    {
                                        if (picker.SelectedIndex < 0) return;
                                        var hypothesis = hypotheses[picker.SelectedIndex];
                                        edit.Text = hypothesis.Text.Length > 4000 ? hypothesis.Text[..4000] : hypothesis.Text;
                                        references.Text = $"Выбранные ID: {string.Join(", ", hypothesis.SelectedReferences)}\nНеизвестные ID: {string.Join(", ", hypothesis.UnknownReferences)}";
                                    };
                                    var review = new StackPanel { Spacing = 10 };
                                    review.Children.Add(new TextBlock { Text = "Сверьте гипотезу и ссылки с исходными материалами. После отправки запись ожидает независимой проверки руководителем.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.WarningBright) });
                                    review.Children.Add(picker);
                                    review.Children.Add(references);
                                    review.Children.Add(edit);
                                    var submit = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Добавить гипотезу в операцию", Content = review, PrimaryButtonText = "Отправить на проверку", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                                    if (await submit.ShowAsync() == ContentDialogResult.Primary)
                                    {
                                        var summary = edit.Text.Trim();
                                        if (summary.Length < 10) { status.Text = "Введите гипотезу длиной не менее 10 символов."; return; }
                                        await account.SubmitBlackOperationsMaterialAsync(operation.Id, new BlackOperationsMaterialCreateRequest("Tactical AI · гипотеза", "Локальный анализ с ручной проверкой", "ASTAT Tactical AI", summary, 1, "hypothesis", null));
                                        status.Text = "Гипотеза отправлена на независимую проверку.";
                                        await LoadOperations();
                                        return;
                                    }
                                }
                                status.Text = "Локальный анализ завершён. Проверьте выводы и ссылки.";
                            }
                        }
                        catch (ArgumentException ex) { status.Text = ex.Message; }
                        catch (Exception ex) { status.Text = "Не удалось подготовить разбор: " + Explain(ex); }
                    });
                    materialRows.Children.Add(reviewBriefButton);

                    materialRows.Children.Add(Button("Tactical AI · проверить структуру ответа…", async () =>
                    {
                        try
                        {
                            var acceptedMaterials = materials.Where(material => string.Equals(ReadMaterialText(material, "reviewStatus"), "accepted", StringComparison.OrdinalIgnoreCase)).Select(material => new TacticalReviewMaterial(
                                material.TryGetProperty("id", out var idValue) && idValue.TryGetGuid(out var id) ? id : Guid.Empty,
                                ReadMaterialText(material, "title"), ReadMaterialText(material, "sourceLabel"), ReadMaterialText(material, "sourceReference"), ReadMaterialText(material, "summary"), ReadMaterialText(material, "classification"),
                                material.TryGetProperty("confidence", out var confidenceValue) && confidenceValue.TryGetInt32(out var confidence) ? confidence : 0,
                                ReadMaterialText(material, "reviewStatus"), ReadMaterialText(material, "sha256"))).Where(material => material.Id != Guid.Empty).ToArray();
                            if (acceptedMaterials.Length == 0) { status.Text = "Нет принятых материалов для проверки ссылок."; return; }
                            var selectionCount = new TextBlock { Text = $"Выбрано: 0 / {TacticalReviewPromptBuilder.MaximumMaterials}", Foreground = Brush(UiTokens.TextSecondary) };
                            var selected = new List<(CheckBox Check, TacticalReviewMaterial Material)>();
                            var list = new StackPanel { Spacing = 4 };
                            foreach (var material in acceptedMaterials)
                            {
                                var check = new CheckBox { Content = $"{material.Title} · {material.Id:D}", Foreground = Brush(UiTokens.TextBody) };
                                check.Checked += (_, _) => { if (selected.Count(item => item.Check.IsChecked == true) > TacticalReviewPromptBuilder.MaximumMaterials) check.IsChecked = false; selectionCount.Text = $"Выбрано: {selected.Count(item => item.Check.IsChecked == true)} / {TacticalReviewPromptBuilder.MaximumMaterials}"; };
                                check.Unchecked += (_, _) => selectionCount.Text = $"Выбрано: {selected.Count(item => item.Check.IsChecked == true)} / {TacticalReviewPromptBuilder.MaximumMaterials}";
                                selected.Add((check, material));
                                list.Children.Add(check);
                            }
                            var answer = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Вставьте ответ внешнего аналитического сервиса", PlaceholderText = "Ответ не отправляется и не сохраняется сервером", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 220, MaxLength = TacticalReviewResponseValidator.MaximumResponseCharacters };
                            var content = new StackPanel { Spacing = 8 };
                            content.Children.Add(new TextBlock { Text = "Выберите те же записи, которые были включены в запрос, и вставьте ответ. Проверяются наличие текста в пяти обязательных разделах, ссылки на каждый ID в разделе Record review и неизвестные GUID. Истинность, источники и выводы приложение не подтверждает.", Foreground = Brush(UiTokens.WarningBright), TextWrapping = TextWrapping.Wrap });
                            content.Children.Add(selectionCount);
                            content.Children.Add(new ScrollViewer { Content = list, MaxHeight = 240, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
                            content.Children.Add(answer);
                            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Tactical AI · локальная проверка структуры", Content = content, PrimaryButtonText = "Проверить", CloseButtonText = "Закрыть", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                            var selectedIds = selected.Where(item => item.Check.IsChecked == true).Select(item => item.Material.Id).ToArray();
                            if (selectedIds.Length == 0) { status.Text = "Выберите записи, включённые в исходный запрос."; return; }
                            var result = TacticalReviewResponseValidator.Validate(answer.Text, selectedIds);
                            var hypotheses = TacticalReviewResponseValidator.ExtractHypotheses(answer.Text, selectedIds);
                            var details = new List<string>();
                            details.Add(result.IsStructurallyComplete ? "Структура и ссылки на выбранные ID прошли формальную проверку." : "Ответ требует ручной проверки структуры и ссылок.");
                            if (result.MissingSections.Length > 0) details.Add("Нет разделов с содержимым: " + string.Join(", ", result.MissingSections));
                            if (result.UncitedRecordIds.Length > 0) details.Add("Нет ссылок в Record review: " + string.Join(", ", result.UncitedRecordIds.Select(id => id.ToString("D"))));
                            if (result.UnknownRecordIds.Length > 0) details.Add("Неизвестные ID: " + string.Join(", ", result.UnknownRecordIds.Select(id => id.ToString("D"))));
                            foreach (var hypothesis in hypotheses)
                                details.Add($"Гипотеза для ручной проверки · {hypothesis.Text}\nВыбранные ссылки: {string.Join(", ", hypothesis.SelectedReferences)}\nНеизвестные ссылки: {string.Join(", ", hypothesis.UnknownReferences)}");
                            details.Add("Эта проверка не подтверждает истинность ответа. Проверьте каждое утверждение по исходным материалам.");
                            var resultDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Проверка структуры", Content = new TextBlock { Text = string.Join("\n\n", details), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextBody) }, CloseButtonText = "Закрыть", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                            await resultDialog.ShowAsync();
                        }
                        catch (ArgumentException ex) { status.Text = ex.Message; }
                        catch (Exception ex) { status.Text = "Не удалось проверить структуру: " + Explain(ex); }
                    }));

                    static string ReadMaterialText(JsonElement material, string key) => material.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? string.Empty : string.Empty;
                }
                catch (Exception ex) { materialRows.Children.Add(new TextBlock { Text = "Записи недоступны: " + Explain(ex), Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap }); }
                row.Children.Add(new TextBlock { Text = "Материалы и источники операции", Foreground = Brush(UiTokens.Accent), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
                row.Children.Add(materialRows);
                if (operation.Status != "closed")
                {
                    var materialTitleInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Название записи", MaxLength = 160 };
                    var materialSourceInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Источник или тип", PlaceholderText = "Например: публичная документация", MaxLength = 200 };
                    var materialReferenceInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ссылка или обозначение источника (не открывается приложением)", MaxLength = 500 };
                    var materialSummaryInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Краткое содержание", MaxLength = 4000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 70 };
                    var materialConfidenceInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Уверенность", MinWidth = 160 };
                    foreach (var score in Enumerable.Range(1, 5)) materialConfidenceInput.Items.Add(new ComboBoxItem { Content = $"{score} из 5", Tag = score });
                    materialConfidenceInput.SelectedIndex = 2;
                    var materialClassInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Классификация", MinWidth = 160 };
                    foreach (var item in new[] { ("fact", "Факт"), ("hypothesis", "Гипотеза"), ("lead", "Зацепка") }) materialClassInput.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
                    materialClassInput.SelectedIndex = 0;
                    var materialHashInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "SHA-256 (если применимо)", MaxLength = 64 };
                    foreach (var field in new Control[] { materialTitleInput, materialSourceInput, materialReferenceInput, materialSummaryInput, materialConfidenceInput, materialClassInput, materialHashInput }) row.Children.Add(field);
                    row.Children.Add(new TextBlock { Text = "К добавленной записи можно приложить один файл до 1,5 МиБ; сервер зашифрует содержимое и имя. Ссылки не извлекаются автоматически. Не загружайте пароли или неразрешённые личные данные.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    row.Children.Add(Button("Добавить запись материала", async () =>
                    {
                        if (materialTitleInput.Text.Trim().Length < 3 || materialSourceInput.Text.Trim().Length < 3 || materialSummaryInput.Text.Trim().Length < 10 || materialConfidenceInput.SelectedItem is not ComboBoxItem confidenceItem || confidenceItem.Tag is not int score || materialClassInput.SelectedItem is not ComboBoxItem classItem || classItem.Tag is not string classKey)
                        { status.Text = "Заполните название, источник и содержание; проверьте уверенность и классификацию."; return; }
                        var hash = materialHashInput.Text.Trim();
                        if (hash.Length > 0 && (hash.Length != 64 || !hash.All(Uri.IsHexDigit))) { status.Text = "SHA-256 должен содержать 64 шестнадцатеричных символа."; return; }
                        try
                        {
                            await account.SubmitBlackOperationsMaterialAsync(operation.Id, new BlackOperationsMaterialCreateRequest(materialTitleInput.Text.Trim(), materialSourceInput.Text.Trim(), materialReferenceInput.Text.Trim(), materialSummaryInput.Text.Trim(), score, classKey, string.IsNullOrWhiteSpace(hash) ? null : hash.ToLowerInvariant()));
                            status.Text = "Запись добавлена и ожидает проверки руководителем операции."; await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось добавить запись: " + Explain(ex); }
                    }));
                }
                row.Children.Add(new TextBlock { Text = "Target Matrix · сущности и связи", Foreground = Brush(UiTokens.Accent), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
                try
                {
                    var matrix = await account.GetBlackOperationsMatrixAsync(operation.Id);
                    var entities = matrix.TryGetProperty("entities", out var entityArray) && entityArray.ValueKind == JsonValueKind.Array ? entityArray.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
                    var links = matrix.TryGetProperty("links", out var linkArray) && linkArray.ValueKind == JsonValueKind.Array ? linkArray.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
                    string EntityText(JsonElement entity, string key, string fallback = "") => entity.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? fallback : fallback;
                    Guid EntityId(JsonElement entity) => entity.TryGetProperty("id", out var value) && value.TryGetGuid(out var id) ? id : Guid.Empty;
                    var labels = entities.ToDictionary(EntityId, entity => EntityText(entity, "label", "Сущность"));
                    string ClassificationColor(string classification) => classification switch
                    {
                        "fact" => UiTokens.Success,
                        "hypothesis" => UiTokens.WarningBright,
                        "lead" => UiTokens.Accent,
                        _ => UiTokens.CardBorder
                    };
                    row.Children.Add(new TextBlock { Text = "Цвет метки показывает введённую классификацию, а не независимую проверку. Выберите узел, чтобы увидеть его источник и контекст.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    if (entities.Length == 0) row.Children.Add(new TextBlock { Text = "Сущностей пока нет. Метки отражают введённые участниками сведения и сами по себе не подтверждают связь.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    else
                    {
                        const int columns = 5;
                        const double nodeWidth = 168, nodeHeight = 68, left = 20, top = 20, columnGap = 190, rowGap = 104;
                        var displayedEntities = entities.Take(60).ToArray();
                        var nodePositions = displayedEntities.Select((entity, index) => (Entity: entity, Index: index, X: left + (index % columns) * columnGap, Y: top + (index / columns) * rowGap)).ToDictionary(x => EntityId(x.Entity));
                        var graph = new Canvas { Width = 990, Height = Math.Max(150, top * 2 + ((displayedEntities.Length + columns - 1) / columns) * rowGap), Background = Brush(UiTokens.ContextSurface) };
                        var graphEdges = new List<(Guid From, Guid To, List<UIElement> Parts, JsonElement Link)>();
                        var graphNodes = new Dictionary<Guid, Microsoft.UI.Xaml.Controls.Button>();
                        foreach (var link in links)
                        {
                            var fromId = link.TryGetProperty("fromEntity", out var fromValue) && fromValue.TryGetGuid(out var parsedFrom) ? parsedFrom : Guid.Empty;
                            var toId = link.TryGetProperty("toEntity", out var toValue) && toValue.TryGetGuid(out var parsedTo) ? parsedTo : Guid.Empty;
                            if (!nodePositions.TryGetValue(fromId, out var fromNode) || !nodePositions.TryGetValue(toId, out var toNode)) continue;
                            var centerFromX = fromNode.X + nodeWidth / 2; var centerFromY = fromNode.Y + nodeHeight / 2;
                            var centerToX = toNode.X + nodeWidth / 2; var centerToY = toNode.Y + nodeHeight / 2;
                            var centerDeltaX = centerToX - centerFromX; var centerDeltaY = centerToY - centerFromY;
                            var centerLength = Math.Max(1, Math.Sqrt(Math.Pow(centerDeltaX, 2) + Math.Pow(centerDeltaY, 2)));
                            var unitX = centerDeltaX / centerLength; var unitY = centerDeltaY / centerLength;
                            var fromEdge = Math.Min(nodeWidth / 2 / Math.Max(0.0001, Math.Abs(unitX)), nodeHeight / 2 / Math.Max(0.0001, Math.Abs(unitY)));
                            var toEdge = fromEdge;
                            var startX = centerFromX + unitX * fromEdge; var startY = centerFromY + unitY * fromEdge;
                            var endX = centerToX - unitX * toEdge; var endY = centerToY - unitY * toEdge;
                            var color = ClassificationColor(EntityText(link, "classification"));
                            var edge = new Line { X1 = startX, Y1 = startY, X2 = endX, Y2 = endY, Stroke = Brush(color), StrokeThickness = 2, Opacity = 0.8 };
                            var edgeParts = new List<UIElement> { edge };
                            graph.Children.Add(edge);
                            foreach (var side in new[] { -1d, 1d })
                            {
                                var arrow = new Line { X1 = endX, Y1 = endY, X2 = endX - unitX * 11 + side * -unitY * 5, Y2 = endY - unitY * 11 + side * unitX * 5, Stroke = Brush(color), StrokeThickness = 2 };
                                edgeParts.Add(arrow); graph.Children.Add(arrow);
                            }
                            var relation = new Border { Background = Brush(UiTokens.Canvas), Padding = new Thickness(3, 1, 3, 1), Child = new TextBlock { Text = EntityText(link, "relation"), Foreground = Brush(color), FontSize = 10, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 140 } };
                            Canvas.SetLeft(relation, (startX + endX) / 2 - 60); Canvas.SetTop(relation, (startY + endY) / 2 - 10); graph.Children.Add(relation);
                            edgeParts.Add(relation);
                            graphEdges.Add((fromId, toId, edgeParts, link));
                        }
                        var selectedNode = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 8), Text = "Выберите узел графа для просмотра деталей." };
                        var relatedLinks = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
                        void FocusGraph(Guid? selected)
                        {
                            var neighbors = new HashSet<Guid>();
                            var descriptions = new List<string>();
                            foreach (var edge in graphEdges)
                            {
                                var related = selected is null || edge.From == selected || edge.To == selected;
                                foreach (var part in edge.Parts) part.Opacity = related ? 1 : 0.12;
                                if (selected is not null && related)
                                {
                                    neighbors.Add(edge.From); neighbors.Add(edge.To);
                                    var fromSource = EntityText(nodePositions[edge.From].Entity, "sourceReference", "не указан");
                                    var toSource = EntityText(nodePositions[edge.To].Entity, "sourceReference", "не указан");
                                    descriptions.Add($"{labels[edge.From]} → {labels[edge.To]} · {EntityText(edge.Link, "relation")} · {EntityText(edge.Link, "classification")} · проверка {EntityText(edge.Link, "reviewStatus")}\n{EntityText(edge.Link, "explanation", "Пояснение не указано")}\nИсточники узлов · {fromSource} / {toSource}");
                                }
                            }
                            foreach (var node in graphNodes) node.Value.Opacity = selected is null || node.Key == selected || neighbors.Contains(node.Key) ? 1 : 0.3;
                            relatedLinks.Text = selected is null ? "" : descriptions.Count == 0 ? "В показанной части графа связей нет." : string.Join("\n", descriptions);
                        }
                        foreach (var node in nodePositions.Values.OrderBy(x => x.Index))
                        {
                            var entity = node.Entity;
                            var classification = EntityText(entity, "classification");
                            var nodeButton = new Microsoft.UI.Xaml.Controls.Button
                            {
                                Width = nodeWidth, Height = nodeHeight, Padding = new Thickness(8, 5, 8, 5),
                                Background = Brush(UiTokens.ForumCard), BorderBrush = Brush(ClassificationColor(classification)), BorderThickness = new Thickness(2),
                                Content = new StackPanel { Spacing = 2, Children =
                                {
                                    new TextBlock { Text = EntityText(entity, "label", "Сущность"), Foreground = Brush(UiTokens.TextPrimary), TextTrimming = TextTrimming.CharacterEllipsis },
                                    new TextBlock { Text = $"{EntityText(entity, "kind")} · {classification}", Foreground = Brush(ClassificationColor(classification)), FontSize = 11 }
                                } }
                            };
                            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(nodeButton, $"{EntityText(entity, "label")} · {classification}");
                            nodeButton.Click += (_, _) =>
                            {
                                FocusGraph(EntityId(entity));
                                var confidence = entity.TryGetProperty("confidence", out var confidenceValue) && confidenceValue.TryGetInt32(out var score) ? score : 0;
                                selectedNode.Text = $"{EntityText(entity, "label")} · {EntityText(entity, "kind")} · {classification} · уверенность {confidence}/5\n{EntityText(entity, "summary")}\nИсточник: {EntityText(entity, "sourceReference", "не указан")}";
                            };
                            graphNodes[EntityId(entity)] = nodeButton;
                            Canvas.SetLeft(nodeButton, node.X); Canvas.SetTop(nodeButton, node.Y); graph.Children.Add(nodeButton);
                        }
                        row.Children.Add(new ScrollViewer { Content = graph, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 520, Margin = new Thickness(0, 6, 0, 4) });
                        row.Children.Add(new TextBlock { Text = "Факт", Foreground = Brush(UiTokens.Success), Margin = new Thickness(2, 0, 10, 0) });
                        row.Children.Add(new TextBlock { Text = "Гипотеза", Foreground = Brush(UiTokens.WarningBright), Margin = new Thickness(2, 0, 10, 0) });
                        row.Children.Add(new TextBlock { Text = "Зацепка", Foreground = Brush(UiTokens.Accent), Margin = new Thickness(2, 0, 10, 0) });
                        row.Children.Add(selectedNode);
                        row.Children.Add(relatedLinks);
                        var pathStart = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Начальный узел", MinWidth = 250 };
                        var pathEnd = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Конечный узел", MinWidth = 250 };
                        foreach (var node in displayedEntities)
                        {
                            pathStart.Items.Add(new ComboBoxItem { Content = EntityText(node, "label"), Tag = EntityId(node) });
                            pathEnd.Items.Add(new ComboBoxItem { Content = EntityText(node, "label"), Tag = EntityId(node) });
                        }
                        var factsOnly = new CheckBox { Content = "Только принятые факты", IsChecked = true };
                        var pathOutput = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) };
                        row.Children.Add(pathStart); row.Children.Add(pathEnd); row.Children.Add(factsOnly);
                        row.Children.Add(Button("Найти направленный путь", () =>
                        {
                            if (pathStart.SelectedItem is not ComboBoxItem { Tag: Guid start } || pathEnd.SelectedItem is not ComboBoxItem { Tag: Guid end })
                            { pathOutput.Text = "Выберите оба узла."; return; }
                            bool strict = factsOnly.IsChecked == true;
                            var eligible = displayedEntities.Where(e => !strict || (EntityText(e, "classification") == "fact" && EntityText(e, "reviewStatus") == "accepted")).Select(EntityId).ToHashSet();
                            var edges = graphEdges.Select(e => new MatrixConnection(EntityId(e.Link), e.From, e.To, EntityText(e.Link, "classification"), EntityText(e.Link, "reviewStatus"))).ToArray();
                            var path = MatrixPathFinder.Find(eligible, edges, start, end, strict);
                            if (path is null) { pathOutput.Text = "Подходящий путь в показанной части графа не найден."; FocusGraph(null); return; }
                            pathOutput.Text = path.Count == 0 ? labels[start] : string.Join("\n", path.Select(e => $"{labels[e.From]} → {labels[e.To]}"));
                            var pathIds = path.Select(e => e.Id).ToHashSet();
                            foreach (var edge in graphEdges)
                                foreach (var part in edge.Parts) part.Opacity = pathIds.Contains(EntityId(edge.Link)) ? 1 : 0.12;
                            var pathNodes = path.SelectMany(e => new[] { e.From, e.To }).Append(start).ToHashSet();
                            foreach (var node in graphNodes) node.Value.Opacity = pathNodes.Contains(node.Key) ? 1 : 0.3;
                        }));
                        row.Children.Add(pathOutput);
                        row.Children.Add(Button("Показать весь граф", () => { FocusGraph(null); selectedNode.Text = "Выберите узел графа для просмотра деталей."; }));
                        if (entities.Length > 60) row.Children.Add(new TextBlock { Text = $"Граф показывает первые 60 из {entities.Length} сущностей, чтобы сохранить отзывчивость интерфейса.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    }
                    foreach (var entity in entities)
                    {
                        var confidence = entity.TryGetProperty("confidence", out var confidenceValue) && confidenceValue.TryGetInt32(out var score) ? score : 0;
                        row.Children.Add(new TextBlock { Text = $"{EntityText(entity, "label")} · {EntityText(entity, "kind")} · {EntityText(entity, "classification")} · уверенность {confidence}/5\n{EntityText(entity, "summary")}\nИсточник: {EntityText(entity, "sourceReference", "не указан")}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        var reviewStatus = EntityText(entity, "reviewStatus", "pending");
                        row.Children.Add(new TextBlock { Text = reviewStatus switch { "accepted" => $"Независимая проверка принята · {EntityText(entity, "reviewReason")}", "rejected" => $"Независимая проверка отклонена · {EntityText(entity, "reviewReason")}", _ => "Ожидает независимой проверки; исходная метка автора не подтверждена" }, Foreground = Brush(reviewStatus == "accepted" ? UiTokens.Success : reviewStatus == "rejected" ? UiTokens.Warning : UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                        if (reviewStatus == "pending" && operation.Status != "closed")
                        {
                            var entityId = EntityId(entity);
                            row.Children.Add(Button("Проверить от имени другого участника", async () =>
                            {
                                var choice = await Prompt("Решение: accepted или rejected", "accepted");
                                if (choice is null) return;
                                var decision = choice.Trim().ToLowerInvariant();
                                if (decision is not ("accepted" or "rejected")) { status.Text = "Решение должно быть accepted или rejected."; return; }
                                var reason = await Prompt("Основание проверки (не менее 8 символов)");
                                if (reason is null) return;
                                try { await account.ReviewBlackOperationsEntityAsync(operation.Id, entityId, decision, reason.Trim()); status.Text = "Результат независимой проверки записан."; await LoadOperations(); }
                                catch (Exception ex) { status.Text = "Проверка отклонена сервером или не сохранена: " + Explain(ex); }
                            }));
                        }
                    }
                    foreach (var link in links)
                    {
                        var from = link.TryGetProperty("fromEntity", out var fromValue) && fromValue.TryGetGuid(out var fromId) && labels.TryGetValue(fromId, out var fromLabel) ? fromLabel : "?";
                        var to = link.TryGetProperty("toEntity", out var toValue) && toValue.TryGetGuid(out var toId) && labels.TryGetValue(toId, out var toLabel) ? toLabel : "?";
                        row.Children.Add(new TextBlock { Text = $"Связь: {from} → {EntityText(link, "relation")} → {to} · {EntityText(link, "classification")}\n{EntityText(link, "explanation")}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        var reviewStatus = EntityText(link, "reviewStatus", "pending");
                        row.Children.Add(new TextBlock { Text = reviewStatus switch { "accepted" => $"Независимая проверка связи принята · {EntityText(link, "reviewReason")}", "rejected" => $"Независимая проверка связи отклонена · {EntityText(link, "reviewReason")}", _ => "Связь ожидает независимой проверки; исходная метка автора не подтверждена" }, Foreground = Brush(reviewStatus == "accepted" ? UiTokens.Success : reviewStatus == "rejected" ? UiTokens.Warning : UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                        if (reviewStatus == "pending" && operation.Status != "closed")
                        {
                            var linkId = EntityId(link);
                            row.Children.Add(Button("Проверить связь от имени другого участника", async () =>
                            {
                                var choice = await Prompt("Решение: accepted или rejected", "accepted");
                                if (choice is null) return;
                                var decision = choice.Trim().ToLowerInvariant();
                                if (decision is not ("accepted" or "rejected")) { status.Text = "Решение должно быть accepted или rejected."; return; }
                                var reason = await Prompt("Основание проверки (не менее 8 символов)");
                                if (reason is null) return;
                                try { await account.ReviewBlackOperationsEntityLinkAsync(operation.Id, linkId, decision, reason.Trim()); status.Text = "Результат независимой проверки связи записан."; await LoadOperations(); }
                                catch (Exception ex) { status.Text = "Проверка связи отклонена сервером или не сохранена: " + Explain(ex); }
                            }));
                        }
                    }
                    if (operation.Status != "closed")
                    {
                        var entityLabelInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Идентификатор сущности", MaxLength = 180 };
                        var entityKindInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Тип", MinWidth = 160 };
                        foreach (var item in new[] { ("domain", "Домен"), ("ip", "IP-адрес"), ("url", "URL"), ("email", "Email"), ("hash", "Хеш"), ("account", "Аккаунт"), ("other", "Другое") }) entityKindInput.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
                        entityKindInput.SelectedIndex = 0;
                        var entitySummaryInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Описание и контекст", MaxLength = 2000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 55 };
                        var entityClassInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Классификация", MinWidth = 160 };
                        foreach (var item in new[] { ("fact", "Факт"), ("hypothesis", "Гипотеза"), ("lead", "Зацепка") }) entityClassInput.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
                        entityClassInput.SelectedIndex = 0;
                        var entityConfidenceInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Уверенность", MinWidth = 160 };
                        foreach (var value in Enumerable.Range(1, 5)) entityConfidenceInput.Items.Add(new ComboBoxItem { Content = $"{value} из 5", Tag = value });
                        entityConfidenceInput.SelectedIndex = 2;
                        var entitySourceInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ссылка или обозначение источника (не открывается приложением)", MaxLength = 500 };
                        foreach (var control in new Control[] { entityLabelInput, entityKindInput, entitySummaryInput, entityClassInput, entityConfidenceInput, entitySourceInput }) row.Children.Add(control);
                        row.Children.Add(Button("Добавить сущность в матрицу", async () =>
                        {
                            if (entityLabelInput.Text.Trim().Length < 2 || entitySummaryInput.Text.Trim().Length < 10 || entityKindInput.SelectedItem is not ComboBoxItem kindItem || kindItem.Tag is not string kind || entityClassInput.SelectedItem is not ComboBoxItem classificationItem || classificationItem.Tag is not string classification || entityConfidenceInput.SelectedItem is not ComboBoxItem scoreItem || scoreItem.Tag is not int score)
                            { status.Text = "Заполните идентификатор и описание, затем проверьте тип и классификацию."; return; }
                            try { await account.AddBlackOperationsEntityAsync(operation.Id, new BlackOperationsEntityCreateRequest(entityLabelInput.Text.Trim(), kind, entitySummaryInput.Text.Trim(), classification, score, entitySourceInput.Text.Trim())); status.Text = "Сущность добавлена с указанной классификацией."; await LoadOperations(); }
                            catch (Exception ex) { status.Text = "Не удалось добавить сущность: " + Explain(ex); }
                        }));
                        if (entities.Length >= 2)
                        {
                            var fromInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "От сущности", MinWidth = 220 };
                            var toInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "К сущности", MinWidth = 220 };
                            foreach (var entity in entities) { var option = new ComboBoxItem { Content = EntityText(entity, "label"), Tag = EntityId(entity) }; fromInput.Items.Add(option); toInput.Items.Add(new ComboBoxItem { Content = option.Content, Tag = option.Tag }); }
                            fromInput.SelectedIndex = 0; toInput.SelectedIndex = 1;
                            var relationInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Тип связи", MaxLength = 120 };
                            var explanationInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Обоснование", MaxLength = 1000 };
                            var linkClassInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Классификация связи", MinWidth = 160 };
                            foreach (var item in new[] { ("fact", "Факт"), ("hypothesis", "Гипотеза"), ("lead", "Зацепка") }) linkClassInput.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
                            linkClassInput.SelectedIndex = 1;
                            var linkConfidenceInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Уверенность связи", MinWidth = 160 };
                            foreach (var value in Enumerable.Range(1, 5)) linkConfidenceInput.Items.Add(new ComboBoxItem { Content = $"{value} из 5", Tag = value });
                            linkConfidenceInput.SelectedIndex = 2;
                            foreach (var control in new Control[] { fromInput, toInput, relationInput, explanationInput, linkClassInput, linkConfidenceInput }) row.Children.Add(control);
                            row.Children.Add(Button("Добавить связь", async () =>
                            {
                                if (fromInput.SelectedItem is not ComboBoxItem fromItem || fromItem.Tag is not Guid fromId || toInput.SelectedItem is not ComboBoxItem toItem || toItem.Tag is not Guid toId || fromId == toId || relationInput.Text.Trim().Length < 3 || explanationInput.Text.Trim().Length < 10 || linkClassInput.SelectedItem is not ComboBoxItem classItem || classItem.Tag is not string classification || linkConfidenceInput.SelectedItem is not ComboBoxItem linkScoreItem || linkScoreItem.Tag is not int linkScore)
                                { status.Text = "Выберите две разные сущности и укажите тип, обоснование и классификацию связи."; return; }
                                try { await account.AddBlackOperationsEntityLinkAsync(operation.Id, new BlackOperationsEntityLinkCreateRequest(fromId, toId, relationInput.Text.Trim(), explanationInput.Text.Trim(), classification, linkScore)); status.Text = "Связь добавлена в матрицу с указанной классификацией."; await LoadOperations(); }
                                catch (Exception ex) { status.Text = "Не удалось добавить связь: " + Explain(ex); }
                            }));
                        }
                    }
                }
                catch (Exception ex) { row.Children.Add(new TextBlock { Text = "Матрица недоступна: " + Explain(ex), Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap }); }
                row.Children.Add(new TextBlock { Text = "Attack Surface Analyzer · ручной инвентарь разрешённой области", Foreground = Brush(UiTokens.Accent), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
                try
                {
                    var surfaceAssets = await account.GetBlackOperationsSurfaceAssetsAsync(operation.Id);
                    if (surfaceAssets.Count == 0) row.Children.Add(new TextBlock { Text = "Инвентарь пуст. Сохранение доступно только для активной операции и элемента, область которого указана в разрешённом scope операции. Сканирование не запускается.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    foreach (var asset in surfaceAssets)
                    {
                        string AssetText(string key) => asset.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                        var score = asset.TryGetProperty("confidence", out var scoreValue) && scoreValue.TryGetInt32(out var parsedScore) ? parsedScore : 0;
                        row.Children.Add(new TextBlock { Text = $"{AssetText("assetType")} · {AssetText("identifier")} · {AssetText("classification")} · уверенность {score}/5\n{AssetText("details")}\nОбласть: {AssetText("scopeReference")} · источник: {AssetText("sourceReference")}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        var surfaceAssetId = asset.TryGetProperty("id", out var surfaceAssetIdValue) && surfaceAssetIdValue.TryGetGuid(out var parsedSurfaceAssetId) ? parsedSurfaceAssetId : Guid.Empty;
                        if (surfaceAssetId != Guid.Empty)
                        {
                            row.Children.Add(Button("Материалы актива", async () =>
                            {
                                var panel = new StackPanel { Spacing = 10 };
                                var message = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) };
                                int loaded = 0, pending = 0;
                                DateTime? beforeTime = null;
                                Guid? beforeId = null;
                                bool loading = false;
                                Button? more = null;
                                async Task LoadPage()
                                {
                                    if (loading) return;
                                    loading = true;
                                    try
                                    {
                                        var page = await account.GetBlackOperationsAssetMaterialsAsync(operation.Id, surfaceAssetId, beforeTime, beforeId);
                                        foreach (var item in page)
                                        {
                                            string Field(string key) => item.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
                                            if (Field("reviewStatus") == "pending") pending++;
                                            panel.Children.Add(new TextBlock { Text = $"{Field("title")} · {Field("classification")} · {Field("reviewStatus")}\n{Field("sourceLabel")} · {Field("sourceReference")}\n{Field("summary")}", TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Foreground = Brush(UiTokens.Text) });
                                        }
                                        loaded += page.Count;
                                        if (page.Count > 0)
                                        {
                                            beforeTime = page[^1].GetProperty("submittedAt").GetDateTime().ToUniversalTime();
                                            beforeId = page[^1].GetProperty("id").GetGuid();
                                        }
                                        message.Text = $"Загружено: {loaded} · ожидают проверки среди загруженных: {pending}" + (page.Count < 200 ? " · конец списка" : "");
                                        if (more is not null) more.Visibility = page.Count == 200 ? Visibility.Visible : Visibility.Collapsed;
                                    }
                                    catch (Exception ex) { message.Text = "Не удалось загрузить материалы: " + Explain(ex); }
                                    finally { loading = false; }
                                }
                                more = Button("Загрузить ещё", async () => await LoadPage());
                                await LoadPage();
                                var layout = new StackPanel { Spacing = 10 };
                                layout.Children.Add(message); layout.Children.Add(panel); layout.Children.Add(more);
                                await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Материалы актива", Content = new ScrollViewer { Content = layout, MaxHeight = 520 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
                            }));
                        }
                        if (operation.Status == "active" && surfaceAssetId != Guid.Empty)
                        {
                            row.Children.Add(Button("Исправить описание / оценку", async () =>
                            {
                                var revisedDetails = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Описание (10–2000 символов)", Text = AssetText("details"), MaxLength = 2000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 75 };
                                var revisedSource = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Источник", Text = AssetText("sourceReference"), MaxLength = 500 };
                                var revisedClass = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Классификация" };
                                foreach (var item in new[] { ("fact", "Факт"), ("hypothesis", "Гипотеза"), ("lead", "Зацепка") }) revisedClass.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
                                revisedClass.SelectedIndex = AssetText("classification") switch { "fact" => 0, "hypothesis" => 1, _ => 2 };
                                var revisedConfidence = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Уверенность" };
                                foreach (var value in Enumerable.Range(1, 5)) revisedConfidence.Items.Add(new ComboBoxItem { Content = $"{value} из 5", Tag = value });
                                revisedConfidence.SelectedIndex = Math.Clamp(score - 1, 0, 4);
                                var editor = new StackPanel { Spacing = 10 };
                                editor.Children.Add(revisedDetails); editor.Children.Add(revisedSource); editor.Children.Add(revisedClass); editor.Children.Add(revisedConfidence);
                                var editDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Новая ревизия актива", Content = editor, PrimaryButtonText = "Сохранить ревизию", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot };
                                if (await editDialog.ShowAsync() != ContentDialogResult.Primary) return;
                                if (revisedClass.SelectedItem is not ComboBoxItem revisedClassItem || revisedClassItem.Tag is not string classification || revisedConfidence.SelectedItem is not ComboBoxItem revisedScoreItem || revisedScoreItem.Tag is not int revisedScore || revisedDetails.Text.Trim().Length < 10)
                                { status.Text = "Укажите описание, классификацию и уверенность."; return; }
                                try
                                {
                                    await account.ReviseBlackOperationsSurfaceAssetAsync(operation.Id, surfaceAssetId, new BlackOperationsSurfaceAssetRevisionRequest(revisedDetails.Text.Trim(), classification, revisedScore, revisedSource.Text.Trim()));
                                    status.Text = "Новая ревизия сохранена; предыдущие значения и автор изменения остались в истории.";
                                    await LoadOperations();
                                }
                                catch (Exception ex) { status.Text = "Не удалось сохранить ревизию актива: " + Explain(ex); }
                            }));
                        }
                        if (surfaceAssetId != Guid.Empty)
                        {
                            row.Children.Add(Button("История ревизий", async () =>
                            {
                                try
                                {
                                    var revisions = await account.GetBlackOperationsSurfaceAssetRevisionsAsync(operation.Id, surfaceAssetId);
                                    var history = new StringBuilder();
                                    foreach (var revision in revisions)
                                    {
                                        string RevisionText(string key) => revision.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                                        int RevisionNumber(string key) => revision.TryGetProperty(key, out var value) && value.TryGetInt32(out var number) ? number : 0;
                                        var timestamp = revision.TryGetProperty("createdAt", out var date) ? date.ToString() : "";
                                        history.AppendLine($"{timestamp} · автор {RevisionText("actor")}");
                                        history.AppendLine($"До: {RevisionText("previousClassification")} · {RevisionNumber("previousConfidence")}/5 · {RevisionText("previousDetails")}");
                                        history.AppendLine($"После: {RevisionText("classification")} · {RevisionNumber("confidence")}/5 · {RevisionText("details")}");
                                        history.AppendLine($"Источник: {RevisionText("sourceReference")}\n");
                                    }
                                    if (revisions.Count == 0) history.AppendLine("Ревизий пока нет.");
                                    var historyDialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "История ревизий актива", Content = new ScrollViewer { Content = new TextBlock { Text = history.ToString(), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) }, MaxHeight = 520 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
                                    await historyDialog.ShowAsync();
                                }
                                catch (Exception ex) { status.Text = "Не удалось загрузить историю ревизий: " + Explain(ex); }
                            }));
                        }
                        var cpe = AssetText("identifier");
                        if (AssetText("assetType") == "technology" && cpe.StartsWith("cpe:2.3:", StringComparison.OrdinalIgnoreCase))
                        {
                            if (surfaceAssetId == Guid.Empty) continue;
                            row.Children.Add(Button("Проверить точный CPE через NVD", async () =>
                            {
                                try
                                {
                                    var consent = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Внешние запросы NVD, FIRST EPSS и CISA", Content = $"Точный CPE {cpe} будет передан в NIST NVD. Возвращённые CVE ID будут проверены по FIRST EPSS и публичному каталогу CISA KEV. Все три источника получат запрос; действие будет записано в аудит операции. Отсутствие CVE в KEV не доказывает безопасность. Продолжить?", PrimaryButtonText = "Отправить запросы", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot };
                                    if (await consent.ShowAsync() != ContentDialogResult.Primary) return;
                                    var lookup = await account.LookupBlackOperationsSurfaceCpeAsync(operation.Id, surfaceAssetId, cpe);
                                    if (!lookup.TryGetProperty("cpe", out var returnedCpe) ||
                                        returnedCpe.ValueKind != JsonValueKind.String ||
                                        !string.Equals(returnedCpe.GetString(), cpe.Trim(), StringComparison.OrdinalIgnoreCase))
                                    {
                                        status.Text = "CPE актива изменился. Обновите список и повторите проверку.";
                                        return;
                                    }
                                    var rows = lookup.TryGetProperty("results", out var resultRows) && resultRows.ValueKind == JsonValueKind.Array ? resultRows.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
                                    var total = lookup.TryGetProperty("totalResults", out var totalValue) && totalValue.TryGetInt32(out var parsedTotal) ? parsedTotal : rows.Length;
                                    var report = new StringBuilder();
                                    report.AppendLine($"NIST NVD · точный CPE: {cpe}");
                                    report.AppendLine($"Совпадений в NVD: {total}; показано: {rows.Length}.");
                                    var epssStatus = lookup.TryGetProperty("epssStatus", out var epssStatusValue) ? epssStatusValue.GetString() : "unavailable";
                                    report.AppendLine(epssStatus == "ready" ? "FIRST EPSS: вероятности рассчитаны для CVE из показанной выборки; это контекст приоритизации, а не подтверждение уязвимости." : "FIRST EPSS: источник недоступен для этой проверки.");
                                    var kevStatus = lookup.TryGetProperty("cisaKevStatus", out var kevStatusValue) ? kevStatusValue.GetString() : "unavailable";
                                    report.AppendLine(kevStatus == "ready" ? "CISA KEV: совпадение означает, что CVE есть в каталоге известных эксплуатируемых уязвимостей; отсутствие в каталоге не доказывает безопасность." : kevStatus == "not_applicable" ? "CISA KEV: проверка не требовалась — NVD не вернул CVE ID." : "CISA KEV: каталог недоступен для этой проверки.");
                                    report.AppendLine("Совпадение CPE не подтверждает, что уязвимость присутствует в конкретной установке. Сверьте конфигурацию и условия применимости вручную.");
                                    foreach (var item in rows)
                                    {
                                        var cveId = item.TryGetProperty("id", out var idValue) ? idValue.GetString() ?? "CVE без ID" : "CVE без ID";
                                        var severity = item.TryGetProperty("severity", out var severityValue) ? severityValue.GetString() ?? "оценка не указана" : "оценка не указана";
                                        var cvss = item.TryGetProperty("score", out var cvssValue) && cvssValue.ValueKind == JsonValueKind.Number ? cvssValue.ToString() : "CVSS не указан";
                                        var epss = item.TryGetProperty("epss", out var epssValue) && epssValue.ValueKind == JsonValueKind.Number ? $" · EPSS {epssValue.GetDouble():P1}" : " · EPSS не указан";
                                        var kev = item.TryGetProperty("isKnownExploited", out var kevValue) && kevValue.ValueKind is JsonValueKind.True or JsonValueKind.False ? kevValue.GetBoolean() ? " · CISA KEV: включена" : " · CISA KEV: не включена" : " · CISA KEV: статус неизвестен";
                                        var description = item.TryGetProperty("description", out var descriptionValue) ? descriptionValue.GetString() ?? "" : "";
                                        report.AppendLine($"\n{cveId} · {severity} · {cvss}{epss}{kev}\n{description}");
                                    }
                                    if (rows.Length == 0) report.AppendLine("NVD не вернул совпадений для этой страницы запроса.");
                                    var choices = new StackPanel { Spacing = 6 };
                                    var selectedCves = new List<(string Id, JsonElement Row, CheckBox Box)>();
                                    foreach (var item in rows)
                                    {
                                        var id = item.TryGetProperty("id", out var value) ? value.GetString() ?? "" : "";
                                        if (!System.Text.RegularExpressions.Regex.IsMatch(id, @"^CVE-[0-9]{4}-[0-9]{4,}$") || selectedCves.Any(x => x.Id == id)) continue;
                                        var box = new CheckBox { Content = id, RequestedTheme = ElementTheme.Dark };
                                        selectedCves.Add((id, item, box));
                                        choices.Children.Add(box);
                                    }
                                    var dialogContent = new StackPanel { Spacing = 10 };
                                    dialogContent.Children.Add(new TextBlock { Text = report.ToString(), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) });
                                    if (selectedCves.Count > 0) dialogContent.Children.Add(choices);
                                    var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "NVD · проверка CPE", Content = new ScrollViewer { Content = dialogContent, MaxHeight = 520 }, PrimaryButtonText = "Сохранить как гипотезу", CloseButtonText = "Закрыть", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot };
                                    if (selectedCves.Count > 0) dialog.SecondaryButtonText = "Сохранить выбранные CVE";
                                    var result = await dialog.ShowAsync();
                                    if (result == ContentDialogResult.Secondary)
                                    {
                                        var selected = selectedCves.Where(x => x.Box.IsChecked == true).ToArray();
                                        if (selected.Length == 0) { status.Text = "CVE не выбраны. Повторите проверку для выбора."; return; }
                                        var saved = 0;
                                        try
                                        {
                                            foreach (var entry in selected)
                                            {
                                                var detail = entry.Row.GetRawText();
                                                if (detail.Length > 3300) detail = detail[..3300] + " [truncated]";
                                                var cveSummary = $"CPE: {cpe}\nInventory asset: {surfaceAssetId}\nNVD lookup UTC: {DateTimeOffset.UtcNow:O}\nEPSS: {epssStatus}; CISA KEV: {kevStatus}\nSource data: {detail}\nPotential applicability only. Verify installed version and configuration manually.";
                                                await account.SubmitBlackOperationsMaterialAsync(operation.Id, new BlackOperationsMaterialCreateRequest(
                                                    $"{entry.Id} · CPE applicability", "NIST NVD / FIRST / CISA", $"https://nvd.nist.gov/vuln/detail/{entry.Id}", cveSummary, 2, "hypothesis", SurfaceAssetId: surfaceAssetId));
                                                saved++;
                                            }
                                            status.Text = $"Сохранено гипотез CVE: {saved}. Требуется ручная проверка.";
                                        }
                                        catch (Exception ex) { status.Text = $"Сохранено гипотез: {saved} из {selected.Length}. Ошибка: " + Explain(ex); }
                                        await LoadOperations();
                                        return;
                                    }
                                    if (result != ContentDialogResult.Primary) return;
                                    var materialSummary = new StringBuilder();
                                    materialSummary.AppendLine($"NIST NVD exact CPE applicability lookup for {cpe}.");
                                    materialSummary.AppendLine($"NVD reported {total} result(s); this response contains {rows.Length}. Source timestamp: {(lookup.TryGetProperty("updatedAt", out var updatedValue) ? updatedValue.GetString() : "not provided")}.");
                                    materialSummary.AppendLine($"FIRST EPSS status: {epssStatus}; probability values are prioritization context only.");
                                    materialSummary.AppendLine(kevStatus == "not_applicable" ? "CISA KEV check not applicable: NVD returned no CVE IDs." : $"CISA KEV status: {kevStatus}; a missing catalog entry is not evidence that the asset is safe.");
                                    materialSummary.AppendLine("Potential applicability only: the lookup does not prove that the reported vulnerable configuration is installed or reachable. Analyst validation is required.");
                                    foreach (var item in rows)
                                    {
                                        var cveId = item.TryGetProperty("id", out var idValue) ? idValue.GetString() ?? "unknown" : "unknown";
                                        var severity = item.TryGetProperty("severity", out var severityValue) ? severityValue.GetString() ?? "not supplied" : "not supplied";
                                        var cvss = item.TryGetProperty("score", out var cvssValue) && cvssValue.ValueKind == JsonValueKind.Number ? cvssValue.ToString() : "not supplied";
                                        var epss = item.TryGetProperty("epss", out var epssValue) && epssValue.ValueKind == JsonValueKind.Number ? $" · FIRST EPSS probability {epssValue.GetDouble():P1}" : " · FIRST EPSS unavailable";
                                        var kev = item.TryGetProperty("isKnownExploited", out var kevValue) && kevValue.ValueKind is JsonValueKind.True or JsonValueKind.False ? kevValue.GetBoolean() ? " · CISA KEV listed" : " · not listed in CISA KEV" : " · CISA KEV status unavailable";
                                        var url = item.TryGetProperty("url", out var urlValue) ? urlValue.GetString() ?? "" : "";
                                        materialSummary.AppendLine($"{cveId} · {severity} · CVSS {cvss}{epss}{kev}{(string.IsNullOrWhiteSpace(url) ? "" : " · " + url)}");
                                    }
                                    var summary = materialSummary.ToString();
                                    if (summary.Length > 3900) summary = summary[..3900] + "\n[Response truncated for material storage.]";
                                    await account.SubmitBlackOperationsMaterialAsync(operation.Id, new BlackOperationsMaterialCreateRequest(
                                        $"NVD CPE lookup · {cpe}", "NIST NVD", $"Exact CPE applicability lookup · {DateTimeOffset.UtcNow:O}", summary, 2, "hypothesis", SurfaceAssetId: surfaceAssetId));
                                    status.Text = "Сводка NVD добавлена в материалы операции как гипотеза; применимость нужно проверить вручную.";
                                    await LoadOperations();
                                }
                                catch (Exception ex) { status.Text = "Проверка CPE или сохранение сводки не выполнены: " + Explain(ex); }
                            }));
                        }
                    }
                    if (operation.Status == "active")
                    {
                        var assetTypeInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Тип актива", MinWidth = 160 };
                        foreach (var item in new[] { ("domain", "Домен"), ("technology", "Технология"), ("service", "Сервис"), ("certificate", "Сертификат"), ("configuration", "Конфигурация") }) assetTypeInput.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
                        assetTypeInput.SelectedIndex = 0;
                        var identifierInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Актив / значение", MaxLength = 240 };
                        var assetDetailsInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Наблюдение или описание", MaxLength = 2000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 55 };
                        var scopeReferenceInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Точный пункт scope операции (разделитель: запятая, ; или новая строка)", MaxLength = 500 };
                        var assetSourceInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Источник (не открывается приложением)", MaxLength = 500 };
                        var assetClassInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Классификация", MinWidth = 160 };
                        foreach (var item in new[] { ("fact", "Факт"), ("hypothesis", "Гипотеза"), ("lead", "Зацепка") }) assetClassInput.Items.Add(new ComboBoxItem { Content = item.Item2, Tag = item.Item1 });
                        assetClassInput.SelectedIndex = 0;
                        var assetConfidenceInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Уверенность", MinWidth = 160 };
                        foreach (var value in Enumerable.Range(1, 5)) assetConfidenceInput.Items.Add(new ComboBoxItem { Content = $"{value} из 5", Tag = value });
                        assetConfidenceInput.SelectedIndex = 2;
                        foreach (var control in new Control[] { assetTypeInput, identifierInput, assetDetailsInput, scopeReferenceInput, assetSourceInput, assetClassInput, assetConfidenceInput }) row.Children.Add(control);
                        row.Children.Add(Button("Добавить актив в инвентарь", async () =>
                        {
                            if (assetTypeInput.SelectedItem is not ComboBoxItem typeItem || typeItem.Tag is not string assetType || identifierInput.Text.Trim().Length < 2 || assetDetailsInput.Text.Trim().Length < 10 || scopeReferenceInput.Text.Trim().Length < 2 || assetClassInput.SelectedItem is not ComboBoxItem classItem || classItem.Tag is not string classification || assetConfidenceInput.SelectedItem is not ComboBoxItem confidenceItem || confidenceItem.Tag is not int confidence)
                            { status.Text = "Укажите тип, актив, описание и точный разрешённый scope операции."; return; }
                            try { await account.AddBlackOperationsSurfaceAssetAsync(operation.Id, new BlackOperationsSurfaceAssetCreateRequest(assetType, identifierInput.Text.Trim(), assetDetailsInput.Text.Trim(), scopeReferenceInput.Text.Trim(), classification, confidence, assetSourceInput.Text.Trim())); status.Text = "Актив сохранён в ручном инвентаре; сетевые проверки не выполнялись."; await LoadOperations(); }
                            catch (Exception ex) { status.Text = "Не удалось сохранить актив: " + Explain(ex); }
                        }));
                        var reconDomainInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Точный домен из разрешённой области", PlaceholderText = "example.org", MaxLength = 253, MinWidth = 280 };
                        var reconTypeInput = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Тип DNS", MinWidth = 120 };
                        foreach (var dnsType in new[] { "A", "AAAA", "CNAME", "MX", "NS", "TXT" }) reconTypeInput.Items.Add(new ComboBoxItem { Content = dnsType, Tag = dnsType });
                        reconTypeInput.SelectedIndex = 0;
                        var reconOutput = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
                        (JsonElement Result, string Domain, string Type)? lastScopedDnsLookup = null;
                        Button saveScopedDnsButton = null!;
                        saveScopedDnsButton = Button("Добавить DNS-наблюдение в инвентарь как зацепку", async () =>
                        {
                            if (lastScopedDnsLookup is not { } observation)
                            {
                                status.Text = "Сначала выполните DNS-запрос для точного домена из scope.";
                                return;
                            }
                            var answers = observation.Result.TryGetProperty("answers", out var answerNodes) && answerNodes.ValueKind == JsonValueKind.Array
                                ? answerNodes.EnumerateArray()
                                    .Select(answer => answer.TryGetProperty("data", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null)
                                    .Where(value => !string.IsNullOrWhiteSpace(value))
                                    .Take(5)
                                    .Select(value => new string((value ?? string.Empty).Where(character => !char.IsControl(character)).Take(240).ToArray()))
                                    .ToArray()
                                : Array.Empty<string>();
                            if (answers.Length == 0)
                            {
                                status.Text = "У DNS-ответа нет значений для добавления.";
                                return;
                            }
                            var source = observation.Result.TryGetProperty("source", out var sourceNode) ? sourceNode.GetString() ?? "публичный DNS" : "публичный DNS";
                            var time = observation.Result.TryGetProperty("updatedAt", out var timeNode) && timeNode.TryGetDateTimeOffset(out var observedAt) ? observedAt.ToString("O") : DateTimeOffset.UtcNow.ToString("O");
                            var details = $"Пассивный DNS-ответ {observation.Type} для {observation.Domain}: {string.Join(", ", answers)}. Наблюдение источника {source} в {time}. Зацепка о записи DNS; не подтверждает владельца, текущую доступность или разрешение на активную проверку.";
                            try
                            {
                                await account.AddBlackOperationsSurfaceAssetAsync(operation.Id, new BlackOperationsSurfaceAssetCreateRequest("domain", observation.Domain, details, observation.Domain, "lead", 2, $"{source} · {time}"));
                                status.Text = "DNS-наблюдение добавлено как зацепка с исходным временем и источником.";
                                saveScopedDnsButton.Visibility = Visibility.Collapsed;
                                lastScopedDnsLookup = null;
                                await LoadOperations();
                            }
                            catch (Exception ex) { status.Text = "Не удалось добавить DNS-наблюдение: " + Explain(ex); }
                        });
                        saveScopedDnsButton.Visibility = Visibility.Collapsed;
                        row.Children.Add(saveScopedDnsButton);
                        row.Children.Add(reconDomainInput);
                        row.Children.Add(reconTypeInput);
                        var shadowOutput = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, MaxWidth = 900, Text = "ASTAT SHADOW: DNS и Certificate Transparency доступны по запросу. Для DNS можно отдельно запустить ограниченную серию на время работы раздела." };
                        row.Children.Add(shadowOutput);
                        row.Children.Add(Button("Запустить серию DNS-снимков", async () =>
                        {
                            if (shadowSessionCts is not null) { status.Text = "Серия уже выполняется."; return; }
                            var domain = reconDomainInput.Text.Trim();
                            if (reconTypeInput.SelectedItem is not ComboBoxItem selected || selected.Tag is not string dnsType || string.IsNullOrWhiteSpace(domain)) { status.Text = "Введите точный домен и выберите тип DNS."; return; }
                            var consent = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Запустить серию внешних запросов?", Content = $"Для {domain} · {dnsType} будут отправлены до четырёх запросов Cloudflare DNS-over-HTTPS с интервалом 15 минут. Сервер проверит доступ при каждом запросе и сохранит снимки. Серия остановится при выходе из раздела, закрытии окна или ошибке.", PrimaryButtonText = "Начать серию", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot }.ShowAsync();
                            if (consent != ContentDialogResult.Primary || shadowSessionCts is not null) return;
                            using var session = new CancellationTokenSource();
                            shadowSessionCts = session;
                            var observations = new List<string>();
                            try
                            {
                                for (var i = 0; i < 4; i++)
                                {
                                    session.Token.ThrowIfCancellationRequested();
                                    var result = await account.RecordBlackOperationsShadowDnsAsync(operation.Id, new BlackOperationsShadowDnsRequest(domain, dnsType, true), session.Token);
                                    session.Token.ThrowIfCancellationRequested();
                                    var change = result.TryGetProperty("changeKind", out var kind) ? kind.GetString() : "unknown";
                                    var hash = result.TryGetProperty("contentHash", out var hashNode) ? hashNode.GetString() : "";
                                    var observed = result.GetProperty("observedAt").GetDateTimeOffset().ToUniversalTime();
                                    observations.Add($"{i + 1}/4 · {observed:u} · {change}\nSHA-256: {hash}");
                                    shadowOutput.Text = $"Серия DNS · {domain} · {dnsType}\n" + string.Join("\n\n", observations);
                                    if (i < 3) await Task.Delay(TimeSpan.FromMinutes(15), session.Token);
                                }
                                status.Text = "Серия DNS-снимков завершена.";
                            }
                            catch (OperationCanceledException) when (session.IsCancellationRequested) { status.Text = "Серия DNS остановлена."; }
                            catch (Exception ex) { shadowOutput.Text = "Серия остановлена: " + Explain(ex); }
                            finally { if (ReferenceEquals(shadowSessionCts, session)) shadowSessionCts = null; }
                        }));
                        row.Children.Add(Button("Остановить серию DNS", () => { shadowSessionCts?.Cancel(); }));
                        row.Children.Add(Button("Снять и сохранить DNS-снимок (ASTAT SHADOW)", async () =>
                        {
                            var domain = reconDomainInput.Text.Trim();
                            if (reconTypeInput.SelectedItem is not ComboBoxItem selected || selected.Tag is not string dnsType || string.IsNullOrWhiteSpace(domain)) { status.Text = "Введите точный домен из области операции и выберите тип DNS."; return; }
                            var consent = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Отправить DNS-запрос внешнему источнику?", Content = $"ASTAT SHADOW отправит Cloudflare DNS-over-HTTPS запрос для {domain} · {dnsType}. Сервер сохранит публичный ответ, время и SHA-256 для сравнения со следующим снимком. Продолжая, вы подтверждаете этот внешний запрос в рамках разрешённой области операции. Автоматический мониторинг не выполняется.", PrimaryButtonText = "Отправить и сохранить снимок", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot }.ShowAsync();
                            if (consent != ContentDialogResult.Primary) return;
                            try
                            {
                                var result = await account.RecordBlackOperationsShadowDnsAsync(operation.Id, new BlackOperationsShadowDnsRequest(domain, dnsType, true));
                                var records = result.TryGetProperty("records", out var nodes) && nodes.ValueKind == JsonValueKind.Array ? string.Join("\n", nodes.EnumerateArray().Select(x => x.GetString()).Where(x => !string.IsNullOrWhiteSpace(x))) : "Записей нет.";
                                var change = result.TryGetProperty("changeKind", out var kind) ? kind.GetString() : "unknown";
                                var notificationCreated = result.TryGetProperty("notificationCreated", out var notificationNode) && notificationNode.ValueKind == JsonValueKind.True;
                                var hash = result.TryGetProperty("contentHash", out var hashNode) ? hashNode.GetString() : "";
                                shadowOutput.Text = $"{domain} · {dnsType} · {change switch { "baseline" => "первичный снимок", "unchanged" => "без изменений", "changed" => "обнаружено изменение", _ => change }}\n{records}\nSHA-256: {hash}\nИсточник: Cloudflare DNS-over-HTTPS. Только снимок по запросу; автоматического и сертификатного мониторинга пока нет.";
                                status.Text = change == "changed" ? notificationCreated ? "DNS-изменение сохранено и зарегистрировано; уведомления созданы для подходящих участников операции." : "DNS-изменение сохранено и зарегистрировано; подходящих получателей уведомления не было." : "DNS-снимок сохранён в историю операции.";
                            }
                            catch (Exception ex) { shadowOutput.Text = "Снимок не создан: " + Explain(ex); }
                        }));
                        row.Children.Add(Button("Запустить серию CT-снимков", async () =>
                        {
                            if (shadowSessionCts is not null) { status.Text = "Серия уже выполняется."; return; }
                            var domain = reconDomainInput.Text.Trim();
                            if (string.IsNullOrWhiteSpace(domain)) { status.Text = "Введите точный домен из области операции."; return; }
                            var consent = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Запустить серию CT-запросов?", Content = $"Для {domain} будут отправлены до четырёх запросов crt.sh с интервалом 15 минут. Сервер проверит доступ при каждом запросе и сохранит снимки. Серия остановится при выходе из раздела, закрытии окна или ошибке.", PrimaryButtonText = "Начать серию", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot }.ShowAsync();
                            if (consent != ContentDialogResult.Primary || shadowSessionCts is not null) return;
                            using var session = new CancellationTokenSource();
                            shadowSessionCts = session;
                            var observations = new List<string>();
                            try
                            {
                                for (var i = 0; i < 4; i++)
                                {
                                    session.Token.ThrowIfCancellationRequested();
                                    var result = await account.RecordBlackOperationsShadowCertificateAsync(operation.Id, new BlackOperationsShadowCertificateRequest(domain, true), session.Token);
                                    session.Token.ThrowIfCancellationRequested();
                                    var change = result.TryGetProperty("changeKind", out var kind) ? kind.GetString() : "unknown";
                                    var hash = result.TryGetProperty("contentHash", out var hashNode) ? hashNode.GetString() : "";
                                    var observed = result.GetProperty("observedAt").GetDateTimeOffset().ToUniversalTime();
                                    observations.Add($"{i + 1}/4 · {observed:u} · {change}\nSHA-256: {hash}");
                                    shadowOutput.Text = $"Серия CT · {domain}\n" + string.Join("\n\n", observations);
                                    if (i < 3) await Task.Delay(TimeSpan.FromMinutes(15), session.Token);
                                }
                                status.Text = "Серия CT-снимков завершена.";
                            }
                            catch (OperationCanceledException) when (session.IsCancellationRequested) { status.Text = "Серия CT остановлена."; }
                            catch (Exception ex) { shadowOutput.Text = "Серия остановлена: " + Explain(ex); }
                            finally { if (ReferenceEquals(shadowSessionCts, session)) shadowSessionCts = null; }
                        }));
                        row.Children.Add(Button("Остановить серию CT", () => { shadowSessionCts?.Cancel(); }));
                        row.Children.Add(Button("Снять и сохранить CT-снимок (ASTAT SHADOW)", async () =>
                        {
                            var domain = reconDomainInput.Text.Trim();
                            if (string.IsNullOrWhiteSpace(domain)) { status.Text = "Введите точный домен из области операции."; return; }
                            var consent = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Отправить запрос к Certificate Transparency?", Content = $"ASTAT SHADOW отправит запрос crt.sh для {domain}. Сервер сохранит ограниченный список публичных сертификатных записей, время и SHA-256 для сравнения со следующим снимком. Продолжая, вы подтверждаете внешний запрос в рамках разрешённой области операции. CT не подтверждает доступность или владение доменом. Автоматический мониторинг не выполняется.", PrimaryButtonText = "Отправить и сохранить CT-снимок", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot }.ShowAsync();
                            if (consent != ContentDialogResult.Primary) return;
                            try
                            {
                                var result = await account.RecordBlackOperationsShadowCertificateAsync(operation.Id, new BlackOperationsShadowCertificateRequest(domain, true));
                                var change = result.TryGetProperty("changeKind", out var kind) ? kind.GetString() : "unknown";
                                var hash = result.TryGetProperty("contentHash", out var hashNode) ? hashNode.GetString() : "";
                                var total = result.TryGetProperty("total", out var totalNode) && totalNode.TryGetInt32(out var count) ? count : 0;
                                var notificationCreated = result.TryGetProperty("notificationCreated", out var notificationNode) && notificationNode.ValueKind == JsonValueKind.True;
                                shadowOutput.Text = $"{domain} · Certificate Transparency · {change switch { "baseline" => "первичный снимок", "unchanged" => "без изменений", "changed" => "обнаружено изменение", _ => change }}\nПубличных записей: {total}\nSHA-256: {hash}\nИсточник: crt.sh. CT не подтверждает доступность или владение доменом; только снимок по запросу.";
                                status.Text = change == "changed" ? notificationCreated ? "Изменение CT сохранено; уведомления созданы для подходящих участников операции." : "Изменение CT сохранено; подходящих получателей уведомления не было." : "CT-снимок сохранён в историю операции.";
                            }
                            catch (Exception ex) { shadowOutput.Text = "CT-снимок не создан: " + Explain(ex); }
                        }));
                        row.Children.Add(Button("История ASTAT SHADOW", async () =>
                        {
                            try
                            {
                                var domain = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Домен (необязательно)", MaxLength = 253 };
                                var type = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Тип записи" };
                                foreach (var value in new[] { "Все", "A", "AAAA", "CNAME", "MX", "NS", "TXT", "CT" }) type.Items.Add(value);
                                type.SelectedIndex = 0;
                                var filter = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Фильтр истории SHADOW", Content = new StackPanel { Spacing = 8, Children = { domain, type } }, PrimaryButtonText = "Загрузить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                                if (await filter.ShowAsync() != ContentDialogResult.Primary) return;
                                var history = await account.GetFilteredBlackOperationsShadowHistoryAsync(operation.Id, domain.Text.Trim(), type.SelectedIndex == 0 ? null : type.SelectedItem as string);
                                static string FormatShadowRecord(string recordType, string record)
                                {
                                    if (recordType != "CT") return record;
                                    try
                                    {
                                        using var document = JsonDocument.Parse(record);
                                        var root = document.RootElement;
                                        string Field(string name) => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "—";
                                        var names = root.TryGetProperty("names", out var array) && array.ValueKind == JsonValueKind.Array
                                            ? string.Join(", ", array.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString())) : "—";
                                        return $"CT {Field("id")} · {Field("issuer")} · до {Field("notAfter")} · {names}";
                                    }
                                    catch (JsonException) { return record; }
                                }
                                string FormatSnapshot(JsonElement item)
                                {
                                    var snapshotDomain = item.TryGetProperty("domain", out var d) ? d.GetString() : "?";
                                    var snapshotType = item.TryGetProperty("type", out var t) ? t.GetString() : "?";
                                    var change = item.TryGetProperty("changeKind", out var c) ? c.GetString() : "?";
                                    var time = item.TryGetProperty("observedAt", out var at) && at.TryGetDateTimeOffset(out var when) ? when.ToLocalTime().ToString("g") : "время неизвестно";
                                    var hash = item.TryGetProperty("contentHash", out var h) ? h.GetString() : "";
                                    var records = item.TryGetProperty("records", out var r) && r.ValueKind == JsonValueKind.Array
                                        ? string.Join("\n", r.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => FormatShadowRecord(snapshotType ?? "", x.GetString() ?? "")))
                                        : "записей нет";
                                    var dnsStatus = item.TryGetProperty("dnsStatus", out var ds) && ds.ValueKind == JsonValueKind.Number ? $" · DNS RCODE {ds.GetInt32()}" : "";
                                    return $"{time} · {snapshotDomain} · {snapshotType} · {change}{dnsStatus}\n{records}\nSHA-256: {hash}";
                                }
                                var filterDomain = domain.Text.Trim();
                                var filterType = type.SelectedIndex == 0 ? null : type.SelectedItem as string;
                                shadowOutput.Text = history.Count == 0 ? "История ASTAT SHADOW пока пуста." : string.Join("\n\n", history.Select(FormatSnapshot));
                                var offset = history.Count;
                                var more = Button("Загрузить ещё снимки SHADOW", async () =>
                                {
                                    try
                                    {
                                        var next = await account.GetFilteredBlackOperationsShadowHistoryAsync(operation.Id, filterDomain, filterType, offset);
                                        if (next.Count > 0) shadowOutput.Text += "\n\n" + string.Join("\n\n", next.Select(FormatSnapshot));
                                        offset += next.Count;
                                        if (next.Count < 100 || offset >= 100000) status.Text = "История SHADOW загружена полностью.";
                                    }
                                    catch (Exception ex) { status.Text = "Не удалось загрузить снимки: " + Explain(ex); }
                                });
                                if (history.Count == 100) row.Children.Add(more);
                            }
                            catch (Exception ex) { shadowOutput.Text = "Историю загрузить не удалось: " + Explain(ex); }
                        }));
                        row.Children.Add(Button("Проверить сроки сертификатов CT", async () =>
                        {
                            try
                            {
                                var domain = reconDomainInput.Text.Trim();
                                if (domain.Length == 0) { status.Text = "Введите домен для поиска сохранённых CT-снимков."; return; }
                                var snapshots = await account.GetFilteredBlackOperationsShadowHistoryAsync(operation.Id, domain, "CT");
                                if (snapshots.Count == 0) { shadowOutput.Text = "Сохранённых CT-снимков нет."; return; }
                                var snapshot = snapshots[0];
                                var records = snapshot.GetProperty("records").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
                                var hash = snapshot.GetProperty("contentHash").GetString() ?? "";
                                if (!ShadowSnapshotComparison.VerifyCertificateHash(records, hash))
                                { shadowOutput.Text = "Хеш CT-снимка не подтверждён. Оценка остановлена."; return; }
                                var dates = ShadowSnapshotComparison.AssessCertificateDates(records, DateTimeOffset.UtcNow, TimeSpan.FromDays(30));
                                var lines = dates.OrderBy(d => d.NotAfterUtc ?? DateTimeOffset.MaxValue).Select(d =>
                                    $"{d.Id ?? "?"} · {d.Issuer ?? "?"} · {d.NotAfterUtc?.ToString("u") ?? "нет даты"} · {d.State switch { "expired" => "срок истёк", "expiring" => "до 30 дней", "valid" => "более 30 дней", _ => "неизвестно" }}");
                                shadowOutput.Text = $"CT · {domain} · снимок {snapshot.GetProperty("observedAt").GetDateTimeOffset():u}\nSHA-256 подтверждён\n" +
                                    string.Join("\n", lines) + "\nПубликация CT не подтверждает установку сертификата на сервере.";
                                if (snapshot.TryGetProperty("id", out var idNode) && idNode.TryGetInt64(out var snapshotId) &&
                                    dates.Any(d => d.State is "expired" or "expiring"))
                                {
                                    var lead = ShadowSnapshotComparison.CreateCertificateLead(domain, snapshotId,
                                        snapshot.GetProperty("observedAt").GetDateTimeOffset(), hash, records, DateTimeOffset.UtcNow);
                                    var confirm = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Передать оценку в операцию?",
                                        Content = lead.Summary, PrimaryButtonText = "Отправить на проверку", CloseButtonText = "Закрыть",
                                        DefaultButton = ContentDialogButton.Close, XamlRoot = Content.XamlRoot }.ShowAsync();
                                    if (confirm == ContentDialogResult.Primary)
                                    {
                                        await account.SubmitBlackOperationsMaterialAsync(operation.Id, lead);
                                        status.Text = "Зацепка SHADOW отправлена на независимую проверку.";
                                        await LoadOperations();
                                    }
                                }
                            }
                            catch (Exception ex) { shadowOutput.Text = "Не удалось оценить сроки CT: " + Explain(ex); }
                        }));
                        row.Children.Add(Button("Сравнить снимки SHADOW", async () =>
                        {
                            try
                            {
                                var history = new List<JsonElement>();
                                for (var offset = 0; offset < 1000; offset += 100)
                                {
                                    var page = await account.GetFilteredBlackOperationsShadowHistoryAsync(operation.Id, null, null, offset);
                                    history.AddRange(page);
                                    if (page.Count < 100) break;
                                }
                                var snapshots = history.Where(h => h.TryGetProperty("domain", out _) && h.TryGetProperty("type", out _) &&
                                    h.TryGetProperty("contentHash", out _) && h.TryGetProperty("records", out var r) && r.ValueKind == JsonValueKind.Array).ToArray();
                                if (snapshots.Length < 2) { shadowOutput.Text = "Для сравнения нужны два сохранённых снимка."; return; }
                                string Field(JsonElement h, string key) => h.GetProperty(key).GetString() ?? "";
                                var before = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Первый снимок" };
                                var after = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Второй снимок" };
                                foreach (var snapshot in snapshots)
                                {
                                    var label = $"{Field(snapshot, "domain")} · {Field(snapshot, "type")} · {snapshot.GetProperty("observedAt").GetDateTimeOffset().ToLocalTime():g}";
                                    before.Items.Add(new ComboBoxItem { Content = label, Tag = snapshot });
                                    after.Items.Add(new ComboBoxItem { Content = label, Tag = snapshot });
                                }
                                before.SelectedIndex = 1; after.SelectedIndex = 0;
                                var panel = new StackPanel { Spacing = 8 }; panel.Children.Add(before); panel.Children.Add(after);
                                var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Сравнение сохранённых снимков", Content = panel,
                                    PrimaryButtonText = "Сравнить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                                if (await dialog.ShowAsync() != ContentDialogResult.Primary ||
                                    before.SelectedItem is not ComboBoxItem { Tag: JsonElement first } ||
                                    after.SelectedItem is not ComboBoxItem { Tag: JsonElement second }) return;
                                IEnumerable<string> Records(JsonElement h) => h.GetProperty("records").EnumerateArray().Select(r => r.GetString() ?? "");
                                static int? DnsStatus(JsonElement snapshot) =>
                                    snapshot.TryGetProperty("dnsStatus", out var value) && value.ValueKind == JsonValueKind.Number &&
                                    value.TryGetInt32(out var code) ? code : null;
                                bool HashVerified(JsonElement snapshot) => Field(snapshot, "type") == "CT" || DnsStatus(snapshot).HasValue;
                                foreach (var snapshot in new[] { first, second })
                                {
                                    if (Field(snapshot, "type") == "CT" &&
                                        !ShadowSnapshotComparison.VerifyCertificateHash(Records(snapshot), Field(snapshot, "contentHash")))
                                        throw new InvalidDataException("Хеш CT-снимка не соответствует сохранённым данным.");
                                    var code = DnsStatus(snapshot);
                                    if (Field(snapshot, "type") != "CT" && code.HasValue &&
                                        !ShadowSnapshotComparison.VerifyDnsHash(code.Value, Records(snapshot), Field(snapshot, "contentHash")))
                                        throw new InvalidDataException("Хеш DNS-снимка не соответствует сохранённым данным.");
                                }
                                var beforeDnsStatus = DnsStatus(first);
                                var afterDnsStatus = DnsStatus(second);
                                var diff = ShadowSnapshotComparison.Compare(Field(first, "domain"), Field(first, "type"), Field(first, "contentHash"), Records(first),
                                    Field(second, "domain"), Field(second, "type"), Field(second, "contentHash"), Records(second), beforeDnsStatus, afterDnsStatus);
                                var verificationDescription = $"\nПроверка хеша: первый — {(HashVerified(first) ? "подтверждён" : "недоступна")}, второй — {(HashVerified(second) ? "подтверждён" : "недоступна")}.";
                                var dnsDescription = Field(first, "type") == "CT" ? "" :
                                    "\n" + ShadowSnapshotComparison.DescribeDnsStatus(beforeDnsStatus, afterDnsStatus);
                                shadowOutput.Text = $"Хеши {(diff.HashEqual ? "совпадают" : "различаются")}\nДобавлено ({diff.Added.Count})\n{string.Join("\n", diff.Added)}\nУдалено ({diff.Removed.Count})\n{string.Join("\n", diff.Removed)}{dnsDescription}{verificationDescription}";
                                var exportPanel = new StackPanel { Spacing = 8 };
                                exportPanel.Children.Add(new TextBlock { Text = "Экспорт содержит домен, тип, время, хеши и различия выбранных снимков.", TextWrapping = TextWrapping.Wrap });
                                var exportChoice = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Сравнение готово",
                                    Content = exportPanel, PrimaryButtonText = "Экспорт JSON",
                                    SecondaryButtonText = !diff.HashEqual && (Field(first, "type") == "CT" || beforeDnsStatus.HasValue && afterDnsStatus.HasValue) ? "Передать в операцию" : "",
                                    CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
                                if (exportChoice == ContentDialogResult.Secondary)
                                {
                                    var lead = Field(first, "type") == "CT"
                                        ? ShadowSnapshotComparison.CreateCertificateChangeLead(Field(first, "domain"),
                                            first.GetProperty("id").GetInt64(), second.GetProperty("id").GetInt64(),
                                            first.GetProperty("observedAt").GetDateTimeOffset(), second.GetProperty("observedAt").GetDateTimeOffset(),
                                            Field(first, "contentHash"), Field(second, "contentHash"), Records(first).ToArray(), Records(second).ToArray())
                                        : ShadowSnapshotComparison.CreateDnsChangeLead(Field(first, "domain"), Field(first, "type"),
                                            first.GetProperty("id").GetInt64(), second.GetProperty("id").GetInt64(),
                                            first.GetProperty("observedAt").GetDateTimeOffset(), second.GetProperty("observedAt").GetDateTimeOffset(),
                                            Field(first, "contentHash"), Field(second, "contentHash"), beforeDnsStatus!.Value, afterDnsStatus!.Value,
                                            Records(first).ToArray(), Records(second).ToArray());
                                    var confirm = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Передать изменение SHADOW на проверку?",
                                        Content = lead.Summary, PrimaryButtonText = "Отправить", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Close,
                                        XamlRoot = Content.XamlRoot }.ShowAsync();
                                    if (confirm == ContentDialogResult.Primary)
                                    {
                                        await account.SubmitBlackOperationsMaterialAsync(operation.Id, lead);
                                        status.Text = "Зацепка SHADOW отправлена на независимую проверку.";
                                        await LoadOperations();
                                    }
                                }
                                if (exportChoice == ContentDialogResult.Primary)
                                {
                                    var json = ShadowSnapshotComparison.ExportJson(Field(first, "domain"), Field(first, "type"),
                                        Field(first, "contentHash"), Field(second, "contentHash"),
                                        first.GetProperty("observedAt").GetDateTimeOffset(), second.GetProperty("observedAt").GetDateTimeOffset(), diff,
                                        first.TryGetProperty("dnsStatus", out var firstStatus) && firstStatus.ValueKind == JsonValueKind.Number ? firstStatus.GetInt32() : null,
                                        second.TryGetProperty("dnsStatus", out var secondStatus) && secondStatus.ValueKind == JsonValueKind.Number ? secondStatus.GetInt32() : null, HashVerified(first), HashVerified(second));
                                    var picker = new FileSavePicker { SuggestedFileName = "astatradon-shadow-comparison" };
                                    picker.FileTypeChoices.Add("JSON", [".json"]);
                                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                    var file = await picker.PickSaveFileAsync();
                                    if (file is not null) await FileIO.WriteTextAsync(file, json);
                                }
                            }
                            catch (Exception ex) { shadowOutput.Text = "Сравнение недоступно: " + Explain(ex); }
                        }));
                        var scopedIocProvider = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Внешний источник", MinWidth = 160 };
                        scopedIocProvider.Items.Add(new ComboBoxItem { Content = "ThreatFox · IOC / malware", Tag = "ThreatFox" });
                        scopedIocProvider.Items.Add(new ComboBoxItem { Content = "URLhaus · URL / SHA-256", Tag = "URLhaus" });
                        scopedIocProvider.Items.Add(new ComboBoxItem { Content = "VirusTotal · SHA-256", Tag = "VirusTotal" });
                        scopedIocProvider.SelectedIndex = 0;
                        var scopedIocInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "IOC из точного scope операции", PlaceholderText = "IP, домен, URL или хеш", MaxLength = 2048, MinWidth = 280 };
                        var scopedIocConsent = new CheckBox { Content = "Я подтверждаю отправку IOC выбранному внешнему источнику для точного поиска", Foreground = Brush(UiTokens.TextSecondary), IsChecked = false };
                        var scopedIocOutput = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
                        (JsonElement Result, string Ioc, string Provider)? lastScopedIocResult = null;
                        var saveScopedIocButton = Button("Сохранить сводку как материал", async () =>
                        {
                            if (lastScopedIocResult is not { } lookupRecord) { status.Text = "Сначала выполните поиск IOC."; return; }
                            var (result, ioc, provider) = lookupRecord;
                            var currentProvider = scopedIocProvider.SelectedItem is ComboBoxItem providerItem ? providerItem.Tag as string ?? "ThreatFox" : "ThreatFox";
                            if (ioc != scopedIocInput.Text.Trim() || provider != currentProvider)
                            { status.Text = "Параметры изменились. Повторите поиск IOC."; return; }
                            var count = result.TryGetProperty("results", out var resultRows) && resultRows.ValueKind == JsonValueKind.Array ? resultRows.GetArrayLength() : result.TryGetProperty("queryStatus", out var queryStatus) && queryStatus.GetString() is "ok" or "online" || result.TryGetProperty("state", out var providerState) && providerState.GetString() == "ready" ? 1 : 0;
                            var when = result.TryGetProperty("updatedAt", out var observed) && observed.TryGetDateTimeOffset(out var observedAt) ? observedAt.ToString("O") : result.TryGetProperty("observedAt", out var sourceObserved) && sourceObserved.TryGetDateTimeOffset(out var sourceObservedAt) ? sourceObservedAt.ToString("O") : DateTimeOffset.UtcNow.ToString("O");
                            var digest = System.Text.RegularExpressions.Regex.IsMatch(ioc, "^[a-fA-F0-9]{64}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant) ? ioc.ToLowerInvariant() : null;
                            try
                            {
                                await account.SubmitBlackOperationsMaterialAsync(operation.Id, new BlackOperationsMaterialCreateRequest(
                                    $"{provider} IOC lookup · {ioc}", provider, $"{provider} exact IOC lookup · {when}",
                                    $"{provider} returned {count} matching record(s) for the exact in-scope IOC. This is an external-source report and has not been independently verified.",
                                    2, "hypothesis", digest));
                                status.Text = "Сводка добавлена в материалы операции как гипотеза; независимая проверка не заявляется.";
                                await LoadOperations();
                            }
                            catch (Exception ex) { status.Text = "Не удалось сохранить сводку: " + Explain(ex); }
                        });
                        saveScopedIocButton.Visibility = Visibility.Collapsed;
                        var iocGeneration = 0;
                        void ResetScopedIoc()
                        {
                            iocGeneration++;
                            lastScopedIocResult = null;
                            scopedIocConsent.IsChecked = false;
                            saveScopedIocButton.Visibility = Visibility.Collapsed;
                            scopedIocOutput.Text = "";
                        }
                        scopedIocInput.TextChanged += (_, _) => ResetScopedIoc();
                        scopedIocProvider.SelectionChanged += (_, _) => ResetScopedIoc();
                        row.Children.Add(scopedIocProvider);
                        row.Children.Add(scopedIocInput);
                        row.Children.Add(scopedIocConsent);
                        row.Children.Add(Button("Проверить IOC через выбранный источник в scope", async () =>
                        {
                            var ioc = scopedIocInput.Text.Trim();
                            var provider = scopedIocProvider.SelectedItem is ComboBoxItem providerItem ? providerItem.Tag as string ?? "ThreatFox" : "ThreatFox";
                            if (ioc.Length < 3 || (provider == "ThreatFox" && ioc.Length > 255) || (provider == "URLhaus" && ioc.Length > 2048) || (provider == "VirusTotal" && !System.Text.RegularExpressions.Regex.IsMatch(ioc, "^[a-fA-F0-9]{64}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant))) { status.Text = provider == "VirusTotal" ? "Для VirusTotal введите точный SHA-256 из разрешённой области." : provider == "ThreatFox" ? "Введите IOC длиной от 3 до 255 символов." : "Введите URL или SHA-256 длиной от 3 до 2048 символов."; return; }
                            if (scopedIocConsent.IsChecked != true) { status.Text = $"Подтвердите отправку IOC внешнему источнику {provider}."; return; }
                            var generation = ++iocGeneration;
                            lastScopedIocResult = null;
                            saveScopedIocButton.Visibility = Visibility.Collapsed;
                            try
                            {
                                var lookup = provider switch
                                {
                                    "VirusTotal" => await account.LookupBlackOperationsVirusTotalAsync(operation.Id, ioc),
                                    "URLhaus" => await account.LookupBlackOperationsUrlhausAsync(operation.Id, ioc),
                                    _ => await account.LookupBlackOperationsThreatFoxAsync(operation.Id, ioc)
                                };
                                if (generation != iocGeneration) return;
                                lastScopedIocResult = (lookup, ioc, provider);
                                scopedIocConsent.IsChecked = false;
                                string IocField(string key, string fallback) => lookup.TryGetProperty(key, out var field) && field.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(field.GetString()) ? field.GetString()! : fallback;
                                var rows = lookup.TryGetProperty("results", out var resultRows) && resultRows.ValueKind == JsonValueKind.Array ? resultRows.EnumerateArray().Take(30).ToArray() : Array.Empty<JsonElement>();
                                var urlhausTags = lookup.TryGetProperty("tags", out var urlhausTagNodes) && urlhausTagNodes.ValueKind == JsonValueKind.Array ? string.Join(", ", urlhausTagNodes.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Take(20).Select(x => x.GetString())) : "none reported";
                                var lines = provider == "ThreatFox" ? rows.Select(item =>
                                {
                                    var malware = item.TryGetProperty("malware", out var malwareNode) ? malwareNode.GetString() : null;
                                    var type = item.TryGetProperty("threatType", out var threatNode) ? threatNode.GetString() : null;
                                    var confidence = item.TryGetProperty("confidence", out var confidenceNode) && confidenceNode.TryGetInt32(out var score) ? $" · confidence {score}%" : "";
                                    var firstSeen = item.TryGetProperty("firstSeen", out var firstNode) ? firstNode.GetString() : null;
                                    return $"• {type ?? "IOC"} · {malware ?? "malware label unavailable"}{confidence}{(string.IsNullOrWhiteSpace(firstSeen) ? "" : " · first seen " + firstSeen)}";
                                }).ToArray() : provider == "VirusTotal" ? new[]
                                {
                                    $"Type: {IocField("typeDescription", "not reported")} · provider reputation: {(lookup.TryGetProperty("reputation", out var reputation) && reputation.TryGetInt32(out var rep) ? rep.ToString(System.Globalization.CultureInfo.InvariantCulture) : "not reported")}",
                                    lookup.TryGetProperty("analysisStats", out var stats) && stats.ValueKind == JsonValueKind.Object
                                        ? "Last analysis counts: " + string.Join(", ", stats.EnumerateObject().Select(x => $"{x.Name}={x.Value}"))
                                        : "Last analysis counts: not reported"
                                } : new[]
                                {
                                    $"• {IocField("threat", "Threat info unavailable")} · {IocField("urlStatus", "status unavailable")} · {IocField("host", "host unavailable")}",
                                    $"Added: {IocField("dateAdded", "not provided")} · payload SHA-256: {IocField("payloadHash", "not provided")}",
                                    $"Tags: {urlhausTags}"
                                };
                                var resultCount = provider == "ThreatFox" ? rows.Length : provider == "VirusTotal" ? lookup.TryGetProperty("state", out var vtState) && vtState.GetString() == "ready" ? 1 : 0 : lookup.TryGetProperty("queryStatus", out var qStatus) && qStatus.GetString() is "ok" or "online" ? 1 : 0;
                                var sourceTime = lookup.TryGetProperty("updatedAt", out var timeNode) && timeNode.TryGetDateTimeOffset(out var updated) ? updated.ToLocalTime().ToString("g") : lookup.TryGetProperty("observedAt", out var observedNode) && observedNode.TryGetDateTimeOffset(out var observedAt) ? observedAt.ToLocalTime().ToString("g") : "сейчас";
                                scopedIocOutput.Text = $"{provider} · {ioc} · совпадений: {resultCount} · {sourceTime}\n" + (resultCount == 0 ? "Источник не вернул совпадений. Это не доказывает отсутствие угрозы." : string.Join("\n", lines)) + "\nВнешние сведения не подтверждают attribution и требуют независимой проверки.";
                                saveScopedIocButton.Visibility = Visibility.Visible;
                                status.Text = $"Пассивный поиск {provider} выполнен и записан в аудит операции.";
                            }
                            catch (Exception ex) { if (generation != iocGeneration) return; lastScopedIocResult = null; scopedIocConsent.IsChecked = false; saveScopedIocButton.Visibility = Visibility.Collapsed; scopedIocOutput.Text = "Поиск отклонён или источник недоступен: " + Explain(ex); }
                        }));
                        row.Children.Add(scopedIocOutput);
                        row.Children.Add(saveScopedIocButton);
                        row.Children.Add(Button("Проверить DNS в scope", async () =>
                        {
                            var scopedDomain = reconDomainInput.Text.Trim();
                            if (reconTypeInput.SelectedItem is not ComboBoxItem selectedDnsType || selectedDnsType.Tag is not string dnsType || string.IsNullOrWhiteSpace(scopedDomain)) { status.Text = "Введите домен и выберите тип DNS."; return; }
                            lastScopedDnsLookup = null;
                            saveScopedDnsButton.Visibility = Visibility.Collapsed;
                            try
                            {
                                var lookup = await account.LookupBlackOperationsScopedDnsAsync(operation.Id, scopedDomain, dnsType);
                                lastScopedDnsLookup = (lookup, scopedDomain, dnsType);
                                var values = lookup.TryGetProperty("answers", out var answerValues) && answerValues.ValueKind == JsonValueKind.Array
                                    ? string.Join("\n", answerValues.EnumerateArray().Select(answer => answer.TryGetProperty("data", out var data) ? data.GetString() ?? "(пусто)" : "(пусто)"))
                                    : "Записей нет.";
                                var source = lookup.TryGetProperty("source", out var sourceNode) ? sourceNode.GetString() : "публичный DNS";
                                var time = lookup.TryGetProperty("updatedAt", out var timeNode) && timeNode.TryGetDateTimeOffset(out var observedAt) ? observedAt.ToLocalTime().ToString("g") : "сейчас";
                                reconOutput.Text = $"{scopedDomain} · {dnsType}\n{values}\nИсточник: {source} · время: {time}";
                                if (lookup.TryGetProperty("answers", out var importableAnswers) && importableAnswers.ValueKind == JsonValueKind.Array && importableAnswers.GetArrayLength() > 0)
                                    saveScopedDnsButton.Visibility = Visibility.Visible;
                                status.Text = "Пассивный DNS-запрос выполнен и записан в аудит операции.";
                            }
                            catch (Exception ex) { reconOutput.Text = "Проверка отклонена или недоступна: " + Explain(ex); }
                        }));
                        row.Children.Add(Button("Проверить RDAP домена в scope", async () =>
                        {
                            var scopedDomain = reconDomainInput.Text.Trim();
                            if (string.IsNullOrWhiteSpace(scopedDomain)) { status.Text = "Введите домен из точной разрешённой области операции."; return; }
                            try
                            {
                                var lookup = await account.LookupBlackOperationsScopedDomainRdapAsync(operation.Id, scopedDomain);
                                var nameservers = lookup.TryGetProperty("nameservers", out var ns) && ns.ValueKind == JsonValueKind.Array ? string.Join(", ", ns.EnumerateArray().Select(x => x.GetString()).Where(x => !string.IsNullOrWhiteSpace(x))) : "не опубликованы";
                                var states = lookup.TryGetProperty("status", out var stateNodes) && stateNodes.ValueKind == JsonValueKind.Array ? string.Join(", ", stateNodes.EnumerateArray().Select(x => x.GetString()).Where(x => !string.IsNullOrWhiteSpace(x))) : "не опубликованы";
                                var source = lookup.TryGetProperty("source", out var sourceNode) ? sourceNode.GetString() : "IANA / RDAP";
                                var time = lookup.TryGetProperty("updatedAt", out var timeNode) && timeNode.TryGetDateTimeOffset(out var observedAt) ? observedAt.ToLocalTime().ToString("g") : "сейчас";
                                reconOutput.Text = $"RDAP · {scopedDomain}\nСтатус: {states}\nNS: {nameservers}\nИсточник: {source} · время: {time}\nРегистрационные данные не устанавливают личность оператора.";
                                status.Text = "Пассивная RDAP-проверка выполнена и записана в аудит операции.";
                            }
                            catch (Exception ex) { reconOutput.Text = "Проверка отклонена или недоступна: " + Explain(ex); }
                        }));
                        var ctImportSelector = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Выбрать публичную CT запись для ручного инвентаря", PlaceholderText = "Сначала выполните поиск", MinWidth = 340, IsEnabled = false };
                        var ctImportSources = new Dictionary<ComboBoxItem, (string Name, string CertificateId, string ObservedAt, string ScopeDomain)>();
                        row.Children.Add(Button("Проверить записи Certificate Transparency в scope", async () =>
                        {
                            var scopedDomain = reconDomainInput.Text.Trim();
                            if (string.IsNullOrWhiteSpace(scopedDomain)) { status.Text = "Введите домен из точной разрешённой области операции."; return; }
                            ctImportSelector.Items.Clear();
                            ctImportSources.Clear();
                            ctImportSelector.IsEnabled = false;
                            try
                            {
                                var lookup = await account.LookupBlackOperationsScopedCertificatesAsync(operation.Id, scopedDomain);
                                var seenCtNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                if (lookup.TryGetProperty("results", out var importResultNodes) && importResultNodes.ValueKind == JsonValueKind.Array)
                                {
                                    foreach (var item in importResultNodes.EnumerateArray())
                                    {
                                        var certificateId = item.TryGetProperty("id", out var certificateIdNode) ? certificateIdNode.GetString() ?? "" : "";
                                        var loggedAt = item.TryGetProperty("loggedAt", out var loggedAtNode) ? loggedAtNode.GetString() ?? "" : "";
                                        if (!item.TryGetProperty("names", out var importNameNodes) || importNameNodes.ValueKind != JsonValueKind.Array) continue;
                                        foreach (var importNameNode in importNameNodes.EnumerateArray())
                                        {
                                            var name = importNameNode.GetString()?.Trim().TrimEnd('.').ToLowerInvariant();
                                            if (string.IsNullOrWhiteSpace(name) || !seenCtNames.Add(name) || ctImportSources.Count >= 100) continue;
                                            var option = new ComboBoxItem { Content = $"{name} · {loggedAt}", RequestedTheme = ElementTheme.Dark };
                                            ctImportSources[option] = (name, certificateId, loggedAt, scopedDomain);
                                            ctImportSelector.Items.Add(option);
                                        }
                                    }
                                }
                                ctImportSelector.IsEnabled = ctImportSelector.Items.Count > 0;
                                var records = lookup.TryGetProperty("results", out var resultNodes) && resultNodes.ValueKind == JsonValueKind.Array
                                    ? string.Join("\n", resultNodes.EnumerateArray().Take(20).Select(item =>
                                    {
                                        var names = item.TryGetProperty("names", out var nameNodes) && nameNodes.ValueKind == JsonValueKind.Array ? string.Join(", ", nameNodes.EnumerateArray().Select(x => x.GetString())) : "";
                                        var logged = item.TryGetProperty("loggedAt", out var loggedNode) ? loggedNode.GetString() : "";
                                        return $"{logged} · {names}";
                                    })) : "Записи не найдены.";
                                var source = lookup.TryGetProperty("source", out var sourceNode) ? sourceNode.GetString() : "crt.sh";
                                var note = lookup.TryGetProperty("note", out var noteNode) ? noteNode.GetString() : "Запись CT не подтверждает текущее состояние или владение доменом.";
                                reconOutput.Text = $"Certificate Transparency · {scopedDomain}\n{records}\nИсточник: {source}\n{note}";
                                status.Text = "Пассивная проверка Certificate Transparency выполнена и записана в аудит операции.";
                            }
                            catch (Exception ex) { reconOutput.Text = "Проверка отклонена или недоступна: " + Explain(ex); }
                        }));
                        row.Children.Add(ctImportSelector);
                        row.Children.Add(Button("Сохранить выбранное имя в инвентарь", async () =>
                        {
                            if (ctImportSelector.SelectedItem is not ComboBoxItem selected || !ctImportSources.TryGetValue(selected, out var selectedCt))
                            {
                                status.Text = "Выберите имя из результата Certificate Transparency.";
                                return;
                            }
                            var sourceReference = selectedCt.CertificateId.Length is > 0 and <= 32 && selectedCt.CertificateId.All(char.IsAsciiDigit)
                                ? $"https://crt.sh/?id={selectedCt.CertificateId}"
                                : "https://crt.sh/";
                            var details = $"Имя опубликовано в записи Certificate Transparency от {selectedCt.ObservedAt}. Это подтверждает только наличие имени в публичной записи CT и не подтверждает текущую доступность, владение или личность оператора.";
                            try
                            {
                                await account.AddBlackOperationsSurfaceAssetAsync(operation.Id, new BlackOperationsSurfaceAssetCreateRequest("domain", selectedCt.Name, details, selectedCt.ScopeDomain, "lead", 2, sourceReference));
                                status.Text = "Выбранное имя сохранено как lead с источником CT; владельцем или работающим хостом оно не считается.";
                                await LoadOperations();
                            }
                            catch (Exception ex) { status.Text = "Не удалось сохранить имя: " + Explain(ex); }
                        }));
                        var reconIpInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Точный публичный IP из разрешённой области", PlaceholderText = "IP, точно указанный в scope", MaxLength = 64, MinWidth = 280 };
                        row.Children.Add(reconIpInput);
                        row.Children.Add(Button("Проверить маршрут и ASN в scope", async () =>
                        {
                            var scopedIp = reconIpInput.Text.Trim();
                            if (string.IsNullOrWhiteSpace(scopedIp)) { status.Text = "Введите публичный IP из точной разрешённой области операции."; return; }
                            try
                            {
                                var lookup = await account.LookupBlackOperationsScopedRipeIpAsync(operation.Id, scopedIp);
                                var prefix = lookup.TryGetProperty("prefix", out var prefixNode) ? prefixNode.GetString() ?? "не опубликован" : "не опубликован";
                                var asns = lookup.TryGetProperty("announcingAsns", out var asnNodes) && asnNodes.ValueKind == JsonValueKind.Array
                                    ? string.Join("\n", asnNodes.EnumerateArray().Select(x => $"AS{(x.TryGetProperty("number", out var number) ? number.ToString() : "?")} · {(x.TryGetProperty("holder", out var holder) ? holder.GetString() : "не опубликован")}"))
                                    : "Объявляющие ASN не опубликованы.";
                                var source = lookup.TryGetProperty("source", out var sourceNode) ? sourceNode.GetString() : "RIPEstat";
                                var time = lookup.TryGetProperty("observedAt", out var timeNode) && timeNode.TryGetDateTimeOffset(out var observedAt) ? observedAt.ToLocalTime().ToString("g") : "сейчас";
                                reconOutput.Text = $"IP · {scopedIp}\nПрефикс: {prefix}\nASN:\n{asns}\nИсточник: {source} · время: {time}\nСетевой маршрут не является геолокацией или атрибуцией.";
                                status.Text = "Пассивная проверка RIPEstat выполнена и записана в аудит операции.";
                            }
                            catch (Exception ex) { reconOutput.Text = "Проверка отклонена или недоступна: " + Explain(ex); }
                        }));
                        row.Children.Add(Button("Проверить PTR для IP из scope", async () =>
                        {
                            var scopedIp = reconIpInput.Text.Trim();
                            if (string.IsNullOrWhiteSpace(scopedIp)) { status.Text = "Введите публичный IP, точно указанный в scope операции."; return; }
                            try
                            {
                                var lookup = await account.LookupBlackOperationsScopedPtrAsync(operation.Id, scopedIp);
                                var answers = lookup.TryGetProperty("answers", out var answerNodes) && answerNodes.ValueKind == JsonValueKind.Array
                                    ? string.Join("\n", answerNodes.EnumerateArray().Select(x => $"{(x.TryGetProperty("name", out var name) ? name.GetString() : "не опубликовано")} · TTL {(x.TryGetProperty("ttl", out var ttl) ? ttl.ToString() : "?")}"))
                                    : "PTR записи не опубликованы.";
                                var source = lookup.TryGetProperty("source", out var sourceNode) ? sourceNode.GetString() : "Cloudflare DNS over HTTPS · PTR";
                                var note = lookup.TryGetProperty("note", out var noteNode) ? noteNode.GetString() : "PTR не подтверждает текущий сервис или владельца.";
                                reconOutput.Text = $"PTR · {scopedIp}\n{answers}\nИсточник: {source}\n{note}";
                                status.Text = "Пассивный PTR lookup выполнен для точного IP из scope и записан в аудит операции.";
                            }
                            catch (Exception ex) { reconOutput.Text = "PTR lookup отклонён или недоступен: " + Explain(ex); }
                        }));
                        row.Children.Add(reconOutput);
                    }
                }
                catch (Exception ex) { row.Children.Add(new TextBlock { Text = "Инвентарь поверхности недоступен: " + Explain(ex), Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap }); }
                var taskRows = new StackPanel { Spacing = 4 };
                try
                {
                    var tasks = new List<JsonElement>();
                    bool tasksMayBeIncomplete = true;
                    // Bound work for the interactive graph. A full final page may have more results.
                    while (tasksMayBeIncomplete && tasks.Count < 1000)
                    {
                        var page = await account.GetBlackOperationsTaskPageAsync(operation.Id, tasks.Count);
                        var existingIds = tasks.Select(t => t.GetProperty("id").GetGuid()).ToHashSet();
                        var unique = page.Where(t => existingIds.Add(t.GetProperty("id").GetGuid())).ToArray();
                        tasks.AddRange(unique);
                        tasksMayBeIncomplete = page.Count == 200;
                        if (unique.Length != page.Count)
                        {
                            tasksMayBeIncomplete = true;
                            break;
                        }
                    }
                    if (tasksMayBeIncomplete)
                        taskRows.Children.Add(new TextBlock { Text = "Загружена неполная выборка задач. Готовность и цепочки могут быть неполными. Обновите список для повторной загрузки.", Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap });
                    if (tasks.Count == 0) taskRows.Children.Add(new TextBlock { Text = "Задач пока нет.", Foreground = Brush(UiTokens.MutedText) });
                    else
                    {
                        Guid? TaskGraphId(JsonElement task) => task.TryGetProperty("id", out var id) && id.TryGetGuid(out var parsed) ? parsed : null;
                        string TaskGraphText(JsonElement task, string key) => task.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                        var candidates = tasks.Where(task => TaskGraphId(task) is not null).ToArray();
                        var byId = candidates.ToDictionary(task => TaskGraphId(task)!.Value);
                        var neighbors = byId.Keys.ToDictionary(id => id, _ => new List<Guid>());
                        foreach (var (id, task) in byId)
                            if (task.TryGetProperty("dependsOn", out var parents) && parents.ValueKind == JsonValueKind.Array)
                                foreach (var parent in parents.EnumerateArray())
                                    if (parent.TryGetGuid(out var parentId) && neighbors.ContainsKey(parentId))
                                    { neighbors[id].Add(parentId); neighbors[parentId].Add(id); }
                        IEnumerable<JsonElement> Nearby(Guid? focus)
                        {
                            if (focus is not Guid root || !byId.ContainsKey(root)) return candidates;
                            var ordered = new List<JsonElement>();
                            var seen = new HashSet<Guid> { root };
                            var queue = new Queue<Guid>();
                            queue.Enqueue(root);
                            while (queue.TryDequeue(out var current))
                            {
                                ordered.Add(byId[current]);
                                foreach (var next in neighbors[current])
                                    if (seen.Add(next)) queue.Enqueue(next);
                            }
                            return ordered.Concat(candidates.Where(task => !seen.Contains(TaskGraphId(task)!.Value)));
                        }
                        var graphPanel = new StackPanel { Spacing = 4 };
                        var graphFocus = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Центр графа задач" };
                        graphFocus.Items.Add(new ComboBoxItem { Content = "Общий обзор" });
                        foreach (var task in candidates)
                            graphFocus.Items.Add(new ComboBoxItem { Content = TaskGraphText(task, "title"), Tag = TaskGraphId(task)!.Value });
                        graphFocus.SelectedIndex = 0;
                        taskRows.Children.Add(graphFocus);
                        taskRows.Children.Add(graphPanel);
                        var analysisTasks = candidates.Select(task => new WorkflowTask(TaskGraphId(task)!.Value,
                            TaskGraphText(task, "status"),
                            task.TryGetProperty("dependsOn", out var parents) && parents.ValueKind == JsonValueKind.Array
                                ? parents.EnumerateArray().Where(v => v.TryGetGuid(out _)).Select(v => v.GetGuid()).ToArray() : [],
                            task.TryGetProperty("requiresIndependentReview", out var review) && review.ValueKind == JsonValueKind.True,
                            TaskGraphText(task, "reviewDecision"))).ToArray();
                        var analysis = OperationWorkflowAnalysis.Analyze(analysisTasks);
                        var stateById = analysis.Tasks.ToDictionary(t => t.Id);
                        var chainIds = analysis.LongestChain.ToHashSet();
                        var readyCount = analysis.Tasks.Count(t => t.Ready);
                        void RenderWorkflowGraph(Guid? focus)
                        {
                        graphPanel.Children.Clear();

                        graphPanel.Children.Add(new TextBlock
                        {
                            Text = tasksMayBeIncomplete ? "Граф рассчитан по неполной выборке. Готовность требует проверки сервером." : analysis.HasCycle ? "Обнаружен цикл зависимостей. Готовность задач не определена." :
                                $"Готовы к работе · {readyCount} из {analysis.Tasks.Count}. Самая длинная цепочка · {analysis.LongestChain.Count} задач.",
                            Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap
                        });
                        graphPanel.Children.Add(new TextBlock
                        {
                            Text = "Цепочка · " + string.Join(" → ", analysis.LongestChain.Select(id => TaskGraphText(byId[id], "title"))),
                            Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap
                        });
                        var graphTasks = Nearby(focus).Take(60).ToArray();
                        var graphIds = graphTasks.Select(task => TaskGraphId(task)!.Value).ToHashSet();
                        var dependencies = graphTasks.ToDictionary(task => TaskGraphId(task)!.Value, task => task.TryGetProperty("dependsOn", out var deps) && deps.ValueKind == JsonValueKind.Array
                            ? deps.EnumerateArray().Where(value => value.TryGetGuid(out _)).Select(value => value.GetGuid()).ToArray() : Array.Empty<Guid>());
                        var levels = new Dictionary<Guid, int>();
                        for (var pass = 0; pass < graphTasks.Length; pass++)
                        {
                            var progressed = false;
                            foreach (var id in graphIds)
                            {
                                if (levels.ContainsKey(id)) continue;
                                var prerequisites = dependencies[id].Where(graphIds.Contains).ToArray();
                                if (prerequisites.Any(parent => !levels.ContainsKey(parent))) continue;
                                levels[id] = prerequisites.Length == 0 ? 0 : prerequisites.Max(parent => levels[parent]) + 1;
                                progressed = true;
                            }
                            if (!progressed) break;
                        }
                        var unresolved = graphIds.Where(id => !levels.ContainsKey(id)).ToArray();
                        foreach (var id in unresolved) levels[id] = levels.Count == 0 ? 0 : levels.Values.Max() + 1;
                        const double graphNodeWidth = 176, graphNodeHeight = 58, graphColumn = 206, graphRow = 76;
                        var positions = new Dictionary<Guid, (double X, double Y)>();
                        foreach (var group in graphTasks.GroupBy(task => levels[TaskGraphId(task)!.Value]))
                        {
                            var index = 0;
                            foreach (var task in group) positions[TaskGraphId(task)!.Value] = (16 + group.Key * graphColumn, 16 + index++ * graphRow);
                        }
                        var workflowGraph = new Canvas { Width = Math.Max(240, positions.Values.Select(p => p.X + graphNodeWidth + 16).DefaultIfEmpty(240).Max()), Height = Math.Max(100, positions.Values.Select(p => p.Y + graphNodeHeight + 16).DefaultIfEmpty(100).Max()), Background = Brush(UiTokens.ContextSurface) };
                        foreach (var (id, parents) in dependencies)
                        foreach (var parent in parents)
                        {
                            if (!positions.TryGetValue(parent, out var start) || !positions.TryGetValue(id, out var end)) continue;
                            workflowGraph.Children.Add(new Line { X1 = start.X + graphNodeWidth, Y1 = start.Y + graphNodeHeight / 2, X2 = end.X, Y2 = end.Y + graphNodeHeight / 2, Stroke = Brush(UiTokens.Accent), StrokeThickness = 2 });
                        }
                        var graphDetail = new TextBlock { Text = "Выберите задачу для просмотра зависимостей.", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
                        foreach (var task in graphTasks)
                        {
                            var id = TaskGraphId(task)!.Value;
                            var position = positions[id];
                            var node = new Microsoft.UI.Xaml.Controls.Button { Width = graphNodeWidth, Height = graphNodeHeight, Content = new TextBlock { Text = TaskGraphText(task, "title"), TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.CharacterEllipsis }, BorderBrush = Brush(chainIds.Contains(id) ? UiTokens.Accent : UiTokens.CardBorder), BorderThickness = new Thickness(chainIds.Contains(id) ? 2 : 1) };
                            node.Click += (_, _) =>
                            {
                                var parentNames = graphTasks.Where(parent => dependencies[id].Contains(TaskGraphId(parent)!.Value)).Select(parent => TaskGraphText(parent, "title"));
                                var childNames = graphTasks.Where(child => dependencies[TaskGraphId(child)!.Value].Contains(id)).Select(child => TaskGraphText(child, "title"));
                                var state = stateById[id];
                                var impact = $"Незавершённых последующих задач · {OperationWorkflowAnalysis.CountDownstream(analysisTasks, id)}\n";
                                var blockers = state.Blocking.Select(parent => byId.TryGetValue(parent, out var item) ? TaskGraphText(item, "title") : parent.ToString());
                                graphDetail.Text = impact + (tasksMayBeIncomplete ? "Выборка неполна · готовность не подтверждена сервером.\n" : "") + $"Готовность · {(state.Ready ? "готова" : "не готова к началу")}\nБлокирующие задачи · {string.Join(", ", blockers.DefaultIfEmpty("нет"))}\n" +
                                    $"{TaskGraphText(task, "title")} · {TaskGraphText(task, "status")}\nПредпосылки в графе · {string.Join(", ", parentNames.DefaultIfEmpty("нет"))}\nСледующие задачи в графе · {string.Join(", ", childNames.DefaultIfEmpty("нет"))}";
                            };
                            Canvas.SetLeft(node, position.X); Canvas.SetTop(node, position.Y); workflowGraph.Children.Add(node);
                        }
                        graphPanel.Children.Add(new TextBlock { Text = "Operation Workflow · зависимости задач", Foreground = Brush(UiTokens.Accent) });
                        graphPanel.Children.Add(new ScrollViewer { Content = workflowGraph, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 420 });
                        graphPanel.Children.Add(graphDetail);
                        if (tasks.Count > 60 || unresolved.Length > 0) graphPanel.Children.Add(new TextBlock { Text = "Граф ограничен 60 задачами. Выберите центр для просмотра ближайших зависимостей.", Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap });
                        }
                        graphFocus.SelectionChanged += (_, _) => RenderWorkflowGraph((graphFocus.SelectedItem as ComboBoxItem)?.Tag is Guid id ? id : null);
                        RenderWorkflowGraph(null);
                    }
                    var deadlineOrder = new CheckBox { Content = "Показывать сначала ближайшие сроки", IsChecked = false };
                    var taskList = new StackPanel { Spacing = 4 };
                    taskRows.Children.Add(deadlineOrder);
                    taskRows.Children.Add(taskList);
                    var nowForDeadlines = DateTimeOffset.UtcNow;
                    string ReadTaskStatus(JsonElement item) => item.TryGetProperty("status", out var state) ? state.GetString() ?? "open" : "open";
                    DateTimeOffset? ReadTaskDue(JsonElement item) => item.TryGetProperty("dueAt", out var due) && due.ValueKind == JsonValueKind.String && due.TryGetDateTimeOffset(out var at) ? at : null;
                    int ReadTaskPriority(JsonElement item) => item.TryGetProperty("priority", out var priority) && priority.TryGetInt32(out var value) ? value : 2;
                    var orderedTasks = TaskDeadlineAssessment.Order(tasks, ReadTaskStatus, ReadTaskDue, ReadTaskPriority, nowForDeadlines);
                    // Each task is placed in its own panel so the order can change without rebuilding its controls.
                    var taskPanels = new Dictionary<Guid, StackPanel>();
                    deadlineOrder.Checked += (_, _) => ReorderTaskPanels(orderedTasks);
                    deadlineOrder.Unchecked += (_, _) => ReorderTaskPanels(tasks);
                    void ReorderTaskPanels(IEnumerable<JsonElement> sequence)
                    {
                        taskList.Children.Clear();
                        foreach (var item in sequence)
                            if (item.TryGetProperty("id", out var id) && id.TryGetGuid(out var key) && taskPanels.TryGetValue(key, out var panel))
                                taskList.Children.Add(panel);
                    }
                    foreach (var task in tasks)
                    {
                        var currentTaskPanel = new StackPanel { Spacing = 4 };
                        if (task.TryGetProperty("id", out var panelId) && panelId.TryGetGuid(out var panelKey)) taskPanels[panelKey] = currentTaskPanel;
                        taskList.Children.Add(currentTaskPanel);
                        var taskTitle = task.TryGetProperty("title", out var taskTitleValue) ? taskTitleValue.GetString() ?? "Задача" : "Задача";
                        var taskDescription = task.TryGetProperty("description", out var taskDescriptionValue) ? taskDescriptionValue.GetString() ?? "" : "";
                        var taskState = task.TryGetProperty("status", out var taskStateValue) ? taskStateValue.GetString() ?? "open" : "open";
                        if (task.TryGetProperty("requiresIndependentReview", out var independentReview) && independentReview.ValueKind == JsonValueKind.True)
                            currentTaskPanel.Children.Add(new TextBlock { Text = "Независимая проверка · завершает назначенный участник, который не является руководителем.", Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap });
                        var taskPriority = task.TryGetProperty("priority", out var taskPriorityValue) && taskPriorityValue.TryGetInt32(out var taskPriorityNumber) ? taskPriorityNumber : 2;
                        var assignee = task.TryGetProperty("assignee", out var assigneeValue) ? assigneeValue.GetString() ?? "" : "";
                        var dueLabel = task.TryGetProperty("dueAt", out var dueValue) && dueValue.ValueKind == JsonValueKind.String && dueValue.TryGetDateTimeOffset(out var dueAt)
                            ? $" · срок {dueAt.ToLocalTime():dd.MM.yyyy HH:mm}" : " · срок не задан";
                        var deadlineState = TaskDeadlineAssessment.Evaluate(taskState,
                            task.TryGetProperty("dueAt", out var deadlineValue) && deadlineValue.ValueKind == JsonValueKind.String &&
                            deadlineValue.TryGetDateTimeOffset(out var deadlineAt) ? deadlineAt : null, DateTimeOffset.UtcNow);
                        if (deadlineState is TaskDeadlineState.Overdue or TaskDeadlineState.DueSoon)
                            currentTaskPanel.Children.Add(new TextBlock
                            {
                                Text = deadlineState == TaskDeadlineState.Overdue ? "Срок истёк" : "Срок в ближайшие 24 часа",
                                Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap
                            });
                        currentTaskPanel.Children.Add(new TextBlock { Text = $"{taskTitle} · {taskState} · приоритет {taskPriority}{(string.IsNullOrWhiteSpace(assignee) ? "" : " · " + assignee)}{dueLabel}\n{taskDescription}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        if (task.TryGetProperty("dependsOn", out var prerequisitesValue) && prerequisitesValue.ValueKind == JsonValueKind.Array && prerequisitesValue.GetArrayLength() > 0)
                        {
                            var prerequisiteNames = prerequisitesValue.EnumerateArray().Where(x => x.TryGetGuid(out _)).Select(x => tasks.FirstOrDefault(candidate => candidate.TryGetProperty("id", out var candidateId) && candidateId.TryGetGuid(out var candidateGuid) && candidateGuid == x.GetGuid())).Select(candidate => candidate.ValueKind == JsonValueKind.Object && candidate.TryGetProperty("title", out var candidateTitle) ? candidateTitle.GetString() ?? "Задача" : "Удалённая задача");
                            currentTaskPanel.Children.Add(new TextBlock { Text = "Предпосылки: " + string.Join(", ", prerequisiteNames), Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                        }
                        var canUpdateTask = task.TryGetProperty("canUpdateStatus", out var canUpdateTaskValue) && canUpdateTaskValue.ValueKind == JsonValueKind.True;
                        var canAssignTask = task.TryGetProperty("canAssign", out var canAssignTaskValue) && canAssignTaskValue.ValueKind == JsonValueKind.True;
                        if (canAssignTask && task.TryGetProperty("id", out var assignTaskIdValue) && assignTaskIdValue.TryGetGuid(out var assignTaskId))
                        {
                            if (taskState == "open")
                            {
                                var dependencySelector = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Предпосылка: задача должна быть завершена первой", MinWidth = 260 };
                                var existingDependencyIds = prerequisitesValue.ValueKind == JsonValueKind.Array ? prerequisitesValue.EnumerateArray().Where(x => x.TryGetGuid(out _)).Select(x => x.GetGuid()).ToHashSet() : new HashSet<Guid>();
                                foreach (var candidate in tasks)
                                {
                                    if (!candidate.TryGetProperty("id", out var candidateIdValue) || !candidateIdValue.TryGetGuid(out var candidateId) || candidateId == assignTaskId || existingDependencyIds.Contains(candidateId)) continue;
                                    var candidateLabel = candidate.TryGetProperty("title", out var candidateTitleValue) ? candidateTitleValue.GetString() ?? "Задача" : "Задача";
                                    dependencySelector.Items.Add(new ComboBoxItem { Content = candidateLabel, Tag = candidateId });
                                }
                                var dependencyReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Причина, минимум 8 символов", MaxLength = 500 };
                                foreach (var existingId in existingDependencyIds)
                                {
                                    var existingTask = tasks.FirstOrDefault(t => t.TryGetProperty("id", out var id) && id.TryGetGuid(out var parsed) && parsed == existingId);
                                    var existingTitle = existingTask.ValueKind == JsonValueKind.Object && existingTask.TryGetProperty("title", out var titleValue)
                                        ? titleValue.GetString() ?? existingId.ToString() : existingId.ToString();
                                    var protectedEdge = task.TryGetProperty("protectedDependencies", out var protectedValues)
                                        && protectedValues.ValueKind == JsonValueKind.Array
                                        && protectedValues.EnumerateArray().Any(v => v.TryGetGuid(out var id) && id == existingId);
                                    if (protectedEdge)
                                    {
                                        currentTaskPanel.Children.Add(new TextBlock { Text = $"Защищённая предпосылка · {existingTitle}", TextWrapping = TextWrapping.Wrap });
                                        continue;
                                    }
                                    currentTaskPanel.Children.Add(Button($"Удалить предпосылку · {existingTitle}", async () =>
                                    {
                                        var reason = await Prompt("Причина удаления предпосылки (минимум 8 символов)");
                                        if (reason is null) return;
                                        if (reason.Trim().Length < 8) { status.Text = "Укажите причину не короче 8 символов."; return; }
                                        try {
                                            await account.RemoveBlackOperationsTaskDependencyAsync(operation.Id, assignTaskId, existingId, reason.Trim());
                                            status.Text = "Предпосылка удалена, изменение записано в журнал.";
                                            await LoadOperations();
                                        } catch (Exception ex) { status.Text = "Не удалось удалить предпосылку: " + Explain(ex); }
                                    }));
                                }
                                if (dependencySelector.Items.Count > 0)
                                {
                                    currentTaskPanel.Children.Add(dependencySelector);
                                    currentTaskPanel.Children.Add(dependencyReason);
                                    currentTaskPanel.Children.Add(Button("Добавить предпосылку", async () =>
                                    {
                                        if (dependencySelector.SelectedItem is not ComboBoxItem selectedDependency || selectedDependency.Tag is not Guid prerequisiteId || dependencyReason.Text.Trim().Length < 8) { status.Text = "Выберите задачу-предпосылку и укажите причину не короче 8 символов."; return; }
                                        try { await account.AddBlackOperationsTaskDependencyAsync(operation.Id, assignTaskId, prerequisiteId, dependencyReason.Text.Trim()); status.Text = "Предпосылка добавлена; задача станет доступна после её завершения."; await LoadOperations(); }
                                        catch (Exception ex) { status.Text = "Не удалось добавить предпосылку: " + Explain(ex); }
                                    }));
                                }
                            }
                            var currentDueAt = task.TryGetProperty("dueAt", out var editableDueValue) && editableDueValue.TryGetDateTimeOffset(out var editableDue)
                                ? editableDue.ToUniversalTime().ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture) : "";
                            var dueDateEditor = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Срок UTC (пусто — очистить)", PlaceholderText = "ГГГГ-ММ-ДД ЧЧ:ММ", MaxLength = 16, Text = currentDueAt };
                            var dueDateReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина изменения срока", PlaceholderText = "Минимум 8 символов", MaxLength = 500 };
                            taskRows.Children.Add(dueDateEditor);
                            taskRows.Children.Add(dueDateReason);
                            taskRows.Children.Add(Button("Сохранить срок", async () =>
                            {
                                if (dueDateReason.Text.Trim().Length < 8) { status.Text = "Укажите причину не короче 8 символов."; return; }
                                DateTimeOffset? nextDueAt = null;
                                if (!string.IsNullOrWhiteSpace(dueDateEditor.Text))
                                {
                                    if (!DateTime.TryParseExact(dueDateEditor.Text.Trim(), "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var parsedDueAt))
                                    { status.Text = "Срок укажите в UTC формате ГГГГ-ММ-ДД ЧЧ:ММ."; return; }
                                    nextDueAt = new DateTimeOffset(parsedDueAt, TimeSpan.Zero);
                                }
                                try
                                {
                                    await account.SetBlackOperationsTaskDueDateAsync(operation.Id, assignTaskId, nextDueAt, dueDateReason.Text.Trim());
                                    status.Text = nextDueAt is null ? "Срок очищен, причина записана в истории операции." : "Срок изменён, причина записана в истории операции.";
                                    await LoadOperations();
                                }
                                catch (Exception ex) { status.Text = "Не удалось изменить срок задачи: " + Explain(ex); }
                            }));
                            var assigneeSelector = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Переназначить исполнителя", MinWidth = 220 };
                            assigneeSelector.Items.Add(new ComboBoxItem { Content = "Не назначена", Tag = null });
                            var currentAssigneeId = task.TryGetProperty("assignedTo", out var currentAssigneeValue) && currentAssigneeValue.TryGetGuid(out var parsedAssignee) ? parsedAssignee : (Guid?)null;
                            var selectedAssigneeIndex = 0;
                            foreach (var member in members)
                            {
                                if (!member.TryGetProperty("accountId", out var memberAccountValue) || !memberAccountValue.TryGetGuid(out var memberAccountId)) continue;
                                var memberName = member.TryGetProperty("userName", out var memberNameValue) ? memberNameValue.GetString() ?? "Участник" : "Участник";
                                if (currentAssigneeId == memberAccountId) selectedAssigneeIndex = assigneeSelector.Items.Count;
                                assigneeSelector.Items.Add(new ComboBoxItem { Content = memberName, Tag = memberAccountId });
                            }
                            assigneeSelector.SelectedIndex = selectedAssigneeIndex;
                            var reassignmentReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Причина, минимум 8 символов", MaxLength = 500 };
                            taskRows.Children.Add(assigneeSelector);
                            taskRows.Children.Add(reassignmentReason);
                            taskRows.Children.Add(Button("Сохранить исполнителя", async () =>
                            {
                                if (assigneeSelector.SelectedItem is not ComboBoxItem chosenAssignee || reassignmentReason.Text.Trim().Length < 8)
                                { status.Text = "Выберите исполнителя и укажите причину не короче 8 символов."; return; }
                                var newAssignee = chosenAssignee.Tag is Guid chosenId ? chosenId : (Guid?)null;
                                try
                                {
                                    await account.SetBlackOperationsTaskAssigneeAsync(operation.Id, assignTaskId, newAssignee, reassignmentReason.Text.Trim());
                                    status.Text = "Исполнитель изменён; причина записана в истории операции.";
                                    await LoadOperations();
                                }
                                catch (Exception ex) { status.Text = "Исполнителя не удалось изменить: " + Explain(ex); }
                            }));
                        }
                        if (canUpdateTask && operation.Status != "closed" && task.TryGetProperty("id", out var taskIdValue) && taskIdValue.TryGetGuid(out var taskId))
                        {
                            var taskNextStatus = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Статус задачи", MinWidth = 160 };
                            var requiresReviewDecision = task.TryGetProperty("requiresIndependentReview", out var reviewFlag) && reviewFlag.ValueKind == JsonValueKind.True;
                            var decisionPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Решение независимой проверки", Visibility = requiresReviewDecision ? Visibility.Visible : Visibility.Collapsed };
                            decisionPicker.Items.Add(new ComboBoxItem { Content = "Одобрено", Tag = "approved" });
                            decisionPicker.Items.Add(new ComboBoxItem { Content = "Отклонено", Tag = "rejected" });
                            if (requiresReviewDecision) taskRows.Children.Add(decisionPicker);
                            if (requiresReviewDecision && task.TryGetProperty("reviewDecision", out var decisionValue) && decisionValue.ValueKind == JsonValueKind.String)
                                taskRows.Children.Add(new TextBlock { Text = "Решение REVIEW · " + (decisionValue.GetString() == "approved" ? "Одобрено" : "Отклонено") });
                            var taskTransitions = taskState switch
                            {
                                "open" => new[] { ("in_progress", "В работе"), ("cancelled", "Отменена") },
                                "in_progress" => new[] { ("open", "Вернуть в очередь"), ("done", "Готово"), ("cancelled", "Отменена") },
                                "cancelled" when !requiresReviewDecision && task.TryGetProperty("canAssign", out var canRestore) && canRestore.ValueKind == JsonValueKind.True => new[] { ("open", "Восстановить") },
                                _ => Array.Empty<(string, string)>()
                            };
                            if (requiresReviewDecision)
                                taskTransitions = taskTransitions.Where(transition => transition.Item1 != "cancelled").ToArray();
                            foreach (var transition in taskTransitions) taskNextStatus.Items.Add(new ComboBoxItem { Content = transition.Item2, Tag = transition.Item1 });
                            if (taskTransitions.Length > 0)
                            {
                                taskNextStatus.SelectedIndex = 0;
                                var taskStatusReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Причина, минимум 8 символов", MaxLength = 500 };
                                taskRows.Children.Add(taskNextStatus);
                                taskRows.Children.Add(taskStatusReason);
                                taskRows.Children.Add(Button("Обновить статус задачи", async () =>
                                {
                                    if (taskNextStatus.SelectedItem is not ComboBoxItem selectedTaskStatus || selectedTaskStatus.Tag is not string taskStatusKey || taskStatusReason.Text.Trim().Length < 8)
                                    { status.Text = "Выберите статус и укажите причину не короче 8 символов."; return; }
                                    try
                                    {
                                        var decision = requiresReviewDecision && taskStatusKey == "done" ? (decisionPicker.SelectedItem as ComboBoxItem)?.Tag as string : null;
                                        if (requiresReviewDecision && taskStatusKey == "done" && decision is null)
                                        { status.Text = "Выберите решение независимой проверки."; return; }
                                        await account.SetBlackOperationsTaskStatusAsync(operation.Id, taskId, taskStatusKey, taskStatusReason.Text.Trim(), reviewDecision: decision);
                                        status.Text = "Статус задачи обновлён и сохранён в истории операции.";
                                        await LoadOperations();
                                    }
                                    catch (Exception ex) { status.Text = "Не удалось изменить статус задачи: " + Explain(ex); }
                                }));
                            }
                        }
                    }
                }
                catch (Exception ex) { taskRows.Children.Add(new TextBlock { Text = "Задачи недоступны: " + Explain(ex), Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap }); }
                row.Children.Add(new TextBlock { Text = "Задачи операции", Foreground = Brush(UiTokens.Accent), FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
                row.Children.Add(taskRows);
                if (operation.MemberRole == "lead" && operation.Status != "closed")
                {
                    var taskTitle = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Новая задача", PlaceholderText = "Например: проверить артефакт", MaxLength = 160 };
                    var taskDescription = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Описание и ожидаемый результат", MaxLength = 2000, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 55 };
                    var taskDueAt = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Срок (необязательно, UTC)", PlaceholderText = "ГГГГ-ММ-ДД ЧЧ:ММ", MaxLength = 16 };
                    var taskPriority = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Приоритет задачи", MinWidth = 160 };
                    foreach (var taskPriorityOption in new[] { (1, "Высокий"), (2, "Обычный"), (3, "Низкий") }) taskPriority.Items.Add(new ComboBoxItem { Content = taskPriorityOption.Item2, Tag = taskPriorityOption.Item1 });
                    taskPriority.SelectedIndex = 1;
                    var taskAssignee = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ответственный", MinWidth = 220 };
                    taskAssignee.Items.Add(new ComboBoxItem { Content = "Не назначена", Tag = null });
                    foreach (var member in members)
                    {
                        if (!member.TryGetProperty("accountId", out var memberAccountValue) || !memberAccountValue.TryGetGuid(out var memberAccountId)) continue;
                        var memberName = member.TryGetProperty("userName", out var memberNameValue) ? memberNameValue.GetString() ?? "Участник" : "Участник";
                        taskAssignee.Items.Add(new ComboBoxItem { Content = memberName, Tag = memberAccountId });
                    }
                    taskAssignee.SelectedIndex = 0;
                    row.Children.Add(Button("Добавить последовательность приёма материала", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "evidence_intake_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 4) throw new InvalidDataException("Сервер вернул неполный список шагов шаблона.");
                            status.Text = "Добавлена последовательность из четырёх шагов с зависимостями и записью в историю операции.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось добавить последовательность: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Добавить разбор версии и CVE", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "vulnerability_triage_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 5) throw new InvalidDataException("Сервер вернул неполную последовательность проверки CVE.");
                            status.Text = "Добавлена последовательность из пяти задач для проверки области, CPE, применимости CVE, источников риска и независимого вывода.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось добавить последовательность проверки CVE: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Добавить разбор DNS-наблюдения", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "dns_observation_triage_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 4) throw new InvalidDataException("Сервер вернул неполную последовательность разбора DNS-наблюдения.");
                            status.Text = "Добавлена последовательность из четырёх задач: область, фиксация ответа, пассивная сверка и независимое решение.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось добавить разбор DNS-наблюдения: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Подготовить план реагирования", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "incident_response_planning_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 4) throw new InvalidDataException("Сервер вернул неполную последовательность плана реагирования.");
                            status.Text = "Добавлена последовательность из четырёх задач: полномочия, фиксация сведений, план сдерживания и восстановления, независимое одобрение. Автоматические действия не выполняются.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось подготовить план реагирования: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Подготовить NEMESIS · координация реагирования", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "nemesis_response_coordination_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 5) throw new InvalidDataException("Сервер вернул неполную последовательность NEMESIS.");
                            status.Text = "Добавлена аудируемая последовательность NEMESIS из пяти задач. Решения выполняет уполномоченный человек; автоматическая изоляция, блокировка и отправка не выполняются.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось подготовить NEMESIS: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Создать свой процесс задач…", async () =>
                    {
                        try
                        {
                            var draft = new List<AstatRadon.Core.Tools.CustomWorkflowStep>
                            {
                                new("Проверить источники", "Зафиксировать источник и ограничения.", 1, [], false),
                                new("Независимая проверка", "Проверить выводы и основание операции.", 2, [0], true)
                            };
                            int selected = 0;
                            var panel = new StackPanel { Spacing = 8 };
                            var stepPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Шаг" };
                            var title = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Название", MaxLength = 160 };
                            var description = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Описание", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MaxLength = 2000, MinHeight = 75 };
                            var priority = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Приоритет" };
                            foreach (var label in new[] { "Высокий", "Средний", "Низкий" }) priority.Items.Add(label);
                            var review = new CheckBox { Content = "Требуется независимая проверка" };
                            var dependencies = new StackPanel { Spacing = 3 };
                            var checks = new List<(int Index, CheckBox Box)>();
                            var message = new TextBlock { TextWrapping = TextWrapping.Wrap };
                            bool loading = false;
                            void SaveStep()
                            {
                                if (loading) return;
                                draft[selected] = new(title.Text, description.Text, priority.SelectedIndex + 1,
                                    checks.Where(c => c.Box.IsChecked == true).Select(c => c.Index).ToArray(), review.IsChecked == true);
                            }
                            void LoadStep(int index)
                            {
                                loading = true;
                                selected = index;
                                var step = draft[index];
                                title.Text = step.Title ?? "";
                                description.Text = step.Description ?? "";
                                priority.SelectedIndex = step.Priority - 1;
                                review.IsChecked = step.RequiresIndependentReview;
                                dependencies.Children.Clear();
                                checks.Clear();
                                for (int j = 0; j < index; j++)
                                {
                                    var box = new CheckBox { Content = $"{j + 1}. {draft[j].Title}", IsChecked = step.DependsOn?.Contains(j) == true };
                                    checks.Add((j, box));
                                    dependencies.Children.Add(box);
                                }
                                if (index == 0) dependencies.Children.Add(new TextBlock { Text = "Первый шаг не имеет предпосылок." });
                                loading = false;
                            }
                            void RefreshPicker()
                            {
                                loading = true;
                                stepPicker.Items.Clear();
                                for (int j = 0; j < draft.Count; j++) stepPicker.Items.Add($"{j + 1}. {draft[j].Title}");
                                stepPicker.SelectedIndex = selected;
                                loading = false;
                                LoadStep(selected);
                            }
                            RefreshPicker();
                            stepPicker.SelectionChanged += (_, _) =>
                            {
                                if (loading || stepPicker.SelectedIndex < 0 || stepPicker.SelectedIndex == selected) return;
                                var next = stepPicker.SelectedIndex;
                                SaveStep();
                                LoadStep(next);
                            };
                            panel.Children.Add(stepPicker);
                            panel.Children.Add(title);
                            panel.Children.Add(description);
                            panel.Children.Add(priority);
                            panel.Children.Add(review);
                            panel.Children.Add(new TextBlock { Text = "Предыдущие шаги, необходимые для этого шага" });
                            panel.Children.Add(dependencies);
                            panel.Children.Add(Button("Добавить шаг", () =>
                            {
                                if (draft.Count >= 20) { message.Text = "Максимум 20 шагов."; return; }
                                SaveStep();
                                draft.Add(new("Новый шаг", "Укажите описание шага.", 2, [draft.Count - 1], false));
                                selected = draft.Count - 1;
                                RefreshPicker();
                            }));
                            panel.Children.Add(Button("Удалить выбранный шаг", () =>
                            {
                                if (draft.Count <= 2) { message.Text = "Нужно минимум два шага."; return; }
                                int removed = selected;
                                draft.RemoveAt(removed);
                                for (int j = 0; j < draft.Count; j++)
                                    draft[j] = draft[j] with { DependsOn = (draft[j].DependsOn ?? []).Where(x => x != removed).Select(x => x > removed ? x - 1 : x).ToArray() };
                                selected = Math.Min(removed, draft.Count - 1);
                                RefreshPicker();
                                message.Text = "Шаг удалён. Проверьте оставшиеся зависимости.";
                            }));
                            panel.Children.Add(Button("Проверить процесс", () =>
                            {
                                SaveStep();
                                var errors = AstatRadon.Core.Tools.CustomWorkflowDefinition.Validate(draft);
                                message.Text = errors.Count > 0 ? string.Join("\n", errors) :
                                    $"Проверка пройдена · шагов {draft.Count} · независимых проверок {draft.Count(t => t.RequiresIndependentReview)} · связей {draft.Sum(t => t.DependsOn?.Length ?? 0)}.";
                            }));
                            panel.Children.Add(Button("Сохранить черновик JSON", async () =>
                            {
                                try
                                {
                                    SaveStep();
                                    if (!AstatRadon.Core.Tools.CustomWorkflowDefinition.IsValid(draft))
                                    { message.Text = "Перед сохранением заполните все шаги."; return; }
                                    var picker = new FileSavePicker { SuggestedFileName = "astat-operation-workflow" };
                                    picker.FileTypeChoices.Add("JSON", [".json"]);
                                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                    var file = await picker.PickSaveFileAsync();
                                    if (file is null) return;
                                    await FileIO.WriteTextAsync(file, JsonSerializer.Serialize(draft, new JsonSerializerOptions { WriteIndented = true }));
                                    message.Text = "Черновик сохранён локально.";
                                }
                                catch (Exception ex) { message.Text = "Не удалось сохранить: " + Explain(ex); }
                            }));
                            panel.Children.Add(Button("Загрузить черновик JSON", async () =>
                            {
                                try
                                {
                                    var picker = new FileOpenPicker();
                                    picker.FileTypeFilter.Add(".json");
                                    InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                                    var file = await picker.PickSingleFileAsync();
                                    if (file is null) return;
                                    using var stream = await file.OpenStreamForReadAsync();
                                    using var buffer = new MemoryStream();
                                    var chunk = new byte[4096];
                                    int count;
                                    while ((count = await stream.ReadAsync(chunk.AsMemory())) > 0)
                                    {
                                        if (buffer.Length + count > 100000) throw new InvalidDataException("Файл слишком большой.");
                                        buffer.Write(chunk, 0, count);
                                    }
                                    var loaded = JsonSerializer.Deserialize<AstatRadon.Core.Tools.CustomWorkflowStep[]>(buffer.ToArray(),
                                        new JsonSerializerOptions { MaxDepth = 16 });
                                    if (!AstatRadon.Core.Tools.CustomWorkflowDefinition.IsValid(loaded))
                                        throw new InvalidDataException("Некорректные шаги или зависимости.");
                                    draft.Clear();
                                    draft.AddRange(loaded!);
                                    selected = 0;
                                    RefreshPicker();
                                    message.Text = "Черновик загружен. Проверьте шаги перед созданием процесса.";
                                }
                                catch (Exception ex) { message.Text = "Не удалось загрузить: " + Explain(ex); }
                            }));
                            panel.Children.Add(message);
                            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Пользовательский Operation Workflow",
                                Content = new ScrollViewer { Content = panel, MaxHeight = 480 },
                                PrimaryButtonText = "Создать", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
                            dialog.PrimaryButtonClick += (_, args) =>
                            {
                                SaveStep();
                                var errors = AstatRadon.Core.Tools.CustomWorkflowDefinition.Validate(draft);
                                if (errors.Count > 0)
                                {
                                    message.Text = string.Join("\n", errors);
                                    args.Cancel = true;
                                }
                            };
                            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
                            var steps = draft.ToArray();
                            await account.CreateCustomWorkflowAsync(operation.Id, steps!);
                            status.Text = "Процесс создан. Задачи и защищённые зависимости записаны в аудит.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось создать процесс: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Связать этапы подразделений", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "division_handoff_v1");
                            var count = created.TryGetProperty("tasks", out var tasks) && tasks.ValueKind == JsonValueKind.Array ? tasks.GetArrayLength() : 0;
                            if (count != 7) throw new InvalidDataException("Сервер вернул неполную последовательность подразделений.");
                            status.Text = "Созданы семь зависимых задач от разведки до отчёта. Решения и проверки выполняют ответственные участники.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось создать процесс подразделений: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Подготовить форензик-сбор", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "forensic_acquisition_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 5) throw new InvalidDataException("Сервер вернул неполную последовательность форензик-сбора.");
                            status.Text = "Добавлена последовательность из пяти задач: полномочия, исходное состояние, копия и SHA-256, передача, независимая проверка. Сбор с устройств не выполняется.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось подготовить форензик-сбор: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Подготовить статический разбор образца", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "malware_static_triage_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 5) throw new InvalidDataException("Сервер вернул неполную последовательность статического анализа.");
                            status.Text = "Добавлена последовательность из пяти задач для безопасного статического разбора. Образец не запускается и не отправляется внешним сервисам.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось подготовить статический разбор: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Подготовить пакет передачи CERT/провайдеру", async () =>
                    {
                        try
                        {
                            var created = await account.CreateBlackOperationsTaskTemplateAsync(operation.Id, "responsible_handoff_v1");
                            var count = created.TryGetProperty("tasks", out var createdTasks) && createdTasks.ValueKind == JsonValueKind.Array ? createdTasks.GetArrayLength() : 0;
                            if (count != 5) throw new InvalidDataException("Сервер вернул неполную последовательность подготовки передачи.");
                            status.Text = "Добавлена последовательность из пяти задач для подготовки проверяемого пакета. Внешняя отправка и экспорт не выполняются.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось подготовить пакет передачи: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("Сохранить tabletop-результат в операцию", async () =>
                    {
                        try
                        {
                            var findings = tabletopFindings.Select(item => item.SelectedItem is ComboBoxItem selected && selected.Tag is RedTeamTabletopFinding value ? value : RedTeamTabletopFinding.NotReviewed).ToArray();
                            var assessment = RedTeamTabletopSimulator.Assess(hydraDefinition.Steps, findings);
                            var detailLines = hydraDefinition.Steps.Select((step, index) => $"{step.TechniqueId} · {step.TechniqueName}: {findings[index]}");
                            var description = $"Синтетическое локальное tabletop-обсуждение «{hydraDefinition.Name}»; реальная телеметрия не проверялась. " +
                                $"Отмечено: {assessment.Observed}; не подтверждено: {assessment.NotObserved}; вне области: {assessment.OutOfScope}; не оценено: {assessment.NotReviewed}.\n" +
                                string.Join("\n", detailLines);
                            await account.CreateBlackOperationsTaskAsync(operation.Id, new BlackOperationsTaskCreateRequest("Разобрать результаты tabletop ATT&CK", description, 2));
                            status.Text = "Сводка сохранена как задача операции и добавлена в аудит. Это ручные отметки, не результат технической проверки.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось сохранить tabletop-результат в операцию: " + Explain(ex); }
                    }));
                    row.Children.Add(taskTitle);
                    row.Children.Add(taskDescription);
                    row.Children.Add(taskDueAt);
                    row.Children.Add(taskPriority);
                    row.Children.Add(taskAssignee);
                    row.Children.Add(Button("Создать задачу", async () =>
                    {
                        if (taskTitle.Text.Trim().Length < 3 || taskDescription.Text.Trim().Length < 8) { status.Text = "Укажите название и описание задачи."; return; }
                        if (taskPriority.SelectedItem is not ComboBoxItem selectedPriority || selectedPriority.Tag is not int priorityValue) { status.Text = "Выберите приоритет задачи."; return; }
                        DateTimeOffset? dueAt = null;
                        if (!string.IsNullOrWhiteSpace(taskDueAt.Text))
                        {
                            if (!DateTime.TryParseExact(taskDueAt.Text.Trim(), "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var parsedDueAt))
                            { status.Text = "Срок укажите в UTC формате ГГГГ-ММ-ДД ЧЧ:ММ."; return; }
                            dueAt = new DateTimeOffset(parsedDueAt, TimeSpan.Zero);
                        }
                        var assignedTo = taskAssignee.SelectedItem is ComboBoxItem selectedAssignee && selectedAssignee.Tag is Guid assigneeId ? assigneeId : (Guid?)null;
                        try
                        {
                            await account.CreateBlackOperationsTaskAsync(operation.Id, new BlackOperationsTaskCreateRequest(taskTitle.Text.Trim(), taskDescription.Text.Trim(), priorityValue, assignedTo, dueAt));
                            status.Text = "Задача создана и записана в историю операции.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Не удалось создать задачу: " + Explain(ex); }
                    }));
                }
                if (operation.MemberRole == "lead" && operation.Status != "closed")
                {
                    var memberId = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "ASTAT ID или UUID участника BLACK OPS", PlaceholderText = "Например: #000000000000123", MaxLength = 80 };
                    var memberRole = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Роль в операции", MinWidth = 180 };
                    memberRole.Items.Add(new ComboBoxItem { Content = "Аналитик", Tag = "analyst" });
                    memberRole.Items.Add(new ComboBoxItem { Content = "Специалист", Tag = "specialist" });
                    memberRole.SelectedIndex = 0;
                    var memberReason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Причина назначения", PlaceholderText = "Минимум 8 символов для журнала", MaxLength = 500 };
                    row.Children.Add(memberId);
                    row.Children.Add(memberRole);
                    row.Children.Add(memberReason);
                    row.Children.Add(Button("Назначить участника", async () =>
                    {
                        if (string.IsNullOrWhiteSpace(memberId.Text.Trim())) { status.Text = "Введите ASTAT ID или UUID аккаунта."; return; }
                        if (memberRole.SelectedItem is not ComboBoxItem selectedRole || selectedRole.Tag is not string roleKey) { status.Text = "Выберите роль участника."; return; }
                        try
                        {
                            await account.AssignBlackOperationsMemberAsync(operation.Id, memberId.Text.Trim(), roleKey, memberReason.Text.Trim());
                            status.Text = "Участник добавлен; запись сохранена в журнале операции.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Участника не удалось назначить: " + Explain(ex); }
                    }));
                }
                var historyRows = new StackPanel { Spacing = 4 };
                row.Children.Add(Button("Показать историю действий", async () =>
                {
                    try
                    {
                        historyRows.Children.Clear();
                        var history = await account.GetBlackOperationsHistoryAsync(operation.Id);
                        if (history.Count == 0) historyRows.Children.Add(new TextBlock { Text = "История пока пуста.", Foreground = Brush(UiTokens.MutedText) });
                        var entries = new StackPanel { Spacing = 4 };
                        historyRows.Children.Add(entries);
                        void AddHistory(IEnumerable<JsonElement> page)
                        {
                        foreach (var item in page)
                        {
                            var action = item.TryGetProperty("action", out var a) ? a.GetString() ?? "Действие" : "Действие";
                            var detail = item.TryGetProperty("detail", out var d) ? d.GetString() ?? "" : "";
                            var actor = item.TryGetProperty("actor", out var by) ? by.GetString() ?? "" : "";
                            var when = item.TryGetProperty("createdAt", out var date) && date.TryGetDateTimeOffset(out var timestamp) ? timestamp.ToLocalTime().ToString("g") : "";
                            entries.Children.Add(new TextBlock { Text = $"{when} · {actor} · {action}\n{detail}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                        }
                        }
                        AddHistory(history);
                        if (history.Count == 200)
                        {
                            var cursor = history[^1].GetProperty("id").GetInt64();
                            var more = new Button { Content = "Загрузить предыдущие события" };
                            more.Click += async (_, _) =>
                            {
                                more.IsEnabled = false;
                                try
                                {
                                    var page = await account.GetBlackOperationsHistoryAsync(operation.Id, cursor);
                                    AddHistory(page);
                                    if (page.Count > 0) cursor = page[^1].GetProperty("id").GetInt64();
                                    more.Visibility = page.Count == 200 ? Visibility.Visible : Visibility.Collapsed;
                                }
                                catch (Exception ex) { status.Text = "История недоступна: " + Explain(ex); }
                                finally { more.IsEnabled = true; }
                            };
                            historyRows.Children.Add(more);
                        }
                    }
                    catch (Exception ex) { status.Text = "История недоступна: " + Explain(ex); }
                }));
                row.Children.Add(historyRows);
                if (operation.MemberRole == "lead" && operation.Status != "closed")
                {
                    var next = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Следующий статус операции", MinWidth = 180 };
                    var transitions = operation.Status switch
                    {
                        "draft" => new[] { ("active", "Активна"), ("closed", "Закрыта") },
                        "active" => new[] { ("paused", "На паузе"), ("closed", "Закрыта") },
                        "paused" => new[] { ("active", "Возобновить"), ("closed", "Закрыта") },
                        _ => Array.Empty<(string, string)>()
                    };
                    foreach (var transition in transitions) next.Items.Add(new ComboBoxItem { Content = transition.Item2, Tag = transition.Item1 });
                    if (next.Items.Count > 0) next.SelectedIndex = 0;
                    var reason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Причина изменения статуса", Header = "Причина для журнала", MaxLength = 500 };
                    row.Children.Add(next);
                    row.Children.Add(reason);
                    row.Children.Add(Button("Сохранить статус", async () =>
                    {
                        if (next.SelectedItem is not ComboBoxItem selected || selected.Tag is not string statusKey) { status.Text = "Выберите следующий статус."; return; }
                        try
                        {
                            await account.SetBlackOperationsStatusAsync(operation.Id, statusKey, reason.Text.Trim());
                            status.Text = "Статус изменён; действие добавлено в историю операции.";
                            await LoadOperations();
                        }
                        catch (Exception ex) { status.Text = "Статус не изменён: " + Explain(ex); }
                    }));
                }
                operationRows.Children.Add(row);
                if (requestedBlackOperationsOperation == operation.Id)
                {
                    requestedBlackOperationsOperation = null;
                    row.Loaded += (_, _) => row.StartBringIntoView();
                }
            }
        }
        body.Children.Add(Button("Создать черновик операции", async () =>
        {
            if (priority.SelectedItem is not ComboBoxItem selected || selected.Tag is not int level) { status.Text = "Выберите приоритет."; return; }
            try
            {
                var created = await account.CreateBlackOperationsAsync(new BlackOperationsCreateRequest(title.Text.Trim(), objective.Text.Trim(), scope.Text.Trim(), basis.Text.Trim(), level));
                if (!created.TryGetProperty("id", out var id)) throw new InvalidDataException("Сервер не вернул идентификатор операции.");
                title.Text = objective.Text = scope.Text = basis.Text = "";
                status.Text = $"Черновик операции {id.GetGuid():D} создан и записан в журнал.";
                await LoadOperations();
            }
            catch (Exception ex) { status.Text = "Операция не создана: " + Explain(ex); }
        }));
        body.Children.Add(Button("Обновить список операций", async () => { try { await LoadOperations(); } catch (Exception ex) { status.Text = Explain(ex); } }));

        Card("ASTAT Terminal · локальная лаборатория", "Выберите активную одобренную операцию и одну папку. Включите точный токен local-folder-sha256:<SHA-256 пути папки> в утверждённый scope операции; Desktop показывает и копирует токен после выбора. Перед каждой командой сервер проверяет UseTools, членство, активный статус и точное совпадение токена и записывает только ключ команды и токен. Путь, аргументы, содержимое и локальный вывод на сервер не отправляются. Доступны только help, pwd, ls, ограниченный UTF-8 cat и SHA-256. Shell, запуск процессов, изменение файлов, сеть и удалённые серверы недоступны. Локальный журнал результата ограничен 100 командами текущего сеанса.");
        RestrictedLabTerminal? terminal = null;
        string? terminalScopeToken = null;
        var terminalOperationPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Активная операция для серверной авторизации и аудита", PlaceholderText = "Выберите активную операцию", MinWidth = 320 };
        var terminalScope = new TextBlock { Text = "Папка лаборатории не выбрана.", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap };
        var terminalScopeTokenText = new TextBlock { Text = "После выбора папки здесь появится токен для включения в утверждённую область операции.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap };
        var terminalCommand = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "help · pwd · ls [путь] · cat файл · sha256 файл", MaxLength = 1024, MinWidth = 340 };
        var terminalOutput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 120 };
        var terminalHistory = new TextBlock { Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(terminalCommand, "Ограниченная команда локальной лаборатории");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(terminalOutput, "Вывод ASTAT Terminal");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(terminalOperationPicker, "Активная операция ASTAT Terminal");
        body.Children.Add(terminalOperationPicker);
        body.Children.Add(terminalScope);
        body.Children.Add(terminalScopeTokenText);
        body.Children.Add(terminalCommand);
        body.Children.Add(terminalOutput);
        body.Children.Add(terminalHistory);
        body.Children.Add(Button("Выбрать папку лаборатории…", async () =>
        {
            var picker = new FolderPicker();
            picker.FileTypeFilter.Add("*");
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var folder = await picker.PickSingleFolderAsync();
            if (folder is null) return;
            try
            {
                terminal = new RestrictedLabTerminal(folder.Path);
                var fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(terminal.RootDirectory)));
                terminalScopeToken = $"local-folder-sha256:{fingerprint}";
                terminalScope.Text = "Выбрана локальная папка лаборатории.";
                terminalScopeTokenText.Text = $"Добавьте в авторизованную область точный токен: {terminalScopeToken}";
                terminalOutput.Text = "Введите help, чтобы увидеть безопасные команды.";
                terminalHistory.Text = "Журнал текущего сеанса пуст.";
            }
            catch (Exception ex) { status.Text = "Папка не принята: " + ToolExecutionErrorDisplayText.Describe(ex); }
        }));
        body.Children.Add(Button("Копировать токен папки для области операции", () =>
        {
            if (terminalScopeToken is null) { status.Text = "Сначала выберите папку лаборатории."; return; }
            var data = new DataPackage();
            data.SetText(terminalScopeToken);
            Clipboard.SetContent(data);
            status.Text = "Токен папки скопирован. Добавьте его в scope операции до одобрения.";
        }));
        body.Children.Add(Button("Обновить активные операции", async () =>
        {
            try
            {
                terminalOperationPicker.Items.Clear();
                foreach (var operation in (await account.GetBlackOperationsAsync()).Where(item => item.Status == "active"))
                    terminalOperationPicker.Items.Add(new ComboBoxItem { Content = $"{operation.Title} · {operation.Id:D}", Tag = operation.Id });
                if (terminalOperationPicker.Items.Count > 0) terminalOperationPicker.SelectedIndex = 0;
                status.Text = terminalOperationPicker.Items.Count == 0 ? "Нет активных операций BLACK OPS для авторизации Terminal." : "Активные операции загружены; каждая команда потребует серверную проверку UseTools и членства.";
            }
            catch (Exception ex) { status.Text = "Операции Terminal недоступны: " + Explain(ex); }
        }));
        body.Children.Add(Button("Выполнить локальную команду", async () =>
        {
            if (terminal is null) { status.Text = "Сначала выберите папку лаборатории."; return; }
            var commandKey = terminalCommand.Text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToLowerInvariant();
            if (commandKey is "help" or "pwd" or "ls" or "cat" or "sha256")
            {
                if (terminalOperationPicker.SelectedItem is not ComboBoxItem { Tag: Guid operationId }) { status.Text = "Выберите активную операцию BLACK OPS для серверной проверки UseTools."; return; }
                try
                {
                    var fingerprint = terminalScopeToken?.Split(':', 2).LastOrDefault();
                    if (fingerprint is null) { status.Text = "Сначала выберите папку лаборатории."; return; }
                    await account.AuthorizeBlackOperationsTerminalCommandAsync(operationId, new BlackOperationsTerminalAuthorizationRequest(commandKey, fingerprint));
                }
                catch (Exception ex) { status.Text = "Сервер не авторизовал команду; локальное выполнение не запускалось: " + Explain(ex); return; }
            }
            terminalOutput.Text = terminal.Execute(terminalCommand.Text);
            terminalCommand.Text = string.Empty;
            terminalHistory.Text = string.Join(Environment.NewLine, terminal.History.TakeLast(20).Select(item =>
                $"{item.At.ToLocalTime():HH:mm:ss} · {item.Outcome} · {item.Command} · {item.OutputCharacters} знаков"));
            status.Text = "Локальная команда обработана; журнал хранится только до закрытия страницы.";
        }));
        try { await LoadOperations(); }
        catch (Exception ex) { Card("Операции недоступны", Explain(ex)); }
    }

    private async Task BuildBlackOperationsAccessAsync()
    {
        if (!vm.IsOwner)
        {
            Card("Доступ ограничен", "Управлять членством BLACK OPS может только настроенный Owner.");
            return;
        }

        Card("Членство ASTAT BLACK OPS", "Это отдельный доступ, не административная роль аккаунта. Выдача или отзыв завершит все активные сессии выбранного пользователя; его MFA должна быть включена для выдачи доступа.");
        var query = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Имя, email, ASTAT ID или UUID", MinWidth = 360 };
        var results = new StackPanel { Spacing = 8 };
        var accessRows = new StackPanel { Spacing = 6 };
        async Task LoadAccess()
        {
            accessRows.Children.Clear();
            var entries = await account.GetBlackOperationsAccessAsync();
            foreach (var entry in entries)
            {
                var name = entry.TryGetProperty("userName", out var n) ? n.GetString() ?? "Аккаунт" : "Аккаунт";
                var enabled = entry.TryGetProperty("enabled", out var e) && e.GetBoolean();
                var roleTitle = entry.TryGetProperty("role", out var role) && role.ValueKind == JsonValueKind.Object && role.TryGetProperty("title", out var title) ? title.GetString() : null;
                var mfa = entry.TryGetProperty("mfaEnabled", out var m) && m.GetBoolean();
                var reason = entry.TryGetProperty("reason", out var r) ? r.GetString() ?? "" : "";
                var changed = entry.TryGetProperty("changedAt", out var c) && c.TryGetDateTime(out var timestamp) ? timestamp.ToLocalTime().ToString("g") : "";
                var permissionSummary = entry.TryGetProperty("permissions", out var permissionValues) && permissionValues.ValueKind == JsonValueKind.Array
                    ? string.Join(", ", permissionValues.EnumerateArray().Where(value => value.ValueKind == JsonValueKind.String).Select(value => value.GetString()))
                    : "";
                accessRows.Children.Add(new TextBlock { Text = $"{name} · {(enabled ? roleTitle ?? "роль BLACK OPS" : "доступ отозван")} · MFA {(mfa ? "включена" : "не включена")} · изменено {changed}\nПолномочия: {(string.IsNullOrEmpty(permissionSummary) ? "не назначены" : permissionSummary)}\nПричина: {reason}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4) });
            }
            if (entries.Count == 0) accessRows.Children.Add(new TextBlock { Text = "Записей о членстве BLACK OPS пока нет.", Foreground = Brush(UiTokens.MutedText) });
        }
        try { await LoadAccess(); }
        catch (Exception ex) { Card("Список членства недоступен", Explain(ex)); }
        Card("Состояние доступа", "Данные поступают только из Owner-only API и не сохраняются локально.");
        body.Children.Add(accessRows);
        body.Children.Add(Button("Обновить список", async () => { try { await LoadAccess(); } catch (Exception ex) { status.Text = Explain(ex); } }));

        async Task Search()
        {
            results.Children.Clear();
            if (string.IsNullOrWhiteSpace(query.Text)) { status.Text = "Введите запрос для поиска пользователя."; return; }
            try
            {
                var users = await account.SearchUsersAsync(query.Text.Trim());
                var current = await account.GetBlackOperationsAccessAsync();
                foreach (var user in users.Where(user => user.AccountId != Guid.Empty && !user.Roles.Contains("Owner", StringComparer.Ordinal)))
                {
                    var member = current.FirstOrDefault(entry => entry.TryGetProperty("accountId", out var id) && id.GetGuid() == user.AccountId);
                    var enabled = member.ValueKind == JsonValueKind.Object && member.TryGetProperty("enabled", out var enabledValue) && enabledValue.GetBoolean();
                    var row = new StackPanel { Spacing = 6, Padding = new Thickness(12), Background = Brush(UiTokens.Card) };
                    row.Children.Add(new TextBlock { Text = $"{user.UserName} · {user.Email} · #{user.AstatId:D15}\nEmail подтверждён: {(user.EmailConfirmed ? "да" : "нет")} · BLACK OPS: {(enabled ? "активен" : "не активен")}", Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap });
                    row.Children.Add(Button(enabled ? "Отозвать доступ" : "Выдать доступ", async () =>
                    {
                        var reason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Основание, 8–500 символов", MinWidth = 420, MaxLength = 500, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 90 };
                        var details = new StackPanel { Spacing = 8 };
                        details.Children.Add(new TextBlock { Text = $"{(enabled ? "Доступ будет отозван" : "Доступ будет выдан")}. Все активные сессии аккаунта будут завершены. Укажите проверяемое основание.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) });
                        details.Children.Add(reason);
                        var confirm = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Изменить членство BLACK OPS", Content = details, PrimaryButtonText = "Продолжить", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot }.ShowAsync();
                        var trimmedReason = reason.Text.Trim();
                        if (confirm != ContentDialogResult.Primary || trimmedReason.Length is < 8 or > 500) { if (confirm == ContentDialogResult.Primary) status.Text = "Основание должно содержать от 8 до 500 символов."; return; }
                        var credentials = await PromptAdminReauthenticationAsync("Подтвердите изменение доступа BLACK OPS кодом MFA");
                        if (credentials is null) return;
                        try
                        {
                            var outcome = await account.SetBlackOperationsAccessAsync(user.AccountId, !enabled, trimmedReason, credentials.Value.Password, credentials.Value.TotpCode);
                            var revoked = outcome.TryGetProperty("revokedSessions", out var sessions) ? sessions.GetInt32() : 0;
                            status.Text = $"Членство обновлено; завершено сессий: {revoked}. Изменение записано в аудит.";
                            await LoadAccess();
                            await Search();
                        }
                        catch (Exception ex) { status.Text = "Изменение не выполнено: " + Explain(ex); }
                    }));
                    row.Children.Add(Button("История доступа", async () =>
                    {
                        try
                        {
                            var history = await account.GetBlackOperationsAccessHistoryAsync(user.AccountId);
                            foreach (var item in history)
                            {
                                var action = item.TryGetProperty("enabled", out var state) && state.GetBoolean() ? "Выдан" : "Отозван";
                                var actor = item.TryGetProperty("actor", out var by) ? by.GetString() : "Owner";
                                var why = item.TryGetProperty("reason", out var whyValue) ? whyValue.GetString() : "";
                                var when = item.TryGetProperty("createdAt", out var at) && at.TryGetDateTime(out var date) ? date.ToLocalTime().ToString("g") : "";
                                accessRows.Children.Add(new TextBlock { Text = $"{user.UserName}: {action} · {when} · {actor} · {why}", Foreground = Brush(UiTokens.TextSecondary), TextWrapping = TextWrapping.Wrap });
                            }
                            if (history.Count == 0) status.Text = "История изменений для этого аккаунта пуста.";
                        }
                        catch (Exception ex) { status.Text = "История недоступна: " + Explain(ex); }
                    }));
                    if (enabled)
                    {
                        row.Children.Add(Button("Полномочия BLACK OPS", async () =>
                        {
                            var latest = await account.GetBlackOperationsAccessAsync();
                            var entry = latest.FirstOrDefault(item => item.TryGetProperty("accountId", out var id) && id.GetGuid() == user.AccountId);
                            var existing = entry.ValueKind == JsonValueKind.Object && entry.TryGetProperty("permissions", out var values) && values.ValueKind == JsonValueKind.Array
                                ? values.EnumerateArray().Where(value => value.ValueKind == JsonValueKind.String).Select(value => value.GetString()!).ToHashSet(StringComparer.Ordinal)
                                : new HashSet<string>(StringComparer.Ordinal);
                            var permissionLabels = new (string Key, string Label)[]
                            {
                                ("ViewOperations", "Просмотр операций и истории"), ("ManageOperations", "Создание и управление операциями"),
                                ("ManageMembers", "Назначение участников"), ("ReadMaterials", "Чтение материалов"),
                                ("SubmitMaterials", "Передача материалов"), ("ReviewMaterials", "Проверка материалов"),
                                ("ReadMatrix", "Просмотр матрицы сущностей"), ("EditMatrix", "Изменение матрицы сущностей"), ("ReviewMatrix", "Независимая проверка сущностей матрицы"),
                                ("ReadSurface", "Просмотр поверхности атаки"), ("EditSurface", "Изменение поверхности атаки"),
                                ("ReadTasks", "Просмотр задач"), ("ManageTasks", "Создание и назначение задач"),
                                ("UpdateAssignedTasks", "Изменение статуса назначенной задачи"),
                                ("ManageApprovals", "Запрос и обработка согласований"), ("UseTools", "Использование инструментов"), ("Communicate", "Обмен сообщениями внутри операций")
                            };
                            var checks = permissionLabels.Select(item => new CheckBox
                            {
                                Content = item.Label, IsChecked = existing.Contains(item.Key),
                                Tag = item.Key, Foreground = Brush(UiTokens.Text),
                                Margin = new Thickness(0, 2, 0, 2)
                            }).ToArray();
                            var permissionPanel = new StackPanel { Spacing = 2, MaxHeight = 440 };
                            foreach (var check in checks) permissionPanel.Children.Add(check);
                            var reason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Основание, 8–500 символов", MaxLength = 500 };
                            var content = new StackPanel { Spacing = 8 };
                            content.Children.Add(new TextBlock { Text = "Полномочия проверяются сервером отдельно. После сохранения все сессии аккаунта завершатся; пользователь войдёт повторно.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextSecondary) });
                            content.Children.Add(permissionPanel);
                            content.Children.Add(reason);
                            var confirm = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Полномочия BLACK OPS", Content = content, PrimaryButtonText = "Сохранить", CloseButtonText = "Отмена", DefaultButton = ContentDialogButton.Primary, XamlRoot = Content.XamlRoot }.ShowAsync();
                            var trimmedReason = reason.Text.Trim();
                            if (confirm != ContentDialogResult.Primary) return;
                            if (trimmedReason.Length is < 8 or > 500) { status.Text = "Основание должно содержать от 8 до 500 символов."; return; }
                            var credentials = await PromptAdminReauthenticationAsync("Подтвердите изменение полномочий BLACK OPS кодом MFA");
                            if (credentials is null) return;
                            try
                            {
                                var selected = checks.Where(check => check.IsChecked == true).Select(check => (string)check.Tag!).ToArray();
                                var outcome = await account.SetBlackOperationsPermissionsAsync(user.AccountId, selected, trimmedReason, credentials.Value.Password, credentials.Value.TotpCode);
                                var revoked = outcome.TryGetProperty("revokedSessions", out var sessions) ? sessions.GetInt32() : 0;
                                status.Text = $"Полномочия сохранены; завершено сессий: {revoked}. Изменение записано в аудит.";
                                await LoadAccess();
                            }
                            catch (Exception ex) { status.Text = "Полномочия не изменены: " + Explain(ex); }
                        }));
                    }
                    results.Children.Add(row);
                }
                if (results.Children.Count == 0) results.Children.Add(new TextBlock { Text = "Подходящие аккаунты не найдены.", Foreground = Brush(UiTokens.MutedText) });
            }
            catch (Exception ex) { status.Text = "Поиск аккаунта: " + Explain(ex); }
        }
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        toolbar.Children.Add(query);
        toolbar.Children.Add(Button("Найти аккаунт", async () => await Search()));
        body.Children.Add(toolbar);
        body.Children.Add(results);
    }

    private async Task BuildAdminSecurityPoliciesAsync()
    {
        if (vm.ServerCapabilities?.CanManageSecurity != true)
        {
            Card("Недостаточно прав", "Просмотр политик безопасности требует разрешения ManageSecurity.");
            return;
        }

        Card("Политики безопасности сервера", "Сводка показывает эффективную конфигурацию API. Значения секретов не передаются. Изменение инфраструктурных лимитов выполняется через конфигурацию сервера.");
        try
        {
            var snapshot = await account.GetAdminSecurityPoliciesAsync();
            Card("Ограничение запросов", $"API: {snapshot.ApiRequestsPerMinute} запросов в минуту на клиентский адрес.\nАутентификация и MFA: {snapshot.AuthenticationRequestsPerMinute} запросов в минуту на маршрут и клиентский адрес.");
            Card("Защита учётных данных", snapshot.TotpEncryptionConfigured
                ? "Шифрование секретов MFA настроено. Ключ скрыт и не возвращается клиентам."
                : "Ключ шифрования MFA не настроен. Сервер не сможет безопасно хранить секреты второго фактора.");
            Card("Критическая идентичность", snapshot.ConfiguredOwnerIdentityPresent
                ? "В конфигурации сервера задана идентичность Owner для критических операций."
                : "Идентичность Owner не настроена. Критические Owner-only операции должны оставаться закрыты.");
            Card("Защищённые маршруты аутентификации", string.Join("\n", snapshot.AuthenticationRateLimitedEndpoints));
        }
        catch (Exception ex)
        {
            Card("Не удалось загрузить политики безопасности", Safe(ex.Message));
        }
    }

    private async Task BuildSettingsAsync()
    {
        var settingsCategories = page switch
        {
            "Безопасность аккаунта" => new[] { "Безопасность", "Доверенные устройства", "Активные сессии", "Уведомления" },
            "Локальное хранилище" => new[] { "Конфиденциальность", "Локальное хранилище", "Резервное копирование" },
            "Интеграции API" => new[] { "Сеть", "API-ключи" },
            "Управление выпусками" => new[] { "Обновления" },
            "Официальные контакты" => new[] { "Официальные контакты" },
            _ => new[] { "Общие", "Внешний вид", "Производительность", "Язык", "Аккаунт", "Уведомления", "О программе" }
        };
        var categories = new[] { "Все категории" }.Concat(settingsCategories).Distinct(StringComparer.Ordinal).ToArray();
        var categoryFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Категория", MinWidth = 210 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(categoryFilter, "Категория настроек");
        foreach (var category in categories) categoryFilter.Items.Add(category);
        categoryFilter.SelectedIndex = 0;
        var settingsSearch = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Поиск по настройкам", MinWidth = 260 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(settingsSearch, "Поиск по настройкам");
        var filters = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 0, 0, 10) };
        filters.Children.Add(categoryFilter); filters.Children.Add(settingsSearch); body.Children.Add(filters);
        var settingsRows = new List<FrameworkElement>();
        var originalVisibility = new Dictionary<FrameworkElement, Visibility>();
        var noMatches = new TextBlock { Text = "Настройки по этому запросу не найдены.", Foreground = Brush(UiTokens.MutedText), Visibility = Visibility.Collapsed, Margin = new Thickness(0, 8, 0, 8) };
        body.Children.Add(noMatches);

        async Task AddSettingsGroup(string category, Func<Task> build)
        {
            var first = body.Children.Count;
            await build();
            for (var i = first; i < body.Children.Count; i++)
                if (body.Children[i] is FrameworkElement element)
                {
                    element.Tag = category;
                    settingsRows.Add(element);
                    originalVisibility[element] = element.Visibility;
                }
        }

        string ReadVisibleText(DependencyObject node)
        {
            var values = new List<string>();
            switch (node)
            {
                case TextBlock textBlock: values.Add(textBlock.Text); break;
                case Button button when button.Content is string value: values.Add(value); break;
                case CheckBox checkBox:
                    values.Add(checkBox.Content switch
                    {
                        string value => value,
                        TextBlock textBlock => textBlock.Text,
                        _ => string.Empty
                    });
                    break;
                case TextBox textBox: values.Add(textBox.PlaceholderText); break;
                case PasswordBox passwordBox: values.Add(passwordBox.Header?.ToString() ?? ""); values.Add(passwordBox.PlaceholderText); break;
            }
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++) values.Add(ReadVisibleText(VisualTreeHelper.GetChild(node, i)));
            return string.Join(" ", values);
        }

        void ApplySettingsFilter()
        {
            var query = settingsSearch.Text.Trim();
            var selectedCategory = categoryFilter.SelectedItem?.ToString() ?? "Все категории";
            var visibleCount = 0;
            foreach (var element in settingsRows)
            {
                var rowCategory = element.Tag?.ToString() ?? string.Empty;
                var categoryMatches = settingsCategories.Contains(rowCategory, StringComparer.Ordinal) &&
                    (selectedCategory == "Все категории" || string.Equals(rowCategory, selectedCategory, StringComparison.Ordinal));
                var textMatches = query.Length == 0 || ReadVisibleText(element).Contains(query, StringComparison.CurrentCultureIgnoreCase);
                var matches = categoryMatches && textMatches;
                element.Visibility = matches ? originalVisibility[element] : Visibility.Collapsed;
                if (matches && originalVisibility[element] == Visibility.Visible) visibleCount++;
            }
            noMatches.Visibility = visibleCount == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        categoryFilter.SelectionChanged += (_, _) => ApplySettingsFilter();
        settingsSearch.TextChanged += (_, _) => ApplySettingsFilter();

        await AddSettingsGroup("Общие", () => { Card("Общие настройки", "Текущая конфигурация сохраняется локально или на сервере в зависимости от функции. Поиск помогает найти доступные параметры."); return Task.CompletedTask; });
        await AddSettingsGroup("Внешний вид", async () => { Card("Доступность интерфейса", "Анимация фоновой сети работает только на экране Gateway. Режим сниженной нагрузки отключает её движение."); AddMotionPreference(); await AddWindowSizePreferenceAsync(); });
        await AddSettingsGroup("Производительность", () => { Card("Производительность", "На этой странице доступно снижение движения фоновой сети. Другие параметры производительности пока не предоставляются."); return Task.CompletedTask; });
        await AddSettingsGroup("Язык", () => { Card(DesktopText.Get("Settings.LanguageTitle"), DesktopText.Get("Settings.LanguageDescription")); Card(DesktopText.Get("Settings.LanguageDefault"), "ru-RU"); return Task.CompletedTask; });
        await AddSettingsGroup("Аккаунт", () =>
        {
            Card("Аккаунт", vm.HasProfileAccount
                ? $"Пользователь: {vm.UserName}\nРоль: {vm.ProfileRoleName}"
                : "Гостевой режим. Локальные настройки доступны без входа; синхронизация и настройки аккаунта требуют авторизации.");
            return Task.CompletedTask;
        });
        if (vm.HasProfileAccount)
        {
            await AddSettingsGroup("Безопасность", AddLoginHistorySettingsAsync);
            await AddSettingsGroup("Доверенные устройства", AddDeviceTrustSettingsAsync);
            await AddSettingsGroup("Активные сессии", AddSessionSettingsAsync);
            await AddSettingsGroup("Уведомления", AddSecurityNotificationSettingsAsync);
        }
        else
        {
            foreach (var category in new[] { "Безопасность", "Доверенные устройства", "Активные сессии", "Уведомления" })
                await AddSettingsGroup(category, () =>
                {
                    Card(category, "Войдите в аккаунт ASTAT, чтобы просматривать или менять эти серверные настройки.");
                    body.Children.Add(Button("Открыть Gateway", () => { guestMode = false; RenderPage(); }));
                    return Task.CompletedTask;
                });
        }
        await AddSettingsGroup("Конфиденциальность", async () =>
        {
            Card("Локальные данные", "Расследования, результаты Arsenal, избранное и ключи провайдеров остаются на устройстве. История запусков Arsenal хранит только названия инструментов; ввод и результаты не сохраняются.");
            await AddArsenalHistoryPreferenceAsync();
        });
        await AddSettingsGroup("Сеть", () => { Card("Сеть и API", "Сетевые функции используют настроенный сервер и явно выбранные публичные источники. Отдельные тайм-ауты и отмена применяются к поддерживаемым запросам."); return Task.CompletedTask; });
        await AddSettingsGroup("API-ключи", () => { AddThreatFeedCredentialSettings(); return Task.CompletedTask; });
        await AddSettingsGroup("Локальное хранилище", () => { Card("Локальное хранилище", "Локальные кейсы и заметки находятся в SQLite на устройстве и не синхронизируются автоматически."); return Task.CompletedTask; });
        await AddSettingsGroup("Резервное копирование", AddLocalBackupSettingsAsync);
        await AddSettingsGroup("Обновления", async () =>
        {
            Card("Канал обновлений", "Выбор сохраняется на этом устройстве и влияет на список релизов и проверку новой версии. Альфа- и бета-версии устанавливайте только после собственной оценки риска.");
            var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
            var channel = await localStore.GetSettingAsync("updates:channel") ?? "Stable";
            if (channel is not ("Stable" or "Beta" or "Alpha")) channel = "Stable";
            var selector = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 220 };
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(selector, "Канал обновлений");
            foreach (var item in new[] { "Stable", "Beta", "Alpha" }) selector.Items.Add(new ComboBoxItem { Content = LocalizeReleaseChannel(item), Tag = item });
            selector.SelectedIndex = channel switch { "Beta" => 1, "Alpha" => 2, _ => 0 };
            selector.SelectionChanged += async (_, _) =>
            {
                if (selector.SelectedItem is not ComboBoxItem { Tag: string selected } || selected is not ("Stable" or "Beta" or "Alpha")) return;
                try { await localStore.SetSettingAsync("updates:channel", selected); status.Text = $"Канал обновлений сохранён: {LocalizeReleaseChannel(selected)}. Откройте раздел «Обновления», чтобы проверить этот канал."; }
                catch (Exception ex) { status.Text = "Не удалось сохранить канал обновлений: " + Explain(ex); }
            };
            body.Children.Add(selector);
            Card("Безопасная установка", "Автоматическая установка обновлений отключена. Проверяйте опубликованный SHA-256. Проверка подписи требует настроенного доверенного ключа издателя.");
            body.Children.Add(Button("Открыть выпуски", () => { page = "Releases"; RenderPage(); }));
        });
        await AddSettingsGroup("О программе", () => { Card("AstatRadon Intelligence Platform", $"Версия приложения {typeof(MainWindow).Assembly.GetName().Version?.ToString() ?? "не указана"}\nПодключение к API настроено в приложении."); return Task.CompletedTask; });
        if (vm.HasProfileAccount)
        {
            try
            {
                var settings = await account.GetPlatformSettingsAsync();
                await AddSettingsGroup("Официальные контакты", () =>
                {
                    if (settings is null) { Card("Настройки платформы", "Сервер не вернул настройки."); return Task.CompletedTask; }
                    Card("Официальные контакты", $"Сайт: {settings.OfficialWebsiteUrl}\nEmail: {settings.SupportEmail}\nGitHub: {settings.OfficialGitHubUrl}\nПлатформа: {settings.PlatformName}");
                    if (vm.IsOwner) body.Children.Add(Button("Изменить официальные контакты", async () =>
                    {
                        var email = await Prompt("Официальный email поддержки", settings.SupportEmail);
                        var github = await Prompt("Официальный URL GitHub", settings.OfficialGitHubUrl);
                        var website = await Prompt("URL официального сайта", settings.OfficialWebsiteUrl);
                        var name = await Prompt("Название платформы", settings.PlatformName);
                        var reauthentication = await PromptAdminReauthenticationAsync("Подтвердите изменение официальных настроек");
                        if (reauthentication is null) return;
                        try { await account.UpdatePlatformSettingsAsync(new PlatformSettingsRequest(email, github, website, name, reauthentication.Value.Password, reauthentication.Value.TotpCode)); page = "Официальные контакты"; RenderPage(); }
                        catch (Exception ex) { status.Text = Safe(ex.Message); }
                    }));
                    return Task.CompletedTask;
                });
            }
            catch (Exception ex) { await AddSettingsGroup("Официальные контакты", () => { Card("Настройки платформы", Safe(ex.Message)); return Task.CompletedTask; }); }
        }
        ApplySettingsFilter();
    }

    private async Task AddArsenalHistoryPreferenceAsync()
    {
        var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var historyEnabled = string.Equals(await localStore.GetSettingAsync("arsenal:history-enabled"), "true", StringComparison.OrdinalIgnoreCase);
        var updating = false;
        var preference = new CheckBox
        {
            Content = new TextBlock { Text = "Сохранять названия недавно запущенных инструментов Arsenal на этом устройстве", TextWrapping = TextWrapping.Wrap },
            IsChecked = historyEnabled,
            Foreground = Brush(UiTokens.Text),
            Margin = new Thickness(4, 8, 4, 12)
        };

        async Task PersistPreferenceAsync(bool enabled)
        {
            if (updating) return;
            try
            {
                if (!enabled) await localStore.SetSettingAsync("arsenal:recent", string.Empty);
                await localStore.SetSettingAsync("arsenal:history-enabled", enabled ? "true" : "false");
                historyEnabled = enabled;
                status.Text = enabled
                    ? "Локальная история Arsenal включена. Сохраняются только названия инструментов; введённые данные и результаты не сохраняются."
                    : "Локальная история Arsenal выключена, список недавних инструментов очищен.";
            }
            catch (Exception ex)
            {
                updating = true;
                preference.IsChecked = historyEnabled;
                updating = false;
                status.Text = "Не удалось сохранить настройку истории Arsenal: " + Explain(ex);
            }
        }

        preference.Checked += (_, _) => _ = Run(() => PersistPreferenceAsync(true));
        preference.Unchecked += (_, _) => _ = Run(() => PersistPreferenceAsync(false));
        body.Children.Add(preference);
    }

    private async Task RefreshNotificationSummaryAsync()
    {
        if (!vm.HasProfileAccount)
        {
            unreadLoginCount = 0;
            unreadSupportCount = 0;
            UpdateNotificationButton();
            return;
        }

        if (securityNotificationsEnabled)
        {
            try
            {
                var history = await account.LoginHistoryAsync();
                if (securityNotificationsEnabled) unreadLoginCount = Math.Max(0, history.UnreadCount);
            }
            catch { /* Auth/session state can change between the UI timer and the API request. */ }
        }
        else unreadLoginCount = 0;

        try
        {
            unreadSupportCount = (await api.GetSupportNotificationsAsync()).Count;
        }
        catch { /* Keep the last known support count when the service is temporarily unavailable. */ }

        UpdateNotificationButton();
    }

    private void UpdateNotificationButton()
    {
        if (loginNotificationButton is null) return;
        var unread = unreadLoginCount + unreadSupportCount;
        loginNotificationButton.Content = unread == 0 ? "◷ Уведомления" : $"◷ Уведомления · {unread}";
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(loginNotificationButton, unread == 0
            ? "Центр уведомлений аккаунта; новых уведомлений нет"
            : $"Центр уведомлений аккаунта; новых уведомлений: {unread}");
    }

    private async Task ShowNotificationCenterAsync()
    {
        AstatRadon.Infrastructure.Networking.LoginHistoryResponse? history = null;
        IReadOnlyList<SupportNotificationDto>? supportNotifications = null;
        IReadOnlyList<SupportTicketDto> tickets = [];
        string? historyError = null;
        string? supportError = null;
        string? ticketLookupError = null;

        try { history = await account.LoginHistoryAsync(); }
        catch (Exception ex) { historyError = Explain(ex); }

        try
        {
            supportNotifications = await api.GetSupportNotificationsAsync();
        }
        catch (Exception ex) { supportError = Explain(ex); }
        if (supportNotifications is { Count: > 0 })
        {
            try { tickets = await api.GetTicketsAsync(); }
            catch (Exception ex) { ticketLookupError = Explain(ex); }
        }

        ContentDialog? notificationDialog = null;
        var content = new StackPanel { Spacing = 12 };
        var visibleLoginItems = history?.Items.Take(20).ToArray() ?? [];
        if (historyError is not null)
            content.Children.Add(new TextBlock { Text = "Уведомления безопасности недоступны: " + historyError, Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap });
        else
        {
            content.Children.Add(new TextBlock { Text = "Безопасность аккаунта", FontSize = 17, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.AccentBright) });
            if (visibleLoginItems.Length == 0)
                content.Children.Add(new TextBlock { Text = "Новых событий входа нет.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
            foreach (var item in visibleLoginItems)
            {
                var kind = item.LoginType == "trusted_device" ? "Доверенное устройство" : "Пароль";
                var details = $"{item.CreatedAt.ToLocalTime():g} · {kind}\n{item.DeviceName} · {item.OperatingSystem} · AstatRadon {item.AppVersion}\nIP: {item.IpAddress ?? "не определён"} · {(item.ReadAt is null ? "Новое" : "Просмотрено")}";
                content.Children.Add(new Border { Background = Brush(UiTokens.Card), BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Child = new TextBlock { Text = details, Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap } });
            }
        }

        content.Children.Add(new TextBlock { Text = "Поддержка и действия по аккаунту", FontSize = 17, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.AccentBright), Margin = new Thickness(0, 8, 0, 0) });
        if (supportError is not null)
            content.Children.Add(new TextBlock { Text = "Уведомления поддержки недоступны: " + supportError, Foreground = Brush(UiTokens.Warning), TextWrapping = TextWrapping.Wrap });
        else if (supportNotifications!.Count == 0)
            content.Children.Add(new TextBlock { Text = "Новых уведомлений нет.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
        else foreach (var notification in supportNotifications)
        {
            var card = new StackPanel { Spacing = 6, Padding = new Thickness(12), Background = Brush(UiTokens.Card) };
            var accountNotice = notification.Type == "account" || notification.TicketId <= 0 && notification.OperationId is null;
            var blackOpsNotice = notification.Type == "black_ops" && notification.OperationId is not null;
            card.Children.Add(new TextBlock { Text = blackOpsNotice ? $"BLACK OPS · {notification.Subject}" : accountNotice ? "Уведомление аккаунта" : $"#{notification.TicketId} · {notification.Subject}", FontSize = 15, Foreground = Brush(UiTokens.AccentBright), TextWrapping = TextWrapping.Wrap });
            card.Children.Add(new TextBlock { Text = $"{notification.Summary}\n{notification.CreatedAt.ToLocalTime():g}", Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap });
            var target = accountNotice || blackOpsNotice ? null : tickets.FirstOrDefault(ticket => ticket.Id == notification.TicketId);
            if (target is not null)
                card.Children.Add(Button("Открыть обращение", async () =>
                {
                    try
                    {
                        await api.MarkSupportNotificationReadAsync(notification.Id);
                        notificationDialog?.Hide();
                        page = "Support";
                        RenderPage();
                        await OpenSupportTicketAsync(target);
                        await RefreshNotificationSummaryAsync();
                    }
                    catch (Exception ex) { status.Text = "Не удалось открыть уведомление поддержки: " + Explain(ex); }
                }));
            else if (blackOpsNotice)
                card.Children.Add(Button("Открыть BLACK OPS", async () =>
                {
                    try
                    {
                        await api.MarkSupportNotificationReadAsync(notification.Id);
                        notificationDialog?.Hide();
                        requestedBlackOperationsOperation = notification.OperationId;
                        page = "BLACK OPS";
                        RenderPage();
                        await RefreshNotificationSummaryAsync();
                    }
                    catch (Exception ex) { status.Text = "Не удалось открыть BLACK OPS: " + Explain(ex); }
                }));
            else if (accountNotice)
                card.Children.Add(Button("Отметить прочитанным", async () =>
                {
                    try
                    {
                        await api.MarkSupportNotificationReadAsync(notification.Id);
                        notificationDialog?.Hide();
                        await RefreshNotificationSummaryAsync();
                    }
                    catch (Exception ex) { status.Text = "Не удалось отметить уведомление: " + Explain(ex); }
                }));
            else
                card.Children.Add(new TextBlock
                {
                    Text = ticketLookupError is null
                        ? "Связанное обращение сейчас недоступно; уведомление останется непрочитанным."
                        : "Не удалось загрузить список обращений; уведомление останется непрочитанным. " + ticketLookupError,
                    Foreground = Brush(UiTokens.MutedText),
                    TextWrapping = TextWrapping.Wrap
                });
            content.Children.Add(new Border { Child = card, BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8) });
        }

        notificationDialog = new ContentDialog
        {
            RequestedTheme = ElementTheme.Dark,
            Title = "Уведомления",
            Content = new ScrollViewer { Content = content, MaxHeight = 560, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
            CloseButtonText = "Закрыть",
            XamlRoot = Content.XamlRoot
        };
        await notificationDialog.ShowAsync();
        if (history is not null)
        {
            foreach (var item in visibleLoginItems.Where(x => x.ReadAt is null))
            {
                try { await account.MarkLoginHistoryReadAsync(item.Id); }
                catch { break; }
            }
        }
        await RefreshNotificationSummaryAsync();
    }

    private async Task AddSecurityNotificationSettingsAsync()
    {
        var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        Card("Уведомления безопасности", "Счётчик новых входов можно обновлять автоматически раз в 30 секунд. История входов остаётся доступна вручную независимо от этой настройки.");
        var updating = false;
        var preference = new CheckBox
        {
            Content = new TextBlock { Text = "Автоматически обновлять счётчик новых входов", TextWrapping = TextWrapping.Wrap },
            IsChecked = securityNotificationsEnabled,
            Foreground = Brush(UiTokens.Text),
            Margin = new Thickness(4, 8, 4, 12)
        };

        async Task PersistPreferenceAsync(bool enabled)
        {
            if (updating) return;
            var previous = securityNotificationsEnabled;
            try
            {
                await localStore.SetSettingAsync("notifications:login-history-auto-refresh", enabled ? "true" : "false");
                securityNotificationsEnabled = enabled;
                if (!enabled)
                {
                    unreadLoginCount = 0;
                    UpdateNotificationButton();
                }
                else if (vm.HasProfileAccount)
                    await RefreshNotificationSummaryAsync();
                status.Text = enabled ? "Автоматическое обновление счётчика новых входов включено." : "Автоматическое обновление выключено; историю входов можно открыть вручную.";
            }
            catch (Exception ex)
            {
                securityNotificationsEnabled = previous;
                updating = true;
                preference.IsChecked = previous;
                updating = false;
                status.Text = "Не удалось сохранить настройку уведомлений: " + Explain(ex);
            }
        }

        preference.Checked += (_, _) => _ = Run(() => PersistPreferenceAsync(true));
        preference.Unchecked += (_, _) => _ = Run(() => PersistPreferenceAsync(false));
        body.Children.Add(preference);
    }

    private async Task ShowLoginHistoryAsync()
    {
        try
        {
            var history = await account.LoginHistoryAsync();
            var items = history.Items;
            var list = new StackPanel { Spacing = 8, MaxHeight = 520 };
            if (items.Count == 0)
                list.Children.Add(new TextBlock { Text = "Событий входа пока нет.", Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
            foreach (var item in items)
            {
                var kind = item.LoginType == "trusted_device" ? "Доверенное устройство" : "Пароль";
                var details = $"{item.CreatedAt.ToLocalTime():g} · {kind}\n{item.DeviceName} · {item.OperatingSystem} · AstatRadon {item.AppVersion}\nIP: {item.IpAddress ?? "не определён"}";
                list.Children.Add(new Border { Background = Brush(UiTokens.Card), BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Child = new TextBlock { Text = details, Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap } });
            }
            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "История входов", Content = new ScrollViewer { Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
            await dialog.ShowAsync();
            foreach (var item in items.Where(x => x.ReadAt is null))
                await account.MarkLoginHistoryReadAsync(item.Id);
            await RefreshNotificationSummaryAsync();
        }
        catch (Exception ex) { status.Text = "История входов недоступна: " + Explain(ex); }
    }

    private async Task AddLoginHistorySettingsAsync()
    {
        Card("История входов", "Новые успешные входы отмечаются как уведомления безопасности. История хранится до 180 дней.");
        try
        {
            var history = await account.LoginHistoryAsync();
            if (history.Items.Count == 0)
                Card("Событий пока нет", "Успешные входы с этого момента будут отображаться здесь.");
            foreach (var item in history.Items)
            {
                var kind = item.LoginType == "trusted_device" ? "Доверенное устройство" : "Пароль";
                Card($"{item.CreatedAt.ToLocalTime():g} · {kind}", $"{item.DeviceName} · {item.OperatingSystem} · AstatRadon {item.AppVersion}\nIP: {item.IpAddress ?? "не определён"} · {(item.ReadAt is null ? "Новое" : "Просмотрено")}");
            }
            if (history.UnreadCount > 0)
                body.Children.Add(Button("Отметить уведомления прочитанными", async () =>
                {
                    foreach (var item in history.Items.Where(x => x.ReadAt is null)) await account.MarkLoginHistoryReadAsync(item.Id);
                    await RefreshNotificationSummaryAsync(); RenderPage();
                }));
            await RefreshNotificationSummaryAsync();
        }
        catch (Exception ex) { Card("История входов недоступна", Explain(ex)); }
    }

    private async Task AddSessionSettingsAsync()
    {
        Card("Активные сессии", "Список загружается с сервера после входа. Отзыв прекращает действие выбранной сессии; текущую сессию здесь отозвать нельзя.");
        try
        {
            var sessions = await account.SessionsAsync();
            if (sessions.Count == 0) { Card("Активных сессий нет", "Сервер не вернул действующих сессий."); return; }
            foreach (var session in sessions)
            {
                Card(session.IsCurrent ? $"{session.DeviceName} · текущая сессия" : session.DeviceName,
                    $"Создана: {session.CreatedAt.ToLocalTime():g}\nИстекает: {session.ExpiresAt.ToLocalTime():g}\nПоследний IP: {session.LastIp ?? "не определён"}");
                if (!session.IsCurrent) body.Children.Add(Button("Отозвать эту сессию", async () =>
                {
                    try
                    {
                        await account.RevokeSessionAsync(session);
                        status.Text = "Сессия отозвана на сервере.";
                        RenderPage();
                    }
                    catch (Exception ex) { status.Text = "Не удалось отозвать сессию: " + Explain(ex); }
                }));
            }
        }
        catch (Exception ex) { Card("Активные сессии недоступны", Explain(ex)); }
    }

    private async Task AddLocalBackupSettingsAsync()
    {
        Card("Резервная копия локальных данных", "Архив содержит кейсы, заметки, настройки и зашифрованные файлы Evidence Vault. SQLite-часть архива целиком не шифруется — храните файл как конфиденциальный. DPAPI-привязка позволяет восстановить доказательства только под той же учётной записью Windows. Архив остаётся на выбранном диске и не отправляется на сервер.");
        var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var vault = Path.Combine(App.DataDirectory, "EvidenceVault");
        body.Children.Add(Button("Сохранить резервную копию…", async () =>
        {
            var picker = new FileSavePicker();
            picker.FileTypeChoices.Add("Архив расследований", new List<string> { ".arvbackup" });
            picker.SuggestedFileName = $"AstatRadon-local-{DateTime.Now:yyyyMMdd-HHmm}.arvbackup";
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSaveFileAsync();
            if (file is null) return;
            try { await AstatRadon.Infrastructure.Persistence.InvestigationArchiveStore.ExportAsync(store, file.Path, vault); status.Text = "Архив кейсов и зашифрованных доказательств сохранён локально."; }
            catch (Exception ex) { status.Text = "Не удалось сохранить резервную копию: " + Explain(ex); }
        }));
        body.Children.Add(Button("Проверить архив без восстановления…", async () =>
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".arvbackup");
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSingleFileAsync();
            if (file is null) return;
            try
            {
                var count = await AstatRadon.Infrastructure.Persistence.InvestigationArchiveStore.ValidateAsync(file.Path);
                status.Text = $"Архив проверен. Зашифрованных доказательств: {count}. Локальная база не изменена.";
            }
            catch (Exception ex) { status.Text = "Проверка архива не пройдена: " + Explain(ex); }
        }));
        body.Children.Add(Button("Импортировать резервную копию…", async () =>
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".arvbackup");
            picker.FileTypeFilter.Add(".db");
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
            var file = await picker.PickSingleFileAsync();
            if (file is null) return;
            try
            {
                var archive = string.Equals(Path.GetExtension(file.Path), ".arvbackup", StringComparison.OrdinalIgnoreCase);
                var imported = archive
                    ? await AstatRadon.Infrastructure.Persistence.InvestigationArchiveStore.ImportAsync(store, file.Path, vault)
                    : await store.ImportBackupAsync(file.Path);
                status.Text = $"Импорт завершён: добавлено записей {imported}. Совпадающие ID и существующие настройки сохранены без изменений.";
                page = "Настройки"; RenderPage();
            }
            catch (Exception ex) { status.Text = "Импорт не выполнен: " + Explain(ex); }
        }));
    }

    private async Task AddDeviceTrustSettingsAsync()
    {
        Card("ASTAT Device Trust", "По умолчанию отключено. При включении вход использует подпись устройства P-256 и одноразовый серверный токен. Windows пытается создать непереносимый ключ через TPM; если системный провайдер недоступен, ключ и токен защищаются DPAPI CurrentUser. SID передаётся только как псевдоним. В строгом режиме IP сравнивается с адресом, который видит сервер.");
        var local=App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var sessionVault=App.Services.GetRequiredService<SessionVault>();
        bool enabled=await local.GetSettingAsync("deviceTrustEnabled")=="true";
        var state=new TextBlock{Text=enabled?"Автоматический вход включён":"Автоматический вход отключён",Foreground=Brush(enabled?UiTokens.Success:UiTokens.MutedText),Margin=new Thickness(0,4,0,8)};
        body.Children.Add(state);
        var storedCredential=await deviceTrustVault.LoadAsync();
        if (storedCredential is not null)
            Card("Защита ключа этого устройства", storedCredential.TpmProtected
                ? "Закрытый P-256 ключ хранится в TPM и не экспортируется. Серверный токен дополнительно защищён DPAPI CurrentUser."
                : "Ключ P-256 и серверный токен защищены DPAPI CurrentUser; аппаратный TPM-провайдер на момент регистрации был недоступен.");
        var strict=new CheckBox{Content="Строгая привязка к текущему IP (смена адреса потребует обычного входа)",IsChecked=storedCredential?.StrictIp??false,Foreground=Brush(UiTokens.Text),Margin=new Thickness(0,0,0,8)};
        body.Children.Add(strict);
        body.Children.Add(Button("Запомнить это устройство",async()=>
        {
            var reauthentication=await PromptDeviceTrustEnrollmentAsync();if(reauthentication is null)return;
            try
            {
                await account.EnrollTrustedDeviceAsync(deviceTrustVault,reauthentication.Value.Password,reauthentication.Value.TotpCode,strict.IsChecked==true);
                await local.SetSettingAsync("deviceTrustEnabled","true");state.Text="Автоматический вход включён для этого устройства";state.Foreground=Brush(UiTokens.Success);
                status.Text="Устройство зарегистрировано. При следующем запуске будут проверены подпись, токен, режим IP и псевдоним SID.";
                RenderPage();
            }
            catch(Exception ex){status.Text="Доверенное устройство не включено: "+Explain(ex);}
        }));
        try
        {
            var devices=await account.TrustedDevicesAsync();
            if(devices.Count==0)Card("Доверенные устройства","Устройства ещё не добавлены.");
            foreach(var item in devices)
            {
                Card($"{item.Name} · {(item.Revoked?"отозвано":"активно")}",$"{item.OperatingSystem} · AstatRadon {item.AppVersion}\nДобавлено: {item.CreatedAt.ToLocalTime():g} · Последняя активность: {item.LastUsedAt?.ToLocalTime().ToString("g")??"ещё не было"}\nIP: {item.LastIp??"не определён"} · Strict: {(item.StrictIp?"да":"нет")} · Истекает: {item.ExpiresAt.ToLocalTime():d}");
                if(!item.Revoked)body.Children.Add(Button("Отозвать устройство",async()=>
                {
                    var password=await PromptPasswordAsync("Введите пароль для отзыва доверия");if(password is null)return;
                    try{await account.RevokeTrustedDeviceAsync(item.DeviceId,password);if((await deviceTrustVault.LoadAsync())?.DeviceId==item.DeviceId){deviceTrustVault.Delete();await sessionVault.SaveAsync(null);await local.SetSettingAsync("deviceTrustEnabled","false");}RenderPage();status.Text="Доверие устройства отозвано.";}
                    catch(Exception ex){status.Text="Отзыв не выполнен: "+Explain(ex);}
                }));
            }
            if(devices.Any(x=>!x.Revoked))body.Children.Add(Button("Отозвать все доверенные устройства",async()=>
            {
                var password=await PromptPasswordAsync("Введите пароль, чтобы отозвать доверие всех устройств");if(password is null)return;
                try{await account.RevokeAllTrustedDevicesAsync(password);deviceTrustVault.Delete();await sessionVault.SaveAsync(null);await local.SetSettingAsync("deviceTrustEnabled","false");RenderPage();status.Text="Доверие всех устройств отозвано.";}
                catch(Exception ex){status.Text="Массовый отзыв не выполнен: "+Explain(ex);}
            }));
        }
        catch(Exception ex){Card("Список доверенных устройств недоступен",Explain(ex));}
    }

    private async Task<string?> PromptPasswordAsync(string title)
    {
        var password=new PasswordBox{RequestedTheme=ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),PlaceholderText="Пароль аккаунта",MinWidth=360};
        var result=await new ContentDialog{ RequestedTheme = ElementTheme.Dark,Title=title,Content=password,PrimaryButtonText="Продолжить",CloseButtonText="Отмена",DefaultButton=ContentDialogButton.Primary,XamlRoot=Content.XamlRoot}.ShowAsync();
        return result==ContentDialogResult.Primary&&!string.IsNullOrWhiteSpace(password.Password)?password.Password:null;
    }

    private async Task<(string Password,string? TotpCode)?> PromptAdminReauthenticationAsync(string title)
    {
        var password=new PasswordBox{RequestedTheme=ElementTheme.Dark,Background=Brush(UiTokens.Canvas),Foreground=Brush(UiTokens.Text),BorderBrush=Brush(UiTokens.CardBorder),PlaceholderText="Пароль аккаунта",MinWidth=360};
        var totp=new TextBox{RequestedTheme=ElementTheme.Dark,Background=Brush(UiTokens.Canvas),Foreground=Brush(UiTokens.Text),BorderBrush=Brush(UiTokens.CardBorder),PlaceholderText="Код двухфакторной защиты (если включена)",MinWidth=360};
        var fields=new StackPanel{Spacing=10};fields.Children.Add(password);fields.Children.Add(totp);
        var result=await new ContentDialog{RequestedTheme=ElementTheme.Dark,Title=title,Content=fields,PrimaryButtonText="Подтвердить",CloseButtonText="Отмена",DefaultButton=ContentDialogButton.Primary,XamlRoot=Content.XamlRoot}.ShowAsync();
        if(result!=ContentDialogResult.Primary||string.IsNullOrWhiteSpace(password.Password))return null;
        return(password.Password,string.IsNullOrWhiteSpace(totp.Text)?null:totp.Text.Trim());
    }

    private async Task<(string Password,string? TotpCode)?> PromptDeviceTrustEnrollmentAsync()
    {
        var password=new PasswordBox{RequestedTheme=ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),PlaceholderText="Пароль аккаунта",MinWidth=360};
        var totp=new TextBox{RequestedTheme=ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),PlaceholderText="Код приложения или резервный код (если MFA включена)",MinWidth=360,MaxLength=64};
        var content=new StackPanel{RequestedTheme=ElementTheme.Dark,Spacing=8};
        content.Children.Add(new TextBlock{Text="Повторно подтвердите пароль. Если включена MFA, укажите свежий код или одноразовый резервный код.",TextWrapping=TextWrapping.Wrap,Foreground=Brush(UiTokens.MutedText)});
        content.Children.Add(password);content.Children.Add(totp);
        var result=await new ContentDialog{ RequestedTheme = ElementTheme.Dark,Title="Доверять этому устройству",Content=content,PrimaryButtonText="Продолжить",CloseButtonText="Отмена",DefaultButton=ContentDialogButton.Primary,XamlRoot=Content.XamlRoot}.ShowAsync();
        return result==ContentDialogResult.Primary&&!string.IsNullOrWhiteSpace(password.Password)?(password.Password,string.IsNullOrWhiteSpace(totp.Text)?null:totp.Text.Trim()):null;
    }

    private async Task<string?> PromptTrustedDeviceSecondFactorAsync()
    {
        var code = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Код приложения или одноразовый резервный код", MinWidth = 360, MaxLength = 64 };
        var content = new StackPanel { RequestedTheme = ElementTheme.Dark, Spacing = 8 };
        content.Children.Add(new TextBlock { Text = "Ключ устройства подтверждён. Для завершения входа введите свежий фактор аккаунта.", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) });
        content.Children.Add(code);
        var dialog = new ContentDialog
        {
            RequestedTheme = ElementTheme.Dark,
            Title = "Дополнительная проверка",
            Content = content,
            PrimaryButtonText = "Проверить",
            CloseButtonText = "Отмена",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Content.XamlRoot
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary ? code.Text.Trim() : null;
    }

    private void AddThreatFeedCredentialSettings()
    {
        Card("Локальные ключи Threat Intelligence", "URLhaus и ThreatFox требуют Auth-Key. Ключи хранятся в Windows Credential Locker и не синхронизируются с сайтом. Введённый IOC отправляется только выбранному провайдеру.");
        AddCredentialEditor("URLhaus", "URLhaus", "URLhaus · ключ API");
        AddCredentialEditor("ThreatFox", "ThreatFox", "ThreatFox · ключ API");

        void AddCredentialEditor(string label, string resource, string header)
        {
            var row = new StackPanel { Spacing = 6, Margin = new Thickness(0, 8, 0, 10) };
            row.Children.Add(new TextBlock { Text = $"{label}: {(HasCredential(resource) ? "ключ сохранён" : ToolAvailabilityDisplayText.Label("API Required"))}", Foreground = Brush(HasCredential(resource) ? UiTokens.Success : UiTokens.WarningBright) });
            var entry = new PasswordBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = header, PlaceholderText = "Вставьте личный ключ; он не показывается после сохранения" };
            row.Children.Add(entry);
            row.Children.Add(Button("Сохранить ключ локально", async () =>
            {
                try
                {
                    if (entry.Password.Length is < 8 or > 512 || entry.Password.Any(char.IsControl)) throw new ArgumentException("Ключ должен содержать 8–512 символов без управляющих знаков.");
                    SaveCredential(resource, entry.Password);
                    entry.Password = string.Empty;
                    row.Children[0] = new TextBlock { Text = $"{label}: ключ сохранён", Foreground = Brush(UiTokens.Success) };
                    status.Text = $"Ключ {label} сохранён только в Windows Credential Locker.";
                }
                catch (Exception ex) { status.Text = "Ключ не сохранён: " + Safe(ex.Message); }
            }));
            row.Children.Add(Button("Удалить сохранённый ключ", () =>
            {
                try { DeleteCredential(resource); row.Children[0] = new TextBlock { Text = $"{label}: {ToolAvailabilityDisplayText.Label("API Required")}", Foreground = Brush(UiTokens.WarningBright) }; status.Text = $"Ключ {label} удалён из локального хранилища."; }
                catch (Exception ex) { status.Text = "Ключ не удалён: " + Safe(ex.Message); }
            }));
            body.Children.Add(row);
        }
    }

    private static string CredentialResource(string name) => "AstatRadon." + name;

    private static bool HasCredential(string resource)
    {
        try { return new PasswordVault().Retrieve(resource, "api-key") is not null; }
        catch { return false; }
    }

    private static string? ReadCredential(string resource)
    {
        try { var credential = new PasswordVault().Retrieve(resource, "api-key"); credential.RetrievePassword(); return credential.Password; }
        catch { return null; }
    }

    private static void SaveCredential(string resource, string value)
    {
        DeleteCredential(resource);
        new PasswordVault().Add(new PasswordCredential(resource, "api-key", value));
    }

    private static void DeleteCredential(string resource)
    {
        try { var vault = new PasswordVault(); foreach (var existing in vault.FindAllByResource(resource)) vault.Remove(existing); }
        catch { }
    }
    private async Task BuildAdminOverviewAsync()
    {
        if (!vm.CanManageUsers) { Card("Доступ ограничен", "Сервер не предоставил разрешение на просмотр сводки."); return; }
        Card("Центр управления", "Показатели загружены из авторизованного API. Действия модерации, управления ролями и настройки платформы доступны по отдельным правам.");
        try
        {
            var overview = await account.AdminOverviewAsync();
            Card("Аккаунты", $"Всего: {AdminValue(overview, "totalUsers")}\nПодтверждены: {AdminValue(overview, "confirmedUsers")}\nНовые за 7 дней: {AdminValue(overview, "newUsersLast7Days")}");
            Card("Сессии", $"Активны: {AdminValue(overview, "activeSessions")}\nСерверное время: {AdminValue(overview, "serverTime")}");
            if (vm.CanModerateCommunity)
                Card("Модерация и жалобы", $"Открытые жалобы: {AdminValue(overview, "openReports")}\nДействующие ограничения: {AdminValue(overview, "activeModerationCases")}\nПредупреждения за 30 дней: {AdminValue(overview, "recentWarningsLast30Days")}");
            if (vm.CanManageSupport)
                Card("Поддержка", $"Открытые обращения: {AdminValue(overview, "openSupportTickets")}");
            Card("Текущая учётная запись", $"{AdminValue(overview, "currentUser")} · {RoleCatalog.RussianName(AdminValue(overview, "currentRole"))}");
            try
            {
                var health = await api.GetPublicSystemHealthAsync();
                if (health.TryGetProperty("components", out var components) && components.ValueKind == JsonValueKind.Array)
                {
                    var lines = components.EnumerateArray().Select(component =>
                    {
                        var name = AdminValue(component, "name");
                        var state = AdminValue(component, "status");
                        var message = AdminValue(component, "message");
                        return $"{name}: {state}{(message == "—" ? "" : " · " + message)}";
                    });
                    Card("Состояние сервисов", string.Join("\n", lines));
                }
                else Card("Состояние сервисов", "Сервер не предоставил данные компонентов.");
            }
            catch (Exception ex) { Card("Состояние сервисов", "Проверка недоступна: " + Explain(ex)); }
            if (vm.CanViewAuditLogs)
            {
                try
                {
                    var events = await account.AdminAuditAsync(page: 1);
                    var recent = events.Items.Take(6).Select(entry => $"{AdminValue(entry, "createdAt")} · {AdminValue(entry, "action")}\n{AdminValue(entry, "actor")} → {AdminValue(entry, "target")}\n{AdminValue(entry, "reason")}");
                    Card("Последние административные события", events.Items.Count == 0 ? "Административных событий пока нет." : string.Join("\n\n", recent));
                }
                catch (Exception ex) { Card("Журнал аудита недоступен", Explain(ex)); }
            }
        }
        catch (Exception ex) { Card("Сводка недоступна", Explain(ex)); }
    }

    private async Task BuildAdminUsersAsync()
    {
        if (!vm.CanManageUsers) { Card("Доступ ограничен", "Сервер не предоставил разрешение на просмотр каталога пользователей."); return; }
        Card("Пользователи", "Поиск по имени, email, ASTAT ID или UUID. Изменения аккаунта выполняются только через защищённые серверные действия.");
        var query = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Имя, email, ASTAT ID или UUID", MinWidth = 360, Text = pendingAdminSearch ?? "" };
        pendingAdminSearch = null;
        var statePicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 150, PlaceholderText = "Состояние" };
        foreach (var item in new[] { ("Все состояния", "all"), ("Активные", "active"), ("Заблокированные", "blocked"), ("Приостановленные", "suspended"), ("Ограничен чат", "muted"), ("На проверке", "review"), ("Не подтверждены", "unconfirmed") })
            statePicker.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
        statePicker.SelectedIndex = 0;
        var sortPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 150, PlaceholderText = "Сортировка" };
        foreach (var item in new[] { ("Дата регистрации", "created"), ("Имя", "name"), ("Email", "email"), ("Роль", "role") })
            sortPicker.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
        sortPicker.SelectedIndex = 0;
        var rolePicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 150, PlaceholderText = "Роль" };
        rolePicker.Items.Add(new ComboBoxItem { Content = "Все роли", Tag = "" });
        try
        {
            var roleRows = await account.GetAdminRoleHierarchyAsync();
            foreach (var roleRow in roleRows.OrderByDescending(row => row.TryGetProperty("priority", out var priority) && priority.TryGetInt32(out var value) ? value : 0))
            {
                if (!roleRow.TryGetProperty("key", out var keyValue) || keyValue.ValueKind != JsonValueKind.String) continue;
                var key = keyValue.GetString();
                if (!string.IsNullOrWhiteSpace(key)) rolePicker.Items.Add(new ComboBoxItem { Content = RoleCatalog.RussianName(key), Tag = key });
            }
        }
        catch { status.Text = "Каталог ролей недоступен; фильтр по роли временно скрыт."; }
        rolePicker.SelectedIndex = 0;
        var pageSizePicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 85, PlaceholderText = "Строк" };
        foreach (var size in new[] { 10, 25, 50 }) pageSizePicker.Items.Add(new ComboBoxItem { Content = size.ToString(), Tag = size });
        pageSizePicker.SelectedIndex = 1;
        var sortDirection = "desc";
        var currentPage = 1;
        var pageInfo = new TextBlock { Text = "Введите запрос для просмотра пользователей.", Foreground = Brush(UiTokens.MutedText), VerticalAlignment = VerticalAlignment.Center };
        var results = new StackPanel { Spacing = 8 };
        Grid BuildUserTableLine(IReadOnlyList<string> cells, bool header)
        {
            var line = new Grid { Padding = new Thickness(10, 8, 10, 8), Background = Brush(header ? UiTokens.Canvas : UiTokens.Card) };
            foreach (var width in new[] { 1.7, 2.2, 1.2, 1.6, 1.1 }) line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(width, GridUnitType.Star) });
            for (var index = 0; index < cells.Count; index++)
            {
                var cell = new TextBlock { Text = cells[index], TextWrapping = TextWrapping.Wrap, Foreground = Brush(header ? UiTokens.MutedText : UiTokens.Text), FontSize = header ? 10 : 11, FontWeight = header ? Microsoft.UI.Text.FontWeights.SemiBold : Microsoft.UI.Text.FontWeights.Normal, Margin = new Thickness(0, 0, 8, 0) };
                Grid.SetColumn(cell, index);
                line.Children.Add(cell);
            }
            return line;
        }
        Button previousButton = null!;
        Button nextButton = null!;
        var searchButton = Button("Найти", async () => { currentPage = 1; await Search(); });
        previousButton = Button("← Назад", async () => { currentPage = Math.Max(1, currentPage - 1); await Search(); });
        nextButton = Button("Далее →", async () => { currentPage = Math.Min(10000, currentPage + 1); await Search(); });
        previousButton.IsEnabled = false;
        nextButton.IsEnabled = false;
        Button directionButton = null!;
        directionButton = Button("По убыванию", async () => { sortDirection = sortDirection == "desc" ? "asc" : "desc"; directionButton.Content = sortDirection == "desc" ? "По убыванию" : "По возрастанию"; currentPage = 1; await Search(); });
        async Task Search()
        {
            if (string.IsNullOrWhiteSpace(query.Text)) { status.Text = "Введите запрос для поиска пользователя."; return; }
            try
            {
                var selectedState = (statePicker.SelectedItem as ComboBoxItem)?.Tag as string ?? "all";
                var selectedRole = (rolePicker.SelectedItem as ComboBoxItem)?.Tag as string ?? "";
                var selectedSort = (sortPicker.SelectedItem as ComboBoxItem)?.Tag as string ?? "created";
                var selectedSize = (pageSizePicker.SelectedItem as ComboBoxItem)?.Tag is int size ? size : 25;
                var response = await account.SearchAdminUsersAsync(query.Text.Trim(), currentPage, selectedSize, selectedState, selectedSort, sortDirection, selectedRole);
                var users = response.Items; results.Children.Clear();
                var totalPages = Math.Max(1, (response.Total + response.PageSize - 1) / response.PageSize);
                pageInfo.Text = $"{response.Total:N0} пользователей · страница {response.Page} из {totalPages}";
                previousButton.IsEnabled = response.Page > 1;
                nextButton.IsEnabled = response.Page < totalPages;
                if (users.Count == 0) { results.Children.Add(new TextBlock { Text = "Пользователи не найдены.", Foreground = Brush(UiTokens.MutedText) }); return; }
                results.Children.Add(BuildUserTableLine(new[] { "ПОЛЬЗОВАТЕЛЬ / ASTAT ID", "EMAIL", "РОЛЬ", "СОСТОЯНИЕ", "РЕГИСТРАЦИЯ" }, true));
                foreach (var user in users)
                {
                    var roles = string.Join(", ", user.Roles.Select(RoleCatalog.RussianName));
                    var card = new StackPanel { Spacing = 5, Padding = new Thickness(12), Background = Brush(UiTokens.Card) };
                    var stateLabel = user.IsBlocked ? "Заблокирован" : user.ReviewRequired ? "На проверке" : user.SuspendedUntil > DateTimeOffset.UtcNow ? "Приостановлен" : user.MutedUntil > DateTimeOffset.UtcNow ? "Ограничен чат" : user.EmailConfirmed ? "Активен" : "Не подтверждён";
                    card.Children.Add(BuildUserTableLine(new[] {
                        $"{user.UserName}\n#{user.AstatId:D15}",
                        $"{user.Email}\n{(user.EmailConfirmed ? "почта подтверждена" : "почта не подтверждена")}",
                        roles,
                        $"{stateLabel}\nПредупреждений: {user.WarningCount}",
                        user.CreatedAt.ToLocalTime().ToString("g")
                    }, false));
                    card.Children.Add(Button("Открыть модерацию аккаунта", () => { pendingAdminSearch = user.UserName; page = "Модерация"; RenderPage(); }));
                    var detailPanel = new StackPanel { Spacing = 6, Visibility = Visibility.Collapsed };
                    var detailButton = Button("Открыть карточку администратора", async () =>
                    {
                        detailPanel.Visibility = Visibility.Visible;
                        detailPanel.Children.Clear();
                        detailPanel.Children.Add(new TextBlock { Text = "Загрузка разрешённых данных…", Foreground = Brush(UiTokens.MutedText) });
                        try
                        {
                            var detail = await account.GetAdminUserDetailsAsync(user.AccountId);
                            var info = detail.GetProperty("account");
                            var permissions = detail.GetProperty("permissions");
                            var lines = new List<string>
                            {
                                $"ASTAT ID: #{AdminValue(info, "astatId")} · UUID: {AdminValue(info, "accountId")}",
                                $"Роль: {RoleCatalog.RussianName(AdminValue(info, "role"))} · профессиональный статус: {AdminValue(info, "professionalStatus")}",
                                $"Email подтверждён: {AdminValue(info, "emailConfirmed")} · регистрация: {AdminValue(info, "createdAt")}",
                                $"Модерация: {AdminValue(info, "blocked")} · проверка: {AdminValue(info, "reviewRequired")} · предупреждений: {user.WarningCount}"
                            };
                            if (permissions.GetProperty("canManageAccounts").GetBoolean())
                            {
                                lines.Add($"Email: {AdminValue(info, "email")} · MFA включена: {AdminValue(info, "mfaEnabled")}");
                                lines.Add($"Последняя активность: {AdminValue(info, "lastActivity")} · активных сессий: {AdminValue(info, "activeSessionCount")}");
                            }
                            detailPanel.Children.Clear();
                            detailPanel.Children.Add(new TextBlock { Text = string.Join("\n", lines), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) });
                            foreach (var group in new[] { ("Сессии", "sessions"), ("История ролей", "roleHistory"), ("История модерации", "moderationHistory"), ("История профессиональных статусов", "professionalStatusHistory") })
                            {
                                if (!detail.TryGetProperty(group.Item2, out var entries) || entries.ValueKind != System.Text.Json.JsonValueKind.Array || entries.GetArrayLength() == 0) continue;
                                var recent = entries.EnumerateArray().Take(8).Select(entry =>
                                {
                                    if (group.Item2 == "sessions") return $"{AdminValue(entry, "deviceName")} · {AdminValue(entry, "lastSeenAt")} · истекает {AdminValue(entry, "expiresAt")}";
                                    if (group.Item2 == "roleHistory") return $"{AdminValue(entry, "createdAt")} · {AdminValue(entry, "oldRole")} → {AdminValue(entry, "newRole")} · {AdminValue(entry, "reason")}";
                                    if (group.Item2 == "professionalStatusHistory") return $"{AdminValue(entry, "createdAt")} · {AdminValue(entry, "oldStatus")} → {AdminValue(entry, "newStatus")} · {AdminValue(entry, "reason")}";
                                    return $"{AdminValue(entry, "createdAt")} · {AdminValue(entry, "action")} · {AdminValue(entry, "reason")}";
                                });
                                detailPanel.Children.Add(new TextBlock { Text = group.Item1 + "\n" + string.Join("\n", recent), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) });
                            }
                            if (permissions.GetProperty("canManageAccounts").GetBoolean())
                            {
                                var notes = await account.GetAdminUserNotesAsync(user.AccountId);
                                var noteList = notes.Take(10).Select(note => $"{AdminValue(note, "createdAt")} · {AdminValue(note, "author")}: {AdminValue(note, "note")}");
                                var noteHistoryText = new TextBlock { Text = notes.Count == 0 ? "Административных заметок пока нет." : "Заметки\n" + string.Join("\n", noteList), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.MutedText) };
                                detailPanel.Children.Add(noteHistoryText);
                                var noteInput = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Приватная административная заметка", PlaceholderText = "3–2000 символов", AcceptsReturn = true, MaxLength = 2000, MinHeight = 72 };
                                detailPanel.Children.Add(noteInput);
                                detailPanel.Children.Add(Button("Добавить заметку", async () =>
                                {
                                    try { await account.AddAdminUserNoteAsync(user.AccountId, noteInput.Text); noteInput.Text = ""; var updatedNotes = await account.GetAdminUserNotesAsync(user.AccountId); noteHistoryText.Text = updatedNotes.Count == 0 ? "Административных заметок пока нет." : "Заметки\n" + string.Join("\n", updatedNotes.Take(10).Select(note => $"{AdminValue(note, "createdAt")} · {AdminValue(note, "author")}: {AdminValue(note, "note")}")); status.Text = "Заметка сохранена и действие записано в аудит."; }
                                    catch (Exception ex) { status.Text = "Не удалось сохранить заметку: " + Explain(ex); }
                                }));
                            }
                        }
                        catch (Exception ex) { detailPanel.Children.Clear(); detailPanel.Children.Add(new TextBlock { Text = "Карточка недоступна: " + Explain(ex), Foreground = Brush(UiTokens.MutedText) }); }
                    });
                    card.Children.Add(detailButton);
                    card.Children.Add(detailPanel);
                    results.Children.Add(card);
                }
            }
            catch (Exception ex) { status.Text = "Поиск пользователей: " + Explain(ex); }
        }
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        toolbar.Children.Add(query); toolbar.Children.Add(searchButton);
        var filters = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 8, 0, 8) };
        filters.Children.Add(statePicker); filters.Children.Add(rolePicker); filters.Children.Add(sortPicker); filters.Children.Add(directionButton); filters.Children.Add(pageSizePicker);
        statePicker.SelectionChanged += async (_, _) => { currentPage = 1; if (!string.IsNullOrWhiteSpace(query.Text)) await Search(); };
        rolePicker.SelectionChanged += async (_, _) => { currentPage = 1; if (!string.IsNullOrWhiteSpace(query.Text)) await Search(); };
        sortPicker.SelectionChanged += async (_, _) => { currentPage = 1; if (!string.IsNullOrWhiteSpace(query.Text)) await Search(); };
        pageSizePicker.SelectionChanged += async (_, _) => { currentPage = 1; if (!string.IsNullOrWhiteSpace(query.Text)) await Search(); };
        var pager = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 0, 0, 8) };
        pager.Children.Add(previousButton); pager.Children.Add(pageInfo); pager.Children.Add(nextButton);
        body.Children.Add(toolbar); body.Children.Add(filters); body.Children.Add(pager); body.Children.Add(results);
        if (!string.IsNullOrWhiteSpace(query.Text)) await Search();
    }

    private async Task BuildProfessionalStatusesAsync()
    {
        if (!vm.CanManageProfessionalStatuses) { Card("Доступ ограничен", "Сервер не предоставил разрешение на управление профессиональными статусами."); return; }
        Card("Профессиональные статусы", "Профессиональный статус хранится отдельно от административной роли. Каждое назначение требует причины и записывается в аудит.");
        var query = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Имя пользователя, ASTAT ID или UUID", Width = 440 };
        var statusPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 320, PlaceholderText = "Выберите статус" };
        var reason = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Основание (обязательно)", PlaceholderText = "Причина изменения, 3–500 символов", Width = 520 };
        var results = new StackPanel { Spacing = 8 };
        var catalogList = new StackPanel { Spacing = 6 };
        var keyBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ключ (custom_...)", PlaceholderText = "custom_researcher", Width = 260 };
        var titleBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Название", Width = 260 };
        var descriptionBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Описание", Width = 360 };
        var colorBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Цвет #RRGGBB", Text = "#38BDF8", MaxLength = 7, Width = 150 };
        var iconBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Иконка", Text = "badge-check", Width = 180 };
        var priorityBox = new NumberBox { Header = "Приоритет", Minimum = 0, Maximum = 1000, Value = 50, Width = 140 };
        string? editingStatusKey = null;
        Guid? selectedId = null;
        string selectedName = "";
        body.Children.Add(new TextBlock { Text = "Каталог статусов", FontSize = 18, Foreground = Brush(UiTokens.Text), Margin = new Thickness(0, 12, 0, 0) });
        body.Children.Add(catalogList);
        body.Children.Add(new TextBlock { Text = "Создать или изменить пользовательский статус", FontSize = 16, Foreground = Brush(UiTokens.Text), Margin = new Thickness(0, 8, 0, 0) });
        body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { keyBox, titleBox, descriptionBox } });
        body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { colorBox, iconBox, priorityBox } });
        body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = {
            Button("Сохранить статус", async () => await SaveStatusAsync()),
            Button("Очистить форму", () => { editingStatusKey = null; keyBox.IsReadOnly = false; keyBox.Text = ""; titleBox.Text = ""; descriptionBox.Text = ""; colorBox.Text = "#38BDF8"; iconBox.Text = "badge-check"; priorityBox.Value = 50; status.Text = "Форма нового статуса."; })
        } });
        body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { query, Button("Найти", async () => await SearchAsync()) } });
        body.Children.Add(new TextBlock { Text = "Каталог", Foreground = Brush(UiTokens.MutedText), Margin = new Thickness(0, 12, 0, 0) });
        body.Children.Add(statusPicker);
        body.Children.Add(reason);
        body.Children.Add(Button("Назначить выбранному аккаунту", async () => await AssignAsync()));
        body.Children.Add(new TextBlock { Text = "Результаты поиска", FontSize = 18, Foreground = Brush(UiTokens.Text), Margin = new Thickness(0, 14, 0, 0) });
        body.Children.Add(results);
        try
        {
            await RefreshCatalogAsync();
        }
        catch (Exception ex) { status.Text = "Не удалось загрузить каталог: " + Safe(ex.Message); return; }

        async Task RefreshCatalogAsync()
        {
            catalogList.Children.Clear(); statusPicker.Items.Clear();
            foreach (var item in await account.GetProfessionalStatusesAsync())
            {
                var key = item.GetProperty("key").GetString() ?? "";
                var title = item.GetProperty("title").GetString() ?? key;
                var isSystem = item.TryGetProperty("isSystem", out var systemValue) && systemValue.GetBoolean();
                statusPicker.Items.Add(new ComboBoxItem { Content = title, Tag = key });
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                row.Children.Add(new TextBlock { Text = $"{title} · {key} · приоритет {item.GetProperty("displayPriority").GetInt32()} · {(isSystem ? "встроенный" : "пользовательский")}", Foreground = Brush(UiTokens.Text), VerticalAlignment = VerticalAlignment.Center, Width = 600 });
                row.Children.Add(Button("История", async () =>
                {
                    try
                    {
                        var history = await account.GetProfessionalStatusCatalogHistoryAsync(key);
                        var lines = history.Count == 0 ? "История пока пуста." : string.Join("\n\n", history.Select(h => $"{h.GetProperty("createdAt").ToString()} · {h.GetProperty("actor").GetString()} · {h.GetProperty("action").GetString()}\n{h.GetProperty("snapshot").GetString()}"));
                        await new ContentDialog { RequestedTheme = ElementTheme.Dark, XamlRoot = Content.XamlRoot, Title = $"История каталога · {title}", Content = new ScrollViewer { Content = new TextBlock { Text = lines, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true }, MaxHeight = 520 }, CloseButtonText = "Закрыть" }.ShowAsync();
                    }
                    catch (Exception ex) { status.Text = "Не удалось загрузить историю каталога: " + Safe(ex.Message); }
                }));
                if (!isSystem)
                {
                    row.Children.Add(Button("Изменить", () => { editingStatusKey = key; keyBox.Text = key; keyBox.IsReadOnly = true; titleBox.Text = title; descriptionBox.Text = item.GetProperty("description").GetString() ?? ""; colorBox.Text = item.GetProperty("color").GetString() ?? "#38BDF8"; iconBox.Text = item.GetProperty("icon").GetString() ?? "badge-check"; priorityBox.Value = item.GetProperty("displayPriority").GetInt32(); status.Text = $"Редактирование {title}; системные статусы защищены."; }));
                    row.Children.Add(Button("Удалить", async () =>
                    {
                        var confirm = new ContentDialog { RequestedTheme = ElementTheme.Dark, XamlRoot = Content.XamlRoot, Title = "Удалить пользовательский статус?", Content = $"Статус «{title}» нельзя удалить, пока он назначен хотя бы одному аккаунту.", PrimaryButtonText = "Удалить", CloseButtonText = "Отмена" };
                        if (await confirm.ShowAsync() != ContentDialogResult.Primary) return;
                        try { await account.DeleteProfessionalStatusAsync(key); status.Text = $"Статус {title} удалён и записан в аудит."; await RefreshCatalogAsync(); }
                        catch (Exception ex) { status.Text = "Удаление отклонено: " + Safe(ex.Message); }
                    }));
                }
                catalogList.Children.Add(new Border { Background = Brush(UiTokens.Card), BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), Padding = new Thickness(8), Child = row });
            }
            if (statusPicker.Items.Count > 0) statusPicker.SelectedIndex = 0;
        }

        async Task SaveStatusAsync()
        {
            var key = keyBox.Text.Trim(); var title = titleBox.Text.Trim(); var description = descriptionBox.Text.Trim(); var color = colorBox.Text.Trim(); var icon = iconBox.Text.Trim();
            if ((editingStatusKey is null && !System.Text.RegularExpressions.Regex.IsMatch(key, "^custom_[A-Za-z0-9_]{1,32}$")) || title.Length is < 1 or > 80 || description.Length > 500 || !System.Text.RegularExpressions.Regex.IsMatch(color, "^#[0-9A-Fa-f]{6}$") || icon.Length is < 1 or > 40 || priorityBox.Value is < 0 or > 1000)
            { status.Text = "Проверьте ключ custom_, название, цвет, иконку и приоритет."; return; }
            var request = new ProfessionalStatusDefinitionWriteRequest(editingStatusKey is null ? key : null, title, description, color, icon, (int)priorityBox.Value);
            try
            {
                if (editingStatusKey is null) await account.CreateProfessionalStatusAsync(request);
                else await account.UpdateProfessionalStatusAsync(editingStatusKey, request);
                status.Text = "Каталог сохранён; изменение записано в аудит."; editingStatusKey = null; keyBox.IsReadOnly = false; keyBox.Text = ""; titleBox.Text = ""; descriptionBox.Text = ""; colorBox.Text = "#38BDF8"; iconBox.Text = "badge-check"; priorityBox.Value = 50;
                await RefreshCatalogAsync();
            }
            catch (Exception ex) { status.Text = "Сервер отклонил изменение: " + Safe(ex.Message); }
        }

        async Task SearchAsync()
        {
            results.Children.Clear(); selectedId = null; selectedName = "";
            var term = query.Text.Trim();
            if (term.Length < 2) { status.Text = "Введите не менее двух символов для поиска."; return; }
            try
            {
                var users = await account.SearchProfessionalStatusUsersAsync(term);
                if (users.Count == 0) { Card("Совпадений нет", "Проверьте имя пользователя, ASTAT ID или UUID."); return; }
                foreach (var user in users)
                {
                    var id = user.GetProperty("accountId").GetGuid();
                    var name = user.GetProperty("userName").GetString() ?? "";
                    var role = user.GetProperty("role").GetString() ?? "";
                    var current = user.GetProperty("professionalStatus").GetString() ?? "";
                    var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
                    row.Children.Add(new TextBlock { Text = $"{name} · {role} · статус: {current}", Foreground = Brush(UiTokens.Text), VerticalAlignment = VerticalAlignment.Center });
                    row.Children.Add(Button("Выбрать", () => { selectedId = id; selectedName = name; status.Text = $"Выбран {name}; роль {role} не меняется."; }));
                    row.Children.Add(Button("История", async () =>
                    {
                        try
                        {
                            var history = await account.GetProfessionalStatusHistoryAsync(id);
                            var lines = history.Count == 0 ? "История пока пуста." : string.Join("\n\n", history.Select(h => $"{h.GetProperty("createdAt").ToString()} · {h.GetProperty("actor").GetString()}\n{h.GetProperty("oldStatus").GetString()} → {h.GetProperty("newStatus").GetString()}\n{h.GetProperty("reason").GetString()}"));
                            await new ContentDialog { RequestedTheme = ElementTheme.Dark, XamlRoot = Content.XamlRoot, Title = $"История статуса · {name}", Content = new ScrollViewer { Content = new TextBlock { Text = lines, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true }, MaxHeight = 520 }, CloseButtonText = "Закрыть" }.ShowAsync();
                        }
                        catch (Exception ex) { status.Text = "Не удалось загрузить историю: " + Safe(ex.Message); }
                    }));
                    results.Children.Add(new Border { Background = Brush(UiTokens.Card), BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), Padding = new Thickness(10), Child = row });
                }
                status.Text = $"Найдено: {users.Count}. Выберите аккаунт перед назначением.";
            }
            catch (Exception ex) { status.Text = "Поиск не выполнен: " + Safe(ex.Message); }
        }
        async Task AssignAsync()
        {
            if (selectedId is null) { status.Text = "Сначала выберите аккаунт."; return; }
            if (statusPicker.SelectedItem is not ComboBoxItem selected || selected.Tag is not string key) { status.Text = "Выберите профессиональный статус."; return; }
            if (reason.Text.Trim().Length is < 3 or > 500) { status.Text = "Основание должно содержать от 3 до 500 символов."; return; }
            try
            {
                await account.AssignProfessionalStatusAsync(selectedId.Value, key, reason.Text.Trim());
                status.Text = $"Статус аккаунта {selectedName} обновлён; запись добавлена в аудит.";
                reason.Text = "";
                await SearchAsync();
            }
            catch (Exception ex) { status.Text = "Назначение отклонено сервером: " + Safe(ex.Message); }
        }
    }

    private async Task BuildAdminRolesAsync()
    {
        if (!vm.CanManageRoles) { Card("Доступ ограничен", "Сервер не предоставил разрешение на изменение ролей."); return; }
        Card("Роли и разрешения", "Каталог, отдельные разрешения и история изменений загружаются с сервера. Системные роли защищены; Owner нельзя назначить.");
        var catalogList = new StackPanel { Spacing = 8 };
        IReadOnlyList<JsonElement> roleCatalog = [];
        body.Children.Add(new TextBlock { Text = "Каталог ролей", FontSize = 18, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.Text) });
        body.Children.Add(catalogList);
        var keyBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ключ новой роли (custom_...)", PlaceholderText = "custom_support" };
        var titleBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Название", PlaceholderText = "Специалист поддержки" };
        var descriptionBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Описание", PlaceholderText = "Область ответственности роли" };
        var colorBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Цвет #RRGGBB", Text = UiTokens.Info, MaxLength = 7 };
        var iconBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Ключ иконки", Text = "shield" };
        var priorityBox = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Приоритет (ниже вашего)", Text = "100" };
        var assignableBox = new CheckBox { Content = "Разрешить назначение", IsChecked = true };
        string? editingRoleKey = null;
        string[] permissionKeys = ["ModerateCommunity", "ManageUsers", "ManageAccounts", "ManageRoles", "ManageCommunitySettings", "ViewAuditLogs", "ManageSupport", "ManageContent", "ManageAcademy", "ManageSecurity", "ManageProfessionalStatuses"];
        var permissionChecks = new StackPanel { Spacing = 4 };
        foreach (var permission in permissionKeys)
            permissionChecks.Children.Add(new CheckBox { Content = permission, Tag = permission });
        Button saveRoleButton = null!;
        saveRoleButton = Button("Создать роль", async () =>
        {
            if (!int.TryParse(priorityBox.Text, out var priority)) { status.Text = "Введите целый приоритет роли."; return; }
            var permissions = permissionChecks.Children.OfType<CheckBox>().Where(check => check.IsChecked == true)
                .Select(check => check.Tag as string).Where(value => value is not null).Cast<string>().ToArray();
            var request = new RoleDefinitionWriteRequest(editingRoleKey is null ? keyBox.Text.Trim() : null,
                titleBox.Text.Trim(), descriptionBox.Text.Trim(), colorBox.Text.Trim(), iconBox.Text.Trim(), priority, permissions,
                assignableBox.IsChecked == true);
            var reauthentication = await PromptAdminReauthenticationAsync(editingRoleKey is null ? "Подтвердите создание роли" : "Подтвердите изменение роли");
            if (reauthentication is null) return;
            request = request with { ReauthPassword = reauthentication.Value.Password, ReauthTotpCode = reauthentication.Value.TotpCode };
            try
            {
                if (editingRoleKey is null) await account.CreateRoleAsync(request);
                else await account.UpdateRoleAsync(editingRoleKey, request);
                status.Text = editingRoleKey is null ? "Роль создана; запись сохранена в истории." : "Роль обновлена; изменение сохранено в истории.";
                editingRoleKey = null; keyBox.IsEnabled = true; keyBox.Text = ""; titleBox.Text = ""; descriptionBox.Text = "";
                colorBox.Text = UiTokens.Info; iconBox.Text = "shield"; priorityBox.Text = "100"; assignableBox.IsChecked = true;
                foreach (var check in permissionChecks.Children.OfType<CheckBox>()) check.IsChecked = false;
                saveRoleButton.Content = "Создать роль";
                await LoadCatalog();
            }
            catch (Exception ex) { status.Text = "Сохранение роли: " + Explain(ex); }
        });
        async Task LoadCatalog()
        {
            try
            {
                var roles = await account.GetRoleCatalogAsync();
                roleCatalog = roles;
                catalogList.Children.Clear();
                foreach (var definition in roles)
                {
                    var key = definition.GetProperty("key").GetString() ?? "";
                    var title = definition.GetProperty("title").GetString() ?? key;
                    var description = definition.GetProperty("description").GetString() ?? "";
                    var priority = definition.GetProperty("priority").GetInt32();
                    var isSystem = definition.GetProperty("isSystem").GetBoolean();
                    var permissions = definition.GetProperty("permissions").EnumerateArray().Select(value => value.GetString() ?? "").ToArray();
                    var card = new StackPanel { Spacing = 6, Padding = new Thickness(12), Background = Brush(UiTokens.Card) };
                    card.Children.Add(new TextBlock { Text = $"{title} · {key} · приоритет {priority}{(isSystem ? " · системная" : "")}", FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap });
                    card.Children.Add(new TextBlock { Text = description + "\nРазрешения: " + (permissions.Length == 0 ? "нет" : string.Join(", ", permissions)), Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap });
                    var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                    actions.Children.Add(Button("История", async () =>
                    {
                        try
                        {
                            var history = await account.GetRoleHistoryAsync(key);
                            var text = history.Count == 0 ? "История пока пуста." : string.Join("\n\n", history.Select(item =>
                                $"{item.GetProperty("action").GetString()} · {item.GetProperty("createdAt").ToString()} · {item.GetProperty("actor").GetString()}\n{(item.GetProperty("snapshot").ValueKind == JsonValueKind.Null ? "" : item.GetProperty("snapshot").ToString())}"));
                            await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = $"История роли · {title}", Content = new ScrollViewer { Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true }, MaxHeight = 560 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot }.ShowAsync();
                        }
                        catch (Exception ex) { status.Text = "История роли: " + Explain(ex); }
                    }));
                    if (!isSystem)
                    {
                        actions.Children.Add(Button("Изменить", () =>
                        {
                            editingRoleKey = key; keyBox.Text = key; keyBox.IsEnabled = false; titleBox.Text = title; descriptionBox.Text = description;
                            colorBox.Text = definition.GetProperty("color").GetString() ?? UiTokens.Info;
                            iconBox.Text = definition.GetProperty("icon").GetString() ?? "shield"; priorityBox.Text = priority.ToString();
                            assignableBox.IsChecked = definition.GetProperty("assignable").GetBoolean();
                            foreach (var check in permissionChecks.Children.OfType<CheckBox>()) check.IsChecked = permissions.Contains(check.Tag as string ?? "", StringComparer.Ordinal);
                            saveRoleButton.Content = "Сохранить изменения"; status.Text = $"Редактируется роль {key}. Приоритет можно сохранить или понизить.";
                        }));
                        actions.Children.Add(Button("Удалить", async () =>
                        {
                            var answer = await new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Удалить пользовательскую роль?", Content = $"{title} ({key}). Назначенную роль удалить нельзя.", PrimaryButtonText = "Удалить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot }.ShowAsync();
                            if (answer != ContentDialogResult.Primary) return;
                            var reauthentication = await PromptAdminReauthenticationAsync("Подтвердите удаление пользовательской роли");
                            if (reauthentication is null) return;
                            try { await account.DeleteRoleAsync(key, reauthentication.Value.Password, reauthentication.Value.TotpCode); status.Text = "Роль удалена; история изменений сохранена."; await LoadCatalog(); }
                            catch (Exception ex) { status.Text = "Удаление роли: " + Explain(ex); }
                        }));
                    }
                    card.Children.Add(actions); catalogList.Children.Add(card);
                }
            }
            catch (Exception ex) { catalogList.Children.Add(new TextBlock { Text = "Каталог ролей недоступен: " + Explain(ex), Foreground = Brush(UiTokens.MutedText), TextWrapping = TextWrapping.Wrap }); }
        }
        body.Children.Add(new TextBlock { Text = "Создание и настройка пользовательской роли", FontSize = 18, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush(UiTokens.Text) });
        body.Children.Add(keyBox); body.Children.Add(titleBox); body.Children.Add(descriptionBox);
        var roleAppearance = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        roleAppearance.Children.Add(colorBox); roleAppearance.Children.Add(iconBox); roleAppearance.Children.Add(priorityBox);
        body.Children.Add(roleAppearance); body.Children.Add(new TextBlock { Text = "Разрешения", Foreground = Brush(UiTokens.MutedText) });
        body.Children.Add(permissionChecks); body.Children.Add(assignableBox); body.Children.Add(saveRoleButton);
        await LoadCatalog();
        var query = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Имя, email, ASTAT ID или UUID", MinWidth = 360 };
        var results = new StackPanel { Spacing = 8 };
        async Task Search()
        {
            if (string.IsNullOrWhiteSpace(query.Text)) { status.Text = "Введите запрос для поиска пользователя."; return; }
            try
            {
                var users = await account.SearchUsersAsync(query.Text.Trim()); results.Children.Clear();
                if (users.Count == 0) { results.Children.Add(new TextBlock { Text = "Пользователи не найдены.", Foreground = Brush(UiTokens.MutedText) }); return; }
                foreach (var user in users)
                {
                    var row = new StackPanel { Spacing = 7, Padding = new Thickness(12), Background = Brush(UiTokens.Card) };
                    row.Children.Add(new TextBlock { Text = $"{user.UserName} · #{user.AstatId:D15} · текущая роль: {string.Join(", ", user.Roles.Select(RoleCatalog.RussianName))}", Foreground = Brush(UiTokens.Text), TextWrapping = TextWrapping.Wrap });
                    var role = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 220 };
                    Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(role, $"Новая роль пользователя {user.UserName}");
                    foreach (var definition in roleCatalog.Where(item => item.GetProperty("assignable").GetBoolean()))
                    {
                        var key = definition.GetProperty("key").GetString() ?? "";
                        var title = definition.GetProperty("title").GetString() ?? key;
                        role.Items.Add(new ComboBoxItem { Content = $"{title} · {key}", Tag = key });
                    }
                    var current = user.Roles.FirstOrDefault() ?? "Member";
                    role.SelectedIndex = role.Items.OfType<ComboBoxItem>().ToList().FindIndex(option => option.Tag as string == current);
                    if (role.SelectedIndex < 0 && role.Items.Count > 0) role.SelectedIndex = 0;
                    row.Children.Add(role);
                    row.Children.Add(Button("Назначить роль", async () =>
                    {
                        if (role.SelectedItem is not ComboBoxItem selected || selected.Tag is not string roleId) return;
                        var reauthentication = await PromptAdminReauthenticationAsync("Подтвердите назначение роли"); if (reauthentication is null) return;
                        try { await account.AssignRoleAsync(user.UserName, roleId, reauthentication.Value.Password, reauthentication.Value.TotpCode); status.Text = "Роль изменена и записана в аудит."; await Search(); }
                        catch (Exception ex) { status.Text = "Назначение роли: " + Explain(ex); }
                    }));
                    results.Children.Add(row);
                }
            }
            catch (Exception ex) { status.Text = "Поиск для управления ролями: " + Explain(ex); }
        }
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        toolbar.Children.Add(query); toolbar.Children.Add(Button("Найти", async () => await Search()));
        body.Children.Add(toolbar); body.Children.Add(results);
    }

    private async Task BuildCommunitySettingsAsync()
    {
        if (vm.ServerCapabilities?.CanManageCommunitySettings != true)
        {
            Card("Доступ ограничен", "Сервер не предоставил разрешение на управление настройками сообщества.");
            return;
        }

        Card("Настройки сообщества", "Политики публикации каналов загружаются с сервера. Owner сохраняет доступ при любой политике.");
        try
        {
            var channels = await api.GetAdminChannelPoliciesAsync();
            var roles = await api.GetCommunityRoleCatalogAsync();
            var statuses = await api.GetProfessionalStatusCatalogAsync();
            var choices = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var role in roles.Where(role => role.Assignable && !string.Equals(role.Key, "Owner", StringComparison.Ordinal)))
                choices[role.Key] = $"Роль · {role.Title} ({role.Key})";
            foreach (var item in statuses)
                choices[item.Key] = choices.TryGetValue(item.Key, out var existing)
                    ? $"Роль или статус · {item.Title} ({item.Key})"
                    : $"Профессиональный статус · {item.Title} ({item.Key})";

            if (channels.Count == 0)
            {
                Card("Каналов пока нет", "Сервер не вернул ни одного канала сообщества.");
                return;
            }

            foreach (var channel in channels)
            {
                var mode = new ComboBox
                {
                    RequestedTheme = ElementTheme.Dark,
                    Background = Brush(UiTokens.Canvas),
                    Foreground = Brush(UiTokens.Text),
                    BorderBrush = Brush(UiTokens.CardBorder),
                    MinWidth = 210,
                    PlaceholderText = "Режим публикации"
                };
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(mode, $"Режим публикации канала {channel.Title}");
                foreach (var option in new[] { ("Everyone", "Все участники"), ("Admin", "Только администрация"), ("Moderator", "Модераторы и выше"), ("Selected", "Выбранные роли и статусы") })
                    mode.Items.Add(new ComboBoxItem { Content = option.Item2, Tag = option.Item1 });
                mode.SelectedIndex = channel.PostMode switch { "Admin" => 1, "Moderator" => 2, "Selected" => 3, _ => 0 };

                var closed = new CheckBox
                {
                    Content = "Закрытый канал",
                    IsChecked = channel.IsClosed,
                    Foreground = Brush(UiTokens.Text)
                };
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(closed, $"Закрытый канал {channel.Title}");

                var roleList = new StackPanel { Spacing = 3 };
                var selected = new HashSet<string>(channel.AllowedRoles ?? [], StringComparer.Ordinal);
                foreach (var choice in choices)
                {
                    var check = new CheckBox { Content = choice.Value, IsChecked = selected.Contains(choice.Key), Foreground = Brush(UiTokens.Text) };
                    check.Tag = choice.Key;
                    roleList.Children.Add(check);
                }
                var roleScroll = new ScrollViewer
                {
                    Content = roleList,
                    MaxHeight = 190,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                    Visibility = channel.PostMode == "Selected" ? Visibility.Visible : Visibility.Collapsed,
                    Margin = new Thickness(0, 4, 0, 4)
                };
                mode.SelectionChanged += (_, _) => roleScroll.Visibility =
                    (mode.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "Selected" ? Visibility.Visible : Visibility.Collapsed;

                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                row.Children.Add(mode);
                row.Children.Add(closed);
                var save = Button("Сохранить политику", async () =>
                {
                    var postMode = (mode.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Everyone";
                    var allowed = roleList.Children.OfType<CheckBox>()
                        .Where(check => check.IsChecked == true && check.Tag is string)
                        .Select(check => (string)check.Tag)
                        .ToArray();
                    try
                    {
                        await api.UpdateChannelPolicyAsync(channel.Slug, postMode, allowed, closed.IsChecked == true);
                        status.Text = $"Политика канала «{channel.Title}» сохранена и записана в аудит.";
                    }
                    catch (Exception ex) { status.Text = "Не удалось сохранить политику: " + Explain(ex); }
                });
                row.Children.Add(save);
                Card(channel.Title + (channel.IsClosed ? " · закрытый" : ""), "Режим публикации и доступ к каналу определяет сервер.");
                body.Children.Add(row);
                body.Children.Add(roleScroll);
            }
        }
        catch (Exception ex) { Card("Настройки сообщества недоступны", Explain(ex)); }
    }

    private async Task BuildAdminAuditAsync()
    {
        if (!vm.CanViewAuditLogs) { Card("Доступ ограничен", "Сервер не предоставил разрешение на просмотр журнала аудита."); return; }
        Card("Журнал аудита", "Поиск и фильтрация серверных административных событий.");
        var query = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Инициатор, цель, причина", MaxLength = 120, Width = 260 };
        var action = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 190 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(action, "Фильтр действий аудита");
        foreach (var item in new[] { ("Все действия", ""), ("Изменение роли", "role_changed"), ("Предупреждения", "warn"), ("Блокировки", "block"), ("Временные блокировки", "suspend"), ("Ограничения чата", "mute"), ("Поддержка", "support"), ("Профессиональный статус", "professional_status") })
            action.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
        action.SelectedIndex = 0;
        var results = new StackPanel { Spacing = 6 };
        var pageText = new TextBlock { Foreground = Brush(UiTokens.TextSecondary), VerticalAlignment = VerticalAlignment.Center };
        var page = 1;
        Func<Task> refresh = () => Task.CompletedTask;
        var previous = Button("← Назад", async () => { page = Math.Max(1, page - 1); await refresh(); });
        var next = Button("Далее →", async () => { page++; await refresh(); });
        async Task Refresh()
        {
            results.Children.Clear();
            try
            {
                var selectedAction = (action.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
                var data = await account.AdminAuditAsync(query.Text, selectedAction, page);
                var pages = Math.Max(1, (int)Math.Ceiling(data.Total / (double)data.PageSize));
                page = data.Page; pageText.Text = $"{data.Total} событий · стр. {page} из {pages}";
                previous.IsEnabled = page > 1; next.IsEnabled = page < pages;
                if (data.Items.Count == 0) { results.Children.Add(CreateCard("Событий нет", "Измените запрос или действие.", new Thickness(0, 0, 0, 4))); return; }
                foreach (var entry in data.Items)
                {
                    var values = AdminValue(entry, "oldValue") != "—" || AdminValue(entry, "newValue") != "—"
                        ? $"\nИзменение: {AdminValue(entry, "oldValue")} → {AdminValue(entry, "newValue")}" : "";
                    results.Children.Add(CreateCard($"{AdminValue(entry, "action")} · {AdminValue(entry, "createdAt")}", $"Инициатор: {AdminValue(entry, "actor")}\nЦель: {AdminValue(entry, "target")}\nОснование: {AdminValue(entry, "reason")}{values}", new Thickness(0, 0, 0, 4)));
                }
            }
            catch (Exception ex) { results.Children.Add(CreateCard("Журнал аудита недоступен", Explain(ex), new Thickness(0, 0, 0, 4))); }
        }
        refresh = Refresh;
        var find = Button("Найти", async () => { page = 1; await Refresh(); });
        var controls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 0, 0, 8) };
        controls.Children.Add(query); controls.Children.Add(action); controls.Children.Add(find);
        var pager = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 8, 0, 0) };
        pager.Children.Add(previous); pager.Children.Add(pageText); pager.Children.Add(next);
        body.Children.Add(controls); body.Children.Add(results); body.Children.Add(pager);
        await Refresh();
    }

    private static string AdminValue(JsonElement value, string property) =>
        value.ValueKind == JsonValueKind.Object && value.TryGetProperty(property, out var found) && found.ValueKind != JsonValueKind.Null
            ? found.ToString() : "—";

    private async Task BuildModerationAsync()
    {
        if (!vm.CanModerateCommunity) { Card("Доступ ограничен", "Сервер не предоставил право на модерацию."); return; }
        try
        {
            var reports=await api.GetReportsAsync();foreach(var r in reports){Card($"Жалоба чата #{r.Id} • #{r.MessageId} • {r.Channel}",$"Причина: {r.Reason}\n{r.Body}\nОтправитель: {r.Reporter} • #{r.ReporterAstatId:D15}");body.Children.Add(Button("Закрыть жалобу чата",async()=>{var reason=await Prompt("Решение модератора","Проверено");if(string.IsNullOrWhiteSpace(reason))return;try{await api.ResolveChatReportAsync(r.Id,reason);page="Модерация";RenderPage();}catch(Exception ex){status.Text=Safe(ex.Message);}}));}
            var forumReports=await api.GetForumReportsAsync();foreach(var r in forumReports){Card($"Форум • жалоба #{r.Id} • тема #{r.TopicId}",$"{r.Title}\nПричина: {r.Reason}\nОтправитель: {r.Reporter} • #{r.ReporterAstatId:D15}");body.Children.Add(Button("Закрыть жалобу",async()=>{try{await api.ResolveForumReportAsync(r.Id,"Проверено в модерации Desktop");page="Модерация";RenderPage();}catch(Exception ex){status.Text=Safe(ex.Message);}}));}
            var appeals=await api.GetModerationAppealsAsync();Card("Апелляции",$"Ожидают решения: {appeals.Count}");
            foreach(var appeal in appeals)
            {
                string Text(string name)=>appeal.TryGetProperty(name,out var value)&&value.ValueKind==JsonValueKind.String?value.GetString()??"":"";
                long Number(string name)=>appeal.TryGetProperty(name,out var value)&&value.TryGetInt64(out var number)?number:0;
                var name=Text("userName");var id=Number("id");var decision=new ComboBox{RequestedTheme=ElementTheme.Dark,Background=Brush(UiTokens.Canvas),Foreground=Brush(UiTokens.Text),BorderBrush=Brush(UiTokens.CardBorder),Width=140,SelectedIndex=0};
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(decision,$"Решение по апелляции пользователя {name}");decision.Items.Add(new ComboBoxItem{Content="Принять",Tag="accepted"});decision.Items.Add(new ComboBoxItem{Content="Отклонить",Tag="declined"});
                var response=new TextBox{RequestedTheme=ElementTheme.Dark,Background=Brush(UiTokens.Canvas),Foreground=Brush(UiTokens.Text),BorderBrush=Brush(UiTokens.CardBorder),Width=280,MaxLength=1000,PlaceholderText="Ответ пользователю, обязателен"};Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(response,$"Ответ пользователю {name} по апелляции");
                Card($"{name} · апелляция #{id} · {Text("sanction")}",$"Причина санкции: {Text("sanctionReason")}\n\n{Text("message")}\n\nОтправлено: {Text("submittedAt")}");var row=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8};row.Children.Add(decision);row.Children.Add(response);row.Children.Add(Button("Сохранить решение",async()=>{var note=response.Text.Trim();if(note.Length<3){status.Text="Добавьте ответ пользователю.";return;}var confirmed=await new ContentDialog{RequestedTheme=ElementTheme.Dark,Title="Рассмотрение апелляции",Content=$"Сохранить решение для {name}?",PrimaryButtonText="Сохранить",CloseButtonText="Отмена",DefaultButton=ContentDialogButton.Primary,XamlRoot=Content.XamlRoot}.ShowAsync();if(confirmed!=ContentDialogResult.Primary)return;var reauthentication=await PromptAdminReauthenticationAsync("Подтвердите решение по апелляции");if(reauthentication is null)return;try{await api.ReviewModerationAppealAsync(id,(decision.SelectedItem as ComboBoxItem)?.Tag?.ToString()??"declined",note,new AdminReauthenticationRequest(reauthentication.Value.Password,reauthentication.Value.TotpCode));status.Text="Решение сохранено в аудите.";page="Модерация";RenderPage();}catch(Exception ex){status.Text=Safe(ex.Message);}}));body.Children.Add(row);
            }
            if(reports.Count==0&&forumReports.Count==0)Card("Очередь пуста","Новых жалоб нет.");
            await BuildUserModerationAsync();
        }
        catch (Exception ex) { Card("Модерация недоступна", Safe(ex.Message)); }
    }

    private async Task BuildUserModerationAsync()
    {
        Card("Каталог пользователей","Поиск по имени пользователя, адресу эл. почты, ASTAT ID или UUID. Каждое изменение подтверждает или отклоняет сервер.");
        var query=new TextBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),Width=340,PlaceholderText="Имя, ASTAT ID или UUID",Text=pendingAdminSearch??""};pendingAdminSearch=null;var results=new StackPanel{Spacing=8};
        IReadOnlyList<JsonElement>? assignableRoles = null;
        string? roleCatalogError = null;
        async Task<IReadOnlyList<JsonElement>> GetAssignableRolesAsync()
        {
            if (assignableRoles is not null) return assignableRoles;
            try
            {
                assignableRoles = (await account.GetRoleCatalogAsync())
                    .Where(definition => definition.TryGetProperty("assignable", out var assignable) && assignable.ValueKind == JsonValueKind.True)
                    .ToArray();
            }
            catch (Exception ex) { roleCatalogError = Explain(ex); assignableRoles = []; }
            return assignableRoles;
        }
        async Task Search()
        {
            var term=query.Text.Trim();if(term.Length<2){status.Text="Введите минимум два символа для поиска.";return;}
            try
            {
                var users=await account.SearchUsersAsync(term);results.Children.Clear();
                if(users.Count==0){results.Children.Add(new TextBlock{Text="Пользователи не найдены.",Foreground=Brush(UiTokens.TextMuted)});return;}
                foreach(var user in users)
                {
                    var card=new StackPanel{Background=Brush(UiTokens.Surface),Padding=new Thickness(12),Spacing=7};
                    card.Children.Add(new TextBlock{Text=$"{user.UserName} · #{user.AstatId:D15} · {user.RoleSummary}",Foreground=Brush(UiTokens.AccentBright),FontSize=16});
                    card.Children.Add(new TextBlock{Text=$"{user.Email}{(user.EmailConfirmed?"":" · email не подтверждён")} · {user.ModerationStatus} · {user.WarningSummary}",Foreground=Brush(UiTokens.TextBright),TextWrapping=TextWrapping.Wrap});
                    if(user.IsBlocked&&!string.IsNullOrWhiteSpace(user.BlockReason))card.Children.Add(new TextBlock{Text="Причина блокировки: "+user.BlockReason,Foreground=Brush(UiTokens.Error),TextWrapping=TextWrapping.Wrap});
                    if(user.ReviewRequired&&!string.IsNullOrWhiteSpace(user.ReviewReason))card.Children.Add(new TextBlock{Text="Требуется проверка: "+user.ReviewReason,Foreground=Brush(UiTokens.WarningBright),TextWrapping=TextWrapping.Wrap});
                    var row=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6};var action=new ComboBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),Width=190,SelectedIndex=0};
                    Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(action, $"Действие модерации для {user.UserName}");
                    foreach(var item in new[]{("Предупредить","warn"),("Временная блокировка","suspend"),("Постоянная блокировка","block"),("Ограничить сообщения","mute"),("Снять ограничение","unmute"),("Снять блокировку","unblock"),("Отозвать сессии","revoke_sessions")})action.Items.Add(new ComboBoxItem{Content=item.Item1,Tag=item.Item2});
                    var duration=new TextBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),Width=80,Text="60",PlaceholderText="Минут"};var reason=new TextBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),Width=200,PlaceholderText="Причина, обязательна",MaxLength=500};row.Children.Add(action);row.Children.Add(duration);row.Children.Add(reason);
                    row.Children.Add(Button("Применить",async()=>
                    {
                        var why=reason.Text.Trim();if(why.Length<3){status.Text="Укажите причину (не менее 3 символов).";return;}
                        var selected=(action.SelectedItem as ComboBoxItem)?.Tag?.ToString()??"warn";int? minutes=null;
                        if(selected is "suspend" or "mute"){if(!int.TryParse(duration.Text,out var parsed)||parsed<1||parsed>(selected=="mute"?43200:525600)){status.Text="Срок должен быть от 1 минуты до максимума API.";return;}minutes=parsed;}
                        (string Password,string? TotpCode)? reauthentication=null;
                        if(selected is "block" or "unblock" or "revoke_sessions"){reauthentication=await PromptAdminReauthenticationAsync("Подтвердите критическое действие модерации");if(reauthentication is null)return;}
                        try{await account.ModerateUserAsync(new ModerationRequest(user.UserName,selected,why,minutes,reauthentication?.Password,reauthentication?.TotpCode));status.Text="Действие применено и записано в журнал аудита.";await Search();}catch(Exception ex){status.Text="Модерация: "+Explain(ex);}
                    }));
                    if(vm.IsOwner||vm.CanManageRoles)
                    {
                        var definitions = await GetAssignableRolesAsync();
                        if (definitions.Count == 0)
                        {
                            card.Children.Add(new TextBlock { Text = roleCatalogError is null ? "Нет доступных для назначения ролей." : "Каталог ролей недоступен: " + roleCatalogError, Foreground = Brush(UiTokens.WarningBright), TextWrapping = TextWrapping.Wrap });
                        }
                        else
                        {
                            var role=new ComboBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),Width=220,PlaceholderText="Назначить роль"};
                            foreach (var definition in definitions)
                            {
                                var key = definition.TryGetProperty("key", out var keyValue) ? keyValue.GetString() ?? "" : "";
                                if (key.Length == 0) continue;
                                var title = definition.TryGetProperty("title", out var titleValue) ? titleValue.GetString() ?? key : key;
                                role.Items.Add(new ComboBoxItem { Content = $"{title} · {key}", Tag = key });
                            }
                            var current = user.Roles.FirstOrDefault();
                            role.SelectedIndex = role.Items.OfType<ComboBoxItem>().ToList().FindIndex(option => option.Tag as string == current);
                            row.Children.Add(role);
                            row.Children.Add(Button("Назначить",async()=>{if(role.SelectedItem is not ComboBoxItem selected||selected.Tag is not string roleKey){status.Text="Выберите роль из серверного каталога.";return;}var reauthentication=await PromptAdminReauthenticationAsync("Подтвердите назначение роли");if(reauthentication is null)return;try{await account.AssignRoleAsync(user.UserName,roleKey,reauthentication.Value.Password,reauthentication.Value.TotpCode);status.Text="Роль изменена и записана в аудит.";await Search();}catch(Exception ex){status.Text="Смена роли: "+Explain(ex);}}));
                        }
                    }
                    card.Children.Add(row);results.Children.Add(card);
                }
            }
            catch(Exception ex){results.Children.Clear();results.Children.Add(new TextBlock{Text="Поиск пользователей: "+Explain(ex),Foreground=Brush(UiTokens.Error),TextWrapping=TextWrapping.Wrap});}
        }
        Card("Активная очередь", "Подтверждённые аккаунты с блокировками, ограничениями чата, проверками или предупреждениями.");
        try
        {
            var queue=await api.GetModerationQueueAsync();
            if(queue.Count==0)Card("Очередь пуста","Активных случаев модерации нет.");
            foreach(var item in queue)
            {
                var state=new List<string>();if(item.Blocked)state.Add("Постоянная блокировка");if(item.SuspendedUntil is DateTimeOffset suspended)state.Add("Блокировка до "+suspended.ToLocalTime().ToString("g"));if(item.MutedUntil is DateTimeOffset muted)state.Add("Мут до "+muted.ToLocalTime().ToString("g"));if(item.ReviewRequired)state.Add("Требуется проверка");if(item.WarningCount>0)state.Add("Предупреждений: "+item.WarningCount);
                var row=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8,Margin=new Thickness(0,4,0,4)};
                row.Children.Add(new TextBlock{Text=$"{item.Name} · #{item.AstatId:D15} · {RoleCatalog.RussianName(item.Role)} · {string.Join("; ",state)}",Foreground=Brush(UiTokens.TextBright),TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center});
                if(!string.IsNullOrWhiteSpace(item.ReviewReason??item.LatestWarning))row.Children.Add(new TextBlock{Text=item.ReviewReason??item.LatestWarning,Foreground=Brush(UiTokens.WarningBright),TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center});
                row.Children.Add(Button("Открыть действия",async()=>{query.Text=item.Name;await Search();}));body.Children.Add(row);
            }
        }
        catch(Exception ex){Card("Очередь недоступна",Explain(ex));}
        var toolbar=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8};toolbar.Children.Add(query);toolbar.Children.Add(Button("Найти",async()=>await Search()));body.Children.Add(toolbar);body.Children.Add(results);
    }

    private async Task BuildAcademyAsync()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Academy", "courses.json");
            if (!File.Exists(path)) { Card("Academy недоступна", "В поставке не найден каталог курсов."); return; }
            var catalogJson = await File.ReadAllTextAsync(path);
            if (vm.HasProfileAccount)
            {
                try { catalogJson = (await api.GetAcademyCatalogAsync()).GetRawText(); }
                catch { /* Keep the bundled lesson text when the shared catalog route is unavailable. */ }
            }
            using var document = JsonDocument.Parse(catalogJson);
            var courses = document.RootElement.EnumerateArray().Select((course, index) => (Course: course.Clone(), Index: index)).ToArray();
            var local = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
            var saved = await local.GetSettingAsync("academy:completed-v2") ?? "";
            var completed = new HashSet<string>(saved.Split('\n', StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
            var serverCompleted = new HashSet<string>(StringComparer.Ordinal);
            ProgressionDto? progression = null;
            if (vm.HasProfileAccount)
            {
                try { progression = await api.GetProgressionAsync(); foreach (var completion in progression.Completions) { completed.Add(completion.CourseId); serverCompleted.Add(completion.CourseId); } }
                catch { }
            }
            var synced = progression is not null;
            var progressText = synced ? $" · {LocalizeRank(progression!.Rank)} · {progression.Xp} XP · уровень {progression.Level}" : " · Серверный прогресс пока недоступен";
            Card("ASTAT Academy", $"{completed.Count} из {courses.Length} курсов завершено{progressText}. Локальные отметки сохраняются на устройстве.");
            var ctfDone = new HashSet<string>(progression?.CtfCompletions ?? [], StringComparer.Ordinal);
            foreach (var item in courses)
            {
                var course = item.Course;
                var title = AcademyDisplayText.CourseTitle(course.GetProperty("title").GetString() ?? "Курс");
                var level = course.GetProperty("level").GetString() ?? "INTRO";
                var summary = course.GetProperty("summary").GetString() ?? "";
                var courseId = course.GetProperty("id").GetString() ?? item.Index.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (string.Equals(pendingAcademyCourseId, courseId, StringComparison.Ordinal))
                {
                    pendingAcademyCourseId = null;
                    await OpenAcademyCourseAsync(course, courseId, completed, serverCompleted, local);
                    return;
                }
                var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(15), Spacing = 7, Margin = new Thickness(0, 4, 0, 6) };
                card.Children.Add(new TextBlock { Text = $"{(completed.Contains(courseId) ? "ЗАВЕРШЕНО  ·  " : "")}{AcademyDisplayText.CourseLevel(level)}", Foreground = Brush(UiTokens.AccentBright) });
                card.Children.Add(new TextBlock { Text = title, FontSize = 18, Foreground = Brush(UiTokens.TextPrimary) });
                card.Children.Add(new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.SummaryText) });
                card.Children.Add(Button(completed.Contains(courseId) ? "Повторить урок" : "Начать урок", async () => await OpenAcademyCourseAsync(course, courseId, completed, serverCompleted, local)));
                body.Children.Add(card);
            }
            var ctfPath = Path.Combine(AppContext.BaseDirectory, "Academy", "ctf.json");
            if (File.Exists(ctfPath))
            {
                Card("Изолированная CTF лаборатория", "Только учебные данные из встроенных материалов. Никаких сетевых целей или пользовательской инфраструктуры.");
                using var ctfDoc = JsonDocument.Parse(await File.ReadAllTextAsync(ctfPath));
                foreach (var challenge in ctfDoc.RootElement.EnumerateArray().Select(x => x.Clone()))
                {
                    var challengeId = challenge.GetProperty("id").GetString()!; var isDone = ctfDone.Contains(challengeId);
                    Card($"{AcademyDisplayText.Difficulty(challenge.GetProperty("difficulty").GetString() ?? "")} · {challenge.GetProperty("xp").GetInt32()} XP · {AcademyDisplayText.ChallengeTitle(challenge.GetProperty("title").GetString() ?? "Задание CTF")}", challenge.GetProperty("prompt").GetString() + "\n\n" + challenge.GetProperty("artifact").GetString() + "\n\nПодсказка: " + challenge.GetProperty("hint").GetString());
                    var answer = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = isDone ? "Задание уже завершено" : "Ответ", IsEnabled = !isDone };
                    var result = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Success) };
                    Button submit = null!;
                    submit = Button(isDone ? "✓ Завершено" : "Отправить ответ", async () =>
                    {
                        if (!vm.HasProfileAccount) { result.Text = "Войдите в подтверждённый аккаунт, чтобы сервер проверил ответ и начислил XP."; return; }
                        try
                        {
                            var award = await api.SubmitCtfAsync(challengeId, answer.Text);
                            result.Text = award.AlreadyCompleted ? "Задание уже было зачтено; повторный XP не начислен." : $"Верно · +{award.XpAdded} XP · {LocalizeRank(award.Rank)}, уровень {award.Level}.";
                            ctfDone.Add(challengeId); answer.IsEnabled = false; submit.IsEnabled = false;
                        }
                        catch (Exception ex) { result.Text = "Ответ не принят или CTF API ещё не обновлён: " + Explain(ex); }
                    });
                    body.Children.Add(answer); body.Children.Add(submit); body.Children.Add(result);
                }
            }
        }
        catch (Exception ex) { Card("Academy недоступна", Safe(ex.Message)); }
    }

    private async Task OpenAcademyCourseAsync(JsonElement course, string courseId, HashSet<string> completed, HashSet<string> serverCompleted, AstatRadon.Infrastructure.Persistence.LocalStore local)
    {
        body.Children.Clear();
        body.Children.Add(new TextBlock { Text = "Академия · курс", FontSize = 24, Foreground = Brush(UiTokens.TextPrimary), Margin = new Thickness(0, 0, 0, 12) });
        body.Children.Add(Button("← Все курсы", async () => { page = "Academy"; RenderPage(); await Task.CompletedTask; }));
        var title = AcademyDisplayText.CourseTitle(course.GetProperty("title").GetString() ?? "Курс");
        Card(title, course.GetProperty("summary").GetString() ?? "");
        foreach (var section in course.GetProperty("sections").EnumerateArray())
        {
            var pair = section.EnumerateArray().ToArray(); if (pair.Length != 2) continue;
            var content = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(15), Spacing = 7, Margin = new Thickness(0, 4, 0, 6) };
            content.Children.Add(new TextBlock { Text = pair[0].GetString() ?? "Раздел", FontSize = 17, Foreground = Brush(UiTokens.AccentBright) });
            foreach (var line in pair[1].EnumerateArray()) content.Children.Add(new TextBlock { Text = "• " + line.GetString(), TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.AcademyText) });
            body.Children.Add(content);
        }
        Card("Проверка знаний", course.GetProperty("q").GetString() ?? "Выберите верный ответ.");
        var answers = course.GetProperty("a").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
        int? selectedAnswer = null;
        var result = new TextBlock { Foreground = Brush(UiTokens.Success), Margin = new Thickness(0, 8, 0, 8), TextWrapping = TextWrapping.Wrap };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        Button finish = null!;
        finish = Button(serverCompleted.Contains(courseId) ? "Урок уже учтён на сервере" : completed.Contains(courseId) ? "Синхронизировать прогресс" : "Сохранить прогресс", async () =>
        {
            string? syncMessage = null;
            if (vm.HasProfileAccount)
            {
                try
                {
                    if (selectedAnswer is not int answer) { syncMessage = "Выберите и подтвердите правильный ответ."; return; }
                    var response = await api.CompleteCourseAsync(courseId, answer);
                    syncMessage = response.AlreadyCompleted ? "Курс уже учтён сервером." : response.XpAdded == 75 ? $"Урок +25 XP, тест +50 XP · {LocalizeRank(response.Rank)} · уровень {response.Level}." : $"Сервер записал {response.XpAdded} XP · уровень {response.Level}.";
                    serverCompleted.Add(courseId);
                }
                catch (Exception ex) { syncMessage = $"Серверный прогресс недоступен ({Explain(ex)})."; }
            }
            completed.Add(courseId); await local.SetSettingAsync("academy:completed-v2", string.Join("\n", completed.Order(StringComparer.Ordinal)));
            result.Text = (syncMessage is null ? "Войдите в аккаунт для синхронизации. " : syncMessage + " ") + "Локальная отметка сохранена на устройстве.";
            finish.IsEnabled = false;
        });
        finish.IsEnabled = false;
        for (var i = 0; i < answers.Length; i++)
        {
            var answerIndex = i;
            var choice = Button(answers[i], async () =>
            {
                if (!vm.HasProfileAccount) { result.Text = "Войдите в подтверждённый аккаунт, чтобы проверить ответ и сохранить прогресс."; result.Foreground = Brush(UiTokens.WarningSoft); return; }
                foreach (var button in actions.Children.OfType<Button>()) button.IsEnabled = false;
                try
                {
                    var verdict = await api.CheckAcademyAnswerAsync(courseId, answerIndex);
                    selectedAnswer = verdict.Correct ? answerIndex : null;
                    result.Text = verdict.Correct ? "Верно. Теперь сохраните прогресс этого курса." : "Пока неверно. Перечитайте раздел и попробуйте ещё раз.";
                    result.Foreground = Brush(verdict.Correct ? UiTokens.Success : UiTokens.ErrorSoft);
                    finish.IsEnabled = verdict.Correct && !serverCompleted.Contains(courseId);
                }
                catch (Exception ex) { result.Text = "Проверка ответа недоступна: " + Explain(ex); result.Foreground = Brush(UiTokens.WarningSoft); }
                finally { foreach (var button in actions.Children.OfType<Button>()) button.IsEnabled = true; }
            });
            actions.Children.Add(choice);
        }
        body.Children.Add(actions); body.Children.Add(finish); body.Children.Add(result);
    }

    private async Task BuildRankAsync()
    {
        try
        {
            var progress = await api.GetProgressionAsync();
            Card("ASTAT Rank", $"{LocalizeRank(progress.Rank)} · уровень {progress.Level} · {progress.Xp} XP · ещё {progress.XpToNextLevel} XP до следующего уровня");
            var rankFilters = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 0, 0, 8) };
            var periodFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 180, SelectedIndex = 0 };
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(periodFilter, "Период рейтинга");
            periodFilter.Items.Add(new ComboBoxItem { Content = "Общий · всё время", Tag = "overall" });
            periodFilter.Items.Add(new ComboBoxItem { Content = "Сезон · текущий месяц", Tag = "season" });
            var directionFilter = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Width = 170, SelectedIndex = 0 };
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(directionFilter, "Раздел рейтинга");
            foreach (var item in new[] { ("Общее направление", "overall"), ("Академия", "academy"), ("Испытания CTF", "ctf"), ("Сообщество", "community") }) directionFilter.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
            rankFilters.Children.Add(periodFilter); rankFilters.Children.Add(directionFilter); body.Children.Add(rankFilters);
            var leaderboardText = new TextBlock { Text = "Загрузка рейтинга…", TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) };
            body.Children.Add(new Border { Background = Brush(UiTokens.Card), BorderBrush = Brush(UiTokens.CardBorder), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(16), Margin = new Thickness(0, 0, 0, 8), Child = leaderboardText });
            async Task LoadLeaderboardAsync()
            {
                try
                {
                    var period = (periodFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "overall";
                    var direction = (directionFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "overall";
                    var leaderboard = await api.GetRankLeaderboardAsync(period, direction);
                    leaderboardText.Text = leaderboard.Count == 0 ? "Для выбранного периода и направления пока нет публичных начислений." : string.Join("\n", leaderboard.Select(x => $"#{x.Place}  {x.Username} · #{x.AstatId:D15} · {LocalizeRank(x.Rank)} {x.Level} · {x.Xp} XP"));
                }
                catch (Exception ex) { leaderboardText.Text = "Рейтинг временно недоступен. " + Safe(ex.Message); }
            }
            periodFilter.SelectionChanged += (_, _) => _ = Run(LoadLeaderboardAsync);
            directionFilter.SelectionChanged += (_, _) => _ = Run(LoadLeaderboardAsync);
            await LoadLeaderboardAsync();
            try { var history = await api.GetProgressionHistoryAsync(); Card("История XP", history.Count == 0 ? "Подтверждённых начислений пока нет." : string.Join("\n", history.Select(x => $"+{x.Xp} XP · {ProgressionSourceDisplayText(x.Source)} · {x.CreatedAt.ToLocalTime():g}"))); }
            catch (Exception ex) { Card("История XP", "История временно недоступна. Проверьте соединение и повторите загрузку. " + Safe(ex.Message)); }
        }
        catch (Exception ex) { Card("Данные рейтинга недоступны", Explain(ex)); }
    }

    private async Task BuildAchievementsAsync()
    {
        try
        {
            var progress = await api.GetProgressionAsync();
            if (progress.AchievementProgress is { Count: > 0 } achievementProgress)
            {
                var earnedCount = achievementProgress.Count(item => item.EarnedAt is not null);
                foreach (var group in achievementProgress.GroupBy(item => item.Category))
                {
                    var earnedInGroup = group.Count(item => item.EarnedAt is not null);
                    string lines = string.Join("\n", group.Select(item => $"{AchievementIconGlyph(item.Icon)} {AchievementDisplayText.Title(item.Title)}" +
                        (item.EarnedAt is DateTimeOffset earnedAt
                            ? $" · {AchievementDisplayText.Rarity(item.Rarity)} · получено {earnedAt.ToLocalTime():d}"
                            : $" · {item.Progress}/{item.Target}{(item.Seasonal ? " · сезонное" : item.Limited ? " · ограниченное" : "")} · {item.Condition}")));
                    Card($"{group.Key} · {earnedInGroup}/{group.Count()}", lines);
                }
                Card("Прогресс достижений", $"Подтверждено сервером: {earnedCount} из {achievementProgress.Count}. Условия выполняются только на основе проверенных событий платформы.");
            }
            else
            {
                foreach (var badge in progress.Achievements)
                    Card($"{AchievementIconGlyph(badge.Icon)} {AchievementDisplayText.Title(badge.Title)} · {AchievementDisplayText.Rarity(badge.Rarity)}", badge.Description + $"\nПолучено: {badge.EarnedAt.ToLocalTime():d}");
                if (progress.Achievements.Count == 0) Card("Достижений пока нет", "Они появятся после подтверждённого события платформы.");
            }
        }
        catch (Exception ex) { Card("Данные достижений недоступны", Explain(ex)); }
    }

    private static string AchievementIconGlyph(string? icon) => icon switch
    {
        "graduation-cap" => "🎓", "radar" => "◉", "code-xml" => "‹›", "shield-check" => "⬡",
        "scan-eye" => "◉", "badge-check" => "✪", "bug" => "♧", "scan-search" => "⌕",
        "calendar-check" => "▣", "crown" => "♛", "calendar-days" => "▦", "sparkles" => "✦",
        "shield" => "⬢", "fingerprint" => "◎", "terminal" => "⌘", "flag-triangle-right" => "⚑",
        "flag" => "⚑", "thumbs-up" => "↑", "heart-handshake" => "♡", "messages-square" => "▤",
        "contact-round" => "◌", "snowflake" => "❄", "rocket" => "↗", "lock-keyhole" => "🔒",
        _ => "◇"
    };

    private async Task BuildSupportAsync()
    {
        Card("ASTAT Support", "Обращения сохраняются в общей базе сайта и настольного приложения. Их видят только владелец обращения и уполномоченная администрация.");
        body.Children.Add(Button("＋ Создать обращение", async () =>
        {
            var categories = new[] { ("Техническая проблема", "Technical"), ("Аккаунт", "Account"), ("Безопасность", "Security"), ("Предложение", "Suggestion"), ("Жалоба", "Report"), ("Обжалование блокировки", "Appeal") };
            var picker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), SelectedIndex = 0, MinWidth = 240 };
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(picker, "Категория обращения в поддержку");
            foreach (var item in categories) picker.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
            var priorities = new[] { ("Обычный", "Normal"), ("Низкий", "Low"), ("Высокий", "High"), ("Срочный", "Urgent") };
            var priorityPicker = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), SelectedIndex = 0, MinWidth = 240, Header = "Приоритет" };
            foreach (var item in priorities) priorityPicker.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
            var subject = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Тема", PlaceholderText = "Кратко опишите вопрос" };
            var message = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Header = "Сообщение", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 110, PlaceholderText = "Не отправляйте пароли, коды входа или секретные ключи." };
            var panel = new StackPanel { Spacing = 12 }; panel.Children.Add(picker); panel.Children.Add(priorityPicker); panel.Children.Add(subject); panel.Children.Add(message);
            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Новое обращение", Content = panel, PrimaryButtonText = "Отправить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
            try
            {
                await api.CreateTicketAsync((picker.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Technical", subject.Text, message.Text, priority: (priorityPicker.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Normal");
                status.Text = "Обращение создано"; page = "Support"; RenderPage();
            }
            catch (Exception ex) { status.Text = "Поддержка: " + Explain(ex); }
        }));
        try
        {
            var tickets = await api.GetTicketsAsync();
            try
            {
                var notifications=await api.GetSupportNotificationsAsync();
                foreach(var notification in notifications)
                {
                    var alert=new StackPanel{Background=Brush(UiTokens.AlertSurface),Padding=new Thickness(12),Spacing=5,Margin=new Thickness(0,4,0,4)};
                    var accountNotice=notification.Type=="account"||notification.TicketId<=0&&notification.OperationId is null;
                    var blackOpsNotice=notification.Type=="black_ops"&&notification.OperationId is not null;
                    alert.Children.Add(new TextBlock{Text=blackOpsNotice?$"BLACK OPS · {notification.Subject}":accountNotice?"Уведомление аккаунта":$"Уведомление · #{notification.TicketId} · {notification.Subject}",Foreground=Brush(UiTokens.AccentBright),TextWrapping=TextWrapping.Wrap});
                    alert.Children.Add(new TextBlock{Text=$"{notification.Summary} · {notification.CreatedAt.ToLocalTime():g}",Foreground=Brush(UiTokens.AlertText),TextWrapping=TextWrapping.Wrap});
                    var target=accountNotice||blackOpsNotice?null:tickets.FirstOrDefault(ticket=>ticket.Id==notification.TicketId);
                    if(target is not null)alert.Children.Add(Button("Открыть обращение",async()=>{await api.MarkSupportNotificationReadAsync(notification.Id);await OpenSupportTicketAsync(target);page="Support";RenderPage();}));
                    else if(blackOpsNotice)alert.Children.Add(Button("Открыть BLACK OPS",async()=>{await api.MarkSupportNotificationReadAsync(notification.Id);requestedBlackOperationsOperation=notification.OperationId;page="BLACK OPS";RenderPage();}));
                    else if(accountNotice)alert.Children.Add(Button("Отметить прочитанным",async()=>{await api.MarkSupportNotificationReadAsync(notification.Id);page="Support";RenderPage();}));
                    body.Children.Add(alert);
                }
            }
            catch(Exception ex){Card("Уведомления поддержки недоступны",Explain(ex));}
            if (tickets.Count == 0) Card("Пока нет обращений", "Создайте обращение, если нужна помощь.");
            foreach (var ticket in tickets)
            {
                var card = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(14), Spacing = 6, Margin = new Thickness(0, 5, 0, 5) };
                card.Children.Add(new TextBlock { Text = $"#{ticket.Id}  •  {CommunityDisplayText.TicketStatus(ticket.Status)}  •  {CommunityDisplayText.TicketPriority(ticket.Priority)}", Foreground = Brush(UiTokens.AccentBright) });
                card.Children.Add(new TextBlock { Text = ticket.Subject, FontSize = 18, Foreground = Brush(UiTokens.TextHigh) });
                card.Children.Add(new TextBlock { Text = $"{CommunityDisplayText.TicketCategory(ticket.Category)} · обновлено {ticket.UpdatedAt.ToLocalTime():g} · сообщений {ticket.Messages}", Foreground = Brush(UiTokens.TextMuted) });
                if(vm.CanManageSupport)card.Children.Add(new TextBlock{Text=ticket.Assignee is null?"Ответственный: не назначен":"Ответственный: "+ticket.Assignee,Foreground=Brush(UiTokens.TextMuted)});
                card.Children.Add(Button("Открыть переписку", async () => await OpenSupportTicketAsync(ticket)));
                body.Children.Add(card);
            }
        }
        catch (Exception ex) { Card("Список обращений недоступен", Explain(ex)); }
    }

    private async Task OpenSupportTicketAsync(SupportTicketDto ticket)
    {
        try
        {
            var messages = await api.GetTicketMessagesAsync(ticket.Id);
            var panel = new StackPanel { Spacing = 10 };
            panel.Children.Add(new TextBlock { Text = $"#{ticket.Id} · {ticket.Subject} · {CommunityDisplayText.TicketStatus(ticket.Status)}", FontSize = 19, Foreground = Brush(UiTokens.AccentBright) });
            foreach (var message in messages)
            {
                var item = new StackPanel { Background = Brush(UiTokens.Surface), Padding = new Thickness(12), Spacing = 5 };
                item.Children.Add(new TextBlock { Text = $"{message.Sender}  •  #{message.SenderAstatId:D15}  •  {message.CreatedAt.ToLocalTime():g}", Foreground = Brush(UiTokens.TextMuted) });
                item.Children.Add(new TextBlock { Text = message.Body, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.TextHigh) }); panel.Children.Add(item);
                if(message.AttachmentId is long attachmentId&&message.AttachmentName is string attachmentName)
                    panel.Children.Add(Button("Скачать вложение: "+attachmentName,async()=>await DownloadSupportAttachmentAsync(ticket.Id,attachmentId,attachmentName)));
            }
            if (ticket.Status is not ("Resolved" or "Closed"))
            {
                var reply = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), PlaceholderText = "Ответ…", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 75 };
                panel.Children.Add(reply); panel.Children.Add(Button("Отправить ответ", async () => { await api.PostTicketMessageAsync(ticket.Id, reply.Text); await OpenSupportTicketAsync(ticket); }));
                panel.Children.Add(Button("＋ Приложить .txt / .log / .csv / .json",async()=>await AttachSupportFileAsync(ticket)));
            }
            else if (string.Equals(ticket.Owner, vm.UserName, StringComparison.OrdinalIgnoreCase))
            {
                panel.Children.Add(Button("Переоткрыть обращение", async () =>
                {
                    try { await api.ReopenTicketAsync(ticket.Id); status.Text = "Обращение переоткрыто."; page = "Support"; RenderPage(); }
                    catch (Exception ex) { status.Text = "Не удалось переоткрыть обращение: " + Explain(ex); }
                }));
                var rating = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 200 };
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(rating, "Оценка поддержки от 1 до 5");
                for (var value = 1; value <= 5; value++) rating.Items.Add(new ComboBoxItem { Content = $"{value} / 5", Tag = value });
                rating.SelectedItem = rating.Items.OfType<ComboBoxItem>().FirstOrDefault(option => Equals(option.Tag, ticket.Rating));
                panel.Children.Add(new TextBlock { Text = "Оценка поддержки", Foreground = Brush(UiTokens.TextMuted) });
                panel.Children.Add(rating);
                var ratingStatus = new TextBlock { Text = ticket.Rating is int savedRating ? $"Текущая оценка: {savedRating} / 5" : "Оцените решение обращения от 1 до 5.", Foreground = Brush(UiTokens.TextMuted), TextWrapping = TextWrapping.Wrap };
                panel.Children.Add(ratingStatus);
                panel.Children.Add(Button("Сохранить оценку", async () =>
                {
                    if (rating.SelectedItem is not ComboBoxItem { Tag: int score }) { ratingStatus.Text = "Выберите оценку от 1 до 5."; return; }
                    try { await api.RateSupportTicketAsync(ticket.Id, score); ratingStatus.Text = $"Оценка {score} / 5 сохранена."; }
                    catch (Exception ex) { ratingStatus.Text = "Не удалось сохранить оценку: " + Explain(ex); }
                }));
            }
            if (vm.CanManageSupport)
            {
                var states = new ComboBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), MinWidth = 200 };
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(states, "Новый статус обращения");
                foreach (var state in new[] { "Open", "In Progress", "Waiting for User", "Resolved", "Closed" }) states.Items.Add(new ComboBoxItem { Content = CommunityDisplayText.TicketStatus(state), Tag = state });
                states.SelectedItem = states.Items.OfType<ComboBoxItem>().FirstOrDefault(option => Equals(option.Tag, ticket.Status)); panel.Children.Add(new TextBlock{Text="Статус",Foreground=Brush(UiTokens.TextMuted)});panel.Children.Add(states);
                var priorities=new ComboBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),MinWidth=200};
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(priorities, "Новый приоритет обращения");
                foreach(var priority in new[]{"Low","Normal","High","Urgent"})priorities.Items.Add(new ComboBoxItem { Content = CommunityDisplayText.TicketPriority(priority), Tag = priority });priorities.SelectedItem=priorities.Items.OfType<ComboBoxItem>().FirstOrDefault(option => Equals(option.Tag, ticket.Priority));panel.Children.Add(new TextBlock{Text="Приоритет",Foreground=Brush(UiTokens.TextMuted)});panel.Children.Add(priorities);
                var assignees=new ComboBox{ RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder),MinWidth=300};
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(assignees, "Ответственный за обращение");
                assignees.Items.Add(new ComboBoxItem{Content="Без изменений",Tag="keep"});assignees.Items.Add(new ComboBoxItem{Content="Снять ответственного",Tag="clear"});
                try
                {
                    foreach(var candidate in await api.GetSupportAssigneesAsync())assignees.Items.Add(new ComboBoxItem{Content=$"{candidate.Username} · #{candidate.AstatId:D15} · {RoleCatalog.RussianName(candidate.Role)}",Tag=candidate.Id});
                    if(ticket.AssigneeId is Guid current){var selected=assignees.Items.OfType<ComboBoxItem>().FirstOrDefault(x=>x.Tag is Guid id&&id==current);if(selected is not null)assignees.SelectedItem=selected;}
                }
                catch(Exception ex){status.Text="Список ответственных недоступен: "+Explain(ex);}
                if(assignees.SelectedItem is null)assignees.SelectedIndex=0;panel.Children.Add(new TextBlock{Text="Ответственный сотрудник",Foreground=Brush(UiTokens.TextMuted)});panel.Children.Add(assignees);
                panel.Children.Add(Button("Сохранить статус, приоритет и назначение", async () => { var choice=assignees.SelectedItem as ComboBoxItem;var mode=choice?.Tag as string;var assigned=choice?.Tag is Guid chosen?chosen:(Guid?)null;var statusValue=(states.SelectedItem as ComboBoxItem)?.Tag as string??ticket.Status;var priorityValue=(priorities.SelectedItem as ComboBoxItem)?.Tag as string??ticket.Priority;await api.UpdateTicketAsync(ticket.Id,statusValue,priorityValue,assigned,string.Equals(mode,"clear",StringComparison.Ordinal)); page="Support";RenderPage(); }));
            }
            var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = "Обращение в поддержку", Content = new ScrollViewer { Content = panel, MaxHeight = 620 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
            await dialog.ShowAsync();
        }
        catch (Exception ex) { status.Text = "Обращение: " + Explain(ex); }
    }

    private async Task AttachSupportFileAsync(SupportTicketDto ticket)
    {
        try
        {
            var picker=new FileOpenPicker();foreach(var ext in new[]{".txt",".log",".csv",".json"})picker.FileTypeFilter.Add(ext);
            InitializeWithWindow.Initialize(picker,WindowNative.GetWindowHandle(this));var file=await picker.PickSingleFileAsync();if(file is null)return;
            var properties=await file.GetBasicPropertiesAsync();if(properties.Size is 0 or >131072)throw new InvalidDataException("Разрешены текстовые вложения до 128 КиБ.");
            var buffer=await FileIO.ReadBufferAsync(file);var content=new byte[checked((int)buffer.Length)];using(var reader=Windows.Storage.Streams.DataReader.FromBuffer(buffer))reader.ReadBytes(content);
            await api.UploadTicketAttachmentAsync(ticket.Id,file.Name,content);status.Text="Вложение отправлено; сервер вычислил SHA-256.";await OpenSupportTicketAsync(ticket);
        }
        catch(Exception ex){status.Text="Вложение: "+Explain(ex);}
    }

    private async Task DownloadSupportAttachmentAsync(long ticketId,long attachmentId,string fileName)
    {
        try
        {
            var extension=Path.GetExtension(fileName).ToLowerInvariant();var picker=new FileSavePicker();picker.FileTypeChoices.Add("Текстовый файл",new List<string>{extension});picker.SuggestedFileName=Path.GetFileName(fileName);InitializeWithWindow.Initialize(picker,WindowNative.GetWindowHandle(this));var file=await picker.PickSaveFileAsync();if(file is null)return;
            var content=await api.DownloadTicketAttachmentAsync(ticketId,attachmentId);try{await FileIO.WriteBytesAsync(file,content);status.Text="Вложение сохранено локально.";}finally{CryptographicOperations.ZeroMemory(content);}
        }
        catch(Exception ex){status.Text="Загрузка вложения: "+Explain(ex);}
    }

    private void OverviewCard(string title, string description)
    {
        var card = CreateCard(title, description, new Thickness(5));
        if (overviewCardsGrid is null)
        {
            body.Children.Add(card);
            return;
        }

        overviewCardsGrid.Children.Add(card);
        ArrangeOverviewCards(overviewCardsGrid, overviewCardsGrid.ActualWidth);
    }

    private static void ArrangeOverviewCards(Grid grid, double width)
    {
        var columns = OverviewCardLayoutPolicy.GetColumnCount(width);
        grid.ColumnDefinitions.Clear();
        grid.RowDefinitions.Clear();
        for (var column = 0; column < columns; column++)
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var cards = grid.Children.Count;
        var rows = (cards + columns - 1) / columns;
        for (var row = 0; row < rows; row++)
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        for (var index = 0; index < cards; index++)
        {
            var card = (FrameworkElement)grid.Children[index];
            var (row, column) = OverviewCardLayoutPolicy.GetGridPosition(index, columns);
            Grid.SetRow(card, row);
            Grid.SetColumn(card, column);
        }
    }

    private void Card(string title, string description) => body.Children.Add(CreateCard(title, description, new Thickness(0, 5, 0, 8)));

    private Border CreateCard(string title, string description, Thickness margin)
    {
        var content = new StackPanel { Spacing = 7 };
        content.Children.Add(new TextBlock { Text = LocalizeCardTitle(title), FontSize = 17, Foreground = Brush(UiTokens.Accent) });
        content.Children.Add(new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap, Foreground = Brush(UiTokens.Text) });
        return new Border
        {
            Background = Brush(UiTokens.Card),
            BorderBrush = Brush(UiTokens.CardBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(16),
            Margin = margin,
            Child = content
        };
    }
    private static string LocalizeReleaseChannel(string channel) => channel switch
    {
        "Stable" => "Стабильный",
        "Beta" => "Бета",
        "Alpha" => "Альфа",
        "Experimental" => "Экспериментальный",
        _ => channel
    };

    private static string LocalizeCardTitle(string title) => title switch
    {
        "ASTAT Releases" => "ASTAT · Обновления",
        "ASTAT Roadmap" => "ASTAT · Дорожная карта",
        "ASTAT Intelligence Map" => "ASTAT · Карта разведданных",
        "ASTAT System Status" => "ASTAT · Состояние системы",
        "ASTAT Forum" => "ASTAT · Форум",
        "ASTAT Academy" => "ASTAT · Академия",
        "ASTAT Arsenal" => "ASTAT · Арсенал",
        "ASTAT Support" => "ASTAT · Поддержка",
        "ASTAT Rank" => "Ранг ASTAT",
        "ASTAT Device Trust" => "ASTAT · Доверенные устройства",
        "ASTAT GATEWAY · ВХОД" => "Вход в ASTAT",
        "AstatRadon Intelligence Platform" => "Интеллектуальная платформа AstatRadon",
        "Roadmap временно недоступен" => "Дорожная карта временно недоступна",
        "Dispatch недоступен" => "Новости временно недоступны",
        "Academy недоступна" => "Академия временно недоступна",
        "Admin Overview" => "Обзор панели управления",
        "Identity" => "Профиль",
        _ => title
    };

    private static string ProgressionSourceDisplayText(string? source) => source switch
    {
        "academy_course" => "Курс Академии",
        "forum_helpful" => "Полезный ответ в Форуме",
        "ctf_beginner" => "CTF · начальный уровень",
        "ctf_easy" => "CTF · лёгкий уровень",
        "ctf_medium" => "CTF · средний уровень",
        "ctf_hard" => "CTF · сложный уровень",
        "ctf_expert" => "CTF · экспертный уровень",
        _ => "Подтверждённое событие платформы"
    };

    private static string LocalizeRank(string? rank) => rank switch
    {
        "Recruit" => "Новобранец",
        "Intern" => "Стажёр",
        "Operator" => "Оператор",
        "Researcher" => "Исследователь",
        "Analyst" => "Аналитик",
        "SeniorAnalyst" => "Старший аналитик",
        "Specialist" => "Специалист",
        "Expert" => "Эксперт",
        "LeadExpert" => "Ведущий эксперт",
        "Master" => "Мастер",
        "EliteSpecialist" => "Элитный специалист",
        "Ghost" => "Призрак",
        "Elite" => "Элита",
        "Phantom" => "Фантом",
        "Legend" => "Легенда ASTAT",
        null or "" => "Новобранец",
        _ => rank
    };

    private void ApplyNavigationLayout()
    {
        if (shellRail is null || navigationToggle is null) return;
        if (shellRoot is not null && shellRoot.ColumnDefinitions.Count > 0)
            shellRoot.ColumnDefinitions[0].Width = new GridLength(navigationCollapsed ? 64 : 236);
        shellRail.Padding = navigationCollapsed ? new Thickness(6, 12, 6, 8) : new Thickness(14, 20, 12, 12);
        navigationToggle.Content = navigationCollapsed ? "☰" : "Свернуть меню";
        navigationToggle.HorizontalContentAlignment = navigationCollapsed ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        navigationToggle.Padding = navigationCollapsed ? new Thickness(4, 8, 4, 8) : new Thickness(12, 8, 10, 8);
        ToolTipService.SetToolTip(navigationToggle, navigationCollapsed ? "Развернуть боковую навигацию" : "Свернуть боковую навигацию");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(navigationToggle, DesktopText.Get(navigationCollapsed ? "Shell.ExpandNavigation" : "Shell.CollapseNavigation"));
        foreach (var item in shellRail.Children)
        {
            if (item is TextBlock text) text.Visibility = navigationCollapsed ? Visibility.Collapsed : Visibility.Visible;
            else if (item is Button button && !ReferenceEquals(button, navigationToggle))
            {
                var key = button.Tag as string ?? string.Empty;
                button.Content = navigationCollapsed ? NavigationGlyph(key) : NavigationLabel(key);
                button.HorizontalContentAlignment = navigationCollapsed ? HorizontalAlignment.Center : HorizontalAlignment.Left;
                button.Padding = navigationCollapsed ? new Thickness(4, 9, 4, 9) : new Thickness(12, 9, 10, 9);
            }
            else if (item is Border border) border.Visibility = navigationCollapsed ? Visibility.Collapsed : Visibility.Visible;
        }
        UpdateAdminNavigationVisibility();
    }

    private void ApplyResponsiveShellLayout(double windowWidth)
    {
        if (shellContextColumn is null || shellContext is null) return;
        var gatewayScreen = !vm.HasProfileAccount && !guestMode;
        var showContext = ShellLayoutPolicy.ShouldShowContextPane(windowWidth, gatewayScreen);
        shellContextColumn.Width = new GridLength(showContext ? 236 : 0);
        shellContext.Visibility = showContext ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ApplyMinimumWindowWidth()
    {
        if (AppWindow.Presenter is not OverlappedPresenter presenter) return;
        var scale = Content?.XamlRoot?.RasterizationScale ?? 1d;
        presenter.PreferredMinimumWidth = ShellLayoutPolicy.ResolveMinimumWidthPixels(scale);
    }

    private static bool IsAdminNavigationItem(string item) => AdminNavigationPolicy.IsAdministrativeItem(item);

    private void UpdateAdminNavigationVisibility()
    {
        if (shellRail is null) return;
        foreach (var button in shellRail.Children.OfType<Button>().Where(button => button.Tag is string tag && IsAdminNavigationItem(tag)))
        {
            var allowed = button.Tag is string item &&
                AdminNavigationPolicy.CanAccess(item, vm.HasProfileAccount, vm.ServerCapabilities);
            button.Visibility = allowed ? Visibility.Visible : Visibility.Collapsed;
        }
        var hasVisibleAdminPage = shellRail.Children.OfType<Button>().Any(button => button.Tag is string tag && IsAdminNavigationItem(tag) && button.Visibility == Visibility.Visible);
        foreach (var heading in shellRail.Children.OfType<TextBlock>().Where(text => Equals(text.Tag, "AdminHeading")))
            heading.Visibility = !navigationCollapsed && hasVisibleAdminPage ? Visibility.Visible : Visibility.Collapsed;
        UpdateBlackOperationsNavigationVisibility();
    }

    private void UpdateBlackOperationsNavigationVisibility()
    {
        if (shellRail is null) return;
        foreach (var button in shellRail.Children.OfType<Button>().Where(button => Equals(button.Tag, "BLACK OPS")))
            button.Visibility = blackOperationsEnabled && vm.HasProfileAccount ? Visibility.Visible : Visibility.Collapsed;
    }

    private static string NavigationGlyph(string item) => item switch
    {
        "Workspace" => "⌂", "Arsenal" => "⌘", "Investigations" => "◎", "Intelligence Map" => "◇", "BLACK OPS" => "◈",
        "Nexus" => "◉", "Forum" => "▤", "Dispatch" => "▣", "Identity" => "◌", "Security" => "⛨",
        "Academy" => "⌂", "Achievements" => "⬡", "Leaderboard" => "♜", "Releases" => "↓", "Plans" => "◈",
        "Support" => "✉", "GitHub" => "⌘", "Roadmap" => "↗", "System Status" => "●",
        "Settings" => "⚙", "Local Storage" => "▣", "API Integrations" => "⌘", "Release Management" => "↓", "Account Security" => "⛨", "Official Contacts" => "✉", "Security Policies" => "⛨", "Moderation" => "⚑", "Admin Overview" => "▦", "Users" => "◉", "Roles & Permissions" => "♙", "Professional Statuses" => "◇", "Community Settings" => "⌘", "Audit Logs" => "≡", "Platform Admin" => "⚙", _ => "•"
    };
    private sealed record GlobalSearchHit(string Source, string Title, string Summary, Func<Task> Open);

    private static string NavigationLabel(string item) => item switch
    {
        "Workspace" => DesktopText.Get("Navigation.Workspace"),
        "Arsenal" => DesktopText.Get("Navigation.Arsenal"),
        "Investigations" => DesktopText.Get("Navigation.Investigations"),
        "BLACK OPS" => DesktopText.Get("Navigation.BLACK OPS"),
        "Intelligence Map" => DesktopText.Get("Navigation.Intelligence Map"),
        "Nexus" => DesktopText.Get("Navigation.Nexus"),
        "Forum" => DesktopText.Get("Navigation.Forum"),
        "Dispatch" => DesktopText.Get("Navigation.Dispatch"),
        "Identity" => DesktopText.Get("Navigation.Identity"),
        "Security" => DesktopText.Get("Navigation.Security"),
        "Academy" => DesktopText.Get("Navigation.Academy"),
        "Achievements" => DesktopText.Get("Navigation.Achievements"),
        "Leaderboard" => DesktopText.Get("Navigation.Leaderboard"),
        "Releases" => DesktopText.Get("Navigation.Releases"),
        "Roadmap" => DesktopText.Get("Navigation.Roadmap"),
        "System Status" => DesktopText.Get("Navigation.System Status"),
        "Plans" => DesktopText.Get("Navigation.Plans"),
        "Support" => DesktopText.Get("Navigation.Support"),
        "GitHub" => DesktopText.Get("Navigation.GitHub"),
        "Settings" => DesktopText.Get("Navigation.Settings"),
        "Local Storage" => DesktopText.Get("Navigation.Local Storage"),
        "API Integrations" => DesktopText.Get("Navigation.API Integrations"),
        "Release Management" => DesktopText.Get("Navigation.Release Management"),
        "Account Security" => DesktopText.Get("Navigation.Account Security"),
        "Official Contacts" => DesktopText.Get("Navigation.Official Contacts"),
        "Security Policies" => DesktopText.Get("Navigation.Security Policies"),
        "Политики безопасности" => DesktopText.Get("Navigation.Security Policies"),
        "Настройки" => DesktopText.Get("Navigation.Settings"),
        "Moderation" => DesktopText.Get("Navigation.Moderation"),
        "Модерация" => DesktopText.Get("Navigation.Moderation"),
        "Admin Overview" => DesktopText.Get("Navigation.Admin Overview"),
        "Панель управления" => DesktopText.Get("Navigation.Admin Overview"),
        "Users" => DesktopText.Get("Navigation.Users"),
        "Пользователи" => DesktopText.Get("Navigation.Users"),
        "Roles & Permissions" => DesktopText.Get("Navigation.Roles & Permissions"),
        "Роли и разрешения" => DesktopText.Get("Navigation.Roles & Permissions"),
        "BLACK OPS Access" => DesktopText.Get("Navigation.BLACK OPS Access"),
        "Доступ BLACK OPS" => DesktopText.Get("Navigation.BLACK OPS Access"),
        "Professional Statuses" => DesktopText.Get("Navigation.Professional Statuses"),
        "Профессиональные статусы" => DesktopText.Get("Navigation.Professional Statuses"),
        "Community Settings" => DesktopText.Get("Navigation.Community Settings"),
        "Настройки сообщества" => DesktopText.Get("Navigation.Community Settings"),
        "Audit Logs" => DesktopText.Get("Navigation.Audit Logs"),
        "Журнал аудита" => DesktopText.Get("Navigation.Audit Logs"),
        "Platform Admin" => DesktopText.Get("Navigation.Platform Admin"),
        "Управление платформой" => DesktopText.Get("Navigation.Platform Admin"),
        _ => item
    };
    private Button Button(string text, Action action)
    {
        var b = new Button
        {
            Content = text,
            Background = Brush(UiTokens.SurfaceRaised),
            Foreground = Brush(UiTokens.TextHigh),
            BorderBrush = Brush(UiTokens.BorderLegacy),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(7),
            MinHeight = 36,
            Padding = new Thickness(12, 8, 12, 8),
            UseSystemFocusVisuals = true
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(b, text);
        b.PointerEntered += (_, _) => b.Background = Brush(UiTokens.ButtonHover);
        b.PointerExited += (_, _) => b.Background = Brush(UiTokens.SurfaceRaised);
        b.Click += (_, _) => _ = Run(() => { action(); return Task.CompletedTask; });
        return b;
    }
    private Button Button(string text, Func<Task> action) { var b = Button(text, () => { _ = Run(action); }); return b; }
    private void ShowToast(string message, bool isError)
    {
        toastText.Text = message;
        toast.BorderBrush = Brush(isError ? UiTokens.Error : UiTokens.CardBorder);
        toast.Visibility = Visibility.Visible;
        toastTimer?.Stop();
        toastTimer?.Start();
    }
    private async Task Run(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex)
        {
            App.RecordDiagnosticStage("ui:action-failed");
            try { App.Services.GetService<ILogger<MainWindow>>()?.LogError(ex, "Desktop UI operation failed"); }
            catch { }
            var message = "Операция не выполнена: " + Explain(ex);
            status.Text = message;
            ShowToast(message, isError: true);
        }
    }
    private Task OnUiThreadAsync(Action action)
    {
        if (DispatcherQueue.HasThreadAccess)
        {
            action();
            return Task.CompletedTask;
        }

        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!DispatcherQueue.TryEnqueue(() =>
        {
            try
            {
                action();
                completion.TrySetResult(true);
            }
            catch (Exception exception)
            {
                completion.TrySetException(exception);
            }
        }))
        {
            completion.TrySetException(new InvalidOperationException("Не удалось обновить интерфейс после выхода."));
        }
        return completion.Task;
    }

    private static SolidColorBrush Brush(string value)
    {
        if (value.Length == 7) return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, Convert.ToByte(value[1..3], 16), Convert.ToByte(value[3..5], 16), Convert.ToByte(value[5..7], 16)));
        if (value.Length == 9) return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(Convert.ToByte(value[1..3], 16), Convert.ToByte(value[3..5], 16), Convert.ToByte(value[5..7], 16), Convert.ToByte(value[7..9], 16)));
        throw new ArgumentException("Цвет должен иметь формат #RRGGBB или #AARRGGBB.", nameof(value));
    }
    private static string Safe(string s) => s.Length > 280 ? s[..280] : s;
    private static string Explain(Exception ex) => ex is AccountApiException apiError ? $"HTTP {(int)apiError.StatusCode}: {apiError.Message}" : Safe(ex.Message);
    private static string[] Split(string? s) => (s ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Take(30).ToArray();
    private static async Task<string?> Prompt(string title, string? initial = null)
    {
        var box = new TextBox { RequestedTheme = ElementTheme.Dark, Background = Brush(UiTokens.Canvas), Foreground = Brush(UiTokens.Text), BorderBrush = Brush(UiTokens.CardBorder), Text = initial ?? "", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 42 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(box, title);
        var dialog = new ContentDialog { RequestedTheme = ElementTheme.Dark, Title = title, Content = box, PrimaryButtonText = "Сохранить", CloseButtonText = "Отмена", XamlRoot = App.Services.GetRequiredService<MainWindow>().Content.XamlRoot };
        return await dialog.ShowAsync() == ContentDialogResult.Primary ? box.Text : null;
    }
}
