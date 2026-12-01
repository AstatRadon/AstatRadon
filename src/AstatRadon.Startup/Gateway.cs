using System.Drawing;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Windows.Forms;
using System.Net.Http;
using AstatRadon.Core.Models;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;

internal sealed partial class Startup
{
    // Authentication and account endpoints are reverse-proxied at the domain root.
    // Only /api/health is exposed under the /api prefix.
    private const string PublicApi = "https://astatradon.online/";
    private readonly HttpClient gatewayHttp = new() { Timeout = TimeSpan.FromSeconds(20) };
    private readonly LocalStore gatewayStore = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon", "local.db"));
    private readonly Panel gatewayPanel = new();
    private readonly Label gatewayHeading = new();
    private readonly Label gatewayMessage = new();
    private readonly Button tabLogin = new();
    private readonly Button tabRegister = new();
    private readonly Button tabRecovery = new();
    private readonly Panel loginPage = new();
    private readonly Panel registerPage = new();
    private readonly Panel recoveryPage = new();
    private readonly TextBox loginEmail = new();
    private readonly TextBox loginPassword = new();
    private readonly TextBox registerName = new();
    private readonly TextBox registerEmail = new();
    private readonly TextBox registerPassword = new();
    private readonly TextBox registerConfirmation = new();
    private readonly TextBox recoveryEmail = new();
    private readonly Button loginPasswordVisibility = new();
    private readonly Button registerPasswordVisibility = new();
    private readonly Button registerConfirmationVisibility = new();
    private readonly Label registerPasswordStrength = new();
    private readonly CheckBox acceptTerms = new();
    private readonly List<ConstellationNode> constellation = new();
    private bool gatewayVisible;

    private string SessionPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon", "session.dat");

    private void BuildGateway()
    {
        var random = new Random(1701);
        for (int i = 0; i < 64; i++)
            constellation.Add(new ConstellationNode(random.NextSingle(), random.NextSingle(),
                (float)(random.NextDouble() - .5) * .00022f,
                (float)(random.NextDouble() - .5) * .00022f,
                random.NextDouble() * Math.PI * 2));

        gatewayPanel.BackColor = Color.FromArgb(16, 16, 21);
        gatewayPanel.BorderStyle = BorderStyle.FixedSingle;
        gatewayPanel.Visible = false;
        Controls.Add(gatewayPanel);

        gatewayHeading.Text = "ASTAT GATEWAY";
        gatewayHeading.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        gatewayHeading.ForeColor = Color.FromArgb(245, 245, 247);
        gatewayHeading.AutoSize = true;
        gatewayPanel.Controls.Add(gatewayHeading);

        AddTab(tabLogin, "Вход", 18, () => SelectGatewayPage(loginPage));
        AddTab(tabRegister, "Регистрация", 158, () => SelectGatewayPage(registerPage));
        AddTab(tabRecovery, "Восстановление", 298, () => SelectGatewayPage(recoveryPage));

        ConfigurePage(loginPage);
        AddField(loginPage, "Email", loginEmail, 18, 18);
        AddField(loginPage, "Пароль", loginPassword, 18, 102, true);
        AddPasswordVisibility(loginPage, loginPasswordVisibility, loginPassword);
        AddAction(loginPage, "Войти", 18, 190, LoginFromGateway);
        AddAction(loginPage, "Отправить письмо подтверждения повторно", 18, 238, ResendFromGateway, secondary: true);

        ConfigurePage(registerPage);
        AddField(registerPage, "Имя пользователя", registerName, 18, 12);
        AddField(registerPage, "Email", registerEmail, 18, 88);
        AddField(registerPage, "Пароль", registerPassword, 18, 164, true);
        AddPasswordVisibility(registerPage, registerPasswordVisibility, registerPassword);
        registerPasswordStrength.Text = "Минимум 8 символов; длинная уникальная фраза надёжнее.";
        registerPasswordStrength.ForeColor = Color.FromArgb(153, 153, 170);
        registerPasswordStrength.Font = new Font("Segoe UI", 8);
        registerPasswordStrength.AutoSize = false;
        registerPasswordStrength.SetBounds(18, 223, 386, 20);
        registerPage.Controls.Add(registerPasswordStrength);
        registerPassword.TextChanged += (_, _) => UpdatePasswordStrength();
        AddField(registerPage, "Повторите пароль", registerConfirmation, 18, 254, true);
        AddPasswordVisibility(registerPage, registerConfirmationVisibility, registerConfirmation);
        acceptTerms.Text = "Я принимаю условия использования";
        acceptTerms.ForeColor = Color.FromArgb(190, 190, 201);
        acceptTerms.BackColor = Color.Transparent;
        acceptTerms.SetBounds(18, 324, 400, 26);
        registerPage.Controls.Add(acceptTerms);
        AddAction(registerPage, "Создать аккаунт", 18, 366, RegisterFromGateway);

        ConfigurePage(recoveryPage);
        AddField(recoveryPage, "Email", recoveryEmail, 18, 18);
        AddAction(recoveryPage, "Восстановить пароль", 18, 102, ResetFromGateway);
        AddAction(recoveryPage, "Переотправить подтверждение", 18, 150, ResendFromGateway, secondary: true);

        gatewayMessage.ForeColor = Color.FromArgb(153, 153, 170);
        gatewayMessage.Font = new Font("Segoe UI", 9);
        gatewayMessage.AutoSize = false;
        gatewayMessage.TextAlign = ContentAlignment.MiddleCenter;
        gatewayPanel.Controls.Add(gatewayMessage);
        SelectGatewayPage(loginPage);
        LayoutGateway();
        Resize += (_, _) => LayoutGateway();
    }

