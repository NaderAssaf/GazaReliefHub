using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Family
{
    // ما تقدر العائلة تعدّله بنفسها من صفحتها
    public class UpdateFamilyDto
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Governorate { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string? Camp { get; set; }
        public SpecialCase SpecialCase { get; set; }
        public string? SpecialCaseDetails { get; set; }
    }
}