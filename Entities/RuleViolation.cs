namespace ERPulseAI.WebApi.Entities;

public class RuleViolation
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public string ViolationType { get; set; } = string.Empty; // LateArrival, BreakExceeded vb.
    public string Description { get; set; } = string.Empty;
    public bool IsResolved { get; set; } = false;

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
}