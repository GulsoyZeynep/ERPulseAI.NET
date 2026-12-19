using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ERPulseAI.WebApi.Data;
using ERPulseAI.WebApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ERPulseAI.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { Error = "E-posta ve şifre alanları zorunludur." });
        }

        // 1. E-posta ile çalışanı ve bağlı olduğu hiyerarşi + yetki profilini getir
        var employee = await _context.Employees
            .Include(e => e.PermissionProfile)
            .Include(e => e.Team)
                .ThenInclude(t => t.Unit)
                    .ThenInclude(u => u.Department)
                        .ThenInclude(d => d.GeneralDirectorate)
            .FirstOrDefaultAsync(e => e.Email == request.Email);

        // Kullanıcı yoksa veya şifre yanlışsa JSON formatında 401 döndür
        if (employee == null || employee.PasswordHash != request.Password)
        {
            return Unauthorized(new { Error = "E-posta veya şifre hatalı." });
        }

        // 2. Dijital Yaka Kartının (Token) içine gömülecek bilgileri (Claims) hazırla
        var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
    new Claim(ClaimTypes.Name, $"{employee.FirstName} {employee.LastName}"),
   new Claim("PermissionProfileId", employee.PermissionProfile.Id.ToString()),
    new Claim("RoleCode", employee.PermissionProfile.RoleCode),
    new Claim("Level", employee.PermissionProfile.Level.ToString()),
    new Claim("DataScope", employee.PermissionProfile.DataScope),
    new Claim("ProjectScope", employee.PermissionProfile.ProjectScope),
    new Claim("TeamId", employee.TeamId.ToString()),
    new Claim("UnitId", employee.Team.UnitId.ToString()),
    new Claim("DepartmentId", employee.Team.Unit.DepartmentId.ToString()),
    new Claim("GeneralDirectorateId", employee.Team.Unit.Department.GeneralDirectorateId.ToString()),
    new Claim("CompanyId", employee.Team.Unit.Department.GeneralDirectorate.CompanyId.ToString()),
    new Claim("CanRead", employee.PermissionProfile.CanRead.ToString()),
    new Claim("CanWrite", employee.PermissionProfile.CanWrite.ToString()),
    new Claim("CanApprove", employee.PermissionProfile.CanApprove.ToString()),
    new Claim("CanDelete", employee.PermissionProfile.CanDelete.ToString())
};

        // 3. appsettings.json içindeki gizli anahtarla Token'ı imzala ve üret
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new
        {
            Token = tokenString,
            Employee = $"{employee.FirstName} {employee.LastName}",
            Role = employee.PermissionProfile.RoleCode,
            DataScope = employee.PermissionProfile.DataScope
        });
    }
}