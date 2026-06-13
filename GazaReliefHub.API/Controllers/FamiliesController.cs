using GazaReliefHub.Application.DTOs.Family;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FamiliesController : ControllerBase
    {
        private readonly IFamilyService _familyService;

        public FamiliesController(IFamilyService familyService)
        {
            _familyService = familyService;
        }

        // الكل يقدر يسجل عائلة - بدون توكن
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<FamilyResponseDto>>> Register(
            [FromBody] CreateFamilyDto dto)
        {
            try
            {
                var result = await _familyService.RegisterAsync(dto);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    ApiResponse<FamilyResponseDto>.Created(result, "تم تسجيل العائلة بنجاح"));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<FamilyResponseDto>.Fail(ex.Message));
            }
        }

        // الكل يقدر يدخل - بدون توكن
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<FamilyResponseDto>>> Login(
            [FromBody] FamilyLoginDto dto)
        {
            try
            {
                var result = await _familyService.LoginAsync(dto);
                return Ok(ApiResponse<FamilyResponseDto>.Ok(result, "تم تسجيل الدخول بنجاح"));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ApiResponse<FamilyResponseDto>.Fail(ex.Message));
            }
        }

        // موظف + مدير + سوبر أدمن
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<FamilyResponseDto>>> GetById(Guid id)
        {
            var result = await _familyService.GetByIdAsync(id);

            if (result == null)
                return NotFound(ApiResponse<FamilyResponseDto>.Fail("العائلة غير موجودة"));

            return Ok(ApiResponse<FamilyResponseDto>.Ok(result));
        }

        // موظف + مدير + سوبر أدمن
        [HttpGet]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] string? searchTerm,
            [FromQuery] string? governorate,
            [FromQuery] string? area,
            [FromQuery] bool? isVerified,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageSize > 50) pageSize = 50;

            var result = await _familyService.SearchAsync(
                searchTerm, governorate, area, isVerified, pageNumber, pageSize);

            return Ok(ApiResponse<object>.Ok(result));
        }

        // العائلة نفسها تعدّل بياناتها - بدون توكن
        [HttpPut("{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<FamilyResponseDto>>> Update(
            Guid id, [FromBody] UpdateFamilyDto dto)
        {
            try
            {
                var result = await _familyService.UpdateAsync(id, dto);
                return Ok(ApiResponse<FamilyResponseDto>.Ok(result, "تم تحديث البيانات بنجاح"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<FamilyResponseDto>.Fail(ex.Message));
            }
        }

        // موظف + مدير + سوبر أدمن
        [HttpPatch("{id:guid}/verify")]
        [Authorize(Roles = "Employee,Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Verify(Guid id)
        {
            try
            {
                await _familyService.VerifyFamilyAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم التحقق من العائلة بنجاح"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // مدير + سوبر أدمن فقط
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
        {
            try
            {
                await _familyService.DeleteAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم حذف العائلة بنجاح"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}