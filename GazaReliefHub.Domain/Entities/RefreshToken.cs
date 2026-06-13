namespace GazaReliefHub.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public Guid UserId { get; set; }                          // FK - لأي مستخدم

        public string Token { get; set; } = string.Empty;        // قيمة الـ Refresh Token

        public DateTime ExpiresAt { get; set; }                  // تاريخ انتهاء صلاحيته

        public bool IsRevoked { get; set; } = false;             // هل تم إلغاؤه يدوياً

        public bool IsUsed { get; set; } = false;                // هل استُخدم مرة واحدة بالفعل

        public string? ReplacedByToken { get; set; }             // التوكن الجديد اللي حلّ محله

        public bool IsActive => !IsRevoked &&
                                !IsUsed &&
                                DateTime.UtcNow < ExpiresAt;    // هل هو صالح الآن

        // العلاقة
        public User User { get; set; } = null!;
    }
}