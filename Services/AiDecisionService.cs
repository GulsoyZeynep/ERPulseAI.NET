using ERPulseAI.WebApi.Data;
using ERPulseAI.WebApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ERPulseAI.WebApi.Services;

public interface IOpenAiDecisionService
{
    Task<string?> GenerateExecutiveInsightAsync(
        string question,
        object contextData,
        CancellationToken ct = default);
}

public class AiDecisionService : IAiDecisionService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDataScopeResolver _scopeResolver;
    private readonly IOpenAiDecisionService _openAiService;

    public AiDecisionService(
        AppDbContext context,
        ICurrentUserService currentUserService,
        IDataScopeResolver scopeResolver,
        IOpenAiDecisionService openAiService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _scopeResolver = scopeResolver;
        _openAiService = openAiService;
    }

    public async Task<AiAskResponse> AskAsync(string question)
    {
        var user = _currentUserService.GetCurrentUser();
        var normalized = question.Trim().ToLowerInvariant();

        // ARAÇ 0: Ceza, Kesinti ve Mesai/Mola Kuralı Sorguları
        if (normalized.Contains("ceza") || normalized.Contains("kesinti") || normalized.Contains("kural") || normalized.Contains("uyguluyor"))
        {
            var violations = await _scopeResolver
                .ApplyViolationScope(_context.RuleViolations)
                .Include(v => v.Employee)
                .OrderByDescending(v => v.Date)
                .Select(v => new
                {
                    Employee = v.Employee.FirstName + " " + v.Employee.LastName,
                    v.Date,
                    v.ViolationType,
                    v.Description
                })
                .ToListAsync();

            var ruleSummary =
                $"Aktif Kurallar (Scope: {user.DataScope}): Mesai 09:00-17:00, 09:15 sonrası geç kalma kaydı oluşur; " +
                $"mola limiti 15 dakikadır ve üst üste 2 mola aşımında ertesi gün mola hakkından 5 dakika kesinti (10 dk) uygulanır. " +
                $"Kapsamınızdaki toplam ihlal sayısı: {violations.Count}.";

            var contextPayload = new
            {
                DataScope = user.DataScope,
                Rules = new
                {
                    Shift = "09:00 - 17:00",
                    LateThreshold = "09:15 sonrası",
                    DefaultBreakMinutes = 15,
                    ConsecutiveOverrunPenalty = "Ardışık 2 mola aşımında ertesi gün -5 dakika kesinti (10 dk)"
                },
                ViolationCount = violations.Count,
                Violations = violations
            };

            var aiAnswer = await _openAiService.GenerateExecutiveInsightAsync(question, contextPayload);

            return new AiAskResponse
            {
                Question = question,
                ExecutedTool = "Tool:ExplainRulesAndPenalties",
                AppliedDataScope = user.DataScope,
                Answer = aiAnswer ?? ruleSummary,
                RawData = violations
            };
        }

        // ARAÇ 1: Kural İhlalleri Analizi
        if (normalized.Contains("ihlal") || normalized.Contains("geç") || normalized.Contains("mola"))
        {
            var violations = await _scopeResolver
                .ApplyViolationScope(_context.RuleViolations)
                .Include(v => v.Employee)
                .OrderByDescending(v => v.Date)
                .Select(v => new
                {
                    Employee = v.Employee.FirstName + " " + v.Employee.LastName,
                    v.Date,
                    v.ViolationType,
                    v.Description
                })
                .ToListAsync();

            var fallbackSummary = violations.Count == 0
                ? $"Yetki kapsamınızda ({user.DataScope}) kayıtlı herhangi bir kural ihlali bulunmamaktadır."
                : $"Yetki kapsamınızda ({user.DataScope}) toplam {violations.Count} adet kural ihlali tespit edildi. Son ihlal: {violations.First().Employee} ({violations.First().ViolationType} - {violations.First().Date}).";

            var aiAnswer = await _openAiService.GenerateExecutiveInsightAsync(
                question,
                new { DataScope = user.DataScope, ViolationCount = violations.Count, Violations = violations });

            return new AiAskResponse
            {
                Question = question,
                ExecutedTool = "Tool:AnalyzeRuleViolations",
                AppliedDataScope = user.DataScope,
                Answer = aiAnswer ?? fallbackSummary,
                RawData = violations
            };
        }

        // ARAÇ 2: Proje ve Efor Analizi
        if (normalized.Contains("efor") || normalized.Contains("proje") || normalized.Contains("saat") || normalized.Contains("görev"))
        {
            var efforts = await _scopeResolver
                .ApplyEffortScope(_context.DailyTaskEfforts)
                .Include(d => d.Employee)
                .Include(d => d.ProjectTask)
                    .ThenInclude(t => t.Project)
                .Select(d => new
                {
                    Employee = d.Employee.FirstName + " " + d.Employee.LastName,
                    Project = d.ProjectTask.Project.Name,
                    Task = d.ProjectTask.Title,
                    d.Date,
                    d.HoursSpent,
                    d.Note
                })
                .ToListAsync();

            var totalHours = efforts.Sum(e => e.HoursSpent);
            var fallbackSummary = efforts.Count == 0
                ? $"Yetki kapsamınızda ({user.DataScope}) henüz girilmiş bir proje eforu bulunmuyor."
                : $"Yetki kapsamınızda ({user.DataScope}) {efforts.Count} görev kaydında toplam {totalHours:0.##} saat efor harcandı.";

            var aiAnswer = await _openAiService.GenerateExecutiveInsightAsync(
                question,
                new { DataScope = user.DataScope, TotalHours = totalHours, Efforts = efforts });

            return new AiAskResponse
            {
                Question = question,
                ExecutedTool = "Tool:AnalyzeProjectEfforts",
                AppliedDataScope = user.DataScope,
                Answer = aiAnswer ?? fallbackSummary,
                RawData = efforts
            };
        }

        // ARAÇ 3: Mesai ve Fazla Mesai Analizi
        var logs = await _scopeResolver
            .ApplyAttendanceScope(_context.AttendanceLogs)
            .Include(a => a.Employee)
            .OrderByDescending(a => a.Date)
            .Select(a => new
            {
                Employee = a.Employee.FirstName + " " + a.Employee.LastName,
                a.Date,
                a.CheckInTime,
                a.CheckOutTime,
                a.NetWorkMinutes,
                a.OvertimeMinutes
            })
            .ToListAsync();

        var totalOvertime = logs.Sum(l => l.OvertimeMinutes);
        var fallbackAttendanceSummary = logs.Count == 0
            ? $"Yetki kapsamınızda ({user.DataScope}) henüz mesai kaydı bulunmuyor."
            : $"Yetki kapsamınızda ({user.DataScope}) {logs.Count} adet mesai kaydı incelendi. Toplam fazla mesai: {totalOvertime} dakika.";

        var aiAttendanceAnswer = await _openAiService.GenerateExecutiveInsightAsync(
            question,
            new { DataScope = user.DataScope, TotalOvertimeMinutes = totalOvertime, AttendanceLogs = logs });

        return new AiAskResponse
        {
            Question = question,
            ExecutedTool = "Tool:AnalyzeAttendanceAndOvertime",
            AppliedDataScope = user.DataScope,
            Answer = aiAttendanceAnswer ?? fallbackAttendanceSummary,
            RawData = logs
        };
    }
}