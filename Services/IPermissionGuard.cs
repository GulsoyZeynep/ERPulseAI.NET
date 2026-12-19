using ERPulseAI.WebApi.DTOs;
using ERPulseAI.WebApi.Entities;

namespace ERPulseAI.WebApi.Services;

public enum PermissionAction
{
    Read,
    Write,
    Approve,
    Delete
}

public interface IPermissionGuard
{
    void EnsureActionAllowed(PermissionAction action);
    bool CanAccessEmployee(UserContext user, Employee target);
}