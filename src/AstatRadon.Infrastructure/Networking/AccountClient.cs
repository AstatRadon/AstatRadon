using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Runtime.Versioning;
using System.Text;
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
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? result) || result is null || result.Scheme != Uri.UriSchemeHttps ||
			!string.IsNullOrEmpty(result.UserInfo) || !string.IsNullOrEmpty(result.Query) || !string.IsNullOrEmpty(result.Fragment) ||
			!(result.IdnHost.Equals("astatradon.online", StringComparison.OrdinalIgnoreCase) ||
			  result.IdnHost.Equals("api.astatradon.online", StringComparison.OrdinalIgnoreCase) || result.IsLoopback))
		{
			throw new ArgumentException("Разрешены только HTTPS astatradon.online, api.astatradon.online или localhost для разработки.");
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
			DeviceName = deviceName,
			OperatingSystem = Environment.OSVersion.VersionString,
			AppVersion = typeof(AccountClient).Assembly.GetName().Version?.ToString(3) ?? "dev"
		}, ct);
		Session = (await response.Content.ReadFromJsonAsync<SessionResponse>(ct)) ?? throw new InvalidOperationException("Некорректный ответ сервера.");
	}

	public async Task RefreshAsync(CancellationToken ct = default(CancellationToken))
	{
		if (Session is not { } session)
		{
			return;
		}
		using HttpResponseMessage response = await PostAsync("auth/refresh", new TokenRequest(session.RefreshToken), ct);
		Session = await response.Content.ReadFromJsonAsync<SessionResponse>(ct) ?? throw new InvalidOperationException("Некорректный ответ сервера.");
	}

	public async Task LogoutAsync(CancellationToken ct = default(CancellationToken))
	{
		if (Session is not { } session)
		{
			return;
		}
		try
		{
			using (await PostAsync("auth/logout", new TokenRequest(session.RefreshToken), ct))
			{
			}
		}
		finally
		{
			// A failed network request must not keep credentials usable in this process.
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

	public async Task<LoginHistoryResponse> LoginHistoryAsync(CancellationToken ct = default)
	{
		using var response = await AuthorizedAsync(HttpMethod.Get, "account/security/login-history", null, ct);
		return await response.Content.ReadFromJsonAsync<LoginHistoryResponse>(ct) ?? new LoginHistoryResponse(0, []);
	}

	public async Task MarkLoginHistoryReadAsync(long id, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Put, $"account/security/login-history/{id}/read", JsonContent.Create(new { }), ct)) { }
	}

	[SupportedOSPlatform("windows")]
	public async Task<Guid> EnrollTrustedDeviceAsync(DeviceTrustVault vault,string password,string? totpCode,bool strictIp,CancellationToken ct=default)
	{
		ArgumentNullException.ThrowIfNull(vault);
		var sid=await vault.CreateSidPseudonymAsync(ct);
		var installId=await vault.GetInstallIdAsync(ct);
		using var challengeResponse=await AuthorizedAsync(HttpMethod.Post,"account/device-trust/challenges/enroll",null,ct);
		var challenge=await challengeResponse.Content.ReadFromJsonAsync<DeviceTrustChallenge>(ct)??throw new InvalidDataException("Пустой ответ проверки устройства.");
		byte[] nonce=FromBase64Url(challenge.Challenge);
		using var key=vault.CreateKeyPair();
		try
		{
			var proof=Convert.ToBase64String(key.SignData(nonce,HashAlgorithmName.SHA256));
			var request=new{challengeId=challenge.ChallengeId,password,totpCode,publicKeySpki=Convert.ToBase64String(key.ExportSubjectPublicKeyInfo()),signature=proof,name=deviceName,operatingSystem=Environment.OSVersion.VersionString,appVersion="0.5.0",strictIp,sidPseudonym=sid,installationId=installId};
			using var response=await AuthorizedAsync(HttpMethod.Post,"account/device-trust/enroll",JsonContent.Create(request),ct);
			var result=await response.Content.ReadFromJsonAsync<DeviceTrustEnrollment>(ct)??throw new InvalidDataException("Пустой ответ регистрации устройства.");
			try{await vault.SaveAsync(result.DeviceId,result.TrustToken,key,sid,strictIp,ct);}
			catch{try{using var revoke=await AuthorizedAsync(HttpMethod.Post,"account/device-trust/revoke",JsonContent.Create(new{deviceId=result.DeviceId,password}),ct);}catch{}throw;}
			return result.DeviceId;
		}
		catch
		{
			vault.DeleteTemporaryKey(key);
			throw;
		}
	}

	[SupportedOSPlatform("windows")]
	public async Task<SessionResponse> LoginTrustedDeviceAsync(DeviceTrustVault vault,string? totpCode=null,CancellationToken ct=default)
	{
		var credential=await vault.LoadAsync(ct)??throw new InvalidOperationException("Доверенное устройство не настроено.");
		var installId=await vault.GetInstallIdAsync(ct);var currentSid=await vault.CreateSidPseudonymAsync(ct);
		var challenge=await PostPublicAsync<DeviceTrustChallenge>("auth/device/challenge",new{deviceId=credential.DeviceId,trustToken=credential.TrustToken,sidPseudonym=currentSid,installationId=installId},ct);
		byte[] nonce=FromBase64Url(challenge.Challenge);string canonical=challenge.ChallengeId.ToString("N")+":"+challenge.Challenge;
		using var key=vault.OpenKey(credential);
		try
		{
			var signature=Convert.ToBase64String(key.SignData(Encoding.UTF8.GetBytes(canonical),HashAlgorithmName.SHA256));
			var result=await PostPublicAsync<DeviceTrustLoginResponse>("auth/device/login",new{challengeId=challenge.ChallengeId,deviceId=credential.DeviceId,trustToken=credential.TrustToken,signature,totpCode,sidPseudonym=currentSid,installationId=installId},ct);
			var session=new SessionResponse(result.AccessToken,result.RefreshToken,result.ExpiresAt);
			try
			{
				await vault.SaveAsync(credential.DeviceId,result.TrustToken,key,currentSid,credential.StrictIp,ct);
			}
			catch
			{
				// The server has already rotated the trust token. If persistence fails,
				// the old local credential is unusable, so close the issued session too.
				Session=null;
				try{vault.Delete();}catch{}
				vault.DeleteTemporaryKey(key);
				try
				{
					using var revoke=await client.PostAsJsonAsync(CreateRequestUri("auth/logout"),new TokenRequest(session.RefreshToken),CancellationToken.None);
					await CheckAsync(revoke,CancellationToken.None);
				}
				catch{}
				throw;
			}
			Session=session;
			return session;
		}
		finally{CryptographicOperations.ZeroMemory(nonce);}
	}

	public async Task<IReadOnlyList<TrustedDeviceInfo>> TrustedDevicesAsync(CancellationToken ct=default)
	{
		using var response=await AuthorizedAsync(HttpMethod.Get,"account/device-trust",null,ct);
		return await response.Content.ReadFromJsonAsync<List<TrustedDeviceInfo>>(ct)??[];
	}

	public async Task RevokeTrustedDeviceAsync(Guid deviceId,string password,CancellationToken ct=default)
	{
		using(await AuthorizedAsync(HttpMethod.Post,"account/device-trust/revoke",JsonContent.Create(new{deviceId,password}),ct)){}
	}

	public async Task RevokeAllTrustedDevicesAsync(string password,CancellationToken ct=default)
	{
		using(await AuthorizedAsync(HttpMethod.Post,"account/device-trust/revoke-all",JsonContent.Create(new{password}),ct)){}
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

	public async Task DeleteAccountAsync(string password, string confirmation, string? totpCode = null, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/delete", JsonContent.Create(new DeleteAccountRequest(password, confirmation, totpCode)), ct))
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
		return await response.Content.ReadFromJsonAsync<ProfileResponse>(ct) ?? throw new InvalidOperationException("Сервер вернул пустой профиль.");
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

	public async Task<AdminSecurityPolicySnapshot> GetAdminSecurityPoliciesAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/security-policies", null, ct);
		return await response.Content.ReadFromJsonAsync<AdminSecurityPolicySnapshot>(ct)
			?? throw new InvalidDataException("Сервер не вернул политики безопасности.");
	}

	public async Task<IReadOnlyList<JsonElement>> GetPublicReleasesAsync(CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await client.GetAsync(CreateRequestUri("releases"), ct);
		await CheckAsync(response, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> LookupEpssAsync(string cveIds, CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await client.GetAsync(CreateRequestUri("intel/epss?cve=" + Uri.EscapeDataString(cveIds)), ct);
		await CheckAsync(response, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupCpeVulnerabilitiesAsync(string cpe, CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await client.GetAsync(CreateRequestUri("intel/cpe-vulnerabilities?cpe=" + Uri.EscapeDataString(cpe)), ct);
		await CheckAsync(response, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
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

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsAccessAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/black-ops/access", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> SetBlackOperationsAccessAsync(Guid accountId, bool enabled, string reason,
		string reauthPassword, string? reauthTotpCode, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, "account/admin/black-ops/access",
			JsonContent.Create(new { accountId, enabled, reason, reauthPassword, reauthTotpCode }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> SetBlackOperationsPermissionsAsync(Guid accountId, IReadOnlyCollection<string> permissions,
		string reason, string reauthPassword, string? reauthTotpCode, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, "account/admin/black-ops/permissions",
			JsonContent.Create(new { accountId, permissions, reason, reauthPassword, reauthTotpCode }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsAccessHistoryPageAsync(Guid accountId, long? beforeId, CancellationToken ct = default)
    {
        if (beforeId is <= 0) throw new ArgumentOutOfRangeException(nameof(beforeId));
        var cursor = beforeId.HasValue ? $"?beforeId={beforeId.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}" : "";
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"account/admin/black-ops/access-history/{accountId:D}{cursor}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsAccessHistoryAsync(Guid accountId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
			$"account/admin/black-ops/access-history/{accountId:D}", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<bool> GetBlackOperationsSelfAccessAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/black-ops/access", null, ct);
		var access = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
		return access.TryGetProperty("enabled", out var enabled) && enabled.ValueKind == JsonValueKind.True &&
			access.TryGetProperty("mfaEnabled", out var mfaEnabled) && mfaEnabled.ValueKind == JsonValueKind.True;
	}

	public async Task<IReadOnlyList<BlackOperationsOperation>> GetBlackOperationsAsync(CancellationToken ct = default)
	{
        var operations = new List<BlackOperationsOperation>();
        var seen = new HashSet<Guid>();
        string route = "black-ops/operations";
        for (int page = 0; page < 100; page++)
        {
            using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, route, null, ct);
            var batch = await response.Content.ReadFromJsonAsync<List<BlackOperationsOperation>>(ct) ?? [];
            if (batch.Count > 100 || batch.Any(item => item.Id == Guid.Empty || !seen.Add(item.Id)))
                throw new InvalidDataException("Operation list changed. Reload the list.");
            operations.AddRange(batch);
            if (batch.Count < 100) return operations;
            var last = batch[^1];
            route = "black-ops/operations?beforeTime=" + Uri.EscapeDataString(last.UpdatedAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture))
                + "&beforeId=" + last.Id.ToString("D");
        }
        throw new InvalidDataException("Operation list exceeds the loading limit.");
	}

	public async Task<JsonElement> AuthorizeBlackOperationsTerminalCommandAsync(Guid operationId, BlackOperationsTerminalAuthorizationRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/terminal-authorizations", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task ListenForBlackOperationsMessagesAsync(Guid operationId, string room, Action onMessage, CancellationToken ct = default, Action<bool>? onConnectionChanged = null, Action? onAccessDenied = null)
	{
		int failures = 0;
		while (!ct.IsCancellationRequested)
		{
			try
			{
				using var response = await SendAuthorizedStreamingAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/messages/{Uri.EscapeDataString(room)}/events", ct);
				using var stream = await response.Content.ReadAsStreamAsync(ct);
				using var reader = new StreamReader(stream);
				failures = 0;
				onConnectionChanged?.Invoke(true);
				onMessage(); // Refresh history after reconnect to recover missed events.
				while (await reader.ReadLineAsync(ct) is string line)
					if (line.StartsWith("data:", StringComparison.Ordinal)) onMessage();
				throw new EndOfStreamException("Operation message stream closed.");
			}
			catch (AccountApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
			{
				onAccessDenied?.Invoke(); break;
			}
			catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
			catch
			{
				onConnectionChanged?.Invoke(false);
				failures = Math.Min(5, failures + 1);
				try { await Task.Delay(TimeSpan.FromSeconds(Math.Min(30, 2 * (1 << (failures - 1)))), ct); }
				catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
			}
		}
	}
	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsMessagesAsync(Guid operationId, string room = "general", long? before = null, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/messages/{Uri.EscapeDataString(room)}" + (before.HasValue ? "?before=" + before.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : ""), null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> SendBlackOperationsMessageAsync(Guid operationId, string body, string room = "general", CancellationToken ct = default, Guid? materialId = null)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/messages/{Uri.EscapeDataString(room)}", JsonContent.Create(new { body, room, materialId }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> CreateBlackOperationsAsync(BlackOperationsCreateRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, "black-ops/operations", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsDraftRevisionsAsync(Guid operationId, CancellationToken ct = default)
    {
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/draft-revisions", null, ct);
        return await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct) ?? [];
    }

    public async Task EditBlackOperationsDraftAsync(Guid operationId, BlackOperationsCreateRequest request, string reason, DateTimeOffset expectedUpdatedAt, CancellationToken ct = default)
    {
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Put, $"black-ops/operations/{operationId:D}",
            JsonContent.Create(new { request.Title, request.Objective, request.AuthorizedScope, request.AuthorizationBasis, request.Priority, reason, expectedUpdatedAt }), ct);
    }

	public async Task<JsonElement> SetBlackOperationsStatusAsync(Guid operationId, string nextStatus, string reason, DateTimeOffset expectedUpdatedAt, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/status", JsonContent.Create(new { status = nextStatus, reason, expectedUpdatedAt }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsApprovalPageAsync(Guid operationId, int offset, CancellationToken ct = default)
    {
        if (offset < 0 || offset > 1000000) throw new ArgumentOutOfRangeException(nameof(offset));
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"black-ops/operations/{operationId:D}/approvals?offset={offset}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsApprovalsAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/approvals", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> RequestBlackOperationsApprovalAsync(Guid operationId, string reason, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/approvals", JsonContent.Create(new { reason }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> DecideBlackOperationsApprovalAsync(Guid operationId, Guid approvalId, string decision, string reason, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/approvals/{approvalId:D}/decision", JsonContent.Create(new { decision, reason }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsMaterialsAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/materials", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsMaterialPageAsync(Guid operationId, DateTime? beforeTime, Guid? beforeId, CancellationToken ct = default)
    {
        if (beforeTime.HasValue != beforeId.HasValue) throw new ArgumentException("Both cursor fields are required.");
        var cursor = beforeTime.HasValue
            ? $"?beforeTime={Uri.EscapeDataString(beforeTime.Value.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture))}&beforeId={beforeId:D}"
            : "";
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/materials{cursor}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsAssetMaterialsAsync(Guid operationId, Guid assetId, DateTime? beforeTime, Guid? beforeId, CancellationToken ct = default)
    {
        if (beforeTime.HasValue != beforeId.HasValue) throw new ArgumentException("Both cursor fields are required.");
        var cursor = beforeTime.HasValue
            ? $"&beforeTime={Uri.EscapeDataString(beforeTime.Value.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture))}&beforeId={beforeId:D}"
            : "";
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"black-ops/operations/{operationId:D}/materials?assetId={assetId:D}{cursor}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

	public async Task<JsonElement> GetBlackOperationsMaterialCustodyAsync(Guid operationId, Guid materialId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/custody", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsMaterialCommentsAsync(Guid operationId, Guid materialId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/comments", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> AddBlackOperationsMaterialCommentAsync(Guid operationId, Guid materialId, string body, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/comments", JsonContent.Create(new { body }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> GetBlackVaultDueReviewsAsync(Guid operationId, DateTimeOffset? afterTime = null, Guid? afterId = null, CancellationToken ct = default)
	{
		if (afterTime.HasValue != afterId.HasValue || afterId == Guid.Empty) throw new ArgumentException("Invalid retention cursor.");
		var cursor = afterTime.HasValue ? $"?afterTime={Uri.EscapeDataString(afterTime.Value.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture))}&afterId={afterId:D}" : "";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/retention-reviews{cursor}", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}
	public async Task<JsonElement> GetBlackVaultUnconfiguredAsync(Guid operationId, Guid? afterId = null, CancellationToken ct = default)
	{
		if (afterId == Guid.Empty) throw new ArgumentException("Invalid retention cursor.");
		var cursor = afterId.HasValue ? $"?afterId={afterId:D}" : "";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/retention-unconfigured{cursor}", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> GetBlackVaultRetentionAsync(Guid operationId, Guid materialId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/retention", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> SetBlackVaultRetentionAsync(Guid operationId, Guid materialId, DateTimeOffset reviewDueAt, bool legalHold, string reason, bool confirmHoldRelease = false, DateTimeOffset? expectedUpdatedAt = null, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Put, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/retention", JsonContent.Create(new { reviewDueAt, legalHold, reason, confirmHoldRelease, expectedUpdatedAt }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}
	public async Task<JsonElement> GetBlackVaultKeyUsageAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "black-ops/vault/key-usage", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> UploadBlackOperationsMaterialFileAsync(Guid operationId, Guid materialId, string fileName, string contentBase64, string sha256, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/file", JsonContent.Create(new { fileName, contentBase64, sha256 }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> DownloadBlackOperationsMaterialFileAsync(Guid operationId, Guid materialId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/file", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> RekeyBlackOperationsMaterialFileAsync(Guid operationId, Guid materialId, string reason, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/file/rekey", JsonContent.Create(new { reason }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> SubmitBlackOperationsMaterialAsync(Guid operationId, BlackOperationsMaterialCreateRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/materials", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task TransferBlackOperationsMaterialAsync(Guid operationId, Guid materialId, Guid destinationOperation, string reason, bool includeAttachment = false, CancellationToken ct = default)
    {
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
            $"black-ops/operations/{operationId:D}/materials/{materialId:D}/transfer",
            JsonContent.Create(new { destinationOperation, reason, includeAttachment }), ct);
    }

	public async Task<JsonElement> ReviewBlackOperationsMaterialAsync(Guid operationId, Guid materialId, string decision, string reason, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/review", JsonContent.Create(new { decision, reason }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task<JsonElement> GetBlackOperationsMatrixPageAsync(Guid operationId, int offset, CancellationToken ct = default)
    {
        if (offset < 0 || offset > 1000000) throw new ArgumentOutOfRangeException(nameof(offset));
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"black-ops/operations/{operationId:D}/matrix?offset={offset}", null, ct);
        return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
    }

	public async Task<JsonElement> GetBlackOperationsMatrixAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/matrix", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> AddBlackOperationsEntityAsync(Guid operationId, BlackOperationsEntityCreateRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/matrix/entities", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> ReviewBlackOperationsEntityAsync(Guid operationId, Guid entityId, string decision, string reason, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/matrix/entities/{entityId:D}/review", JsonContent.Create(new { decision, reason }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> ReviewBlackOperationsEntityLinkAsync(Guid operationId, Guid linkId, string decision, string reason, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/matrix/links/{linkId:D}/review", JsonContent.Create(new { decision, reason }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> AddBlackOperationsEntityLinkAsync(Guid operationId, BlackOperationsEntityLinkCreateRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/matrix/links", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsSurfacePageAsync(Guid operationId, int offset, CancellationToken ct = default)
    {
        if (offset < 0 || offset > 1000000) throw new ArgumentOutOfRangeException(nameof(offset));
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"black-ops/operations/{operationId:D}/surface?offset={offset}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsSurfaceAssetsAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/surface", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> AddBlackOperationsSurfaceAssetAsync(Guid operationId, BlackOperationsSurfaceAssetCreateRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/surface", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> ReviseBlackOperationsSurfaceAssetAsync(Guid operationId, Guid assetId, BlackOperationsSurfaceAssetRevisionRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Patch, $"black-ops/operations/{operationId:D}/surface/{assetId:D}", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsSurfaceAssetRevisionsAsync(Guid operationId, Guid assetId, long? afterId = null, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/surface/{assetId:D}/revisions{(afterId.HasValue ? $"?afterId={afterId.Value}" : "")}", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsMaterialTransferCursorAsync(Guid operationId, Guid materialId, Guid? afterId = null, CancellationToken ct = default)
    {
        if (afterId == Guid.Empty) throw new ArgumentException("Invalid transfer cursor.", nameof(afterId));
        var cursor = afterId.HasValue ? $"&afterId={afterId:D}" : "";
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"black-ops/operations/{operationId:D}/materials/{materialId:D}/transfers?cursor=true{cursor}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsMaterialTransfersAsync(Guid operationId, Guid materialId, int offset = 0, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/materials/{materialId:D}/transfers?offset={offset}", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> LookupBlackOperationsSurfaceCpeAsync(Guid operationId, Guid assetId, string expectedCpe, CancellationToken ct = default, int? startIndex = null)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/surface/{assetId:D}/cpe-vulnerabilities", JsonContent.Create(new { confirmedExternalLookup = true, expectedCpe, startIndex }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupBlackOperationsScopedDnsAsync(Guid operationId, string domain, string type, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/recon/dns";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { domain, type }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> EnableShadowScheduleAsync(Guid operationId, BlackOperationsShadowScheduleRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/shadow/schedules", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetShadowSchedulesAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/shadow/schedules", null, ct);
		return await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct) ?? new List<JsonElement>();
	}

	public async Task StopShadowScheduleAsync(Guid operationId, Guid scheduleId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Delete, $"black-ops/operations/{operationId:D}/shadow/schedules/{scheduleId:D}", null, ct);
	}

	public async Task<JsonElement> RecordBlackOperationsShadowDnsAsync(Guid operationId, BlackOperationsShadowDnsRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/shadow/dns-snapshots", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> RecordBlackOperationsShadowCertificateAsync(Guid operationId, BlackOperationsShadowCertificateRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, $"black-ops/operations/{operationId:D}/shadow/certificate-snapshots", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsShadowHistoryAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/shadow/history", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<IReadOnlyList<JsonElement>> GetFilteredBlackOperationsShadowHistoryAsync(Guid operationId, string? domain, string? type, int offset = 0, CancellationToken ct = default)
	{
		var query = $"?domain={Uri.EscapeDataString(domain ?? string.Empty)}&type={Uri.EscapeDataString(type ?? string.Empty)}&offset={offset}";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/shadow/history{query}", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<IReadOnlyList<JsonElement>> GetShadowHistoryBeforeAsync(Guid operationId, string? domain, string? type,
		DateTimeOffset beforeTime, long beforeId, string beforeType, CancellationToken ct = default)
	{
		if (beforeId <= 0 || beforeType is not ("A" or "AAAA" or "CNAME" or "MX" or "NS" or "TXT" or "CT"))
			throw new ArgumentException("Некорректный курсор SHADOW.");
		var query = $"?domain={Uri.EscapeDataString(domain ?? "")}&type={Uri.EscapeDataString(type ?? "")}" +
			$"&beforeTime={Uri.EscapeDataString(beforeTime.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture))}" +
			$"&beforeId={beforeId.ToString(System.Globalization.CultureInfo.InvariantCulture)}&beforeType={Uri.EscapeDataString(beforeType)}";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"black-ops/operations/{operationId:D}/shadow/history{query}", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> LookupBlackOperationsThreatFoxAsync(Guid operationId, string ioc, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/ioc/threatfox";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { ioc, confirmedExternalLookup = true }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupBlackOperationsUrlhausAsync(Guid operationId, string ioc, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/ioc/urlhaus";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { ioc, confirmedExternalLookup = true }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupBlackOperationsVirusTotalAsync(Guid operationId, string sha256, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/ioc/virustotal";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { ioc = sha256, confirmedExternalLookup = true }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupBlackOperationsScopedDomainRdapAsync(Guid operationId, string domain, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/recon/rdap/domain";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { domain }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupBlackOperationsScopedRipeIpAsync(Guid operationId, string address, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/recon/ripe/ip";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { address }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupBlackOperationsScopedPtrAsync(Guid operationId, string address, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/recon/ptr";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { address }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> LookupBlackOperationsScopedCertificatesAsync(Guid operationId, string domain, CancellationToken ct = default)
	{
		var path = $"black-ops/operations/{operationId:D}/recon/certificates";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(new { domain }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsHistoryAsync(Guid operationId, long? before = null, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
			$"black-ops/operations/{operationId:D}/history" + (before.HasValue ? "?before=" + before.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : ""), null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsReportVersionsAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
			$"black-ops/operations/{operationId:D}/report-versions", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> CompareBlackOperationsReportVersionsAsync(Guid operationId, int before, int after, CancellationToken ct = default)
	{
		if (operationId == Guid.Empty || before < 1 || after <= before) throw new ArgumentException("Invalid report versions.");
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
			$"black-ops/operations/{operationId:D}/report-versions/compare?before={before.ToString(System.Globalization.CultureInfo.InvariantCulture)}&after={after.ToString(System.Globalization.CultureInfo.InvariantCulture)}", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetOlderBlackOperationsReportVersionsAsync(Guid operationId, int before, CancellationToken ct = default)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(before);
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
			$"black-ops/operations/{operationId:D}/report-versions?before={before.ToString(System.Globalization.CultureInfo.InvariantCulture)}", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> CreateBlackOperationsReportVersionAsync(Guid operationId, string content, string reason, int expectedVersion,
		CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/report-versions",
			JsonContent.Create(new { content, reason, expectedVersion }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsMembersAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
			$"black-ops/operations/{operationId:D}/members", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> AssignBlackOperationsMemberAsync(Guid operationId, string accountIdentifier, string role,
		string reason, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/members",
			JsonContent.Create(new { accountIdentifier, role, reason }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsTaskCursorPageAsync(Guid operationId, Guid? afterId, CancellationToken ct = default)
    {
        if (afterId == Guid.Empty) throw new ArgumentException("Invalid task cursor.", nameof(afterId));
        var cursor = afterId is Guid id ? $"&afterId={id:D}" : "";
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"black-ops/operations/{operationId:D}/tasks?cursor=true{cursor}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

    public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsTaskPageAsync(Guid operationId, int offset, CancellationToken ct = default)
    {
        if (offset < 0 || offset > 1000000) throw new ArgumentOutOfRangeException(nameof(offset));
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
            $"black-ops/operations/{operationId:D}/tasks?offset={offset}", null, ct);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
    }

	public async Task<IReadOnlyList<JsonElement>> GetBlackOperationsTasksAsync(Guid operationId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get,
			$"black-ops/operations/{operationId:D}/tasks", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> CreateBlackOperationsTaskAsync(Guid operationId, BlackOperationsTaskCreateRequest request,
		CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/tasks", JsonContent.Create(request), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> CreateCustomWorkflowAsync(Guid operationId, AstatRadon.Core.Tools.CustomWorkflowStep[] steps, CancellationToken ct = default)
	{
		return await CreateWorkflowWithReceiptAsync(operationId, new { templateId = "custom_v1", steps }, ct);
	}

	public async Task<JsonElement> CreateBlackOperationsTaskTemplateAsync(Guid operationId, string templateId,
		CancellationToken ct = default)
	{
		return await CreateWorkflowWithReceiptAsync(operationId, new { templateId }, ct);
	}

	public Task<JsonElement> SubmitWorkflowTemplateAsync(Guid operationId, string templateId, Guid requestId, CancellationToken ct = default)
        => CreateWorkflowWithReceiptAsync(operationId, new { templateId }, ct, requestId);

    public Task<JsonElement> SubmitCustomWorkflowAsync(Guid operationId, AstatRadon.Core.Tools.CustomWorkflowStep[] steps, Guid requestId, CancellationToken ct = default)
        => CreateWorkflowWithReceiptAsync(operationId, new { templateId = "custom_v1", steps }, ct, requestId);

    private async Task<JsonElement> CreateWorkflowWithReceiptAsync<T>(Guid operationId, T payload, CancellationToken ct, Guid? existingRequestId = null)
	{
		var requestId = existingRequestId ?? Guid.NewGuid();
		var body = JsonSerializer.SerializeToElement(payload);
		var request = new Dictionary<string, object?> { ["requestId"] = requestId };
		foreach (var property in body.EnumerateObject()) request[property.Name] = property.Value;
		for (int attempt = 0; ; attempt++)
		{
			try
			{
				using var response = await AuthorizedAsync(HttpMethod.Post,
					$"black-ops/operations/{operationId:D}/task-templates", JsonContent.Create(request), ct);
                var receipt = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
                if (!AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesRequest(receipt, operationId, requestId))
                    throw new InvalidDataException("Квитанция процесса не соответствует операции или запросу. Проверьте список задач.");
                return receipt;
			}
			catch (AccountApiException ex) when (attempt == 0 && !ct.IsCancellationRequested &&
                ex.StatusCode is HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout)
            {
                // A gateway can fail after the server committed the request.
            }
            catch (OperationCanceledException) when (attempt == 0 && !ct.IsCancellationRequested)
			{
				// HttpClient timeout may occur after the server committed the workflow.
			}
			catch (HttpRequestException ex) when (attempt == 0 && ex.StatusCode is null && !ct.IsCancellationRequested)
			{
				// Retry a lost response using the same server-side receipt identifier.
			}
		}
	}

	public async Task<JsonElement> SetBlackOperationsTaskStatusAsync(Guid operationId, Guid taskId, string nextStatus, string reason,
		CancellationToken ct = default, string? reviewDecision = null, DateTimeOffset? expectedUpdatedAt = null)
	{
		if (expectedUpdatedAt is null || expectedUpdatedAt.Value == default) throw new ArgumentException("Укажите версию задачи.", nameof(expectedUpdatedAt));
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/tasks/{taskId:D}/status",
			JsonContent.Create(new { status = nextStatus, reason, reviewDecision, expectedUpdatedAt }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> SetBlackOperationsTaskAssigneeAsync(Guid operationId, Guid taskId, Guid? assignee, string reason, DateTimeOffset expectedUpdatedAt,
		CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/tasks/{taskId:D}/assignee",
			JsonContent.Create(new { assignedTo = assignee, reason, expectedUpdatedAt }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> SetBlackOperationsTaskPriorityAsync(Guid operationId, Guid taskId, int priority, string reason, DateTimeOffset expectedUpdatedAt,
		CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/tasks/{taskId:D}/priority",
			JsonContent.Create(new { priority, reason, expectedUpdatedAt }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}
	public async Task<JsonElement> SetBlackOperationsTaskDueDateAsync(Guid operationId, Guid taskId, DateTimeOffset? dueAt, string reason, DateTimeOffset expectedUpdatedAt,
		CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/tasks/{taskId:D}/due-date",
			JsonContent.Create(new { dueAt, reason, expectedUpdatedAt }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<JsonElement> AddBlackOperationsTaskDependencyAsync(Guid operationId, Guid taskId, Guid dependsOn, string reason, DateTimeOffset expectedUpdatedAt,
		CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
			$"black-ops/operations/{operationId:D}/tasks/{taskId:D}/dependencies",
			JsonContent.Create(new { dependsOn, reason, expectedUpdatedAt }), ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

    public async Task RemoveBlackOperationsTaskDependencyAsync(Guid operationId, Guid taskId, Guid dependsOn, string reason, DateTimeOffset expectedUpdatedAt, CancellationToken ct = default)
    {
        using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post,
            $"black-ops/operations/{operationId:D}/tasks/{taskId:D}/dependencies/{dependsOn:D}/remove",
            JsonContent.Create(new { dependsOn, reason, expectedUpdatedAt }), ct);
    }

	public async Task<AdminUserSearchPage> SearchAdminUsersAsync(string query, int page = 1, int pageSize = 25,
		string state = "all", string sort = "created", string direction = "desc", string role = "", CancellationToken ct = default)
	{
		var path = $"account/admin/users?query={Uri.EscapeDataString(query.Trim())}&page={Math.Clamp(page, 1, 10000)}&pageSize={Math.Clamp(pageSize, 10, 50)}&state={Uri.EscapeDataString(state)}&sort={Uri.EscapeDataString(sort)}&direction={Uri.EscapeDataString(direction)}&role={Uri.EscapeDataString(role)}";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, path, null, ct);
		var users = (await response.Content.ReadFromJsonAsync<List<AdminUserInfo>>(ct)) ?? new List<AdminUserInfo>();
		int Header(string name, int fallback) => response.Headers.TryGetValues(name, out var values) && int.TryParse(values.FirstOrDefault(), out var parsed) ? parsed : fallback;
		return new AdminUserSearchPage(users, Header("X-Total-Count", users.Count), Header("X-Current-Page", page), Header("X-Page-Size", Math.Clamp(pageSize, 10, 50)));
	}

	public async Task<IReadOnlyList<JsonElement>> GetAdminRoleHierarchyAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/role-hierarchy", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<JsonElement> GetAdminUserDetailsAsync(Guid accountId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"account/admin/users/{accountId:D}/detail", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<IReadOnlyList<JsonElement>> GetAdminUserNotesAsync(Guid accountId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"account/admin/users/{accountId:D}/notes", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task AddAdminUserNoteAsync(Guid accountId, string note, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Post, $"account/admin/users/{accountId:D}/notes", JsonContent.Create(new { note }), ct)) { }
	}

	public async Task<JsonElement> AdminOverviewAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/overview", null, ct);
		return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
	}

	public async Task<AdminAuditPage> AdminAuditAsync(string query = "", string action = "", int page = 1, CancellationToken ct = default)
	{
		var path = $"account/admin/audit?page={Math.Clamp(page, 1, 100000)}&query={Uri.EscapeDataString(query.Trim())}&action={Uri.EscapeDataString(action.Trim())}";
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, path, null, ct);
		var items = (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
		int Header(string name, int fallback) => response.Headers.TryGetValues(name, out var values) && int.TryParse(values.FirstOrDefault(), out var parsed) ? parsed : fallback;
		return new AdminAuditPage(items, Header("X-Total-Count", items.Count), Header("X-Current-Page", page), Header("X-Page-Size", 50));
	}

	public async Task<IReadOnlyList<JsonElement>> GetRoleCatalogAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/role-catalog", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<IReadOnlyList<JsonElement>> GetProfessionalStatusesAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/professional-statuses", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<IReadOnlyList<JsonElement>> GetProfessionalStatusCatalogHistoryAsync(string key, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/professional-statuses/" + Uri.EscapeDataString(key) + "/history", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task CreateProfessionalStatusAsync(ProfessionalStatusDefinitionWriteRequest request, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/admin/professional-statuses", JsonContent.Create(request), ct)) { }
	}

	public async Task UpdateProfessionalStatusAsync(string key, ProfessionalStatusDefinitionWriteRequest request, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Put, "account/admin/professional-statuses/" + Uri.EscapeDataString(key), JsonContent.Create(request), ct)) { }
	}

	public async Task DeleteProfessionalStatusAsync(string key, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Delete, "account/admin/professional-statuses/" + Uri.EscapeDataString(key), null, ct)) { }
	}

	public async Task<IReadOnlyList<JsonElement>> SearchProfessionalStatusUsersAsync(string query, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/professional-statuses/users?query=" + Uri.EscapeDataString(query), null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task AssignProfessionalStatusAsync(Guid accountId, string status, string reason, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Put, $"account/admin/users/{accountId:D}/professional-status", JsonContent.Create(new { status, reason }), ct)) { }
	}

	public async Task<IReadOnlyList<JsonElement>> GetProfessionalStatusHistoryAsync(Guid accountId, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, $"account/admin/users/{accountId:D}/professional-status-history", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task<IReadOnlyList<JsonElement>> GetRoleHistoryAsync(string roleKey, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Get, "account/admin/role-definitions/" + Uri.EscapeDataString(roleKey) + "/history", null, ct);
		return (await response.Content.ReadFromJsonAsync<List<JsonElement>>(ct)) ?? new List<JsonElement>();
	}

	public async Task CreateRoleAsync(RoleDefinitionWriteRequest request, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/admin/role-definitions", JsonContent.Create(request), ct)) { }
	}

	public async Task UpdateRoleAsync(string roleKey, RoleDefinitionWriteRequest request, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Put, "account/admin/role-definitions/" + Uri.EscapeDataString(roleKey), JsonContent.Create(request), ct)) { }
	}

	public async Task DeleteRoleAsync(string roleKey, string reauthPassword, string? reauthTotpCode, CancellationToken ct = default)
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/admin/role-definitions/" + Uri.EscapeDataString(roleKey) + "/delete", JsonContent.Create(new AdminReauthenticationRequest(reauthPassword, reauthTotpCode)), ct)) { }
	}

	public async Task AssignRoleAsync(string userName, string role, string? reauthPassword = null, string? reauthTotpCode = null, CancellationToken ct = default(CancellationToken))
	{
		using (await AuthorizedAsync(HttpMethod.Post, "account/admin/roles", JsonContent.Create(new AssignRoleRequest(userName, role, null, reauthPassword, reauthTotpCode)), ct))
		{
		}
	}

	public async Task<AdminUserInfo> RenameManagedUserAsync(string userName, string newUserName, CancellationToken ct = default(CancellationToken))
	{
		using HttpResponseMessage response = await AuthorizedAsync(HttpMethod.Post, "account/admin/profile/rename", JsonContent.Create(new AdminRenameRequest(userName, newUserName)), ct);
		return await response.Content.ReadFromJsonAsync<AdminUserInfo>(ct) ?? throw new InvalidOperationException("Сервер вернул пустой профиль пользователя.");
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
		if (Session is not { } session)
		{
			throw new InvalidOperationException("Сначала войдите в аккаунт.");
		}
		if (session.ExpiresAt <= DateTimeOffset.UtcNow.AddSeconds(30.0))
		{
			await RefreshAsync(ct);
		}
		session = Session ?? throw new InvalidOperationException("Сессия истекла. Войдите в аккаунт снова.");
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

	private static byte[] FromBase64Url(string value)
	{
		string base64=value.Replace('-','+').Replace('_','/');
		base64=base64.PadRight(base64.Length+(4-base64.Length%4)%4,'=');
		return Convert.FromBase64String(base64);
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
			HttpStatusCode.BadRequest => "Проверьте введённые данные.",
			HttpStatusCode.Unauthorized => "Вход не выполнен. Проверьте данные и подтверждение почты.", 
			HttpStatusCode.Forbidden => "Недостаточно прав для этого действия.", 
			HttpStatusCode.NotFound => "Сервер вернул HTTP 404: маршрут API не найден. Проверьте адрес API в настройках; для AstatRadon используется https://astatradon.online/.",
			HttpStatusCode.Conflict => "Изменение конфликтует с текущими данными. Назначенную роль нельзя удалить, пока она используется аккаунтами.",
			HttpStatusCode.TooManyRequests => "Слишком много запросов. Повторите позже.", 
			HttpStatusCode.BadGateway => "Шлюз не получил корректный ответ от API (HTTP 502). Сервис временно недоступен; попробуйте позже.",
			HttpStatusCode.ServiceUnavailable => "API временно недоступен (HTTP 503). Попробуйте позже.",
			HttpStatusCode.GatewayTimeout => "API не ответил вовремя (HTTP 504). Попробуйте позже.",
			HttpStatusCode.InternalServerError => "На сервере произошла ошибка (HTTP 500). Попробуйте позже.",
			HttpStatusCode.RequestTimeout => "Сервер не получил ответ вовремя (HTTP 408). Повторите запрос позже.",
			_ => $"Сервер вернул HTTP {(int)response.StatusCode}. Повторите запрос позже.",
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
		else if (response.StatusCode == HttpStatusCode.Conflict)
		{
			message = "Данные изменились или действие конфликтует с текущим состоянием. Обновите сведения.";
			try
			{
				using JsonDocument body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
				if (body.RootElement.TryGetProperty("error", out JsonElement error) && error.ValueKind == JsonValueKind.String)
					message = error.GetString() switch
					{
						"source_custody_invalid" => "Передача отклонена. Проверьте принадлежность материала и цепочку хранения.",
						"black_ops_report_changed_reload_required" => "Серверная версия отчёта изменилась. Сформируйте отчёт заново и проверьте актуальные данные перед сохранением.",
						"black_ops_final_report_structure_required" => "Перед закрытием заполните разделы итогового отчёта и добавьте ссылки к каждому выводу.",
                        "black_ops_final_material_review_required" => "Для закрытия операции проверьте независимое принятие всех материалов, на которые ссылается итоговый отчёт.",
						"black_ops_report_integrity_check_failed" => "Проверка SHA-256 серверного отчёта не пройдена. Просмотр и экспорт остановлены.",
						"transfer_already_exists" => "Материал уже передан в эту операцию.",
						_ => message
					};
			}
			catch (JsonException) { }
		}
		else if (response.StatusCode == HttpStatusCode.Unauthorized)
		{
			try
			{
				using JsonDocument body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
				if (body.RootElement.TryGetProperty("code", out JsonElement code) && code.GetString() == "totp_required" &&
				    body.RootElement.TryGetProperty("message", out JsonElement detail) && detail.ValueKind == JsonValueKind.String)
					message = detail.GetString()!;
			}
			catch (JsonException) { }
		}
		throw new AccountApiException(response.StatusCode, message);
	}
}

public sealed record DeviceTrustChallenge(Guid ChallengeId,string Challenge,int ExpiresInSeconds);
public sealed record DeviceTrustEnrollment(Guid DeviceId,string TrustToken,int ExpiresInDays,bool StrictIp);
public sealed record DeviceTrustLoginResponse(string AccessToken,string RefreshToken,DateTimeOffset ExpiresAt,string TrustToken,Guid DeviceId);
public sealed record TrustedDeviceInfo(Guid DeviceId,string Name,string OperatingSystem,string AppVersion,DateTime CreatedAt,DateTime? LastUsedAt,string? LastIp,string? BoundIp,bool StrictIp,DateTime ExpiresAt,bool Revoked);
public sealed record LoginHistoryResponse(int UnreadCount,IReadOnlyList<LoginHistoryItem> Items);
public sealed record LoginHistoryItem(long Id,Guid SessionFamily,string LoginType,string DeviceName,string OperatingSystem,string AppVersion,string? IpAddress,DateTime CreatedAt,DateTime? ReadAt);
public sealed record RoleDefinitionWriteRequest(string? Key,string? Title,string? Description,string? Color,string? Icon,int Priority,string[] Permissions,bool Assignable,string? ReauthPassword=null,string? ReauthTotpCode=null);
public sealed record ProfessionalStatusDefinitionWriteRequest(string? Key,string? Title,string? Description,string? Color,string? Icon,int DisplayPriority);
public sealed record AdminAuditPage(IReadOnlyList<JsonElement> Items,int Total,int Page,int PageSize);
public sealed record AdminUserSearchPage(IReadOnlyList<AdminUserInfo> Items,int Total,int Page,int PageSize);
