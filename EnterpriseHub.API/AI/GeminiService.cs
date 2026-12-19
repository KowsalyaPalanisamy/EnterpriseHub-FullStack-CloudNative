
using System.Net.Http.Json;
using System.Text.Json;

namespace EnterpriseHub.API.AI;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini API key is not configured.");

        _model = configuration["Gemini:Model"]
            ?? throw new InvalidOperationException(
                "Gemini model is not configured.");
    }

    public async Task<string> AskAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        var url =
            "https://generativelanguage.googleapis.com/" +
            $"v1beta/models/{_model}:generateContent";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post, url);

        request.Headers.Add("x-goog-api-key", _apiKey);

        request.Content = JsonContent.Create(requestBody);

        using var response = await _httpClient.SendAsync(
            request, cancellationToken);

        // response.EnsureSuccessStatusCode();


        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content
                .ReadAsStringAsync(cancellationToken);

            throw new HttpRequestException(
                $"Gemini returned HTTP {(int)response.StatusCode}: " +
                errorBody);
        }


        using var json = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(
                cancellationToken),
            cancellationToken: cancellationToken);

        var text = json.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return text ?? string.Empty;
    }
}
