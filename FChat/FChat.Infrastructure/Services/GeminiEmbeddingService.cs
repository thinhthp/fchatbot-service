using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FChat.Application.Abstractions.AI;
using FChat.Infrastructure.Configuration.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FChat.Infrastructure.Services;

public sealed class GeminiEmbeddingService : IEmbeddingService
{
    private const string RequestPath = "v1beta/models/{0}:embedContent";
    private readonly HttpClient _httpClient; // preconfigured with base address
    private readonly GeminiOptions _options;
    private readonly ILogger<GeminiEmbeddingService> _logger;

    public GeminiEmbeddingService(
        HttpClient httpClient,
        IOptions<GeminiOptions> options,
        ILogger<GeminiEmbeddingService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<float[]?> CreateEmbeddingAsync(
        string text,
        string taskType = "RETRIEVAL_DOCUMENT",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _logger.LogError("Gemini API key is not configured.");
            return null;
        }

        var request = new
        {
            content = new { parts = new[] { new { text } } },
            taskType,
            outputDimensionality = _options.EmbeddingDimensions
        };

        try
        {
            var path = string.Format(RequestPath, Uri.EscapeDataString(_options.Model));
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = JsonContent.Create(request)
            };
            httpRequest.Headers.Add("x-goog-api-key", _options.ApiKey);

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Gemini embedding request failed with status code {StatusCode}.",
                    response.StatusCode);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<GeminiEmbeddingResponse>(
                cancellationToken: cancellationToken);
            var values = result?.Embedding?.Values;

            if (values is null || values.Length != _options.EmbeddingDimensions)
            {
                _logger.LogWarning(
                    "Gemini embedding response had an invalid dimension. Expected {Expected}, got {Actual}.",
                    _options.EmbeddingDimensions,
                    values?.Length ?? 0);
                return null;
            }

            return values;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException exception)
        {
            _logger.LogWarning(exception, "Gemini embedding request timed out.");
            return null;
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "Gemini embedding request failed.");
            return null;
        }
        catch (JsonException exception)
        {
            _logger.LogError(exception, "Gemini returned an invalid embedding response.");
            return null;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected error while creating a Gemini embedding.");
            return null;
        }
    }

    private sealed class GeminiEmbeddingResponse
    {
        [JsonPropertyName("embedding")]
        public GeminiEmbeddingData? Embedding { get; init; }
    }

    private sealed class GeminiEmbeddingData
    {
        [JsonPropertyName("values")]
        public float[]? Values { get; init; }
    }
}
