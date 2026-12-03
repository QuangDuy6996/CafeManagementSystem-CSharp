using CafeManagement.Core.Entities;

namespace CafeManagement.Desktop.Forms;

partial class OrderManagementForm
{
    private ComboBox cboFilterStatus = null!;
    private TextBox txtSearch = null!;
    private Button btnSearch = null!;
    private DataGridView dgvOrders = null!;
    private DataGridView dgvDetails = null!;
    private ComboBox cboNewStatus = null!;
    private Button btnUpdateStatus = null!;
    private Label lblEventLog = null!;

    private void InitializeComponent()
    {
        Text = "Quản lý Đơn hàng (Đồng bộ Web & Tại quán)";
        ClientSize = new Size(960, 580);
        StartPosition = FormStartPosition.CenterParent;

        cboFilterStatus = new ComboBox { Location = new Point(15, 14), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
        cboFilterStatus.Items.Add("Tất cả");
        cboFilterStatus.Items.AddRange(Order.AllowedStatuses);
        cboFilterStatus.SelectedIndex = 0;

        txtSearch = new TextBox { Location = new Point(185, 14), Width = 260, PlaceholderText = "Tìm mã đơn, tên khách, SĐT..." };
        btnSearch = new Button { Text = "Lọc / Làm mới", Location = new Point(455, 13), Width = 110 };
        btnSearch.Click += BtnSearch_Click;

        dgvOrders = new DataGridView { Location = new Point(15, 50), Size = new Size(930, 270), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

        Controls.Add(new Label { Text = "Chi tiết món của đơn đang chọn:", Location = new Point(15, 330), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
        dgvDetails = new DataGridView { Location = new Point(15, 355), Size = new Size(620, 175), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        Controls.Add(new Label { Text = "Cập nhật trạng thái đơn:", Location = new Point(655, 355), AutoSize = true });
        cboNewStatus = new ComboBox { Location = new Point(655, 380), Width = 285, DropDownStyle = ComboBoxStyle.DropDownList };
        cboNewStatus.Items.AddRange(Order.AllowedStatuses);
        btnUpdateStatus = new Button { Text = "Lưu trạng thái", Location = new Point(655, 420), Width = 285, Height = 36, BackColor = Color.FromArgb(109, 76, 65), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnUpdateStatus.Click += BtnUpdateStatus_Click;

        lblEventLog = new Label { Text = "Sẵn sàng đồng bộ đơn hàng từ SQL Server.", Location = new Point(15, 545), AutoSize = true, ForeColor = Color.DarkSlateGray };

        Controls.AddRange(new Control[] { cboFilterStatus, txtSearch, btnSearch, dgvOrders, dgvDetails, cboNewStatus, btnUpdateStatus, lblEventLog });
    }
}