    private void AddTab(Button button, string label, int left, Action action)
    {
        button.Text = label;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(54, 54, 64);
        button.FlatAppearance.BorderSize = 1;
        button.BackColor = Color.FromArgb(22, 22, 29);
        button.ForeColor = Color.FromArgb(205, 205, 213);
        button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        button.SetBounds(left, 48, 132, 34);
        button.Click += (_, _) => action();
        gatewayPanel.Controls.Add(button);
    }

    private static void ConfigurePage(Panel page)
    {
        page.BackColor = Color.Transparent;
        page.SetBounds(18, 94, 424, 408);
    }

    private void AddField(Panel page, string label, TextBox input, int left, int top, bool secret = false)
    {
        var caption = new Label
        {
            Text = label,
            ForeColor = Color.FromArgb(160, 160, 174),
            Font = new Font("Segoe UI", 9),
            AutoSize = true,
            Location = new Point(left, top)
        };
        input.BackColor = Color.FromArgb(9, 9, 13);
        input.ForeColor = Color.FromArgb(245, 245, 247);
        input.BorderStyle = BorderStyle.FixedSingle;
        input.Font = new Font("Segoe UI", 11);
        input.UseSystemPasswordChar = secret;
        input.SetBounds(left, top + 23, 386, 34);
        page.Controls.Add(caption);
        page.Controls.Add(input);
        gatewayPanel.Controls.Add(page);
    }

    private void AddPasswordVisibility(Panel page, Button button, TextBox input)
    {
        button.Text = "Показать";
        button.AccessibleName = "Показать пароль";
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(54, 54, 64);
        button.FlatAppearance.BorderSize = 1;
        button.BackColor = Color.FromArgb(22, 22, 29);
        button.ForeColor = Color.FromArgb(205, 205, 213);
        button.Font = new Font("Segoe UI", 8);
        button.Click += (_, _) =>
        {
            input.UseSystemPasswordChar = !input.UseSystemPasswordChar;
            button.Text = input.UseSystemPasswordChar ? "Показать" : "Скрыть";
            button.AccessibleName = input.UseSystemPasswordChar ? "Показать пароль" : "Скрыть пароль";
            input.Focus();
            input.SelectionStart = input.TextLength;
        };
        page.Controls.Add(button);
    }

