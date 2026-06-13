using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Employee;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeResponseDto?> GetByIdAsync(Guid id);
        Task<EmployeeFullResponseDto?> GetFullByIdAsync(Guid id); // SuperAdmin فقط
        Task<PagedResponseDto<EmployeeResponseDto>> GetAllAsync(
            string? searchTerm, string? department,
            int pageNumber = 1, int pageSize = 20);
        Task<EmployeeResponseDto> UpdateAsync(Guid id, UpdateEmployeeDto dto);
        Task UpdateSalaryAsync(Guid id, UpdateSalaryDto dto); // SuperAdmin فقط
        Task ToggleActiveAsync(Guid id);   // تفعيل / تعطيل الحساب
        Task DeleteAsync(Guid id);
    }
}