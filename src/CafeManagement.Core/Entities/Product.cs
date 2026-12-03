using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class Product : BaseEntity
{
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
        if (string.IsNullOrWhiteSpace(ProductName))
            throw new ValidationException("Tên sản phẩm không được để trống.");
        if (CategoryId <= 0)
            throw new ValidationException("Vui lòng chọn danh mục hợp lệ cho sản phẩm.");
        if (Price < 0)
            throw new ValidationException("Giá sản phẩm không được âm.");
    }
}
