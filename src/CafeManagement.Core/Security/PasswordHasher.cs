using System.Security.Cryptography;
using System.Text;

namespace CafeManagement.Core.Security;

/// <summary>
/// Cung cấp cơ chế băm mật khẩu SHA-256 kèm salt và so sánh an toàn (constant-time).
/// </summary>
public static class PasswordHasher
{
    private const string DefaultSalt = "CafeSGU2026";

    public static string HashPassword(string plainPassword, string? salt = null)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
            throw new ArgumentException("Mật khẩu không được để trống.", nameof(plainPassword));

        string actualSalt = string.IsNullOrWhiteSpace(salt) ? DefaultSalt : salt;
        byte[] bytes = Encoding.UTF8.GetBytes($"{actualSalt}:{plainPassword}");
        byte[] hash = SHA256.HashData(bytes);
        return $"{actualSalt}${Convert.ToHexString(hash).ToLowerInvariant()}";
    }

    public static bool VerifyPassword(string plainPassword, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(plainPassword) || string.IsNullOrWhiteSpace(storedHash))
            return false;

        string[] parts = storedHash.Split('$', 2);
        if (parts.Length != 2)
            return false;

        string computed = HashPassword(plainPassword, parts[0]);
        byte[] a = Encoding.UTF8.GetBytes(computed);
        byte[] b = Encoding.UTF8.GetBytes(storedHash);
        return CryptographicOperations.FixedTimeEquals(a, b);
    }
}
