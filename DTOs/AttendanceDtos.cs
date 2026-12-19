namespace ERPulseAI.WebApi.DTOs;

public class StartBreakRequest
{
    // "Standard" (15 dk) veya "Lunch" (45 dk)
    public string BreakType { get; set; } = "Standard";
}
