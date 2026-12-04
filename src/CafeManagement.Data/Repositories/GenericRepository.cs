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

    /// <summary>
    /// Lấy thực thể theo khóa chính để chỉnh sửa (có theo dõi thay đổi).
    /// Nếu thực thể đã nằm sẵn trong bộ nhớ đệm của DbContext (ứng dụng Desktop giữ DbContext suốt vòng đời form),
    /// dữ liệu sẽ được nạp lại từ CSDL để tránh ghi đè lên thay đổi của người dùng/ứng dụng khác (ví dụ Web).
    /// </summary>
    public async Task<T?> GetByIdAsync(int id)
    {
        var tracked = _dbSet.Local.FindEntry(id);
        if (tracked is { State: EntityState.Unchanged })
            await tracked.ReloadAsync();

        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

    public IQueryable<T> Query() => _dbSet.AsQueryable();

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T entity) => _dbSet.Update(entity);

    public void Remove(T entity) => _dbSet.Remove(entity);
}
