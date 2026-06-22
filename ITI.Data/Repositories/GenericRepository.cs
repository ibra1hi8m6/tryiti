using System.Linq.Expressions;
using ITI.Data.DbContext;
using Microsoft.EntityFrameworkCore;

namespace ITI.Data.Repositories;

public class GenericRepository<T>(ITIContext context) : IGenericRepository<T> where T : class
{
    private readonly DbSet<T> _set = context.Set<T>();
    public Task<List<T>> GetAll() => _set.AsNoTracking().ToListAsync();
    public async Task<T?> GetById(params object[] keys) => await _set.FindAsync(keys);
    public Task<List<T>> Find(Expression<Func<T, bool>> predicate) => _set.AsNoTracking().Where(predicate).ToListAsync();
    public async Task Add(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Delete(T entity) => _set.Remove(entity);
    public Task<int> Save() => context.SaveChangesAsync();
}
