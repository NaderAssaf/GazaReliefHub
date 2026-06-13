using GazaReliefHub.Application.DTOs.AidRequest;
using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IAidRequestService
    {
        Task<AidRequestResponseDto> CreateAsync(CreateAidRequestDto dto);
        Task<AidRequestResponseDto?> GetByIdAsync(Guid id);
        Task<PagedResponseDto<AidRequestResponseDto>> GetByStatusAsync(
            RequestStatus status, int pageNumber = 1, int pageSize = 20);
        Task<IEnumerable<AidRequestResponseDto>> GetByFamilyIdAsync(Guid familyId);
        Task ApproveAsync(Guid id, Guid processedByUserId);
        Task RejectAsync(Guid id, string reason, Guid processedByUserId);
        Task<DashboardStatsDto> GetDashboardStatsAsync();
    }
}