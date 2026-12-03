namespace CafeManagement.Desktop.Forms;

partial class CategoryManagementForm
{
    private DataGridView dgvCategories = null!;
    private TextBox txtName = null!;
    private TextBox txtDesc = null!;
    private CheckBox chkActive = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;

    private void InitializeComponent()
    {
        Text = "Quản lý Danh mục Đồ uống";
        ClientSize = new Size(760, 440);
        StartPosition = FormStartPosition.CenterParent;

        dgvCategories = new DataGridView { Location = new Point(15, 15), Size = new Size(430, 405), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;

        int x = 465;
        Controls.Add(new Label { Text = "Tên danh mục:", Location = new Point(x, 20), AutoSize = true });
        txtName = new TextBox { Location = new Point(x, 42), Width = 270 };
        Controls.Add(new Label { Text = "Mô tả:", Location = new Point(x, 82), AutoSize = true });
        txtDesc = new TextBox { Location = new Point(x, 104), Width = 270, Height = 80, Multiline = true };
        chkActive = new CheckBox { Text = "Đang hoạt động", Location = new Point(x, 198), Checked = true, AutoSize = true };

        btnAdd = new Button { Text = "Thêm", Location = new Point(x, 240), Width = 85, Height = 32 };
        btnUpdate = new Button { Text = "Sửa", Location = new Point(x + 92, 240), Width = 85, Height = 32 };
        btnDelete = new Button { Text = "Xóa", Location = new Point(x + 184, 240), Width = 85, Height = 32 };
        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;

        Controls.AddRange(new Control[] { dgvCategories, txtName, txtDesc, chkActive, btnAdd, btnUpdate, btnDelete });
    }
}
