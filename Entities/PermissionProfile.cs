namespace ERPulseAI.WebApi.Entities;

public class PermissionProfile
{
    public int Id { get; set; }
    public string ProfileCode { get; set; } = string.Empty; // Örn: EMP-L1-S1-RW-P2
    public string RoleCode { get; set; } = string.Empty;    // EMP, TL, UM, DM, GM, PM, ADM
    public int Level { get; set; }                          // 1 - 7
    public string DataScope { get; set; } = string.Empty;   // S0, S1, S2, S3, S4, S5, S6
    public bool CanRead { get; set; }
    public bool CanWrite { get; set; }
    public bool CanApprove { get; set; }
    public bool CanDelete { get; set; }
    public string ProjectScope { get; set; } = string.Empty; // P0, P1, P2, P3, P4

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}