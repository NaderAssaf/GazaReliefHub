using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GazaReliefHub.Infrastructure.Repositories
{
    public class FamilyMemberRepository : GenericRepository<FamilyMember>, IFamilyMemberRepository
    {
        public FamilyMemberRepository(AppDbContext context) : base(context) { }

        public async Task<bool> IsNationalIdExistsAnywhereAsync(string nationalId)
        {
            // نتحقق في جدول الأفراد
            var existsInMembers = await _dbSet.AnyAsync(x => x.NationalId == nationalId);
            if (existsInMembers) return true;

            // ونتحقق في جدول العائلات - رب العائلة
            var existsInFamilies = await _context.Families
                .AnyAsync(x => x.NationalId == nationalId);

            return existsInFamilies;
        }

        public async Task<FamilyMember?> GetByNationalIdAsync(string nationalId)
            => await _dbSet
                .Include(x => x.Family)
                .FirstOrDefaultAsync(x => x.NationalId == nationalId);

        public async Task<IEnumerable<FamilyMember>> GetByFamilyIdAsync(Guid familyId)
            => await _dbSet
                .Where(x => x.FamilyId == familyId)
                .OrderBy(x => x.IsHeadOfFamily) // رب العائلة أول
                .ThenBy(x => x.FullName)
                .ToListAsync();
    }
}