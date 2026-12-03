using CafeManagement.Core.Entities;
using CafeManagement.Core.Interfaces;
using CafeManagement.Data.Context;

namespace CafeManagement.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly CafeDbContext _context;

    public UnitOfWork(CafeDbContext context)
    {
        _context = context;
        Roles = new GenericRepository<Role>(_context);
        Users = new GenericRepository<User>(_context);
        Categories = new GenericRepository<Category>(_context);
        Products = new GenericRepository<Product>(_context);
        CafeTables = new GenericRepository<CafeTable>(_context);
        Orders = new GenericRepository<Order>(_context);
        OrderDetails = new GenericRepository<OrderDetail>(_context);
    }

    public IRepository<Role> Roles { get; }
    public IRepository<User> Users { get; }
    public IRepository<Category> Categories { get; }
    public IRepository<Product> Products { get; }
    public IRepository<CafeTable> CafeTables { get; }
    public IRepository<Order> Orders { get; }
    public IRepository<OrderDetail> OrderDetails { get; }

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
