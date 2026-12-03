using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class TableService : ITableService
{
    private readonly IUnitOfWork _uow;

    public TableService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CafeTable>> GetAllAsync()
        => await _uow.CafeTables.Query().AsNoTracking().OrderBy(t => t.Area).ThenBy(t => t.TableName).ToListAsync();

    public async Task<CafeTable?> GetByIdAsync(int id) => await _uow.CafeTables.GetByIdAsync(id);

    public async Task<CafeTable> CreateAsync(CafeTable table)
    {
        table.TableName = table.TableName.Trim();
        table.Area = table.Area.Trim();
        table.Validate();

        bool dup = await _uow.CafeTables.Query().AnyAsync(t => t.TableName == table.TableName);
        if (dup)
            throw new BusinessRuleException($"Bàn '{table.TableName}' đã tồn tại.");

        await _uow.CafeTables.AddAsync(table);
        await _uow.SaveChangesAsync();
        return table;
    }

    public async Task UpdateAsync(CafeTable table)
    {
        var existing = await _uow.CafeTables.GetByIdAsync(table.TableId)
            ?? throw new NotFoundException("Bàn", table.TableId);

        existing.TableName = table.TableName.Trim();
        existing.Area = table.Area.Trim();
        existing.Capacity = table.Capacity;
        existing.Status = table.Status;
        existing.Validate();

        _uow.CafeTables.Update(existing);
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int tableId, string status)
    {
        var existing = await _uow.CafeTables.GetByIdAsync(tableId)
            ?? throw new NotFoundException("Bàn", tableId);

        existing.Status = status;
        existing.Validate();
        _uow.CafeTables.Update(existing);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.CafeTables.GetByIdAsync(id)
            ?? throw new NotFoundException("Bàn", id);

        if (existing.Status == "Đang phục vụ")
            throw new BusinessRuleException("Không thể xóa bàn đang có khách phục vụ.");

        _uow.CafeTables.Remove(existing);
        await _uow.SaveChangesAsync();
    }
}
