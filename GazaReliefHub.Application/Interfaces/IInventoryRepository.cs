using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IInventoryRepository : IGenericRepository<InventoryItem>
    {
        // جلب الأصناف اللي نزلت تحت حد التنبيه
        Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync();

        // جلب الأصناف اللي قاربت تنتهي صلاحيتها
        Task<IEnumerable<InventoryItem>> GetExpiringItemsAsync(int daysThreshold = 30);

        // تحديث الكمية بعد كل توزيع
        Task UpdateQuantityAsync(Guid itemId, decimal quantityToDeduct);
    }
}