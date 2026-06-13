using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Family
{
    public class CreateFamilyMemberDto
    {
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public bool IsHeadOfFamily { get; set; } = false;
        public SpecialCase SpecialCase { get; set; } = SpecialCase.None;
        public string? SpecialCaseDetails { get; set; }
    }
}