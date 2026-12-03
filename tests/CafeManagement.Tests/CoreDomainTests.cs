using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Security;
using Xunit;

namespace CafeManagement.Tests;

public class CoreDomainTests
{
    [Fact]
    public void PasswordHasher_ShouldVerifyValidPassword_AndRejectInvalidPassword()
    {
        string hash = PasswordHasher.HashPassword("Admin@123");
        Assert.True(PasswordHasher.VerifyPassword("Admin@123", hash));
        Assert.False(PasswordHasher.VerifyPassword("WrongPass", hash));
    }

    [Fact]
    public void Product_NegativePrice_ShouldThrowValidationException()
    {
        var product = new Product { ProductName = "Cà phê test", CategoryId = 1 };
        Assert.Throws<ValidationException>(() => product.Price = -1000);
    }

    [Fact]
    public void Order_RecalculateTotal_ShouldReturnExactSum()
    {
        var order = new Order
        {
            OrderCode = "ORDTEST001",
            CustomerName = "Nguyễn Văn A",
            OrderType = "Đặt Web",
            Status = "Chờ xác nhận",
            OrderDetails = new List<OrderDetail>
            {
                new() { ProductId = 1, Quantity = 2, UnitPrice = 29000 },
                new() { ProductId = 2, Quantity = 1, UnitPrice = 45000 }
            }
        };

        decimal total = order.RecalculateTotal();
        Assert.Equal(103000m, total);
        Assert.Equal(103000m, order.TotalAmount);
        order.Validate();
    }

    [Fact]
    public void Order_WithoutDetails_ShouldThrowValidationException()
    {
        var order = new Order
        {
            OrderCode = "ORDTEST002",
            CustomerName = "Nguyễn Văn B",
            OrderType = "Tại quán",
            Status = "Chờ xác nhận"
        };

        Assert.Throws<ValidationException>(() => order.Validate());
    }

    [Fact]
    public void CafeTable_InvalidCapacity_ShouldThrowValidationException()
    {
        var table = new CafeTable { TableName = "Bàn 99", Area = "Tầng 1", Capacity = 0, Status = "Trống" };
        Assert.Throws<ValidationException>(() => table.Validate());
    }
}
