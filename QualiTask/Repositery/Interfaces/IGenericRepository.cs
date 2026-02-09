using System.Linq.Expressions;
namespace QualiTask.Repositery.interfaces;
public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> FindAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> FindAllAsync(Expression<Func<T, bool>> predicate); // بدون Task
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task Saving();
}