using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class Category
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(CategoryName))
            throw new ValidationException("Tên danh mục không được để trống.");
        if (CategoryName.Trim().Length > 100)
            throw new ValidationException("Tên danh mục không được vượt quá 100 ký tự.");
    }
}
