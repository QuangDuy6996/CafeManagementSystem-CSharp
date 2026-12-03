using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class OrderDetail
{
    public int OrderDetailId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; private set; }

    public Order? Order { get; set; }
    public Product? Product { get; set; }

    public decimal ComputedLineTotal => Quantity * UnitPrice;

    public void Validate()
    {
        if (ProductId <= 0)
            throw new ValidationException("Sản phẩm trong chi tiết đơn hàng không hợp lệ.");
        if (Quantity <= 0)
            throw new ValidationException("Số lượng sản phẩm phải lớn hơn 0.");
        if (UnitPrice < 0)
            throw new ValidationException("Đơn giá sản phẩm không được âm.");
    }
}
