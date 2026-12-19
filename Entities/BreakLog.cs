namespace ERPulseAI.WebApi.Entities;

public class BreakLog
{
    public int Id { get; set; }
    public string BreakType { get; set; } = "Standard"; // Standard (15 dk) veya Lunch (45 dk)
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int DurationMinutes { get; set; }

    public int AttendanceLogId { get; set; }
    public AttendanceLog AttendanceLog { get; set; } = null!;
}