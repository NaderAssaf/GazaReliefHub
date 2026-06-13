using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GazaReliefHub.Infrastructure.Repositories
{
    public class InventoryRepository : GenericRepository<InventoryItem>, IInventoryRepository
    {
        public InventoryRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync()
            => await _dbSet
                .Where(x => x.Quantity <= x.MinimumQuantity)
                .OrderBy(x => x.Quantity)
                .ToListAsync();

        public async Task<IEnumerable<InventoryItem>> GetExpiringItemsAsync(int daysThreshold = 30)
        {
            var thresholdDate = DateTime.UtcNow.AddDays(daysThreshold);
            return await _dbSet
                .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value <= thresholdDate)
                .OrderBy(x => x.ExpiryDate)
                .ToListAsync();
        }

        public async Task UpdateQuantityAsync(Guid itemId, decimal quantityToDeduct)
        {
            var item = await _dbSet.FirstOrDefaultAsync(x => x.Id == itemId)
                ?? throw new KeyNotFoundException("الصنف غير موجود في المخزن");

            if (item.Quantity < quantityToDeduct)
                throw new InvalidOperationException(
                    $"الكمية المتوفرة {item.Quantity} أقل من الكمية المطلوبة {quantityToDeduct}");

            item.Quantity -= quantityToDeduct;
            item.UpdatedAt = DateTime.UtcNow;
            _dbSet.Update(item);
        }
    }
}