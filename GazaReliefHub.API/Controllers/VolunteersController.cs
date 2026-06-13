using GazaReliefHub.Application.DTOs.Volunteer;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VolunteersController : ControllerBase
    {
        private readonly IVolunteerService _volunteerService;

        public VolunteersController(IVolunteerService volunteerService)
        {
            _volunteerService = volunteerService;
        }

        // الكل يقدر يسجل كمتطوع
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<VolunteerResponseDto>>> Register(
            [FromBody] CreateVolunteerDto dto)
        {
            try
            {
                var result = await _volunteerService.RegisterAsync(dto);
                return Ok(ApiResponse<VolunteerResponseDto>.Created(
                    result, "تم تسجيل طلب التطوع بنجاح - بانتظار موافقة المؤسسة"));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<VolunteerResponseDto>.Fail(ex.Message));
            }
        }

        [HttpGet]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] string? searchTerm,
            [FromQuery] string? area,
            [FromQuery] bool? isAvailable,
            [FromQuery] bool? isApproved,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageSize > 50) pageSize = 50;
            var result = await _volunteerService.SearchAsync(
                searchTerm, area, isAvailable, isApproved, pageNumber, pageSize);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<VolunteerResponseDto>>> GetById(Guid id)
        {
            var result = await _volunteerService.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<VolunteerResponseDto>.Fail("المتطوع غير موجود"));
            return Ok(ApiResponse<VolunteerResponseDto>.Ok(result));
        }

        // الموظف يوافق على المتطوع
        [HttpPatch("{id:guid}/approve")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Approve(Guid id)
        {
            try
            {
                await _volunteerService.ApproveAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم قبول المتطوع بنجاح"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // المتطوع يغير توفره
        [HttpPatch("{id:guid}/toggle-availability")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> ToggleAvailability(Guid id)
        {
            try
            {
                await _volunteerService.ToggleAvailabilityAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم تغيير حالة التوفر"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
        {
            try
            {
                await _volunteerService.DeleteAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم حذف المتطوع"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}