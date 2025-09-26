using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AIUmbraco.Services;

public static class StringExtensions
{
    public static string Truncate(this string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return value;
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}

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
    
    public async Task<(string Title, string Description)> GenerateSeoContentAsync(string endpoint, string? apiKey, string model, string title, string content)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(apiKey))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            }

            // Prepare the prompt for the AI
            var prompt = $"""
            You are an SEO expert. Please generate an optimized SEO title and meta description based on the following content.
            
            Original title: {title}
            Content: {content}
            
            Please provide:
            1. An SEO-optimized title (max 60 characters)
            2. An SEO-optimized meta description (max 160 characters)
            
            Format your response as a JSON object with 'title' and 'description' properties.
            """;

            var requestData = new
            {
                model = model,
                prompt = prompt,
                format = "json",
                stream = false
            };

            var fullUrl = endpoint.Replace("/api/tags", "/api/generate").Replace("/v1/models", "/v1/chat/completions");
            
            var response = await client.PostAsJsonAsync(fullUrl, requestData);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);

            // Extract the generated content
            var generatedText = jsonResponse.GetProperty("response").GetString() ?? string.Empty;
            
            // Try to parse the JSON response
            try
            {
                var result = JsonSerializer.Deserialize<SeoResult>(generatedText);
                return (result?.Title.Trim() ?? title, 
                        result?.Description.Trim() ?? content.Truncate(160));
            }
            catch
            {
                // If JSON parsing fails, try to extract title and description from plain text
                var lines = generatedText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Select(line => line.Trim())
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .Take(2)
                    .ToList();

                var seoTitle = lines.Count > 0 ? lines[0].Truncate(60) : title.Truncate(60);
                var seoDescription = lines.Count > 1 ? lines[1].Truncate(160) : content.Truncate(160);
                
                return (seoTitle, seoDescription);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating SEO content");
            return (title.Truncate(60), content.Truncate(160));
        }
    }

    private class SeoResult
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
