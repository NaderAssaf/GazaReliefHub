namespace GazaReliefHub.Application.DTOs.Employee
{
    public class UpdateEmployeeDto
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? EmergencyContact { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string? Qualifications { get; set; }
        public string? PreviousExperience { get; set; }
        public string? Notes { get; set; }
    }
}