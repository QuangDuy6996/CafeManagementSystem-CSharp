using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

partial class CategoryManagementForm
{
    private Button btnAdd = null!;
    private SearchBox searchBox = null!;
    private Button btnRefresh = null!;
    private PageHeader listHeader = null!;
    private CafeGrid dgvCategories = null!;

    private EditorPanel editor = null!;
    private TextBox txtName = null!;
    private TextBox txtDescription = null!;
    private CheckBox chkActive = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Quản lý danh mục";
        ClientSize = new Size(1060, 660);
        MinimumSize = new Size(900, 560);
        MaximizeBox = true;

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 16) };
        var header = new PageHeader("Danh mục thực đơn", "Nhóm các món theo loại (cà phê, trà, bánh...) để khách dễ tìm trên trang Web");
        btnAdd = Theme.Button("+  Thêm danh mục");
        header.AddAction(btnAdd);

        var toolbar = Theme.Toolbar();
        searchBox = new SearchBox("Tìm theo tên danh mục...", 300);
        btnRefresh = Theme.Button("Làm mới (F5)", ButtonKind.Secondary);
        toolbar.Controls.AddRange(new Control[] { searchBox, btnRefresh });

        var body = new Panel { Dock = DockStyle.Fill };
        var listCard = Theme.Card(new Padding(16, 14, 16, 14));
        listCard.Dock = DockStyle.Fill;
        listHeader = new PageHeader("Danh sách danh mục", " ");
        listHeader.TitleLabel.Font = Theme.SubHeading;
        listHeader.Padding = new Padding(0, 0, 0, 8);
        dgvCategories = new CafeGrid { Dock = DockStyle.Fill, EmptyText = "Chưa có danh mục nào." };
        dgvCategories.AddText("CategoryName", "Tên danh mục", 120);
        dgvCategories.AddText("Description", "Mô tả", 190);
        dgvCategories.AddText("ProductCount", "Số món", 55, alignRight: true, minWidth: 70);
        dgvCategories.AddBadge("StatusText", "Trạng thái", s => s == ActiveText ? Theme.Success : Theme.MutedText, 85);
        listCard.Controls.Add(dgvCategories);
        listCard.Controls.Add(listHeader);

        editor = new EditorPanel(350);
        txtName = Theme.TextBox("VD: Cà phê, Trà trái cây...", maxLength: 100);
        txtDescription = Theme.TextBox("Mô tả ngắn (không bắt buộc)", multiline: true, maxLength: 255);
        chkActive = Theme.CheckBox("Đang hoạt động (hiển thị trên Web)");
        editor.Fields.AddField("TÊN DANH MỤC *", txtName);
        editor.Fields.AddField("MÔ TẢ", txtDescription);
        editor.Fields.AddRow(chkActive);
        editor.FinishFields();

        body.Controls.Add(listCard);
        body.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 16 });
        body.Controls.Add(editor);

        content.Controls.Add(body);
        content.StackTop(header, toolbar);

        Controls.Add(content);
        Controls.Add(CreateStatusBar("Ctrl+N: thêm danh mục  ·  Ctrl+S: lưu  ·  Ctrl+F: tìm kiếm  ·  F5: làm mới  ·  Esc: đóng"));
        ResumeLayout(false);
        PerformLayout();
    }
}
