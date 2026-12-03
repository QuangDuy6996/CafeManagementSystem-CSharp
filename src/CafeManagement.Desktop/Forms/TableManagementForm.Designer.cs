using CafeManagement.Core.Entities;

namespace CafeManagement.Desktop.Forms;

partial class TableManagementForm
{
    private DataGridView dgvTables = null!;
    private TextBox txtName = null!;
    private TextBox txtArea = null!;
    private NumericUpDown numCapacity = null!;
    private ComboBox cboStatus = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;

    private void InitializeComponent()
    {
        Text = "Quản lý Bàn phục vụ";
        ClientSize = new Size(760, 440);
        StartPosition = FormStartPosition.CenterParent;

        dgvTables = new DataGridView { Location = new Point(15, 15), Size = new Size(440, 405), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgvTables.SelectionChanged += DgvTables_SelectionChanged;

        int x = 475;
        Controls.Add(new Label { Text = "Tên bàn:", Location = new Point(x, 20), AutoSize = true });
        txtName = new TextBox { Location = new Point(x, 42), Width = 260 };
        Controls.Add(new Label { Text = "Khu vực:", Location = new Point(x, 82), AutoSize = true });
        txtArea = new TextBox { Location = new Point(x, 104), Width = 260, Text = "Tầng 1" };
        Controls.Add(new Label { Text = "Sức chứa:", Location = new Point(x, 144), AutoSize = true });
        numCapacity = new NumericUpDown { Location = new Point(x, 166), Width = 260, Minimum = 1, Maximum = 20, Value = 4 };
        Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(x, 206), AutoSize = true });
        cboStatus = new ComboBox { Location = new Point(x, 228), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        cboStatus.Items.AddRange(CafeTable.AllowedStatuses);
        cboStatus.SelectedIndex = 0;

        btnAdd = new Button { Text = "Thêm", Location = new Point(x, 275), Width = 80, Height = 32 };
        btnUpdate = new Button { Text = "Cập nhật", Location = new Point(x + 90, 275), Width = 80, Height = 32 };
        btnDelete = new Button { Text = "Xóa", Location = new Point(x + 180, 275), Width = 80, Height = 32 };
        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;

        Controls.AddRange(new Control[] { dgvTables, txtName, txtArea, numCapacity, cboStatus, btnAdd, btnUpdate, btnDelete });
    }
}
