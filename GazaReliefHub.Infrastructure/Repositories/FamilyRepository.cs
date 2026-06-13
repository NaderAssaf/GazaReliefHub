using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GazaReliefHub.Infrastructure.Repositories
{
    public class FamilyRepository : GenericRepository<Family>, IFamilyRepository
    {
        public FamilyRepository(AppDbContext context) : base(context) { }

        public async Task<bool> IsNationalIdExistsAsync(string nationalId, Guid? excludeId = null)
        {
            var query = _dbSet.Where(x => x.NationalId == nationalId);

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<Family?> GetByNationalIdAsync(string nationalId)
            => await _dbSet.FirstOrDefaultAsync(x => x.NationalId == nationalId);

        public async Task<Family?> GetByNationalIdAndPinAsync(string nationalId, string pinCode)
            => await _dbSet.FirstOrDefaultAsync(x =>
                x.NationalId == nationalId &&
                x.PinCode == pinCode);

        public async Task<Family?> GetWithMembersAsync(Guid familyId)
            => await _dbSet
                .Include(x => x.Members)
                .FirstOrDefaultAsync(x => x.Id == familyId);

        public async Task<Family?> GetFullDetailsAsync(Guid familyId)
            => await _dbSet
                .Include(x => x.Members)
                .Include(x => x.AidRequests)
                .Include(x => x.Distributions)
                .FirstOrDefaultAsync(x => x.Id == familyId);

        public async Task<(IEnumerable<Family> Data, int TotalCount)> SearchAsync(
            string? searchTerm,
            string? governorate,
            string? area,
            bool? isVerified,
            int pageNumber,
            int pageSize)
        {
            var query = _dbSet.Include(x => x.Members).AsQueryable();

            // البحث بالاسم أو رقم الهوية
            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(x =>
                    x.FamilyHeadName.Contains(searchTerm) ||
                    x.NationalId.Contains(searchTerm) ||
                    x.PhoneNumber.Contains(searchTerm));

            if (!string.IsNullOrWhiteSpace(governorate))
                query = query.Where(x => x.Governorate == governorate);

            if (!string.IsNullOrWhiteSpace(area))
                query = query.Where(x => x.Area.Contains(area));

            if (isVerified.HasValue)
                query = query.Where(x => x.IsVerified == isVerified.Value);

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.RegisteredAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }
    }
}