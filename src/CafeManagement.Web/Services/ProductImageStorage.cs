using CafeManagement.Core.Exceptions;

namespace CafeManagement.Web.Services;

/// <summary>
/// Lưu ảnh món ăn do Admin tải lên vào wwwroot/images/products.
/// Kiểm tra dung lượng và "chữ ký" nhị phân của file (không chỉ dựa vào đuôi file) để chặn file giả mạo ảnh.
/// </summary>
public sealed class ProductImageStorage
{
    public const long MaxBytes = 2 * 1024 * 1024;
    public const string AcceptAttribute = ".jpg,.jpeg,.png,.webp,.gif";
    private const string Folder = "images/products";

    private readonly IWebHostEnvironment _env;

    public ProductImageStorage(IWebHostEnvironment env) => _env = env;

    /// <summary>Lưu file và trả về đường dẫn web (VD: /images/products/2f9c….jpg).</summary>
    public async Task<string> SaveAsync(IFormFile file)
    {
        if (file.Length == 0)
            throw new ValidationException("File ảnh đang trống.");
        if (file.Length > MaxBytes)
            throw new ValidationException("Ảnh tối đa 2 MB. Vui lòng chọn ảnh nhỏ hơn.");

        byte[] header = new byte[12];
        await using (var stream = file.OpenReadStream())
        {
            int read = await stream.ReadAsync(header);
            if (read < header.Length)
                throw new ValidationException("File ảnh không hợp lệ.");
        }

        string extension = DetectExtension(header)
            ?? throw new ValidationException("Chỉ nhận ảnh định dạng JPG, PNG, WEBP hoặc GIF.");

        string directory = Path.Combine(_env.WebRootPath, Folder.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(directory);
        string fileName = $"{Guid.NewGuid():N}{extension}";
        await using (var target = File.Create(Path.Combine(directory, fileName)))
            await file.CopyToAsync(target);

        return $"/{Folder}/{fileName}";
    }

    /// <summary>Xóa ảnh đã tải lên trước đó (chỉ xóa file nằm trong thư mục ảnh món, không đụng tới ảnh khác).</summary>
    public void TryDelete(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith($"/{Folder}/", StringComparison.OrdinalIgnoreCase))
            return;
        string fileName = Path.GetFileName(imageUrl);
        string path = Path.Combine(_env.WebRootPath, Folder.Replace('/', Path.DirectorySeparatorChar), fileName);
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (IOException) { /* File đang bị khóa: bỏ qua, không ảnh hưởng dữ liệu. */ }
    }

    private static string? DetectExtension(byte[] h)
    {
        if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";
        if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return ".png";
        if (h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x38) return ".gif";
        if (h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46 && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50)
            return ".webp";
        return null;
    }
}
