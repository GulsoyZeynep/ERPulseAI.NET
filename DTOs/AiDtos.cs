namespace ERPulseAI.WebApi.DTOs;

public class AiAskRequest
{
    public required string Question { get; set; } // Örn: "Takımımda bugün geç kalan var mı?"
}

public class AiAskResponse
{
    public string Question { get; set; } = string.Empty;
    public string ExecutedTool { get; set; } = string.Empty;
    public string AppliedDataScope { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public object? RawData { get; set; }
}