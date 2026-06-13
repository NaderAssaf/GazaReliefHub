namespace GazaReliefHub.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid(); 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // تاريخ الإنشاء

        public DateTime? UpdatedAt { get; set; } // تاريخ آخر تعديل - null لو ما تعدّل

        public bool IsDeleted { get; set; } = false; // حذف ناعم - السجل ما يمسح من قاعدة البيانات
    }
}