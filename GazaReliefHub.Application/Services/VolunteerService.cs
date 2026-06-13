using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Volunteer;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Services
{
    public class VolunteerService : IVolunteerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public VolunteerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<VolunteerResponseDto> RegisterAsync(CreateVolunteerDto dto)
        {
            if (await _unitOfWork.Volunteers.IsNationalIdExistsAsync(dto.NationalId))
                throw new InvalidOperationException(
                    $"رقم الهوية {dto.NationalId} مسجل مسبقاً");

            var volunteer = new Volunteer
            {
                FullName = dto.FullName,
                NationalId = dto.NationalId,
                PhoneNumber = dto.PhoneNumber,
                Gender = dto.Gender,
                Address = dto.Address,
                PreferredArea = dto.PreferredArea,
                Skills = dto.Skills,
                IsApproved = false, // ينتظر موافقة المؤسسة
                IsAvailable = true
            };

            await _unitOfWork.Volunteers.AddAsync(volunteer);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(volunteer);
        }

        public async Task<VolunteerResponseDto?> GetByIdAsync(Guid id)
        {
            var volunteer = await _unitOfWork.Volunteers.GetByIdAsync(id);
            return volunteer == null ? null : MapToDto(volunteer);
        }

        public async Task<PagedResponseDto<VolunteerResponseDto>> SearchAsync(
            string? searchTerm, string? area,
            bool? isAvailable, bool? isApproved,
            int pageNumber = 1, int pageSize = 20)
        {
            var (data, totalCount) = await _unitOfWork.Volunteers.SearchAsync(
                searchTerm, area, isAvailable, isApproved, pageNumber, pageSize);

            return new PagedResponseDto<VolunteerResponseDto>
            {
                Data = data.Select(MapToDto),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<VolunteerResponseDto> UpdateAsync(Guid id, UpdateVolunteerDto dto)
        {
            var volunteer = await _unitOfWork.Volunteers.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("المتطوع غير موجود");

            volunteer.PhoneNumber = dto.PhoneNumber;
            volunteer.Address = dto.Address;
            volunteer.PreferredArea = dto.PreferredArea;
            volunteer.Skills = dto.Skills;
            volunteer.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Volunteers.Update(volunteer);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(volunteer);
        }

        public async Task ApproveAsync(Guid id)
        {
            var volunteer = await _unitOfWork.Volunteers.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("المتطوع غير موجود");

            volunteer.IsApproved = true;
            volunteer.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Volunteers.Update(volunteer);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ToggleAvailabilityAsync(Guid id)
        {
            var volunteer = await _unitOfWork.Volunteers.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("المتطوع غير موجود");

            volunteer.IsAvailable = !volunteer.IsAvailable;
            volunteer.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Volunteers.Update(volunteer);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var volunteer = await _unitOfWork.Volunteers.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("المتطوع غير موجود");

            _unitOfWork.Volunteers.Delete(volunteer);
            await _unitOfWork.SaveChangesAsync();
        }

        private static VolunteerResponseDto MapToDto(Volunteer v) => new()
        {
            Id = v.Id,
            FullName = v.FullName,
            NationalId = v.NationalId,
            PhoneNumber = v.PhoneNumber,
            Gender = v.Gender,
            Address = v.Address,
            PreferredArea = v.PreferredArea,
            Skills = v.Skills,
            IsAvailable = v.IsAvailable,
            IsApproved = v.IsApproved,
            TotalDistributions = v.TotalDistributions,
            JoinedAt = v.JoinedAt
        };
    }
}