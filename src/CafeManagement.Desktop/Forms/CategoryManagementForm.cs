using System.ComponentModel;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

[DesignerCategory("Code")]
public partial class CategoryManagementForm : BaseForm
{
    private sealed record CategoryRow(int CategoryId, string CategoryName, string Description, int ProductCount,
        string StatusText, bool IsActive);

    private const string ActiveText = "Đang hiển thị";
    private const string HiddenText = "Đang ẩn";

    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;
    private List<CategoryRow> _allRows = new();
    private int? _editingId;

    public CategoryManagementForm(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
        InitializeComponent();
        BusyTargets = new Control[] { editor.Buttons, btnAdd, btnRefresh };
        WireEvents();
        EnterNewMode();
    }

    private void WireEvents()
    {
        Load += async (_, _) => await RunAsync(() => LoadCategoriesAsync());
        btnRefresh.Click += async (_, _) => await RunAsync(() => LoadCategoriesAsync(), "Đã làm mới danh sách danh mục.");
        searchBox.SearchChanged += (_, _) => ApplyFilter();
        btnAdd.Click += (_, _) => StartNew();

        dgvCategories.SelectedItemChanged += (_, _) => SyncEditorWithSelection();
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
            case Keys.Control | Keys.N:
                StartNew();
                return true;
            case Keys.Control | Keys.S:
                editor.SaveButton.PerformClick();
                return true;
            default:
                return false;
        }
    }

    // ------------------------------------------------------------------ Dữ liệu

    private async Task LoadCategoriesAsync(int? selectId = null)
    {
        var categories = await _categoryService.GetAllAsync();
        var productCounts = (await _productService.GetAllAsync())
            .GroupBy(p => p.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());

        _allRows = categories.Select(c => new CategoryRow(
            c.CategoryId,
            c.CategoryName,
            c.Description ?? string.Empty,
            productCounts.GetValueOrDefault(c.CategoryId),
            c.IsActive ? ActiveText : HiddenText,
            c.IsActive)).ToList();

        ApplyFilter(selectId);
    }

    /// <summary>Lọc ngay trên danh sách đã tải (danh mục ít nên không cần truy vấn lại CSDL).</summary>
    private void ApplyFilter(int? selectId = null)
    {
        string keyword = searchBox.Keyword;
        var rows = keyword.Length == 0
            ? _allRows
            : _allRows.Where(r => r.CategoryName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)).ToList();

        dgvCategories.Bind(rows.ToList(), r => r.CategoryId, selectId);
        listHeader.SubtitleLabel.Text = $"{_allRows.Count} danh mục  ·  {_allRows.Count(r => r.IsActive)} đang hiển thị trên Web";
    }

    // ------------------------------------------------------------------ Khung nhập liệu

    private void StartNew()
    {
        dgvCategories.ClearSelectionAndCurrent();
        txtName.Focus();
    }

    private void SyncEditorWithSelection()
    {
        ClearInputErrors();
        if (dgvCategories.SelectedItem<CategoryRow>() is { } row)
            LoadIntoEditor(row);
        else
            EnterNewMode();
    }

    private void EnterNewMode()
    {
        _editingId = null;
        txtName.Clear();
        txtDescription.Clear();
        chkActive.Checked = true;
        editor.SetMode("Thêm danh mục", "Điền tên danh mục rồi bấm \"Thêm danh mục\".", "Thêm danh mục", showDelete: false);
    }

    private void LoadIntoEditor(CategoryRow row)
    {
        _editingId = row.CategoryId;
        txtName.Text = row.CategoryName;
        txtDescription.Text = row.Description;
        chkActive.Checked = row.IsActive;
        editor.SetMode("Cập nhật danh mục", $"Mã danh mục #{row.CategoryId}  ·  {row.ProductCount} món", "Lưu thay đổi", showDelete: true);
    }

    private async Task SaveAsync()
    {
        ClearInputErrors();
        if (!Require(txtName, txtName.Text.Trim().Length > 0, "Vui lòng nhập tên danh mục."))
            return;

        var category = new Category
        {
            CategoryId = _editingId ?? 0,
            CategoryName = txtName.Text,
            Description = txtDescription.Text,
            IsActive = chkActive.Checked
        };
        bool isNew = _editingId == null;
        string name = category.CategoryName.Trim();

        await RunAsync(async () =>
        {
            int id = category.CategoryId;
            if (isNew)
                id = (await _categoryService.CreateAsync(category)).CategoryId;
            else
                await _categoryService.UpdateAsync(category);
            await LoadCategoriesAsync(id);
        }, isNew ? $"Đã thêm danh mục \"{name}\"." : $"Đã lưu thay đổi cho danh mục \"{name}\".");
    }

    private async Task DeleteAsync()
    {
        if (_editingId is not int id)
            return;
        string name = txtName.Text.Trim();
        if (!Confirm($"Xóa danh mục \"{name}\"?\nThao tác này không thể hoàn tác.", "Xóa danh mục"))
            return;

        await RunAsync(async () =>
        {
            await _categoryService.DeleteAsync(id);
            await LoadCategoriesAsync();
        }, $"Đã xóa danh mục \"{name}\".");
    }
}
