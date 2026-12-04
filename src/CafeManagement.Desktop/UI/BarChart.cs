using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace CafeManagement.Desktop.UI;

/// <summary>Một cột trong biểu đồ: nhãn trục X, giá trị và nội dung chú thích khi rê chuột.</summary>
internal sealed record ChartPoint(string Label, decimal Value, string Tooltip);

/// <summary>
/// Biểu đồ cột tự vẽ (không cần thư viện ngoài): đường lưới với mốc "tròn số", nhãn tiền rút gọn,
/// tự giãn nhãn trục X để không chồng chữ, tô sáng cột và hiện chú thích khi rê chuột.
/// </summary>
[DesignerCategory("Code")]
internal sealed class BarChart : Control
{
    private const int GridLines = 4;
    private readonly ToolTip _toolTip = new() { InitialDelay = 0, ReshowDelay = 0, UseAnimation = false, UseFading = false };
    private IReadOnlyList<ChartPoint> _points = Array.Empty<ChartPoint>();
    private Rectangle[] _barRects = Array.Empty<Rectangle>();
    private int _hoverIndex = -1;

    public BarChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Font = Theme.Small;
    }

    [DefaultValue("Không có dữ liệu")]
    public string EmptyText { get; set; } = "Không có dữ liệu";

    public void SetData(IReadOnlyList<ChartPoint> points)
    {
        _points = points;
        _hoverIndex = -1;
        _toolTip.Hide(this);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        _barRects = Array.Empty<Rectangle>();

        decimal max = _points.Count == 0 ? 0 : _points.Max(p => p.Value);
        if (max <= 0)
        {
            TextRenderer.DrawText(g, EmptyText, Theme.Body, ClientRectangle, Theme.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        decimal niceMax = NiceCeiling(max);
        int axisLabelWidth = Enumerable.Range(0, GridLines + 1)
            .Max(i => TextRenderer.MeasureText(g, Theme.CompactMoney(niceMax * i / GridLines), Font).Width);
        int labelHeight = TextRenderer.MeasureText(g, "0", Font).Height;

        var plot = new Rectangle(
            axisLabelWidth + LogicalToDeviceUnits(10),
            LogicalToDeviceUnits(10),
            Width - axisLabelWidth - LogicalToDeviceUnits(22),
            Height - labelHeight - LogicalToDeviceUnits(22));
        if (plot.Width < 20 || plot.Height < 20)
            return;

        // Đường lưới ngang + nhãn trục Y
        using (var gridPen = new Pen(Theme.Border) { DashStyle = DashStyle.Dash })
        {
            for (int i = 0; i <= GridLines; i++)
            {
                int y = plot.Bottom - (int)Math.Round(plot.Height * i / (double)GridLines);
                if (i > 0)
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                var labelRect = new Rectangle(0, y - labelHeight / 2, axisLabelWidth + LogicalToDeviceUnits(4), labelHeight);
                TextRenderer.DrawText(g, Theme.CompactMoney(niceMax * i / GridLines), Font, labelRect, Theme.MutedText,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }
        using (var axisPen = new Pen(Theme.Latte))
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

        // Cột
        int count = _points.Count;
        float slot = plot.Width / (float)count;
        int barWidth = Math.Max(2, (int)Math.Min(slot * 0.62f, LogicalToDeviceUnits(46)));
        _barRects = new Rectangle[count];
        g.SmoothingMode = SmoothingMode.AntiAlias;

        for (int i = 0; i < count; i++)
        {
            var point = _points[i];
            int barHeight = (int)Math.Round((double)(point.Value / niceMax) * plot.Height);
            int x = plot.Left + (int)(slot * i + (slot - barWidth) / 2);
            var rect = new Rectangle(x, plot.Bottom - barHeight, barWidth, barHeight);
            _barRects[i] = new Rectangle(plot.Left + (int)(slot * i), plot.Top, Math.Max(1, (int)slot), plot.Height);

            if (barHeight <= 0)
                continue;

            Color color = i == _hoverIndex ? Theme.Caramel : Theme.Coffee;
            using var brush = new SolidBrush(color);
            int radius = Math.Min(LogicalToDeviceUnits(4), Math.Min(barWidth, barHeight) / 2);
            if (radius >= 1)
            {
                using var path = TopRoundedRect(rect, radius);
                g.FillPath(brush, path);
            }
            else
            {
                g.FillRectangle(brush, rect);
            }
        }

        // Nhãn trục X: bỏ bớt nhãn nếu không đủ chỗ để tránh chồng chữ.
        int maxLabelWidth = _points.Max(p => TextRenderer.MeasureText(g, p.Label, Font).Width) + LogicalToDeviceUnits(8);
        int step = Math.Max(1, (int)Math.Ceiling(maxLabelWidth / slot));
        for (int i = 0; i < count; i += step)
        {
            int centerX = plot.Left + (int)(slot * i + slot / 2);
            var labelRect = new Rectangle(centerX - maxLabelWidth / 2, plot.Bottom + LogicalToDeviceUnits(6), maxLabelWidth, labelHeight);
            TextRenderer.DrawText(g, _points[i].Label, Font, labelRect, i == _hoverIndex ? Theme.Espresso : Theme.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int index = Array.FindIndex(_barRects, r => r.Contains(e.Location));
        if (index == _hoverIndex)
            return;

        _hoverIndex = index;
        Invalidate();
        if (index >= 0)
            _toolTip.Show(_points[index].Tooltip, this, e.X + LogicalToDeviceUnits(14), e.Y + LogicalToDeviceUnits(14));
        else
            _toolTip.Hide(this);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverIndex = -1;
        _toolTip.Hide(this);
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _toolTip.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Làm tròn giá trị lớn nhất lên mốc dễ đọc (1, 2, 2.5, 5 × 10^n).</summary>
    private static decimal NiceCeiling(decimal value)
    {
        double v = (double)value;
        double magnitude = Math.Pow(10, Math.Floor(Math.Log10(v)));
        double normalized = v / magnitude;
        double nice = normalized <= 1 ? 1 : normalized <= 2 ? 2 : normalized <= 2.5 ? 2.5 : normalized <= 5 ? 5 : 10;
        return (decimal)(nice * magnitude);
    }

    private static GraphicsPath TopRoundedRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddLine(r.Right, r.Y + radius, r.Right, r.Bottom);
        path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
        path.CloseFigure();
        return path;
    }
}
