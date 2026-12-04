using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace CafeManagement.Desktop.UI;

/// <summary>Thẻ chỉ số (KPI) tự vẽ: tiêu đề, giá trị lớn, chú thích và biểu tượng tròn bên phải.</summary>
[DesignerCategory("Code")]
internal sealed class StatCard : Control
{
    private string _title;
    private string _value = "—";
    private string _caption = string.Empty;
    private readonly string _glyph;
    private readonly Color _accent;

    public StatCard(string title, string glyph, Color accent)
    {
        _title = title;
        _glyph = glyph;
        _accent = accent;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Theme.Cream;
        Margin = new Padding(0, 0, 16, 0);
        Dock = DockStyle.Fill;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Title { get => _title; set { _title = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Value { get => _value; set { _value = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Caption { get => _caption; set { _caption = value; Invalidate(); } }

    public void SetValue(string value, string caption)
    {
        _value = value;
        _caption = caption;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Cream);

        var card = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Theme.RoundedRect(card, LogicalToDeviceUnits(10)))
        using (var fill = new SolidBrush(Theme.Surface))
        using (var border = new Pen(Theme.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        int pad = LogicalToDeviceUnits(18);
        int iconSize = LogicalToDeviceUnits(44);
        var iconRect = new Rectangle(Width - pad - iconSize, pad, iconSize, iconSize);
        using (var iconBrush = new SolidBrush(Theme.Blend(_accent, Color.White, .86f)))
            g.FillEllipse(iconBrush, iconRect);
        TextRenderer.DrawText(g, _glyph, Theme.IconLarge, iconRect, _accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int textWidth = Math.Max(10, iconRect.Left - pad - LogicalToDeviceUnits(8));
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis |
                                      TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

        int y = pad;
        int titleHeight = TextRenderer.MeasureText(g, "Ág", Theme.SmallBold, Size.Empty, flags).Height;
        TextRenderer.DrawText(g, _title.ToUpperInvariant(), Theme.SmallBold,
            new Rectangle(pad, y, textWidth, titleHeight), Theme.MutedText, flags);
        y += titleHeight + LogicalToDeviceUnits(6);

        // Tự thu nhỏ cỡ chữ của giá trị nếu thẻ hẹp (VD: số tiền lớn), tránh bị cắt chữ.
        Font valueFont = Theme.KpiValue;
        Font? scaled = null;
        Size valueSize = TextRenderer.MeasureText(g, _value, valueFont, Size.Empty, flags);
        float size = valueFont.Size;
        while (valueSize.Width > textWidth && size > 10f)
        {
            size -= 1f;
            scaled?.Dispose();
            scaled = new Font(valueFont.FontFamily, size, FontStyle.Bold);
            valueSize = TextRenderer.MeasureText(g, _value, scaled, Size.Empty, flags);
        }
        TextRenderer.DrawText(g, _value, scaled ?? valueFont,
            new Rectangle(pad, y, textWidth, valueSize.Height), Theme.Espresso, flags);
        scaled?.Dispose();

        if (_caption.Length > 0)
        {
            int captionHeight = TextRenderer.MeasureText(g, "Ág", Theme.Small, Size.Empty, flags).Height;
            TextRenderer.DrawText(g, _caption, Theme.Small,
                new Rectangle(pad, Height - pad - captionHeight + LogicalToDeviceUnits(2), Width - pad * 2, captionHeight),
                Theme.MutedText, flags);
        }
    }
}
