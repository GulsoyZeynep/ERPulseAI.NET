namespace ERPulseAI.WebApi.Entities;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; }  // Örn: Finans Takımı
    public string Code { get; set; }  // Örn: FIN

    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}