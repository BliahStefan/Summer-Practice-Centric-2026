using System.Linq.Expressions;

namespace SP2026.Infrastructure.Repositories.Interfaces;

public interface IRepository<T> where T : class
{
    T GetById(Guid id);
    Task<T> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
    IEnumerable<T> Find(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties);
    void Add(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task SaveChangesAsync();
}
