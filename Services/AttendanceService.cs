using ERPulseAI.WebApi.Data;
using ERPulseAI.WebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERPulseAI.WebApi.Services;

public class AttendanceService : IAttendanceService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDataScopeResolver _scopeResolver;
    private readonly IRabbitMqPublisher _rabbitMqPublisher;

    public AttendanceService(
     AppDbContext context,
     ICurrentUserService currentUserService,
     IDataScopeResolver scopeResolver,
     IRabbitMqPublisher rabbitMqPublisher)
    {
        _context = context;
        _currentUserService = currentUserService;
        _scopeResolver = scopeResolver;
        _rabbitMqPublisher = rabbitMqPublisher;
    }

    private async Task<(int AllowedMinutes, bool PenaltyApplied)> GetEffectiveBreakAllowanceAsync(int employeeId, DateOnly today)
    {
        var pastBreaks = await _context.BreakLogs
            .Include(b => b.AttendanceLog)
            .Where(b => b.AttendanceLog.EmployeeId == employeeId
                        && b.EndTime != null
                        && b.AttendanceLog.Date < today)
            .OrderByDescending(b => b.Id)
            .Take(2)
            .ToListAsync();

        bool hasTwoConsecutiveOverruns = pastBreaks.Count == 2 && pastBreaks.All(b =>
        {
            var mins = (int)(b.EndTime!.Value - b.StartTime).TotalMinutes;
            return mins > 15;
        });

        int allowed = hasTwoConsecutiveOverruns ? 10 : 15;
        return (allowed, hasTwoConsecutiveOverruns);
    }

    public async Task<object> CheckInAsync()
    {
        var user = _currentUserService.GetCurrentUser();
        var employeeId = user.UserId;
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        var existing = await _context.AttendanceLogs
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);

        if (existing != null)
            throw new InvalidOperationException("Bugün için zaten işe giriş kaydınız bulunuyor.");

        var log = new AttendanceLog
        {
            EmployeeId = employeeId,
            Date = today,
            CheckInTime = now
        };

        _context.AttendanceLogs.Add(log);

        var shiftStart = now.Date.AddHours(9).AddMinutes(15);
        string? lateWarning = null;
        if (now > shiftStart)
        {
            var lateMinutes = (int)(now - now.Date.AddHours(9)).TotalMinutes;
            _context.RuleViolations.Add(new RuleViolation
            {
                EmployeeId = employeeId,
                Date = today,
                ViolationType = "LateArrival",
                Description = $"Mesai başlangıcı (09:00) aşıldı. Giriş: {now:HH:mm} ({lateMinutes} dk gecikme)."
            });
            lateWarning = $"09:00 mesai başlangıcına göre {lateMinutes} dakika geç giriş tespit edildi.";
        }

        var (allowedBreak, penaltyApplied) = await GetEffectiveBreakAllowanceAsync(employeeId, today);

        _context.AuditLogs.Add(new AuditLog
        {
            UserId = user.UserId,
            UserFullName = user.FullName,
            Action = "CheckIn",
            EntityName = "AttendanceLog",
            Details = $"İşe giriş yapıldı. Saat: {now:HH:mm:ss}"
        });

        await _context.SaveChangesAsync();

        return new
        {
            message = "İşe giriş kaydı oluşturuldu.",
            checkIn = now.ToString("HH:mm:ss"),
            shiftSchedule = "09:00 - 17:00",
            allowedBreakMinutes = allowedBreak,
            penaltyApplied = penaltyApplied,
            warning = lateWarning,
            aiNotice = penaltyApplied
                ? "AI Uyarısı: Önceki 2 molada üst üste süre aşımı yaptığınız için bugünkü 15 dakikalık mola hakkınız 5 dakika düşürülerek 10 dakika olarak tanımlandı."
                : null
        };
    }

    public async Task<object> StartBreakAsync(string breakType)
    {
        var user = _currentUserService.GetCurrentUser();
        var employeeId = user.UserId;
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        var attendance = await _context.AttendanceLogs
            .Include(a => a.BreakLogs)
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);

        if (attendance == null)
            throw new InvalidOperationException("Mola başlatmadan önce işe giriş (Check-In) yapmalısınız.");

        if (attendance.CheckOutTime != null)
            throw new InvalidOperationException("İşe çıkış yaptıktan sonra mola başlatamazsınız.");

        if (attendance.BreakLogs.Any(b => b.EndTime == null))
            throw new InvalidOperationException("Zaten devam eden aktif bir molanız var.");

        var (allowedBreak, penaltyApplied) = await GetEffectiveBreakAllowanceAsync(employeeId, today);

        var breakLog = new BreakLog
        {
            AttendanceLogId = attendance.Id,
            BreakType = string.IsNullOrWhiteSpace(breakType) ? "Standard" : breakType,
            StartTime = now
        };

        _context.BreakLogs.Add(breakLog);

        _context.AuditLogs.Add(new AuditLog
        {
            UserId = user.UserId,
            UserFullName = user.FullName,
            Action = "BreakStart",
            EntityName = "BreakLog",
            Details = $"Mola başlatıldı ({breakLog.BreakType}). Limit: {allowedBreak} dk."
        });

        await _context.SaveChangesAsync();

        return new
        {
            message = "Mola başlatıldı. Kronometre aktif.",
            startTime = now.ToString("HH:mm:ss"),
            allowedBreakMinutes = allowedBreak,
            penaltyApplied = penaltyApplied,
            aiNotice = penaltyApplied
                ? "AI Uyarısı: Üst üste 2 mola aşımı nedeniyle bugünkü mola limitiniz 10 dakikadır."
                : $"Tanımlı standart mola süreniz {allowedBreak} dakikadır."
        };
    }

    public async Task<object> EndBreakAsync()
    {
        var user = _currentUserService.GetCurrentUser();
        var employeeId = user.UserId;
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        var attendance = await _context.AttendanceLogs
            .Include(a => a.BreakLogs)
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);

        var activeBreak = attendance?.BreakLogs.FirstOrDefault(b => b.EndTime == null);
        if (activeBreak == null)
            throw new InvalidOperationException("Bitirilecek aktif bir mola bulunamadı.");

        activeBreak.EndTime = now;
        var durationMinutes = (int)Math.Ceiling((now - activeBreak.StartTime).TotalMinutes);
        var (allowedBreak, penaltyApplied) = await GetEffectiveBreakAllowanceAsync(employeeId, today);

        string? warning = null;
        string? aiAlert = null;

        if (durationMinutes > allowedBreak)
        {
            var exceededBy = durationMinutes - allowedBreak;
            _context.RuleViolations.Add(new RuleViolation
            {
                EmployeeId = employeeId,
                Date = today,
                ViolationType = "BreakExceeded",
                Description = $"Mola süresi ({allowedBreak} dk) {exceededBy} dakika aşıldı. Toplam mola: {durationMinutes} dk."
            });

            var recentCompleted = attendance!.BreakLogs
                .Where(b => b.EndTime != null)
                .OrderByDescending(b => b.Id)
                .Take(2)
                .ToList();

            bool triggeredNextDayPenalty = recentCompleted.Count == 2 &&
                recentCompleted.All(b => (int)Math.Ceiling((b.EndTime!.Value - b.StartTime).TotalMinutes) > allowedBreak);

            warning = $"Mola limiti ({allowedBreak} dk) {exceededBy} dakika aşıldı!";
            aiAlert = triggeredNextDayPenalty
                ? $"ERPulse AI Uyarısı: Mola sürenizi {exceededBy} dakika aştınız ve 2 kez üst üste mola aşımı gerçekleşti. Yarınki 15 dakikalık mola hakkınızdan 5 dakika düşülerek 10 dakika uygulanacaktır."
                : $"ERPulse AI Uyarısı: Tanımlı {allowedBreak} dakikalık mola sürenizi {exceededBy} dakika aştınız. Bir sonraki molada tekrar aşım yaparsanız yarınki molanızdan 5 dakika kesinti yapılacaktır.";
        }

        _context.AuditLogs.Add(new AuditLog
        {
            UserId = user.UserId,
            UserFullName = user.FullName,
            Action = "BreakEnd",
            EntityName = "BreakLog",
            Details = $"Mola bitirildi. Süre: {durationMinutes} dk (Limit: {allowedBreak} dk)."
        });

        await _context.SaveChangesAsync();
        if (durationMinutes > allowedBreak)
        {
            await _rabbitMqPublisher.PublishViolationAsync(new
            {
                employeeName = user.FullName,
                violationType = "BreakExceeded",
                message = $"{user.FullName} tanımlı mola süresini ({allowedBreak} dk) aştı! Toplam: {durationMinutes} dk.",
                timestamp = now.ToString("HH:mm:ss")
            });
        }

        return new
        {
            message = "Mola sonlandırıldı.",
            startTime = activeBreak.StartTime.ToString("HH:mm:ss"),
            endTime = now.ToString("HH:mm:ss"),
            durationMinutes = durationMinutes,
            allowedBreakMinutes = allowedBreak,
            penaltyApplied = penaltyApplied,
            warning = warning,
            aiAlert = aiAlert
        };
    }

    public async Task<object> CheckOutAsync()
    {
        var user = _currentUserService.GetCurrentUser();
        var employeeId = user.UserId;
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        var attendance = await _context.AttendanceLogs
            .Include(a => a.BreakLogs)
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);

        if (attendance == null)
            throw new InvalidOperationException("Bugün için işe giriş kaydınız bulunmuyor.");

        if (attendance.CheckOutTime != null)
            throw new InvalidOperationException("Bugün için zaten işe çıkış yaptınız.");

        if (attendance.BreakLogs.Any(b => b.EndTime == null))
            throw new InvalidOperationException("İşe çıkış yapmadan önce açık olan molanızı bitirmelisiniz.");

        attendance.CheckOutTime = now;

        var totalMinutes = (int)(now - attendance.CheckInTime).TotalMinutes;
        var totalBreakMinutes = attendance.BreakLogs
            .Where(b => b.EndTime != null)
            .Sum(b => (int)(b.EndTime!.Value - b.StartTime).TotalMinutes);

        var netWork = Math.Max(0, totalMinutes - totalBreakMinutes);
        var overtime = Math.Max(0, netWork - 480);

        attendance.NetWorkMinutes = netWork;
        attendance.OvertimeMinutes = overtime;

        _context.AuditLogs.Add(new AuditLog
        {
            UserId = user.UserId,
            UserFullName = user.FullName,
            Action = "CheckOut",
            EntityName = "AttendanceLog",
            Details = $"İşe çıkış yapıldı. Net çalışma: {netWork} dk, Fazla mesai: {overtime} dk."
        });

        await _context.SaveChangesAsync();

        return new
        {
            message = "İşe çıkış kaydı tamamlandı.",
            checkIn = attendance.CheckInTime.ToString("HH:mm:ss"),
            checkOut = now.ToString("HH:mm:ss"),
            totalBreakMinutes = totalBreakMinutes,
            netWorkMinutes = netWork,
            overtimeMinutes = overtime
        };
    }

    public async Task<object> GetMyAndTeamLogsAsync()
    {
        var logs = await _scopeResolver
            .ApplyAttendanceScope(_context.AttendanceLogs)
            .Include(a => a.Employee)
            .OrderByDescending(a => a.Date)
            .Select(a => new
            {
                a.Id,
                Employee = a.Employee.FirstName + " " + a.Employee.LastName,
                a.Date,
                CheckIn = a.CheckInTime.ToString("HH:mm:ss"),
                CheckOut = a.CheckOutTime != null ? a.CheckOutTime.Value.ToString("HH:mm:ss") : "-",
                a.NetWorkMinutes,
                a.OvertimeMinutes
            })
            .ToListAsync();

        return logs;
    }
}