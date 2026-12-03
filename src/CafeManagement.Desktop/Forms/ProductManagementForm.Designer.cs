namespace CafeManagement.Desktop.Forms;

partial class ProductManagementForm
{
    private DataGridView dgvProducts = null!;
    private TextBox txtSearch = null!;
    private Button btnSearch = null!;
    private TextBox txtName = null!;
    private ComboBox cboCategory = null!;
    private NumericUpDown numPrice = null!;
    private TextBox txtDescription = null!;
    private CheckBox chkAvailable = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;

    private void InitializeComponent()
    {
        Text = "Quản lý Sản phẩm / Thực đơn";
        ClientSize = new Size(920, 560);
        StartPosition = FormStartPosition.CenterParent;

        txtSearch = new TextBox { Location = new Point(15, 15), Width = 280, PlaceholderText = "Tìm tên sản phẩm..." };
        btnSearch = new Button { Text = "Tìm kiếm", Location = new Point(305, 14), Width = 90 };
        btnSearch.Click += BtnSearch_Click;

        dgvProducts = new DataGridView { Location = new Point(15, 50), Size = new Size(570, 490), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;

        int x = 605;
        Controls.Add(new Label { Text = "Tên sản phẩm:", Location = new Point(x, 50), AutoSize = true });
        txtName = new TextBox { Location = new Point(x, 72), Width = 290 };
        Controls.Add(new Label { Text = "Danh mục:", Location = new Point(x, 108), AutoSize = true });
        cboCategory = new ComboBox { Location = new Point(x, 130), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
        Controls.Add(new Label { Text = "Giá bán (VNĐ):", Location = new Point(x, 166), AutoSize = true });
        numPrice = new NumericUpDown { Location = new Point(x, 188), Width = 290, Maximum = 10000000, Increment = 1000 };
        Controls.Add(new Label { Text = "Mô tả:", Location = new Point(x, 224), AutoSize = true });
        txtDescription = new TextBox { Location = new Point(x, 246), Width = 290, Height = 80, Multiline = true };
        chkAvailable = new CheckBox { Text = "Đang kinh doanh (Hiển thị trên Web)", Location = new Point(x, 340), AutoSize = true, Checked = true };

        btnAdd = new Button { Text = "Thêm mới", Location = new Point(x, 385), Width = 90, Height = 34 };
        btnUpdate = new Button { Text = "Cập nhật", Location = new Point(x + 100, 385), Width = 90, Height = 34 };
        btnDelete = new Button { Text = "Xóa", Location = new Point(x + 200, 385), Width = 90, Height = 34 };
        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;

        Controls.AddRange(new Control[] { txtSearch, btnSearch, dgvProducts, txtName, cboCategory, numPrice, txtDescription, chkAvailable, btnAdd, btnUpdate, btnDelete });
    }
}
