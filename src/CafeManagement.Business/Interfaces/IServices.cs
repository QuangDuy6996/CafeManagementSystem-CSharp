using CafeManagement.Core.DTOs;
using CafeManagement.Core.Entities;

namespace CafeManagement.Business.Interfaces;

public interface IAuthService
{
    Task<User> LoginAsync(string username, string password);
    Task<List<User>> GetAllUsersAsync();
    Task<List<Role>> GetAllRolesAsync();
    Task<User> CreateUserAsync(User user, string plainPassword);
    Task UpdateUserAsync(User user, string? newPlainPassword = null);
    Task DeleteUserAsync(int userId);
}

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(bool activeOnly = false);
    Task<Category?> GetByIdAsync(int id);
    Task<Category> CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
}

public interface IProductService
{
    Task<List<Product>> GetAllAsync(int? categoryId = null, string? keyword = null, bool availableOnly = false);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}

public interface ITableService
{
    Task<List<CafeTable>> GetAllAsync();
    Task<CafeTable?> GetByIdAsync(int id);
    Task<CafeTable> CreateAsync(CafeTable table);
    Task UpdateAsync(CafeTable table);
    Task UpdateStatusAsync(int tableId, string status);
    Task DeleteAsync(int id);
}

public interface IOrderService
{
    event EventHandler<OrderChangedEventArgs>? OrderStatusChanged;
    Task<List<Order>> GetAllAsync(string? status = null, string? keyword = null);
    Task<List<Order>> SearchOrdersAsync(string keyword);
    Task<List<Order>> SearchOrdersAsync(DateTime fromDate, DateTime toDate, string? status = null);
    Task<Order?> GetByIdAsync(int orderId);
    Task<Order?> GetByCodeAsync(string orderCode);
    Task<Order> CreateOrderAsync(Order order);
    Task UpdateStatusAsync(int orderId, string newStatus, int? processedByUserId = null);
}

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
    Task<List<DailyRevenueDto>> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task<List<BestSellingProductDto>> GetBestSellingProductsAsync(int topN = 5);
}
