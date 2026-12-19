using System.Text;
using ERPulseAI.WebApi.Data;
using ERPulseAI.WebApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı (SQL Server - EF Core)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Kimlik Doğrulama
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key tanımlı değil.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddSignalR();

// Uygulama servisleri
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IPermissionGuard, PermissionGuard>();
builder.Services.AddScoped<IEffortAndViolationService, EffortAndViolationService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IDataScopeResolver, DataScopeResolver>();
builder.Services.AddScoped<IRabbitMqPublisher, RabbitMqPublisher>();

// OpenAI + Karar Destek DI kayıtları
builder.Services.AddHttpClient<IOpenAiDecisionService, OpenAiDecisionService>();
builder.Services.AddScoped<IAiDecisionService, AiDecisionService>();

var app = builder.Build();

// Global 403 Yetki İstisnası Middleware'i
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (UnauthorizedAccessException ex)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            error = "Forbidden",
            message = string.IsNullOrWhiteSpace(ex.Message) ? "Bu işlem için yetkiniz yok." : ex.Message
        });
    }
});

app.UseDefaultFiles(); // wwwroot/index.html
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
// app.MapHub<AttendanceHub>("/hubs/attendance"); // kendi Hub adını yaz

// Kalıcı veritabanı migration + seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db);
}

app.Run();