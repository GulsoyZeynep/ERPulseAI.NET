using ERPulseAI.WebApi.DTOs;
using ERPulseAI.WebApi.Entities;

namespace ERPulseAI.WebApi.Services;

public class PermissionGuard : IPermissionGuard
{
    private readonly ICurrentUserService _currentUserService;

    public PermissionGuard(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public void EnsureActionAllowed(PermissionAction action)
    {
        var user = _currentUserService.GetCurrentUser();

        var allowed = action switch
        {
            PermissionAction.Read => user.CanRead,
            PermissionAction.Write => user.CanWrite,
            PermissionAction.Approve => user.CanApprove,
            PermissionAction.Delete => user.CanDelete,
            _ => false
        };

        if (!allowed)
        {
            throw new UnauthorizedAccessException($"Bu işlem ({action}) için yetkiniz bulunmuyor.");
        }
    }

    public bool CanAccessEmployee(UserContext user, Employee target)
    {
        if (!user.CanRead)
            return false;

        return user.DataScope switch
        {
            "S6" => true,
            "S5" => target.Team.Unit.Department.GeneralDirectorateId == user.GeneralDirectorateId,
            "S4" => target.Team.Unit.DepartmentId == user.DepartmentId,
            "S3" => target.Team.UnitId == user.UnitId,
            "S2" => target.TeamId == user.TeamId,
            "S1" => target.Id == user.UserId,
            _ => false
        };
    }
}