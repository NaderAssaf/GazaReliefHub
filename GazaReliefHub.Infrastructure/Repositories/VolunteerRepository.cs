using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GazaReliefHub.Infrastructure.Repositories
{
    public class VolunteerRepository : GenericRepository<Volunteer>, IVolunteerRepository
    {
        public VolunteerRepository(AppDbContext context) : base(context) { }

        public async Task<bool> IsNationalIdExistsAsync(string nationalId, Guid? excludeId = null)
        {
            var query = _dbSet.Where(x => x.NationalId == nationalId);

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<Volunteer?> GetByNationalIdAsync(string nationalId)
            => await _dbSet.FirstOrDefaultAsync(x => x.NationalId == nationalId);

        public async Task<IEnumerable<Volunteer>> GetAvailableByAreaAsync(string area)
            => await _dbSet
                .Where(x => x.IsAvailable &&
                            x.IsApproved &&
                            x.PreferredArea.Contains(area))
                .OrderByDescending(x => x.TotalDistributions)
                .ToListAsync();

        public async Task<(IEnumerable<Volunteer> Data, int TotalCount)> SearchAsync(
            string? searchTerm,
            string? area,
            bool? isAvailable,
            bool? isApproved,
            int pageNumber,
            int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(x =>
                    x.FullName.Contains(searchTerm) ||
                    x.NationalId.Contains(searchTerm) ||
                    x.PhoneNumber.Contains(searchTerm));

            if (!string.IsNullOrWhiteSpace(area))
                query = query.Where(x => x.PreferredArea.Contains(area));

            if (isAvailable.HasValue)
                query = query.Where(x => x.IsAvailable == isAvailable.Value);

            if (isApproved.HasValue)
                query = query.Where(x => x.IsApproved == isApproved.Value);

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.JoinedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }
    }
}