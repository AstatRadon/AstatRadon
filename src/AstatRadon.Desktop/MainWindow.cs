using System.Security.Cryptography;
using System.Text;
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

namespace AstatRadon.Desktop;

public sealed class MainWindow : Window
{
    private static readonly string[] Nav = ["Workspace", "Arsenal", "Investigations", "Nexus", "Dispatch", "Identity", "Academy", "Achievements", "Plans", "Support", "GitHub", "Settings", "Moderation"];
    private readonly ShellViewModel vm;
    private readonly AccountClient account;
    private readonly CommunityApiClient api;
    private readonly Grid body = new();
    private readonly TextBlock status = new() { Text = "Подключение…", Foreground = Brush("#8B93A7"), Margin = new Thickness(12, 4, 12, 10) };
    private string page = "Обзор", channel = "general", roleFilter = "all";
    private long? replyId;
    private string? requestedProfile;
    private DispatcherQueueTimer? refreshTimer;
    private bool loading;

    public MainWindow(ShellViewModel vm, AccountClient account, CommunityApiClient api)
    {
        this.vm = vm; this.account = account; this.api = api;
        Title = "AstatRadon";
        try { AppWindow.Resize(new SizeInt32(1440, 920)); } catch { }
        var root = new Grid { Background = Brush("#090A0E") };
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
        header.Children.Add(new TextBlock { Text = "ASTATRADON  /  " + page.ToUpperInvariant(), FontSize = 13, Foreground = Brush("#AEB4C3"), VerticalAlignment = VerticalAlignment.Center });
        var identity = new TextBlock { Text = "ACCOUNT  •  " + (string.IsNullOrWhiteSpace(vm.UserName) ? "не авторизован" : vm.UserName + (vm.IsOwner ? "  /  OWNER" : "")), Foreground = Brush("#FF6A35"), VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(identity, 1); header.Children.Add(identity); Grid.SetRow(header, 0); main.Children.Add(header);
        var scroller = new ScrollViewer { Content = body, Padding = new Thickness(24), VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; Grid.SetRow(scroller, 1); main.Children.Add(scroller);
        Grid.SetColumn(main, 1); Grid.SetRow(main, 0); root.Children.Add(main);
        var context = new StackPanel { Background = Brush("#101116"), Padding = new Thickness(14, 22, 12, 12), Spacing = 8 };
        context.Children.Add(new TextBlock { Text = "CONTEXT", FontSize = 11, Foreground = Brush("#737B8F") });
        context.Children.Add(new TextBlock { Text = "Платформа", FontSize = 18, Foreground = Brush("#E8EAF1") });
        context.Children.Add(new TextBlock { Text = "API · astatradon.online", Foreground = Brush("#9BA2B2"), TextWrapping = TextWrapping.Wrap });
        context.Children.Add(new TextBlock { Text = "Состояние соединения отображается в строке состояния.", Foreground = Brush("#777F92"), TextWrapping = TextWrapping.Wrap });
        context.Children.Add(new Border { Height = 1, Background = Brush("#292B35"), Margin = new Thickness(0, 8, 0, 8) });
        context.Children.Add(new TextBlock { Text = "СЕССИЯ", FontSize = 11, Foreground = Brush("#737B8F") });
        context.Children.Add(new TextBlock { Text = string.IsNullOrWhiteSpace(vm.UserName) ? "Требуется вход" : vm.UserName, Foreground = Brush("#FF7040"), TextWrapping = TextWrapping.Wrap });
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
            case "Nexus": BuildNexus(); break;
            case "Dispatch": _ = BuildDispatchAsync(); break;
            case "Identity": _ = BuildIdentityAsync(); break;
            case "Arsenal": BuildArsenal(); break;
            case "Настройки": _ = BuildSettingsAsync(); break;
            case "Модерация": _ = BuildModerationAsync(); break;
            default: BuildOverview(); break;
        }
        if (!vm.HasProfileAccount) { body.Children.Clear(); BuildGateway(); }
    }

    private void BuildGateway()
    {
        Card("ASTAT GATEWAY · ВХОД", "Войдите или создайте аккаунт. Имя пользователя закрепляется за ASTAT ID.");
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
        catch (Exception ex) { status.Text = "Nexus недоступен: " + Safe(ex.Message); }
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
        catch (Exception ex) { status.Text = "Nexus: " + Safe(ex.Message); }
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
            var p = await api.GetProfileAsync(username); Card(p.DisplayName ?? p.Username, $"@{p.Username}    •    {p.Role}    •    зарегистрирован {p.CreatedAt:yyyy-MM-dd}");
            if (p.AvatarData is { Length: < 2_000_000 } avatar && avatar.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(avatar, UriKind.Absolute, out var avatarUri)) body.Children.Add(new Image { Source = new BitmapImage(avatarUri), Width = 128, Height = 128, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Left });
            var astatId = $"#{p.AstatId:D15}"; Card("ASTAT ID", astatId);
            body.Children.Add(Button("Копировать ASTAT ID", () => { var data = new DataPackage(); data.SetText(astatId); Clipboard.SetContent(data); status.Text = "ASTAT ID скопирован"; }));
            if (!string.IsNullOrWhiteSpace(p.Specialization)) Card("Специализация", p.Specialization);
            if (!string.IsNullOrWhiteSpace(p.About)) Card("О себе", p.About);
            TagLine("Навыки", p.Skills, "#FF4D0D"); TagLine("Языки программирования", p.Languages, "#22D3EE"); TagLine("Операционные системы", p.OperatingSystems, "#38BDF8"); TagLine("Профессиональные интересы", p.Interests, "#A78BFA");
            if (string.Equals(p.Username, vm.UserName, StringComparison.OrdinalIgnoreCase)) body.Children.Add(Button("Редактировать публичный профиль", async () => await EditProfile(p)));
            Card("Уровень, баннер и достижения", "Серверный API профиля пока не передаёт эти поля. Здесь они не подменяются вымышленными данными.");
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
        var publicKeys = await Prompt("Приватность: перечислите через запятую публичные поля: about, specialization, skills, languages, operatingSystems, interests, github, experience, avatar", string.Join(", ", visibility.Where(x => x.Value).Select(x => x.Key)));
        foreach (var key in new[] { "about", "specialization", "skills", "languages", "operatingSystems", "interests", "github", "experience", "avatar" }) visibility[key] = Split(publicKeys).Contains(key, StringComparer.OrdinalIgnoreCase);
        try { await api.UpdateProfileAsync(new ProfileWriteRequest(display, about, spec, Split(skills), Split(languages), Split(systems), Split(interests), github, experience, p.AvatarData, visibility)); RenderPage(); } catch (Exception ex) { status.Text = Safe(ex.Message); }
    }
    private void TagLine(string title, string[]? values, string color)
    {
        var panel = new StackPanel { Spacing = 6, Margin = new Thickness(0, 6, 0, 8) }; panel.Children.Add(new TextBlock { Text = title, Foreground = Brush("#9299AA") });
        var tags = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var value in (values ?? []).Take(12)) tags.Children.Add(new Border { Background = Brush("#191A20"), BorderBrush = Brush(color), BorderThickness = new Thickness(1), Padding = new Thickness(8, 4, 8, 4), Child = new TextBlock { Text = value, Foreground = Brush(color), FontSize = 12 } });
        if (tags.Children.Count == 0) tags.Children.Add(new TextBlock { Text = "Не указано", Foreground = Brush("#737B8F") }); panel.Children.Add(tags); body.Children.Add(panel);
    }

