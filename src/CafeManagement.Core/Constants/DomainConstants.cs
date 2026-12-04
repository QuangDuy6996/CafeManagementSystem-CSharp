namespace CafeManagement.Core.Constants;

/// <summary>
/// Trạng thái đơn hàng (giá trị được lưu trực tiếp trong CSDL nên tuyệt đối không đổi chuỗi).
/// Quy trình hợp lệ: Chờ xác nhận → Đang pha chế → Đã thanh toán; có thể Hủy khi đơn chưa thanh toán.
/// </summary>
public static class OrderStatuses
{
    public const string Pending = "Chờ xác nhận";
    public const string Preparing = "Đang pha chế";
    public const string Paid = "Đã thanh toán";
    public const string Cancelled = "Đã hủy";

    public static readonly string[] All = { Pending, Preparing, Paid, Cancelled };

    /// <summary>Đơn còn đang được phục vụ (chưa kết thúc).</summary>
    public static bool IsActive(string? status) => status is Pending or Preparing;

    /// <summary>Đơn đã kết thúc (thanh toán hoặc hủy) thì không được đổi trạng thái nữa.</summary>
    public static bool IsFinal(string? status) => status is Paid or Cancelled;

    /// <summary>Kiểm tra một bước chuyển trạng thái có đúng quy trình phục vụ hay không.</summary>
    public static bool CanTransition(string from, string to) => (from, to) switch
    {
        (Pending, Preparing or Paid or Cancelled) => true,
        (Preparing, Paid or Cancelled) => true,
        _ => false
    };
}

/// <summary>Loại đơn hàng.</summary>
public static class OrderTypes
{
    public const string DineIn = "Tại quán";
    public const string TakeAway = "Mang về";
    public const string Online = "Đặt Web";

    public static readonly string[] All = { DineIn, TakeAway, Online };
}

/// <summary>Trạng thái bàn phục vụ.</summary>
public static class TableStatuses
{
    public const string Available = "Trống";
    public const string Occupied = "Đang phục vụ";
    public const string Reserved = "Đã đặt";

    public static readonly string[] All = { Available, Occupied, Reserved };
}

/// <summary>Tên vai trò người dùng.</summary>
public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    /// <summary>Khách hàng đăng ký trên Web: chỉ đặt món và xem đơn của mình, không đăng nhập được app quản lý.</summary>
    public const string Customer = "Customer";

    public static bool IsBackOffice(string? role) => role is Admin or Staff;
}
