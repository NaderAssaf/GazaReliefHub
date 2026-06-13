using GazaReliefHub.Application.DTOs.AidRequest;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AidRequestsController : ControllerBase
    {
        private readonly IAidRequestService _aidRequestService;

        public AidRequestsController(IAidRequestService aidRequestService)
        {
            _aidRequestService = aidRequestService;
        }

        // العائلة تقدم طلب
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AidRequestResponseDto>>> Create(
            [FromBody] CreateAidRequestDto dto)
        {
            try
            {
                var result = await _aidRequestService.CreateAsync(dto);
                return Ok(ApiResponse<AidRequestResponseDto>.Created(
                    result, "تم تقديم الطلب بنجاح"));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<AidRequestResponseDto>.Fail(ex.Message));
            }
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<AidRequestResponseDto>>> GetById(Guid id)
        {
            var result = await _aidRequestService.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<AidRequestResponseDto>.Fail("الطلب غير موجود"));
            return Ok(ApiResponse<AidRequestResponseDto>.Ok(result));
        }

        // جلب الطلبات حسب الحالة
        [HttpGet("by-status/{status}")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> GetByStatus(
            RequestStatus status,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageSize > 50) pageSize = 50;
            var result = await _aidRequestService.GetByStatusAsync(
                status, pageNumber, pageSize);
            return Ok(ApiResponse<object>.Ok(result));
        }

        // طلبات عائلة معينة
        [HttpGet("family/{familyId:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<object>>> GetByFamily(Guid familyId)
        {
            var result = await _aidRequestService.GetByFamilyIdAsync(familyId);
            return Ok(ApiResponse<object>.Ok(result));
        }

        // الموظف يوافق على الطلب
        [HttpPatch("{id:guid}/approve")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Approve(Guid id)
        {
            try
            {
                var userId = Guid.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                await _aidRequestService.ApproveAsync(id, userId);
                return Ok(ApiResponse<object>.Ok(null, "تم الموافقة على الطلب"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // الموظف يرفض الطلب
        [HttpPatch("{id:guid}/reject")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Reject(
            Guid id, [FromBody] RejectRequestDto dto)
        {
            try
            {
                var userId = Guid.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                await _aidRequestService.RejectAsync(id, dto.Reason, userId);
                return Ok(ApiResponse<object>.Ok(null, "تم رفض الطلب"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // إحصائيات الداشبورد
        [HttpGet("dashboard")]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetDashboard()
        {
            var result = await _aidRequestService.GetDashboardStatsAsync();
            return Ok(ApiResponse<DashboardStatsDto>.Ok(result));
        }
    }

    public class RejectRequestDto
    {
        public string Reason { get; set; } = string.Empty;
    }
}