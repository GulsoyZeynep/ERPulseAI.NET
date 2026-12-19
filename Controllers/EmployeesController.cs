using ERPulseAI.WebApi.Data;
using ERPulseAI.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Bu endpoint, DataScopeResolver servisini kullanarak oturum açan kişinin yetkisine göre otomatik filtreleme yapacak:
namespace ERPulseAI.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Sadece geçerli JWT Token'ı olanlar erişebilir!
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IDataScopeResolver _scopeResolver;

    public EmployeesController(AppDbContext context, IDataScopeResolver scopeResolver)
    {
        _context = context;
        _scopeResolver = scopeResolver;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        // Tüm çalışanlar sorgusunu DataScopeResolver filtresinden geçir
        var query = _scopeResolver.ApplyEmployeeScope(_context.Employees);

        var result = await query
            .Select(e => new
            {
                e.Id,
                FullName = e.FirstName + " " + e.LastName,
                e.Email,
                e.Position,
                Team = e.Team.Name,
                Role = e.PermissionProfile.RoleCode,
                DataScope = e.PermissionProfile.DataScope
            })
            .ToListAsync();

        return Ok(result);
    }
}