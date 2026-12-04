using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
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

    public async Task<Category?> GetByIdAsync(int id)
        => await _uow.Categories.Query().AsNoTracking().FirstOrDefaultAsync(c => c.CategoryId == id);

    public async Task<Category> CreateAsync(Category category)
    {
        Normalize(category);
        category.Validate();
        await EnsureUniqueNameAsync(category.CategoryName, excludedId: 0);

        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        Normalize(category);
        category.Validate();
        await EnsureUniqueNameAsync(category.CategoryName, category.CategoryId);

        var existing = await _uow.Categories.GetByIdAsync(category.CategoryId)
            ?? throw new NotFoundException("Danh mục", category.CategoryId);

        existing.CategoryName = category.CategoryName;
        existing.Description = category.Description;
        existing.IsActive = category.IsActive;
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.Categories.GetByIdAsync(id)
            ?? throw new NotFoundException("Danh mục", id);

        bool hasProducts = await _uow.Products.Query().AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            throw new BusinessRuleException("Không thể xóa danh mục đang chứa sản phẩm. Hãy chuyển hoặc xóa sản phẩm trước " +
                                            "(hoặc bỏ chọn 'Đang hoạt động' để ẩn danh mục khỏi trang Web).");

        _uow.Categories.Remove(existing);
        await _uow.SaveChangesAsync();
    }

    private static void Normalize(Category category)
    {
        category.CategoryName = category.CategoryName?.Trim() ?? string.Empty;
        category.Description = DomainRules.NormalizeOptional(category.Description);
    }

    private async Task EnsureUniqueNameAsync(string name, int excludedId)
    {
        bool duplicated = await _uow.Categories.Query().AnyAsync(c => c.CategoryName == name && c.CategoryId != excludedId);
        if (duplicated)
            throw new BusinessRuleException($"Danh mục '{name}' đã tồn tại.");
    }
}
