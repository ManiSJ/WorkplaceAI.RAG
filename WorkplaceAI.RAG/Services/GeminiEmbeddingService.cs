using System.Net.Http.Json;
using System.Text.Json;

namespace WorkplaceAI.RAG.Services;

public class GeminiEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiEmbeddingService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<float[]> EmbedAsync(
        string text,
        string taskType,
        CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini:ApiKey is not configured.");

        var model = _configuration["Gemini:EmbeddingModel"]
            ?? "gemini-embedding-001";

        var url =
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:embedContent";

        using var request = new HttpRequestMessage(
            HttpMethod.Post, url);

        request.Headers.Add("x-goog-api-key", apiKey);

        request.Content = JsonContent.Create(new
        {
            content = new
            {
                parts = new[]
                {
                    new { text }
                }
            },
            taskType,
            outputDimensionality = 768
        });

        using var response = await _httpClient.SendAsync(
            request, cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini embedding error: {(int)response.StatusCode}. " +
                responseBody);
        }

        using var json = JsonDocument.Parse(responseBody);

        var values = json.RootElement
            .GetProperty("embedding")
            .GetProperty("values");

        return values
            .EnumerateArray()
            .Select(value => value.GetSingle())
            .ToArray();
    }
}