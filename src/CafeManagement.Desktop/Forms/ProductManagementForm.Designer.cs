using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

partial class ProductManagementForm
{
    private PageHeader header = null!;
    private Button btnAdd = null!;
    private ComboBox cboCategoryFilter = null!;
    private SearchBox searchBox = null!;
    private Button btnRefresh = null!;
    private PageHeader listHeader = null!;
    private CafeGrid dgvProducts = null!;

    private EditorPanel editor = null!;
    private TextBox txtName = null!;
    private ComboBox cboCategory = null!;
    private NumericUpDown numPrice = null!;
    private TextBox txtDescription = null!;
    private TextBox txtImageUrl = null!;
    private CheckBox chkAvailable = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Quản lý sản phẩm";
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(1000, 620);
        MaximizeBox = true;

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 16) };
        header = new PageHeader("Thực đơn & sản phẩm", "Quản lý món, giá bán và trạng thái kinh doanh hiển thị trên trang Web");
        btnAdd = Theme.Button("+  Thêm món mới");
        header.AddAction(btnAdd);

        var toolbar = Theme.Toolbar();
        cboCategoryFilter = Theme.ComboBox(220);
        cboCategoryFilter.Anchor = AnchorStyles.Left;
        cboCategoryFilter.Margin = new Padding(0, 0, 8, 8);
        searchBox = new SearchBox("Tìm theo tên món...", 300);
        btnRefresh = Theme.Button("Làm mới (F5)", ButtonKind.Secondary);
        toolbar.Controls.AddRange(new Control[] { cboCategoryFilter, searchBox, btnRefresh });

        var body = new Panel { Dock = DockStyle.Fill };
        var listCard = Theme.Card(new Padding(16, 14, 16, 14));
        listCard.Dock = DockStyle.Fill;
        listHeader = new PageHeader("Danh sách món", " ");
        listHeader.TitleLabel.Font = Theme.SubHeading;
        listHeader.Padding = new Padding(0, 0, 0, 8);
        dgvProducts = new CafeGrid { Dock = DockStyle.Fill, EmptyText = "Không tìm thấy món nào phù hợp." };
        dgvProducts.AddText("ProductName", "Tên món", 150);
        dgvProducts.AddText("CategoryName", "Danh mục", 105, minWidth: 130);
        dgvProducts.AddMoney("Price", "Giá bán", 75);
        dgvProducts.AddBadge("StatusText", "Trạng thái", s => s == AvailableText ? Theme.Success : Theme.MutedText, 85);
        dgvProducts.AddText("Description", "Mô tả", 160);
        listCard.Controls.Add(dgvProducts);
        listCard.Controls.Add(listHeader);

        // ---- Khung nhập liệu
        editor = new EditorPanel(370);
        txtName = Theme.TextBox("VD: Cà phê sữa đá", maxLength: 150);
        cboCategory = Theme.ComboBox();
        numPrice = Theme.Number(1_000, 10_000_000, 1000, thousands: true);
        txtDescription = Theme.TextBox("Mô tả ngắn hiển thị trên Web (không bắt buộc)", multiline: true, maxLength: 500);
        txtImageUrl = Theme.TextBox("/images/products/ten-anh.jpg (không bắt buộc)", maxLength: 500);
        chkAvailable = Theme.CheckBox("Đang kinh doanh (hiển thị trên Web)");
        editor.Fields.AddField("TÊN MÓN *", txtName);
        editor.Fields.AddField("DANH MỤC *", cboCategory);
        editor.Fields.AddField("GIÁ BÁN (VNĐ) *", numPrice);
        editor.Fields.AddField("MÔ TẢ", txtDescription);
        editor.Fields.AddField("ĐƯỜNG DẪN ẢNH", txtImageUrl);
        editor.Fields.AddRow(chkAvailable);
        editor.FinishFields();

        body.Controls.Add(listCard);
        body.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 16 });
        body.Controls.Add(editor);

        content.Controls.Add(body);
        content.StackTop(header, toolbar);

        Controls.Add(content);
        Controls.Add(CreateStatusBar("Ctrl+N: thêm món  ·  Ctrl+S: lưu  ·  Ctrl+F: tìm kiếm  ·  F5: làm mới  ·  Esc: đóng"));
        ResumeLayout(false);
        PerformLayout();
    }
}
