using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AstatRadon.Core.Models;

namespace AstatRadon.Infrastructure.Networking;

public sealed partial class GitHubClient(HttpClient client)
{
	private readonly Dictionary<string, (DateTimeOffset At, IReadOnlyList<RepositoryInfo> Items)> cache = new Dictionary<string, (DateTimeOffset, IReadOnlyList<RepositoryInfo>)>(StringComparer.OrdinalIgnoreCase);

	public async Task<IReadOnlyList<RepositoryInfo>> GetRepositoriesAsync(string owner, CancellationToken ct = default(CancellationToken))
	{
		if (!OwnerPattern().IsMatch(owner))
		{
			throw new ArgumentException("Укажите корректное имя пользователя или организации GitHub.");
		}
		lock (cache)
		{
			if (cache.TryGetValue(owner, out (DateTimeOffset, IReadOnlyList<RepositoryInfo>) value) && DateTimeOffset.UtcNow - value.Item1 < TimeSpan.FromMinutes(5L))
			{
				return value.Item2;
			}
		}
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/users/" + owner + "/repos?sort=updated&per_page=100");
		request.Headers.UserAgent.ParseAdd("AstatRadon/0.1");
		request.Headers.Accept.ParseAdd("application/vnd.github+json");
		using HttpResponseMessage response = await client.SendAsync(request, ct);
		if (response.StatusCode == HttpStatusCode.NotFound)
		{
			throw new InvalidOperationException("Пользователь GitHub не найден.");
		}
		HttpStatusCode statusCode = response.StatusCode;
		if ((statusCode == HttpStatusCode.Forbidden || statusCode == HttpStatusCode.TooManyRequests) ? true : false)
		{
			throw new InvalidOperationException("Лимит GitHub API исчерпан. Повторите позже.");
		}
		response.EnsureSuccessStatusCode();
		using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
		RepositoryInfo[] array = (from r in jsonDocument.RootElement.EnumerateArray()
			let name = r.GetProperty("name").GetString()
			let htmlUrl = r.GetProperty("html_url").GetString()
			where !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(htmlUrl) && IsSafeUrl(htmlUrl)
			select new RepositoryInfo(name!, r.GetProperty("description").GetString() ?? "", htmlUrl!, r.GetProperty("stargazers_count").GetInt32(), r.GetProperty("language").GetString() ?? "—")).ToArray();
		lock (cache)
		{
			cache[owner] = (DateTimeOffset.UtcNow, array);
		}
		return array;
	}

	public static bool IsSafeUrl(string url)
	{
		if (Uri.TryCreate(url, UriKind.Absolute, out Uri? result) && result is not null && result.Scheme == "https" && result.Host == "github.com" && result.IsDefaultPort)
		{
			return string.IsNullOrEmpty(result.UserInfo);
		}
		return false;
	}

	[GeneratedRegex("\\A[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,37}[a-zA-Z0-9])?\\z")]
	private static partial Regex OwnerPattern();
}