    private void BuildArsenal()
    {
        Card("ASTAT Arsenal", "Локальные операции запускаются средствами существующего ToolEngine. Внешние источники без API интеграции явно помечены.");
        var category = new ComboBox { Width = 260, PlaceholderText = "Категория" };
        var tool = new ComboBox { Width = 360, PlaceholderText = "Инструмент" };
        foreach (var c in new[] { "OSINT Intelligence", "Digital Investigations", "Network Security", "Web Security", "Digital Forensics", "Threat Intelligence", "Cryptography", "System Security", "Developer Utilities" }) category.Items.Add(c);
        category.SelectedIndex = 0;
        var statusLabel = new TextBlock { Foreground = Brush("#32D583"), VerticalAlignment = VerticalAlignment.Center };
        var selector = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 }; selector.Children.Add(category); selector.Children.Add(tool); selector.Children.Add(statusLabel); body.Children.Add(selector);
        var search = new TextBox { PlaceholderText = "Поиск по каталогу" }; body.Children.Add(search);
        var input = new TextBox { PlaceholderText = "Входные данные", AcceptsReturn = true, MinHeight = 90, TextWrapping = TextWrapping.Wrap }; body.Children.Add(input);
        var output = new TextBox { PlaceholderText = "Результат", AcceptsReturn = true, MinHeight = 120, IsReadOnly = true, TextWrapping = TextWrapping.Wrap }; body.Children.Add(output);
        var catalog = new Dictionary<string, (string Label, string? Id, string State)[]>
        {
            ["OSINT Intelligence"] = [("Domain Intelligence · DNS", "recon.dns", "Установлено"), ("IP Intelligence", "recon.ip", "Установлено"), ("ASN Lookup", null, "Coming Soon"), ("RDAP / WHOIS", null, "Coming Soon"), ("DNS Intelligence", "recon.dns", "Установлено"), ("Certificate Search", null, "API Required"), ("Public Profile Research", null, "Coming Soon"), ("Metadata Inspector", null, "Coming Soon"), ("Source Verification", "security.tls-certificate", "Установлено")],
            ["Digital Investigations"] = [("Case Manager", null, "Coming Soon"), ("Evidence Vault", null, "Coming Soon"), ("Link Graph", null, "Coming Soon"), ("Timeline Builder", null, "Coming Soon"), ("Entity Manager", null, "Coming Soon"), ("Research Notes", null, "Coming Soon"), ("Evidence Integrity · SHA-256", "sha256", "Установлено")],
            ["Network Security"] = [("Network Interfaces", "network.interfaces", "Установлено"), ("DNS Lookup", "recon.dns", "Установлено"), ("Authorized Port Audit", null, "Coming Soon"), ("Ping Monitor", null, "Coming Soon"), ("Traceroute", null, "Coming Soon"), ("Service Inspector", null, "Coming Soon")],
            ["Web Security"] = [("HTTP Inspector", "security.http-headers", "Установлено"), ("Security Headers", "security.http-headers", "Установлено"), ("TLS Inspector", "security.tls-certificate", "Установлено"), ("Cookie Analyzer", null, "Coming Soon"), ("URL Analyzer", null, "Coming Soon"), ("Web Configuration Audit", null, "Coming Soon")],
            ["Digital Forensics"] = [("File Hash Analyzer · SHA-256", "sha256", "Установлено"), ("File Signature Inspector", null, "Coming Soon"), ("EXIF Inspector", null, "Coming Soon"), ("Log Analyzer", "analyze", "Установлено"), ("Evidence Verification", "sha512", "Установлено")],
            ["Threat Intelligence"] = [("IOC Lookup", null, "API Required"), ("IP Reputation", null, "API Required"), ("Domain Reputation", null, "API Required"), ("URL Reputation", null, "API Required"), ("Hash Reputation", null, "API Required"), ("CVE Explorer", null, "API Required"), ("Threat Feed Viewer", null, "API Required")],
            ["Cryptography"] = [("Password Generator", "bytes", "Установлено"), ("SHA-256", "sha256", "Установлено"), ("SHA-512", "sha512", "Установлено"), ("Base64 Encode", "base64.encode", "Установлено"), ("Base64 Decode", "base64.decode", "Установлено"), ("UUID Generator", "uuid", "Установлено"), ("Encoding Inspector", "utf8", "Установлено")],
            ["System Security"] = [("System Information", null, "Coming Soon"), ("Process Inspector", null, "Coming Soon"), ("Local Security Audit", null, "Coming Soon"), ("Network Configuration", "network.interfaces", "Установлено"), ("System Logs", null, "Coming Soon")],
            ["Developer Utilities"] = [("JSON Formatter", "json.pretty", "Установлено"), ("XML Formatter", "xml.pretty", "Установлено"), ("Regex Tester", null, "Coming Soon"), ("Timestamp Converter", null, "Coming Soon"), ("Code Templates", "code.template", "Установлено"), ("Text Analyzer", "analyze", "Установлено"), ("URL Encode", "url.encode", "Установлено"), ("URL Decode", "url.decode", "Установлено")]
        };
        void RefreshCatalog()
        {
            var items = catalog[category.SelectedItem?.ToString() ?? "OSINT Intelligence"].Where(x => string.IsNullOrWhiteSpace(search.Text) || x.Label.Contains(search.Text, StringComparison.OrdinalIgnoreCase)).ToArray();
            tool.Items.Clear(); foreach (var item in items) tool.Items.Add(new ComboBoxItem { Content = item.Label, Tag = item }); if (tool.Items.Count > 0) tool.SelectedIndex = 0;
        }
        category.SelectionChanged += (_, _) => RefreshCatalog(); search.TextChanged += (_, _) => RefreshCatalog(); RefreshCatalog();
        tool.SelectionChanged += (_, _) => { if (tool.SelectedItem is ComboBoxItem i && i.Tag is ValueTuple<string, string?, string> tuple) statusLabel.Text = tuple.Item3; };
        body.Children.Add(Button("Выполнить", async () =>
        {
            if (tool.SelectedItem is not ComboBoxItem selected || selected.Tag is not ValueTuple<string, string?, string> entry) { status.Text = "Выберите инструмент из каталога."; return; }
            if (entry.Item2 is null) { status.Text = "Этот инструмент пока обозначен как " + (entry.Item3 == "API Required" ? "API Required." : "Coming Soon."); return; }
            try
            {
                var source = entry.Item2 == "bytes" && string.IsNullOrWhiteSpace(input.Text) ? "32" : input.Text;
                output.Text = await Task.Run(() => ToolEngine.Execute(entry.Item2, source));
                status.Text = "Готово • результат рассчитан существующим локальным ядром";
            }
            catch (Exception ex) { status.Text = "Ошибка: " + Safe(ex.Message); }
        }));
        Card("API Required / Coming Soon", "Сетевые репутационные сервисы и функции без действующей интеграции не подменяются фиктивными результатами.");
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
        try { var reports = await api.GetReportsAsync(); foreach (var r in reports) Card($"Жалоба #{r.Id} • #{r.MessageId} • #{r.Channel}", $"Причина: {r.Reason}\n{r.Body}\nОтправитель: {r.Reporter} • #{r.ReporterAstatId:D15}"); if (reports.Count == 0) Card("Очередь пуста", "Новых жалоб нет."); }
        catch (Exception ex) { Card("Модерация недоступна", Safe(ex.Message)); }
    }

    private void Card(string title, string description)
    {
        var panel = new StackPanel { Background = Brush("#111218"), Padding = new Thickness(16), Spacing = 7, Margin = new Thickness(0, 5, 0, 8) };
        panel.Children.Add(new TextBlock { Text = title, FontSize = 17, Foreground = Brush("#FF7040") }); panel.Children.Add(new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#CDD1DC") }); body.Children.Add(panel);
    }
    private Button Button(string text, Action action) { var b = new Button { Content = text, Background = Brush("#1A1B22"), Foreground = Brush("#E9EBF2"), BorderBrush = Brush("#333641"), Padding = new Thickness(11, 7, 11, 7) }; b.Click += (_, _) => action(); return b; }
    private Button Button(string text, Func<Task> action) { var b = Button(text, () => _ = Run(action)); return b; }
    private static async Task Run(Func<Task> action) { try { await action(); } catch { } }
    private static SolidColorBrush Brush(string value) => new(Microsoft.UI.ColorHelper.FromArgb(Convert.ToByte(value[1..3], 16), Convert.ToByte(value[3..5], 16), Convert.ToByte(value[5..7], 16), Convert.ToByte(value[7..9], 16)));
    private static string Safe(string s) => s.Length > 280 ? s[..280] : s;
    private static string[] Split(string? s) => (s ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Take(30).ToArray();
    private static async Task<string?> Prompt(string title, string? initial = null)
    {
        var box = new TextBox { Text = initial ?? "", AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 42 };
        var dialog = new ContentDialog { Title = title, Content = box, PrimaryButtonText = "Сохранить", CloseButtonText = "Отмена", XamlRoot = App.Services.GetRequiredService<MainWindow>().Content.XamlRoot };
        return await dialog.ShowAsync() == ContentDialogResult.Primary ? box.Text : null;
    }
}
