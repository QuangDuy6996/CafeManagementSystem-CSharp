using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;

    public ProductService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Product>> GetAllAsync(int? categoryId = null, string? keyword = null, bool availableOnly = false)
    {
        var q = _uow.Products.Query().Include(p => p.Category).AsNoTracking();

        if (categoryId is > 0)
            q = q.Where(p => p.CategoryId == categoryId.Value);

        if (availableOnly)
            q = q.Where(p => p.IsAvailable && (p.Category == null || p.Category.IsActive));

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim();
            q = q.Where(p => p.ProductName.Contains(kw) || (p.Description != null && p.Description.Contains(kw)));
        }

        return await q.OrderBy(p => p.CategoryId).ThenBy(p => p.ProductName).ToListAsync();
    }

    public async Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0)
            return new List<Product>();

        return await _uow.Products.Query().Include(p => p.Category).AsNoTracking()
            .Where(p => idList.Contains(p.ProductId))
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
        => await _uow.Products.Query().Include(p => p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task<Product> CreateAsync(Product product)
    {
        Normalize(product);
        product.Validate();
        await EnsureCategoryExistsAsync(product.CategoryId);

        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        Normalize(product);
        product.Validate();
        await EnsureCategoryExistsAsync(product.CategoryId);

        var existing = await _uow.Products.GetByIdAsync(product.ProductId)
            ?? throw new NotFoundException("Sản phẩm", product.ProductId);

        existing.ProductName = product.ProductName;
        existing.CategoryId = product.CategoryId;
        existing.Price = product.Price;
        existing.ImageUrl = product.ImageUrl;
        existing.Description = product.Description;
        existing.IsAvailable = product.IsAvailable;
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException("Sản phẩm", id);

        bool usedInOrders = await _uow.OrderDetails.Query().AnyAsync(od => od.ProductId == id);
        if (usedInOrders)
            throw new BusinessRuleException("Sản phẩm đã có trong lịch sử đơn hàng nên không thể xóa. " +
                                            "Hãy bỏ chọn 'Đang kinh doanh' để ngừng bán món này.");

        _uow.Products.Remove(existing);
        await _uow.SaveChangesAsync();
    }

    private static void Normalize(Product product)
    {
        product.ProductName = product.ProductName?.Trim() ?? string.Empty;
        product.ImageUrl = DomainRules.NormalizeOptional(product.ImageUrl);
        product.Description = DomainRules.NormalizeOptional(product.Description);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId)
    {
        if (!await _uow.Categories.Query().AnyAsync(c => c.CategoryId == categoryId))
            throw new ValidationException("Danh mục được chọn không tồn tại.");
    }
}
