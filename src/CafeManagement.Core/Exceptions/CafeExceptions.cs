namespace CafeManagement.Core.Exceptions;

/// <summary>
/// Ngoại lệ gốc cho toàn bộ hệ thống quản lý quán cà phê.
/// Mọi lỗi nghiệp vụ đều kế thừa lớp này để tầng giao diện hiển thị thông báo thân thiện.
/// </summary>
public abstract class CafeAppException : Exception
{
    protected CafeAppException(string message) : base(message) { }
    protected CafeAppException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Ngoại lệ khi dữ liệu đầu vào không hợp lệ.
/// </summary>
public class ValidationException : CafeAppException
{
    public ValidationException(string message) : base(message) { }
}

/// <summary>
/// Ngoại lệ khi không tìm thấy thực thể trong CSDL.
/// </summary>
public class NotFoundException : CafeAppException
{
    public NotFoundException(string entityName, object key)
        : base($"Không tìm thấy {entityName} với mã '{key}'. Dữ liệu có thể đã bị xóa — vui lòng tải lại danh sách.") { }
}

/// <summary>
/// Ngoại lệ khi xác thực hoặc phân quyền thất bại.
/// </summary>
public class AuthenticationException : CafeAppException
{
    public AuthenticationException(string message) : base(message) { }
}

/// <summary>
/// Ngoại lệ vi phạm quy tắc nghiệp vụ (ví dụ: xóa danh mục đang có sản phẩm).
/// </summary>
public class BusinessRuleException : CafeAppException
{
    public BusinessRuleException(string message) : base(message) { }
    public BusinessRuleException(string message, Exception innerException) : base(message, innerException) { }
}
