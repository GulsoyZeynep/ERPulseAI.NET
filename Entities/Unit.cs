namespace ERPulseAI.WebApi.Entities;

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; } // Örn: ERP Analiz Birimi
    public string Code { get; set; } // Örn: ANL

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public ICollection<Team> Teams { get; set; } = new List<Team>();
}