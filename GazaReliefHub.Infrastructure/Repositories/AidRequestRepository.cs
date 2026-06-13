using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Domain.Enums;
using GazaReliefHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GazaReliefHub.Infrastructure.Repositories
{
    public class AidRequestRepository : GenericRepository<AidRequest>, IAidRequestRepository
    {
        public AidRequestRepository(AppDbContext context) : base(context) { }

        public async Task<bool> HasRequestThisMonthAsync(
            Guid familyId, AidType aidType, string monthYear)
            => await _dbSet.AnyAsync(x =>
                x.FamilyId == familyId &&
                x.AidType == aidType &&
                x.MonthYear == monthYear);

        public async Task<IEnumerable<AidRequest>> GetByFamilyIdAsync(Guid familyId)
            => await _dbSet
                .Where(x => x.FamilyId == familyId)
                .OrderByDescending(x => x.RequestedAt)
                .ToListAsync();

        public async Task<(IEnumerable<AidRequest> Data, int TotalCount)> GetByStatusAsync(
            RequestStatus status, int pageNumber, int pageSize)
        {
            var query = _dbSet
                .Include(x => x.Family)
                .Where(x => x.Status == status);

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.RequestedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<Dictionary<RequestStatus, int>> GetStatusCountsAsync()
            => await _dbSet
                .GroupBy(x => x.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

        public async Task<Dictionary<AidType, int>> GetAidTypeCountsAsync()
            => await _dbSet
                .GroupBy(x => x.AidType)
                .Select(g => new { AidType = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.AidType, x => x.Count);
    }
}