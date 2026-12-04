using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

partial class EmployeeManagementForm
{
    private Button btnAdd = null!;
    private SearchBox searchBox = null!;
    private Button btnRefresh = null!;
    private PageHeader listHeader = null!;
    private CafeGrid dgvUsers = null!;

    private EditorPanel editor = null!;
    private TextBox txtUsername = null!;
    private TextBox txtFullName = null!;
    private ComboBox cboRole = null!;
    private TextBox txtPhone = null!;
    private TextBox txtEmail = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkActive = null!;
    private Label lblSelfNote = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Quản lý nhân viên";
        ClientSize = new Size(1180, 740);
        MinimumSize = new Size(1000, 640);
        MaximizeBox = true;

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 16) };
        var header = new PageHeader("Nhân viên & tài khoản", "Cấp tài khoản đăng nhập, phân quyền và khóa/mở tài khoản nhân viên");
        btnAdd = Theme.Button("+  Thêm nhân viên");
        header.AddAction(btnAdd);

        var toolbar = Theme.Toolbar();
        searchBox = new SearchBox("Tìm theo tên, tài khoản hoặc SĐT...", 320);
        btnRefresh = Theme.Button("Làm mới (F5)", ButtonKind.Secondary);
        toolbar.Controls.AddRange(new Control[] { searchBox, btnRefresh });

        var body = new Panel { Dock = DockStyle.Fill };
        var listCard = Theme.Card(new Padding(16, 14, 16, 14));
        listCard.Dock = DockStyle.Fill;
        listHeader = new PageHeader("Danh sách tài khoản", " ");
        listHeader.TitleLabel.Font = Theme.SubHeading;
        listHeader.Padding = new Padding(0, 0, 0, 8);
        dgvUsers = new CafeGrid { Dock = DockStyle.Fill, EmptyText = "Không tìm thấy nhân viên nào phù hợp." };
        dgvUsers.AddText("Username", "Tài khoản", 85);
        dgvUsers.AddText("FullName", "Họ và tên", 130);
        dgvUsers.AddBadge("RoleText", "Vai trò", s => s == AdminRoleText ? Theme.Coffee : Theme.Info, 85);
        dgvUsers.AddText("Phone", "Điện thoại", 85);
        dgvUsers.AddText("Email", "Email", 120);
        dgvUsers.AddBadge("StatusText", "Trạng thái", s => s == ActiveText ? Theme.Success : Theme.Danger, 80);
        listCard.Controls.Add(dgvUsers);
        listCard.Controls.Add(listHeader);

        editor = new EditorPanel(360);
        txtUsername = Theme.TextBox("3–50 ký tự: chữ không dấu, số, dấu . hoặc _", maxLength: 50);
        txtFullName = Theme.TextBox("VD: Nguyễn Văn An", maxLength: 100).NameOnly();
        cboRole = Theme.ComboBox();
        txtPhone = Theme.TextBox("10 chữ số, bắt đầu bằng 0 (không bắt buộc)", maxLength: 10).DigitsOnly();
        txtEmail = Theme.TextBox("VD: an.nguyen@cafesgu.vn (không bắt buộc)", maxLength: 100);
        txtPassword = Theme.TextBox("Tối thiểu 6 ký tự", maxLength: 100);
        txtPassword.UseSystemPasswordChar = true;
        chkActive = Theme.CheckBox("Đang kích hoạt (được phép đăng nhập)");
        lblSelfNote = new Label
        {
            AutoSize = true,
            Font = Theme.Small,
            ForeColor = Theme.Info,
            MaximumSize = new Size(300, 0),
            Margin = new Padding(0, 6, 0, 0),
            Text = "Đây là tài khoản bạn đang đăng nhập: không thể tự đổi vai trò, tự khóa hoặc tự xóa.",
            Visible = false
        };
        editor.Fields.AddField("TÊN ĐĂNG NHẬP *", txtUsername);
        editor.Fields.AddField("HỌ VÀ TÊN *", txtFullName);
        editor.Fields.AddField("VAI TRÒ *", cboRole);
        editor.Fields.AddField("SỐ ĐIỆN THOẠI", txtPhone);
        editor.Fields.AddField("EMAIL", txtEmail);
        lblPassword = editor.Fields.AddField("MẬT KHẨU *", txtPassword);
        editor.Fields.AddRow(chkActive);
        editor.Fields.AddRow(lblSelfNote);
        editor.FinishFields();

        body.Controls.Add(listCard);
        body.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 16 });
        body.Controls.Add(editor);

        content.Controls.Add(body);
        content.StackTop(header, toolbar);

        Controls.Add(content);
        Controls.Add(CreateStatusBar("Ctrl+N: thêm nhân viên  ·  Ctrl+S: lưu  ·  Ctrl+F: tìm kiếm  ·  F5: làm mới  ·  Esc: đóng"));
        ResumeLayout(false);
        PerformLayout();
    }
}
