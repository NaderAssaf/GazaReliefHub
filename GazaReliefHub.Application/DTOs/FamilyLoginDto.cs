namespace GazaReliefHub.Application.DTOs.Family
{
    public class FamilyLoginDto
    {
        public string NationalId { get; set; } = string.Empty; // رقم هوية رب العائلة
        public string PinCode { get; set; } = string.Empty;    // كلمة السر 4 أرقام
    }
}