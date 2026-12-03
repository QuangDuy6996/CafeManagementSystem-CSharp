using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Desktop.Forms;

public partial class EmployeeManagementForm : Form
{
    private readonly IAuthService _authService;
    private int _selectedId;

    public EmployeeManagementForm(IAuthService authService)
    {
        _authService = authService;
        InitializeComponent();
        Load += async (_, _) => await LoadInitialAsync();
    }

    private async Task LoadInitialAsync()
    {
        cboRole.DataSource = await _authService.GetAllRolesAsync();
        cboRole.DisplayMember = "RoleName";
        cboRole.ValueMember = "RoleId";
        await LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        var users = await _authService.GetAllUsersAsync();
        dgvUsers.DataSource = users.Select(u => new
        {
            u.UserId,
            u.Username,
            u.FullName,
            Role = u.Role?.RoleName ?? "",
            u.Phone,
            u.Email,
            u.IsActive,
            u.RoleId
        }).ToList();
        if (dgvUsers.Columns["RoleId"] != null) dgvUsers.Columns["RoleId"].Visible = false;
    }

    private void DgvUsers_SelectionChanged(object? s, EventArgs e)
    {
        if (dgvUsers.CurrentRow == null) return;
        _selectedId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"].Value);
        txtUsername.Text = dgvUsers.CurrentRow.Cells["Username"].Value?.ToString() ?? "";
        txtFullName.Text = dgvUsers.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
        txtPhone.Text = dgvUsers.CurrentRow.Cells["Phone"].Value?.ToString() ?? "";
        txtEmail.Text = dgvUsers.CurrentRow.Cells["Email"].Value?.ToString() ?? "";
        chkActive.Checked = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["IsActive"].Value);
        cboRole.SelectedValue = Convert.ToInt32(dgvUsers.CurrentRow.Cells["RoleId"].Value);
        txtPassword.Clear();
    }

    private async void BtnAdd_Click(object? s, EventArgs e)
    {
        try
        {
            var u = new User { Username = txtUsername.Text, FullName = txtFullName.Text, Phone = txtPhone.Text, Email = txtEmail.Text, RoleId = Convert.ToInt32(cboRole.SelectedValue), IsActive = chkActive.Checked };
            await _authService.CreateUserAsync(u, txtPassword.Text);
            MessageBox.Show("Tạo tài khoản thành công!");
            await LoadUsersAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnUpdate_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        try
        {
            var u = new User { UserId = _selectedId, Username = txtUsername.Text, FullName = txtFullName.Text, Phone = txtPhone.Text, Email = txtEmail.Text, RoleId = Convert.ToInt32(cboRole.SelectedValue), IsActive = chkActive.Checked };
            await _authService.UpdateUserAsync(u, string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text);
            MessageBox.Show("Cập nhật tài khoản thành công!");
            await LoadUsersAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnDelete_Click(object? s, EventArgs e)
    {
        if (_selectedId <= 0) return;
        if (MessageBox.Show("Xác nhận xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            await _authService.DeleteUserAsync(_selectedId);
            await LoadUsersAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
