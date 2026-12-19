using ERPulseAI.WebApi.Data;
using ERPulseAI.WebApi.DTOs;
using ERPulseAI.WebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERPulseAI.WebApi.Services;

public class EffortAndViolationService : IEffortAndViolationService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDataScopeResolver _scopeResolver;

    public EffortAndViolationService(
        AppDbContext context,
        ICurrentUserService currentUserService,
        IDataScopeResolver scopeResolver)
    {
        _context = context;
        _currentUserService = currentUserService;
        _scopeResolver = scopeResolver;
    }

    public async Task<object> AddDailyEffortAsync(CreateEffortRequest request)
    {
        var user = _currentUserService.GetCurrentUser();
        if (!user.CanWrite)
            throw new UnauthorizedAccessException("Efor girişi yapma yetkiniz yok.");

        if (request.HoursSpent <= 0)
            throw new InvalidOperationException("Harcanan süre 0 saatten büyük olmalıdır.");

        var today = DateOnly.FromDateTime(DateTime.Now);

        // Efor girebilmek için bugün işe giriş (Check-In) yapılmış olmalı
        var attendance = await _context.AttendanceLogs
            .FirstOrDefaultAsync(a => a.EmployeeId == user.UserId && a.Date == today);

        if (attendance == null)
            throw new InvalidOperationException("Efor girebilmek için önce işe giriş (Check-In) kaydınız olmalıdır.");

        // Seçilen görev (ProjectTask) veritabanında var mı kontrol et
        var taskExists = await _context.ProjectTasks.AnyAsync(t => t.Id == request.ProjectTaskId);
        if (!taskExists)
            throw new InvalidOperationException($"ID'si {request.ProjectTaskId} olan bir proje görevi bulunamadı.");

        // Bugün daha önce girilen toplam efor saatini hesapla
        var existingHours = await _context.DailyTaskEfforts
            .Where(d => d.EmployeeId == user.UserId && d.Date == today)
            .SumAsync(d => d.HoursSpent);

        var effort = new DailyTaskEffort
        {
            EmployeeId = user.UserId,
            Date = today,
            ProjectTaskId = request.ProjectTaskId,
            HoursSpent = request.HoursSpent,
            Note = request.Note
        };

        _context.DailyTaskEfforts.Add(effort);
        await _context.SaveChangesAsync();

        return new
        {
            Message = "Günlük görev eforu kaydedildi.",
            effort.Id,
            effort.ProjectTaskId,
            AddedHours = effort.HoursSpent,
            TotalLoggedHoursToday = existingHours + request.HoursSpent
        };
    }

    public async Task<object> GetDailyEffortsAsync()
    {
        // DataScopeResolver yetki filtresi (S1: kendi eforu, S2: takım eforu...)
        var scopedQuery = _scopeResolver.ApplyEffortScope(_context.DailyTaskEfforts);

        return await scopedQuery
            .Include(d => d.Employee)
            .Include(d => d.ProjectTask)
            .OrderByDescending(d => d.Date)
            .Select(d => new
            {
                d.Id,
                Employee = d.Employee.FirstName + " " + d.Employee.LastName,
                d.Date,
                d.ProjectTaskId,
                d.HoursSpent,
                d.Note
            })
            .ToListAsync();
    }

    public async Task<object> GetViolationsAsync()
    {
        // DataScopeResolver yetki filtresi (S1: kendi ihlalleri, S2: takımın ihlalleri...)
        var scopedQuery = _scopeResolver.ApplyViolationScope(_context.RuleViolations);

        return await scopedQuery
            .Include(v => v.Employee)
            .OrderByDescending(v => v.Date)
            .Select(v => new
            {
                v.Id,
                Employee = v.Employee.FirstName + " " + v.Employee.LastName,
                v.Date,
                v.ViolationType,
                v.Description
            })
            .ToListAsync();
    }
}