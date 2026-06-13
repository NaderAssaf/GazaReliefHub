using GazaReliefHub.Domain.Entities;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IFamilyRepository Families { get; }
        IFamilyMemberRepository FamilyMembers { get; }
        IVolunteerRepository Volunteers { get; }
        IAidRequestRepository AidRequests { get; }
        IInventoryRepository Inventory { get; }
        IGenericRepository<Distribution> Distributions { get; }
        IGenericRepository<Notification> Notifications { get; }
        IGenericRepository<SystemSettings> SystemSettings { get; }
        IGenericRepository<RefreshToken> RefreshTokens { get; }
        IGenericRepository<User> Users { get; }
        IGenericRepository<Employee> Employees { get; }
        IGenericRepository<AuditLog> AuditLogs { get; }
        // يحفظ كل التغييرات دفعة واحدة
        Task<int> SaveChangesAsync();

        // للعمليات الحساسة - مثل تسجيل عائلة + أفرادها معاً
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}