    private void UpdatePasswordStrength()
    {
        string value = registerPassword.Text;
        int classes = (value.Any(char.IsLower) ? 1 : 0) + (value.Any(char.IsUpper) ? 1 : 0) +
            (value.Any(char.IsDigit) ? 1 : 0) + (value.Any(ch => !char.IsLetterOrDigit(ch)) ? 1 : 0);
        (string Text, Color Color) state = value.Length switch
        {
            0 => ("Минимум 8 символов; длинная уникальная фраза надёжнее.", Color.FromArgb(153, 153, 170)),
            < 8 => ("Слабый · нужно не менее 8 символов.", Color.FromArgb(239, 68, 68)),
            < 12 => ("Допустимый · длинная уникальная фраза надёжнее.", Color.FromArgb(245, 158, 11)),
            _ when classes >= 3 => ("Хороший по длине и разнообразию · используйте уникальную фразу.", Color.FromArgb(34, 197, 94)),
            _ => ("Умеренный · добавьте разные типы символов или увеличьте длину.", Color.FromArgb(245, 158, 11))
        };
        registerPasswordStrength.Text = state.Text;
        registerPasswordStrength.ForeColor = state.Color;
    }

    private void AddAction(Panel page, string label, int left, int top, Func<Task> action, bool secondary = false)
    {
        var button = new Button
        {
            Text = label,
            FlatStyle = FlatStyle.Flat,
            BackColor = secondary ? Color.FromArgb(24, 24, 31) : Color.FromArgb(255, 77, 13),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", secondary ? 9 : 10, FontStyle.Bold),
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = secondary ? 1 : 0;
        button.FlatAppearance.BorderColor = Color.FromArgb(62, 62, 72);
        button.SetBounds(left, top, 386, secondary ? 38 : 42);
        button.Click += async (_, _) =>
        {
            button.Enabled = false;
            try { await action(); }
            catch (Exception ex) { SetGatewayMessage(ex.Message, true); }
            finally { button.Enabled = true; }
        };
        page.Controls.Add(button);
    }

    private void SelectGatewayPage(Panel page)
    {
        loginPage.Visible = page == loginPage;
        registerPage.Visible = page == registerPage;
        recoveryPage.Visible = page == recoveryPage;
        gatewayHeading.Text = page == loginPage ? "ASTAT GATEWAY · ВХОД" :
            page == registerPage ? "ASTAT GATEWAY · РЕГИСТРАЦИЯ" : "ASTAT GATEWAY · ДОСТУП";
        LayoutGateway();
    }

    private void LayoutGateway()
    {
        if (gatewayPanel.IsDisposed) return;
        int width = Math.Min(460, Math.Max(360, ClientSize.Width - 40));
        int height = registerPage.Visible ? 600 : loginPage.Visible ? 510 : 460;
        int top = Math.Max(16, (ClientSize.Height - height) / 2 + 56);
        top = Math.Min(top, Math.Max(16, ClientSize.Height - height - 16));
        gatewayPanel.SetBounds((ClientSize.Width - width) / 2, top, width, height);
        gatewayHeading.SetBounds(18, 16, width - 36, 24);
        tabLogin.SetBounds(18, 48, (width - 52) / 3, 34);
        tabRegister.SetBounds(26 + (width - 52) / 3, 48, (width - 52) / 3, 34);
        tabRecovery.SetBounds(34 + 2 * (width - 52) / 3, 48, (width - 52) / 3, 34);
        foreach (var page in new[] { loginPage, registerPage, recoveryPage })
            page.SetBounds(18, 94, width - 36, page == registerPage ? 438 : page == loginPage ? 342 : 300);
        foreach (var textBox in new[] { loginEmail, loginPassword, registerName, registerEmail, registerPassword, registerConfirmation, recoveryEmail })
            textBox.Width = width - 74;
        foreach (var button in new[] { loginPage, registerPage, recoveryPage }.SelectMany(page => page.Controls.OfType<Button>()))
            button.Width = width - 74;
        acceptTerms.Width = width - 74;
        foreach (var (input, button) in new[]
        {
            (loginPassword, loginPasswordVisibility),
            (registerPassword, registerPasswordVisibility),
            (registerConfirmation, registerConfirmationVisibility)
        })
        {
            input.Width = Math.Max(120, input.Parent!.ClientSize.Width - 114);
            button.SetBounds(input.Left + input.Width + 8, input.Top, Math.Min(70, input.Parent.ClientSize.Width - input.Left - input.Width - 8), input.Height);
        }
        registerPasswordStrength.Width = registerPage.ClientSize.Width - 36;
        gatewayMessage.SetBounds(18, height - 60, width - 36, 42);
    }

    private void ShowGateway(string message = "Войдите, чтобы открыть рабочее пространство.")
    {
        gatewayVisible = true;
        expanded = false;
        log.Visible = false;
        details.Visible = false;
        proceed.Visible = false;
        status.Visible = false;
        TopMost = false;
        gatewayPanel.Visible = true;
        SetGatewayMessage(message, false);
        LayoutGateway();
        Invalidate();
    }

    private void SetGatewayMessage(string message, bool error)
    {
        if (InvokeRequired) { BeginInvoke(new Action<string, bool>(SetGatewayMessage), message, error); return; }
        gatewayMessage.Text = message;
        gatewayMessage.ForeColor = error ? Red : Color.FromArgb(153, 153, 170);
    }

    private void PaintConstellation(Graphics graphics, double seconds)
    {
        int width = Math.Max(1, ClientSize.Width);
        int height = Math.Max(1, ClientSize.Height);
        var points = new PointF[constellation.Count];
        var links = new int[constellation.Count];

        for (int i = 0; i < constellation.Count; i++)
        {
            ConstellationNode node = constellation[i];
            node.X += node.Dx;
            node.Y += node.Dy;
            if (node.X < 0) node.X += 1;
            if (node.X > 1) node.X -= 1;
            if (node.Y < 0) node.Y += 1;
            if (node.Y > 1) node.Y -= 1;
            points[i] = new PointF(node.X * width, node.Y * height);
        }

        for (int i = 0; i < points.Length; i++)
        {
            if (links[i] >= 3) continue;
            for (int j = i + 1; j < points.Length && links[i] < 3; j++)
            {
                if (links[j] >= 3) continue;
                float dx = points[i].X - points[j].X;
                float dy = points[i].Y - points[j].Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                if (distance > 165) continue;
                int alpha = Math.Max(2, (int)(17 * (1 - distance / 165f)));
                using var pen = new Pen(Color.FromArgb(alpha, Color.FromArgb(255, 77, 13)), .7f);
                graphics.DrawLine(pen, points[i], points[j]);
                links[i]++; links[j]++;
            }
        }

        for (int i = 0; i < points.Length; i++)
        {
            double pulse = Math.Sin(seconds * .42 + constellation[i].Phase);
            bool signal = pulse > .9993 && i % 7 == 0;
            Color color = signal ? Color.FromArgb(255, 77, 13) :
                i % 19 == 0 ? Color.FromArgb(174, 66, 91) : Color.FromArgb(110, 120, 140);
            int alpha = signal ? 210 : (int)(28 + (pulse + 1) * 10);
            float radius = signal ? 3.2f : 1.5f;
            using var brush = new SolidBrush(Color.FromArgb(alpha, color));
            graphics.FillEllipse(brush, points[i].X - radius, points[i].Y - radius, radius * 2, radius * 2);
        }

        using var labelFont = new Font("Consolas", 8, FontStyle.Regular, GraphicsUnit.Pixel);
        using var labelBrush = new SolidBrush(Color.FromArgb(30, 180, 180, 195));
        graphics.DrawString("NODE / 064", labelFont, labelBrush, 28, 30);
        graphics.DrawString("TRACE: SECURE", labelFont, labelBrush, width - 142, 30);
        graphics.DrawString("LINK / SIGNAL", labelFont, labelBrush, 28, height - 44);

        if (gatewayVisible)
        {
            float centerX = width / 2f;
            float centerY = gatewayPanel.Top + gatewayPanel.Height / 2f;
            for (int i = 22; i >= 1; i--)
            {
                float w = 480 + i * 18;
                float h = 410 + i * 18;
                using var glow = new SolidBrush(Color.FromArgb(1 + (22 - i) / 2, 255, 77, 13));
                graphics.FillEllipse(glow, centerX - w / 2, centerY - h / 2, w, h);
            }
        }
    }

    private sealed class ConstellationNode(float x, float y, float dx, float dy, double phase)
    {
        public float X = x, Y = y, Dx = dx, Dy = dy;
        public double Phase = phase;
    }

    private async Task LoginFromGateway()
    {
        string email = loginEmail.Text.Trim();
        string password = loginPassword.Text;
        SetGatewayMessage("Проверяю аккаунт…", false);
        try
        {
            var profile = await Task.Run(async () =>
            {
                AccountClient account = await CreateAccountClientAsync();
                await account.LoginAsync(new LoginRequest(email, password));
                var result = await account.ProfileAsync();
                if (!result.EmailConfirmed) throw new InvalidOperationException("Сначала подтвердите адрес по ссылке из письма.");
                await SaveGatewaySessionAsync(account.Session!);
                return result;
            });
            loginPassword.Clear();
            SetGatewayMessage("Здравствуйте, " + profile.UserName + ". Открываю AstatRadon…", false);
            await OpenDesktop();
        }
        catch (Exception ex) { loginPassword.Clear(); LogGatewayFailure("login", ex); SetGatewayMessage(ExplainGatewayError(ex), true); }
    }

    private async Task RegisterFromGateway()
    {
        string userName = registerName.Text.Trim();
        string email = registerEmail.Text.Trim();
        string password = registerPassword.Text;
        string confirmation = registerConfirmation.Text;
        bool termsAccepted = acceptTerms.Checked;
        SetGatewayMessage("Отправляю письмо для подтверждения…", false);
        try
        {
            await Task.Run(async () =>
            {
                if (string.IsNullOrWhiteSpace(userName)) throw new ArgumentException("Введите имя пользователя.");
                if (!string.Equals(password, confirmation, StringComparison.Ordinal))
                    throw new ArgumentException("Пароли не совпадают.");
                if (!termsAccepted) throw new ArgumentException("Для регистрации нужно принять условия использования.");
                AccountClient account = await CreateAccountClientAsync();
                await account.RegisterAsync(new RegisterRequest(userName, email, password, true));
            });
            loginEmail.Text = email;
            registerPassword.Clear();
            registerConfirmation.Clear();
            SelectGatewayPage(loginPage);
            SetGatewayMessage("Письмо отправлено. Подтвердите адрес по ссылке из письма, затем войдите.", false);
        }
        catch (Exception ex) { LogGatewayFailure("register", ex); SetGatewayMessage(ExplainGatewayError(ex), true); }
    }

    private Task ResendFromGateway() => RunGatewayEmailActionAsync(
        string.IsNullOrWhiteSpace(loginEmail.Text) ? (registerPage.Visible ? registerEmail.Text : recoveryEmail.Text) : loginEmail.Text,
        resend: true);

    private Task ResetFromGateway() => RunGatewayEmailActionAsync(recoveryEmail.Text, resend: false);

    private async Task RunGatewayEmailActionAsync(string email, bool resend)
    {
        try
        {
            await Task.Run(async () =>
            {
                AccountClient account = await CreateAccountClientAsync();
                if (resend) await account.ResendAsync(email.Trim());
                else await account.RequestResetAsync(email.Trim());
            });
            SetGatewayMessage(resend ? "Если требуется подтверждение, письмо отправлено." :
                "Если аккаунт с таким адресом существует, письмо для восстановления отправлено.", false);
        }
        catch (Exception ex) { LogGatewayFailure(resend ? "resend" : "reset", ex); SetGatewayMessage(ExplainGatewayError(ex), true); }
    }

    private async Task<AccountClient> CreateAccountClientAsync()
    {
        await gatewayStore.InitializeAsync();
        string? deviceId = await gatewayStore.GetSettingAsync("deviceId");
        if (string.IsNullOrWhiteSpace(deviceId))
        {
            deviceId = Guid.NewGuid().ToString("N");
            await gatewayStore.SetSettingAsync("deviceId", deviceId);
        }
        await gatewayStore.SetSettingAsync("api", PublicApi.TrimEnd('/'));
        var account = new AccountClient(gatewayHttp);
        account.Configure(PublicApi);
        account.SetDeviceIdentity(deviceId, Environment.MachineName);
        return account;
    }

    private async Task<bool> TryRestoreGatewaySessionAsync()
    {
        if (!File.Exists(SessionPath)) return false;
        try
        {
            var vault = new GatewaySessionVault();
            SessionResponse? session = await vault.LoadAsync();
            if (session is null) return false;
            AccountClient account = await CreateAccountClientAsync();
            account.Restore(session);
            await account.RefreshAsync();
            var profile = await account.ProfileAsync();
            if (!profile.EmailConfirmed || account.Session is null) return false;
            await vault.SaveAsync(account.Session);
            return true;
        }
        catch
        {
            try { File.Delete(SessionPath); } catch { }
            return false;
        }
    }

    private async Task SaveGatewaySessionAsync(SessionResponse session)
    {
        var vault = new GatewaySessionVault();
        await vault.SaveAsync(session);
        await gatewayStore.SetSettingAsync("api", PublicApi.TrimEnd('/'));
    }

    private static string ExplainGatewayError(Exception exception)
    {
        Exception cause = exception.GetBaseException();
        if (cause is HttpRequestException or TaskCanceledException)
            return "Сервер авторизации недоступен. Проверьте подключение к интернету.";
        if (cause is AccountApiException apiException)
        {
            return apiException.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => "Вход не выполнен. Проверьте пароль и подтвердите email по ссылке из письма.",
                System.Net.HttpStatusCode.BadRequest => "Сервер отклонил введённые данные (HTTP 400). Проверьте email и заполненные поля.",
                System.Net.HttpStatusCode.NotFound => "Маршрут авторизации не найден (HTTP 404). Обновите адрес API в настройках приложения.",
                System.Net.HttpStatusCode.TooManyRequests => "Слишком много попыток. Подождите и попробуйте снова.",
                System.Net.HttpStatusCode.InternalServerError => "Сервер авторизации вернул ошибку (HTTP 500). Повторите позже; код записан в локальный журнал.",
                System.Net.HttpStatusCode.BadGateway => "Промежуточный сервер не получил ответ API (HTTP 502). Попробуйте позже.",
                System.Net.HttpStatusCode.ServiceUnavailable => "Сервис авторизации временно недоступен (HTTP 503). Попробуйте позже.",
                System.Net.HttpStatusCode.GatewayTimeout => "Сервер авторизации не ответил вовремя (HTTP 504). Попробуйте позже.",
                _ => apiException.Message + " (HTTP " + (int)apiException.StatusCode + ")"
            };
        }
        if (cause is ArgumentException or InvalidOperationException) return cause.Message;
        return "Не удалось выполнить запрос. Проверьте введённые данные и повторите попытку.";
    }

