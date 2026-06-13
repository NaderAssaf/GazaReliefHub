using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Domain.Entities
{
    public class Family : BaseEntity
    {
        public string FamilyHeadName { get; set; } = string.Empty; // اسم رب العائلة

        public string NationalId { get; set; } = string.Empty; // رقم هوية رب العائلة - 9 أرقام - لا يتكرر

        public string PinCode { get; set; } = string.Empty; // كلمة سر 4 أرقام - العائلة تستخدمها لتسجيل الدخول وتحديث بياناتها

        public string PhoneNumber { get; set; } = string.Empty; // رقم التواصل

        public string Governorate { get; set; } = string.Empty; // المحافظة (غزة / رفح / خانيونس / الشمال / الوسطى)

        public string Area { get; set; } = string.Empty; // المنطقة أو الحي داخل المحافظة

        public string? Camp { get; set; } // اسم المخيم - null لو مش ساكنين في مخيم

        public int MembersCount { get; set; } // عدد أفراد العائلة - يُحسب تلقائياً من FamilyMembers

        public SpecialCase SpecialCase { get; set; } = SpecialCase.None; // الحالة الخاصة للعائلة

        public string? SpecialCaseDetails { get; set; } // تفاصيل إضافية عن الحالة الخاصة بالعربي

        public bool IsVerified { get; set; } = false; // هل تم التحقق من العائلة من قبل موظف في المؤسسة

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow; // تاريخ التسجيل

        // العلاقات
        public ICollection<FamilyMember> Members { get; set; } = new List<FamilyMember>(); // أفراد العائلة
        public ICollection<AidRequest> AidRequests { get; set; } = new List<AidRequest>(); // طلبات المساعدة
        public ICollection<Distribution> Distributions { get; set; } = new List<Distribution>(); // عمليات الاستلام
    }
}