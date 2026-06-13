namespace GazaReliefHub.Application.Interfaces
{
    public interface IBackgroundJobService
    {
        // تنظيف Refresh Tokens المنتهية - يشتغل يومياً
        Task CleanExpiredRefreshTokensAsync();

        // تنبيه الأدمن لو المخزون نزل تحت الحد
        Task CheckLowStockAndNotifyAsync();

        // تنبيه الأدمن بالأصناف قاربت تنتهي صلاحيتها
        Task CheckExpiringItemsAndNotifyAsync();

        // إحصائيات يومية - تُرسل للمدير كل صباح
        Task SendDailyReportAsync();
    }
}