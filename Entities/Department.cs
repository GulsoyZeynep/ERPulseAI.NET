
namespace ERPulseAI.WebApi.Entities;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; }  // Örn: ERP Departmanı
    public string Code { get; set; }  // Örn: ERP

    public int GeneralDirectorateId { get; set; }
    public GeneralDirectorate GeneralDirectorate { get; set; } = null!;

    public ICollection<Unit> Units { get; set; } = new List<Unit>();
}