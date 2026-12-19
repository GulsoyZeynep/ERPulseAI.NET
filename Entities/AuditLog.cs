namespace ERPulseAI.WebApi.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;      // Örn: CheckIn, BreakStart, EffortCreated
    public string EntityName { get; set; } = string.Empty;  // Örn: AttendanceLog, DailyTaskEffort
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}