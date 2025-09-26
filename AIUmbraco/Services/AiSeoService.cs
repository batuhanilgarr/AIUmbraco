using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AIUmbraco.Services;

public class AiSeoService : IAiSeoService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AiSeoService> _logger;

    public AiSeoService(IHttpClientFactory httpClientFactory, ILogger<AiSeoService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<bool> TestConnectionAsync(string endpoint, string? apiKey = null)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(apiKey))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            }

            // Add a trailing slash if not present and append 'api/tags' if needed
            var fullUrl = endpoint.TrimEnd('/');
            if (!fullUrl.EndsWith("api/tags"))
            {
                fullUrl += "/api/tags";
            }

            var response = await client.GetAsync(fullUrl);
            
            if (response.IsSuccessStatusCode)
            {
                // Try to parse the response to ensure it's a valid models response
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<JsonElement>(content);
                
                // Check if the response contains a 'models' array
                if (result.TryGetProperty("models", out _))
                {
                    return true;
                }
                
                _logger.LogWarning("Unexpected API response format");
                return false;
            }
            
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing connection to AI endpoint");
            return false;
        }
    }

    public async Task<IEnumerable<string>> GetAvailableModelsAsync(string endpoint, string? apiKey = null)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(apiKey))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            }

            // Ensure the endpoint has the correct path
            var fullUrl = endpoint.TrimEnd('/');
            if (!fullUrl.EndsWith("api/tags"))
            {
                fullUrl += "/api/tags";
            }

            _logger.LogInformation($"Fetching models from: {fullUrl}");
            
            var response = await client.GetAsync(fullUrl);
            var content = await response.Content.ReadAsStringAsync();
            
            _logger.LogInformation($"Response status: {response.StatusCode}");
            _logger.LogInformation($"Response content: {content}");
            
            if (!response.IsSuccessStatusCode)
            {
                return new[] { $"Error: {response.StatusCode} - {content}" };
            }

            try
            {
                using var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;
                
                // Check for Ollama response format
                if (root.TryGetProperty("models", out var modelsElement) && modelsElement.ValueKind == JsonValueKind.Array)
                {
                    var models = new List<string>();
                    foreach (var model in modelsElement.EnumerateArray())
                    {
                        if (model.TryGetProperty("name", out var nameElement) && nameElement.ValueKind == JsonValueKind.String)
                        {
                            models.Add(nameElement.GetString()!);
                        }
                        else if (model.ValueKind == JsonValueKind.String)
                        {
                            models.Add(model.GetString()!);
                        }
                    }
                    return models;
                }
                
                // If we got here, the response format is unexpected
                _logger.LogWarning($"Unexpected response format: {content}");
                return new[] { "Unexpected response format from the server" };
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Error parsing JSON response");
                return new[] { $"Error parsing response: {jsonEx.Message}" };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available models");
            return new[] { $"Error: {ex.Message}" };
        }
    }

    private class OllamaModelsResponse
    {
        public OllamaModel[] Models { get; set; } = Array.Empty<OllamaModel>();
    }

    private class OllamaModel
    {
        public string Name { get; set; } = string.Empty;
    }

    private class OpenAIModelsResponse
    {
        public OpenAIModel[] Data { get; set; } = Array.Empty<OpenAIModel>();
    }

    private class OpenAIModel
    {
        public string Id { get; set; } = string.Empty;
    }
}
