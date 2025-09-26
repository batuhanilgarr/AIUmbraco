using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using AIUmbraco.Services;

namespace AIUmbraco.Controllers
{
    [Route("umbraco/backoffice/ai-seo")]
    [ApiController]
    public class AiSeoController : ControllerBase
    {
        private readonly IAiSeoService _aiSeoService;
        private readonly ILogger<AiSeoController> _logger;

        public AiSeoController(IAiSeoService aiSeoService, ILogger<AiSeoController> logger)
        {
            _aiSeoService = aiSeoService;
            _logger = logger;
        }

        [HttpPost("test-connection")]
        public async Task<IActionResult> TestConnection([FromBody] ConnectionTestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Endpoint))
            {
                return BadRequest("Endpoint is required");
            }

            var isConnected = await _aiSeoService.TestConnectionAsync(request.Endpoint, request.ApiKey);
            return Ok(new { success = isConnected });
        }

        [HttpPost("get-models")]
        public async Task<IActionResult> GetModels([FromBody] ModelsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Endpoint))
            {
                return BadRequest("Endpoint is required");
            }

            var models = await _aiSeoService.GetAvailableModelsAsync(request.Endpoint, request.ApiKey);
            return Ok(models);
        }
    }

    public class ConnectionTestRequest
    {
        public string Endpoint { get; set; } = string.Empty;
        public string? ApiKey { get; set; }
    }

    public class ModelsRequest
    {
        public string Endpoint { get; set; } = string.Empty;
        public string? ApiKey { get; set; }
    }
}
