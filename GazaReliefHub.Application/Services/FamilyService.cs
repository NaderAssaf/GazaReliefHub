using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Family;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Services
{
    public class FamilyService : IFamilyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FamilyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FamilyResponseDto> RegisterAsync(CreateFamilyDto dto)
        {
            // 1. التحقق من رقم هوية رب العائلة
            if (await _unitOfWork.Families.IsNationalIdExistsAsync(dto.NationalId))
                throw new InvalidOperationException($"رقم الهوية {dto.NationalId} مسجل مسبقاً");

            // 2. التحقق من أرقام هويات كل الأفراد
            foreach (var member in dto.Members)
            {
                if (await _unitOfWork.FamilyMembers.IsNationalIdExistsAnywhereAsync(member.NationalId))
                    throw new InvalidOperationException(
                        $"رقم الهوية {member.NationalId} مسجل ضمن عائلة أخرى مسبقاً");
            }

            // 3. إنشاء العائلة
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var family = new Family
                {
                    FamilyHeadName = dto.FamilyHeadName,
                    NationalId = dto.NationalId,
                    PinCode = dto.PinCode, // سيتم تشفيره في المرحلة 3
                    PhoneNumber = dto.PhoneNumber,
                    Governorate = dto.Governorate,
                    Area = dto.Area,
                    Camp = dto.Camp,
                    SpecialCase = dto.SpecialCase,
                    SpecialCaseDetails = dto.SpecialCaseDetails,
                    MembersCount = dto.Members.Count
                };

                await _unitOfWork.Families.AddAsync(family);

                // 4. إضافة الأفراد
                var members = dto.Members.Select(m => new FamilyMember
                {
                    FamilyId = family.Id,
                    FullName = m.FullName,
                    NationalId = m.NationalId,
                    DateOfBirth = m.DateOfBirth,
                    Gender = m.Gender,
                    IsHeadOfFamily = m.IsHeadOfFamily,
                    SpecialCase = m.SpecialCase,
                    SpecialCaseDetails = m.SpecialCaseDetails
                }).ToList();

                await _unitOfWork.FamilyMembers.AddRangeAsync(members);

                // 5. حفظ كل شيء دفعة واحدة
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return MapToResponseDto(family, members);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<FamilyResponseDto?> LoginAsync(FamilyLoginDto dto)
        {
            var family = await _unitOfWork.Families
                .GetByNationalIdAndPinAsync(dto.NationalId, dto.PinCode);

            if (family == null)
                throw new UnauthorizedAccessException("رقم الهوية أو كلمة السر غير صحيحة");

            var members = await _unitOfWork.FamilyMembers.GetByFamilyIdAsync(family.Id);
            return MapToResponseDto(family, members);
        }

        public async Task<FamilyResponseDto?> GetByIdAsync(Guid id)
        {
            var family = await _unitOfWork.Families.GetWithMembersAsync(id);
            if (family == null) return null;

            return MapToResponseDto(family, family.Members);
        }

        public async Task<FamilyResponseDto> UpdateAsync(Guid id, UpdateFamilyDto dto)
        {
            var family = await _unitOfWork.Families.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("العائلة غير موجودة");

            // العائلة تقدر تعدّل فقط هذه البيانات
            family.PhoneNumber = dto.PhoneNumber;
            family.Governorate = dto.Governorate;
            family.Area = dto.Area;
            family.Camp = dto.Camp;
            family.SpecialCase = dto.SpecialCase;
            family.SpecialCaseDetails = dto.SpecialCaseDetails;
            family.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Families.Update(family);
            await _unitOfWork.SaveChangesAsync();

            var members = await _unitOfWork.FamilyMembers.GetByFamilyIdAsync(id);
            return MapToResponseDto(family, members);
        }

        public async Task VerifyFamilyAsync(Guid id)
        {
            var family = await _unitOfWork.Families.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("العائلة غير موجودة");

            family.IsVerified = true;
            family.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Families.Update(family);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<PagedResponseDto<FamilyResponseDto>> SearchAsync(
            string? searchTerm, string? governorate, string? area,
            bool? isVerified, int pageNumber = 1, int pageSize = 20)
        {
            var (data, totalCount) = await _unitOfWork.Families.SearchAsync(
                searchTerm, governorate, area, isVerified, pageNumber, pageSize);

            return new PagedResponseDto<FamilyResponseDto>
            {
                Data = data.Select(f => MapToResponseDto(f, f.Members)),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task DeleteAsync(Guid id)
        {
            var family = await _unitOfWork.Families.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("العائلة غير موجودة");

            _unitOfWork.Families.Delete(family);
            await _unitOfWork.SaveChangesAsync();
        }

        // ===== Mapping - تحويل Entity إلى DTO =====
        private static FamilyResponseDto MapToResponseDto(Family family, IEnumerable<FamilyMember> members)
        {
            return new FamilyResponseDto
            {
                Id = family.Id,
                FamilyHeadName = family.FamilyHeadName,
                NationalId = family.NationalId,
                PhoneNumber = family.PhoneNumber,
                Governorate = family.Governorate,
                Area = family.Area,
                Camp = family.Camp,
                MembersCount = family.MembersCount,
                SpecialCase = family.SpecialCase,
                SpecialCaseDetails = family.SpecialCaseDetails,
                IsVerified = family.IsVerified,
                RegisteredAt = family.RegisteredAt,
                Members = members.Select(m => new FamilyMemberResponseDto
                {
                    Id = m.Id,
                    FullName = m.FullName,
                    NationalId = m.NationalId,
                    DateOfBirth = m.DateOfBirth,
                    Gender = m.Gender,
                    IsHeadOfFamily = m.IsHeadOfFamily,
                    SpecialCase = m.SpecialCase,
                    SpecialCaseDetails = m.SpecialCaseDetails
                }).ToList()
            };
        }
    }
}