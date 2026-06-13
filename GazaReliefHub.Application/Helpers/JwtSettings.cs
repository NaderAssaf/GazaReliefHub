namespace GazaReliefHub.Application.Helpers
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;    // المفتاح السري للتشفير
        public string Issuer { get; set; } = string.Empty;       // من أصدر التوكن
        public string Audience { get; set; } = string.Empty;     // من يستخدم التوكن
        public int ExpiryInMinutes { get; set; }                 // مدة صلاحية التوكن
        public int RefreshTokenExpiryInDays { get; set; }        // مدة صلاحية الـ Refresh Token
    }
}