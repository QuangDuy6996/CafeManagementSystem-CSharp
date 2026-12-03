using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;

    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Category>> GetAllAsync(bool activeOnly = false)
    {
        var q = _uow.Categories.Query().AsNoTracking();
        if (activeOnly) q = q.Where(c => c.IsActive);
        return await q.OrderBy(c => c.CategoryName).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id) => await _uow.Categories.GetByIdAsync(id);

    public async Task<Category> CreateAsync(Category category)
    {
        category.CategoryName = category.CategoryName.Trim();
        category.Validate();

        bool dup = await _uow.Categories.Query().AnyAsync(c => c.CategoryName == category.CategoryName);
        if (dup)
            throw new BusinessRuleException($"Danh mục '{category.CategoryName}' đã tồn tại.");

        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        var existing = await _uow.Categories.GetByIdAsync(category.CategoryId)
            ?? throw new NotFoundException("Danh mục", category.CategoryId);

        existing.CategoryName = category.CategoryName.Trim();
        existing.Description = category.Description?.Trim();
        existing.IsActive = category.IsActive;
        existing.Validate();

        bool dup = await _uow.Categories.Query()
            .AnyAsync(c => c.CategoryName == existing.CategoryName && c.CategoryId != existing.CategoryId);
        if (dup)
            throw new BusinessRuleException($"Tên danh mục '{existing.CategoryName}' đã được sử dụng.");

        _uow.Categories.Update(existing);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException("Danh mục", id);

        bool hasProducts = await _uow.Products.Query().AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            throw new BusinessRuleException("Không thể xóa danh mục đang chứa sản phẩm. Hãy chuyển hoặc xóa sản phẩm trước.");

        _uow.Categories.Remove(existing);
        await _uow.SaveChangesAsync();
    }
}
