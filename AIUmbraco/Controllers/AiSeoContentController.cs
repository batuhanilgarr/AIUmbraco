// Create a new file: Controllers/AiSeoContentController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using AIUmbraco.Services;
using Umbraco.Cms.Web.Common.Attributes;
using Umbraco.Cms.Web.Common.Controllers;

namespace AIUmbraco.Controllers
{
    [PluginController("AiSeo")]
    public class AiSeoContentController : UmbracoApiController
    {
        private readonly IAiSeoService _aiSeoService;
        private readonly ILogger<AiSeoContentController> _logger;

        public AiSeoContentController(
            IAiSeoService aiSeoService,
            ILogger<AiSeoContentController> logger)
        {
            _aiSeoService = aiSeoService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> GenerateSeoContent([FromBody] SeoContentRequest request)
        {
            if (string.IsNullOrEmpty(request.Endpoint) || string.IsNullOrEmpty(request.Model))
            {
                return BadRequest("Endpoint and Model are required");
            }

            try
            {
                var (title, description) = await _aiSeoService.GenerateSeoContentAsync(
                    request.Endpoint,
                    request.ApiKey,
                    request.Model,
                    request.Title ?? string.Empty,
                    request.Content ?? string.Empty);

                return Ok(new { title, description });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating SEO content");
                return StatusCode(500, "Error generating SEO content");
            }
        }
    }

    public class SeoContentRequest
    {
        public string Endpoint { get; set; } = string.Empty;
        public string? ApiKey { get; set; }
        public string Model { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Content { get; set; }
    }
}