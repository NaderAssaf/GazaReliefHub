using GazaReliefHub.Domain.Enums;
using System.Security.AccessControl;

namespace GazaReliefHub.Domain.Entities
{
    public class AidRequest : BaseEntity
    {
        public Guid FamilyId { get; set; } // FK - أي عائلة قدمت الطلب

        public AidType AidType { get; set; } // نوع المساعدة المطلوبة

        public string? Notes { get; set; } // ملاحظات العائلة على الطلب

        public RequestStatus Status { get; set; } = RequestStatus.Pending; // حالة الطلب - يبدأ بانتظار المراجعة

        public string? RejectionReason { get; set; } // سبب الرفض - يُملأ فقط لو Status = Rejected

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow; // تاريخ تقديم الطلب

        public DateTime? ProcessedAt { get; set; } // تاريخ معالجة الطلب - null لو لسه ما اتعالج

        public Guid? ProcessedByUserId { get; set; } // FK - من الموظفين أو المتطوعين قام بالمعالجة

        public string MonthYear { get; set; } = DateTime.UtcNow.ToString("MMyyyy"); // مثال: "062025" - لمنع الطلب المكرر في نفس الشهر

        // العلاقات
        public Family Family { get; set; } = null!; // العائلة صاحبة الطلب
        public User? ProcessedBy { get; set; } // الموظف/المتطوع اللي عالج الطلب
        public Distribution? Distribution { get; set; } // عملية التوزيع المرتبطة بالطلب
    }
}