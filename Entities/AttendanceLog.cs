namespace ERPulseAI.WebApi.Entities;

public class AttendanceLog
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }

    public int NetWorkMinutes { get; set; }   // Toplam süre - molalar
    public int OvertimeMinutes { get; set; }  // Günlük standart süreyi aşan fazla mesai

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public ICollection<BreakLog> BreakLogs { get; set; } = new List<BreakLog>();
}