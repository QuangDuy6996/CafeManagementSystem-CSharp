namespace CafeManagement.Desktop.Forms;

partial class RevenueReportForm
{
    private DateTimePicker dtpFrom = null!;
    private DateTimePicker dtpTo = null!;
    private Button btnFilter = null!;
    private Button btnExportCsv = null!;
    private DataGridView dgvRevenue = null!;
    private DataGridView dgvBestSellers = null!;
    private Label lblTotal = null!;

    private void InitializeComponent()
    {
        Text = "Thống kê Doanh thu & Sản phẩm Bán chạy";
        ClientSize = new Size(880, 540);
        StartPosition = FormStartPosition.CenterParent;

        Controls.Add(new Label { Text = "Từ ngày:", Location = new Point(15, 18), AutoSize = true });
        dtpFrom = new DateTimePicker { Location = new Point(75, 14), Width = 140, Format = DateTimePickerFormat.Short };
        Controls.Add(new Label { Text = "Đến ngày:", Location = new Point(230, 18), AutoSize = true });
        dtpTo = new DateTimePicker { Location = new Point(300, 14), Width = 140, Format = DateTimePickerFormat.Short };
        btnFilter = new Button { Text = "Thống kê", Location = new Point(455, 13), Width = 100 };
        btnExportCsv = new Button { Text = "Xuất CSV", Location = new Point(565, 13), Width = 100 };
        btnFilter.Click += BtnFilter_Click;
        btnExportCsv.Click += BtnExportCsv_Click;

        Controls.Add(new Label { Text = "Doanh thu theo ngày:", Location = new Point(15, 52), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
        dgvRevenue = new DataGridView { Location = new Point(15, 76), Size = new Size(845, 190), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        Controls.Add(new Label { Text = "Top 5 sản phẩm bán chạy:", Location = new Point(15, 278), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
        dgvBestSellers = new DataGridView { Location = new Point(15, 302), Size = new Size(845, 185), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        lblTotal = new Label { Text = "Tổng doanh thu: 0 VNĐ", Location = new Point(15, 502), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.DarkRed };

        Controls.AddRange(new Control[] { dtpFrom, dtpTo, btnFilter, btnExportCsv, dgvRevenue, dgvBestSellers, lblTotal });
    }
}
