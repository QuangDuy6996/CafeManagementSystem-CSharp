using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

partial class OrderManagementForm
{
    private ComboBox cboStatus = null!;
    private SearchBox searchBox = null!;
    private Button btnRefresh = null!;
    private CheckBox chkAutoRefresh = null!;
    private PageHeader listHeader = null!;
    private CafeGrid dgvOrders = null!;

    private Panel pnlDetailContent = null!;
    private Label lblPlaceholder = null!;
    private Label lblOrderCode = null!;
    private StatusBadge badgeStatus = null!;
    private Label lblOrderMeta = null!;
    private Label lblCustomer = null!;
    private Label lblPhone = null!;
    private Label lblTable = null!;
    private Label lblStaff = null!;
    private Label lblNote = null!;
    private CafeGrid dgvDetails = null!;
    private Label lblTotal = null!;
    private FlowLayoutPanel pnlActions = null!;
    private Button btnPrepare = null!;
    private Button btnPay = null!;
    private Button btnCancel = null!;
    private Button btnPrint = null!;
    private System.Windows.Forms.Timer autoRefreshTimer = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Quản lý đơn hàng";
        ClientSize = new Size(1220, 740);
        MinimumSize = new Size(1040, 640);
        MaximizeBox = true;

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 16) };
        var header = new PageHeader("Quản lý đơn hàng",
            "Theo dõi và cập nhật trạng thái các đơn tại quầy và đơn khách đặt qua Web");

        // ---- Thanh công cụ
        var toolbar = Theme.Toolbar();
        cboStatus = Theme.ComboBox(200);
        cboStatus.Anchor = AnchorStyles.Left;
        cboStatus.Margin = new Padding(0, 0, 8, 8);
        searchBox = new SearchBox("Tìm mã đơn, tên hoặc SĐT khách...", 320);
        btnRefresh = Theme.Button("Làm mới (F5)", ButtonKind.Secondary);
        chkAutoRefresh = Theme.CheckBox("Tự động làm mới mỗi 15 giây");
        chkAutoRefresh.Margin = new Padding(8, 9, 0, 8);
        toolbar.Controls.AddRange(new Control[] { cboStatus, searchBox, btnRefresh, chkAutoRefresh });

        // ---- Danh sách đơn (bên trái)
        var body = new Panel { Dock = DockStyle.Fill };
        var listCard = Theme.Card(new Padding(16, 14, 16, 14));
        listCard.Dock = DockStyle.Fill;
        listHeader = new PageHeader("Danh sách đơn hàng", " ");
        listHeader.TitleLabel.Font = Theme.SubHeading;
        listHeader.Padding = new Padding(0, 0, 0, 8);
        dgvOrders = new CafeGrid { Dock = DockStyle.Fill, EmptyText = "Không có đơn hàng nào phù hợp với bộ lọc." };
        dgvOrders.AddText("OrderCode", "Mã đơn", 120, minWidth: 150);
        dgvOrders.AddText("CustomerName", "Khách hàng", 115);
        dgvOrders.AddText("OrderType", "Loại đơn", 72, minWidth: 80);
        dgvOrders.AddText("TableName", "Bàn", 62);
        dgvOrders.AddText("OrderDate", "Thời gian", 110, "dd/MM/yyyy HH:mm", minWidth: 140);
        dgvOrders.AddMoney("TotalAmount", "Tổng tiền", 82);
        dgvOrders.AddBadge("Status", "Trạng thái", Theme.OrderStatusColor, 100);
        listCard.Controls.Add(dgvOrders);
        listCard.Controls.Add(listHeader);

        // ---- Chi tiết đơn (bên phải)
        var detailCard = Theme.Card(new Padding(20, 16, 20, 14));
        detailCard.Dock = DockStyle.Right;
        detailCard.Width = 440;

        lblPlaceholder = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Chọn một đơn hàng trong danh sách\nđể xem chi tiết và cập nhật trạng thái.",
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Theme.MutedText,
            Font = Theme.Body
        };

        pnlDetailContent = new Panel { Dock = DockStyle.Fill, Visible = false };

        var titleRow = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        lblOrderCode = new Label { AutoSize = true, Font = Theme.SubHeading, ForeColor = Theme.Espresso, Margin = new Padding(0, 2, 10, 0) };
        badgeStatus = new StatusBadge { Margin = new Padding(0, 2, 0, 0) };
        titleRow.Controls.Add(lblOrderCode);
        titleRow.Controls.Add(badgeStatus);

        lblOrderMeta = new Label { AutoSize = true, Font = Theme.Body, ForeColor = Theme.MutedText, Padding = new Padding(0, 4, 0, 10) };

        var info = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, Padding = new Padding(0, 0, 0, 8) };
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        lblCustomer = AddInfoRow(info, "Khách hàng");
        lblPhone = AddInfoRow(info, "Số điện thoại");
        lblTable = AddInfoRow(info, "Bàn");
        lblStaff = AddInfoRow(info, "Nhân viên xử lý");
        lblNote = AddInfoRow(info, "Ghi chú");

        var itemsTitle = Theme.SectionTitle("Món đã gọi");
        itemsTitle.Padding = new Padding(0, 4, 0, 6);

        dgvDetails = new CafeGrid { Dock = DockStyle.Fill, EmptyText = "Đơn hàng không có món nào." };
        dgvDetails.AddText("ProductName", "Món", 130);
        dgvDetails.AddText("Quantity", "SL", 34, alignRight: true, minWidth: 44);
        dgvDetails.AddMoney("UnitPrice", "Đơn giá", 72);
        dgvDetails.AddMoney("LineTotal", "Thành tiền", 80);

        var totalRow = new TableLayoutPanel { Height = 46, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 6, 0, 0) };
        totalRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        totalRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        totalRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        totalRow.Controls.Add(new Label { Text = "Tổng cộng", AutoSize = true, Font = Theme.BodyBold, ForeColor = Theme.Text, Anchor = AnchorStyles.Left }, 0, 0);
        lblTotal = new Label { AutoSize = true, Font = new Font(Theme.FontName, 15f, FontStyle.Bold), ForeColor = Theme.Coffee, Anchor = AnchorStyles.Right };
        totalRow.Controls.Add(lblTotal, 1, 0);
        totalRow.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, 0, totalRow.Width, 0);
        };

        btnPrepare = Theme.Button("Bắt đầu pha chế");
        btnPay = Theme.Button("Thanh toán", ButtonKind.Success);
        btnCancel = Theme.Button("Hủy đơn", ButtonKind.Danger);
        btnPrint = Theme.Button("In hóa đơn (Ctrl+P)", ButtonKind.Secondary);
        pnlActions = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Padding = new Padding(0, 8, 0, 0) };
        pnlActions.Controls.AddRange(new Control[] { btnPrepare, btnPay, btnCancel, btnPrint });

        pnlDetailContent.Controls.Add(dgvDetails);
        pnlDetailContent.StackTop(titleRow, lblOrderMeta, info, itemsTitle);
        pnlDetailContent.StackBottom(pnlActions, totalRow);

        detailCard.Controls.Add(pnlDetailContent);
        detailCard.Controls.Add(lblPlaceholder);

        body.Controls.Add(listCard);
        body.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 16 });
        body.Controls.Add(detailCard);

        content.Controls.Add(body);
        content.StackTop(header, toolbar);

        autoRefreshTimer = new System.Windows.Forms.Timer { Interval = 15_000 };

        Controls.Add(content);
        Controls.Add(CreateStatusBar("Nhấp vào một đơn để xem chi tiết  ·  F5: làm mới  ·  Ctrl+F: tìm kiếm  ·  Ctrl+P: in hóa đơn  ·  Esc: đóng"));
        ResumeLayout(false);
        PerformLayout();
    }

    private static Label AddInfoRow(TableLayoutPanel table, string caption)
    {
        table.Controls.Add(new Label
        {
            Text = caption,
            AutoSize = true,
            Font = Theme.Body,
            ForeColor = Theme.MutedText,
            Margin = new Padding(0, 3, 8, 3)
        });
        var value = new Label
        {
            AutoSize = true,
            Font = Theme.BodyBold,
            ForeColor = Theme.Text,
            Margin = new Padding(0, 3, 0, 3),
            MaximumSize = new Size(270, 60),
            AutoEllipsis = true,
            UseMnemonic = false
        };
        table.Controls.Add(value);
        return value;
    }
}
