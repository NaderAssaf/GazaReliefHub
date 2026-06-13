using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Family
{
    // هذا ما يُرجعه الـ API للواجهة - بدون بيانات حساسة مثل PinCode
    public class FamilyResponseDto
    {
        public Guid Id { get; set; }
        public string FamilyHeadName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Governorate { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string? Camp { get; set; }
        public int MembersCount { get; set; }
        public SpecialCase SpecialCase { get; set; }
        public string? SpecialCaseDetails { get; set; }
        public bool IsVerified { get; set; }
        public DateTime RegisteredAt { get; set; }
        public List<FamilyMemberResponseDto> Members { get; set; } = new();
    }

    public class FamilyMemberResponseDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Age => DateTime.UtcNow.Year - DateOfBirth.Year; // العمر يُحسب تلقائياً
        public Gender Gender { get; set; }
        public bool IsHeadOfFamily { get; set; }
        public SpecialCase SpecialCase { get; set; }
        public string? SpecialCaseDetails { get; set; }
    }
}