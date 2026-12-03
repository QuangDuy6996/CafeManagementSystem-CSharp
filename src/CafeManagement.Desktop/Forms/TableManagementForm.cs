using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Desktop.Forms;

public partial class TableManagementForm : Form
{
    private readonly ITableService _tableService;
    private int _selectedId;

    public TableManagementForm(ITableService tableService)
    {
        _tableService = tableService;
        InitializeComponent();
        Load += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        dgvTables.DataSource = await _tableService.GetAllAsync();
        if (dgvTables.Columns["Orders"] != null) dgvTables.Columns["Orders"].Visible = false;
    }

    private void DgvTables_SelectionChanged(object? s, EventArgs e)
    {
        if (dgvTables.CurrentRow?.DataBoundItem is not CafeTable t) return;
        _selectedId = t.TableId;
        txtName.Text = t.TableName;
        txtArea.Text = t.Area;
        numCapacity.Value = t.Capacity;
        cboStatus.SelectedItem = t.Status;
    }

    private async void BtnAdd_Click(object? s, EventArgs e)
    {
        try
        {
            await _tableService.CreateAsync(new CafeTable { TableName = txtName.Text, Area = txtArea.Text, Capacity = (int)numCapacity.Value, Status = cboStatus.Text });
            await LoadDataAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnUpdate_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        try
        {
            await _tableService.UpdateAsync(new CafeTable { TableId = _selectedId, TableName = txtName.Text, Area = txtArea.Text, Capacity = (int)numCapacity.Value, Status = cboStatus.Text });
            await LoadDataAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnDelete_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        try
        {
            await _tableService.DeleteAsync(_selectedId);
            await LoadDataAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
