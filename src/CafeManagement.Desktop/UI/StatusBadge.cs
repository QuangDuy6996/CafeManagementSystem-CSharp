using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace CafeManagement.Desktop.UI;

/// <summary>Nhãn trạng thái dạng viên thuốc bo tròn (nền nhạt, chữ đậm cùng màu).</summary>
[DesignerCategory("Code")]
internal sealed class StatusBadge : Control
{
    private Color _color = Theme.MutedText;

    public StatusBadge()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Font = Theme.SmallBold;
        Margin = new Padding(0);
        TabStop = false;
    }

    public void SetStatus(string text, Color color)
    {
        Text = text;
        _color = color;
        Size = GetPreferredSize(Size.Empty);
        Invalidate();
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        Size text = TextRenderer.MeasureText(string.IsNullOrEmpty(Text) ? " " : Text, Font, Size.Empty, TextFormatFlags.NoPadding);
        return new Size(text.Width + LogicalToDeviceUnits(22), text.Height + LogicalToDeviceUnits(10));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);
        if (string.IsNullOrEmpty(Text))
            return;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Theme.RoundedRect(rect, rect.Height / 2))
        using (var brush = new SolidBrush(Theme.Blend(_color, Color.White, .87f)))
            g.FillPath(brush, path);
        TextRenderer.DrawText(g, Text, Font, rect, _color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
    }
}
