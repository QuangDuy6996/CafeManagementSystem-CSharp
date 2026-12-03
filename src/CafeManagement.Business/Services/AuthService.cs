using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using CafeManagement.Core.Security;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;

    public AuthService(IUnitOfWork uow) => _uow = uow;

    public async Task<User> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");

        var user = await _uow.Users.Query()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username.Trim());

        if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
            throw new AuthenticationException("Tên đăng nhập hoặc mật khẩu không chính xác.");

        if (!user.IsActive)
            throw new AuthenticationException("Tài khoản này đã bị vô hiệu hóa. Vui lòng liên hệ quản trị viên.");

        return user;
    }

    public async Task<List<User>> GetAllUsersAsync()
        => await _uow.Users.Query().Include(u => u.Role).OrderBy(u => u.UserId).ToListAsync();

    public async Task<List<Role>> GetAllRolesAsync()
        => await _uow.Roles.Query().OrderBy(r => r.RoleId).ToListAsync();

    public async Task<User> CreateUserAsync(User user, string plainPassword)
    {
        if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
            throw new ValidationException("Mật khẩu phải có ít nhất 6 ký tự.");

        bool exists = await _uow.Users.Query().AnyAsync(u => u.Username == user.Username.Trim());
        if (exists)
            throw new BusinessRuleException($"Tên đăng nhập '{user.Username}' đã tồn tại.");

        user.Username = user.Username.Trim();
        user.PasswordHash = PasswordHasher.HashPassword(plainPassword);
        user.Validate();

        await _uow.Users.AddAsync(user);
        await _uow.SaveChangesAsync();
        return user;
    }

    public async Task UpdateUserAsync(User user, string? newPlainPassword = null)
    {
        var existing = await _uow.Users.GetByIdAsync(user.UserId)
            ?? throw new NotFoundException("Nhân viên", user.UserId);

        existing.FullName = user.FullName.Trim();
        existing.Phone = user.Phone?.Trim();
        existing.Email = user.Email?.Trim();
        existing.RoleId = user.RoleId;
        existing.IsActive = user.IsActive;

        if (!string.IsNullOrWhiteSpace(newPlainPassword))
        {
            if (newPlainPassword.Length < 6)
                throw new ValidationException("Mật khẩu mới phải có ít nhất 6 ký tự.");
            existing.PasswordHash = PasswordHasher.HashPassword(newPlainPassword);
        }

        existing.Validate();
        _uow.Users.Update(existing);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int userId)
    {
        var existing = await _uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("Nhân viên", userId);

        if (existing.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            throw new BusinessRuleException("Không thể xóa tài khoản quản trị mặc định 'admin'.");

        _uow.Users.Remove(existing);
        await _uow.SaveChangesAsync();
    }
}
