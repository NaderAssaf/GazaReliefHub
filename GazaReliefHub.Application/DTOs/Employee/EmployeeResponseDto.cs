using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Employee
{
    // الرد العام - بدون راتب
    public class EmployeeResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string Address { get; set; } = string.Empty;
        public string? EmergencyContact { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string? Qualifications { get; set; }
        public string? PreviousExperience { get; set; }
        public string? Notes { get; set; }
        public string? CvFilePath { get; set; }
        public string? ProfileImagePath { get; set; }
    }

    // الرد الكامل - يحتوي الراتب - SuperAdmin فقط
    public class EmployeeFullResponseDto : EmployeeResponseDto
    {
        public decimal Salary { get; set; }
        public string? BankAccount { get; set; }
    }
}