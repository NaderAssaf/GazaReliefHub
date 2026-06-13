using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Family;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IFamilyService
    {
        Task<FamilyResponseDto> RegisterAsync(CreateFamilyDto dto);
        Task<FamilyResponseDto?> GetByIdAsync(Guid id);
        Task<FamilyResponseDto?> LoginAsync(FamilyLoginDto dto);
        Task<FamilyResponseDto> UpdateAsync(Guid id, UpdateFamilyDto dto);
        Task<PagedResponseDto<FamilyResponseDto>> SearchAsync(
            string? searchTerm,
            string? governorate,
            string? area,
            bool? isVerified,
            int pageNumber = 1,
            int pageSize = 20);
        Task VerifyFamilyAsync(Guid id);   // الموظف يؤكد صحة بيانات العائلة
        Task DeleteAsync(Guid id);
    }
}