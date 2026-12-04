using System.ComponentModel;

namespace CafeManagement.Desktop.UI;

/// <summary>Tiêu đề trang: tên màn hình + mô tả ngắn bên trái, các nút thao tác chính bên phải.</summary>
[DesignerCategory("Code")]
internal sealed class PageHeader : TableLayoutPanel
{
    public PageHeader(string title, string subtitle)
    {
        Dock = DockStyle.Top;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        ColumnCount = 2;
        RowCount = 1;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Margin = new Padding(0);
        Padding = new Padding(0, 0, 0, 14);

        TitleLabel = Theme.Title(title);
        SubtitleLabel = Theme.Muted(subtitle);
        var texts = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
            Anchor = AnchorStyles.Left
        };
        texts.Controls.Add(TitleLabel);
        texts.Controls.Add(SubtitleLabel);

        Actions = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
            Anchor = AnchorStyles.Right
        };

        Controls.Add(texts, 0, 0);
        Controls.Add(Actions, 1, 0);
    }

    public Label TitleLabel { get; }
    public Label SubtitleLabel { get; }

    /// <summary>Khu vực chứa nút bên phải tiêu đề.</summary>
    public FlowLayoutPanel Actions { get; }

    public void AddAction(Control control)
    {
        control.Margin = new Padding(8, 0, 0, 0);
        Actions.Controls.Add(control);
    }
}
