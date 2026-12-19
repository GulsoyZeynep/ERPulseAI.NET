using ERPulseAI.WebApi.Entities;

namespace ERPulseAI.WebApi.Services;

public interface IAttendanceService
{
    Task<object> CheckInAsync();
    Task<object> StartBreakAsync(string breakType);
    Task<object> EndBreakAsync();
    Task<object> CheckOutAsync();
    Task<object> GetMyAndTeamLogsAsync();
}