    private static void LogGatewayFailure(string operation, Exception exception)
    {
        try
        {
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon");
            Directory.CreateDirectory(directory);
            string details = exception is AccountApiException api
                ? " HTTP=" + (int)api.StatusCode
                : " Exception=" + exception.GetBaseException().GetType().Name;
            File.AppendAllText(Path.Combine(directory, "gateway.log"),
                DateTimeOffset.UtcNow.ToString("O") + " " + operation + details + Environment.NewLine);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private sealed class GatewaySessionVault
    {
        private readonly string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AstatRadon", "session.dat");

        public async Task<SessionResponse?> LoadAsync()
        {
            if (!File.Exists(path)) return null;
            byte[] cipher = await File.ReadAllBytesAsync(path);
            byte[] plain;
            try { plain = ProtectedData.Unprotect(cipher, null, DataProtectionScope.CurrentUser); }
            finally { CryptographicOperations.ZeroMemory(cipher); }
            try { return JsonSerializer.Deserialize<SessionResponse>(plain); }
            finally { CryptographicOperations.ZeroMemory(plain); }
        }

        public async Task SaveAsync(SessionResponse? session)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            if (session is null) { File.Delete(path); return; }
            byte[] plain = JsonSerializer.SerializeToUtf8Bytes(session);
            try
            {
                byte[] cipher = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
                try
                {
                    string temporary = path + ".tmp";
                    await File.WriteAllBytesAsync(temporary, cipher);
                    File.Move(temporary, path, overwrite: true);
                }
                finally { CryptographicOperations.ZeroMemory(cipher); }
            }
            finally { CryptographicOperations.ZeroMemory(plain); }
        }
    }
}
