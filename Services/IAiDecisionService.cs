using ERPulseAI.WebApi.DTOs;

namespace ERPulseAI.WebApi.Services;

public interface IAiDecisionService
{
    Task<AiAskResponse> AskAsync(string question);
}