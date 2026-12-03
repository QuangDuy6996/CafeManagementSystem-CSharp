using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Desktop.Forms;

public partial class LoginForm : Form
{
    private readonly IAuthService _authService;

    public LoginForm(IAuthService authService)
    {
        _authService = authService;
        InitializeComponent();
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        try
        {
            btnLogin.Enabled = false;
            var user = await _authService.LoginAsync(txtUsername.Text, txtPassword.Text);
            AppSession.CurrentUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (CafeAppException ex)
        {
            MessageBox.Show(ex.Message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi kết nối hệ thống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }

    private void BtnExit_Click(object? sender, EventArgs e) => Close();
}
