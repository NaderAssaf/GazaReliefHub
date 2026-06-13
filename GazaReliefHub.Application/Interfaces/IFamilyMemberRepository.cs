using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IFamilyMemberRepository : IGenericRepository<FamilyMember>
    {
        // التحقق من رقم هوية الفرد في كل النظام - العائلات + الأفراد
        Task<bool> IsNationalIdExistsAnywhereAsync(string nationalId);

        // إيجاد الفرد برقم هويته ومعرفة هو في أي عائلة
        Task<FamilyMember?> GetByNationalIdAsync(string nationalId);

        // جلب كل أفراد عائلة معينة
        Task<IEnumerable<FamilyMember>> GetByFamilyIdAsync(Guid familyId);
    }
}