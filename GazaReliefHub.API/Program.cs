using AspNetCoreRateLimit;
using GazaReliefHub.API.Extensions;
using GazaReliefHub.API.Middleware;
using GazaReliefHub.Application.Hubs;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Infrastructure.Extensions;
using Hangfire;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30)
    .CreateLogger();

try
{
    Log.Information("بدء تشغيل Gaza Relief Hub API");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "أدخل: Bearer {token}"
        });
        c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // ===== Rate Limiting =====
    builder.Services.AddMemoryCache();
    builder.Services.Configure<IpRateLimitOptions>(
        builder.Configuration.GetSection("IpRateLimiting"));
    builder.Services.AddInMemoryRateLimiting();
    builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddDirectoryBrowser();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors("GazaReliefPolicy");

    // Rate Limiting قبل كل شيء
    app.UseIpRateLimiting();

    app.UseStaticFiles();
    app.UseSerilogRequestLogging();
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseAuthentication();
    app.UseAuthorization();

    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        IsReadOnlyFunc = (ctx) => false
    });

    using (var scope = app.Services.CreateScope())
    {
        var jobService = scope.ServiceProvider
            .GetRequiredService<IBackgroundJobService>();

        RecurringJob.AddOrUpdate(
            "clean-expired-tokens",
            () => jobService.CleanExpiredRefreshTokensAsync(),
            "0 3 * * *");

        RecurringJob.AddOrUpdate(
            "check-low-stock",
            () => jobService.CheckLowStockAndNotifyAsync(),
            "0 8 * * *");

        RecurringJob.AddOrUpdate(
            "check-expiring-items",
            () => jobService.CheckExpiringItemsAndNotifyAsync(),
            "30 8 * * *");

        RecurringJob.AddOrUpdate(
            "daily-report",
            () => jobService.SendDailyReportAsync(),
            "0 7 * * *");
    }

    app.MapHub<NotificationHub>("/hubs/notifications");
    await app.SeedSuperAdminAsync();
    app.MapControllers();
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "توقف التطبيق بشكل غير متوقع");
}
finally
{
    Log.CloseAndFlush();
}