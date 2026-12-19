using ERPulseAI.WebApi.DTOs;
using ERPulseAI.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERPulseAI.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;
    private readonly IPermissionGuard _permissionGuard; // 1. Buraya ekle

    public AttendanceController(
        IAttendanceService attendanceService,
        IPermissionGuard permissionGuard) // 2. Buraya ekle
    {
        _attendanceService = attendanceService;
        _permissionGuard = permissionGuard; // 3. Buraya ekle
    }

    [HttpPost("check-in")]
    public async Task<IActionResult> CheckIn()
    {
        _permissionGuard.EnsureActionAllowed(PermissionAction.Write); // 4. İlk satır
        try
        {
            return Ok(await _attendanceService.CheckInAsync());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpPost("break/start")]
    public async Task<IActionResult> StartBreak([FromBody] StartBreakRequest request)
    {
        _permissionGuard.EnsureActionAllowed(PermissionAction.Write); // 4. İlk satır
        try
        {
            return Ok(await _attendanceService.StartBreakAsync(request.BreakType));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpPost("break/end")]
    public async Task<IActionResult> EndBreak()
    {
        _permissionGuard.EnsureActionAllowed(PermissionAction.Write); // 4. İlk satır
        try
        {
            return Ok(await _attendanceService.EndBreakAsync());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpPost("check-out")]
    public async Task<IActionResult> CheckOut()
    {
        _permissionGuard.EnsureActionAllowed(PermissionAction.Write); // 4. İlk satır
        try
        {
            return Ok(await _attendanceService.CheckOutAsync());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs()
    {
        return Ok(await _attendanceService.GetMyAndTeamLogsAsync());
    }
}