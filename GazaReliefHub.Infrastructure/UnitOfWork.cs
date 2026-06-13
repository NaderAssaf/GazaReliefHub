using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using GazaReliefHub.Infrastructure.Data;
using GazaReliefHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace GazaReliefHub.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;

        // ===== الـ Repositories =====
        public IFamilyRepository Families { get; }
        public IFamilyMemberRepository FamilyMembers { get; }
        public IVolunteerRepository Volunteers { get; }
        public IAidRequestRepository AidRequests { get; }
        public IInventoryRepository Inventory { get; }
        public IGenericRepository<Distribution> Distributions { get; }
        public IGenericRepository<Notification> Notifications { get; }
        public IGenericRepository<SystemSettings> SystemSettings { get; }
        public IGenericRepository<User> Users { get; }
        public IGenericRepository<Employee> Employees { get; }
        public IGenericRepository<RefreshToken> RefreshTokens { get; }

        public IGenericRepository<AuditLog> AuditLogs { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            // تهيئة كل الـ Repositories
            Families = new FamilyRepository(context);
            FamilyMembers = new FamilyMemberRepository(context);
            Volunteers = new VolunteerRepository(context);
            AidRequests = new AidRequestRepository(context);
            Inventory = new InventoryRepository(context);
            Distributions = new GenericRepository<Distribution>(context);
            Notifications = new GenericRepository<Notification>(context);
            SystemSettings = new GenericRepository<SystemSettings>(context);
            Users = new GenericRepository<User>(context);
            Employees = new GenericRepository<Employee>(context);
            RefreshTokens = new GenericRepository<RefreshToken>(context);
            AuditLogs = new GenericRepository<AuditLog>(context);


        }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public async Task BeginTransactionAsync()
            => _transaction = await _context.Database.BeginTransactionAsync();

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}