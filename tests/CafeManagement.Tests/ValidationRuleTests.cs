using CafeManagement.Core.Common;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using Xunit;

namespace CafeManagement.Tests;

public class ValidationRuleTests
{
    [Theory]
    [InlineData("0912345678")]
    [InlineData("0301234567")]
    public void Phone_Valid10DigitsStartingWith0_Passes(string phone)
        => DomainRules.Phone(phone);

    [Theory]
    [InlineData("912345678")]      // thiếu số 0 đầu
    [InlineData("091234567")]      // 9 số
    [InlineData("09123456789")]    // 11 số
    [InlineData("+84912345678")]   // có ký tự +
    [InlineData("09123abc78")]     // có chữ
    [InlineData("1912345678")]     // không bắt đầu bằng 0
    public void Phone_Invalid_Throws(string phone)
        => Assert.Throws<ValidationException>(() => DomainRules.Phone(phone));

    [Fact]
    public void NormalizePhone_RemovesSeparators()
        => Assert.Equal("0912345678", DomainRules.NormalizePhone(" 091.234-5678 "));

    [Theory]
    [InlineData("Nguyễn Văn An")]
    [InlineData("Lê Thị Bích")]
    [InlineData("O'Neil")]
    public void PersonName_Valid_Passes(string name)
        => DomainRules.PersonName(name, "Họ tên");

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("Nguyễn Văn 123")]
    [InlineData("An@@")]
    public void PersonName_Invalid_Throws(string name)
        => Assert.Throws<ValidationException>(() => DomainRules.PersonName(name, "Họ tên"));

    [Theory]
    [InlineData("abcdef")]     // không có số
    [InlineData("123456")]     // không có chữ
    [InlineData("abc 123")]    // có khoảng trắng
    [InlineData("a1")]         // quá ngắn
    public void Password_Weak_Throws(string password)
        => Assert.Throws<ValidationException>(() => User.ValidatePlainPassword(password));

    [Fact]
    public void Password_Strong_Passes() => User.ValidatePlainPassword("Admin@123");

    [Theory]
    [InlineData(0)]
    [InlineData(500)]
    [InlineData(25_250)]
    [InlineData(20_000_000)]
    public void Product_InvalidPrice_Throws(decimal price)
    {
        var product = new Product { ProductName = "Cà phê", CategoryId = 1, Price = price };
        Assert.Throws<ValidationException>(product.Validate);
    }

    [Fact]
    public void Product_ValidPrice_Passes()
        => new Product { ProductName = "Cà phê", CategoryId = 1, Price = 32_500 }.Validate();
}
