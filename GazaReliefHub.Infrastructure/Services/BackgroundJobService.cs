using GazaReliefHub.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace GazaReliefHub.Infrastructure.Services
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        private readonly ILogger<BackgroundJobService> _logger;

        public BackgroundJobService(
            IUnitOfWork unitOfWork,
            INotificationService notificationService,
            ILogger<BackgroundJobService> logger)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task CleanExpiredRefreshTokensAsync()
        {
            _logger.LogInformation("بدء تنظيف Refresh Tokens المنتهية...");

            var expiredTokens = await _unitOfWork.RefreshTokens.GetAllAsync(
                x => x.ExpiresAt < DateTime.UtcNow || x.IsUsed || x.IsRevoked);

            if (!expiredTokens.Any())
            {
                _logger.LogInformation("لا توجد توكنات منتهية");
                return;
            }

            _unitOfWork.RefreshTokens.DeleteRange(expiredTokens);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "تم حذف {Count} توكن منتهي", expiredTokens.Count());
        }

        public async Task CheckLowStockAndNotifyAsync()
        {
            _logger.LogInformation("فحص مستوى المخزون...");

            var lowStockItems = await _unitOfWork.Inventory.GetLowStockItemsAsync();

            if (!lowStockItems.Any()) return;

            // جلب كل المديرين والـ SuperAdmins
            var managers = await _unitOfWork.Users.GetAllAsync(
                x => x.IsActive && (
                    x.Role == Domain.Enums.UserRole.Manager ||
                    x.Role == Domain.Enums.UserRole.SuperAdmin));

            foreach (var manager in managers)
            {
                var itemNames = string.Join("، ",
                    lowStockItems.Select(i => $"{i.Name} ({i.Quantity} {i.Unit})"));

                await _notificationService.SendToUserAsync(
                    manager.Id,
                    "⚠️ تنبيه مخزون",
                    $"الأصناف التالية نزلت تحت الحد الأدنى: {itemNames}");
            }

            _logger.LogInformation(
                "تم إرسال تنبيه المخزون - {Count} صنف", lowStockItems.Count());
        }

        public async Task CheckExpiringItemsAndNotifyAsync()
        {
            _logger.LogInformation("فحص تواريخ الصلاحية...");

            // الأصناف التي ستنتهي خلال 7 أيام
            var expiringItems = await _unitOfWork.Inventory
                .GetExpiringItemsAsync(daysThreshold: 7);

            if (!expiringItems.Any()) return;

            var managers = await _unitOfWork.Users.GetAllAsync(
                x => x.IsActive && (
                    x.Role == Domain.Enums.UserRole.Manager ||
                    x.Role == Domain.Enums.UserRole.SuperAdmin));

            foreach (var manager in managers)
            {
                var itemNames = string.Join("، ",
                    expiringItems.Select(i =>
                        $"{i.Name} (تنتهي: {i.ExpiryDate:yyyy-MM-dd})"));

                await _notificationService.SendToUserAsync(
                    manager.Id,
                    "⚠️ تنبيه انتهاء صلاحية",
                    $"الأصناف التالية ستنتهي صلاحيتها قريباً: {itemNames}");
            }

            _logger.LogInformation(
                "تم إرسال تنبيه الصلاحية - {Count} صنف", expiringItems.Count());
        }

        public async Task SendDailyReportAsync()
        {
            _logger.LogInformation("إعداد التقرير اليومي...");

            var today = DateTime.UtcNow.Date;

            // إحصائيات اليوم
            var todayRequests = await _unitOfWork.AidRequests.CountAsync(
                x => x.RequestedAt.Date == today);

            var todayDistributions = await _unitOfWork.Distributions.CountAsync(
                x => x.DistributedAt.Date == today);

            var pendingRequests = await _unitOfWork.AidRequests.CountAsync(
                x => x.Status == Domain.Enums.RequestStatus.Pending);

            var totalFamilies = await _unitOfWork.Families.CountAsync();

            var message =
                $"📊 تقرير يوم {today:yyyy-MM-dd}\n" +
                $"• طلبات اليوم: {todayRequests}\n" +
                $"• توزيعات اليوم: {todayDistributions}\n" +
                $"• طلبات معلقة: {pendingRequests}\n" +
                $"• إجمالي العائلات: {totalFamilies}";

            // إرسال للمديرين والـ SuperAdmins
            var managers = await _unitOfWork.Users.GetAllAsync(
                x => x.IsActive && (
                    x.Role == Domain.Enums.UserRole.Manager ||
                    x.Role == Domain.Enums.UserRole.SuperAdmin));

            foreach (var manager in managers)
            {
                await _notificationService.SendToUserAsync(
                    manager.Id,
                    "📊 التقرير اليومي",
                    message);
            }

            _logger.LogInformation("تم إرسال التقرير اليومي");
        }
    }
}