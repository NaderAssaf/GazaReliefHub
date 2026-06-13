using GazaReliefHub.Domain.Enums;
using System.Security.AccessControl;

namespace GazaReliefHub.Domain.Entities
{
    public class InventoryItem : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // اسم الصنف بالعربي (مثال: طحين / بطانية / دواء ضغط)

        public InventoryCategory Category { get; set; } // تصنيف الصنف

        public AidType AidType { get; set; } // نوع المساعدة المرتبط - لربطه بالطلبات

        public decimal Quantity { get; set; } // الكمية المتوفرة حالياً في المخزن

        public string Unit { get; set; } = string.Empty; // وحدة القياس (كيلو / قطعة / لتر)

        public decimal MinimumQuantity { get; set; } // حد التنبيه - لو نزلت الكمية تحته يطلع تحذير للأدمن

        public DateTime? ExpiryDate { get; set; } // تاريخ انتهاء الصلاحية - null للأشياء اللي ما تنتهي

        public string? Supplier { get; set; } // اسم المورد أو الجهة المانحة
    }
}