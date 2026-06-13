using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);   // ينشئ Access Token
        string GenerateRefreshToken();           // ينشئ Refresh Token عشوائي
        Guid? ValidateRefreshToken(string token); // يتحقق من التوكن ويرجع UserId
    }
}