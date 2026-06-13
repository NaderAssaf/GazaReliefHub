using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IFamilyRepository : IGenericRepository<Family>
    {
        // التحقق من رقم الهوية - لمنع التكرار
        Task<bool> IsNationalIdExistsAsync(string nationalId, Guid? excludeId = null);

        // البحث برقم هوية رب العائلة
        Task<Family?> GetByNationalIdAsync(string nationalId);

        // دخول العائلة - رقم الهوية + PIN
        Task<Family?> GetByNationalIdAndPinAsync(string nationalId, string pinCode);

        // جلب العائلة مع كل أفرادها
        Task<Family?> GetWithMembersAsync(Guid familyId);

        // جلب العائلة مع كل بياناتها كاملة
        Task<Family?> GetFullDetailsAsync(Guid familyId);

        // البحث - بالاسم أو رقم الهوية أو المنطقة
        Task<(IEnumerable<Family> Data, int TotalCount)> SearchAsync(
            string? searchTerm,
            string? governorate,
            string? area,
            bool? isVerified,
            int pageNumber,
            int pageSize);
    }
}