using ERPulseAI.WebApi.DTOs;

namespace ERPulseAI.WebApi.Services;

public interface ICurrentUserService
{
    UserContext GetCurrentUser();
}
