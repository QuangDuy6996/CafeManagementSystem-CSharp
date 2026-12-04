using System.ComponentModel;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

[DesignerCategory("Code")]
public partial class ProductManagementForm : BaseForm
{
    private sealed record ProductRow(int ProductId, string ProductName, int CategoryId, string CategoryName, decimal Price,
        string StatusText, string Description, string ImageUrl, bool IsAvailable);

    private const string AvailableText = "Đang bán";
    private const string UnavailableText = "Ngừng bán";

    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly bool _canManage = AppSession.IsAdmin;
    private int? _editingId;
    private bool _loadingFilters;

    public ProductManagementForm(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
        InitializeComponent();
        BusyTargets = new Control[] { editor.Buttons, btnAdd, btnRefresh };
        btnAdd.Visible = _canManage;
        if (!_canManage)
            header.SubtitleLabel.Text = "Nhân viên có thể bật/tắt trạng thái kinh doanh khi món tạm hết. Thêm, xóa, đổi giá do quản trị viên thực hiện.";
        WireEvents();
        EnterNewMode();
    }

    private int SelectedFilterCategoryId => cboCategoryFilter.SelectedValue is int id ? id : 0;

    private void WireEvents()
    {
        Load += async (_, _) => await RunAsync(async () =>
        {
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        });

        cboCategoryFilter.SelectedIndexChanged += async (_, _) =>
        {
            if (!_loadingFilters)
                await RunAsync(() => LoadProductsAsync());
        };
        searchBox.SearchChanged += async (_, _) => await RunAsync(() => LoadProductsAsync());
        btnRefresh.Click += async (_, _) => await RunAsync(async () =>
        {
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }, "Đã làm mới danh sách món.");
        btnAdd.Click += (_, _) => StartNew();

        dgvProducts.SelectedItemChanged += (_, _) => SyncEditorWithSelection();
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
            case Keys.Control | Keys.F:
                searchBox.FocusInput();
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

    // ------------------------------------------------------------------ Dữ liệu

    private async Task LoadCategoriesAsync()
    {
        var categories = await _categoryService.GetAllAsync();
        var items = categories
            .Select(c => new ListItem(c.CategoryId, c.IsActive ? c.CategoryName : $"{c.CategoryName} (đang ẩn)"))
            .ToList();

        _loadingFilters = true;
        try
        {
            int previousFilter = SelectedFilterCategoryId;
            var filterItems = new List<ListItem> { new(0, "Tất cả danh mục") };
            filterItems.AddRange(items);
            BindCombo(cboCategoryFilter, filterItems);
            cboCategoryFilter.SelectedValue = filterItems.Any(i => i.Id == previousFilter) ? previousFilter : 0;

            int? previousCategory = cboCategory.SelectedValue as int?;
            BindCombo(cboCategory, items);
            if (previousCategory is int id && items.Any(i => i.Id == id))
                cboCategory.SelectedValue = id;
        }
        finally
        {
            _loadingFilters = false;
        }
    }

    private static void BindCombo(ComboBox combo, List<ListItem> items)
    {
        combo.DisplayMember = nameof(ListItem.Text);
        combo.ValueMember = nameof(ListItem.Id);
        combo.DataSource = items;
    }

    private async Task LoadProductsAsync(int? selectId = null)
    {
        int categoryId = SelectedFilterCategoryId;
        var products = await _productService.GetAllAsync(categoryId > 0 ? categoryId : null, searchBox.Keyword);

        var rows = products.Select(p => new ProductRow(
            p.ProductId,
            p.ProductName,
            p.CategoryId,
            p.Category?.CategoryName ?? string.Empty,
            p.Price,
            p.IsAvailable ? AvailableText : UnavailableText,
            p.Description ?? string.Empty,
            p.ImageUrl ?? string.Empty,
            p.IsAvailable)).ToList();

        dgvProducts.Bind(rows, r => r.ProductId, selectId);
        listHeader.SubtitleLabel.Text = $"{rows.Count} món  ·  {rows.Count(r => r.IsAvailable)} món đang bán";
    }

    // ------------------------------------------------------------------ Khung nhập liệu

    private void StartNew()
    {
        if (!_canManage)
            return;
        dgvProducts.ClearSelectionAndCurrent();
        txtName.Focus();
    }

    private void SyncEditorWithSelection()
    {
        ClearInputErrors();
        if (dgvProducts.SelectedItem<ProductRow>() is { } row)
            LoadIntoEditor(row);
        else
            EnterNewMode();
    }

    private void EnterNewMode()
    {
        _editingId = null;
        txtName.Clear();
        txtDescription.Clear();
        txtImageUrl.Clear();
        numPrice.Value = numPrice.Minimum;
        chkAvailable.Checked = true;
        if (cboCategory.Items.Count > 0 && cboCategory.SelectedIndex < 0)
            cboCategory.SelectedIndex = 0;

        if (_canManage)
            editor.SetMode("Thêm món mới", "Điền thông tin món rồi bấm \"Thêm món\".", "Thêm món", showDelete: false);
        else
            editor.SetMode("Chi tiết món", "Chọn một món trong danh sách để cập nhật trạng thái kinh doanh.", "Lưu thay đổi", showDelete: false);
        SetFieldsEnabled(isEditing: false);
    }

    private void LoadIntoEditor(ProductRow row)
    {
        _editingId = row.ProductId;
        txtName.Text = row.ProductName;
        cboCategory.SelectedValue = row.CategoryId;
        numPrice.Value = Math.Clamp(row.Price, numPrice.Minimum, numPrice.Maximum);
        txtDescription.Text = row.Description;
        txtImageUrl.Text = row.ImageUrl;
        chkAvailable.Checked = row.IsAvailable;

        editor.SetMode("Cập nhật món", $"Mã món #{row.ProductId}  ·  {row.CategoryName}", "Lưu thay đổi", showDelete: _canManage);
        SetFieldsEnabled(isEditing: true);
    }

    /// <summary>Quản trị viên sửa được mọi thông tin; nhân viên chỉ bật/tắt "Đang kinh doanh" của món có sẵn.</summary>
    private void SetFieldsEnabled(bool isEditing)
    {
        bool full = _canManage;
        txtName.ReadOnly = !full;
        txtDescription.ReadOnly = !full;
        txtImageUrl.ReadOnly = !full;
        cboCategory.Enabled = full;
        numPrice.Enabled = full;
        chkAvailable.Enabled = full || isEditing;
        editor.SaveButton.Enabled = full || isEditing;
        editor.CancelButton.Enabled = full || isEditing;
    }

    private bool ValidateInputs()
    {
        ClearInputErrors();
        return Require(txtName, txtName.Text.Trim().Length > 0, "Vui lòng nhập tên món.")
            && Require(cboCategory, cboCategory.SelectedValue is int, "Vui lòng chọn danh mục cho món (hãy tạo danh mục trước nếu chưa có).");
    }

    private async Task SaveAsync()
    {
        if (!ValidateInputs())
            return;

        var product = new Product
        {
            ProductId = _editingId ?? 0,
            ProductName = txtName.Text,
            CategoryId = cboCategory.SelectedValue is int categoryId ? categoryId : 0,
            Price = numPrice.Value,
            Description = txtDescription.Text,
            ImageUrl = txtImageUrl.Text,
            IsAvailable = chkAvailable.Checked
        };
        bool isNew = _editingId == null;
        string name = product.ProductName.Trim();

        await RunAsync(async () =>
        {
            int id = product.ProductId;
            if (isNew)
                id = (await _productService.CreateAsync(product)).ProductId;
            else
                await _productService.UpdateAsync(product);
            await LoadProductsAsync(id);
        }, isNew ? $"Đã thêm món \"{name}\"." : $"Đã lưu thay đổi cho món \"{name}\".");
    }

    private async Task DeleteAsync()
    {
        if (_editingId is not int id)
            return;
        string name = txtName.Text.Trim();
        if (!Confirm($"Xóa món \"{name}\" khỏi thực đơn?\nThao tác này không thể hoàn tác.", "Xóa món"))
            return;

        await RunAsync(async () =>
        {
            await _productService.DeleteAsync(id);
            await LoadProductsAsync();
        }, $"Đã xóa món \"{name}\".");
    }
}
