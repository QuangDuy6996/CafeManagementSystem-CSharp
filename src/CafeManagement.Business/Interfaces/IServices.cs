using CafeManagement.Core.DTOs;
using CafeManagement.Core.Entities;

namespace CafeManagement.Business.Interfaces;

public interface IAuthService
{
    Task<User> LoginAsync(string username, string password);
    /// <summary>Danh sách tài khoản; mặc định chỉ nhân viên/quản trị (không gồm khách hàng đăng ký trên Web).</summary>
    Task<List<User>> GetAllUsersAsync(bool includeCustomers = false);
    /// <summary>Các vai trò dành cho nhân sự (Admin, Staff); khách hàng chỉ tự đăng ký trên Web.</summary>
    Task<List<Role>> GetAllRolesAsync();
    Task<User> RegisterCustomerAsync(User customer, string plainPassword);
    Task UpdateProfileAsync(int userId, string fullName, string? phone, string? email);
    Task ChangePasswordAsync(int userId, string currentPassword, string newPassword);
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
    Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids);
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
    Task<List<Order>> GetActiveOrdersAsync();
    Task<List<Order>> SearchOrdersAsync(string keyword);
    Task<List<Order>> SearchOrdersAsync(DateTime fromDate, DateTime toDate, string? status = null);
    Task<Order?> GetByIdAsync(int orderId);
    Task<Order?> GetByCodeAsync(string? orderCode);
    /// <summary>Lịch sử đơn của khách hàng (đối chiếu theo số điện thoại đã đặt hàng).</summary>
    Task<List<Order>> GetByCustomerPhoneAsync(string? phone);
    Task<Order> CreateOrderAsync(Order order);
    Task UpdateStatusAsync(int orderId, string newStatus, int? processedByUserId = null);
    /// <summary>Khách tự hủy đơn của chính mình (khớp số điện thoại) khi quán chưa xác nhận.</summary>
    Task CancelByCustomerAsync(string orderCode, string? customerPhone);
}

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
    Task<List<DailyRevenueDto>> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task<List<BestSellingProductDto>> GetBestSellingProductsAsync(int topN = 5, DateTime? fromDate = null, DateTime? toDate = null);
}
