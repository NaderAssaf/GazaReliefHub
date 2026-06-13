using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Domain.Enums;
using GazaReliefHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GazaReliefHub.API.Extensions
{
    public static class SeedDataExtension
    {
        public static async Task SeedSuperAdminAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // تحقق إذا SuperAdmin موجود مسبقاً
            var exists = await context.Users
                .AnyAsync(x => x.Role == UserRole.SuperAdmin);

            if (exists) return;

            // إنشاء SuperAdmin الأول
            var superAdmin = new User
            {
                FullName = "مدير النظام",
                NationalId = "000000001",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@1234"),
                PhoneNumber = "0000000000",
                Role = UserRole.SuperAdmin,
                IsActive = true
            };

            await context.Users.AddAsync(superAdmin);
            await context.SaveChangesAsync();

            Console.WriteLine("✅ تم إنشاء SuperAdmin بنجاح");
        }
    }
}