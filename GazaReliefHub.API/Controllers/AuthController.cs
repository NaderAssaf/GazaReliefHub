using GazaReliefHub.Application.DTOs.Auth;
using GazaReliefHub.Application.Helpers;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GazaReliefHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
            [FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(ApiResponse<AuthResponseDto>.Ok(result, "تم تسجيل الدخول بنجاح"));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail(ex.Message));
            }
        }

        // POST api/auth/refresh
        [HttpPost("refresh")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh(
            [FromBody] RefreshTokenDto dto)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(dto.RefreshToken);
                return Ok(ApiResponse<AuthResponseDto>.Ok(result, "تم تجديد التوكن بنجاح"));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail(ex.Message));
            }
        }

        // POST api/auth/logout
        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<object>>> Logout(
            [FromBody] RefreshTokenDto dto)
        {
            await _authService.LogoutAsync(dto.RefreshToken);
            return Ok(ApiResponse<object>.Ok(null, "تم تسجيل الخروج بنجاح"));
        }

        // POST api/auth/create-user
        // SuperAdmin فقط
        [HttpPost("create-user")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<ApiResponse<UserInfoDto>>> CreateUser(
            [FromBody] CreateUserDto dto)
        {
            try
            {
                var result = await _authService.CreateUserAsync(dto);
                return Ok(ApiResponse<UserInfoDto>.Ok(result, "تم إنشاء المستخدم بنجاح"));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<UserInfoDto>.Fail(ex.Message));
            }
        }
    }
}