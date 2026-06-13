using GazaReliefHub.Application.DTOs.Auth;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using Microsoft.Extensions.Options;

namespace GazaReliefHub.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            IUnitOfWork unitOfWork,
            IJwtService jwtService,
            IOptions<JwtSettings> jwtSettings)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            // 1. البحث عن المستخدم برقم الهوية
            var user = await _unitOfWork.Users.GetAllAsync(
                x => x.NationalId == dto.NationalId && x.IsActive);

            var currentUser = user.FirstOrDefault()
                ?? throw new UnauthorizedAccessException("رقم الهوية أو كلمة السر غير صحيحة");

            // 2. التحقق من كلمة السر
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, currentUser.PasswordHash))
                throw new UnauthorizedAccessException("رقم الهوية أو كلمة السر غير صحيحة");

            // 3. إنشاء التوكنات
            return await GenerateTokensAsync(currentUser);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            // 1. البحث عن الـ Refresh Token في قاعدة البيانات
            var tokens = await _unitOfWork.RefreshTokens.GetAllAsync(
                x => x.Token == refreshToken);

            var storedToken = tokens.FirstOrDefault()
                ?? throw new UnauthorizedAccessException("توكن غير صالح");

            // 2. التحقق من صلاحيته
            if (!storedToken.IsActive)
                throw new UnauthorizedAccessException("التوكن منتهي أو ملغي");

            // 3. إلغاء التوكن القديم
            storedToken.IsUsed = true;
            storedToken.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.RefreshTokens.Update(storedToken);

            // 4. جلب المستخدم وإنشاء توكنات جديدة
            var user = await _unitOfWork.Users.GetByIdAsync(storedToken.UserId)
                ?? throw new UnauthorizedAccessException("المستخدم غير موجود");

            return await GenerateTokensAsync(user);
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var tokens = await _unitOfWork.RefreshTokens.GetAllAsync(
                x => x.Token == refreshToken);

            var storedToken = tokens.FirstOrDefault();
            if (storedToken == null) return;

            // إلغاء التوكن
            storedToken.IsRevoked = true;
            storedToken.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.RefreshTokens.Update(storedToken);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<UserInfoDto> CreateUserAsync(CreateUserDto dto)
        {
            // التحقق من عدم تكرار رقم الهوية
            var exists = await _unitOfWork.Users.ExistsAsync(
                x => x.NationalId == dto.NationalId);

            if (exists)
                throw new InvalidOperationException(
                    $"رقم الهوية {dto.NationalId} مسجل مسبقاً");

            var user = new User
            {
                FullName = dto.FullName,
                NationalId = dto.NationalId,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,
                Role = dto.Role,
                IsActive = true
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return new UserInfoDto
            {
                Id = user.Id,
                FullName = user.FullName,
                NationalId = user.NationalId,
                Role = user.Role.ToString()
            };
        }

        // ===== Helper - ينشئ Access + Refresh Token معاً =====
        private async Task<AuthResponseDto> GenerateTokensAsync(User user)
        {
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // حفظ الـ Refresh Token في قاعدة البيانات
            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryInDays)
            };

            await _unitOfWork.RefreshTokens.AddAsync(refreshTokenEntity);
            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryInMinutes),
                User = new UserInfoDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    NationalId = user.NationalId,
                    Role = user.Role.ToString()
                }
            };
        }
    }
}