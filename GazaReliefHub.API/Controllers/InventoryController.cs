using GazaReliefHub.Application.DTOs.Inventory;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Employee,Manager,SuperAdmin")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpPost]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<InventoryItemResponseDto>>> Create(
            [FromBody] CreateInventoryItemDto dto)
        {
            var result = await _inventoryService.CreateAsync(dto);
            return Ok(ApiResponse<InventoryItemResponseDto>.Created(
                result, "تم إضافة الصنف للمخزن"));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageSize > 50) pageSize = 50;
            var result = await _inventoryService.GetAllAsync(pageNumber, pageSize);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<InventoryItemResponseDto>>> GetById(Guid id)
        {
            var result = await _inventoryService.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<InventoryItemResponseDto>.Fail("الصنف غير موجود"));
            return Ok(ApiResponse<InventoryItemResponseDto>.Ok(result));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<InventoryItemResponseDto>>> Update(
            Guid id, [FromBody] UpdateInventoryItemDto dto)
        {
            try
            {
                var result = await _inventoryService.UpdateAsync(id, dto);
                return Ok(ApiResponse<InventoryItemResponseDto>.Ok(
                    result, "تم تحديث المخزون"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<InventoryItemResponseDto>.Fail(ex.Message));
            }
        }

        // الأصناف تحت حد التنبيه
        [HttpGet("low-stock")]
        public async Task<ActionResult<ApiResponse<object>>> GetLowStock()
        {
            var result = await _inventoryService.GetLowStockAsync();
            return Ok(ApiResponse<object>.Ok(result));
        }

        // الأصناف قاربت تنتهي صلاحيتها
        [HttpGet("expiring")]
        public async Task<ActionResult<ApiResponse<object>>> GetExpiring(
            [FromQuery] int days = 30)
        {
            var result = await _inventoryService.GetExpiringAsync(days);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
        {
            try
            {
                await _inventoryService.DeleteAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم حذف الصنف"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}