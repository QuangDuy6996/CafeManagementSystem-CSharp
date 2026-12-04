using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace CafeManagement.Core.Security;

/// <summary>
/// Băm mật khẩu bằng PBKDF2-SHA256 với salt ngẫu nhiên riêng cho từng tài khoản và so sánh constant-time.
/// Định dạng lưu trữ: <c>PBKDF2$&lt;số vòng lặp&gt;$&lt;salt base64&gt;$&lt;hash base64&gt;</c>.
/// Vẫn xác thực được định dạng cũ <c>salt$sha256hex</c> (dữ liệu mẫu trong script SQL);
/// tài khoản dùng định dạng cũ sẽ được nâng cấp tự động ở lần đăng nhập thành công kế tiếp.
/// </summary>
public static class PasswordHasher
{
    private const string Pbkdf2Prefix = "PBKDF2";
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    public static string HashPassword(string plainPassword)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
            throw new ArgumentException("Mật khẩu không được để trống.", nameof(plainPassword));

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(plainPassword, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
        return string.Join('$', Pbkdf2Prefix, Iterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt), Convert.ToBase64String(key));
    }

    public static bool VerifyPassword(string plainPassword, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(plainPassword) || string.IsNullOrWhiteSpace(storedHash))
            return false;

        string[] parts = storedHash.Split('$');
        try
        {
            if (parts.Length == 4 && parts[0] == Pbkdf2Prefix)
            {
                int iterations = int.Parse(parts[1], CultureInfo.InvariantCulture);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(plainPassword, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }

            if (parts.Length == 2)
            {
                byte[] expected = Encoding.UTF8.GetBytes(storedHash);
                byte[] actual = Encoding.UTF8.GetBytes(HashLegacy(plainPassword, parts[0]));
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
        }
        catch (FormatException)
        {
            // Chuỗi hash hỏng/không đúng định dạng → coi như sai mật khẩu.
        }

        return false;
    }

    /// <summary>Cho biết hash đang ở định dạng cũ (SHA-256) và nên được băm lại bằng PBKDF2.</summary>
    public static bool NeedsRehash(string storedHash)
        => !storedHash.StartsWith(Pbkdf2Prefix + "$", StringComparison.Ordinal);

    /// <summary>Thuật toán cũ: SHA-256("salt:matkhau") – chỉ dùng để xác thực dữ liệu đã có.</summary>
    private static string HashLegacy(string plainPassword, string salt)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{salt}:{plainPassword}"));
        return $"{salt}${Convert.ToHexString(hash).ToLowerInvariant()}";
    }
}
