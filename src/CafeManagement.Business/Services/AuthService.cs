using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using CafeManagement.Core.Security;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class AuthService : IAuthService
{
    private const string DefaultAdminUsername = "admin";
    private readonly IUnitOfWork _uow;

    public AuthService(IUnitOfWork uow) => _uow = uow;

    public async Task<User> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");

        string name = username.Trim();
        var user = await _uow.Users.Query()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == name);

        if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
            throw new AuthenticationException("Tên đăng nhập hoặc mật khẩu không chính xác.");

        if (!user.IsActive)
            throw new AuthenticationException("Tài khoản này đã bị vô hiệu hóa. Vui lòng liên hệ quản trị viên.");

        if (PasswordHasher.NeedsRehash(user.PasswordHash))
        {
            // Nâng cấp mật khẩu định dạng cũ (SHA-256) lên PBKDF2 ngay khi người dùng đăng nhập đúng.
            user.PasswordHash = PasswordHasher.HashPassword(password);
            try { await _uow.SaveChangesAsync(); }
            catch (BusinessRuleException) { /* Không chặn đăng nhập nếu việc nâng cấp hash thất bại. */ }
        }

        return user;
    }

    public async Task<List<User>> GetAllUsersAsync(bool includeCustomers = false)
        => await _uow.Users.Query().AsNoTracking().Include(u => u.Role)
            .Where(u => includeCustomers || u.Role == null || u.Role.RoleName != RoleNames.Customer)
            .OrderBy(u => u.UserId).ToListAsync();

    public async Task<List<Role>> GetAllRolesAsync()
        => await _uow.Roles.Query().AsNoTracking()
            .Where(r => r.RoleName != RoleNames.Customer)
            .OrderBy(r => r.RoleId).ToListAsync();

    /// <summary>Khách hàng tự đăng ký tài khoản trên Website (luôn mang vai trò Customer).</summary>
    public async Task<User> RegisterCustomerAsync(User customer, string plainPassword)
    {
        if (string.IsNullOrWhiteSpace(customer.Phone))
            throw new ValidationException("Vui lòng nhập số điện thoại (dùng để tra cứu lịch sử đơn hàng).");

        var role = await _uow.Roles.Query().FirstOrDefaultAsync(r => r.RoleName == RoleNames.Customer)
            ?? throw new BusinessRuleException("Hệ thống chưa cấu hình vai trò khách hàng. Vui lòng khởi động lại Website.");

        customer.RoleId = role.RoleId;
        customer.IsActive = true;
        string phone = DomainRules.NormalizePhone(customer.Phone)!;
        if (await _uow.Users.Query().AnyAsync(u => u.Phone == phone && u.Role != null && u.Role.RoleName == RoleNames.Customer))
            throw new BusinessRuleException("Số điện thoại này đã được dùng để đăng ký tài khoản khác.");

        return await CreateUserAsync(customer, plainPassword);
    }

    /// <summary>Người dùng tự cập nhật thông tin cá nhân (không đổi được vai trò / trạng thái).</summary>
    public async Task UpdateProfileAsync(int userId, string fullName, string? phone, string? email)
    {
        var existing = await _uow.Users.Query().Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            ?? throw new NotFoundException("Tài khoản", userId);

        string? normalizedPhone = DomainRules.NormalizePhone(phone);
        bool isCustomer = existing.Role?.RoleName == RoleNames.Customer;
        if (isCustomer && normalizedPhone == null)
            throw new ValidationException("Vui lòng nhập số điện thoại.");
        if (isCustomer && await _uow.Users.Query().AnyAsync(u => u.UserId != userId && u.Phone == normalizedPhone
                                                                  && u.Role != null && u.Role.RoleName == RoleNames.Customer))
            throw new BusinessRuleException("Số điện thoại này đã được dùng cho tài khoản khác.");

        var draft = new User
        {
            Username = existing.Username,
            PasswordHash = existing.PasswordHash,
            RoleId = existing.RoleId,
            FullName = DomainRules.CollapseSpaces(fullName),
            Phone = normalizedPhone,
            Email = DomainRules.NormalizeEmail(email)
        };
        draft.Validate();

        existing.FullName = draft.FullName;
        existing.Phone = draft.Phone;
        existing.Email = draft.Email;
        await _uow.SaveChangesAsync();
    }

    public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var existing = await _uow.Users.GetByIdAsync(userId) ?? throw new NotFoundException("Tài khoản", userId);
        if (string.IsNullOrEmpty(currentPassword) || !PasswordHasher.VerifyPassword(currentPassword, existing.PasswordHash))
            throw new ValidationException("Mật khẩu hiện tại không đúng.");
        User.ValidatePlainPassword(newPassword);
        if (currentPassword == newPassword)
            throw new ValidationException("Mật khẩu mới phải khác mật khẩu hiện tại.");

        existing.PasswordHash = PasswordHasher.HashPassword(newPassword);
        await _uow.SaveChangesAsync();
    }

    public async Task<User> CreateUserAsync(User user, string plainPassword)
    {
        User.ValidatePlainPassword(plainPassword);

        user.Username = user.Username?.Trim() ?? string.Empty;
        user.FullName = DomainRules.CollapseSpaces(user.FullName);
        user.Phone = DomainRules.NormalizePhone(user.Phone);
        user.Email = DomainRules.NormalizeEmail(user.Email);
        user.PasswordHash = PasswordHasher.HashPassword(plainPassword);
        user.Validate();

        await EnsureRoleExistsAsync(user.RoleId);
        if (await _uow.Users.Query().AnyAsync(u => u.Username == user.Username))
            throw new BusinessRuleException($"Tên đăng nhập '{user.Username}' đã tồn tại.");

        await _uow.Users.AddAsync(user);
        await _uow.SaveChangesAsync();
        return user;
    }

    public async Task UpdateUserAsync(User user, string? newPlainPassword = null)
    {
        bool changePassword = !string.IsNullOrWhiteSpace(newPlainPassword);
        if (changePassword)
            User.ValidatePlainPassword(newPlainPassword);

        var existing = await _uow.Users.GetByIdAsync(user.UserId)
            ?? throw new NotFoundException("Nhân viên", user.UserId);

        // Kiểm tra toàn bộ dữ liệu mới trên một bản nháp TRƯỚC khi sửa thực thể đang được theo dõi,
        // để nếu dữ liệu sai thì không có thay đổi "dở dang" nào bị lưu nhầm ở thao tác sau.
        var draft = new User
        {
            UserId = existing.UserId,
            Username = existing.Username,
            PasswordHash = existing.PasswordHash,
            FullName = DomainRules.CollapseSpaces(user.FullName),
            Phone = DomainRules.NormalizePhone(user.Phone),
            Email = DomainRules.NormalizeEmail(user.Email),
            RoleId = user.RoleId,
            IsActive = user.IsActive
        };
        draft.Validate();
        await EnsureRoleExistsAsync(draft.RoleId);

        bool losesAdminRights = existing.IsActive && await IsAdminRoleAsync(existing.RoleId)
                                && (!draft.IsActive || !await IsAdminRoleAsync(draft.RoleId));
        if (losesAdminRights)
            await EnsureAnotherActiveAdminAsync(existing.UserId);

        existing.FullName = draft.FullName;
        existing.Phone = draft.Phone;
        existing.Email = draft.Email;
        existing.RoleId = draft.RoleId;
        existing.IsActive = draft.IsActive;
        if (changePassword)
            existing.PasswordHash = PasswordHasher.HashPassword(newPlainPassword!);

        await _uow.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int userId)
    {
        var existing = await _uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("Nhân viên", userId);

        if (existing.Username.Equals(DefaultAdminUsername, StringComparison.OrdinalIgnoreCase))
            throw new BusinessRuleException("Không thể xóa tài khoản quản trị mặc định 'admin'.");

        if (await _uow.Orders.Query().AnyAsync(o => o.UserId == userId))
            throw new BusinessRuleException("Nhân viên này đã xử lý đơn hàng nên không thể xóa (để bảo toàn lịch sử). " +
                                            "Hãy bỏ chọn 'Đang kích hoạt' để vô hiệu hóa tài khoản.");

        if (existing.IsActive && await IsAdminRoleAsync(existing.RoleId))
            await EnsureAnotherActiveAdminAsync(existing.UserId);

        _uow.Users.Remove(existing);
        await _uow.SaveChangesAsync();
    }

    private async Task EnsureRoleExistsAsync(int roleId)
    {
        if (!await _uow.Roles.Query().AnyAsync(r => r.RoleId == roleId))
            throw new ValidationException("Vai trò được chọn không tồn tại.");
    }

    private Task<bool> IsAdminRoleAsync(int roleId)
        => _uow.Roles.Query().AnyAsync(r => r.RoleId == roleId && r.RoleName == RoleNames.Admin);

    /// <summary>Đảm bảo hệ thống luôn còn ít nhất một Admin hoạt động (tránh tự khóa toàn bộ quyền quản trị).</summary>
    private async Task EnsureAnotherActiveAdminAsync(int excludedUserId)
    {
        bool hasAnotherAdmin = await _uow.Users.Query()
            .AnyAsync(u => u.UserId != excludedUserId && u.IsActive && u.Role != null && u.Role.RoleName == RoleNames.Admin);
        if (!hasAnotherAdmin)
            throw new BusinessRuleException("Hệ thống phải còn ít nhất một tài khoản Admin đang hoạt động.");
    }
}
