using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Distribution;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.Services
{
    public class DistributionService : IDistributionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DistributionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DistributionResponseDto> CreateAsync(CreateDistributionDto dto)
        {
            var request = await _unitOfWork.AidRequests.GetByIdAsync(dto.AidRequestId)
                ?? throw new KeyNotFoundException("الطلب غير موجود");

            if (request.Status != RequestStatus.Approved)
                throw new InvalidOperationException("لا يمكن التوزيع إلا على طلب موافق عليه");

            var volunteer = await _unitOfWork.Volunteers.GetByIdAsync(dto.VolunteerId)
                ?? throw new KeyNotFoundException("المتطوع غير موجود");

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var distribution = new Distribution
                {
                    AidRequestId = dto.AidRequestId,
                    FamilyId = dto.FamilyId,
                    VolunteerId = dto.VolunteerId,
                    AidType = dto.AidType,
                    Quantity = dto.Quantity,
                    Unit = dto.Unit,
                    Notes = dto.Notes
                };

                await _unitOfWork.Distributions.AddAsync(distribution);

                // تحديث حالة الطلب
                request.Status = RequestStatus.Distributed;
                request.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.AidRequests.Update(request);

                // تحديث إحصائيات المتطوع
                volunteer.TotalDistributions++;
                volunteer.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Volunteers.Update(volunteer);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                var family = await _unitOfWork.Families.GetByIdAsync(dto.FamilyId);
                return MapToDto(distribution, family?.FamilyHeadName ?? "",
                    volunteer.FullName);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<PagedResponseDto<DistributionResponseDto>> GetAllAsync(
            int pageNumber = 1, int pageSize = 20)
        {
            var (data, totalCount) = await _unitOfWork.Distributions.GetPagedAsync(
                pageNumber, pageSize,
                includeProperties: "Family,Volunteer");

            return new PagedResponseDto<DistributionResponseDto>
            {
                Data = data.Select(d => MapToDto(d,
                    d.Family?.FamilyHeadName ?? "",
                    d.Volunteer?.FullName ?? "")),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<IEnumerable<DistributionResponseDto>> GetByFamilyIdAsync(Guid familyId)
        {
            var all = await _unitOfWork.Distributions
                .GetAllAsync(x => x.FamilyId == familyId);
            var family = await _unitOfWork.Families.GetByIdAsync(familyId);
            return all.Select(d => MapToDto(d, family?.FamilyHeadName ?? "", ""));
        }

        public async Task<IEnumerable<DistributionResponseDto>> GetByVolunteerIdAsync(Guid volunteerId)
        {
            var all = await _unitOfWork.Distributions
                .GetAllAsync(x => x.VolunteerId == volunteerId);
            var volunteer = await _unitOfWork.Volunteers.GetByIdAsync(volunteerId);
            return all.Select(d => MapToDto(d, "", volunteer?.FullName ?? ""));
        }

        private static DistributionResponseDto MapToDto(
            Distribution d, string familyName, string volunteerName) => new()
            {
                Id = d.Id,
                FamilyId = d.FamilyId,
                FamilyHeadName = familyName,
                VolunteerId = d.VolunteerId,
                VolunteerName = volunteerName,
                AidType = d.AidType,
                Quantity = d.Quantity,
                Unit = d.Unit,
                DistributedAt = d.DistributedAt,
                Notes = d.Notes
            };
    }
}