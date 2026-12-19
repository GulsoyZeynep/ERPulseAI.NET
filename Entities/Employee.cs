namespace ERPulseAI.WebApi.Entities;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } 
    public string LastName { get; set; }
    public string Email { get; set; } 
    public string PasswordHash { get; set; }
    public string Position { get; set; } // Örn: İş Analisti

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;

    public int PermissionProfileId { get; set; }
    public PermissionProfile PermissionProfile { get; set; } = null!;

    public ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
    public ICollection<AttendanceLog> AttendanceLogs { get; set; } = new List<AttendanceLog>();
    public ICollection<DailyTaskEffort> DailyTaskEfforts { get; set; } = new List<DailyTaskEffort>();
    public ICollection<RuleViolation> RuleViolations { get; set; } = new List<RuleViolation>();
}