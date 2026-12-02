using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AstatRadon.Application.Authentication;
using AstatRadon.Core.Models;

namespace AstatRadon.Infrastructure.Networking;

public sealed class AccountClient(HttpClient client) : IAccountGateway
{
	private string deviceId = "";

	private string deviceName = "Устройство Windows";

	private Uri? apiBaseAddress;

	public SessionResponse? Session { get; private set; }

	public void SetDeviceIdentity(string id, string name)
	{
		deviceId = id;
		deviceName = name;
	}

	public void Configure(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? result) || result is null || result.Scheme != "https" || !string.IsNullOrEmpty(result.UserInfo))
		{
			throw new ArgumentException("Адрес API должен использовать HTTPS.");
		}
		apiBaseAddress = new Uri(result.AbsoluteUri.TrimEnd('/') + "/");
	}

	public void Restore(SessionResponse? session)
	{
		Session = session;
	}

	public async Task RegisterAsync(RegisterRequest request, CancellationToken ct = default(CancellationToken))
	{
		using (await PostAsync("auth/register", request, ct))
		{
		}
	}

	public async Task LoginAsync(LoginRequest request, CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await PostAsync("auth/login", request with
		{
			DeviceId = deviceId,
			DeviceName = deviceName
		}, ct);
		Session = (await response.Content.ReadFromJsonAsync<SessionResponse>(ct)) ?? throw new InvalidOperationException("Некорректный ответ сервера.");
	}

	public async Task RefreshAsync(CancellationToken ct = default(CancellationToken))
	{
		SessionResponse? session = Session;
		if (session is null)
		{
			return;
		}
		using HttpResponseMessage response = await PostAsync("auth/refresh", new TokenRequest(session.RefreshToken), ct);
		SessionResponse? refreshedSession = await response.Content.ReadFromJsonAsync<SessionResponse>(ct);
		if (refreshedSession is null)
		{
			Session = null;
			throw new InvalidOperationException("Некорректный ответ сервера при обновлении сессии.");
		}
		Session = refreshedSession;
	}

	public async Task LogoutAsync(CancellationToken ct = default(CancellationToken))
	{
		SessionResponse? session = Session;
		if (session is null)
		{
			return;
		}
		using (await PostAsync("auth/logout", new TokenRequest(session.RefreshToken), ct))
		{
			Session = null;
		}
	}

	public async Task RequestResetAsync(string email, CancellationToken ct = default(CancellationToken))
	{
		using (await PostAsync("auth/forgot", new EmailRequest(email), ct))
		{
		}
	}

	public async Task ResendAsync(string email, CancellationToken ct = default(CancellationToken))
	{
		using (await PostAsync("auth/resend", new EmailRequest(email), ct))
		{
		}
	}

	public async Task<IReadOnlyList<SessionInfo>> SessionsAsync(CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/sessions", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<SessionInfo>>(ct)) ?? new List<SessionInfo>();
	}

	public async Task RenameAsync(string name, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/rename", JsonContent.Create(new RenameRequest(name)), ct))
		{
		}
	}

	public async Task ChangePasswordAsync(string current, string replacement, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/change-password", JsonContent.Create(new ChangePasswordRequest(current, replacement)), ct))
		{
			Session = null;
		}
	}

	public async Task ChangeEmailAsync(string email, string password, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/change-email", JsonContent.Create(new ChangeEmailRequest(email, password)), ct))
		{
		}
	}

	public async Task DeleteAccountAsync(string password, string confirmation, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/delete", JsonContent.Create(new DeleteAccountRequest(password, confirmation)), ct))
		{
			Session = null;
		}
	}

	public async Task RevokeSessionAsync(SessionInfo session, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/revoke-session", JsonContent.Create(new RevokeSessionRequest(session.Family)), ct))
		{
			if (session.IsCurrent)
			{
				Session = null;
			}
		}
	}

	public async Task RevokeAllAsync(CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/revoke-all", null, ct))
		{
			Session = null;
		}
	}

	public async Task<ProfileResponse> ProfileAsync(CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/profile", null, ct);
		return await response.Content.ReadFromJsonAsync<ProfileResponse>(ct) ?? throw new InvalidOperationException("Некорректный ответ сервера для профиля.");
	}

	public Task<HttpResponseMessage> SendAuthorizedAsync(HttpMethod method, string relativePath, HttpContent? content = null, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(relativePath) || relativePath.StartsWith('/') ||
			Uri.TryCreate(relativePath, UriKind.Absolute, out _) || relativePath.Contains("..", StringComparison.Ordinal) ||
			relativePath.Contains('\\'))
		{
			throw new ArgumentException("Укажите относительный путь API.", nameof(relativePath));
		}
		return AuthorizedAsync(method, relativePath, content, ct);
	}

	public async Task<T> GetPublicAsync<T>(string relativePath, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(relativePath) || relativePath.StartsWith('/') ||
			Uri.TryCreate(relativePath, UriKind.Absolute, out _) || relativePath.Contains("..", StringComparison.Ordinal) ||
			relativePath.Contains('\\'))
		{
			throw new ArgumentException("Укажите относительный путь API.", nameof(relativePath));
		}

		using var response = await client.GetAsync(CreateRequestUri(relativePath), ct);
		await CheckAsync(response, ct);
		return await response.Content.ReadFromJsonAsync<T>(ct) ?? throw new InvalidDataException("Пустой ответ публичного API.");
	}

	public async Task<T> PostPublicAsync<T>(string relativePath, object payload, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(relativePath) || relativePath.StartsWith('/') ||
			Uri.TryCreate(relativePath, UriKind.Absolute, out _) || relativePath.Contains("..", StringComparison.Ordinal) ||
			relativePath.Contains('\\'))
		{
			throw new ArgumentException("Укажите относительный путь API.", nameof(relativePath));
		}

		using var response = await client.PostAsJsonAsync(CreateRequestUri(relativePath), payload, ct);
		await CheckAsync(response, ct);
		return await response.Content.ReadFromJsonAsync<T>(ct) ?? throw new InvalidDataException("Пустой ответ публичного API.");
	}

	public Task<HttpResponseMessage> SendAuthorizedStreamingAsync(HttpMethod method, string relativePath, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(relativePath) || relativePath.StartsWith('/') ||
			Uri.TryCreate(relativePath, UriKind.Absolute, out _) || relativePath.Contains("..", StringComparison.Ordinal) ||
		relativePath.Contains('\\'))
		{
			throw new ArgumentException("Укажите относительный путь API.", nameof(relativePath));
		}
		return AuthorizedAsync(method, relativePath, null, ct, HttpCompletionOption.ResponseHeadersRead);
	}

	public async Task<PlatformSettingsResponse?> GetPlatformSettingsAsync(CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await client.GetAsync(CreateRequestUri("platform/settings"), ct);
		response.EnsureSuccessStatusCode();
		return await response.Content.ReadFromJsonAsync<PlatformSettingsResponse>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetPublicReleasesAsync(CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await client.GetAsync(CreateRequestUri("releases"), ct);
		response.EnsureSuccessStatusCode();
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task UpdatePlatformSettingsAsync(PlatformSettingsRequest settings, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Put, "account/admin/platform-settings", JsonContent.Create(settings), ct))
		{
		}
	}

	public async Task<IReadOnlyList<AdminUserInfo>> SearchUsersAsync(string query, CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/users?query=" + Uri.EscapeDataString(query), null, ct);
		return (await response.Content.ReadFromJsonAsync<List<AdminUserInfo>>(ct)) ?? new List<AdminUserInfo>();
	}

	public async Task AssignRoleAsync(string userName, string role, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/admin/roles", JsonContent.Create(new AssignRoleRequest(userName, role)), ct))
		{
		}
	}

	public async Task<AdminUserInfo> RenameManagedUserAsync(string userName, string newUserName, CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, "account/admin/profile/rename", JsonContent.Create(new AdminRenameRequest(userName, newUserName)), ct);
		return await response.Content.ReadFromJsonAsync<AdminUserInfo>(ct) ?? throw new InvalidOperationException("Некорректный ответ сервера для профиля пользователя.");
	}

	public async Task<AdminUserInfo> ModerateUserAsync(ModerationRequest request, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/admin/moderation", JsonContent.Create(request), ct))
		{
		}
		IReadOnlyList<AdminUserInfo> users = await SearchUsersAsync(request.UserName, ct);
		foreach (AdminUserInfo user in users)
		{
			if (string.Equals(user.UserName, request.UserName, StringComparison.OrdinalIgnoreCase)) return user;
		}
		throw new InvalidOperationException("Учетная запись обновлена, но не вернулась из поиска.");
	}

	private async Task<HttpResponseMessage> AuthorizedAsync(HttpMethod method, string path, HttpContent? content, CancellationToken ct, HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead)
	{
		using HttpRequestMessage request = new HttpRequestMessage(method, CreateRequestUri(path))
		{
			Content = content
		};
		SessionResponse? session = Session;
		if (session is null)
		{
			throw new InvalidOperationException("Сначала войдите в аккаунт.");
		}
		if (session.ExpiresAt <= DateTimeOffset.UtcNow.AddSeconds(30.0))
		{
			await RefreshAsync(ct);
			session = Session ?? throw new InvalidOperationException("Сессия завершилась во время обновления.");
		}
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
		HttpResponseMessage response = await client.SendAsync(request, completionOption, ct);
		try
		{
			await CheckAsync(response, ct);
			return response;
		}
		catch
		{
			response.Dispose();
			throw;
		}
	}

	private Uri CreateRequestUri(string path)
	{
		return new Uri(apiBaseAddress ?? throw new InvalidOperationException("Задайте HTTPS-адрес backend в настройках."), path);
	}

	private async Task<HttpResponseMessage> PostAsync<T>(string path, T body, CancellationToken ct)
	{
		HttpResponseMessage response = await client.PostAsJsonAsync(CreateRequestUri(path), body, ct);
		try
		{
			await CheckAsync(response, ct);
			return response;
		}
		catch
		{
			response.Dispose();
			throw;
		}
	}

	private static async Task CheckAsync(HttpResponseMessage response, CancellationToken ct)
	{
		if (response.IsSuccessStatusCode)
		{
			return;
		}
		string message = response.StatusCode switch
		{
			HttpStatusCode.Unauthorized => "Вход не выполнен. Проверьте данные и подтверждение почты.", 
			HttpStatusCode.Forbidden => "Недостаточно прав для этого действия.", 
		HttpStatusCode.NotFound => "Сервер вернул HTTP 404: маршрут API не найден. Проверьте адрес API в настройках; для AstatRadon используется https://astatradon.online/.",
			HttpStatusCode.TooManyRequests => "Слишком много запросов. Повторите позже.", 
			HttpStatusCode.ServiceUnavailable => "Сервис временно недоступен или не настроен.", 
			_ => "Не удалось выполнить запрос. Проверьте введённые данные.", 
		};
		if (response.StatusCode == HttpStatusCode.Locked)
		{
			try
			{
				ModerationResponse? moderationResponse = await response.Content.ReadFromJsonAsync<ModerationResponse>(ct);
				if (!string.IsNullOrWhiteSpace(moderationResponse?.Message))
				{
					message = moderationResponse.Message;
				}
			}
			catch (JsonException)
			{
			}
		}
		throw new AccountApiException(response.StatusCode, message);
	}
}
