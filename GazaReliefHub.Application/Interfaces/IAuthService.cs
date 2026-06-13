using GazaReliefHub.Application.DTOs.Auth;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IAuthService
    {
        // تسجيل دخول الموظف
        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        // تجديد التوكن
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);

        // تسجيل خروج - إلغاء الـ Refresh Token
        Task LogoutAsync(string refreshToken);

        // إنشاء موظف جديد - SuperAdmin فقط
        Task<UserInfoDto> CreateUserAsync(CreateUserDto dto);
    }
}