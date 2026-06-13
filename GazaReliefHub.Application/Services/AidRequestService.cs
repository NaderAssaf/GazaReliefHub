using GazaReliefHub.Application.DTOs.AidRequest;
using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.Services
{
    public class AidRequestService : IAidRequestService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AidRequestService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AidRequestResponseDto> CreateAsync(CreateAidRequestDto dto)
        {
            var family = await _unitOfWork.Families.GetByIdAsync(dto.FamilyId)
                ?? throw new KeyNotFoundException("العائلة غير موجودة");

            var monthYear = DateTime.UtcNow.ToString("MMyyyy");

            // التحقق من الحد الأقصى الشهري
            if (await _unitOfWork.AidRequests.HasRequestThisMonthAsync(
                dto.FamilyId, dto.AidType, monthYear))
                throw new InvalidOperationException(
                    "لقد قدّمت هذه العائلة طلباً لنفس النوع هذا الشهر");

            var request = new AidRequest
            {
                FamilyId = dto.FamilyId,
                AidType = dto.AidType,
                Notes = dto.Notes,
                Status = RequestStatus.Pending,
                MonthYear = monthYear
            };

            await _unitOfWork.AidRequests.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(request, family.FamilyHeadName);
        }

        public async Task<AidRequestResponseDto?> GetByIdAsync(Guid id)
        {
            var request = await _unitOfWork.AidRequests.GetByIdAsync(id);
            if (request == null) return null;

            var family = await _unitOfWork.Families.GetByIdAsync(request.FamilyId);
            return MapToDto(request, family?.FamilyHeadName ?? "");
        }

        public async Task<PagedResponseDto<AidRequestResponseDto>> GetByStatusAsync(
            RequestStatus status, int pageNumber = 1, int pageSize = 20)
        {
            var (data, totalCount) = await _unitOfWork.AidRequests
                .GetByStatusAsync(status, pageNumber, pageSize);

            return new PagedResponseDto<AidRequestResponseDto>
            {
                Data = data.Select(r =>
                    MapToDto(r, r.Family?.FamilyHeadName ?? "")),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<IEnumerable<AidRequestResponseDto>> GetByFamilyIdAsync(Guid familyId)
        {
            var family = await _unitOfWork.Families.GetByIdAsync(familyId);
            var requests = await _unitOfWork.AidRequests.GetByFamilyIdAsync(familyId);
            return requests.Select(r => MapToDto(r, family?.FamilyHeadName ?? ""));
        }

        public async Task ApproveAsync(Guid id, Guid processedByUserId)
        {
            var request = await _unitOfWork.AidRequests.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الطلب غير موجود");

            if (request.Status != RequestStatus.Pending)
                throw new InvalidOperationException("لا يمكن الموافقة على طلب غير معلّق");

            request.Status = RequestStatus.Approved;
            request.ProcessedByUserId = processedByUserId;
            request.ProcessedAt = DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.AidRequests.Update(request);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RejectAsync(Guid id, string reason, Guid processedByUserId)
        {
            var request = await _unitOfWork.AidRequests.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الطلب غير موجود");

            if (request.Status != RequestStatus.Pending)
                throw new InvalidOperationException("لا يمكن رفض طلب غير معلّق");

            request.Status = RequestStatus.Rejected;
            request.RejectionReason = reason;
            request.ProcessedByUserId = processedByUserId;
            request.ProcessedAt = DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.AidRequests.Update(request);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var statusCounts = await _unitOfWork.AidRequests.GetStatusCountsAsync();
            var aidTypeCounts = await _unitOfWork.AidRequests.GetAidTypeCountsAsync();
            var lowStockItems = await _unitOfWork.Inventory.GetLowStockItemsAsync();

            return new DashboardStatsDto
            {
                TotalFamilies = await _unitOfWork.Families.CountAsync(),
                TotalMembers = await _unitOfWork.FamilyMembers.CountAsync(),
                PendingRequests = statusCounts.GetValueOrDefault(RequestStatus.Pending),
                ApprovedRequests = statusCounts.GetValueOrDefault(RequestStatus.Approved),
                TotalDistributions = await _unitOfWork.Distributions.CountAsync(),
                ActiveVolunteers = await _unitOfWork.Volunteers
                    .CountAsync(x => x.IsAvailable && x.IsApproved),
                LowStockItems = lowStockItems.Count(),
                RequestsByType = aidTypeCounts
                    .ToDictionary(x => x.Key.ToString(), x => x.Value)
            };
        }

        private static AidRequestResponseDto MapToDto(AidRequest r, string familyHeadName) => new()
        {
            Id = r.Id,
            FamilyId = r.FamilyId,
            FamilyHeadName = familyHeadName,
            AidType = r.AidType,
            Notes = r.Notes,
            Status = r.Status,
            RejectionReason = r.RejectionReason,
            RequestedAt = r.RequestedAt,
            ProcessedAt = r.ProcessedAt,
            MonthYear = r.MonthYear
        };
    }
}