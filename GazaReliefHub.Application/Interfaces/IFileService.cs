using Microsoft.AspNetCore.Http;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IFileService
    {
        // رفع صورة الموظف
        Task<string> UploadProfileImageAsync(IFormFile file, Guid employeeId);

        // رفع ملف CV
        Task<string> UploadCvAsync(IFormFile file, Guid employeeId);

        // حذف ملف
        Task DeleteFileAsync(string filePath);

        // التحقق من نوع الملف
        bool IsValidImage(IFormFile file);
        bool IsValidDocument(IFormFile file);
    }
}