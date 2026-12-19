using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ERPulseAI.WebApi.Services;

public class OpenAiDecisionService : IOpenAiDecisionService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenAiDecisionService> _logger;

    public OpenAiDecisionService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<OpenAiDecisionService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string?> GenerateExecutiveInsightAsync(
        string question,
        object contextData,
        CancellationToken ct = default)
    {
        var apiKey = _configuration["OpenAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("BURAYA_"))
        {
            return null;
        }

        var model = _configuration["OpenAI:Model"] ?? "gpt-4o-mini";
        var serializedContext = JsonSerializer.Serialize(contextData);

        var systemPrompt =
            "Sen ERPulse AI adlı kurumsal ERP mesai, mola ve proje eforu karar destek asistanısın. " +
            "Yanıtlarını Türkçe, net, kurumsal ve doğrudan aksiyon alınabilir biçimde ver. " +
            "Yalnızca sağlanan sistem verisine dayan; veri kapsamı dışında kişi veya kayıt uydurma.";

        var userPrompt =
            $"Soru: {question}\n" +
            $"Sistem Verisi (JSON): {serializedContext}";

        var payload = new
        {
            model,
            temperature = 0.2,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            }
        };

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                var errBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("OpenAI isteği başarısız ({StatusCode}): {Body}", response.StatusCode, errBody);
                return null;
            }

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return string.IsNullOrWhiteSpace(content) ? null : content.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogWarning("OpenAI çağrısı sırasında hata oluştu: {Message}", ex.Message);
            return null;
        }
    }
}