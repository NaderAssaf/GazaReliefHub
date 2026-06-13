using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Inventory
{
    public class CreateInventoryItemDto
    {
        public string Name { get; set; } = string.Empty;
        public InventoryCategory Category { get; set; }
        public AidType AidType { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal MinimumQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Supplier { get; set; }
    }

    public class UpdateInventoryItemDto
    {
        public decimal Quantity { get; set; }
        public decimal MinimumQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Supplier { get; set; }
    }

    public class InventoryItemResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public InventoryCategory Category { get; set; }
        public AidType AidType { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal MinimumQuantity { get; set; }
        public bool IsLowStock => Quantity <= MinimumQuantity; // تنبيه تلقائي
        public DateTime? ExpiryDate { get; set; }
        public string? Supplier { get; set; }
    }
}