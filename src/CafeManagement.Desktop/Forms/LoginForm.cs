using System.ComponentModel;
using System.Drawing.Drawing2D;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Exceptions;
using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

[DesignerCategory("Code")]
public partial class LoginForm : BaseForm
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockDuration = TimeSpan.FromSeconds(30);

    private readonly IAuthService _authService;
    private int _failedAttempts;
    private DateTime _lockedUntil = DateTime.MinValue;

    public LoginForm(IAuthService authService)
    {
        _authService = authService;
        InitializeComponent();
        BusyTargets = new Control[] { btnLogin, txtUsername, txtPassword, chkShowPassword };
        txtUsername.Text = "admin";
        Shown += (_, _) => txtPassword.Focus();
    }

    // Esc không đóng màn hình đăng nhập (tránh thoát ứng dụng do bấm nhầm).
    protected override bool CloseOnEscape => false;

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        if (IsBusy)
            return;

        if (DateTime.Now < _lockedUntil)
        {
            int seconds = (int)Math.Ceiling((_lockedUntil - DateTime.Now).TotalSeconds);
            ShowLoginError($"Bạn đã nhập sai quá nhiều lần. Vui lòng thử lại sau {seconds} giây.");
            return;
        }

        string username = txtUsername.Text.Trim();
        if (username.Length == 0)
        {
            ShowLoginError("Vui lòng nhập tên đăng nhập.", txtUsername);
            return;
        }
        if (txtPassword.TextLength == 0)
        {
            ShowLoginError("Vui lòng nhập mật khẩu.", txtPassword);
            return;
        }

        lblError.Visible = false;
        btnLogin.Text = "Đang đăng nhập...";
        SetBusyUi(true);
        try
        {
            var user = await _authService.LoginAsync(username, txtPassword.Text);
            if (!RoleNames.IsBackOffice(user.Role?.RoleName))
                throw new AuthenticationException("Đây là tài khoản khách hàng — chỉ dùng để đặt món trên Website, không đăng nhập được phần mềm quản lý.");
            AppSession.SignIn(user);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (AuthenticationException ex)
        {
            _failedAttempts++;
            if (_failedAttempts >= MaxFailedAttempts)
            {
                _failedAttempts = 0;
                _lockedUntil = DateTime.Now.Add(LockDuration);
            }
            ShowLoginError(ex.Message, txtPassword);
        }
        catch (CafeAppException ex)
        {
            ShowLoginError(ex.Message, txtPassword);
        }
        catch (Exception ex)
        {
            ShowLoginError("Không thể kết nối tới cơ sở dữ liệu. Chi tiết: " + ex.GetBaseException().Message);
        }
        finally
        {
            if (!IsDisposed && DialogResult != DialogResult.OK)
            {
                SetBusyUi(false);
                btnLogin.Text = "Đăng nhập";
            }
        }
    }

    private void ShowLoginError(string message, TextBox? focus = null)
    {
        lblError.Text = message;
        lblError.Visible = true;
        if (focus != null)
        {
            focus.Focus();
            focus.SelectAll();
        }
    }

    private void PnlBrand_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int left = LogicalToDeviceUnits(40);
        int width = pnlBrand.Width - left * 2;

        // Họa tiết trang trí: các vòng tròn mờ ở góc
        using (var decor = new SolidBrush(Color.FromArgb(18, Theme.Caramel)))
        {
            int big = LogicalToDeviceUnits(260);
            g.FillEllipse(decor, pnlBrand.Width - big / 2, pnlBrand.Height - big / 2 - LogicalToDeviceUnits(30), big, big);
            int small = LogicalToDeviceUnits(140);
            g.FillEllipse(decor, -small / 3, -small / 3, small, small);
        }

        int y = LogicalToDeviceUnits(64);
        int circle = LogicalToDeviceUnits(56);
        var circleRect = new Rectangle(left, y, circle, circle);
        using (var brush = new SolidBrush(Theme.Caramel))
            g.FillEllipse(brush, circleRect);
        using (var iconFont = new Font(Theme.Icon.FontFamily, 20f))
            TextRenderer.DrawText(g, Theme.Glyphs.Coffee, iconFont, circleRect, Theme.Espresso,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        y = circleRect.Bottom + LogicalToDeviceUnits(22);

        using (var titleFont = new Font(Theme.FontName, 22f, FontStyle.Bold))
        {
            var size = TextRenderer.MeasureText(g, "SGU Coffee", titleFont);
            TextRenderer.DrawText(g, "SGU Coffee", titleFont, new Point(left - LogicalToDeviceUnits(4), y), Color.White);
            y += size.Height;
        }

        var subtitle = new Rectangle(left, y, width, LogicalToDeviceUnits(48));
        TextRenderer.DrawText(g, "Hệ thống quản lý quán cà phê — bán hàng tại quầy và đơn đặt trực tuyến.",
            Theme.Body, subtitle, Theme.SidebarText, TextFormatFlags.WordBreak | TextFormatFlags.Left);
        y = subtitle.Bottom + LogicalToDeviceUnits(26);

        string[] features =
        {
            "Theo dõi đơn hàng theo thời gian thực",
            "Quản lý thực đơn, danh mục và sơ đồ bàn",
            "Báo cáo doanh thu trực quan, xuất Excel"
        };
        int rowHeight = LogicalToDeviceUnits(34);
        foreach (string feature in features)
        {
            var check = new Rectangle(left, y + LogicalToDeviceUnits(5), LogicalToDeviceUnits(22), LogicalToDeviceUnits(22));
            using (var checkBrush = new SolidBrush(Theme.EspressoLight))
                g.FillEllipse(checkBrush, check);
            using (var checkFont = new Font(Theme.Icon.FontFamily, 8f))
                TextRenderer.DrawText(g, Theme.Glyphs.Check, checkFont, check, Theme.Caramel,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, feature, Theme.Body,
                new Rectangle(check.Right + LogicalToDeviceUnits(12), y, width - check.Width - LogicalToDeviceUnits(12), rowHeight),
                Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            y += rowHeight;
        }

        TextRenderer.DrawText(g, "Phiên bản 1.0 · .NET 10 · SQL Server", Theme.Small,
            new Rectangle(left, pnlBrand.Height - LogicalToDeviceUnits(48), width, LogicalToDeviceUnits(20)),
            Theme.Latte, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }
}
