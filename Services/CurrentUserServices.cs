using System.Security.Claims;
using ERPulseAI.WebApi.DTOs;

namespace ERPulseAI.WebApi.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public UserContext GetCurrentUser()
    {
        var user = _httpContextAccessor.HttpContext?.User;

        if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("Oturum açmış bir kullanıcı bulunamadı.");
        }

        var profileId = user.FindFirstValue("PermissionProfileId") ?? string.Empty;
        var roleCode = user.FindFirstValue("RoleCode") ?? string.Empty;
        var dataScope = user.FindFirstValue("DataScope") ?? ResolveDataScopeFromProfile(profileId);
        var projectScope = user.FindFirstValue("ProjectScope") ?? ResolveProjectScopeFromProfile(profileId);
        var level = ParseIntOrDefault(user.FindFirstValue("Level"), ResolveLevelFromProfile(profileId, dataScope));

        var (defaultRead, defaultWrite, defaultApprove, defaultDelete) = ResolveActionsFromProfile(profileId);

        return new UserContext
        {
            UserId = ParseIntOrDefault(user.FindFirstValue(ClaimTypes.NameIdentifier), 0),
            FullName = user.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            RoleCode = roleCode,
            Level = level,
            DataScope = dataScope,
            ProjectScope = projectScope,
            TeamId = ParseIntOrDefault(user.FindFirstValue("TeamId"), 0),
            UnitId = ParseIntOrDefault(user.FindFirstValue("UnitId"), 0),
            DepartmentId = ParseIntOrDefault(user.FindFirstValue("DepartmentId"), 0),
            GeneralDirectorateId = ParseIntOrDefault(user.FindFirstValue("GeneralDirectorateId"), 0),
            CompanyId = ParseIntOrDefault(user.FindFirstValue("CompanyId"), 0),
            CanRead = ParseBoolOrDefault(user.FindFirstValue("CanRead"), defaultRead),
            CanWrite = ParseBoolOrDefault(user.FindFirstValue("CanWrite"), defaultWrite),
            CanApprove = ParseBoolOrDefault(user.FindFirstValue("CanApprove"), defaultApprove),
            CanDelete = ParseBoolOrDefault(user.FindFirstValue("CanDelete"), defaultDelete)
        };
    }

    private static int ParseIntOrDefault(string? value, int fallback)
        => int.TryParse(value, out var parsed) ? parsed : fallback;

    private static bool ParseBoolOrDefault(string? value, bool fallback)
        => bool.TryParse(value, out var parsed) ? parsed : fallback;

    private static string ResolveDataScopeFromProfile(string profileId)
    {
        if (profileId.Contains("-S6-")) return "S6";
        if (profileId.Contains("-S5-")) return "S5";
        if (profileId.Contains("-S4-")) return "S4";
        if (profileId.Contains("-S3-")) return "S3";
        if (profileId.Contains("-S2-")) return "S2";
        if (profileId.Contains("-S1-")) return "S1";
        return "S0";
    }

    private static string ResolveProjectScopeFromProfile(string profileId)
    {
        if (profileId.EndsWith("-P4")) return "ALL";
        if (profileId.EndsWith("-P3")) return "MANAGED";
        if (profileId.EndsWith("-P2")) return "ASSIGNED";
        return "NONE";
    }

    private static int ResolveLevelFromProfile(string profileId, string dataScope)
    {
        if (profileId.Contains("-L7-")) return 7;
        if (profileId.Contains("-L5-")) return 5;
        if (profileId.Contains("-L4-")) return 4;
        if (profileId.Contains("-L3-")) return 3;
        if (profileId.Contains("-L2-")) return 2;
        if (profileId.Contains("-L1-")) return 1;

        return dataScope switch
        {
            "S6" => 7,
            "S5" => 5,
            "S4" => 4,
            "S3" => 3,
            "S2" => 2,
            "S1" => 1,
            _ => 0
        };
    }

    private static (bool CanRead, bool CanWrite, bool CanApprove, bool CanDelete) ResolveActionsFromProfile(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId))
            return (false, false, false, false);

        var parts = profileId.Split('-', StringSplitOptions.RemoveEmptyEntries);
        var actionPart = parts.FirstOrDefault(p => p is "RW" or "RWA" or "RWAD" or "RA") ?? string.Empty;

        return (
            actionPart.Contains('R'),
            actionPart.Contains('W'),
            actionPart.Contains('A'),
            actionPart.Contains('D')
        );
    }
}