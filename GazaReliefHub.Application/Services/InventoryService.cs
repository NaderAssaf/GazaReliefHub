using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Inventory;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InventoryItemResponseDto> CreateAsync(CreateInventoryItemDto dto)
        {
            var item = new InventoryItem
            {
                Name = dto.Name,
                Category = dto.Category,
                AidType = dto.AidType,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
                MinimumQuantity = dto.MinimumQuantity,
                ExpiryDate = dto.ExpiryDate,
                Supplier = dto.Supplier
            };

            await _unitOfWork.Inventory.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(item);
        }

        public async Task<InventoryItemResponseDto?> GetByIdAsync(Guid id)
        {
            var item = await _unitOfWork.Inventory.GetByIdAsync(id);
            return item == null ? null : MapToDto(item);
        }

        public async Task<PagedResponseDto<InventoryItemResponseDto>> GetAllAsync(
            int pageNumber = 1, int pageSize = 20)
        {
            var (data, totalCount) = await _unitOfWork.Inventory
                .GetPagedAsync(pageNumber, pageSize);

            return new PagedResponseDto<InventoryItemResponseDto>
            {
                Data = data.Select(MapToDto),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<InventoryItemResponseDto> UpdateAsync(Guid id, UpdateInventoryItemDto dto)
        {
            var item = await _unitOfWork.Inventory.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الصنف غير موجود");

            item.Quantity = dto.Quantity;
            item.MinimumQuantity = dto.MinimumQuantity;
            item.ExpiryDate = dto.ExpiryDate;
            item.Supplier = dto.Supplier;
            item.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Inventory.Update(item);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(item);
        }

        public async Task<IEnumerable<InventoryItemResponseDto>> GetLowStockAsync()
        {
            var items = await _unitOfWork.Inventory.GetLowStockItemsAsync();
            return items.Select(MapToDto);
        }

        public async Task<IEnumerable<InventoryItemResponseDto>> GetExpiringAsync(int days = 30)
        {
            var items = await _unitOfWork.Inventory.GetExpiringItemsAsync(days);
            return items.Select(MapToDto);
        }

        public async Task DeleteAsync(Guid id)
        {
            var item = await _unitOfWork.Inventory.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الصنف غير موجود");

            _unitOfWork.Inventory.Delete(item);
            await _unitOfWork.SaveChangesAsync();
        }

        private static InventoryItemResponseDto MapToDto(InventoryItem i) => new()
        {
            Id = i.Id,
            Name = i.Name,
            Category = i.Category,
            AidType = i.AidType,
            Quantity = i.Quantity,
            Unit = i.Unit,
            MinimumQuantity = i.MinimumQuantity,
            ExpiryDate = i.ExpiryDate,
            Supplier = i.Supplier
        };
    }
}