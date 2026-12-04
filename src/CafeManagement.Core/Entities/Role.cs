using CafeManagement.Core.Common;

namespace CafeManagement.Core.Entities;

public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();

    public void Validate()
    {
        DomainRules.Required(RoleName, "Tên vai trò");
        DomainRules.MaxLength(RoleName, 50, "Tên vai trò");
        DomainRules.MaxLength(Description, 255, "Mô tả vai trò");
    }
}
