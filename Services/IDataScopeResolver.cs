using ERPulseAI.WebApi.Entities;

namespace ERPulseAI.WebApi.Services;

public interface IDataScopeResolver
{
    IQueryable<Employee> ApplyEmployeeScope(IQueryable<Employee> query);
    IQueryable<AttendanceLog> ApplyAttendanceScope(IQueryable<AttendanceLog> query);
    IQueryable<DailyTaskEffort> ApplyEffortScope(IQueryable<DailyTaskEffort> query);
    IQueryable<RuleViolation> ApplyViolationScope(IQueryable<RuleViolation> query);
}