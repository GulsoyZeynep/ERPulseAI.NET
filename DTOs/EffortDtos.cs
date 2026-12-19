namespace ERPulseAI.WebApi.DTOs;

public class CreateEffortRequest
{
    public int ProjectTaskId { get; set; }
    public decimal HoursSpent { get; set; }
    public string? Note { get; set; }
}