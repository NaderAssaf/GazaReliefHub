using GazaReliefHub.Domain.Enums;
using System.Security.AccessControl;

namespace GazaReliefHub.Domain.Entities
{
    public class Distribution : BaseEntity
    {
        public Guid AidRequestId { get; set; } // FK - مرتبط بطلب مساعدة معين

        public Guid FamilyId { get; set; } // FK - أي عائلة استلمت المساعدة

        public Guid VolunteerId { get; set; } // FK - أي متطوع أو موظف نفّذ التوزيع

        public AidType AidType { get; set; } // نوع المساعدة الفعلي الموزع - قد يختلف عن المطلوب حسب التوفر

        public decimal Quantity { get; set; } // الكمية الموزعة

        public string Unit { get; set; } = string.Empty; // وحدة القياس (كيلو / قطعة / لتر / وجبة)

        public DateTime DistributedAt { get; set; } = DateTime.UtcNow; // تاريخ ووقت التوزيع الفعلي

        public string? Notes { get; set; } // ملاحظات المتطوع على عملية التوزيع

        // العلاقات
        public AidRequest AidRequest { get; set; } = null!; // الطلب المرتبط
        public Family Family { get; set; } = null!; // العائلة المستفيدة
        public Volunteer Volunteer { get; set; } = null!; // المتطوع المنفذ
    }
}