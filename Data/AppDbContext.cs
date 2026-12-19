using ERPulseAI.WebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERPulseAI.WebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Organizasyon Hiyerarşisi
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<GeneralDirectorate> GeneralDirectorates => Set<GeneralDirectorate>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Team> Teams => Set<Team>();

    // Yetki ve Çalışanlar
    public DbSet<PermissionProfile> PermissionProfiles => Set<PermissionProfile>();
    public DbSet<Employee> Employees => Set<Employee>();

    // Proje ve Görev Eforları
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectAssignment> ProjectAssignments => Set<ProjectAssignment>();
    public DbSet<ProjectTask> ProjectTasks => Set<ProjectTask>();
    public DbSet<DailyTaskEffort> DailyTaskEfforts => Set<DailyTaskEffort>();

    // Mesai, Mola ve İhlaller
    public DbSet<AttendanceLog> AttendanceLogs => Set<AttendanceLog>();
    public DbSet<BreakLog> BreakLogs => Set<BreakLog>();
    public DbSet<RuleViolation> RuleViolations => Set<RuleViolation>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Şirket kodu (ABC) tekrar edemesin ve zorunlu olsun
        modelBuilder.Entity<Company>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Code).IsRequired().HasMaxLength(10);
            entity.HasIndex(c => c.Code).IsUnique();
        });

        // Yetki profil kodu (EMP-L1-S1-RW-P2) tekrar edemesin
        modelBuilder.Entity<PermissionProfile>(entity =>
        {
            entity.Property(p => p.ProfileCode).IsRequired().HasMaxLength(50);
            entity.HasIndex(p => p.ProfileCode).IsUnique();
        });

        // Çalışan E-posta adresi benzersiz olsun
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Decimal alan (HoursSpent) için SQL Server uyarısını önleme
        modelBuilder.Entity<DailyTaskEffort>()
            .Property(d => d.HoursSpent)
            .HasPrecision(5, 2);

        // Çoklu silme (Cascade Delete) çakışmalarını önleme
        modelBuilder.Entity<DailyTaskEffort>()
            .HasOne(d => d.Employee)
            .WithMany(e => e.DailyTaskEfforts)
            .HasForeignKey(d => d.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProjectAssignment>()
            .HasOne(pa => pa.Employee)
            .WithMany(e => e.ProjectAssignments)
            .HasForeignKey(pa => pa.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}