using ERPulseAI.WebApi.DTOs;

namespace ERPulseAI.WebApi.Services;

public interface IEffortAndViolationService
{
    Task<object> AddDailyEffortAsync(CreateEffortRequest request);
    Task<object> GetDailyEffortsAsync();
    Task<object> GetViolationsAsync();
}