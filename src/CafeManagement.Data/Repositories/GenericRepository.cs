using System.Linq.Expressions;
using CafeManagement.Core.Interfaces;
using CafeManagement.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Data.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly CafeDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(CafeDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

    public IQueryable<T> Query() => _dbSet.AsQueryable();

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T entity) => _dbSet.Update(entity);

    public void Remove(T entity) => _dbSet.Remove(entity);
}
