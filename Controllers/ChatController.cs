using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenAIConnectMyDatabase.Models;

namespace OpenAIConnectMyDatabase.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly OpenAIService _openAI;
        private readonly OpenAiMcpService _service;

        public ChatController(OpenAIService openAI, OpenAiMcpService service)
        {
            _openAI = openAI;
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            var result = await _openAI.ChatAsync(request.Message);
            return Ok(result);
        }

        [HttpPost("MCPChat")]
        public async Task<IActionResult> MCPChat([FromBody] ChatRequest request)
        {
            var result = await _service.ProcessAsync(request.Message);
            return Ok(result);
        }
    }
}
