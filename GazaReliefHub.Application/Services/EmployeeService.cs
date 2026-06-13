using GazaReliefHub.Application.DTOs.Common;
using GazaReliefHub.Application.DTOs.Employee;
using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
        {
            // التحقق من رقم الهوية
            var exists = await _unitOfWork.Users.ExistsAsync(
                x => x.NationalId == dto.NationalId);

            if (exists)
                throw new InvalidOperationException(
                    $"رقم الهوية {dto.NationalId} مسجل مسبقاً");

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // إنشاء حساب المستخدم
                var user = new User
                {
                    FullName = dto.FullName,
                    NationalId = dto.NationalId,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    PhoneNumber = dto.PhoneNumber,
                    Role = dto.Role,
                    IsActive = true
                };
                await _unitOfWork.Users.AddAsync(user);

                // إنشاء بيانات الموظف
                var employee = new Employee
                {
                    UserId = user.Id,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    Address = dto.Address,
                    EmergencyContact = dto.EmergencyContact,
                    JobTitle = dto.JobTitle,
                    Department = dto.Department,
                    HireDate = dto.HireDate,
                    Salary = dto.Salary,
                    BankAccount = dto.BankAccount,
                    Qualifications = dto.Qualifications,
                    PreviousExperience = dto.PreviousExperience,
                    Notes = dto.Notes
                };
                await _unitOfWork.Employees.AddAsync(employee);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return MapToDto(user, employee);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(Guid id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);
            if (employee == null) return null;

            var user = await _unitOfWork.Users.GetByIdAsync(employee.UserId);
            if (user == null) return null;

            return MapToDto(user, employee);
        }

        public async Task<EmployeeFullResponseDto?> GetFullByIdAsync(Guid id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);
            if (employee == null) return null;

            var user = await _unitOfWork.Users.GetByIdAsync(employee.UserId);
            if (user == null) return null;

            return MapToFullDto(user, employee);
        }

        public async Task<PagedResponseDto<EmployeeResponseDto>> GetAllAsync(
            string? searchTerm, string? department,
            int pageNumber = 1, int pageSize = 20)
        {
            var (employees, totalCount) = await _unitOfWork.Employees.GetPagedAsync(
                pageNumber, pageSize,
                predicate: e =>
                    (string.IsNullOrEmpty(department) || e.Department == department));

            var result = new List<EmployeeResponseDto>();
            foreach (var emp in employees)
            {
                var user = await _unitOfWork.Users.GetByIdAsync(emp.UserId);
                if (user == null) continue;

                // فلترة البحث بالاسم أو الهوية
                if (!string.IsNullOrWhiteSpace(searchTerm))
                    if (!user.FullName.Contains(searchTerm) &&
                        !user.NationalId.Contains(searchTerm))
                        continue;

                result.Add(MapToDto(user, emp));
            }

            return new PagedResponseDto<EmployeeResponseDto>
            {
                Data = result,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<EmployeeResponseDto> UpdateAsync(Guid id, UpdateEmployeeDto dto)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الموظف غير موجود");

            var user = await _unitOfWork.Users.GetByIdAsync(employee.UserId)
                ?? throw new KeyNotFoundException("حساب الموظف غير موجود");

            // تحديث بيانات الحساب
            user.PhoneNumber = dto.PhoneNumber;
            user.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Users.Update(user);

            // تحديث بيانات الموظف
            employee.Address = dto.Address;
            employee.EmergencyContact = dto.EmergencyContact;
            employee.JobTitle = dto.JobTitle;
            employee.Department = dto.Department;
            employee.Qualifications = dto.Qualifications;
            employee.PreviousExperience = dto.PreviousExperience;
            employee.Notes = dto.Notes;
            employee.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Employees.Update(employee);

            await _unitOfWork.SaveChangesAsync();
            return MapToDto(user, employee);
        }

        public async Task UpdateSalaryAsync(Guid id, UpdateSalaryDto dto)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الموظف غير موجود");

            employee.Salary = dto.Salary;
            employee.BankAccount = dto.BankAccount;
            employee.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Employees.Update(employee);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ToggleActiveAsync(Guid id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الموظف غير موجود");

            var user = await _unitOfWork.Users.GetByIdAsync(employee.UserId)
                ?? throw new KeyNotFoundException("حساب الموظف غير موجود");

            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("الموظف غير موجود");

            var user = await _unitOfWork.Users.GetByIdAsync(employee.UserId)
                ?? throw new KeyNotFoundException("حساب الموظف غير موجود");

            _unitOfWork.Employees.Delete(employee);
            _unitOfWork.Users.Delete(user);
            await _unitOfWork.SaveChangesAsync();
        }

        // ===== Mapping =====
        private static EmployeeResponseDto MapToDto(User user, Employee emp) => new()
        {
            Id = emp.Id,
            UserId = user.Id,
            FullName = user.FullName,
            NationalId = user.NationalId,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
            DateOfBirth = emp.DateOfBirth,
            Gender = emp.Gender,
            Address = emp.Address,
            EmergencyContact = emp.EmergencyContact,
            JobTitle = emp.JobTitle,
            Department = emp.Department,
            HireDate = emp.HireDate,
            Qualifications = emp.Qualifications,
            PreviousExperience = emp.PreviousExperience,
            Notes = emp.Notes,
            CvFilePath = emp.CvFilePath,
            ProfileImagePath = emp.ProfileImagePath
        };

        private static EmployeeFullResponseDto MapToFullDto(User user, Employee emp) => new()
        {
            Id = emp.Id,
            UserId = user.Id,
            FullName = user.FullName,
            NationalId = user.NationalId,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
            DateOfBirth = emp.DateOfBirth,
            Gender = emp.Gender,
            Address = emp.Address,
            EmergencyContact = emp.EmergencyContact,
            JobTitle = emp.JobTitle,
            Department = emp.Department,
            HireDate = emp.HireDate,
            Qualifications = emp.Qualifications,
            PreviousExperience = emp.PreviousExperience,
            Notes = emp.Notes,
            CvFilePath = emp.CvFilePath,
            ProfileImagePath = emp.ProfileImagePath,
            Salary = emp.Salary,             // فقط في الرد الكامل
            BankAccount = emp.BankAccount    // فقط في الرد الكامل
        };
    }
}