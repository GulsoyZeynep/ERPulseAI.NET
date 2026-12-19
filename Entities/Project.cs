namespace ERPulseAI.WebApi.Entities;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Örn: ERP Finans Projesi
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }

    public ICollection<ProjectAssignment> Assignments { get; set; } = new List<ProjectAssignment>();
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}