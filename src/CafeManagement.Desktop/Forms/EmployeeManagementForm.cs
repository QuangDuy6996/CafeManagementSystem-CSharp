using System.ComponentModel;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;
using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

[DesignerCategory("Code")]
public partial class EmployeeManagementForm : BaseForm
{
    private sealed record UserRow(int UserId, string Username, string FullName, int RoleId, string RoleText,
        string Phone, string Email, bool IsActive, string StatusText);

    private const string AdminRoleText = "Quản trị viên";
    private const string StaffRoleText = "Nhân viên";
    private const string ActiveText = "Hoạt động";
    private const string LockedText = "Đã khóa";

    private readonly IAuthService _authService;
    private List<UserRow> _allRows = new();
    private int? _editingId;

    public EmployeeManagementForm(IAuthService authService)
    {
        _authService = authService;
        InitializeComponent();
        BusyTargets = new Control[] { editor.Buttons, btnAdd, btnRefresh };
        WireEvents();
        EnterNewMode();
    }

    private bool IsEditingSelf => _editingId.HasValue && _editingId == AppSession.CurrentUser?.UserId;

    private void WireEvents()
    {
        Load += async (_, _) => await RunAsync(async () =>
        {
            await LoadRolesAsync();
            await LoadUsersAsync();
        });
        btnRefresh.Click += async (_, _) => await RunAsync(() => LoadUsersAsync(), "Đã làm mới danh sách nhân viên.");
        searchBox.SearchChanged += (_, _) => ApplyFilter();
        btnAdd.Click += (_, _) => StartNew();

        dgvUsers.SelectedItemChanged += (_, _) => SyncEditorWithSelection();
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

    private async Task LoadRolesAsync()
    {
        var roles = await _authService.GetAllRolesAsync();
        cboRole.DisplayMember = nameof(ListItem.Text);
        cboRole.ValueMember = nameof(ListItem.Id);
        cboRole.DataSource = roles.Select(r => new ListItem(r.RoleId, $"{RoleText(r.RoleName)} ({r.RoleName})")).ToList();
    }

    private static string RoleText(string? roleName)
        => string.Equals(roleName, RoleNames.Admin, StringComparison.OrdinalIgnoreCase) ? AdminRoleText : StaffRoleText;

    private async Task LoadUsersAsync(int? selectId = null)
    {
        var users = await _authService.GetAllUsersAsync();
        _allRows = users.Select(u => new UserRow(
            u.UserId,
            u.Username,
            u.FullName,
            u.RoleId,
            RoleText(u.Role?.RoleName),
            u.Phone ?? string.Empty,
            u.Email ?? string.Empty,
            u.IsActive,
            u.IsActive ? ActiveText : LockedText)).ToList();

        ApplyFilter(selectId);
    }

    private void ApplyFilter(int? selectId = null)
    {
        string keyword = searchBox.Keyword;
        var rows = keyword.Length == 0
            ? _allRows.ToList()
            : _allRows.Where(r => r.FullName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
                                  || r.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                  || r.Phone.Contains(keyword)).ToList();

        dgvUsers.Bind(rows, r => r.UserId, selectId);
        listHeader.SubtitleLabel.Text =
            $"{_allRows.Count} tài khoản  ·  {_allRows.Count(r => r.RoleText == AdminRoleText)} quản trị viên  ·  {_allRows.Count(r => !r.IsActive)} đã khóa";
    }

    // ------------------------------------------------------------------ Khung nhập liệu

    private void StartNew()
    {
        dgvUsers.ClearSelectionAndCurrent();
        txtUsername.Focus();
    }

    private void SyncEditorWithSelection()
    {
        ClearInputErrors();
        if (dgvUsers.SelectedItem<UserRow>() is { } row)
            LoadIntoEditor(row);
        else
            EnterNewMode();
    }

    private void EnterNewMode()
    {
        _editingId = null;
        txtUsername.Clear();
        txtUsername.ReadOnly = false;
        txtFullName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtPassword.Clear();
        txtPassword.PlaceholderText = "Tối thiểu 6 ký tự";
        lblPassword.Text = "MẬT KHẨU *";
        chkActive.Checked = true;
        SelectRole(RoleNames.Staff);
        editor.SetMode("Thêm nhân viên", "Tạo tài khoản đăng nhập mới cho nhân viên.", "Tạo tài khoản", showDelete: false);
        ApplySelfProtection();
    }

    private void LoadIntoEditor(UserRow row)
    {
        _editingId = row.UserId;
        txtUsername.Text = row.Username;
        txtUsername.ReadOnly = true;
        txtFullName.Text = row.FullName;
        txtPhone.Text = row.Phone;
        txtEmail.Text = row.Email;
        txtPassword.Clear();
        txtPassword.PlaceholderText = "Để trống nếu không đổi mật khẩu";
        lblPassword.Text = "ĐẶT LẠI MẬT KHẨU";
        chkActive.Checked = row.IsActive;
        cboRole.SelectedValue = row.RoleId;
        editor.SetMode("Cập nhật nhân viên", $"Tài khoản \"{row.Username}\"  ·  Mã #{row.UserId}", "Lưu thay đổi", showDelete: true);
        ApplySelfProtection();
    }

    /// <summary>Không cho người dùng tự hạ quyền, tự khóa hoặc tự xóa tài khoản đang đăng nhập.</summary>
    private void ApplySelfProtection()
    {
        bool self = IsEditingSelf;
        cboRole.Enabled = !self;
        chkActive.Enabled = !self;
        lblSelfNote.Visible = self;
        if (self)
            editor.DeleteButton.Visible = false;
    }

    private void SelectRole(string roleName)
    {
        if (cboRole.DataSource is List<ListItem> items &&
            items.FirstOrDefault(i => i.Text.EndsWith($"({roleName})", StringComparison.OrdinalIgnoreCase)) is { } item)
            cboRole.SelectedValue = item.Id;
    }

    private bool ValidateInputs(bool isNew)
    {
        ClearInputErrors();
        return Require(txtUsername, !isNew || txtUsername.Text.Trim().Length >= 3, "Tên đăng nhập phải có ít nhất 3 ký tự.")
            && Require(txtFullName, txtFullName.Text.Trim().Length > 0, "Vui lòng nhập họ tên nhân viên.")
            && Require(txtFullName, System.Text.RegularExpressions.Regex.IsMatch(txtFullName.Text.Trim(), DomainRules.PersonNamePattern),
                DomainRules.PersonNameMessage)
            && Require(cboRole, cboRole.SelectedValue is int, "Vui lòng chọn vai trò.")
            && Require(txtPhone, txtPhone.TextLength == 0 || System.Text.RegularExpressions.Regex.IsMatch(txtPhone.Text, DomainRules.PhonePattern),
                DomainRules.PhoneMessage)
            && Require(txtPassword, !isNew || txtPassword.TextLength >= User.MinPasswordLength,
                $"Mật khẩu phải có ít nhất {User.MinPasswordLength} ký tự.")
            && Require(txtPassword, isNew || txtPassword.TextLength == 0 || txtPassword.TextLength >= User.MinPasswordLength,
                $"Mật khẩu mới phải có ít nhất {User.MinPasswordLength} ký tự (hoặc để trống nếu không đổi).");
    }

    private async Task SaveAsync()
    {
        bool isNew = _editingId == null;
        if (!ValidateInputs(isNew))
            return;

        var user = new User
        {
            UserId = _editingId ?? 0,
            Username = txtUsername.Text,
            FullName = txtFullName.Text,
            Phone = txtPhone.Text,
            Email = txtEmail.Text,
            RoleId = cboRole.SelectedValue is int roleId ? roleId : 0,
            IsActive = chkActive.Checked
        };
        string password = txtPassword.Text;
        string name = user.FullName.Trim();

        await RunAsync(async () =>
        {
            int id = user.UserId;
            if (isNew)
            {
                id = (await _authService.CreateUserAsync(user, password)).UserId;
            }
            else
            {
                await _authService.UpdateUserAsync(user, password.Length > 0 ? password : null);
                if (IsEditingSelf && AppSession.CurrentUser != null)
                    AppSession.CurrentUser.FullName = name; // cập nhật tên hiển thị trên thanh bên
            }
            await LoadUsersAsync(id);
        }, isNew ? $"Đã tạo tài khoản cho \"{name}\"." :
            password.Length > 0 ? $"Đã lưu thay đổi và đặt lại mật khẩu cho \"{name}\"." : $"Đã lưu thay đổi cho \"{name}\".");
    }

    private async Task DeleteAsync()
    {
        if (_editingId is not int id || IsEditingSelf)
            return;
        string name = txtFullName.Text.Trim();
        if (!Confirm($"Xóa tài khoản \"{txtUsername.Text}\" của {name}?\nThao tác này không thể hoàn tác.", "Xóa nhân viên"))
            return;

        await RunAsync(async () =>
        {
            await _authService.DeleteUserAsync(id);
            await LoadUsersAsync();
        }, $"Đã xóa tài khoản của \"{name}\".");
    }
}
