using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Domain.Entities
{
    public class Volunteer : BaseEntity
    {
        // البيانات الشخصية
        public string FullName { get; set; } = string.Empty; // الاسم الكامل

        public string NationalId { get; set; } = string.Empty; // رقم الهوية - 9 أرقام

        public string PhoneNumber { get; set; } = string.Empty; // رقم الهاتف

        public Gender Gender { get; set; } // الجنس

        public string Address { get; set; } = string.Empty; // العنوان السكني

        // بيانات التطوع
        public string PreferredArea { get; set; } = string.Empty; // المنطقة المفضلة للعمل فيها

        public string? Skills { get; set; } // مهاراته (مثال: قيادة سيارة، إسعافات أولية)

        public bool IsAvailable { get; set; } = true; // هل هو متاح حالياً للعمل

        public bool IsApproved { get; set; } = false; // هل وافقت المؤسسة على تطوعه

        public int TotalDistributions { get; set; } = 0; // إجمالي عمليات التوزيع التي نفّذها

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow; // تاريخ تسجيله كمتطوع

        public string? Notes { get; set; } // ملاحظات الإدارة عليه

        // العلاقات
        public ICollection<Distribution> Distributions { get; set; } = new List<Distribution>(); // كل التوزيعات التي نفّذها
    }
}