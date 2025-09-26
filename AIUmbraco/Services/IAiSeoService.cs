// IAiSeoService.cs
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AIUmbraco.Services;

public interface IAiSeoService
{
    Task<bool> TestConnectionAsync(string endpoint, string? apiKey = null);
    Task<IEnumerable<string>> GetAvailableModelsAsync(string endpoint, string? apiKey = null);
    Task<(string Title, string Description)> GenerateSeoContentAsync(string endpoint, string? apiKey, string model, string title, string content);
}