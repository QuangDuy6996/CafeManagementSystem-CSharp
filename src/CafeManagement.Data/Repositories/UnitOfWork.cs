using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using CafeManagement.Data.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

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

    /// <summary>
    /// Lưu toàn bộ thay đổi trong một giao dịch. Khi CSDL từ chối (trùng khóa, vi phạm ràng buộc...),
    /// các thay đổi đang chờ sẽ bị hủy để DbContext không "kẹt" ở trạng thái lỗi cho các thao tác sau,
    /// và lỗi kỹ thuật được chuyển thành thông báo nghiệp vụ dễ hiểu.
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _context.ChangeTracker.Clear();
            throw new BusinessRuleException(TranslateDatabaseError(ex), ex);
        }
    }

    private static string TranslateDatabaseError(DbUpdateException ex) => ex switch
    {
        DbUpdateConcurrencyException => "Dữ liệu vừa bị thay đổi bởi người dùng khác. Vui lòng tải lại và thử lại.",
        { InnerException: SqlException { Number: 2601 or 2627 } } => "Dữ liệu bị trùng với bản ghi đã có (ví dụ: tên hoặc mã đã tồn tại).",
        { InnerException: SqlException { Number: 547 } } => "Thao tác vi phạm ràng buộc dữ liệu: bản ghi đang được sử dụng ở nơi khác hoặc giá trị không hợp lệ.",
        { InnerException: SqlException { Number: 2628 or 8152 } } => "Dữ liệu nhập vào dài hơn giới hạn cho phép.",
        _ => "Không thể lưu dữ liệu vào cơ sở dữ liệu. Vui lòng thử lại."
    };

    public void Dispose() => _context.Dispose();
}
