using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IAidRequestRepository : IGenericRepository<AidRequest>
    {
        // التحقق من إن العائلة ما قدمت طلب في نفس الشهر لنفس النوع
        Task<bool> HasRequestThisMonthAsync(Guid familyId, AidType aidType, string monthYear);

        // جلب طلبات عائلة معينة
        Task<IEnumerable<AidRequest>> GetByFamilyIdAsync(Guid familyId);

        // جلب الطلبات حسب الحالة مع Pagination
        Task<(IEnumerable<AidRequest> Data, int TotalCount)> GetByStatusAsync(
            RequestStatus status,
            int pageNumber,
            int pageSize);

        // إحصائيات للداشبورد
        Task<Dictionary<RequestStatus, int>> GetStatusCountsAsync();

        Task<Dictionary<AidType, int>> GetAidTypeCountsAsync();
    }
}