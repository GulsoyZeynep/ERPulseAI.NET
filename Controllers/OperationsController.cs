using ERPulseAI.WebApi.Data;
using ERPulseAI.WebApi.DTOs;
using ERPulseAI.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERPulseAI.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OperationsController : ControllerBase
{
    private readonly IEffortAndViolationService _service;
    private readonly AppDbContext _context;
    private readonly IPermissionGuard _permissionGuard; // 1. Buraya ekle

    public OperationsController(
        IEffortAndViolationService service,
        AppDbContext context,
        IPermissionGuard permissionGuard) // 2. Buraya ekle
    {
        _service = service;
        _context = context;
        _permissionGuard = permissionGuard; // 3. Buraya ekle
    }

    [HttpPost("efforts")]
    public async Task<IActionResult> AddEffort([FromBody] CreateEffortRequest request)
    {
        _permissionGuard.EnsureActionAllowed(PermissionAction.Write); // 4. İlk satır
        try
        {
            return Ok(await _service.AddDailyEffortAsync(request));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("efforts")]
    public async Task<IActionResult> GetEfforts()
    {
        return Ok(await _service.GetDailyEffortsAsync());
    }

    [HttpGet("violations")]
    public async Task<IActionResult> GetViolations()
    {
        return Ok(await _service.GetViolationsAsync());
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs()
    {
        var logs = await _context.AuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Take(50)
            .Select(a => new
            {
                a.Id,
                Kullanici = a.UserFullName,
                Islem = a.Action,
                Modul = a.EntityName,
                Detay = a.Details,
                Tarih = a.Timestamp.ToString("dd.MM.yyyy HH:mm:ss")
            })
            .ToListAsync();

        return Ok(logs);
    }
}