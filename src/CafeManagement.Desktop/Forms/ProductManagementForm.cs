using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Desktop.Forms;

public partial class ProductManagementForm : Form
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private int _selectedId;

    public ProductManagementForm(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
        InitializeComponent();
        Load += async (_, _) => await LoadInitialAsync();
    }

    private async Task LoadInitialAsync()
    {
        var categories = await _categoryService.GetAllAsync();
        cboCategory.DataSource = categories;
        cboCategory.DisplayMember = "CategoryName";
        cboCategory.ValueMember = "CategoryId";
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        var list = await _productService.GetAllAsync(keyword: txtSearch.Text);
        dgvProducts.DataSource = list.Select(p => new
        {
            p.ProductId,
            p.ProductName,
            Category = p.Category?.CategoryName ?? "",
            p.Price,
            p.IsAvailable,
            p.Description,
            p.CategoryId
        }).ToList();
        if (dgvProducts.Columns["CategoryId"] != null) dgvProducts.Columns["CategoryId"].Visible = false;
    }

    private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem == null) return;
        _selectedId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);
        txtName.Text = dgvProducts.CurrentRow.Cells["ProductName"].Value?.ToString() ?? "";
        numPrice.Value = Convert.ToDecimal(dgvProducts.CurrentRow.Cells["Price"].Value);
        chkAvailable.Checked = Convert.ToBoolean(dgvProducts.CurrentRow.Cells["IsAvailable"].Value);
        txtDescription.Text = dgvProducts.CurrentRow.Cells["Description"].Value?.ToString() ?? "";
        cboCategory.SelectedValue = Convert.ToInt32(dgvProducts.CurrentRow.Cells["CategoryId"].Value);
    }

    private async void BtnAdd_Click(object? s, EventArgs e)
    {
        try
        {
            var p = new Product
            {
                ProductName = txtName.Text,
                CategoryId = Convert.ToInt32(cboCategory.SelectedValue),
                Price = numPrice.Value,
                Description = txtDescription.Text,
                IsAvailable = chkAvailable.Checked
            };
            await _productService.CreateAsync(p);
            MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProductsAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnUpdate_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        try
        {
            var p = new Product
            {
                ProductId = _selectedId,
                ProductName = txtName.Text,
                CategoryId = Convert.ToInt32(cboCategory.SelectedValue),
                Price = numPrice.Value,
                Description = txtDescription.Text,
                IsAvailable = chkAvailable.Checked
            };
            await _productService.UpdateAsync(p);
            MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProductsAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnDelete_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            await _productService.DeleteAsync(_selectedId);
            MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProductsAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnSearch_Click(object? s, EventArgs e) => await LoadProductsAsync();
}
