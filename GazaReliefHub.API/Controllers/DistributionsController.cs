using GazaReliefHub.Application.DTOs.Distribution;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Employee,Manager,SuperAdmin")]
    public class DistributionsController : ControllerBase
    {
        private readonly IDistributionService _distributionService;

        public DistributionsController(IDistributionService distributionService)
        {
            _distributionService = distributionService;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<DistributionResponseDto>>> Create(
            [FromBody] CreateDistributionDto dto)
        {
            try
            {
                var result = await _distributionService.CreateAsync(dto);
                return Ok(ApiResponse<DistributionResponseDto>.Created(
                    result, "تم تسجيل التوزيع بنجاح"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<DistributionResponseDto>.Fail(ex.Message));
            }
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageSize > 50) pageSize = 50;
            var result = await _distributionService.GetAllAsync(pageNumber, pageSize);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpGet("family/{familyId:guid}")]
        public async Task<ActionResult<ApiResponse<object>>> GetByFamily(Guid familyId)
        {
            var result = await _distributionService.GetByFamilyIdAsync(familyId);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpGet("volunteer/{volunteerId:guid}")]
        public async Task<ActionResult<ApiResponse<object>>> GetByVolunteer(Guid volunteerId)
        {
            var result = await _distributionService.GetByVolunteerIdAsync(volunteerId);
            return Ok(ApiResponse<object>.Ok(result));
        }
    }
}