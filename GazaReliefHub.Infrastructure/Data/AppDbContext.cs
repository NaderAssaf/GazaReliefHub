using GazaReliefHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GazaReliefHub.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ===== الجداول =====
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<Family> Families { get; set; }
        public DbSet<FamilyMember> FamilyMembers { get; set; }
        public DbSet<AidRequest> AidRequests { get; set; }
        public DbSet<Distribution> Distributions { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<SystemSettings> SystemSettings { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Global Query Filters =====
            modelBuilder.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Employee>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Volunteer>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Family>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<FamilyMember>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<AidRequest>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Distribution>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<InventoryItem>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Notification>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<SystemSettings>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<RefreshToken>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<AuditLog>().HasQueryFilter(x => !x.IsDeleted);

            // ===== User =====
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(x => x.NationalId).IsUnique();
                entity.HasIndex(x => x.Role);          // بحث حسب الدور
                entity.HasIndex(x => x.IsActive);      // فلترة النشطين

                entity.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                entity.Property(x => x.NationalId).IsRequired().HasMaxLength(9);
                entity.Property(x => x.PasswordHash).IsRequired();
                entity.Property(x => x.PhoneNumber).HasMaxLength(15);

                entity.HasOne(x => x.Employee)
                      .WithOne(x => x.User)
                      .HasForeignKey<Employee>(x => x.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(x => x.Notifications)
                      .WithOne(x => x.User)
                      .HasForeignKey(x => x.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Employee =====
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasIndex(x => x.Department);   // بحث حسب القسم
                entity.HasIndex(x => x.HireDate);     // ترتيب حسب التعيين

                entity.Property(x => x.JobTitle).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Department).HasMaxLength(100);
                entity.Property(x => x.Salary).HasColumnType("decimal(18,2)");
            });

            // ===== Volunteer =====
            modelBuilder.Entity<Volunteer>(entity =>
            {
                entity.HasIndex(x => x.NationalId).IsUnique();
                entity.HasIndex(x => x.IsApproved);        // فلترة المقبولين
                entity.HasIndex(x => x.IsAvailable);       // فلترة المتاحين
                entity.HasIndex(x => x.PreferredArea);     // بحث حسب المنطقة

                entity.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                entity.Property(x => x.NationalId).IsRequired().HasMaxLength(9);
                entity.Property(x => x.PhoneNumber).HasMaxLength(15);

                entity.HasMany(x => x.Distributions)
                      .WithOne(x => x.Volunteer)
                      .HasForeignKey(x => x.VolunteerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Family =====
            modelBuilder.Entity<Family>(entity =>
            {
                entity.HasIndex(x => x.NationalId).IsUnique();
                entity.HasIndex(x => x.Governorate);      // بحث حسب المحافظة
                entity.HasIndex(x => x.IsVerified);       // فلترة الموثّقين
                entity.HasIndex(x => x.RegisteredAt);     // ترتيب حسب التسجيل
                entity.HasIndex(x => x.SpecialCase);      // فلترة الحالات الخاصة

                // Index مركّب للبحث السريع
                modelBuilder.Entity<Family>()
                    .HasIndex(x => new { x.Governorate, x.IsVerified });

                entity.Property(x => x.FamilyHeadName).IsRequired().HasMaxLength(100);
                entity.Property(x => x.NationalId).IsRequired().HasMaxLength(9);
                entity.Property(x => x.PinCode).IsRequired().HasMaxLength(4);
                entity.Property(x => x.PhoneNumber).HasMaxLength(15);
                entity.Property(x => x.Governorate).IsRequired().HasMaxLength(50);
                entity.Property(x => x.Area).HasMaxLength(100);
                entity.Property(x => x.Camp).HasMaxLength(100);

                entity.HasMany(x => x.Members)
                      .WithOne(x => x.Family)
                      .HasForeignKey(x => x.FamilyId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(x => x.AidRequests)
                      .WithOne(x => x.Family)
                      .HasForeignKey(x => x.FamilyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.Distributions)
                      .WithOne(x => x.Family)
                      .HasForeignKey(x => x.FamilyId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== FamilyMember =====
            modelBuilder.Entity<FamilyMember>(entity =>
            {
                entity.HasIndex(x => x.NationalId).IsUnique();
                entity.HasIndex(x => x.FamilyId);         // جلب أفراد عائلة معينة
                entity.HasIndex(x => x.IsHeadOfFamily);   // إيجاد رب العائلة

                entity.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                entity.Property(x => x.NationalId).IsRequired().HasMaxLength(9);
            });

            // ===== AidRequest =====
            modelBuilder.Entity<AidRequest>(entity =>
            {
                // منع نفس العائلة من تقديم طلب مكرر
                entity.HasIndex(x => new { x.FamilyId, x.MonthYear, x.AidType }).IsUnique();

                entity.HasIndex(x => x.Status);           // فلترة حسب الحالة
                entity.HasIndex(x => x.FamilyId);         // طلبات عائلة معينة
                entity.HasIndex(x => x.RequestedAt);      // ترتيب حسب التاريخ
                entity.HasIndex(x => x.MonthYear);        // فلترة شهرية
                entity.HasIndex(x => x.AidType);          // فلترة حسب النوع

                // Index مركّب للداشبورد
                modelBuilder.Entity<AidRequest>()
                    .HasIndex(x => new { x.Status, x.RequestedAt });

                entity.Property(x => x.MonthYear).IsRequired().HasMaxLength(6);
                entity.Property(x => x.Notes).HasMaxLength(500);
                entity.Property(x => x.RejectionReason).HasMaxLength(500);

                entity.HasOne(x => x.Distribution)
                      .WithOne(x => x.AidRequest)
                      .HasForeignKey<Distribution>(x => x.AidRequestId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.ProcessedBy)
                      .WithMany()
                      .HasForeignKey(x => x.ProcessedByUserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ===== Distribution =====
            modelBuilder.Entity<Distribution>(entity =>
            {
                entity.HasIndex(x => x.FamilyId);         // توزيعات عائلة معينة
                entity.HasIndex(x => x.VolunteerId);      // توزيعات متطوع معين
                entity.HasIndex(x => x.DistributedAt);    // ترتيب حسب التاريخ
                entity.HasIndex(x => x.AidType);          // فلترة حسب النوع

                entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
                entity.Property(x => x.Unit).IsRequired().HasMaxLength(20);
                entity.Property(x => x.Notes).HasMaxLength(500);
            });

            // ===== InventoryItem =====
            modelBuilder.Entity<InventoryItem>(entity =>
            {
                entity.HasIndex(x => x.AidType);          // فلترة حسب النوع
                entity.HasIndex(x => x.Category);         // فلترة حسب التصنيف
                entity.HasIndex(x => x.ExpiryDate);       // تنبيهات الصلاحية
                entity.HasIndex(x => x.Quantity);         // تنبيهات المخزون

                entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
                entity.Property(x => x.MinimumQuantity).HasColumnType("decimal(18,2)");
                entity.Property(x => x.Unit).IsRequired().HasMaxLength(20);
                entity.Property(x => x.Supplier).HasMaxLength(100);
            });

            // ===== Notification =====
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasIndex(x => x.UserId);           // إشعارات مستخدم معين
                entity.HasIndex(x => x.IsRead);           // فلترة غير المقروءة
                entity.HasIndex(x => x.CreatedAt);        // ترتيب حسب التاريخ
            });

            // ===== RefreshToken =====
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasIndex(x => x.Token);            // بحث سريع بالتوكن
                entity.HasIndex(x => x.UserId);           // توكنات مستخدم معين
                entity.HasIndex(x => x.ExpiresAt);        // تنظيف المنتهية

                entity.HasOne(x => x.User)
                      .WithMany()
                      .HasForeignKey(x => x.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== SystemSettings =====
            modelBuilder.Entity<SystemSettings>(entity =>
            {
                entity.HasIndex(x => x.Key).IsUnique();
                entity.Property(x => x.Key).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Value).IsRequired().HasMaxLength(500);
                entity.Property(x => x.Description).HasMaxLength(500);
            });

            // ===== AuditLog =====
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasIndex(x => x.UserId);           // سجلات مستخدم معين
                entity.HasIndex(x => x.EntityName);       // سجلات جدول معين
                entity.HasIndex(x => x.CreatedAt);        // ترتيب حسب التاريخ
                entity.HasIndex(x => x.Action);           // فلترة حسب الإجراء

                entity.Property(x => x.Action).IsRequired().HasMaxLength(50);
                entity.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
                entity.Property(x => x.UserName).HasMaxLength(100);
                entity.Property(x => x.IpAddress).HasMaxLength(45);
            });
        }
    }
}