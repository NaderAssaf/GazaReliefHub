using GazaReliefHub.Application.DTOs.Distribution;
using GazaReliefHub.Application.DTOs.Common;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IDistributionService
    {
        Task<DistributionResponseDto> CreateAsync(CreateDistributionDto dto);
        Task<PagedResponseDto<DistributionResponseDto>> GetAllAsync(
            int pageNumber = 1, int pageSize = 20);
        Task<IEnumerable<DistributionResponseDto>> GetByFamilyIdAsync(Guid familyId);
        Task<IEnumerable<DistributionResponseDto>> GetByVolunteerIdAsync(Guid volunteerId);
    }
}