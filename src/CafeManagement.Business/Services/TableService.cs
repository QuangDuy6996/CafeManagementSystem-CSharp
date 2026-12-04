using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Constants;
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

    public async Task<CafeTable?> GetByIdAsync(int id)
        => await _uow.CafeTables.Query().AsNoTracking().FirstOrDefaultAsync(t => t.TableId == id);

    public async Task<CafeTable> CreateAsync(CafeTable table)
    {
        Normalize(table);
        table.Validate();
        await EnsureUniqueNameAsync(table.TableName, excludedId: 0);

        await _uow.CafeTables.AddAsync(table);
        await _uow.SaveChangesAsync();
        return table;
    }

    public async Task UpdateAsync(CafeTable table)
    {
        Normalize(table);
        table.Validate();
        await EnsureUniqueNameAsync(table.TableName, table.TableId);

        var existing = await _uow.CafeTables.GetByIdAsync(table.TableId)
            ?? throw new NotFoundException("Bàn", table.TableId);

        existing.TableName = table.TableName;
        existing.Area = table.Area;
        existing.Capacity = table.Capacity;
        existing.Status = table.Status;
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int tableId, string status)
    {
        if (!CafeTable.AllowedStatuses.Contains(status))
            throw new ValidationException($"Trạng thái bàn không hợp lệ. Chỉ chấp nhận: {string.Join(", ", CafeTable.AllowedStatuses)}.");

        var existing = await _uow.CafeTables.GetByIdAsync(tableId)
            ?? throw new NotFoundException("Bàn", tableId);

        existing.Status = status;
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.CafeTables.GetByIdAsync(id)
            ?? throw new NotFoundException("Bàn", id);

        if (existing.Status == TableStatuses.Occupied)
            throw new BusinessRuleException("Không thể xóa bàn đang có khách phục vụ.");

        if (await _uow.Orders.Query().AnyAsync(o => o.TableId == id))
            throw new BusinessRuleException("Bàn này đã phát sinh đơn hàng nên không thể xóa (để bảo toàn lịch sử). " +
                                            "Bạn có thể đổi tên hoặc khu vực của bàn thay vì xóa.");

        _uow.CafeTables.Remove(existing);
        await _uow.SaveChangesAsync();
    }

    private static void Normalize(CafeTable table)
    {
        table.TableName = table.TableName?.Trim() ?? string.Empty;
        table.Area = table.Area?.Trim() ?? string.Empty;
    }

    private async Task EnsureUniqueNameAsync(string name, int excludedId)
    {
        if (await _uow.CafeTables.Query().AnyAsync(t => t.TableName == name && t.TableId != excludedId))
            throw new BusinessRuleException($"Bàn '{name}' đã tồn tại.");
    }
}
