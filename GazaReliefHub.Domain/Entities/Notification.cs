using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid UserId { get; set; } // FK - لمن هذا الإشعار

        public string Title { get; set; } = string.Empty; // عنوان الإشعار بالعربي

        public string Message { get; set; } = string.Empty; // نص الإشعار التفصيلي

        public NotificationType Type { get; set; } = NotificationType.Info; // نوع الإشعار - يحدد اللون في الواجهة

        public bool IsRead { get; set; } = false; // هل قرأه المستخدم - يختفي من الإشعارات غير المقروءة

        public string? ActionUrl { get; set; } // رابط اختياري - لو الإشعار مرتبط بصفحة معينة

        // العلاقات
        public User User { get; set; } = null!; // المستخدم صاحب الإشعار
    }
}