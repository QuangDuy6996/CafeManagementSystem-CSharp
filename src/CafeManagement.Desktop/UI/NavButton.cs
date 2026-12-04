using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace CafeManagement.Desktop.UI;

/// <summary>Mục menu ở thanh bên trái: biểu tượng + chữ, có trạng thái đang chọn và hiệu ứng rê chuột.</summary>
[DesignerCategory("Code")]
internal sealed class NavButton : Button
{
    private readonly string _glyph;
    private bool _active;
    private bool _hover;

    public NavButton(string glyph, string text)
    {
        _glyph = glyph;
        Text = text;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Theme.Espresso;
        ForeColor = Theme.SidebarText;
        Font = Theme.Body;
        Height = 46;
        Dock = DockStyle.Top;
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Active
    {
        get => _active;
        set
        {
            if (_active == value) return;
            _active = value;
            Invalidate();
        }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Espresso);

        int mx = LogicalToDeviceUnits(12);
        int my = LogicalToDeviceUnits(3);
        var pill = new Rectangle(mx, my, Width - mx * 2, Height - my * 2);

        if (_active || _hover)
        {
            Color back = _active ? Theme.EspressoLight : Theme.Blend(Theme.Espresso, Theme.EspressoLight, .55f);
            using var path = Theme.RoundedRect(pill, LogicalToDeviceUnits(8));
            using var brush = new SolidBrush(back);
            g.FillPath(brush, path);
        }

        if (_active)
        {
            int barHeight = pill.Height - LogicalToDeviceUnits(20);
            var bar = new Rectangle(pill.X, pill.Y + (pill.Height - barHeight) / 2, LogicalToDeviceUnits(3), barHeight);
            using var accent = new SolidBrush(Theme.Caramel);
            g.FillRectangle(accent, bar);
        }

        if (Focused && ShowFocusCues)
        {
            using var path = Theme.RoundedRect(Rectangle.Inflate(pill, -1, -1), LogicalToDeviceUnits(8));
            using var pen = new Pen(Theme.Caramel);
            g.DrawPath(pen, path);
        }

        var iconRect = new Rectangle(pill.X + LogicalToDeviceUnits(14), pill.Y, LogicalToDeviceUnits(24), pill.Height);
        TextRenderer.DrawText(g, _glyph, Theme.Icon, iconRect, _active ? Theme.Caramel : Theme.SidebarText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        var textRect = new Rectangle(iconRect.Right + LogicalToDeviceUnits(12), pill.Y,
            pill.Right - iconRect.Right - LogicalToDeviceUnits(16), pill.Height);
        TextRenderer.DrawText(g, Text, _active ? Theme.BodyBold : Theme.Body, textRect,
            _active ? Color.White : Theme.SidebarText,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
