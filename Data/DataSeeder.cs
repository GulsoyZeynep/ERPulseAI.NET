using ERPulseAI.WebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERPulseAI.WebApi.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // 1. Şirket, Organizasyon, Yetki Profilleri ve Çalışanlar
        if (!await context.Companies.AnyAsync())
        {
            var company = new Company { Name = "ABC Teknoloji A.Ş.", Code = "ABC" };
            context.Companies.Add(company);
            await context.SaveChangesAsync();

            var directorate = new GeneralDirectorate
            {
                Name = "Bilgi Teknolojileri Genel Müdürlüğü",
                Code = "BT",
                CompanyId = company.Id
            };
            context.GeneralDirectorates.Add(directorate);
            await context.SaveChangesAsync();

            var department = new Department
            {
                Name = "ERP Departmanı",
                Code = "ERP",
                GeneralDirectorateId = directorate.Id
            };
            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var unit = new Unit
            {
                Name = "ERP Analiz Birimi",
                Code = "ANL",
                DepartmentId = department.Id
            };
            context.Units.Add(unit);
            await context.SaveChangesAsync();

            var financeTeam = new Team
            {
                Name = "Finans Takımı",
                Code = "FIN",
                UnitId = unit.Id
            };
            context.Teams.Add(financeTeam);
            await context.SaveChangesAsync();

            // Yetki matrisi (S1 - S6)
            var empProfile = new PermissionProfile { ProfileCode = "EMP-L1-S1-RW-P2", RoleCode = "EMP", Level = 1, DataScope = "S1", CanRead = true, CanWrite = true, CanApprove = false, CanDelete = false, ProjectScope = "P2" };
            var tlProfile = new PermissionProfile { ProfileCode = "TL-L2-S2-RWA-P2", RoleCode = "TL", Level = 2, DataScope = "S2", CanRead = true, CanWrite = true, CanApprove = true, CanDelete = false, ProjectScope = "P2" };
            var umProfile = new PermissionProfile { ProfileCode = "UM-L3-S3-RWA-P3", RoleCode = "UM", Level = 3, DataScope = "S3", CanRead = true, CanWrite = true, CanApprove = true, CanDelete = false, ProjectScope = "P3" };
            var dmProfile = new PermissionProfile { ProfileCode = "DM-L4-S4-RWA-P3", RoleCode = "DM", Level = 4, DataScope = "S4", CanRead = true, CanWrite = true, CanApprove = true, CanDelete = false, ProjectScope = "P3" };
            var gmProfile = new PermissionProfile { ProfileCode = "GM-L5-S5-R-A-P4", RoleCode = "GM", Level = 5, DataScope = "S5", CanRead = true, CanWrite = false, CanApprove = true, CanDelete = false, ProjectScope = "P4" };
            var admProfile = new PermissionProfile { ProfileCode = "ADM-L7-S6-RWAD-P4", RoleCode = "ADM", Level = 7, DataScope = "S6", CanRead = true, CanWrite = true, CanApprove = true, CanDelete = true, ProjectScope = "P4" };

            context.PermissionProfiles.AddRange(empProfile, tlProfile, umProfile, dmProfile, gmProfile, admProfile);
            await context.SaveChangesAsync();

            var employees = new List<Employee>
            {
                new Employee { FirstName = "Zeynep", LastName = "Gülsoy", Email = "s1@abc.com", PasswordHash = "123456", Position = "ERP İş Analisti",      TeamId = financeTeam.Id, PermissionProfileId = empProfile.Id },
                new Employee { FirstName = "Mehmet", LastName = "Kaya",   Email = "s2@abc.com", PasswordHash = "123456", Position = "Finans Takım Lideri", TeamId = financeTeam.Id, PermissionProfileId = tlProfile.Id },
                new Employee { FirstName = "Ayşe",   LastName = "Demir",  Email = "s3@abc.com", PasswordHash = "123456", Position = "Birim Yöneticisi",    TeamId = financeTeam.Id, PermissionProfileId = umProfile.Id },
                new Employee { FirstName = "Ali",    LastName = "Çelik",  Email = "s4@abc.com", PasswordHash = "123456", Position = "Departman Yöneticisi", TeamId = financeTeam.Id, PermissionProfileId = dmProfile.Id },
                new Employee { FirstName = "Fatma",  LastName = "Şahin",  Email = "s5@abc.com", PasswordHash = "123456", Position = "Genel Müdür",         TeamId = financeTeam.Id, PermissionProfileId = gmProfile.Id },
                new Employee { FirstName = "Admin",  LastName = "Kullanıcı", Email = "s6@abc.com", PasswordHash = "123456", Position = "Sistem Yöneticisi", TeamId = financeTeam.Id, PermissionProfileId = admProfile.Id }
            };

            context.Employees.AddRange(employees);
            await context.SaveChangesAsync();
        }

        // 2. Örnek Proje ve Görevler
        if (!await context.Projects.AnyAsync())
        {
            var manager = await context.Employees.FirstOrDefaultAsync(e => e.Email == "s2@abc.com");

            var project = new Project
            {
                Name = "ERP Finans Modülü Dönüşümü",
                Description = "SAP FI/CO entegrasyon ve fatura süreçleri analizi",
                IsActive = true,
                ManagerId = manager?.Id
            };

            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var tasks = new List<ProjectTask>
            {
                new ProjectTask { Title = "Gereksinim Analizi ve Süreç Tasarımı", ProjectId = project.Id },
                new ProjectTask { Title = "Fatura Entegrasyonu Birim Testleri", ProjectId = project.Id }
            };

            context.ProjectTasks.AddRange(tasks);
            await context.SaveChangesAsync();
        }
    }
}