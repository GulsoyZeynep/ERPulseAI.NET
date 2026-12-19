namespace ERPulseAI.WebApi.DTOs;

public class UserContext
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;      // EMP, TL, DM, GM...
    public int Level { get; set; }                            // 1 - 7
    public string DataScope { get; set; } = string.Empty;     // S1, S2, S3, S4, S5, S6
    public string ProjectScope { get; set; } = string.Empty;  // P0 - P4
    public int TeamId { get; set; }
    public int UnitId { get; set; }
    public int DepartmentId { get; set; }
    public int GeneralDirectorateId { get; set; }
    public int CompanyId { get; set; }
    public bool CanRead { get; set; }
    public bool CanWrite { get; set; }
    public bool CanApprove { get; set; }
    public bool CanDelete { get; set; }
}