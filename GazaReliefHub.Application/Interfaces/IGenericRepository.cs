using GazaReliefHub.Domain.Entities;
using System.Linq.Expressions;

namespace GazaReliefHub.Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        // ===== استعلامات =====
        Task<T?> GetByIdAsync(Guid id);

        Task<IEnumerable<T>> GetAllAsync();

        // تصفية مخصصة - مثال: GetAllAsync(x => x.IsVerified == true)
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate);

        // للصفحات - مهم جداً لـ 500 ألف عائلة
        Task<(IEnumerable<T> Data, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            string? includeProperties = null); // مثال: "Members,AidRequests"

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

        // ===== أوامر =====
        Task AddAsync(T entity);

        Task AddRangeAsync(IEnumerable<T> entities); // إضافة أفراد العائلة دفعة واحدة

        void Update(T entity);

        void Delete(T entity); // حذف ناعم - يغير IsDeleted فقط

        void DeleteRange(IEnumerable<T> entities);
    }
}