using GazaReliefHub.Application.DTOs.Employee;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // SuperAdmin فقط يضيف موظف
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> Create(
            [FromBody] CreateEmployeeDto dto)
        {
            try
            {
                var result = await _employeeService.CreateAsync(dto);
                return Ok(ApiResponse<EmployeeResponseDto>.Created(
                    result, "تم إضافة الموظف بنجاح"));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<EmployeeResponseDto>.Fail(ex.Message));
            }
        }

        // Manager + SuperAdmin يشوفون قائمة الموظفين
        [HttpGet]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] string? searchTerm,
            [FromQuery] string? department,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageSize > 50) pageSize = 50;
            var result = await _employeeService.GetAllAsync(
                searchTerm, department, pageNumber, pageSize);
            return Ok(ApiResponse<object>.Ok(result));
        }

        // بدون راتب - Manager + SuperAdmin
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Manager,SuperAdmin")]
        public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> GetById(Guid id)
        {
            var result = await _employeeService.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<EmployeeResponseDto>.Fail("الموظف غير موجود"));
            return Ok(ApiResponse<EmployeeResponseDto>.Ok(result));
        }

        // مع الراتب - SuperAdmin فقط
        [HttpGet("{id:guid}/full")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ApiResponse<EmployeeFullResponseDto>>> GetFullById(Guid id)
        {
            var result = await _employeeService.GetFullByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<EmployeeFullResponseDto>.Fail("الموظف غير موجود"));
            return Ok(ApiResponse<EmployeeFullResponseDto>.Ok(result));
        }

        // تعديل البيانات - SuperAdmin فقط
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ApiResponse<EmployeeResponseDto>>> Update(
            Guid id, [FromBody] UpdateEmployeeDto dto)
        {
            try
            {
                var result = await _employeeService.UpdateAsync(id, dto);
                return Ok(ApiResponse<EmployeeResponseDto>.Ok(
                    result, "تم تحديث بيانات الموظف"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<EmployeeResponseDto>.Fail(ex.Message));
            }
        }

        // تعديل الراتب - SuperAdmin فقط
        [HttpPatch("{id:guid}/salary")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> UpdateSalary(
            Guid id, [FromBody] UpdateSalaryDto dto)
        {
            try
            {
                await _employeeService.UpdateSalaryAsync(id, dto);
                return Ok(ApiResponse<object>.Ok(null, "تم تحديث الراتب"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // تفعيل / تعطيل الحساب - SuperAdmin فقط
        [HttpPatch("{id:guid}/toggle-active")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> ToggleActive(Guid id)
        {
            try
            {
                await _employeeService.ToggleActiveAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم تغيير حالة الحساب"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // حذف - SuperAdmin فقط
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
        {
            try
            {
                await _employeeService.DeleteAsync(id);
                return Ok(ApiResponse<object>.Ok(null, "تم حذف الموظف"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}