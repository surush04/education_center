using System.Text;
using EducationCenter.Application.Interfaces;
using EducationCenter.Application.Services;
using EducationCenter.Infrastructure.Persistence;
using EducationCenter.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace EducationCenter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=educationcenter.db";

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<DbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddHttpContextAccessor();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IFinanceService, FinanceService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IGroupStudentService, GroupStudentService>();
        services.AddScoped<IGroupJournalService, GroupJournalService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<ILeadService, LeadService>();
        services.AddScoped<IOwnerService, OwnerService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IWebsiteService, WebsiteService>();

        var jwtKey = configuration["Jwt:Key"] ?? "EducationCenterDevSecretKey2026MustBeLongEnough!";
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });
        services.AddAuthorization();

        return services;
    }
}
