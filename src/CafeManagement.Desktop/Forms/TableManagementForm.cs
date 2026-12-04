using System.ComponentModel;
using System.Drawing.Drawing2D;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;
using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

[DesignerCategory("Code")]
public partial class TableManagementForm : BaseForm
{
    private const string AllAreasText = "Tất cả khu vực";

    private readonly ITableService _tableService;
    private readonly bool _canManage = AppSession.IsAdmin;
    private List<CafeTable> _tables = new();
    private int? _editingId;
    private bool _loadingFilters;

    public TableManagementForm(ITableService tableService)
    {
        _tableService = tableService;
        InitializeComponent();
        BusyTargets = new Control[] { editor.Buttons, btnAdd, btnRefresh };
        btnAdd.Visible = _canManage;
        cboStatus.Items.AddRange(TableStatuses.All);
        if (!_canManage)
            header.SubtitleLabel.Text = "Chọn một bàn để cập nhật trạng thái (trống / đang phục vụ / đã đặt trước).";
        WireEvents();
        EnterNewMode();
    }

    private string? SelectedArea => cboAreaFilter.SelectedIndex > 0 ? cboAreaFilter.SelectedItem as string : null;

    private void WireEvents()
    {
        Load += async (_, _) => await RunAsync(() => LoadTablesAsync());
        btnRefresh.Click += async (_, _) => await RunAsync(() => LoadTablesAsync(), "Đã làm mới sơ đồ bàn.");
        btnAdd.Click += (_, _) => StartNew();
        cboAreaFilter.SelectedIndexChanged += (_, _) =>
        {
            if (!_loadingFilters)
                RenderTiles();
        };

        editor.SaveButton.Click += async (_, _) => await SaveAsync();
        editor.CancelButton.Click += (_, _) => SyncEditorWithSelection();
        editor.DeleteButton.Click += async (_, _) => await DeleteAsync();
    }

