namespace GazaReliefHub.Application.Interfaces
{
    public interface INotificationService
    {
        // إرسال إشعار لمستخدم محدد
        Task SendToUserAsync(Guid userId, string title, string message);

        // إرسال إشعار لكل الموظفين
        Task SendToRoleAsync(string role, string title, string message);

        // إرسال إشعار لكل المتصلين
        Task SendToAllAsync(string title, string message);
    }
}