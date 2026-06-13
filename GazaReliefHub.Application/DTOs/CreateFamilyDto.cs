using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Family
{
    public class CreateFamilyDto
    {
        public string FamilyHeadName { get; set; } = string.Empty; // اسم رب العائلة
        public string NationalId { get; set; } = string.Empty;     // رقم هوية رب العائلة
        public string PinCode { get; set; } = string.Empty;        // كلمة السر 4 أرقام
        public string PhoneNumber { get; set; } = string.Empty;    // رقم الهاتف
        public string Governorate { get; set; } = string.Empty;    // المحافظة
        public string Area { get; set; } = string.Empty;           // المنطقة
        public string? Camp { get; set; }                          // المخيم - اختياري
        public SpecialCase SpecialCase { get; set; } = SpecialCase.None;
        public string? SpecialCaseDetails { get; set; }

        // أفراد العائلة - يُسجّلون مع العائلة مباشرة
        public List<CreateFamilyMemberDto> Members { get; set; } = new();
    }
}