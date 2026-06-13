using FluentValidation;
using FluentValidation.AspNetCore;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Application.Services;
using GazaReliefHub.Application.Validators;
using GazaReliefHub.Infrastructure.Data;
using GazaReliefHub.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Hangfire;
using Hangfire.SqlServer;


namespace GazaReliefHub.Infrastructure.Extensions
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ===== قاعدة البيانات =====
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly("GazaReliefHub.Infrastructure")));

            // ===== JWT Settings =====
            services.Configure<JwtSettings>(
                configuration.GetSection("JwtSettings"));

            // ===== JWT Authentication =====
            var jwtSettings = configuration
                .GetSection("JwtSettings")
                .Get<JwtSettings>()!;

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero // بدون تسامح في الوقت
                };
            });
            // ===== CORS =====
            services.AddCors(options =>
            {
                options.AddPolicy("GazaReliefPolicy", policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:3000",   // React dev
                            "http://localhost:5173"    // Vite dev
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
            // ===== Hangfire =====
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(
                    configuration.GetConnectionString("DefaultConnection"),
                    new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                        QueuePollInterval = TimeSpan.Zero,
                        UseRecommendedIsolationLevel = true,
                        DisableGlobalLocks = true
                    }));

            services.AddHangfireServer();

            // ===== Background Jobs =====
            services.AddScoped<IBackgroundJobService, BackgroundJobService>();
            // ===== Unit of Work =====
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ===== Services =====
            services.AddScoped<IFamilyService, FamilyService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IVolunteerService, VolunteerService>();
            services.AddScoped<IAidRequestService, AidRequestService>();
            services.AddScoped<IDistributionService, DistributionService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddHttpContextAccessor();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<IFileService, FileService>();
            services.AddSignalR();
            services.AddScoped<INotificationService, NotificationService>();
            // ===== FluentValidation =====
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<CreateFamilyValidator>();

            return services;
        }
    }
}