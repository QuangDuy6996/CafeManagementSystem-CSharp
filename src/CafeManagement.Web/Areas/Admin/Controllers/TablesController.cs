using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Web.Areas.Admin.Models;
using CafeManagement.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Areas.Admin.Controllers;

public class TablesController : AdminControllerBase
{
    private readonly ITableService _tableService;

    public TablesController(ITableService tableService) => _tableService = tableService;

    public async Task<IActionResult> Index() => View(await _tableService.GetAllAsync());

    /// <summary>Nhân viên được đổi nhanh trạng thái bàn (trống / đang phục vụ / đã đặt).</summary>
    [HttpPost]
    public async Task<IActionResult> SetStatus(int id, string status)
    {
        await TryAsync(() => _tableService.UpdateStatusAsync(id, status), $"Đã cập nhật trạng thái bàn thành \"{status}\".");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<IActionResult> Create() => View("Form", await WithAreasAsync(new TableFormModel()));

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<IActionResult> Edit(int id)
    {
        var t = await _tableService.GetByIdAsync(id);
        if (t == null)
            return NotFound();
        return View("Form", await WithAreasAsync(new TableFormModel
        {
            TableId = t.TableId, TableName = t.TableName, Area = t.Area, Capacity = t.Capacity, Status = t.Status
        }));
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<IActionResult> Save(TableFormModel model)
    {
        if (ModelState.IsValid)
        {
            var table = new CafeTable
            {
                TableId = model.TableId, TableName = model.TableName, Area = model.Area,
                Capacity = model.Capacity, Status = model.Status
            };
            bool ok = await TrySaveAsync(async () =>
            {
                if (model.TableId == 0) await _tableService.CreateAsync(table);
                else await _tableService.UpdateAsync(table);
            }, model.TableId == 0 ? $"Đã thêm \"{table.TableName.Trim()}\"." : $"Đã lưu \"{table.TableName.Trim()}\".");
            if (ok)
                return RedirectToAction(nameof(Index));
        }
        return View("Form", await WithAreasAsync(model));
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        await TryAsync(() => _tableService.DeleteAsync(id), "Đã xóa bàn.");
        return RedirectToAction(nameof(Index));
    }

    private async Task<TableFormModel> WithAreasAsync(TableFormModel model)
    {
        model.ExistingAreas = (await _tableService.GetAllAsync()).Select(t => t.Area).Distinct().OrderBy(a => a).ToList();
        return model;
    }
}
