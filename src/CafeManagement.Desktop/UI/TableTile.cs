using System.ComponentModel;
using System.Drawing.Drawing2D;
using CafeManagement.Core.Entities;

namespace CafeManagement.Desktop.UI;

/// <summary>Ô hiển thị một bàn trên sơ đồ bàn: tên, khu vực, số chỗ và trạng thái theo màu.</summary>
[DesignerCategory("Code")]
internal sealed class TableTile : Control
{
    private bool _selected;
    private bool _hover;

    public TableTile(CafeTable table)
    {
        Table = table;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Size = new Size(LogicalToDeviceUnits(156), LogicalToDeviceUnits(104));
        Margin = new Padding(0, 0, LogicalToDeviceUnits(12), LogicalToDeviceUnits(12));
        Cursor = Cursors.Hand;
        TabStop = true;
        AccessibleName = $"{table.TableName} - {table.Status}";
    }

    public CafeTable Table { get; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Selected
    {
        get => _selected;
        set
        {
            if (_selected == value) return;
            _selected = value;
            Invalidate();
        }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        base.OnMouseDown(e);
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Space or Keys.Enter || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Space or Keys.Enter)
            OnClick(EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);

        Color statusColor = Theme.TableStatusColor(Table.Status);
        int radius = LogicalToDeviceUnits(10);
        var card = new Rectangle(1, 1, Width - 3, Height - 3);

        using (var path = Theme.RoundedRect(card, radius))
        {
            using var fill = new SolidBrush(_hover && !_selected ? Theme.RowAlt : Theme.Surface);
            g.FillPath(fill, path);

            // Dải màu trạng thái ở cạnh trái
            var oldClip = g.Clip;
            g.SetClip(path);
            using (var strip = new SolidBrush(statusColor))
                g.FillRectangle(strip, card.X, card.Y, LogicalToDeviceUnits(5), card.Height);
            g.Clip = oldClip;

            using var border = new Pen(_selected ? Theme.Coffee : _hover ? Theme.Latte : Theme.Border, _selected ? 2f : 1f);
            g.DrawPath(border, path);
        }

        if (Focused && ShowFocusCues && !_selected)
        {
            using var focus = Theme.RoundedRect(Rectangle.Inflate(card, -3, -3), radius);
            using var pen = new Pen(Theme.Caramel) { DashStyle = DashStyle.Dot };
            g.DrawPath(pen, focus);
        }

        int left = LogicalToDeviceUnits(18);
        int top = LogicalToDeviceUnits(12);
        int width = Width - left - LogicalToDeviceUnits(12);
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis |
                                      TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

        int nameHeight = TextRenderer.MeasureText(g, "Ág", Theme.SubHeading, Size.Empty, flags).Height;
        TextRenderer.DrawText(g, Table.TableName, Theme.SubHeading, new Rectangle(left, top, width, nameHeight), Theme.Espresso, flags);
        top += nameHeight + LogicalToDeviceUnits(2);

        int smallHeight = TextRenderer.MeasureText(g, "Ág", Theme.Small, Size.Empty, flags).Height;
        TextRenderer.DrawText(g, $"{Table.Area} · {Table.Capacity} chỗ", Theme.Small,
            new Rectangle(left, top, width, smallHeight), Theme.MutedText, flags);

        // Nhãn trạng thái bo tròn ở đáy ô
        Size textSize = TextRenderer.MeasureText(g, Table.Status, Theme.SmallBold, Size.Empty, TextFormatFlags.NoPadding);
        int badgeHeight = textSize.Height + LogicalToDeviceUnits(8);
        var badge = new Rectangle(left, card.Bottom - badgeHeight - LogicalToDeviceUnits(10),
            Math.Min(textSize.Width + LogicalToDeviceUnits(20), width), badgeHeight);
        using (var badgePath = Theme.RoundedRect(badge, badgeHeight / 2))
        using (var badgeBrush = new SolidBrush(Theme.Blend(statusColor, Color.White, .87f)))
            g.FillPath(badgeBrush, badgePath);
        TextRenderer.DrawText(g, Table.Status, Theme.SmallBold, badge, statusColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }
}
