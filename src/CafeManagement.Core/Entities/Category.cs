using CafeManagement.Core.Common;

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
        DomainRules.Required(CategoryName, "Tên danh mục");
        DomainRules.MaxLength(CategoryName, 100, "Tên danh mục");
        DomainRules.MaxLength(Description, 255, "Mô tả danh mục");
    }
}
