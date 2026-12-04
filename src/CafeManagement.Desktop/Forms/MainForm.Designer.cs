using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

partial class MainForm
{
    private Panel pnlSidebar = null!;
    private Panel pnlBrand = null!;
    private Panel pnlUser = null!;
    private NavButton navHome = null!;
    private NavButton navOrders = null!;
    private NavButton navProducts = null!;
    private NavButton navCategories = null!;
    private NavButton navTables = null!;
    private NavButton navEmployees = null!;
    private NavButton navReports = null!;
    private NavButton navLogout = null!;

    private PageHeader header = null!;
    private Label lblLastUpdated = null!;
    private Button btnRefresh = null!;
    private StatCard cardPending = null!;
    private StatCard cardToday = null!;
    private StatCard cardTables = null!;
    private StatCard cardTotal = null!;
    private CafeGrid dgvActiveOrders = null!;
    private CafeGrid dgvBestSellers = null!;
    private Button btnAllOrders = null!;
    private System.Windows.Forms.Timer refreshTimer = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "SGU Coffee - Quản lý cửa hàng";
        ClientSize = new Size(1260, 780);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        MinimizeBox = true;
        MaximizeBox = true;

        // ================================================================ Thanh menu bên trái
        pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 248, BackColor = Theme.Espresso, Padding = new Padding(0, 0, 0, 14) };

        pnlBrand = new Panel { Height = 84, BackColor = Theme.Espresso };
        pnlBrand.Paint += PnlBrand_Paint;

        pnlUser = new Panel { Height = 78, BackColor = Theme.Espresso };
        pnlUser.Paint += PnlUser_Paint;

        var lblMenu = new Label
        {
            Text = "CHỨC NĂNG",
            Height = 34,
            Font = Theme.SmallBold,
            ForeColor = Theme.Latte,
            Padding = new Padding(28, 12, 0, 0),
            BackColor = Theme.Espresso
        };

        navHome = new NavButton(Theme.Glyphs.Home, "Tổng quan") { Active = true };
        navOrders = new NavButton(Theme.Glyphs.Orders, "Đơn hàng");
        navProducts = new NavButton(Theme.Glyphs.Coffee, "Sản phẩm");
        navCategories = new NavButton(Theme.Glyphs.Tag, "Danh mục");
        navTables = new NavButton(Theme.Glyphs.Tables, "Sơ đồ bàn");
        navEmployees = new NavButton(Theme.Glyphs.People, "Nhân viên");
        navReports = new NavButton(Theme.Glyphs.Chart, "Báo cáo doanh thu");
        navLogout = new NavButton(Theme.Glyphs.Power, "Đăng xuất") { Dock = DockStyle.Bottom };

        pnlSidebar.Controls.Add(navLogout);
        pnlSidebar.StackTop(pnlBrand, pnlUser, lblMenu, navHome, navOrders, navProducts, navCategories, navTables,
            navEmployees, navReports);

        // ================================================================ Nội dung chính
        var pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Cream };
        var pnlContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 24, 28, 20), BackColor = Theme.Cream };

        header = new PageHeader("Tổng quan", " ");
        lblLastUpdated = Theme.Muted(string.Empty);
        btnRefresh = Theme.Button("Làm mới (F5)", ButtonKind.Secondary);
        header.AddAction(lblLastUpdated);
        lblLastUpdated.Margin = new Padding(0, 10, 4, 0);
        header.AddAction(btnRefresh);

        // ---- Hàng thẻ KPI
        var kpiRow = new TableLayoutPanel { Height = 118, ColumnCount = 4, RowCount = 1, Margin = new Padding(0), BackColor = Theme.Cream };
        for (int i = 0; i < 4; i++)
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        cardPending = new StatCard("Đơn cần xử lý", Theme.Glyphs.Clock, Theme.Warning);
        cardToday = new StatCard("Doanh thu hôm nay", Theme.Glyphs.Payment, Theme.Success);
        cardTables = new StatCard("Bàn trống", Theme.Glyphs.Tables, Theme.Info);
        cardTotal = new StatCard("Tổng doanh thu", Theme.Glyphs.Bank, Theme.Caramel) { Margin = new Padding(0) };
        kpiRow.Controls.Add(cardPending, 0, 0);
        kpiRow.Controls.Add(cardToday, 1, 0);
        kpiRow.Controls.Add(cardTables, 2, 0);
        kpiRow.Controls.Add(cardTotal, 3, 0);

        // ---- Hai thẻ danh sách phía dưới
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0), BackColor = Theme.Cream };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var ordersCard = Theme.Card(new Padding(20, 16, 20, 16));
        ordersCard.Dock = DockStyle.Fill;
        ordersCard.Margin = new Padding(0, 0, 16, 0);
        var ordersHeader = new PageHeader("Đơn hàng cần xử lý", "Nhấp đúp vào một đơn để xác nhận, pha chế hoặc thanh toán");
        ordersHeader.TitleLabel.Font = Theme.SubHeading;
        ordersHeader.Padding = new Padding(0, 0, 0, 10);
        btnAllOrders = Theme.Button("Xem tất cả đơn", ButtonKind.Secondary);
        ordersHeader.AddAction(btnAllOrders);
        dgvActiveOrders = new CafeGrid { Dock = DockStyle.Fill, EmptyText = "Không có đơn nào đang chờ — mọi đơn hàng đã được xử lý." };
        dgvActiveOrders.AddText("OrderCode", "Mã đơn", 115, minWidth: 150);
        dgvActiveOrders.AddText("CustomerName", "Khách hàng", 110);
        dgvActiveOrders.AddText("Place", "Bàn / Loại", 75, minWidth: 80);
        dgvActiveOrders.AddText("Waiting", "Đã chờ", 70);
        dgvActiveOrders.AddMoney("TotalAmount", "Tổng tiền", 80);
        dgvActiveOrders.AddBadge("Status", "Trạng thái", Theme.OrderStatusColor, 95);
        ordersCard.Controls.Add(dgvActiveOrders);
        ordersCard.Controls.Add(ordersHeader);

        var bestCard = Theme.Card(new Padding(20, 16, 20, 16));
        bestCard.Dock = DockStyle.Fill;
        bestCard.Margin = new Padding(0);
        var bestHeader = new PageHeader("Món bán chạy", "Theo số lượng bán trong 30 ngày qua");
        bestHeader.TitleLabel.Font = Theme.SubHeading;
        bestHeader.Padding = new Padding(0, 0, 0, 10);
        dgvBestSellers = new CafeGrid { Dock = DockStyle.Fill, EmptyText = "Chưa có món nào được bán trong 30 ngày qua." };
        dgvBestSellers.AddText("Rank", "#", 22, minWidth: 34);
        dgvBestSellers.AddText("ProductName", "Món", 120);
        dgvBestSellers.AddText("TotalQuantity", "Đã bán", 52, alignRight: true, minWidth: 64);
        bestCard.Controls.Add(dgvBestSellers);
        bestCard.Controls.Add(bestHeader);

        body.Controls.Add(ordersCard, 0, 0);
        body.Controls.Add(bestCard, 1, 0);

        pnlContent.Controls.Add(body);
        pnlContent.StackTop(header, kpiRow, Theme.Spacer(20));

        pnlMain.Controls.Add(pnlContent);
        pnlMain.Controls.Add(CreateStatusBar("Dữ liệu tự động làm mới mỗi 30 giây  ·  F5: làm mới ngay"));

        refreshTimer = new System.Windows.Forms.Timer { Interval = 30_000 };

        Controls.Add(pnlMain);
        Controls.Add(pnlSidebar);
        ResumeLayout(false);
        PerformLayout();
    }
}
