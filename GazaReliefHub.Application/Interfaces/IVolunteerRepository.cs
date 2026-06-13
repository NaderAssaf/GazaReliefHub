using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IVolunteerRepository : IGenericRepository<Volunteer>
    {
        Task<bool> IsNationalIdExistsAsync(string nationalId, Guid? excludeId = null);

        Task<Volunteer?> GetByNationalIdAsync(string nationalId);

        // جلب المتطوعين المتاحين في منطقة معينة
        Task<IEnumerable<Volunteer>> GetAvailableByAreaAsync(string area);

        Task<(IEnumerable<Volunteer> Data, int TotalCount)> SearchAsync(
            string? searchTerm,
            string? area,
            bool? isAvailable,
            bool? isApproved,
            int pageNumber,
            int pageSize);
    }
}