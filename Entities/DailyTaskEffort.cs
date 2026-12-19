namespace ERPulseAI.WebApi.Entities;

public class DailyTaskEffort
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public decimal HoursSpent { get; set; } // Örn: 5.0m veya 3.5m
    public string? Note { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int ProjectTaskId { get; set; }
    public ProjectTask ProjectTask { get; set; } = null!;
}