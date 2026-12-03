namespace CafeManagement.Desktop.Forms;

partial class EmployeeManagementForm
{
    private DataGridView dgvUsers = null!;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private TextBox txtFullName = null!;
    private TextBox txtPhone = null!;
    private TextBox txtEmail = null!;
    private ComboBox cboRole = null!;
    private CheckBox chkActive = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;

    private void InitializeComponent()
    {
        Text = "Quản lý Tài khoản & Phân quyền (Admin)";
        ClientSize = new Size(880, 480);
        StartPosition = FormStartPosition.CenterParent;

        dgvUsers = new DataGridView { Location = new Point(15, 15), Size = new Size(540, 445), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;

        int x = 575;
        Controls.Add(new Label { Text = "Tên đăng nhập:", Location = new Point(x, 15), AutoSize = true });
        txtUsername = new TextBox { Location = new Point(x, 35), Width = 280 };
        Controls.Add(new Label { Text = "Mật khẩu (bỏ trống nếu không đổi):", Location = new Point(x, 70), AutoSize = true });
        txtPassword = new TextBox { Location = new Point(x, 90), Width = 280, UseSystemPasswordChar = true };
        Controls.Add(new Label { Text = "Họ và tên:", Location = new Point(x, 125), AutoSize = true });
        txtFullName = new TextBox { Location = new Point(x, 145), Width = 280 };
        Controls.Add(new Label { Text = "Điện thoại:", Location = new Point(x, 180), AutoSize = true });
        txtPhone = new TextBox { Location = new Point(x, 200), Width = 280 };
        Controls.Add(new Label { Text = "Email:", Location = new Point(x, 235), AutoSize = true });
        txtEmail = new TextBox { Location = new Point(x, 255), Width = 280 };
        Controls.Add(new Label { Text = "Vai trò:", Location = new Point(x, 290), AutoSize = true });
        cboRole = new ComboBox { Location = new Point(x, 310), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
        chkActive = new CheckBox { Text = "Đang kích hoạt", Location = new Point(x, 348), Checked = true, AutoSize = true };

        btnAdd = new Button { Text = "Thêm", Location = new Point(x, 385), Width = 88, Height = 34 };
        btnUpdate = new Button { Text = "Cập nhật", Location = new Point(x + 96, 385), Width = 88, Height = 34 };
        btnDelete = new Button { Text = "Xóa", Location = new Point(x + 192, 385), Width = 88, Height = 34 };
        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;

        Controls.AddRange(new Control[] { dgvUsers, txtUsername, txtPassword, txtFullName, txtPhone, txtEmail, cboRole, chkActive, btnAdd, btnUpdate, btnDelete });
    }
}
