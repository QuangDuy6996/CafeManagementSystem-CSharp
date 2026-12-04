using CafeManagement.Core.Common;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class Product : BaseEntity
{
    public const decimal MinPrice = 1_000m;
    public const decimal MaxPrice = 10_000_000m;

    private decimal _price;

    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int CategoryId { get; set; }

    /// <summary>
    /// Đóng gói (Encapsulation) giá bán: không cho phép gán giá âm.
    /// </summary>
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
                throw new ValidationException("Giá bán sản phẩm không được nhỏ hơn 0.");
            _price = value;
        }
    }

    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public bool IsAvailable { get; set; } = true;

    public Category? Category { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public override void Validate()
    {
        DomainRules.Required(ProductName, "Tên sản phẩm");
        DomainRules.MaxLength(ProductName, 150, "Tên sản phẩm");
        if (CategoryId <= 0)
            throw new ValidationException("Vui lòng chọn danh mục hợp lệ cho sản phẩm.");
        if (Price < MinPrice || Price > MaxPrice)
            throw new ValidationException($"Giá bán phải từ {MinPrice:#,##0} đ đến {MaxPrice:#,##0} đ.");
        if (Price % 500 != 0)
            throw new ValidationException("Giá bán phải là bội số của 500 đ (VD: 25.000 đ, 32.500 đ).");
        DomainRules.MaxLength(ImageUrl, 500, "Đường dẫn ảnh");
        DomainRules.MaxLength(Description, 500, "Mô tả sản phẩm");
    }
}
