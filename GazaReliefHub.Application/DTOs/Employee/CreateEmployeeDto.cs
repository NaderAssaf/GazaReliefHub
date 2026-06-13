using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Employee
{
    public class CreateEmployeeDto
    {
        // بيانات الحساب
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        // بيانات الموظف
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string Address { get; set; } = string.Empty;
        public string? EmergencyContact { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public string? BankAccount { get; set; }
        public string? Qualifications { get; set; }
        public string? PreviousExperience { get; set; }
        public string? Notes { get; set; }
    }
}