using ERPulseAI.WebApi.DTOs;
using ERPulseAI.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERPulseAI.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IAiDecisionService _aiService;

    public AiController(IAiDecisionService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AiAskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest(new { Error = "Lütfen bir soru girin." });

        var response = await _aiService.AskAsync(request.Question);
        return Ok(response);
    }
}