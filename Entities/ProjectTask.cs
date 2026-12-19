namespace ERPulseAI.WebApi.Entities;

public class ProjectTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty; // Örn: Gereksinim Analizi

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public ICollection<DailyTaskEffort> DailyEfforts { get; set; } = new List<DailyTaskEffort>();
}