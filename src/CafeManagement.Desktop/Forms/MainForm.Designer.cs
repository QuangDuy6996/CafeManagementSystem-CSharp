namespace CafeManagement.Desktop.Forms;

partial class MainForm
{
    private Panel pnlSidebar = null!;
    private Label lblWelcome = null!;
    private Button btnOrders = null!;
    private Button btnProducts = null!;
    private Button btnCategories = null!;
    private Button btnTables = null!;
    private Button btnEmployees = null!;
    private Button btnReports = null!;
    private Button btnRefresh = null!;
    private Label lblKpiProducts = null!;
    private Label lblKpiTables = null!;
    private Label lblKpiPending = null!;
    private Label lblKpiRevenue = null!;

    private void InitializeComponent()
    {
        Text = "Quản trị Hệ thống Quán Cà Phê — SGU Coffee House";
        ClientSize = new Size(920, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(250, 247, 242);

        pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(62, 39, 35) };
        lblWelcome = new Label { Text = "Xin chào", ForeColor = Color.White, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Location = new Point(12, 16), Size = new Size(196, 48) };

        btnOrders = CreateNavButton("Quản lý Đơn hàng", 80, BtnOrders_Click);
        btnProducts = CreateNavButton("Quản lý Sản phẩm", 132, BtnProducts_Click);
        btnCategories = CreateNavButton("Quản lý Danh mục", 184, BtnCategories_Click);
        btnTables = CreateNavButton("Quản lý Bàn", 236, BtnTables_Click);
        btnEmployees = CreateNavButton("Quản lý Nhân viên", 288, BtnEmployees_Click);
        btnReports = CreateNavButton("Thống kê Doanh thu", 340, BtnReports_Click);
        btnRefresh = CreateNavButton("Làm mới Dashboard", 420, BtnRefresh_Click);

        pnlSidebar.Controls.AddRange(new Control[] { lblWelcome, btnOrders, btnProducts, btnCategories, btnTables, btnEmployees, btnReports, btnRefresh });

        lblKpiProducts = CreateKpiCard(255, 60, Color.FromArgb(30, 58, 95));
        lblKpiTables = CreateKpiCard(585, 60, Color.FromArgb(46, 125, 50));
        lblKpiPending = CreateKpiCard(255, 220, Color.FromArgb(230, 81, 0));
        lblKpiRevenue = CreateKpiCard(585, 220, Color.FromArgb(109, 76, 65));

        Controls.AddRange(new Control[] { pnlSidebar, lblKpiProducts, lblKpiTables, lblKpiPending, lblKpiRevenue });
    }

    private static Button CreateNavButton(string text, int top, EventHandler onClick)
    {
        var btn = new Button
        {
            Text = text,
            Location = new Point(12, top),
            Size = new Size(196, 42),
            BackColor = Color.FromArgb(109, 76, 65),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Regular)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += onClick;
        return btn;
    }

    private static Label CreateKpiCard(int left, int top, Color bg) => new()
    {
        Location = new Point(left, top),
        Size = new Size(300, 125),
        BackColor = bg,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 13, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleCenter
    };
}
