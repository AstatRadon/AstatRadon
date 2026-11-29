using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using AstatRadon.Desktop.ViewModels;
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
using Microsoft.Extensions.DependencyInjection;
using Windows.Graphics;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;
using Windows.Storage;
using WinRT.Interop;

namespace AstatRadon.Desktop;

public sealed class MainWindow : Window
{
    private static readonly string[] Nav = ["Workspace", "Arsenal", "Investigations", "Nexus", "Forum", "Dispatch", "Identity", "Academy", "Achievements", "Plans", "Support", "GitHub", "Settings", "Moderation"];
    private readonly ShellViewModel vm;
    private readonly AccountClient account;
    private readonly CommunityApiClient api;
    private readonly StackPanel body = new();
    private readonly TextBlock status = new() { Text = "Подключение…", Foreground = Brush("#8B93A7"), Margin = new Thickness(12, 4, 12, 10) };
    private readonly TextBlock accountIdentity = new() { Foreground = Brush("#FF6A35"), VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock contextSession = new() { Foreground = Brush("#FF7040"), TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock pageHeading = new() { Foreground = Brush("#AEB4C3"), FontSize = 13, VerticalAlignment = VerticalAlignment.Center };
    private string page = "Обзор", channel = "general", roleFilter = "all";
    private long? replyId;
    private string? requestedProfile;
    private DispatcherQueueTimer? refreshTimer;
    private bool loading;
    private bool guestMode;

    public MainWindow(ShellViewModel vm, AccountClient account, CommunityApiClient api)
    {
        this.vm = vm; this.account = account; this.api = api;
        Title = "AstatRadon";
        try { AppWindow.Resize(new SizeInt32(1440, 920)); } catch { }
        var root = new Grid { Background = Brush("#090A0E"), RequestedTheme = ElementTheme.Dark };
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(236) });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(236) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var rail = new StackPanel { Background = Brush("#101116"), Padding = new Thickness(14, 20, 12, 12), Spacing = 7 };
        rail.Children.Add(new TextBlock { Text = "AstatRadon", FontSize = 24, FontWeight = Microsoft.UI.Text.FontWeights.Bold, Foreground = Brush("#FF4B16"), Margin = new Thickness(6, 0, 0, 14) });
        rail.Children.Add(new TextBlock { Text = "INTELLIGENCE PLATFORM", FontSize = 10, Foreground = Brush("#737B8F"), Margin = new Thickness(7, 0, 0, 12) });
        foreach (var item in Nav) { var b = new Button { Content = item, HorizontalContentAlignment = HorizontalAlignment.Left, HorizontalAlignment = HorizontalAlignment.Stretch, Background = Brush("#17181F"), Foreground = Brush("#E5E8F0"), Padding = new Thickness(12, 9, 10, 9), BorderBrush = Brush("#292B35") }; b.Click += (_, _) => { page = item switch { "Workspace" => "Обзор", "Settings" => "Настройки", "Moderation" => "Модерация", _ => item }; RenderPage(); }; if (item == "Moderation") b.Visibility = Visibility.Collapsed; b.Tag = item; rail.Children.Add(b); }
        rail.Children.Add(new Border { Height = 1, Background = Brush("#292B35"), Margin = new Thickness(4, 12, 4, 8) });
        rail.Children.Add(new TextBlock { Text = "YOUR SECURITY. YOUR CONTROL.", FontSize = 10, Foreground = Brush("#737B8F"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6) });
        Grid.SetRow(rail, 0); root.Children.Add(rail);
        var main = new Grid(); main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var header = new Grid { Padding = new Thickness(24, 18, 24, 14), Background = Brush("#0E0F14") };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.Children.Add(pageHeading);
        Grid.SetColumn(accountIdentity, 1); header.Children.Add(accountIdentity); Grid.SetRow(header, 0); main.Children.Add(header);
        var scroller = new ScrollViewer { Content = body, Padding = new Thickness(24), VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; Grid.SetRow(scroller, 1); main.Children.Add(scroller);
        Grid.SetColumn(main, 1); Grid.SetRow(main, 0); root.Children.Add(main);
        var context = new StackPanel { Background = Brush("#101116"), Padding = new Thickness(14, 22, 12, 12), Spacing = 8 };
        context.Children.Add(new TextBlock { Text = "CONTEXT", FontSize = 11, Foreground = Brush("#737B8F") });
        context.Children.Add(new TextBlock { Text = "Платформа", FontSize = 18, Foreground = Brush("#E8EAF1") });
        context.Children.Add(new TextBlock { Text = "API · astatradon.online", Foreground = Brush("#9BA2B2"), TextWrapping = TextWrapping.Wrap });
        context.Children.Add(new TextBlock { Text = "Состояние соединения отображается в строке состояния.", Foreground = Brush("#777F92"), TextWrapping = TextWrapping.Wrap });
        context.Children.Add(new Border { Height = 1, Background = Brush("#292B35"), Margin = new Thickness(0, 8, 0, 8) });
        context.Children.Add(new TextBlock { Text = "СЕССИЯ", FontSize = 11, Foreground = Brush("#737B8F") });
        context.Children.Add(contextSession);
        context.Children.Add(new TextBlock { Text = "АРСЕНАЛ", FontSize = 11, Foreground = Brush("#737B8F"), Margin = new Thickness(0, 12, 0, 0) });
        context.Children.Add(new TextBlock { Text = "Локальные операции выполняются на устройстве.", Foreground = Brush("#9BA2B2"), TextWrapping = TextWrapping.Wrap });
        Grid.SetColumn(context, 2); Grid.SetRow(context, 0); root.Children.Add(context);
        Grid.SetColumn(status, 1); Grid.SetRow(status, 1); root.Children.Add(status);
        Content = root; RenderPage();
        refreshTimer = DispatcherQueue.CreateTimer(); refreshTimer.Interval = TimeSpan.FromSeconds(5); refreshTimer.Tick += async (_, _) => { if (page == "Nexus") await LoadMessages(false); }; refreshTimer.Start();
    }

    public async Task InitializeWorkspaceAsync()
    {
        try
        {
            await vm.InitializeAsync();
            if (string.IsNullOrWhiteSpace(vm.ApiUrl))
            {
                vm.ApiUrl = "https://astatradon.online/";
                await App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>().SetSettingAsync("api", vm.ApiUrl);
            }
            account.Configure(vm.ApiUrl);
            await vm.RestoreAccountAsync();
            status.Text = vm.HasProfileAccount ? "Сессия приложения загружена" : "Войдите в аккаунт ASTAT Gateway";
        }
        catch (Exception ex) { status.Text = "Локальная инициализация: " + Safe(ex.Message); }
        RenderPage();
    }

    private void RenderPage()
    {
        pageHeading.Text = "ASTATRADON  /  " + page.ToUpperInvariant();
        accountIdentity.Text = "ACCOUNT  •  " + (string.IsNullOrWhiteSpace(vm.UserName) || !vm.HasProfileAccount ? "не авторизован" : vm.UserName + (vm.IsOwner ? "  /  OWNER" : ""));
        contextSession.Text = !vm.HasProfileAccount ? "Требуется вход" : vm.UserName + " • " + vm.ProfileRoleName;
        if (Content is Grid appGrid && appGrid.Children.OfType<StackPanel>().FirstOrDefault(p => p.Children.OfType<Button>().Any(b => Equals(b.Tag, "Moderation"))) is { } nav)
        {
            var mod = nav.Children.OfType<Button>().FirstOrDefault(b => Equals(b.Tag, "Moderation"));
            if (mod is not null) mod.Visibility = vm.HasProfileAccount && (vm.IsOwner || vm.CanManageRoles || vm.ProfileRoleName.Contains("модератор", StringComparison.OrdinalIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed;
        }
        body.Children.Clear();
        body.Children.Add(new TextBlock { Text = page, FontSize = 30, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Foreground = Brush("#F1F3F8"), Margin = new Thickness(0, 0, 0, 6) });
        body.Children.Add(new TextBlock { Text = "AstatRadon Intelligence • Ваше рабочее пространство", Foreground = Brush("#858C9E"), Margin = new Thickness(0, 0, 0, 20) });
        switch (page)
        {
            case "Nexus": if (RequireAccount()) BuildNexus(); break;
            case "Forum": if (RequireAccount()) _ = BuildForumAsync(); break;
            case "Dispatch": if (RequireAccount()) _ = BuildDispatchAsync(); break;
            case "Identity": if (RequireAccount()) _ = BuildIdentityAsync(); break;
            case "Arsenal": _ = BuildArsenalAsync(); break;
            case "Настройки": if (RequireAccount()) _ = BuildSettingsAsync(); break;
            case "Модерация": if (RequireAccount()) _ = BuildModerationAsync(); break;
            case "Investigations": _ = BuildInvestigationsAsync(); break;
            case "Academy": _ = BuildAcademyAsync(); break;
            case "Achievements": if (RequireAccount()) _ = BuildAchievementsAsync(); break;
            case "Plans": BuildComingSoon("Plans", "Тарифы покажем после подключения единого API планов."); break;
            case "Support": if (RequireAccount()) _ = BuildSupportAsync(); break;
            case "GitHub": _ = BuildGitHubAsync(); break;
            default: BuildOverview(); break;
        }
        if (!vm.HasProfileAccount && !guestMode) { body.Children.Clear(); BuildGateway(); }
    }

    private bool RequireAccount()
    {
        if (vm.HasProfileAccount) return true;
        Card("Нужен аккаунт ASTAT", "Войдите, чтобы синхронизировать эту страницу с общей платформой.");
        body.Children.Add(Button("Открыть Gateway", () => { guestMode = false; RenderPage(); }));
        return false;
    }

    private void BuildComingSoon(string title, string text)
    {
        Card(title, text); Card("Статус", "Coming Soon · функция пока не подключена.");
    }

    private async Task BuildInvestigationsAsync()
    {
        var store = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        Card("Локальная область исследований", "Кейсы и исследовательские заметки сохраняются только в локальной базе этого устройства.");
        var search = new TextBox { PlaceholderText = "Поиск по локальным кейсам и заметкам" };
        var list = new StackPanel { Spacing = 8 };
        body.Children.Add(search);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 8, 0, 12) };
        actions.Children.Add(Button("＋ Новый кейс", async () => await EditLocalNoteAsync("Case · ", null)));
        actions.Children.Add(Button("＋ Исследовательская заметка", async () => await EditLocalNoteAsync("Research · ", null)));
        body.Children.Add(actions);
        body.Children.Add(list);

        async Task Refresh()
        {
            if (page != "Investigations") return;
            list.Children.Clear();
            var notes = await store.SearchNotesAsync(search.Text);
            foreach (var note in notes)
            {
                var card = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(14), Spacing = 7 };
                card.Children.Add(new TextBlock { Text = note.Title, FontSize = 17, Foreground = Brush("#FF7040") });
                card.Children.Add(new TextBlock { Text = note.Content, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#CDD1DC"), MaxHeight = 110 });
                card.Children.Add(new TextBlock { Text = $"Локально · обновлено {note.UpdatedAt.ToLocalTime():g} · SHA-256 можно посчитать в Arsenal", Foreground = Brush("#858C9E"), FontSize = 12 });
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                row.Children.Add(Button("Редактировать", async () => await EditLocalNoteAsync("", note)));
                row.Children.Add(Button("Удалить", async () =>
                {
                    var ok = await new ContentDialog { Title = "Удалить локальную запись?", Content = note.Title, PrimaryButtonText = "Удалить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot }.ShowAsync();
                    if (ok == ContentDialogResult.Primary) { await store.DeleteNoteAsync(note.Id); await Refresh(); }
                }));
                card.Children.Add(row); list.Children.Add(card);
            }
            if (list.Children.Count == 0) list.Children.Add(new TextBlock { Text = "Пока нет локальных кейсов и заметок.", Foreground = Brush("#8991A4") });
        }
        search.TextChanged += async (_, _) => await Refresh();
        await Refresh();

        async Task EditLocalNoteAsync(string prefix, Note? existing)
        {
            var title = await Prompt(existing is null ? "Название локального кейса" : "Название записи", existing?.Title ?? prefix);
            if (string.IsNullOrWhiteSpace(title)) return;
            var content = await Prompt("Содержание и исследовательские заметки", existing?.Content);
            if (content is null) return;
            var updated = new Note(existing?.Id ?? Guid.NewGuid().ToString("N"), title.Trim(), content, existing?.Pinned ?? false, existing?.Favorite ?? false, DateTimeOffset.UtcNow);
            await store.SaveNoteAsync(updated);
            await Refresh();
            status.Text = "Запись сохранена локально на устройстве";
        }
    }

    private async Task BuildGitHubAsync()
    {
        try
        {
            var settings = await account.GetPlatformSettingsAsync();
            var url = settings?.OfficialGitHubUrl;
            Card("Официальный GitHub", string.IsNullOrWhiteSpace(url) ? "Официальная ссылка не настроена на backend." : url);
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == "https")
                body.Children.Add(Button("Открыть официальный GitHub", async () => await Windows.System.Launcher.LaunchUriAsync(uri)));
        }
        catch (Exception ex) { Card("GitHub недоступен", Explain(ex)); }
    }

    private void BuildGateway()
    {
        Card("ASTAT GATEWAY · ВХОД", "Войдите или создайте аккаунт. Имя пользователя закрепляется за ASTAT ID.");
        Card("API endpoint", vm.ApiUrl+"\nИспользуйте официальный astatradon.online. Вход отправляет email и пароль на указанный сервер.");
        body.Children.Add(Button("Настроить API адрес", async () =>
        {
            var value=await Prompt("HTTPS адрес API",vm.ApiUrl);
            if(value is null)return;
            try
            {
                if(!Uri.TryCreate(value.Trim(),UriKind.Absolute,out var parsed)||parsed.Scheme!="https"||!string.IsNullOrEmpty(parsed.UserInfo)||!string.IsNullOrEmpty(parsed.Query)||!string.IsNullOrEmpty(parsed.Fragment)||!(parsed.IdnHost.Equals("astatradon.online",StringComparison.OrdinalIgnoreCase)||parsed.IdnHost.EndsWith(".astatradon.online",StringComparison.OrdinalIgnoreCase)||parsed.IsLoopback))
                    throw new ArgumentException("Разрешён только HTTPS astatradon.online, его поддомен или localhost для разработки.");
                account.Configure(value.Trim());vm.ApiUrl=value.Trim().TrimEnd('/')+"/";
                await App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>().SetSettingAsync("api",vm.ApiUrl);
                status.Text="API адрес сохранён на этом устройстве";RenderPage();
            }
            catch(Exception ex){status.Text="API адрес не изменён: "+Safe(ex.Message);}
        }));
        var modes = new ComboBox { Width = 260, SelectedIndex = 0 };
        foreach (var mode in new[] { "Вход", "Регистрация", "Восстановление" }) modes.Items.Add(mode);
        body.Children.Add(modes);
        var username = new TextBox { PlaceholderText = "Имя пользователя" }; body.Children.Add(username);
        var email = new TextBox { PlaceholderText = "Email", Text = vm.Email }; body.Children.Add(email);
        var password = new PasswordBox { PlaceholderText = "Пароль" }; body.Children.Add(password);
        var confirm = new PasswordBox { PlaceholderText = "Повторите пароль" }; body.Children.Add(confirm);
        var terms = new CheckBox { Content = "Принимаю условия использования и политику конфиденциальности", Foreground = Brush("#CDD1DC") }; body.Children.Add(terms);
        var action = Button("Войти", async () =>
        {
            vm.Email = email.Text.Trim(); vm.UserName = username.Text.Trim();
            try
            {
                account.Configure(vm.ApiUrl);
                if (modes.SelectedIndex == 1) await vm.RegisterAsync(password.Password, confirm.Password, terms.IsChecked == true);
                else if (modes.SelectedIndex == 2) await vm.ForgotCommand.ExecuteAsync(null);
                else await vm.LoginAsync(password.Password);
                if (vm.HasProfileAccount) { page = "Обзор"; RenderPage(); } else status.Text = vm.Status;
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
        modes.SelectionChanged += (_, _) =>
        {
            var register = modes.SelectedIndex == 1; var reset = modes.SelectedIndex == 2;
            username.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            password.Visibility = reset ? Visibility.Collapsed : Visibility.Visible;
            confirm.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            terms.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
            action.Content = reset ? "Отправить письмо" : register ? "Зарегистрироваться" : "Войти";
        };
        username.Visibility = Visibility.Collapsed; confirm.Visibility = Visibility.Collapsed; terms.Visibility = Visibility.Collapsed;
    }

    private void BuildOverview()
    {
        Card("Nexus", "Общение сообщества, история каналов и поиск.");
        Card("Dispatch", "Официальные объявления и обновления платформы.");
        Card("Identity", "Публичный профиль и постоянный ASTAT ID.");
        Card("Arsenal", "Локальные инструменты безопасности и анализа.");
        Card("Аккаунт", string.IsNullOrWhiteSpace(vm.UserName) ? "Войдите через Gateway, чтобы синхронизировать аккаунт." : $"Подключён {vm.UserName} • {(vm.IsOwner ? "Владелец" : "пользователь")}");
    }

    private void BuildNexus()
    {
        var bar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var channelBox = new ComboBox { Width = 190, PlaceholderText = "Канал" };
        var roleBox = new ComboBox { Width = 180, PlaceholderText = "Фильтр ролей" };
        foreach (var r in new[] { ("Все", "all"), ("Owner", "Owner"), ("Admin", "Admin"), ("Moderator", "Moderator"), ("Admin + Moderator", "AdminModerator"), ("Администрация", "AdminGroup"), ("Analyst", "Analyst"), ("Member", "Member") }) roleBox.Items.Add(new ComboBoxItem { Content = r.Item1, Tag = r.Item2 });
        roleBox.SelectedIndex = 0; roleBox.SelectionChanged += async (_, _) => { roleFilter = (roleBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "all"; await LoadMessages(false); };
        var search = new TextBox { Width = 240, PlaceholderText = "Поиск в Nexus" };
        var find = Button("Поиск", async () => await SearchMessages(search.Text));
        var reload = Button("Обновить", async () => await LoadMessages(false));
        bar.Children.Add(channelBox); bar.Children.Add(roleBox); bar.Children.Add(search); bar.Children.Add(find); bar.Children.Add(reload); body.Children.Add(bar);
        var messages = new StackPanel { Spacing = 8, Margin = new Thickness(0, 14, 0, 10) }; body.Children.Add(messages);
        var input = new TextBox { PlaceholderText = "Сообщение… (Enter не отправляет автоматически)", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 70, Background = Brush("#111218"), Foreground = Brush("#F1F3F8") };
        var bottom = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 8, 0, 0) };
        var send = Button("Отправить", async () => { try { await api.SendMessageAsync(channel, input.Text, replyId); input.Text = ""; replyId = null; await LoadMessages(false); status.Text = "Сообщение опубликовано"; } catch (Exception ex) { status.Text = Safe(ex.Message); } });
        var older = Button("Загрузить старые", async () => await LoadMessages(true)); bottom.Children.Add(send); bottom.Children.Add(older);
        body.Children.Add(input); body.Children.Add(bottom);
        _ = LoadChannels(channelBox, messages);
    }

    private async Task LoadChannels(ComboBox box, StackPanel messages)
    {
        try
        {
            var channels = await api.GetChannelsAsync(); box.Items.Clear();
            foreach (var c in channels) box.Items.Add(new ComboBoxItem { Content = c.Title, Tag = c.Slug });
            var index = channels.ToList().FindIndex(c => c.Slug == channel); box.SelectedIndex = Math.Max(0, index);
            box.SelectionChanged += async (_, _) => { channel = (box.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "general"; messages.Children.Clear(); await LoadMessages(false); };
            await LoadMessages(false);
        }
        catch (Exception ex) { status.Text = "Nexus недоступен: " + Explain(ex); }
    }

    private async Task BuildForumAsync()
    {
        Card("ASTAT Forum", "Общие темы, ответы, поиск и подписки связаны с тем же аккаунтом и PostgreSQL, что и сайт.");
        var query=new TextBox{Width=260,PlaceholderText="Поиск по темам"};var category=new ComboBox{Width=190,PlaceholderText="Все категории"};var results=new StackPanel{Spacing=8};
        foreach(var value in new[]{"Все категории","Research","Questions","Tools","Security","Community"})category.Items.Add(value);category.SelectedIndex=0;
        var toolbar=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8};toolbar.Children.Add(query);toolbar.Children.Add(category);toolbar.Children.Add(Button("Обновить",async()=>await LoadTopics()));toolbar.Children.Add(Button("Новая тема",async()=>await CreateTopic()));body.Children.Add(toolbar);body.Children.Add(results);
        async Task LoadTopics()
        {
            results.Children.Clear();try
            {
                var selectedCategory=category.SelectedItem?.ToString();var rows=await api.GetForumTopicsAsync(query.Text,selectedCategory=="Все категории"?null:selectedCategory);
                foreach(var topic in rows)
                {
                    var card=new StackPanel{Spacing=5};var summary=new TextBlock{Text=$"{(topic.Pinned?"◆ ":"")}{topic.Category} · {topic.Author} · #{topic.AstatId:D15} · {topic.Replies} ответов · {topic.UpdatedAt.LocalDateTime:g}",Foreground=Brush("#9A9EAA"),TextWrapping=TextWrapping.Wrap};
                    card.Children.Add(new TextBlock{Text=topic.Title,FontSize=17,FontWeight=Microsoft.UI.Text.FontWeights.SemiBold,Foreground=Brush("#F2F4F8"),TextWrapping=TextWrapping.Wrap});card.Children.Add(summary);card.Children.Add(new TextBlock{Text=topic.Body,Foreground=Brush("#C1C5CF"),TextWrapping=TextWrapping.Wrap,MaxLines=4});
                    card.Children.Add(Button("Открыть тему",async()=>await OpenTopic(topic,card)));results.Children.Add(new Border{Child=card,Background=Brush("#111217"),BorderBrush=Brush("#292B35"),BorderThickness=new Thickness(1),Padding=new Thickness(14)});
                }
                if(rows.Count==0)Card("Темы не найдены","Создайте первую тему или измените фильтр.");
            }
            catch(Exception ex){Card("Форум пока недоступен",Safe(ex.Message));}
        }
        async Task CreateTopic()
        {
            var selectedCategory=await Prompt("Категория: Research, Questions, Tools, Security или Community","Research");if(selectedCategory is null)return;
            var title=await Prompt("Заголовок темы","");if(string.IsNullOrWhiteSpace(title))return;var text=await Prompt("Текст темы","");if(string.IsNullOrWhiteSpace(text))return;
            try{await api.CreateForumTopicAsync(selectedCategory,title,text);await LoadTopics();}catch(Exception ex){Card("Не удалось создать тему",Safe(ex.Message));}
        }
        async Task OpenTopic(ForumTopicDto topic,StackPanel card)
        {
            card.Children.Add(new TextBlock{Text="Ответы",FontWeight=Microsoft.UI.Text.FontWeights.SemiBold,Foreground=Brush("#FF7548")});
            try{foreach(var post in await api.GetForumPostsAsync(topic.Id))card.Children.Add(new TextBlock{Text=$"{post.Author} · #{post.AstatId:D15} · {post.CreatedAt.LocalDateTime:g}\n{post.Body}",TextWrapping=TextWrapping.Wrap,Foreground=Brush("#D5D8E0")});}catch{}
            card.Children.Add(Button(topic.Subscribed?"Отписаться":"Следить за темой",async()=>{try{await api.SubscribeForumTopicAsync(topic.Id,!topic.Subscribed);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            if(!topic.Locked)card.Children.Add(Button("Ответить",async()=>{var text=await Prompt("Ответ","");if(string.IsNullOrWhiteSpace(text))return;try{await api.PostForumReplyAsync(topic.Id,text);await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            card.Children.Add(Button("Пожаловаться",async()=>{var reason=await Prompt("Причина жалобы","");if(string.IsNullOrWhiteSpace(reason))return;try{await api.ReportForumTopicAsync(topic.Id,reason);status.Text="Жалоба отправлена модераторам.";}catch(Exception ex){status.Text=Safe(ex.Message);}}));
            if(vm.IsOwner||vm.CanManageRoles||vm.ProfileRoleName.Contains("модератор",StringComparison.OrdinalIgnoreCase))card.Children.Add(Button(topic.Locked?"Открыть тему":"Закрыть тему",async()=>{try{await api.ModerateForumTopicAsync(topic.Id,topic.Pinned,!topic.Locked,false,"Moderation from Desktop");await LoadTopics();}catch(Exception ex){status.Text=Safe(ex.Message);}}));
        }
        query.TextChanged+=async(_,_)=>await LoadTopics();category.SelectionChanged+=async(_,_)=>await LoadTopics();await LoadTopics();
    }

    private async Task LoadMessages(bool older)
    {
        if (loading || page != "Nexus") return; loading = true;
        try
        {
            var rows = await api.GetMessagesAsync(channel, roleFilter, older ? messageList.LastOrDefault()?.Id : null);
            if (!older) messageList.Clear();
            foreach (var m in rows.Reverse()) if (messageList.All(x => x.Id != m.Id)) messageList.Insert(0, m);
            RenderMessages(); status.Text = $"Nexus • #{channel} • {messageList.Count} сообщений • синхронизировано";
        }
        catch (Exception ex) { status.Text = "Nexus: " + Explain(ex); }
        finally { loading = false; }
    }
    private readonly List<MessageDto> messageList = [];
    private void RenderMessages()
    {
        var panel = FindMessagesPanel(); if (panel is null) return; panel.Children.Clear();
        foreach (var m in messageList)
        {
            var card = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(14), Spacing = 6 };
            var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            if (m.Avatar is { Length: < 2_000_000 } avatar && avatar.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(avatar, UriKind.Absolute, out var avatarUri))
                head.Children.Add(new Image { Source = new BitmapImage(avatarUri), Width = 30, Height = 30, Stretch = Stretch.UniformToFill });
            var user = new Button { Content = m.Author, Background = new SolidColorBrush(Colors.Transparent), Foreground = Brush("#FF7040"), Padding = new Thickness(0) }; user.Click += async (_, _) => await ShowProfile(m.Author);
            head.Children.Add(user); head.Children.Add(new TextBlock { Text = $"#{m.AstatId:D15}  {m.Role}  {m.CreatedAt.ToLocalTime():g}" , Foreground = Brush("#8991A4"), VerticalAlignment = VerticalAlignment.Center });
            if (m.Pinned) head.Children.Add(new TextBlock { Text = "PINNED", Foreground = Brush("#FF7040") });
            card.Children.Add(head); card.Children.Add(new TextBlock { Text = m.Body, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#E2E5ED") });
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            actions.Children.Add(Button("Ответить", () => { replyId = m.Id; status.Text = $"Ответ на #{m.Id}: введите сообщение ниже"; }));
            actions.Children.Add(Button("Жалоба", async () => { var reason = await Prompt("Причина жалобы"); if (!string.IsNullOrWhiteSpace(reason)) try { await api.ReportMessageAsync(m.Id, reason); status.Text = "Жалоба отправлена модераторам"; } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            if (m.Own) actions.Children.Add(Button("Изменить", async () => { var value = await Prompt("Изменить сообщение", m.Body); if (!string.IsNullOrWhiteSpace(value)) try { await api.EditMessageAsync(m.Id, value); await LoadMessages(false); } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            if (m.Own || vm.IsOwner || vm.CanManageRoles || vm.ProfileRoleName.Contains("модератор", StringComparison.OrdinalIgnoreCase)) actions.Children.Add(Button("Удалить", async () => { try { await api.DeleteMessageAsync(m.Id, "Moderation"); await LoadMessages(false); } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            if (vm.IsOwner || vm.CanManageRoles || vm.ProfileRoleName.Contains("модератор", StringComparison.OrdinalIgnoreCase)) actions.Children.Add(Button(m.Pinned ? "Открепить" : "Закрепить", async () => { try { await api.PinMessageAsync(m.Id, !m.Pinned); await LoadMessages(false); } catch (Exception ex) { status.Text = Safe(ex.Message); } }));
            card.Children.Add(actions); panel.Children.Add(card);
        }
    }
    private StackPanel? FindMessagesPanel() => body.Children.OfType<StackPanel>().FirstOrDefault(s => s.Margin.Top == 14);
    private async Task SearchMessages(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) { await LoadMessages(false); return; }
        try { var results = await api.SearchMessagesAsync(query, channel); messageList.Clear(); messageList.AddRange(results); RenderMessages(); status.Text = $"Результаты поиска: {results.Count}"; }
        catch (Exception ex) { status.Text = Safe(ex.Message); }
    }

    private async Task BuildDispatchAsync()
    {
        try
        {
            var items = await api.GetNewsAsync();
            var unread = items.Count(x => !x.Read);
            Card("Официальные новости", $"Публикаций: {items.Count} • непрочитанных: {unread}");
            if (vm.IsOwner) body.Children.Add(Button("＋ Новое объявление", async () => await EditNews(null)));
            var controls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            var query = new TextBox { Width = 300, PlaceholderText = "Поиск по новостям" };
            var filter = new ComboBox { Width = 230, SelectedIndex = 0 }; filter.Items.Add("Все категории"); foreach (var category in new[] { "Platform Update", "Security Advisory", "Announcement", "New Tools", "Maintenance", "Research" }) filter.Items.Add(category);
            controls.Children.Add(query); controls.Children.Add(filter); body.Children.Add(controls);
            var list = new StackPanel { Spacing = 4 }; body.Children.Add(list);
            void Draw()
            {
                list.Children.Clear();
                var found = items.Where(n => (filter.SelectedIndex == 0 || n.Category == filter.SelectedItem?.ToString()) && (string.IsNullOrWhiteSpace(query.Text) || (n.Title + " " + n.Summary + " " + n.Body).Contains(query.Text, StringComparison.OrdinalIgnoreCase))).ToArray();
                foreach (var n in found)
                {
                    var card = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(16), Spacing = 8, Margin = new Thickness(0, 6, 0, 6) };
                    card.Children.Add(new TextBlock { Text = $"{(n.Pinned ? "◆ PINNED   " : "")}{n.Category.ToUpperInvariant()}  •  {n.CreatedAt.ToLocalTime():g}" , Foreground = Brush("#FF7040") });
                    card.Children.Add(new TextBlock { Text = n.Title, FontSize = 21, Foreground = Brush("#F1F3F8") });
                    if (Uri.TryCreate(n.ImageUrl, UriKind.Absolute, out var imageUri) && imageUri.Scheme == "https") card.Children.Add(new Image { Source = new BitmapImage(imageUri), Width = 620, Height = 230, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Left });
                    card.Children.Add(new TextBlock { Text = n.Summary + "\n\n" + n.Body, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#C3C7D2") });
                    card.Children.Add(Button($"{n.Author}  •  #{n.AstatId:D15}", async () => await ShowProfile(n.Author)));
                    if (!n.Read) card.Children.Add(Button("Отметить прочитанным", async () => { await api.MarkNewsReadAsync(n.Id); page = "Dispatch"; RenderPage(); }));
                    if (vm.IsOwner) { card.Children.Add(Button("Редактировать", async () => await EditNews(n))); card.Children.Add(Button("Удалить", async () => { try { await api.DeleteNewsAsync(n.Id); page = "Dispatch"; RenderPage(); } catch (Exception ex) { status.Text = Safe(ex.Message); } })); }
                    list.Children.Add(card);
                }
                if (found.Length == 0) list.Children.Add(new TextBlock { Text = "Нет совпадающих публикаций.", Foreground = Brush("#8991A4"), Margin = new Thickness(0, 16, 0, 0) });
            }
            query.TextChanged += (_, _) => Draw(); filter.SelectionChanged += (_, _) => Draw(); Draw();
        }
        catch (Exception ex) { Card("Dispatch недоступен", Safe(ex.Message)); }
    }
    private async Task EditNews(NewsDto? item)
    {
        var title = await Prompt("Заголовок", item?.Title); if (string.IsNullOrWhiteSpace(title)) return;
        var summary = await Prompt("Краткое описание", item?.Summary); if (string.IsNullOrWhiteSpace(summary)) return;
        var text = await Prompt("Текст публикации", item?.Body); if (string.IsNullOrWhiteSpace(text)) return;
        var cat = await Prompt("Категория: Platform Update, Security Advisory, Announcement, New Tools, Maintenance, Research", item?.Category ?? "Platform Update"); if (string.IsNullOrWhiteSpace(cat)) return;
        var image = await Prompt("URL изображения (только HTTPS)", item?.ImageUrl); var version = await Prompt("Версия приложения, если относится", item?.AppVersion);
        var pinned = await Prompt("Закрепить? yes/no", item?.Pinned == true ? "yes" : "no");
        var req = new NewsWriteRequest(title, summary, text, cat, image, version, string.Equals(pinned, "yes", StringComparison.OrdinalIgnoreCase));
        try { if (item is null) await api.CreateNewsAsync(req); else await api.UpdateNewsAsync(item.Id, req); RenderPage(); } catch (Exception ex) { status.Text = Safe(ex.Message); }
    }

    private async Task BuildIdentityAsync()
    {
        var username = requestedProfile ?? (string.IsNullOrWhiteSpace(vm.UserName) ? await Prompt("Имя пользователя профиля") : vm.UserName);
        requestedProfile = null;
        if (string.IsNullOrWhiteSpace(username)) { Card("Identity", "Для просмотра профиля укажите имя пользователя."); return; }
        try
        {
            var p = await api.GetProfileAsync(username);
            if (p.BannerData is { Length: < 1_500_000 } banner && banner.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(banner, UriKind.Absolute, out var bannerUri)) body.Children.Add(new Image { Source = new BitmapImage(bannerUri), Height = 150, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Stretch });
            Card(p.DisplayName ?? p.Username, $"@{p.Username}    •    {p.Role}    •    зарегистрирован {p.CreatedAt:yyyy-MM-dd}");
            if (p.AvatarData is { Length: < 2_000_000 } avatar && avatar.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(avatar, UriKind.Absolute, out var avatarUri)) body.Children.Add(new Image { Source = new BitmapImage(avatarUri), Width = 128, Height = 128, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Left });
            var astatId = $"#{p.AstatId:D15}"; Card("ASTAT ID", astatId);
            if (p.Level is int level) Card("ASTAT Rank", $"{p.Rank ?? "Recruit"} · уровень {level} · {p.Xp ?? 0} XP");
            if (p.Achievements is { Length: > 0 }) foreach (var badge in p.Achievements) Card($"⬡ {badge.Title} · {badge.Rarity}", badge.Description);
            body.Children.Add(Button("Копировать ASTAT ID", () => { var data = new DataPackage(); data.SetText(astatId); Clipboard.SetContent(data); status.Text = "ASTAT ID скопирован"; }));
            if (!string.IsNullOrWhiteSpace(p.Specialization)) Card("Специализация", p.Specialization);
            if (!string.IsNullOrWhiteSpace(p.About)) Card("О себе", p.About);
            TagLine("Навыки", p.Skills, "#FF4D0D"); TagLine("Языки программирования", p.Languages, "#22D3EE"); TagLine("Операционные системы", p.OperatingSystems, "#38BDF8"); TagLine("Профессиональные интересы", p.Interests, "#A78BFA");
            if (string.Equals(p.Username, vm.UserName, StringComparison.OrdinalIgnoreCase))
            {
                body.Children.Add(Button("Редактировать публичный профиль", async () => await EditProfile(p)));
                var images = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                images.Children.Add(Button("Загрузить аватар", async () => await UpdateProfileImageAsync(p, false)));
                images.Children.Add(Button("Загрузить баннер", async () => await UpdateProfileImageAsync(p, true)));
                body.Children.Add(images);
            }
            if (p.Level is null && (p.Achievements is null || p.Achievements.Length == 0)) Card("Уровень и достижения", "Поля скрыты владельцем профиля или пока не подтверждены сервером.");
        }
        catch (Exception ex) { Card("Профиль не найден", Safe(ex.Message)); }
    }
    private async Task ShowProfile(string username) { requestedProfile = username; page = "Identity"; RenderPage(); }
    private async Task EditProfile(PublicProfileDto p)
    {
        var display = await Prompt("Публичное имя", p.DisplayName); var about = await Prompt("О себе", p.About); var spec = await Prompt("Специализация", p.Specialization);
        var skills = await Prompt("Навыки через запятую", string.Join(", ", p.Skills ?? [])); var languages = await Prompt("Языки программирования через запятую", string.Join(", ", p.Languages ?? []));
        var systems = await Prompt("Операционные системы через запятую", string.Join(", ", p.OperatingSystems ?? [])); var interests = await Prompt("Профессиональные интересы через запятую", string.Join(", ", p.Interests ?? []));
        var github = await Prompt("Личный GitHub URL", p.Github); var experience = await Prompt("Опыт", p.Experience);
        var visibility = p.Visibility?.ToDictionary(k => k.Key, v => v.Value) ?? new Dictionary<string, bool>();
        var publicKeys = await Prompt("Приватность: перечислите через запятую публичные поля: about, specialization, skills, languages, operatingSystems, interests, github, experience, avatar, banner, achievements", string.Join(", ", visibility.Where(x => x.Value).Select(x => x.Key)));
        foreach (var key in new[] { "about", "specialization", "skills", "languages", "operatingSystems", "interests", "github", "experience", "avatar", "banner", "achievements" }) visibility[key] = Split(publicKeys).Contains(key, StringComparer.OrdinalIgnoreCase);
        try { await api.UpdateProfileAsync(new ProfileWriteRequest(display, about, spec, Split(skills), Split(languages), Split(systems), Split(interests), github, experience, p.AvatarData, visibility, p.BannerData)); RenderPage(); } catch (Exception ex) { status.Text = Safe(ex.Message); }
    }
    private async Task UpdateProfileImageAsync(PublicProfileDto p, bool banner)
    {
        try
        {
            var data = await PickProfileImageAsync(banner ? 1_000_000 : 360_000);
            if (data is null) return;
            await api.UpdateProfileAsync(new ProfileWriteRequest(p.DisplayName, p.About, p.Specialization, p.Skills, p.Languages, p.OperatingSystems, p.Interests, p.Github, p.Experience, banner ? p.AvatarData : data, p.Visibility ?? new Dictionary<string, bool>(), banner ? data : p.BannerData));
            status.Text = banner ? "Баннер профиля обновлён" : "Аватар профиля обновлён"; RenderPage();
        }
        catch (Exception ex) { status.Text = "Изображение профиля: " + Safe(ex.Message); }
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
        var panel = new StackPanel { Spacing = 6, Margin = new Thickness(0, 6, 0, 8) }; panel.Children.Add(new TextBlock { Text = title, Foreground = Brush("#9299AA") });
        var tags = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var value in (values ?? []).Take(12)) tags.Children.Add(new Border { Background = Brush("#191A20"), BorderBrush = Brush(color), BorderThickness = new Thickness(1), Padding = new Thickness(8, 4, 8, 4), Child = new TextBlock { Text = value, Foreground = Brush(color), FontSize = 12 } });
        if (tags.Children.Count == 0) tags.Children.Add(new TextBlock { Text = "Не указано", Foreground = Brush("#737B8F") }); panel.Children.Add(tags); body.Children.Add(panel);
    }

    private async Task BuildArsenalAsync()
    {
        Card("ASTAT Arsenal", "Локальные операции запускаются средствами существующего ToolEngine. Внешние источники без API интеграции явно помечены.");
        var category = new ComboBox { Width = 260, PlaceholderText = "Категория" };
        var tool = new ComboBox { Width = 360, PlaceholderText = "Инструмент" };
        var viewFilter = new ComboBox { Width = 150, PlaceholderText = "Показать" };
        foreach (var option in new[] { "Все", "Избранное", "Недавно" }) viewFilter.Items.Add(option);
        viewFilter.SelectedIndex = 0;
        foreach (var c in new[] { "OSINT Intelligence", "Digital Investigations", "Network Security", "Web Security", "Digital Forensics", "Threat Intelligence", "Cryptography", "System Security", "Developer Utilities" }) category.Items.Add(c);
        category.SelectedIndex = 0;
        var statusLabel = new TextBlock { Foreground = Brush("#32D583"), VerticalAlignment = VerticalAlignment.Center };
        var selector = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 }; selector.Children.Add(category); selector.Children.Add(tool); selector.Children.Add(statusLabel); selector.Children.Add(viewFilter); body.Children.Add(selector);
        var search = new TextBox { PlaceholderText = "Поиск по каталогу" }; body.Children.Add(search);
        var input = new TextBox { PlaceholderText = "Входные данные", AcceptsReturn = true, MinHeight = 90, TextWrapping = TextWrapping.Wrap }; body.Children.Add(input);
        var output = new TextBox { PlaceholderText = "Результат", AcceptsReturn = true, MinHeight = 120, IsReadOnly = true, TextWrapping = TextWrapping.Wrap }; body.Children.Add(output);
        var catalog = new Dictionary<string, (string Label, string? Id, string State)[]>
        {
            ["OSINT Intelligence"] = [("Domain Intelligence · DNS", "dns.lookup", "Установлено"), ("IP Intelligence · локальный анализ", "recon.ip", "Установлено"), ("ASN Lookup", null, "Coming Soon"), ("RDAP Domain Lookup · public", "rdap.lookup", "Установлено · RDAP"), ("DNS Intelligence", "dns.lookup", "Установлено"), ("Certificate Search · crt.sh (best effort)", "cert.search", "Установлено · CT"), ("Public Profile Research", null, "Coming Soon"), ("Metadata Inspector", "file.inspect", "Установлено"), ("Source Verification", null, "Coming Soon")],
            ["Digital Investigations"] = [("Case Manager · локально", "case.manager", "Установлено · локально"), ("Evidence Vault", null, "Coming Soon"), ("Link Graph", null, "Coming Soon"), ("Timeline Builder", null, "Coming Soon"), ("Entity Manager", null, "Coming Soon"), ("Research Notes · локально", "research.notes", "Установлено · локально"), ("Evidence Integrity · SHA-256", "sha256", "Установлено")],
            ["Network Security"] = [("Network Interfaces", "network.interfaces", "Установлено"), ("DNS Lookup", "dns.lookup", "Установлено"), ("Authorized Port Audit", null, "Coming Soon"), ("Ping Monitor", null, "Coming Soon"), ("Traceroute", null, "Coming Soon"), ("Service Inspector", null, "Coming Soon")],
            ["Web Security"] = [("HTTP Inspector", null, "Coming Soon"), ("Security Headers", "headers.inspect", "Установлено · ручной ввод"), ("TLS Inspector", null, "Coming Soon"), ("Cookie Analyzer", "cookies.inspect", "Установлено · ручной ввод"), ("URL Analyzer", "url.inspect", "Установлено"), ("Web Configuration Audit", null, "Coming Soon")],
            ["Digital Forensics"] = [("File Hash Analyzer · SHA-256", "file.hash", "Установлено"), ("File Signature Inspector", "file.signature", "Установлено"), ("EXIF Inspector · JPEG", "file.exif", "Установлено"), ("Log Analyzer", "analyze", "Установлено"), ("Evidence Verification", "file.hash", "Установлено")],
            ["Threat Intelligence"] = [("IOC Lookup", null, "API Required"), ("IP Reputation", null, "API Required"), ("Domain Reputation", null, "API Required"), ("URL Reputation", null, "API Required"), ("Hash Reputation", null, "API Required"), ("CVE Explorer · NVD", "cve.search", "Установлено · NVD"), ("Threat Feed Viewer · CISA KEV", "kev.feed", "Установлено · CISA")],
            ["Cryptography"] = [("Password Generator · CSPRNG", "password.generate", "Установлено"), ("SHA-256", "sha256", "Установлено"), ("SHA-512", "sha512", "Установлено"), ("Base64 Encode", "base64.encode", "Установлено"), ("Base64 Decode", "base64.decode", "Установлено"), ("UUID Generator", "uuid", "Установлено"), ("Encoding Inspector", "utf8", "Установлено")],
            ["System Security"] = [("System Information", "system.info", "Установлено"), ("Process Inspector", "system.processes", "Установлено"), ("Local Security Audit", null, "Coming Soon"), ("Network Configuration", "network.interfaces", "Установлено"), ("System Logs", null, "Coming Soon")],
            ["Developer Utilities"] = [("JSON Formatter", "json.pretty", "Установлено"), ("XML Formatter", "xml.pretty", "Установлено"), ("Regex Tester", "regex.test", "Установлено"), ("Timestamp Converter", "timestamp.convert", "Установлено"), ("Code Templates", "code.template", "Установлено"), ("Text Analyzer", "analyze", "Установлено"), ("URL Encode", "url.encode", "Установлено"), ("URL Decode", "url.decode", "Установлено")]
        };
        var localStore = App.Services.GetRequiredService<AstatRadon.Infrastructure.Persistence.LocalStore>();
        var favorites = new HashSet<string>((await localStore.GetSettingAsync("arsenal:favorites") ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
        var recent = (await localStore.GetSettingAsync("arsenal:recent") ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
        string Key((string Label, string? Id, string State) item) => (category.SelectedItem?.ToString() ?? "OSINT Intelligence") + "::" + item.Label;
        Button? favoriteButton = null;
        favoriteButton = Button("☆ Избранное", async () =>
        {
            if (tool.SelectedItem is not ComboBoxItem selected || selected.Tag is not ValueTuple<string, string?, string> entry) return;
            var key = Key(entry);
            if (!favorites.Add(key)) favorites.Remove(key);
            await localStore.SetSettingAsync("arsenal:favorites", string.Join('\n', favorites));
            RefreshCatalog(); UpdateToolStatus();
        });
        selector.Children.Add(favoriteButton);
        void RefreshCatalog()
        {
            var items = catalog[category.SelectedItem?.ToString() ?? "OSINT Intelligence"]
                .Where(x => string.IsNullOrWhiteSpace(search.Text) || x.Label.Contains(search.Text, StringComparison.OrdinalIgnoreCase))
                .Where(x => viewFilter.SelectedIndex switch { 1 => favorites.Contains(Key(x)), 2 => recent.Contains(Key(x)), _ => true }).ToArray();
            tool.Items.Clear(); foreach (var item in items) tool.Items.Add(new ComboBoxItem { Content = item.Label, Tag = item }); if (tool.Items.Count > 0) tool.SelectedIndex = 0;
        }
        category.SelectionChanged += (_, _) => RefreshCatalog(); search.TextChanged += (_, _) => RefreshCatalog(); viewFilter.SelectionChanged += (_, _) => RefreshCatalog(); RefreshCatalog();
        void UpdateToolStatus()
        {
            if (tool.SelectedItem is ComboBoxItem i && i.Tag is ValueTuple<string, string?, string> tuple)
            {
                statusLabel.Text = tuple.Item3;
                statusLabel.Foreground = Brush(tuple.Item3 switch { "Установлено" => "#32D583", "API Required" => "#FBBF24", _ => "#94A3B8" });
                if (favoriteButton is not null) favoriteButton.Content = favorites.Contains(Key(tuple)) ? "★ В избранном" : "☆ Избранное";
            }
        }
        tool.SelectionChanged += (_, _) => UpdateToolStatus();
        UpdateToolStatus();
        body.Children.Add(Button("Выполнить", async () =>
        {
            if (tool.SelectedItem is not ComboBoxItem selected || selected.Tag is not ValueTuple<string, string?, string> entry) { status.Text = "Выберите инструмент из каталога."; return; }
            if (entry.Item2 is null) { status.Text = "Этот инструмент пока обозначен как " + (entry.Item3 == "API Required" ? "API Required." : "Coming Soon."); return; }
            if (entry.Item2 is "case.manager" or "research.notes") { page = "Investigations"; RenderPage(); status.Text = "Открыты локальные кейсы и исследовательские заметки."; return; }
            try
            {
                if (entry.Item2 == "password.generate")
                {
                    var lengthText = await Prompt("Длина пароля (8–128)", string.IsNullOrWhiteSpace(input.Text) ? "24" : input.Text.Trim());
                    if (!int.TryParse(lengthText, out var length) || length is < 8 or > 128) throw new ArgumentException("Введите целую длину от 8 до 128 символов.");
                    output.Text = PasswordGenerator.Generate(new PasswordOptions(length, Count: 1))[0];
                }
                else if (entry.Item2 is "file.inspect" or "file.hash" or "file.signature" or "file.exif")
                {
                    var picker = new FileOpenPicker(); picker.FileTypeFilter.Add("*"); InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
                    var file = await picker.PickSingleFileAsync(); if (file is null) return;
                    var fileInfo = new FileInfo(file.Path); if (fileInfo.Length > 100L * 1024 * 1024) throw new InvalidDataException("Для локального анализа поддерживаются файлы до 100 МиБ.");
                    var data = await File.ReadAllBytesAsync(file.Path); var hash = Convert.ToHexString(SHA256.HashData(data));
                    output.Text = entry.Item2 switch
                    {
                        "file.hash" => $"Файл: {file.Name}\nРазмер: {fileInfo.Length:N0} байт\nSHA-256: {hash}",
                        "file.signature" => InspectSignature(file.Name, data),
                        "file.exif" => InspectJpegExif(file.Name, data),
                        _ => $"Имя: {file.Name}\nРасширение: {fileInfo.Extension}\nРазмер: {fileInfo.Length:N0} байт\nСоздан: {fileInfo.CreationTimeUtc:O}\nИзменён: {fileInfo.LastWriteTimeUtc:O}\nSHA-256: {hash}"
                    };
                }
                else if (entry.Item2 == "cve.search")
                    output.Text = await SearchNvdAsync(input.Text);
                else if (entry.Item2 == "rdap.lookup")
                    output.Text = await SearchRdapAsync(input.Text);
                else if (entry.Item2 == "cert.search")
                    output.Text = await SearchCertificatesAsync(input.Text);
                else if (entry.Item2 == "kev.feed")
                    output.Text = await SearchCisaKevAsync(input.Text);
                else if (entry.Item2 is "system.info" or "system.processes" or "regex.test" or "timestamp.convert" or "dns.lookup" or "url.inspect" or "headers.inspect" or "cookies.inspect")
                    output.Text = await Task.Run(() => RunLocalArsenal(entry.Item2, input.Text));
                else
                {
                    var source = entry.Item2 == "bytes" && string.IsNullOrWhiteSpace(input.Text) ? "32" : input.Text;
                    output.Text = await Task.Run(() => ToolEngine.Execute(entry.Item2, source));
                }
                var key = Key(entry); recent.Remove(key); recent.Insert(0, key); if (recent.Count > 20) recent.RemoveRange(20, recent.Count - 20);
                await localStore.SetSettingAsync("arsenal:recent", string.Join('\n', recent));
                status.Text = entry.Item2 switch { "rdap.lookup" => "Готово · публичный RDAP", "cert.search" => "Готово · Certificate Transparency", "kev.feed" => "Готово · CISA KEV", "cve.search" => "Готово · NIST NVD", _ => "Готово • локальный анализ" };
            }
            catch (Exception ex) { status.Text = "Ошибка: " + Safe(ex.Message); }
        }));
        Card("API Required / Coming Soon", "Сетевые репутационные сервисы и функции без действующей интеграции не подменяются фиктивными результатами.");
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

    private static string ValidatePublicDomain(string input)
    {
        var host=input.Trim().TrimEnd('.').ToLowerInvariant();
        if(host.Length>253||!host.Contains('.')||IPAddress.TryParse(host,out _)||host.Split('.').Last().Length<2||Regex.IsMatch(host,@"\.(local|localhost|internal|test|invalid|example)$",RegexOptions.CultureInvariant)||host.Split('.').Any(label=>label.Length is 0 or >63||!Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant)))throw new ArgumentException("Введите корректный публичный домен.");
        return host;
    }

    private static async Task<string> SearchRdapAsync(string input)
    {
        var host=ValidatePublicDomain(input);using var client=new HttpClient{Timeout=TimeSpan.FromSeconds(10)};client.DefaultRequestHeaders.Accept.ParseAdd("application/rdap+json");
        using var response=await client.GetAsync("https://rdap.org/domain/"+Uri.EscapeDataString(host));if(!response.IsSuccessStatusCode)throw new HttpRequestException("RDAP временно недоступен (HTTP "+(int)response.StatusCode+").");if(response.Content.Headers.ContentLength is >2_000_000)throw new InvalidDataException("Ответ RDAP превышает 2 МиБ.");
        var text=await response.Content.ReadAsStringAsync();if(text.Length>2_000_000)throw new InvalidDataException("Ответ RDAP превышает 2 МиБ.");using var doc=JsonDocument.Parse(text);var root=doc.RootElement;
        static string? Read(JsonElement item,string name)=>item.TryGetProperty(name,out var value)&&value.ValueKind==JsonValueKind.String?value.GetString():null;
        var status=root.TryGetProperty("status",out var states)&&states.ValueKind==JsonValueKind.Array?string.Join(", ",states.EnumerateArray().Select(x=>x.GetString()).Where(x=>!string.IsNullOrWhiteSpace(x))):"не указано";
        var names=root.TryGetProperty("nameservers",out var servers)&&servers.ValueKind==JsonValueKind.Array?string.Join(Environment.NewLine,servers.EnumerateArray().Select(x=>Read(x,"ldhName")).Where(x=>!string.IsNullOrWhiteSpace(x)).Take(32)):"не указаны";
        var events=root.TryGetProperty("events",out var eventRows)&&eventRows.ValueKind==JsonValueKind.Array?string.Join(Environment.NewLine,eventRows.EnumerateArray().Where(x=>Read(x,"eventAction") is "registration" or "expiration" or "last changed").Select(x=>$"{Read(x,"eventAction")}: {Read(x,"eventDate")}")):"не указаны";
        return $"RDAP · {Read(root,"ldhName")??host}{Environment.NewLine}Статусы: {status}{Environment.NewLine}Nameserver:{Environment.NewLine}{names}{Environment.NewLine}События:{Environment.NewLine}{events}{Environment.NewLine}Контактные vCard-поля скрыты.";
    }

    private static async Task<string> SearchCertificatesAsync(string input)
    {
        var host=ValidatePublicDomain(input);using var client=new HttpClient{Timeout=TimeSpan.FromSeconds(12)};client.DefaultRequestHeaders.UserAgent.ParseAdd("AstatRadon/0.4.3 public-intelligence-client");
        var query=Uri.EscapeDataString("%."+host);using var response=await client.GetAsync("https://crt.sh/?q="+query+"&output=json");if(!response.IsSuccessStatusCode)throw new HttpRequestException("Certificate Transparency временно недоступен (HTTP "+(int)response.StatusCode+").");if(response.Content.Headers.ContentLength is >2_000_000)throw new InvalidDataException("Ответ превышает 2 МиБ.");
        var text=await response.Content.ReadAsStringAsync();if(text.Length>2_000_000)throw new InvalidDataException("Ответ превышает 2 МиБ.");using var doc=JsonDocument.Parse(text);var lines=new List<string>();
        foreach(var item in doc.RootElement.EnumerateArray().Take(200))
        {
            if(!item.TryGetProperty("name_value",out var namesNode)||namesNode.ValueKind!=JsonValueKind.String)continue;
            var names=namesNode.GetString()!.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Select(x=>x.TrimStart('*','.').TrimEnd('.').ToLowerInvariant()).Where(name=>name.Length<=253&&(name==host||name.EndsWith("."+host,StringComparison.Ordinal))&&name.Split('.').All(label=>label.Length is >0 and <=63&&Regex.IsMatch(label,"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$",RegexOptions.CultureInvariant))).Distinct().Take(20).ToArray();if(names.Length==0)continue;
            var id=item.TryGetProperty("id",out var idNode)?idNode.ToString():"?";var logged=item.TryGetProperty("entry_timestamp",out var timeNode)?timeNode.ToString():"дата неизвестна";lines.Add($"#{id} · {logged}{Environment.NewLine}  "+string.Join(", ",names));if(lines.Count>=50)break;
        }
        return lines.Count==0?$"crt.sh: сертификатов с DNS-именами для {host} не найдено.":$"Certificate Transparency · crt.sh · {host} · показаны до 50 записей{Environment.NewLine}{Environment.NewLine}"+string.Join(Environment.NewLine,lines)+Environment.NewLine+Environment.NewLine+"Выводит только DNS-имена; персональные контактные поля исключены.";
    }
    private static async Task<string> SearchCisaKevAsync(string input)
    {
        var query=input.Trim();if(query.Length>120||query.Any(char.IsControl))throw new ArgumentException("Поиск ограничен 120 символами.");
        using var client=new HttpClient{Timeout=TimeSpan.FromSeconds(15)};client.DefaultRequestHeaders.UserAgent.ParseAdd("AstatRadon/0.4.3 public-intelligence-client");
        using var response=await client.GetAsync("https://www.cisa.gov/sites/default/files/feeds/known_exploited_vulnerabilities.json");if(!response.IsSuccessStatusCode)throw new HttpRequestException("Каталог CISA KEV недоступен (HTTP "+(int)response.StatusCode+").");if(response.Content.Headers.ContentLength is >5_000_000)throw new InvalidDataException("Ответ CISA превышает 5 МиБ.");
        var text=await response.Content.ReadAsStringAsync();if(text.Length>5_000_000)throw new InvalidDataException("Ответ CISA превышает 5 МиБ.");using var json=JsonDocument.Parse(text);if(!json.RootElement.TryGetProperty("vulnerabilities",out var rows))return "CISA KEV не вернул записи.";
        static string Read(JsonElement item,string name)=>item.TryGetProperty(name,out var value)&&value.ValueKind==JsonValueKind.String?value.GetString()??"":"";
        var results=rows.EnumerateArray().Where(x=>query.Length==0||new[]{"cveID","vendorProject","product","vulnerabilityName","shortDescription"}.Any(field=>Read(x,field).Contains(query,StringComparison.OrdinalIgnoreCase))).OrderByDescending(x=>Read(x,"dateAdded"),StringComparer.Ordinal).Take(25).Select(x=>$"{Read(x,"cveID")} · {Read(x,"dateAdded")} · {Read(x,"vendorProject")} / {Read(x,"product")}{Environment.NewLine}{Read(x,"shortDescription")}{Environment.NewLine}Ransomware campaign: {Read(x,"knownRansomwareCampaignUse")} · remediation due: {Read(x,"dueDate")}").ToArray();
        return results.Length==0?"CISA KEV: совпадений нет.":$"CISA Known Exploited Vulnerabilities · {results.Length} записей{Environment.NewLine}{Environment.NewLine}"+string.Join(Environment.NewLine+Environment.NewLine,results);
    }
    private static async Task<string> SearchNvdAsync(string input)
    {
        var query = input.Trim();
        if (query.Length is < 3 or > 120 || query.Any(char.IsControl)) throw new ArgumentException("Введите CVE ID или поисковую фразу длиной 3–120 символов.");
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AstatRadon/0.3.5 (NVD public CVE lookup)");
        var parameter = Regex.IsMatch(query, "^CVE-\\d{4}-\\d{4,}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)
            ? "cveId=" + Uri.EscapeDataString(query.ToUpperInvariant())
            : "keywordSearch=" + Uri.EscapeDataString(query) + "&resultsPerPage=8";
        using var response = await client.GetAsync("https://services.nvd.nist.gov/rest/json/cves/2.0?" + parameter);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync();
        using var json = await JsonDocument.ParseAsync(stream, new JsonDocumentOptions { MaxDepth = 48 });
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

    private static string InspectJpegExif(string name, byte[] jpeg)
    {
        if (jpeg.Length < 4 || jpeg[0] != 0xFF || jpeg[1] != 0xD8) throw new ArgumentException("EXIF Inspector принимает JPEG. Исходный файл не изменяется.");
        var position = 2;
        while (position + 4 <= jpeg.Length)
        {
            if (jpeg[position++] != 0xFF) break;
            var marker = jpeg[position++];
            if (marker is 0xD9 or 0xDA) break;
            var size = (jpeg[position] << 8) | jpeg[position + 1];
            if (size < 2 || position + size > jpeg.Length) break;
            var start = position + 2; var payloadLength = size - 2;
            if (marker == 0xE1 && payloadLength >= 14 && Encoding.ASCII.GetString(jpeg, start, 6) == "Exif\0\0")
                return ReadExifDirectory(name, jpeg, start + 6, payloadLength - 6);
            position += size;
        }
        return $"Файл: {name}\nEXIF APP1: не найден\nВозможно, метаданные удалены или формат не содержит EXIF.";
    }

    private static string ReadExifDirectory(string name, byte[] bytes, int tiff, int length)
    {
        var little = tiff + 2 < bytes.Length && bytes[tiff] == (byte)'I' && bytes[tiff + 1] == (byte)'I';
        if (!little && !(bytes[tiff] == (byte)'M' && bytes[tiff + 1] == (byte)'M')) throw new InvalidDataException("Некорректный TIFF byte order в EXIF.");
        var end = tiff + length;
        ushort U16(int p) { if (p < tiff || p + 2 > end) throw new InvalidDataException("EXIF offset выходит за размер файла."); return little ? (ushort)(bytes[p] | bytes[p + 1] << 8) : (ushort)(bytes[p] << 8 | bytes[p + 1]); }
        uint U32(int p) { if (p < tiff || p + 4 > end) throw new InvalidDataException("EXIF offset выходит за размер файла."); return little ? (uint)(bytes[p] | bytes[p + 1] << 8 | bytes[p + 2] << 16 | bytes[p + 3] << 24) : (uint)(bytes[p] << 24 | bytes[p + 1] << 16 | bytes[p + 2] << 8 | bytes[p + 3]); }
        if (U16(tiff + 2) != 42) throw new InvalidDataException("Неподдерживаемый EXIF TIFF header.");
        var ifdOffset = checked((int)U32(tiff + 4)); var dir = tiff + ifdOffset; var count = U16(dir);
        if (count > 512 || dir + 2L + count * 12L > end) throw new InvalidDataException("EXIF IFD имеет некорректный размер.");
        var fields = new Dictionary<ushort, string>(); var gpsPresent = false;
        for (var i = 0; i < count; i++)
        {
            var entry = dir + 2 + i * 12; var tag = U16(entry); var type = U16(entry + 2); var n = U32(entry + 4);
            if (tag == 0x8825) gpsPresent = true;
            if (tag is not (0x010F or 0x0110 or 0x0112 or 0x0131 or 0x0132 or 0x9003 or 0x9004 or 0xA002 or 0xA003)) continue;
            if (n > 2048) continue;
            var unit = type switch { 1 or 2 or 7 => 1, 3 => 2, 4 or 9 => 4, 5 or 10 => 8, _ => 0 };
            if (unit == 0) continue;
            var total = checked((int)n * unit); var data = total <= 4 ? entry + 8 : checked(tiff + (int)U32(entry + 8));
            if (data < tiff || data + total > end) continue;
            string value = type switch
            {
                2 => Encoding.ASCII.GetString(bytes, data, total).TrimEnd('\0', ' '),
                3 => string.Join(", ", Enumerable.Range(0, Math.Min((int)n, 16)).Select(k => U16(data + k * 2))),
                4 => string.Join(", ", Enumerable.Range(0, Math.Min((int)n, 16)).Select(k => U32(data + k * 4))),
                _ => "данные присутствуют"
            };
            fields[tag] = value;
        }
        var labels = new (ushort Tag, string Label)[] { (0x010F, "Производитель"), (0x0110, "Модель"), (0x0112, "Ориентация"), (0x0131, "ПО"), (0x0132, "Дата изменения"), (0x9003, "Дата съёмки"), (0x9004, "Дата оцифровки"), (0xA002, "Ширина изображения"), (0xA003, "Высота изображения") };
        return $"Файл: {name}\n" + string.Join("\n", labels.Where(x => fields.ContainsKey(x.Tag)).Select(x => $"{x.Label}: {fields[x.Tag]}")) + $"\nGPS-блок: {(gpsPresent ? "присутствует (координаты не показываются)" : "не найден")}\nEXIF прочитан локально; метаданные могут содержать личную информацию.";
    }

    private static string InspectSignature(string name, byte[] bytes)
    {
        var signature = bytes.Length >= 8 ? Convert.ToHexString(bytes.AsSpan(0, 8)) : Convert.ToHexString(bytes);
        var detected = bytes switch
        {
            [0x89, 0x50, 0x4E, 0x47, ..] => "PNG image",
            [0xFF, 0xD8, 0xFF, ..] => "JPEG image",
            [0x47, 0x49, 0x46, 0x38, ..] => "GIF image",
            [0x25, 0x50, 0x44, 0x46, ..] => "PDF document",
            [0x50, 0x4B, 0x03, 0x04, ..] => "ZIP archive (или ZIP-based format)",
            [0x4D, 0x5A, ..] => "Windows PE executable",
            [0x7F, 0x45, 0x4C, 0x46, ..] => "ELF executable",
            [0x52, 0x61, 0x72, 0x21, ..] => "RAR archive",
            _ => "Неизвестная или не поддержанная сигнатура"
        };
        var hash = Convert.ToHexString(SHA256.HashData(bytes));
        return $"Имя: {name}\nОпределённый тип: {detected}\nРасширение: {Path.GetExtension(name)}\nПервые байты: {signature}\nSHA-256: {hash}\nТип определён по содержимому; расширению файла не доверяем.";
    }

    private async Task BuildSettingsAsync()
    {
        try
        {
            var settings = await account.GetPlatformSettingsAsync();
            if (settings is null) { Card("Настройки платформы", "Сервер не вернул настройки."); return; }
            Card("Официальные контакты", $"Сайт: {settings.OfficialWebsiteUrl}\nEmail: {settings.SupportEmail}\nGitHub: {settings.OfficialGitHubUrl}\nПлатформа: {settings.PlatformName}");
            if (vm.IsOwner) body.Children.Add(Button("Изменить официальные контакты", async () =>
            {
                var email = await Prompt("Support email", settings.SupportEmail);
                var github = await Prompt("Official GitHub URL", settings.OfficialGitHubUrl);
                var website = await Prompt("Official website URL", settings.OfficialWebsiteUrl);
                var name = await Prompt("Platform name", settings.PlatformName);
                try { await account.UpdatePlatformSettingsAsync(new PlatformSettingsRequest(email, github, website, name)); page = "Настройки"; RenderPage(); }
                catch (Exception ex) { status.Text = Safe(ex.Message); }
            }));
        }
        catch (Exception ex) { Card("Настройки платформы", Safe(ex.Message)); }
    }
    private async Task BuildModerationAsync()
    {
        if (!vm.IsOwner && !vm.CanManageRoles && !vm.ProfileRoleName.Contains("модератор", StringComparison.OrdinalIgnoreCase)) { Card("Доступ ограничен", "Очередь модерации доступна ролям Moderator, Admin и Owner."); return; }
        try
        {
            var reports=await api.GetReportsAsync();foreach(var r in reports)Card($"Жалоба чата #{r.Id} • #{r.MessageId} • {r.Channel}",$"Причина: {r.Reason}\n{r.Body}\nОтправитель: {r.Reporter} • #{r.ReporterAstatId:D15}");
            var forumReports=await api.GetForumReportsAsync();foreach(var r in forumReports){Card($"Форум • жалоба #{r.Id} • тема #{r.TopicId}",$"{r.Title}\nПричина: {r.Reason}\nОтправитель: {r.Reporter} • #{r.ReporterAstatId:D15}");body.Children.Add(Button("Закрыть жалобу",async()=>{try{await api.ResolveForumReportAsync(r.Id,"Reviewed in Desktop moderation");page="Модерация";RenderPage();}catch(Exception ex){status.Text=Safe(ex.Message);}}));}
            if(reports.Count==0&&forumReports.Count==0)Card("Очередь пуста","Новых жалоб нет.");
        }
        catch (Exception ex) { Card("Модерация недоступна", Safe(ex.Message)); }
    }

    private async Task BuildAcademyAsync()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Academy", "courses.json");
            if (!File.Exists(path)) { Card("Academy недоступна", "В поставке не найден каталог курсов."); return; }
            using var document = JsonDocument.Parse(await File.ReadAllTextAsync(path));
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
            var progressText = synced ? $" · {progression!.Rank} · {progression.Xp} XP · уровень {progression.Level}" : " · Серверный прогресс пока недоступен";
            Card("ASTAT Academy", $"{completed.Count} из {courses.Length} курсов завершено{progressText}. Локальные отметки сохраняются на устройстве.");
            var ctfDone = new HashSet<string>(progression?.CtfCompletions ?? [], StringComparer.Ordinal);
            foreach (var item in courses)
            {
                var course = item.Course;
                var title = course.GetProperty("title").GetString() ?? "Курс";
                var level = course.GetProperty("level").GetString() ?? "INTRO";
                var summary = course.GetProperty("summary").GetString() ?? "";
                var card = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(15), Spacing = 7, Margin = new Thickness(0, 4, 0, 6) };
                var courseId = course.GetProperty("id").GetString() ?? item.Index.ToString();
                card.Children.Add(new TextBlock { Text = $"{(completed.Contains(courseId) ? "ЗАВЕРШЕНО  ·  " : "")}{level}", Foreground = Brush("#FF7040") });
                card.Children.Add(new TextBlock { Text = title, FontSize = 18, Foreground = Brush("#F1F3F8") });
                card.Children.Add(new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#B4BAC8") });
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
                    Card($"{challenge.GetProperty("difficulty").GetString()} · {challenge.GetProperty("xp").GetInt32()} XP · {challenge.GetProperty("title").GetString()}", challenge.GetProperty("prompt").GetString() + "\n\n" + challenge.GetProperty("artifact").GetString() + "\n\nПодсказка: " + challenge.GetProperty("hint").GetString());
                    var answer = new TextBox { PlaceholderText = isDone ? "Задание уже завершено" : "Ответ", IsEnabled = !isDone };
                    var result = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush("#32D583") };
                    Button submit = null!;
                    submit = Button(isDone ? "✓ Завершено" : "Отправить ответ", async () =>
                    {
                        if (!vm.HasProfileAccount) { result.Text = "Войдите в подтверждённый аккаунт, чтобы сервер проверил ответ и начислил XP."; return; }
                        try
                        {
                            var award = await api.SubmitCtfAsync(challengeId, answer.Text);
                            result.Text = award.AlreadyCompleted ? "Задание уже было зачтено; повторный XP не начислен." : $"Верно · +{award.XpAdded} XP · {award.Rank}, уровень {award.Level}.";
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
        body.Children.Add(new TextBlock { Text = "Academy / курс", FontSize = 24, Foreground = Brush("#F1F3F8"), Margin = new Thickness(0, 0, 0, 12) });
        body.Children.Add(Button("← Все курсы", async () => { page = "Academy"; RenderPage(); await Task.CompletedTask; }));
        var title = course.GetProperty("title").GetString() ?? "Курс";
        Card(title, course.GetProperty("summary").GetString() ?? "");
        foreach (var section in course.GetProperty("sections").EnumerateArray())
        {
            var pair = section.EnumerateArray().ToArray(); if (pair.Length != 2) continue;
            var content = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(15), Spacing = 7, Margin = new Thickness(0, 4, 0, 6) };
            content.Children.Add(new TextBlock { Text = pair[0].GetString() ?? "Раздел", FontSize = 17, Foreground = Brush("#FF7040") });
            foreach (var line in pair[1].EnumerateArray()) content.Children.Add(new TextBlock { Text = "• " + line.GetString(), TextWrapping = TextWrapping.Wrap, Foreground = Brush("#D1D5DF") });
            body.Children.Add(content);
        }
        Card("Проверка знаний", course.GetProperty("q").GetString() ?? "Выберите верный ответ.");
        var answers = course.GetProperty("a").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
        var correct = course.GetProperty("correct").GetInt32();
        var result = new TextBlock { Foreground = Brush("#32D583"), Margin = new Thickness(0, 8, 0, 8), TextWrapping = TextWrapping.Wrap };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        Button finish = null!;
        finish = Button(serverCompleted.Contains(courseId) ? "Урок уже учтён на сервере" : completed.Contains(courseId) ? "Синхронизировать прогресс" : "Сохранить прогресс", async () =>
        {
            string? syncMessage = null;
            if (vm.HasProfileAccount)
            {
                try
                {
                    var response = await api.CompleteCourseAsync(courseId, correct);
                    syncMessage = response.AlreadyCompleted ? "Курс уже учтён сервером." : response.XpAdded == 75 ? $"Урок +25 XP, тест +50 XP · {response.Rank} · уровень {response.Level}." : $"Сервер записал {response.XpAdded} XP · уровень {response.Level}.";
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
            actions.Children.Add(Button(answers[i], () =>
            {
                result.Text = answerIndex == correct ? "Верно. Теперь сохраните прогресс этого курса." : "Пока неверно. Перечитайте раздел и попробуйте ещё раз.";
                result.Foreground = Brush(answerIndex == correct ? "#32D583" : "#FF5364");
                finish.IsEnabled = answerIndex == correct && !serverCompleted.Contains(courseId);
            }));
        }
        body.Children.Add(actions); body.Children.Add(finish); body.Children.Add(result);
    }

    private async Task BuildAchievementsAsync()
    {
        try
        {
            var progress = await api.GetProgressionAsync();
            Card("ASTAT Rank", $"{progress.Rank} · уровень {progress.Level} · {progress.Xp} XP · ещё {progress.XpToNextLevel} XP до следующего уровня");
            try { var leaderboard = await api.GetRankLeaderboardAsync(); Card("Лидерборд", leaderboard.Count == 0 ? "Публичных записей нет." : string.Join("\n", leaderboard.Select(x => $"#{x.Place}  {x.Username} · #{x.AstatId:D15} · {x.Rank} {x.Level} · {x.Xp} XP"))); }
            catch (Exception ex) { Card("Лидерборд", "Эта функция появится после обновления серверного API. " + Safe(ex.Message)); }
            try { var history = await api.GetProgressionHistoryAsync(); Card("История XP", history.Count == 0 ? "Подтверждённых начислений пока нет." : string.Join("\n", history.Select(x => $"+{x.Xp} XP · {(x.Source == "academy_course" ? "Курс Academy" : x.Source)} · {x.CreatedAt.ToLocalTime():g}"))); }
            catch (Exception ex) { Card("История XP", "Эта функция появится после обновления серверного API. " + Safe(ex.Message)); }
            foreach (var badge in progress.Achievements)
                Card($"⬡ {badge.Title} · {badge.Rarity}", badge.Description + $"\nПолучено: {badge.EarnedAt.ToLocalTime():d}");
            if (progress.Achievements.Count == 0) Card("Достижений пока нет", "Они появятся после подтверждённого события платформы.");
        }
        catch (Exception ex) { Card("Данные достижений недоступны", Explain(ex)); }
    }

    private async Task BuildSupportAsync()
    {
        Card("ASTAT Support", "Обращения сохраняются в общей базе сайта и настольного приложения. Их видят только владелец обращения и уполномоченная администрация.");
        body.Children.Add(Button("＋ Создать обращение", async () =>
        {
            var categories = new[] { ("Техническая проблема", "Technical"), ("Аккаунт", "Account"), ("Безопасность", "Security"), ("Предложение", "Suggestion"), ("Жалоба", "Report"), ("Обжалование блокировки", "Appeal") };
            var picker = new ComboBox { SelectedIndex = 0, MinWidth = 240 };
            foreach (var item in categories) picker.Items.Add(new ComboBoxItem { Content = item.Item1, Tag = item.Item2 });
            var subject = new TextBox { Header = "Тема", PlaceholderText = "Кратко опишите вопрос" };
            var message = new TextBox { Header = "Сообщение", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 110, PlaceholderText = "Не отправляйте пароли, коды входа или секретные ключи." };
            var panel = new StackPanel { Spacing = 12 }; panel.Children.Add(picker); panel.Children.Add(subject); panel.Children.Add(message);
            var dialog = new ContentDialog { Title = "Новое обращение", Content = panel, PrimaryButtonText = "Отправить", CloseButtonText = "Отмена", XamlRoot = Content.XamlRoot };
            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
            try
            {
                await api.CreateTicketAsync((picker.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Technical", subject.Text, message.Text);
                status.Text = "Обращение создано"; page = "Support"; RenderPage();
            }
            catch (Exception ex) { status.Text = "Support: " + Explain(ex); }
        }));
        try
        {
            var tickets = await api.GetTicketsAsync();
            if (tickets.Count == 0) Card("Пока нет обращений", "Создайте обращение, если нужна помощь.");
            foreach (var ticket in tickets)
            {
                var card = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(14), Spacing = 6, Margin = new Thickness(0, 5, 0, 5) };
                card.Children.Add(new TextBlock { Text = $"#{ticket.Id}  •  {ticket.Status}  •  {ticket.Priority}", Foreground = Brush("#FF7040") });
                card.Children.Add(new TextBlock { Text = ticket.Subject, FontSize = 18, Foreground = Brush("#E9EBF2") });
                card.Children.Add(new TextBlock { Text = $"{ticket.Category} · обновлено {ticket.UpdatedAt.ToLocalTime():g} · сообщений {ticket.Messages}", Foreground = Brush("#9299AA") });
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
            panel.Children.Add(new TextBlock { Text = $"#{ticket.Id} · {ticket.Subject} · {ticket.Status}", FontSize = 19, Foreground = Brush("#FF7040") });
            foreach (var message in messages)
            {
                var item = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(12), Spacing = 5 };
                item.Children.Add(new TextBlock { Text = $"{message.Sender}  •  #{message.SenderAstatId:D15}  •  {message.CreatedAt.ToLocalTime():g}", Foreground = Brush("#9299AA") });
                item.Children.Add(new TextBlock { Text = message.Body, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#E9EBF2") }); panel.Children.Add(item);
                if(message.AttachmentId is long attachmentId&&message.AttachmentName is string attachmentName)
                    panel.Children.Add(Button("Скачать вложение: "+attachmentName,async()=>await DownloadSupportAttachmentAsync(ticket.Id,attachmentId,attachmentName)));
            }
            if (ticket.Status is not ("Resolved" or "Closed"))
            {
                var reply = new TextBox { PlaceholderText = "Ответ…", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 75 };
                panel.Children.Add(reply); panel.Children.Add(Button("Отправить ответ", async () => { await api.PostTicketMessageAsync(ticket.Id, reply.Text); await OpenSupportTicketAsync(ticket); }));
                panel.Children.Add(Button("＋ Приложить .txt / .log / .csv / .json",async()=>await AttachSupportFileAsync(ticket)));
            }
            if (vm.IsOwner || vm.CanManageRoles || vm.ProfileRoleName.Contains("модератор", StringComparison.OrdinalIgnoreCase))
            {
                var states = new ComboBox { SelectedItem = ticket.Status, MinWidth = 200 };
                foreach (var state in new[] { "Open", "In Progress", "Waiting for User", "Resolved", "Closed" }) states.Items.Add(state);
                states.SelectedItem = ticket.Status; panel.Children.Add(states);
                panel.Children.Add(Button("Сохранить статус", async () => { await api.UpdateTicketAsync(ticket.Id, states.SelectedItem?.ToString() ?? ticket.Status, ticket.Priority); page = "Support"; RenderPage(); }));
            }
            var dialog = new ContentDialog { Title = "Обращение в поддержку", Content = new ScrollViewer { Content = panel, MaxHeight = 620 }, CloseButtonText = "Закрыть", XamlRoot = Content.XamlRoot };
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
            var content=await api.DownloadTicketAttachmentAsync(ticketId,attachmentId);await FileIO.WriteBytesAsync(file,content);status.Text="Вложение сохранено локально.";
        }
        catch(Exception ex){status.Text="Загрузка вложения: "+Explain(ex);}
    }

    private void Card(string title, string description)
    {
        var panel = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(16), Spacing = 7, Margin = new Thickness(0, 5, 0, 8) };
        panel.Children.Add(new TextBlock { Text = title, FontSize = 17, Foreground = Brush("#FF7040") }); panel.Children.Add(new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#CDD1DC") }); body.Children.Add(panel);
    }
    private Button Button(string text, Action action) { var b = new Button { Content = text, Background = Brush("#1A1B22"), Foreground = Brush("#E9EBF2"), BorderBrush = Brush("#333641"), Padding = new Thickness(11, 7, 11, 7) }; b.Click += (_, _) => action(); return b; }
    private Button Button(string text, Func<Task> action) { var b = Button(text, () => { _ = Run(action); }); return b; }
    private static async Task Run(Func<Task> action) { try { await action(); } catch { } }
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
        var box = new TextBox { Text = initial ?? "", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 42 };
        var dialog = new ContentDialog { Title = title, Content = box, PrimaryButtonText = "Сохранить", CloseButtonText = "Отмена", XamlRoot = App.Services.GetRequiredService<MainWindow>().Content.XamlRoot };
        return await dialog.ShowAsync() == ContentDialogResult.Primary ? box.Text : null;
    }
}





