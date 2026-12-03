using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Desktop.Forms;

public partial class CategoryManagementForm : Form
{
    private readonly ICategoryService _categoryService;
    private int _selectedId;

    public CategoryManagementForm(ICategoryService categoryService)
    {
        _categoryService = categoryService;
        InitializeComponent();
        Load += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        dgvCategories.DataSource = await _categoryService.GetAllAsync();
        if (dgvCategories.Columns["Products"] != null) dgvCategories.Columns["Products"].Visible = false;
    }

    private void DgvCategories_SelectionChanged(object? s, EventArgs e)
    {
        if (dgvCategories.CurrentRow?.DataBoundItem is not Category c) return;
        _selectedId = c.CategoryId;
        txtName.Text = c.CategoryName;
        txtDesc.Text = c.Description ?? "";
        chkActive.Checked = c.IsActive;
    }

    private async void BtnAdd_Click(object? s, EventArgs e)
    {
        try
        {
            await _categoryService.CreateAsync(new Category { CategoryName = txtName.Text, Description = txtDesc.Text, IsActive = chkActive.Checked });
            MessageBox.Show("Đã thêm danh mục!", "Thông báo");
            await LoadDataAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnUpdate_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        try
        {
            await _categoryService.UpdateAsync(new Category { CategoryId = _selectedId, CategoryName = txtName.Text, Description = txtDesc.Text, IsActive = chkActive.Checked });
            MessageBox.Show("Đã cập nhật danh mục!", "Thông báo");
            await LoadDataAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnDelete_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        if (MessageBox.Show("Xác nhận xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            await _categoryService.DeleteAsync(_selectedId);
            await LoadDataAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
