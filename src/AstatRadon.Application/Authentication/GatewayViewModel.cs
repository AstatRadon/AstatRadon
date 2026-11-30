using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AstatRadon.Core.Models;
using AstatRadon.Core.Validation;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AstatRadon.Application.Authentication;

/// <summary>State and actions for the sign-in, registration, and recovery Gateway.</summary>
public sealed partial class GatewayViewModel : ObservableObject
{
    private readonly IAccountGateway account;
    private readonly ISessionVault vault;
    private readonly SemaphoreSlim operationGate = new(1, 1);

    [ObservableProperty] private string userName = "";
    [ObservableProperty] private string email = "";
    [ObservableProperty] private bool rememberMe = true;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isAuthenticated;
    [ObservableProperty] private string status = "Войдите или создайте аккаунт.";
    [ObservableProperty] private string error = "";
    [ObservableProperty] private ProfileResponse? profile;

    public GatewayViewModel(IAccountGateway account, ISessionVault vault)
    {
        this.account = account ?? throw new ArgumentNullException(nameof(account));
        this.vault = vault ?? throw new ArgumentNullException(nameof(vault));
    }

    public async Task RestoreRememberedSessionAsync(CancellationToken ct = default)
    {
        await RunAsync(async () =>
        {
            SessionResponse? saved = await vault.LoadAsync();
            if (saved is null)
            {
                account.Restore(null);
                return;
            }

            account.Restore(saved);
            try
            {
                await CompleteSignInAsync(ct);
                Status = "Сессия восстановлена.";
            }
            catch
            {
                account.Restore(null);
                await vault.SaveAsync(null);
                throw;
            }
        }, ct);
    }

    public Task LoginAsync(string password, CancellationToken ct = default) => RunAsync(async () =>
    {
        AccountValidation.ValidateEmail(Email);
        if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Введите пароль.");
        await account.LoginAsync(new LoginRequest(Email.Trim(), password), ct);
        await CompleteSignInAsync(ct);
        Status = "Вход выполнен.";
    }, ct);

    public Task RegisterAsync(string password, string confirmation, bool acceptedTerms, CancellationToken ct = default) => RunAsync(async () =>
    {
        AccountValidation.ValidateUserName(UserName.Trim());
        AccountValidation.ValidateEmail(Email);
        AccountValidation.ValidateNewPassword(password);
        if (!string.Equals(password, confirmation, StringComparison.Ordinal)) throw new ArgumentException("Пароли не совпадают.");
        if (!acceptedTerms) throw new ArgumentException("Для регистрации необходимо принять условия использования.");

        await account.RegisterAsync(new RegisterRequest(UserName.Trim(), Email.Trim(), password, true), ct);
        Status = "Письмо отправлено. Подтвердите адрес по ссылке из письма, затем войдите.";
    }, ct);

    public Task ResendConfirmationAsync(CancellationToken ct = default) => RunAsync(async () =>
    {
        AccountValidation.ValidateEmail(Email);
        await account.ResendAsync(Email.Trim(), ct);
        Status = "Если адресу требуется подтверждение, письмо отправлено.";
    }, ct);

    public Task RequestPasswordResetAsync(CancellationToken ct = default) => RunAsync(async () =>
    {
        AccountValidation.ValidateEmail(Email);
        await account.RequestResetAsync(Email.Trim(), ct);
        Status = "Если аккаунт с таким адресом существует, письмо для восстановления отправлено.";
    }, ct);

    public Task LogoutAsync(CancellationToken ct = default) => RunAsync(async () =>
    {
        try { await account.LogoutAsync(ct); }
        finally
        {
            account.Restore(null);
            Profile = null;
            IsAuthenticated = false;
            await vault.SaveAsync(null);
        }
        Status = "Вы вышли из аккаунта.";
    }, ct);

    private async Task CompleteSignInAsync(CancellationToken ct)
    {
        if (account.Session is null) throw new InvalidOperationException("Сервер не вернул сессию.");
        Profile = await account.ProfileAsync(ct);
        Email = Profile.Email;
        UserName = Profile.UserName;
        IsAuthenticated = true;
        await vault.SaveAsync(RememberMe ? account.Session : null);
    }

    private async Task RunAsync(Func<Task> action, CancellationToken ct)
    {
        await operationGate.WaitAsync(ct);
        try
        {
            IsBusy = true;
            Error = "";
            await action();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or TaskCanceledException)
        {
            Error = ex is TaskCanceledException ? "Запрос отменён или сервер не ответил вовремя." : ex.Message;
            Status = "Не удалось выполнить действие.";
        }
        finally
        {
            IsBusy = false;
            operationGate.Release();
        }
    }
}
