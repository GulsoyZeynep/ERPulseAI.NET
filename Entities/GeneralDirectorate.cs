namespace ERPulseAI.WebApi.Entities;

public class GeneralDirectorate
{
    public int Id { get; set; }
    public string Name { get; set; } // Örn: Bilgi Teknolojileri Genel Müdürlüğü
    public string Code { get; set; } // Örn: BT

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public ICollection<Department> Departments { get; set; } = new List<Department>();
}