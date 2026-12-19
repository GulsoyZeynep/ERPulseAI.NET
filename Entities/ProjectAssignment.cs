namespace ERPulseAI.WebApi.Entities;

public class ProjectAssignment
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
}
