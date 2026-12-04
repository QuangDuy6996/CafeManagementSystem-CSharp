using System.ComponentModel;
using System.Drawing.Drawing2D;
using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

/// <summary>
/// Màn hình chờ khi khởi động: chạy việc kết nối/khởi tạo CSDL ở luồng nền trong lúc hiển thị
/// thanh tiến trình động, để ứng dụng không bị "đơ" khi SQL Server LocalDB khởi động chậm.
/// </summary>
[DesignerCategory("Code")]
public sealed class SplashForm : Form
{
    private readonly Func<Task> _work;
    private readonly System.Windows.Forms.Timer _animation = new() { Interval = 16 };
    private float _offset;

    public SplashForm(Func<Task> work)
    {
        _work = work;
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(460, 260);
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Espresso;
        ShowInTaskbar = true;
        Text = "SGU Coffee";
        DoubleBuffered = true;
        ResumeLayout(false);

        _animation.Tick += (_, _) =>
        {
            _offset = (_offset + 0.012f) % 1.4f;
            Invalidate(ProgressBounds);
        };
    }

    /// <summary>Lỗi xảy ra trong quá trình khởi tạo (nếu có).</summary>
    public Exception? Error { get; private set; }

    private Rectangle ProgressBounds => new(
        LogicalToDeviceUnits(48), ClientSize.Height - LogicalToDeviceUnits(52),
        ClientSize.Width - LogicalToDeviceUnits(96), LogicalToDeviceUnits(4));

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _animation.Start();
        try
        {
            await Task.Run(_work);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Error = ex;
            DialogResult = DialogResult.Abort;
        }
        finally
        {
            _animation.Stop();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int w = ClientSize.Width;

        // Biểu tượng tách cà phê trong vòng tròn màu caramel
        int circle = LogicalToDeviceUnits(64);
        var circleRect = new Rectangle((w - circle) / 2, LogicalToDeviceUnits(36), circle, circle);
        using (var brush = new SolidBrush(Theme.Caramel))
            g.FillEllipse(brush, circleRect);
        using (var iconFont = new Font(Theme.Icon.FontFamily, 22f))
            TextRenderer.DrawText(g, Theme.Glyphs.Coffee, iconFont, circleRect, Theme.Espresso,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        var titleRect = new Rectangle(0, circleRect.Bottom + LogicalToDeviceUnits(14), w, LogicalToDeviceUnits(34));
        using (var titleFont = new Font(Theme.FontName, 18f, FontStyle.Bold))
            TextRenderer.DrawText(g, "SGU Coffee", titleFont, titleRect, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var subtitleRect = new Rectangle(0, titleRect.Bottom, w, LogicalToDeviceUnits(24));
        TextRenderer.DrawText(g, "Đang kết nối cơ sở dữ liệu...", Theme.Body, subtitleRect, Theme.SidebarText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // Thanh tiến trình chạy qua lại
        var track = ProgressBounds;
        using (var trackBrush = new SolidBrush(Theme.EspressoLight))
            g.FillRectangle(trackBrush, track);
        int segment = track.Width / 3;
        int x = track.X + (int)((_offset - 0.4f) * track.Width);
        var bar = Rectangle.Intersect(track, new Rectangle(x, track.Y, segment, track.Height));
        if (bar.Width > 0)
        {
            using var barBrush = new SolidBrush(Theme.Caramel);
            g.FillRectangle(barBrush, bar);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _animation.Dispose();
        base.Dispose(disposing);
    }
}
