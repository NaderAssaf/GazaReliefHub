using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Volunteer
{
    public class CreateVolunteerDto
    {
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public string Address { get; set; } = string.Empty;
        public string PreferredArea { get; set; } = string.Empty;
        public string? Skills { get; set; }
    }

    public class UpdateVolunteerDto
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PreferredArea { get; set; } = string.Empty;
        public string? Skills { get; set; }
    }

    public class VolunteerResponseDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public string Address { get; set; } = string.Empty;
        public string PreferredArea { get; set; } = string.Empty;
        public string? Skills { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsApproved { get; set; }
        public int TotalDistributions { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}