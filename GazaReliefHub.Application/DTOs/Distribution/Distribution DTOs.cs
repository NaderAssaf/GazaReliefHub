using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Distribution
{
    public class CreateDistributionDto
    {
        public Guid AidRequestId { get; set; }
        public Guid FamilyId { get; set; }
        public Guid VolunteerId { get; set; }
        public AidType AidType { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }

    public class DistributionResponseDto
    {
        public Guid Id { get; set; }
        public Guid FamilyId { get; set; }
        public string FamilyHeadName { get; set; } = string.Empty;
        public Guid VolunteerId { get; set; }
        public string VolunteerName { get; set; } = string.Empty;
        public AidType AidType { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime DistributedAt { get; set; }
        public string? Notes { get; set; }
    }
}