    protected override bool HandleShortcut(Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5:
                btnRefresh.PerformClick();
                return true;
            case Keys.Control | Keys.N when _canManage:
                StartNew();
                return true;
            case Keys.Control | Keys.S when editor.SaveButton.Enabled:
                editor.SaveButton.PerformClick();
                return true;
            default:
                return false;
        }
    }

    // ------------------------------------------------------------------ Dữ liệu & sơ đồ

    private async Task LoadTablesAsync(int? selectId = null)
    {
        _tables = await _tableService.GetAllAsync();
        if (selectId.HasValue)
            _editingId = selectId;
        else if (_editingId is int id && _tables.All(t => t.TableId != id))
            _editingId = null;

        var areas = _tables.Select(t => t.Area).Distinct().OrderBy(a => a).ToList();
        _loadingFilters = true;
        try
        {
            string? previous = SelectedArea;
            cboAreaFilter.Items.Clear();
            cboAreaFilter.Items.Add(AllAreasText);
            cboAreaFilter.Items.AddRange(areas.Cast<object>().ToArray());
            cboAreaFilter.SelectedItem = previous != null && areas.Contains(previous) ? previous : AllAreasText;

            string areaText = cboArea.Text;
            cboArea.Items.Clear();
            cboArea.Items.AddRange(areas.Cast<object>().ToArray());
            cboArea.Text = areaText;
        }
        finally
        {
            _loadingFilters = false;
        }

        RenderTiles();
        SyncEditorWithSelection();
        UpdateLegend();
    }

    /// <summary>Vẽ lại sơ đồ: mỗi khu vực một nhóm, mỗi bàn một ô màu theo trạng thái.</summary>
    private void RenderTiles()
    {
        string? area = SelectedArea;
        var visible = _tables.Where(t => area == null || t.Area == area).ToList();

        flowTables.SuspendLayout();
        foreach (Control old in flowTables.Controls.Cast<Control>().ToList())
            old.Dispose();

        foreach (var group in visible.GroupBy(t => t.Area).OrderBy(g => g.Key))
        {
            var title = new Label
            {
                AutoSize = false,
                Size = new Size(Math.Max(LogicalToDeviceUnits(300), flowTables.ClientSize.Width - flowTables.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth), LogicalToDeviceUnits(30)),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false,
                Text = $"{group.Key}  ·  {group.Count()} bàn, {group.Count(t => t.Status == TableStatuses.Available)} bàn trống",
                Font = Theme.SubHeading,
                ForeColor = Theme.Espresso,
                Margin = new Padding(0, flowTables.Controls.Count == 0 ? 0 : LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(10))
            };
            flowTables.Controls.Add(title);
            flowTables.SetFlowBreak(title, true);

            TableTile? last = null;
            foreach (var table in group.OrderBy(t => t.TableName, StringComparer.CurrentCulture))
            {
                var tile = new TableTile(table) { Selected = table.TableId == _editingId };
                tile.Click += (_, _) => SelectTable(table.TableId);
                flowTables.Controls.Add(tile);
                last = tile;
            }
            if (last != null)
                flowTables.SetFlowBreak(last, true);
        }

        flowTables.ResumeLayout();
        lblEmpty.Visible = visible.Count == 0;
        flowTables.Visible = visible.Count > 0;
    }

    private void SelectTable(int? tableId)
    {
        _editingId = tableId;
        foreach (var tile in flowTables.Controls.OfType<TableTile>())
            tile.Selected = tile.Table.TableId == tableId;
        SyncEditorWithSelection();
    }

    private IEnumerable<(string Status, string Text)> LegendItems()
        => TableStatuses.All.Select(s => (s, $"{s}: {_tables.Count(t => t.Status == s)}"));

    /// <summary>Tính lại kích thước chú thích màu (số bàn theo từng trạng thái) rồi vẽ lại.</summary>
    private void UpdateLegend()
    {
        int dot = LogicalToDeviceUnits(10);
        int width = LegendItems().Sum(item =>
            dot + LogicalToDeviceUnits(6) + TextRenderer.MeasureText(item.Text, Theme.Body).Width + LogicalToDeviceUnits(14));
        lblLegend.Size = new Size(width, lblLegend.Height);
        lblLegend.Invalidate();
    }

    private void LblLegend_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Cream);
        int x = 0;
        int dot = LogicalToDeviceUnits(10);
        foreach (var (status, text) in LegendItems())
        {
            using (var brush = new SolidBrush(Theme.TableStatusColor(status)))
                g.FillEllipse(brush, x, (lblLegend.Height - dot) / 2, dot, dot);
            x += dot + LogicalToDeviceUnits(6);
            Size size = TextRenderer.MeasureText(g, text, Theme.Body);
            TextRenderer.DrawText(g, text, Theme.Body, new Point(x, (lblLegend.Height - size.Height) / 2), Theme.Text);
            x += size.Width + LogicalToDeviceUnits(14);
        }
    }

    // ------------------------------------------------------------------ Khung nhập liệu

    private void StartNew()
    {
        if (!_canManage)
            return;
        SelectTable(null);
        txtName.Focus();
    }

    private void SyncEditorWithSelection()
    {
        ClearInputErrors();
        var table = _tables.FirstOrDefault(t => t.TableId == _editingId);
        if (table != null)
            LoadIntoEditor(table);
        else
            EnterNewMode();
    }

    private void EnterNewMode()
    {
        _editingId = null;
        txtName.Clear();
        cboArea.Text = SelectedArea ?? "Tầng 1";
        numCapacity.Value = 4;
        cboStatus.SelectedItem = TableStatuses.Available;

        if (_canManage)
            editor.SetMode("Thêm bàn mới", "Nhập tên bàn, khu vực và số chỗ ngồi rồi bấm \"Thêm bàn\".", "Thêm bàn", showDelete: false);
        else
            editor.SetMode("Thông tin bàn", "Chọn một bàn trên sơ đồ để cập nhật trạng thái.", "Lưu thay đổi", showDelete: false);
        SetFieldsEnabled(isEditing: false);
    }

    private void LoadIntoEditor(CafeTable table)
    {
        txtName.Text = table.TableName;
        cboArea.Text = table.Area;
        numCapacity.Value = Math.Clamp(table.Capacity, (int)numCapacity.Minimum, (int)numCapacity.Maximum);
        cboStatus.SelectedItem = table.Status;
        editor.SetMode($"Cập nhật {table.TableName}", $"Mã bàn #{table.TableId}  ·  {table.Area}", "Lưu thay đổi", showDelete: _canManage);
        SetFieldsEnabled(isEditing: true);
    }

    /// <summary>Quản trị viên sửa mọi thông tin; nhân viên chỉ đổi trạng thái của bàn có sẵn.</summary>
    private void SetFieldsEnabled(bool isEditing)
    {
        txtName.ReadOnly = !_canManage;
        cboArea.Enabled = _canManage;
        numCapacity.Enabled = _canManage;
        cboStatus.Enabled = _canManage || isEditing;
        editor.SaveButton.Enabled = _canManage || isEditing;
        editor.CancelButton.Enabled = _canManage || isEditing;
    }

    private async Task SaveAsync()
    {
        ClearInputErrors();
        if (!Require(txtName, txtName.Text.Trim().Length > 0, "Vui lòng nhập tên bàn.")
            || !Require(cboArea, cboArea.Text.Trim().Length > 0, "Vui lòng nhập khu vực của bàn."))
            return;

        var table = new CafeTable
        {
            TableId = _editingId ?? 0,
            TableName = txtName.Text,
            Area = cboArea.Text,
            Capacity = (int)numCapacity.Value,
            Status = cboStatus.SelectedItem as string ?? TableStatuses.Available
        };
        bool isNew = _editingId == null;
        string name = table.TableName.Trim();

        await RunAsync(async () =>
        {
            int id = table.TableId;
            if (isNew)
                id = (await _tableService.CreateAsync(table)).TableId;
            else
                await _tableService.UpdateAsync(table);
            await LoadTablesAsync(id);
        }, isNew ? $"Đã thêm \"{name}\"." : $"Đã lưu thay đổi cho \"{name}\".");
    }

    private async Task DeleteAsync()
    {
        if (_editingId is not int id)
            return;
        string name = txtName.Text.Trim();
        if (!Confirm($"Xóa \"{name}\" khỏi sơ đồ bàn?\nThao tác này không thể hoàn tác.", "Xóa bàn"))
            return;

        await RunAsync(async () =>
        {
            await _tableService.DeleteAsync(id);
            _editingId = null;
            await LoadTablesAsync();
        }, $"Đã xóa \"{name}\".");
    }
}
