using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Domain.Entities
{
    public class FamilyMember : BaseEntity
    {
        public Guid FamilyId { get; set; } // FK - ينتمي لأي عائلة

        public string FullName { get; set; } = string.Empty; // الاسم الكامل للفرد

        public string NationalId { get; set; } = string.Empty; // رقم الهوية - 9 أرقام - لا يتكرر في كل النظام

        public DateTime DateOfBirth { get; set; } // تاريخ الميلاد

        public Gender Gender { get; set; } // الجنس

        public bool IsHeadOfFamily { get; set; } = false; // هل هو رب العائلة

        public SpecialCase SpecialCase { get; set; } = SpecialCase.None; // حالة خاصة خاصة بهذا الفرد تحديداً

        public string? SpecialCaseDetails { get; set; } // تفاصيل الحالة الخاصة للفرد

        // العلاقات
        public Family Family { get; set; } = null!; // العائلة التي ينتمي إليها
    }
}