using System.Linq.Expressions;

namespace ITI.Data.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task<List<T>> GetAll();
    Task<T?> GetById(params object[] keys);
    Task<List<T>> Find(Expression<Func<T, bool>> predicate);
    Task Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<int> Save();
}
