using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace GazaReliefHub.Infrastructure.Services
{
    public class FileService : IFileService
    {
        private readonly string _uploadsPath;

        // أنواع الملفات المسموح بها
        private readonly string[] _allowedImages =
            { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly string[] _allowedDocuments =
            { ".pdf", ".doc", ".docx" };

        // الحد الأقصى للحجم
        private const long MaxImageSize = 2 * 1024 * 1024;    // 2 MB
        private const long MaxDocumentSize = 5 * 1024 * 1024; // 5 MB

        public FileService(IWebHostEnvironment environment)
        {
            _uploadsPath = Path.Combine(
                environment.WebRootPath ?? "wwwroot", "uploads");

            // إنشاء المجلدات لو ما موجودة
            Directory.CreateDirectory(Path.Combine(_uploadsPath, "profiles"));
            Directory.CreateDirectory(Path.Combine(_uploadsPath, "cvs"));
        }

        public async Task<string> UploadProfileImageAsync(
            IFormFile file, Guid employeeId)
        {
            if (!IsValidImage(file))
                throw new InvalidOperationException(
                    "نوع الصورة غير مسموح — يُقبل jpg, jpeg, png, webp فقط");

            if (file.Length > MaxImageSize)
                throw new InvalidOperationException(
                    "حجم الصورة يجب أن لا يتجاوز 2 ميغابايت");

            var extension = Path.GetExtension(file.FileName).ToLower();
            var fileName = $"{employeeId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            var filePath = Path.Combine(_uploadsPath, "profiles", fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/profiles/{fileName}";
        }

        public async Task<string> UploadCvAsync(
            IFormFile file, Guid employeeId)
        {
            if (!IsValidDocument(file))
                throw new InvalidOperationException(
                    "نوع الملف غير مسموح — يُقبل pdf, doc, docx فقط");

            if (file.Length > MaxDocumentSize)
                throw new InvalidOperationException(
                    "حجم الملف يجب أن لا يتجاوز 5 ميغابايت");

            var extension = Path.GetExtension(file.FileName).ToLower();
            var fileName = $"cv_{employeeId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            var filePath = Path.Combine(_uploadsPath, "cvs", fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/cvs/{fileName}";
        }

        public Task DeleteFileAsync(string filePath)
        {
            var fullPath = Path.Combine(
                _uploadsPath,
                filePath.TrimStart('/').Replace("uploads/", ""));

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }

        public bool IsValidImage(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedImages.Contains(extension);
        }

        public bool IsValidDocument(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedDocuments.Contains(extension);
        }
    }
}