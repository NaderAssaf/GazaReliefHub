using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Volunteer;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IVolunteerService
    {
        Task<VolunteerResponseDto> RegisterAsync(CreateVolunteerDto dto);
        Task<VolunteerResponseDto?> GetByIdAsync(Guid id);
        Task<PagedResponseDto<VolunteerResponseDto>> SearchAsync(
            string? searchTerm, string? area,
            bool? isAvailable, bool? isApproved,
            int pageNumber = 1, int pageSize = 20);
        Task<VolunteerResponseDto> UpdateAsync(Guid id, UpdateVolunteerDto dto);
        Task ApproveAsync(Guid id);      // الموظف يوافق على المتطوع
        Task ToggleAvailabilityAsync(Guid id); // المتطوع يغير توفره
        Task DeleteAsync(Guid id);
    }
}