using CafeManagement.Business.Interfaces;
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

        if (categoryId.HasValue && categoryId.Value > 0)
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

    public async Task<Product?> GetByIdAsync(int id)
        => await _uow.Products.Query().Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task<Product> CreateAsync(Product product)
    {
        product.ProductName = product.ProductName.Trim();
        product.Validate();

        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        var existing = await _uow.Products.GetByIdAsync(product.ProductId)
            ?? throw new NotFoundException("Sản phẩm", product.ProductId);

        existing.ProductName = product.ProductName.Trim();
        existing.CategoryId = product.CategoryId;
        existing.Price = product.Price;
        existing.ImageUrl = product.ImageUrl?.Trim();
        existing.Description = product.Description?.Trim();
        existing.IsAvailable = product.IsAvailable;
        existing.Validate();

        _uow.Products.Update(existing);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.Products.GetByIdAsync(id)
            ?? throw new NotFoundException("Sản phẩm", id);

        bool usedInOrders = await _uow.OrderDetails.Query().AnyAsync(od => od.ProductId == id);
        if (usedInOrders)
            throw new BusinessRuleException("Sản phẩm đã có trong lịch sử đơn hàng, không thể xóa cứng. Hãy chuyển sang trạng thái 'Ngừng bán'.");

        _uow.Products.Remove(existing);
        await _uow.SaveChangesAsync();
    }
}
