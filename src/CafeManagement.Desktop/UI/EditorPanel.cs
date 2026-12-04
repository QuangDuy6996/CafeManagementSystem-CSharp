using System.ComponentModel;

namespace CafeManagement.Desktop.UI;

/// <summary>Một lựa chọn trong ComboBox (khóa + chữ hiển thị).</summary>
internal sealed record ListItem(int Id, string Text)
{
    public override string ToString() => Text;
}

/// <summary>
/// Khung nhập liệu bên phải của các màn hình quản lý: tiêu đề chế độ (Thêm mới / Cập nhật),
/// các ô nhập xếp dọc và nhóm nút Lưu / Hủy / Xóa. Tự cuộn khi cửa sổ thấp.
/// </summary>
[DesignerCategory("Code")]
internal sealed class EditorPanel : Panel
{
    public EditorPanel(int width = 360)
    {
        Dock = DockStyle.Right;
        Width = width;
        BackColor = Theme.Surface;
        Padding = new Padding(22, 18, 22, 18);
        AutoScroll = true;

        Fields = Theme.FieldStack();
        TitleLabel = Theme.SectionTitle(string.Empty);
        SubtitleLabel = Theme.Muted(string.Empty);
        SubtitleLabel.MaximumSize = new Size(width - 60, 0);
        SubtitleLabel.Margin = new Padding(0, 0, 0, 4);
        Fields.AddRow(TitleLabel);
        Fields.AddRow(SubtitleLabel);

        SaveButton = Theme.Button("Lưu");
        CancelButton = Theme.Button("Hủy", ButtonKind.Secondary);
        DeleteButton = Theme.Button("Xóa", ButtonKind.Danger);
        Buttons = Theme.ButtonRow(SaveButton, CancelButton, DeleteButton);

        Controls.Add(Fields);
    }

    public TableLayoutPanel Fields { get; }
    public Label TitleLabel { get; }
    public Label SubtitleLabel { get; }
    public Button SaveButton { get; }
    public Button CancelButton { get; }
    public Button DeleteButton { get; }
    public FlowLayoutPanel Buttons { get; }

    /// <summary>Gọi sau khi đã thêm hết các ô nhập để đặt nhóm nút ở cuối.</summary>
    public void FinishFields() => Fields.AddRow(Buttons);

    public void SetMode(string title, string subtitle, string saveText, bool showDelete)
    {
        TitleLabel.Text = title;
        SubtitleLabel.Text = subtitle;
        SaveButton.Text = saveText;
        DeleteButton.Visible = showDelete;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }

    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        Invalidate();
    }
}
