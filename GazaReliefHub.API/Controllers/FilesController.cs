using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;

        public FilesController(IFileService fileService, IUnitOfWork unitOfWork)
        {
            _fileService = fileService;
            _unitOfWork = unitOfWork;
        }

        // رفع صورة موظف
        [HttpPost("employee/{id:guid}/profile-image")]
        public async Task<ActionResult<ApiResponse<object>>> UploadProfileImage(
            Guid id, IFormFile file)
        {
            try
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(id)
                    ?? throw new KeyNotFoundException("الموظف غير موجود");

                // حذف الصورة القديمة لو موجودة
                if (!string.IsNullOrEmpty(employee.ProfileImagePath))
                    await _fileService.DeleteFileAsync(employee.ProfileImagePath);

                var path = await _fileService.UploadProfileImageAsync(file, id);

                // تحديث مسار الصورة في قاعدة البيانات
                employee.ProfileImagePath = path;
                employee.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Employees.Update(employee);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.Ok(
                    new { path }, "تم رفع الصورة بنجاح"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // رفع CV موظف
        [HttpPost("employee/{id:guid}/cv")]
        public async Task<ActionResult<ApiResponse<object>>> UploadCv(
            Guid id, IFormFile file)
        {
            try
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(id)
                    ?? throw new KeyNotFoundException("الموظف غير موجود");

                // حذف الـ CV القديم لو موجود
                if (!string.IsNullOrEmpty(employee.CvFilePath))
                    await _fileService.DeleteFileAsync(employee.CvFilePath);

                var path = await _fileService.UploadCvAsync(file, id);

                employee.CvFilePath = path;
                employee.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Employees.Update(employee);
                await _unitOfWork.SaveChangesAsync();

                return Ok(ApiResponse<object>.Ok(
                    new { path }, "تم رفع الـ CV بنجاح"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}