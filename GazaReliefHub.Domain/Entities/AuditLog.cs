namespace GazaReliefHub.Domain.Entities
{
    public class AuditLog : BaseEntity
    {

        public Guid? UserId { get; set; }          // من قام بالعملية

        public string UserName { get; set; } = string.Empty; // اسمه

        public string Action { get; set; } = string.Empty;   // ماذا فعل (Create/Update/Delete)

        public string EntityName { get; set; } = string.Empty; // على أي جدول

        public string? EntityId { get; set; }      // ID السجل المتأثر

        public string? OldValues { get; set; }     // القيم قبل التعديل (JSON)

        public string? NewValues { get; set; }     // القيم بعد التعديل (JSON)

        public string? IpAddress { get; set; }     // IP المستخدم

    }
}