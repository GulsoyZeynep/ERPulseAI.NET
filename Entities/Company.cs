namespace ERPulseAI.WebApi.Entities;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } // Örn: ABC Teknoloji A.Ş.
    public string Code { get; set; } // Örn: ABC 

    public ICollection<GeneralDirectorate> GeneralDirectorates { get; set; } = new List<GeneralDirectorate>();
}