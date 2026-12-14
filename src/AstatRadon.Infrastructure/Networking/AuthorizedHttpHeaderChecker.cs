using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AstatRadon.Infrastructure.Networking;

public sealed class AuthorizedHttpHeaderChecker(HttpClient client)
{
	private static readonly SemaphoreSlim RequestGate = new SemaphoreSlim(1, 1);

	private static DateTimeOffset lastRequest = DateTimeOffset.MinValue;

	private static readonly string[] SecurityHeaders = new string[9] { "Strict-Transport-Security", "Content-Security-Policy", "X-Content-Type-Options", "X-Frame-Options", "Referrer-Policy", "Permissions-Policy", "Cross-Origin-Opener-Policy", "Cross-Origin-Resource-Policy", "Cross-Origin-Embedder-Policy" };

	public async Task<string> InspectAsync(string input, CancellationToken cancellationToken = default(CancellationToken))
	{
		string[] array = input.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length != 2)
		{
			throw new ArgumentException("Укажите две строки: HTTPS URL и точное имя хоста в разрешённой области.");
		}
		if (!Uri.TryCreate(array[0], UriKind.Absolute, out Uri? uri) || uri is null || uri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Fragment))
		{
			throw new ArgumentException("Цель должна быть HTTPS URL без учётных данных и фрагмента.");
		}
		string b = array[1].Trim().TrimEnd('.');
		if (!string.Equals(uri.IdnHost.TrimEnd('.'), b, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Хост URL должен точно совпадать с хостом, указанным в разрешённой области.");
		}
		await RequestGate.WaitAsync(cancellationToken);
		try
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(2L) - (DateTimeOffset.UtcNow - lastRequest);
			if (timeSpan > TimeSpan.Zero)
			{
				await Task.Delay(timeSpan, cancellationToken);
			}
			lastRequest = DateTimeOffset.UtcNow;
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri);
			request.Headers.UserAgent.Add(new ProductInfoHeaderValue("AstatRadon-Audit", "0.1"));
			using HttpResponseMessage httpResponseMessage = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
			Dictionary<string, string> headers = httpResponseMessage.Headers.Concat(httpResponseMessage.Content.Headers).ToDictionary((KeyValuePair<string, IEnumerable<string>> h) => h.Key, (KeyValuePair<string, IEnumerable<string>> h) => string.Join(", ", h.Value), StringComparer.OrdinalIgnoreCase);
			var securityHeaders = SecurityHeaders.Select((string name) => new
			{
				header = name,
				present = (headers.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value)),
				value = headers.GetValueOrDefault(name)
			});
			return JsonSerializer.Serialize(new
			{
				target = uri.GetLeftPart(UriPartial.Authority),
				requestedPath = uri.AbsolutePath,
				statusCode = (int)httpResponseMessage.StatusCode,
				redirectsFollowed = false,
				securityHeaders = securityHeaders,
				notice = "Одна HTTPS GET-проверка; тело ответа не читается. Отсутствие заголовка само по себе не подтверждает уязвимость."
			}, new JsonSerializerOptions
			{
				WriteIndented = true
			});
		}
		finally
		{
			RequestGate.Release();
		}
	}

	public async Task<string> ResolveDnsAsync(string input, CancellationToken cancellationToken = default(CancellationToken))
	{
		string[] array = input.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length != 2)
		{
			throw new ArgumentException("Укажите две строки: hostname цели и тот же hostname в разрешённой области.");
		}
		string host = array[0].Trim().TrimEnd('.');
		string b = array[1].Trim().TrimEnd('.');
		if (Uri.CheckHostName(host) != UriHostNameType.Dns || !string.Equals(host, b, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Укажите DNS hostname; он должен точно совпадать с hostname в разрешённой области.");
		}
		await RequestGate.WaitAsync(cancellationToken);
		try
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(2L) - (DateTimeOffset.UtcNow - lastRequest);
			if (timeSpan > TimeSpan.Zero)
			{
				await Task.Delay(timeSpan, cancellationToken);
			}
			lastRequest = DateTimeOffset.UtcNow;
			return JsonSerializer.Serialize(new
			{
				target = host,
				addresses = (await Dns.GetHostAddressesAsync(host, cancellationToken)).Select((IPAddress a) => new
				{
					address = a.ToString(),
					family = a.AddressFamily.ToString()
				}),
				notice = "Один системный DNS lookup; проверяйте только домен в пределах разрешённой области."
			}, new JsonSerializerOptions
			{
				WriteIndented = true
			});
		}
		finally
		{
			RequestGate.Release();
		}
	}

	public async Task<string> InspectTlsAsync(string input, CancellationToken cancellationToken = default(CancellationToken))
	{
		string[] array = input.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length != 2)
		{
			throw new ArgumentException("Укажите две строки: hostname цели и тот же hostname в разрешённой области.");
		}
		string host = array[0].Trim().TrimEnd('.');
		string b = array[1].Trim().TrimEnd('.');
		if (Uri.CheckHostName(host) == UriHostNameType.Unknown || !string.Equals(host, b, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Hostname цели должен точно совпадать с hostname в разрешённой области.");
		}
		await RequestGate.WaitAsync(cancellationToken);
		try
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(2L) - (DateTimeOffset.UtcNow - lastRequest);
			if (timeSpan > TimeSpan.Zero)
			{
				await Task.Delay(timeSpan, cancellationToken);
			}
			lastRequest = DateTimeOffset.UtcNow;
			using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			timeout.CancelAfter(TimeSpan.FromSeconds(10L));
			using TcpClient tcp = await PinnedHostConnection.ConnectAsync(
				host,
				443,
				static (target, token) => Dns.GetHostAddressesAsync(target, token),
				timeout.Token);
			string? subject = null;
			string? issuer = null;
			string? fingerprint = null;
			string? notBefore = null;
			string? notAfter = null;
			string policyErrors = "None";
			using SslStream tls = new SslStream(tcp.GetStream(), leaveInnerStreamOpen: false, (object _, X509Certificate? certificate, X509Chain? _, SslPolicyErrors errors) =>
			{
				policyErrors = errors.ToString();
				if (certificate != null)
				{
					using X509Certificate2 x509Certificate = new X509Certificate2(certificate);
					subject = x509Certificate.Subject;
					issuer = x509Certificate.Issuer;
					fingerprint = x509Certificate.GetCertHashString(HashAlgorithmName.SHA256);
					notBefore = x509Certificate.NotBefore.ToUniversalTime().ToString("O");
					notAfter = x509Certificate.NotAfter.ToUniversalTime().ToString("O");
				}
				return TlsCertificatePolicy.IsTrusted(errors);
			});
			_ = 3;
			try
			{
				await tls.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
				{
					TargetHost = host,
					EnabledSslProtocols = SslProtocols.None
				}, timeout.Token);
			}
			catch (AuthenticationException)
			{
			}
			bool certificateTrusted = tls.IsAuthenticated && policyErrors == SslPolicyErrors.None.ToString();
			return JsonSerializer.Serialize(new
			{
				target = host,
				port = 443,
				tlsEstablished = tls.IsAuthenticated,
				certificateTrusted = certificateTrusted,
				policyErrors = policyErrors,
				subject = subject,
				issuer = issuer,
				sha256Fingerprint = fingerprint,
				validFromUtc = notBefore,
				validUntilUtc = notAfter,
				notice = "Одна TLS handshake. Системная проверка сертификата сохранена; недоверенный сертификат не принимается."
			}, new JsonSerializerOptions
			{
				WriteIndented = true
			});
		}
		finally
		{
			RequestGate.Release();
		}
	}
}
