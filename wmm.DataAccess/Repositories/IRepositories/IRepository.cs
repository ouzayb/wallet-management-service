using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T?>> GetAllAsync();

        // include properties will allow us to lazy load the properties of the entity
        // such as the navigation properties
        Task<IEnumerable<T?>> GetAllAsync(string includeProperties);
        Task<IEnumerable<T?>> GetAsync(Func<T, bool> predicate);
        Task<IEnumerable<T?>> GetAsync(Expression<Func<T, bool>> predicate, string includeProperties);
        Task<(IEnumerable<T?> Items, int TotalCount)> GetPaginatedAsync(Expression<Func<T, bool>> filter = null, int pageNumber = 1, int pageSize = 10);
        Task<(IEnumerable<T?> Items, int TotalCount)> GetPaginatedAsync(string includeProperties, Expression<Func<T, bool>> filter = null, int pageNumber = 1, int pageSize = 10);
        Task<T?> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> eventsRequirements);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        void DeleteRange(IEnumerable<T> entities);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Func<T, bool> predicate);
        Task<IEnumerable<T?>> GetLastAsync(int count, Expression<Func<T, bool>> predicate, string includeProperties);
        IQueryable<T?> GetQueryable();
    }
}