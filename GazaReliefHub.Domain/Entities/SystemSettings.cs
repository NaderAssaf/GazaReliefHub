namespace GazaReliefHub.Domain.Entities
{
    public class SystemSettings : BaseEntity
    {
        public string Key { get; set; } = string.Empty; // مفتاح الإعداد بالإنجليزي (مثال: MaxMonthlyAid)

        public string Value { get; set; } = string.Empty; // قيمة الإعداد (مثال: 1)

        public string Description { get; set; } = string.Empty; // شرح الإعداد بالعربي للأدمن

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; // تاريخ آخر تعديل على الإعداد

        public Guid? UpdatedByUserId { get; set; } // FK - من غيّر هذا الإعداد آخر مرة
    }
}