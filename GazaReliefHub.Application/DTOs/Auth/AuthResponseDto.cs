namespace GazaReliefHub.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;   // التوكن الرئيسي
        public string RefreshToken { get; set; } = string.Empty;  // توكن التجديد
        public DateTime ExpiresAt { get; set; }                   // وقت انتهاء التوكن
        public UserInfoDto User { get; set; } = null!;            // بيانات المستخدم
    }

    public class UserInfoDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;          // SuperAdmin / Manager / Employee
    }
}