using GazaReliefHub.Application.DTOs.Inventory;
using GazaReliefHub.Application.DTOs.Common;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IInventoryService
    {
        Task<InventoryItemResponseDto> CreateAsync(CreateInventoryItemDto dto);
        Task<InventoryItemResponseDto?> GetByIdAsync(Guid id);
        Task<PagedResponseDto<InventoryItemResponseDto>> GetAllAsync(
            int pageNumber = 1, int pageSize = 20);
        Task<InventoryItemResponseDto> UpdateAsync(Guid id, UpdateInventoryItemDto dto);
        Task<IEnumerable<InventoryItemResponseDto>> GetLowStockAsync();
        Task<IEnumerable<InventoryItemResponseDto>> GetExpiringAsync(int days = 30);
        Task DeleteAsync(Guid id);
    }
}