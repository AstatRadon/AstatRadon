using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AstatRadon.Core.Tools;

namespace AstatRadon.Infrastructure.Networking;

/// <summary>One-shot local text inference. No redirects, proxies, tools or remote endpoints.</summary>
public sealed class LocalTacticalModelClient
{
    private static readonly HttpClient Client = new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseProxy = false
    }) { Timeout = TimeSpan.FromMinutes(3) };

    public static bool IsValidModel(string? model) => model is not null &&
        Regex.IsMatch(model, @"\A[a-zA-Z0-9][a-zA-Z0-9._:-]{0,99}\z", RegexOptions.CultureInvariant);

    public static async Task<string> AnalyzeAsync(string model, string prompt, CancellationToken cancellationToken = default)
    {
        if (!IsValidModel(model)) throw new ArgumentException("Invalid local model name.", nameof(model));
        if (string.IsNullOrWhiteSpace(prompt) || prompt.Length > TacticalReviewPromptBuilder.MaximumPromptCharacters)
            throw new ArgumentException("Invalid prompt length.", nameof(prompt));
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromMinutes(3));
        var token = deadline.Token;
        using var request = new HttpRequestMessage(HttpMethod.Post, "http://127.0.0.1:11434/api/generate")
        {
            Content = JsonContent.Create(new { model, prompt, stream = false, options = new { num_predict = 4096 } })
        };
        using var response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
        response.EnsureSuccessStatusCode();
        const int maxBytes = 512_000;
        if (response.Content.Headers.ContentLength > maxBytes) throw new InvalidDataException("Local response is too large.");
        using var stream = await response.Content.ReadAsStreamAsync(token);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int count;
        while ((count = await stream.ReadAsync(chunk, token)) > 0)
        {
            if (buffer.Length + count > maxBytes) throw new InvalidDataException("Local response is too large.");
            buffer.Write(chunk, 0, count);
        }
        using var json = JsonDocument.Parse(buffer.ToArray());
        return ParseResponse(json.RootElement, model);
    }

    public static string ParseResponse(JsonElement root, string model)
    {
        if (!IsValidModel(model) || root.ValueKind != JsonValueKind.Object ||
            !AstatRadon.Core.Diagnostics.UniqueJsonFields.AreUnique(root) ||
            !root.TryGetProperty("done", out var done) || done.ValueKind != JsonValueKind.True ||
            !root.TryGetProperty("model", out var returnedModel) || returnedModel.ValueKind != JsonValueKind.String ||
            !string.Equals(returnedModel.GetString(), model.Contains(':') ? model : model + ":latest", StringComparison.Ordinal) ||
            !root.TryGetProperty("response", out var response) || response.ValueKind != JsonValueKind.String)
            throw new InvalidDataException("Invalid or incomplete local model response.");
        var result = response.GetString();
        if (string.IsNullOrWhiteSpace(result) || result.Length > TacticalReviewResponseValidator.MaximumResponseCharacters)
            throw new InvalidDataException("Invalid local response length.");
        return result;
    }
}
