namespace CafeManagement.Desktop.Forms;

partial class LoginForm
{
    private Label lblTitle = null!;
    private Label lblUser = null!;
    private Label lblPass = null!;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Button btnExit = null!;

    private void InitializeComponent()
    {
        Text = "Đăng nhập — Quản lý Quán Cà Phê";
        ClientSize = new Size(380, 240);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.WhiteSmoke;

        lblTitle = new Label { Text = "HỆ THỐNG QUẢN LÝ QUÁN CÀ PHÊ", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(62, 39, 35), AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 50 };
        lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(35, 70), AutoSize = true };
        txtUsername = new TextBox { Location = new Point(150, 67), Width = 190, Text = "admin" };
        lblPass = new Label { Text = "Mật khẩu:", Location = new Point(35, 112), AutoSize = true };
        txtPassword = new TextBox { Location = new Point(150, 109), Width = 190, UseSystemPasswordChar = true };

        btnLogin = new Button { Text = "Đăng nhập", Location = new Point(150, 160), Width = 95, Height = 34, BackColor = Color.FromArgb(109, 76, 65), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnExit = new Button { Text = "Thoát", Location = new Point(255, 160), Width = 85, Height = 34 };

        btnLogin.Click += BtnLogin_Click;
        btnExit.Click += BtnExit_Click;
        AcceptButton = btnLogin;

        Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, btnLogin, btnExit });
    }
}
