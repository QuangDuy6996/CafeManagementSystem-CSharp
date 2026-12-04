using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

partial class TableManagementForm
{
    private PageHeader header = null!;
    private Button btnAdd = null!;
    private ComboBox cboAreaFilter = null!;
    private Button btnRefresh = null!;
    private Label lblLegend = null!;
    private FlowLayoutPanel flowTables = null!;
    private Label lblEmpty = null!;

    private EditorPanel editor = null!;
    private TextBox txtName = null!;
    private ComboBox cboArea = null!;
    private NumericUpDown numCapacity = null!;
    private ComboBox cboStatus = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Sơ đồ bàn";
        ClientSize = new Size(1140, 700);
        MinimumSize = new Size(960, 600);
        MaximizeBox = true;

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 16) };
        header = new PageHeader("Sơ đồ bàn", "Xem nhanh tình trạng các bàn theo khu vực; chọn một bàn để cập nhật thông tin");
        btnAdd = Theme.Button("+  Thêm bàn");
        header.AddAction(btnAdd);

        var toolbar = Theme.Toolbar();
        cboAreaFilter = Theme.ComboBox(200);
        cboAreaFilter.Anchor = AnchorStyles.Left;
        cboAreaFilter.Margin = new Padding(0, 0, 8, 8);
        btnRefresh = Theme.Button("Làm mới (F5)", ButtonKind.Secondary);
        lblLegend = new Label { AutoSize = false, Size = new Size(10, 22), Font = Theme.Body, Margin = new Padding(12, 7, 0, 8) };
        lblLegend.Paint += LblLegend_Paint;
        toolbar.Controls.AddRange(new Control[] { cboAreaFilter, btnRefresh, lblLegend });

        var body = new Panel { Dock = DockStyle.Fill };
        var mapCard = Theme.Card(new Padding(1));
        mapCard.Dock = DockStyle.Fill;
        flowTables = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Theme.Surface,
            Padding = new Padding(20, 16, 8, 8),
            WrapContents = true
        };
        lblEmpty = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Chưa có bàn nào. Bấm \"Thêm bàn\" để tạo bàn đầu tiên.",
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Theme.MutedText,
            BackColor = Theme.Surface,
            Visible = false
        };
        mapCard.Controls.Add(flowTables);
        mapCard.Controls.Add(lblEmpty);

        editor = new EditorPanel(340);
        txtName = Theme.TextBox("VD: Bàn 11", maxLength: 50);
        cboArea = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = Theme.Input,
            MaxLength = 50,
            AutoCompleteMode = AutoCompleteMode.SuggestAppend,
            AutoCompleteSource = AutoCompleteSource.ListItems
        };
        numCapacity = Theme.Number(1, 20);
        cboStatus = Theme.ComboBox();
        editor.Fields.AddField("TÊN BÀN *", txtName);
        editor.Fields.AddField("KHU VỰC *", cboArea);
        editor.Fields.AddField("SỨC CHỨA (SỐ CHỖ NGỒI)", numCapacity);
        editor.Fields.AddField("TRẠNG THÁI", cboStatus);
        editor.FinishFields();

        body.Controls.Add(mapCard);
        body.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 16 });
        body.Controls.Add(editor);

        content.Controls.Add(body);
        content.StackTop(header, toolbar);

        Controls.Add(content);
        Controls.Add(CreateStatusBar("Nhấp vào một bàn để chỉnh sửa  ·  Ctrl+S: lưu  ·  F5: làm mới  ·  Esc: đóng"));
        ResumeLayout(false);
        PerformLayout();
    }
}
