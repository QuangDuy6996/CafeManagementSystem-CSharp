using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

partial class LoginForm
{
    private Panel pnlBrand = null!;
    private Panel pnlForm = null!;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Label lblError = null!;
    private Button btnLogin = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Đăng nhập - SGU Coffee";
        ClientSize = new Size(820, 500);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        BackColor = Theme.Surface;

        // ---- Cột thương hiệu bên trái (tự vẽ)
        pnlBrand = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = Theme.Espresso };
        pnlBrand.Paint += PnlBrand_Paint;

        // ---- Form đăng nhập bên phải
        pnlForm = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(56, 52, 56, 24) };

        txtUsername = Theme.TextBox("Nhập tên đăng nhập", maxLength: 50);
        txtPassword = Theme.TextBox("Nhập mật khẩu", maxLength: 100);
        txtPassword.UseSystemPasswordChar = true;
        chkShowPassword = Theme.CheckBox("Hiện mật khẩu", isChecked: false);
        chkShowPassword.CheckedChanged += (_, _) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

        lblError = new Label
        {
            AutoSize = true,
            ForeColor = Theme.Danger,
            Font = Theme.Body,
            Margin = new Padding(0, 10, 0, 0),
            MaximumSize = new Size(300, 0),
            Visible = false
        };

        btnLogin = Theme.Button("Đăng nhập");
        btnLogin.AutoSize = false;
        btnLogin.Height = 42;
        btnLogin.Margin = new Padding(0, 18, 0, 0);
        btnLogin.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        btnLogin.Click += BtnLogin_Click;

        var hint = new Label
        {
            AutoSize = true,
            Font = Theme.Small,
            ForeColor = Theme.MutedText,
            Margin = new Padding(0, 18, 0, 0),
            MaximumSize = new Size(320, 0),
            Text = "Tài khoản mẫu: admin / Admin@123  ·  nhanvien01 / Staff@123"
        };

        var stack = Theme.FieldStack();
        stack.AddRow(Theme.Title("Đăng nhập"));
        var welcome = Theme.Muted("Chào mừng trở lại! Vui lòng đăng nhập để tiếp tục.");
        welcome.Margin = new Padding(0, 4, 0, 12);
        stack.AddRow(welcome);
        stack.AddField("TÊN ĐĂNG NHẬP", txtUsername);
        stack.AddField("MẬT KHẨU", txtPassword);
        stack.AddRow(chkShowPassword);
        stack.AddRow(lblError);
        stack.AddRow(btnLogin);
        stack.AddRow(hint);
        pnlForm.Controls.Add(stack);

        AcceptButton = btnLogin;
        Controls.Add(pnlForm);
        Controls.Add(pnlBrand);
        ResumeLayout(false);
        PerformLayout();
    }
}
