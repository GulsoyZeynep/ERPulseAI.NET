using ERPulseAI.WebApi.DTOs;
using ERPulseAI.WebApi.Entities;

namespace ERPulseAI.WebApi.Services;

public class DataScopeResolver : IDataScopeResolver
{
    private readonly ICurrentUserService _currentUserService;

    public DataScopeResolver(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public IQueryable<Employee> ApplyEmployeeScope(IQueryable<Employee> query)
    {
        var user = _currentUserService.GetCurrentUser();

        if (!user.CanRead)
            return query.Where(e => false);

        return user.DataScope switch
        {
            "S0" => query.Where(e => false),
            "S1" => query.Where(e => e.Id == user.UserId),
            "S2" => query.Where(e => e.TeamId == user.TeamId),
            "S3" => query.Where(e => e.Team.UnitId == user.UnitId),
            "S4" => query.Where(e => e.Team.Unit.DepartmentId == user.DepartmentId),
            "S5" => query.Where(e => e.Team.Unit.Department.GeneralDirectorateId == user.GeneralDirectorateId),
            "S6" => query,
            _ => query.Where(e => false)
        };
    }

    public IQueryable<AttendanceLog> ApplyAttendanceScope(IQueryable<AttendanceLog> query)
    {
        var user = _currentUserService.GetCurrentUser();

        if (!user.CanRead)
            return query.Where(a => false);

        return user.DataScope switch
        {
            "S0" => query.Where(a => false),
            "S1" => query.Where(a => a.EmployeeId == user.UserId),
            "S2" => query.Where(a => a.Employee.TeamId == user.TeamId),
            "S3" => query.Where(a => a.Employee.Team.UnitId == user.UnitId),
            "S4" => query.Where(a => a.Employee.Team.Unit.DepartmentId == user.DepartmentId),
            "S5" => query.Where(a => a.Employee.Team.Unit.Department.GeneralDirectorateId == user.GeneralDirectorateId),
            "S6" => query,
            _ => query.Where(a => false)
        };
    }

    public IQueryable<DailyTaskEffort> ApplyEffortScope(IQueryable<DailyTaskEffort> query)
    {
        var user = _currentUserService.GetCurrentUser();

        if (!user.CanRead)
            return query.Where(d => false);

        var scoped = user.DataScope switch
        {
            "S0" => query.Where(d => false),
            "S1" => query.Where(d => d.EmployeeId == user.UserId),
            "S2" => query.Where(d => d.Employee.TeamId == user.TeamId),
            "S3" => query.Where(d => d.Employee.Team.UnitId == user.UnitId),
            "S4" => query.Where(d => d.Employee.Team.Unit.DepartmentId == user.DepartmentId),
            "S5" => query.Where(d => d.Employee.Team.Unit.Department.GeneralDirectorateId == user.GeneralDirectorateId),
            "S6" => query,
            _ => query.Where(d => false)
        };

        // Başka bir çalışanın efor kaydına bakılıyorsa ProjectScope kontrolü uygulanır
        return user.ProjectScope switch
        {
            "P4" or "ALL" => scoped,
            "P3" or "MANAGED" => scoped.Where(d => d.EmployeeId == user.UserId || d.ProjectTask.Project.ManagerId == user.UserId),
            "P2" or "ASSIGNED" => scoped.Where(d => d.EmployeeId == user.UserId || d.ProjectTask.Project.Assignments.Any(a => a.EmployeeId == user.UserId)),
            _ => scoped.Where(d => d.EmployeeId == user.UserId)
        };
    }

    public IQueryable<RuleViolation> ApplyViolationScope(IQueryable<RuleViolation> query)
    {
        var user = _currentUserService.GetCurrentUser();

        if (!user.CanRead)
            return query.Where(v => false);

        return user.DataScope switch
        {
            "S0" => query.Where(v => false),
            "S1" => query.Where(v => v.EmployeeId == user.UserId),
            "S2" => query.Where(v => v.Employee.TeamId == user.TeamId),
            "S3" => query.Where(v => v.Employee.Team.UnitId == user.UnitId),
            "S4" => query.Where(v => v.Employee.Team.Unit.DepartmentId == user.DepartmentId),
            "S5" => query.Where(v => v.Employee.Team.Unit.Department.GeneralDirectorateId == user.GeneralDirectorateId),
            "S6" => query,
            _ => query.Where(v => false)
        };
    }
}