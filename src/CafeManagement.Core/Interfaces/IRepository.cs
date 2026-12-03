using System.Linq.Expressions;

namespace CafeManagement.Core.Interfaces;

/// <summary>
/// Generic Repository Interface chuẩn hóa các thao tác CRUD cho mọi thực thể.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> Query();
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}

public interface IUnitOfWork : IDisposable
{
    IRepository<Entities.Role> Roles { get; }
    IRepository<Entities.User> Users { get; }
    IRepository<Entities.Category> Categories { get; }
    IRepository<Entities.Product> Products { get; }
    IRepository<Entities.CafeTable> CafeTables { get; }
    IRepository<Entities.Order> Orders { get; }
    IRepository<Entities.OrderDetail> OrderDetails { get; }
    Task<int> SaveChangesAsync();
}
