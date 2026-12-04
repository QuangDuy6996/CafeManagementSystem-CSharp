using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Media;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
using CafeManagement.Core.Entities;
using CafeManagement.Desktop.UI;
using Microsoft.Extensions.DependencyInjection;

namespace CafeManagement.Desktop.Forms;

[DesignerCategory("Code")]
public partial class MainForm : BaseForm
{
    private sealed record ActiveOrderRow(int OrderId, string OrderCode, string CustomerName, string Place,
        string Waiting, decimal TotalAmount, string Status);

    private sealed record BestSellerRow(int Rank, string ProductName, int TotalQuantity);

    private const int BestSellerDays = 30;

    private readonly IDashboardService _dashboardService;
    private readonly IOrderService _orderService;
    private readonly IServiceScopeFactory _scopeFactory;
    private HashSet<int>? _knownActiveOrderIds;
    private bool _childOpen;

    public MainForm(IDashboardService dashboardService, IOrderService orderService, IServiceScopeFactory scopeFactory)
    {
        _dashboardService = dashboardService;
        _orderService = orderService;
        _scopeFactory = scopeFactory;
        InitializeComponent();
        BusyTargets = new Control[] { btnRefresh };
        ApplyPermissions();
        WireEvents();
    }

    /// <summary>Người dùng chọn "Đăng xuất" (quay về màn hình đăng nhập thay vì thoát ứng dụng).</summary>
    public bool LogoutRequested { get; private set; }

    protected override bool CloseOnEscape => false;

    private void ApplyPermissions()
    {
        // Nhân viên (Staff) không thấy các chức năng quản trị: Danh mục, Nhân viên, Báo cáo doanh thu.
        bool isAdmin = AppSession.IsAdmin;
        navCategories.Visible = isAdmin;
        navEmployees.Visible = isAdmin;
        navReports.Visible = isAdmin;
    }

    private void WireEvents()
    {
        Load += async (_, _) =>
        {
            await RunAsync(LoadDashboardAsync);
            refreshTimer.Start();
        };
        FormClosed += (_, _) => refreshTimer.Stop();
        refreshTimer.Tick += async (_, _) =>
        {
            if (!_childOpen)
                await RunSilentlyAsync(LoadDashboardAsync);
        };

        btnRefresh.Click += async (_, _) => await RunAsync(LoadDashboardAsync, "Đã làm mới số liệu.");
        navHome.Click += async (_, _) => await RunAsync(LoadDashboardAsync);
        navOrders.Click += async (_, _) => await OpenAsync<OrderManagementForm>(navOrders);
        btnAllOrders.Click += async (_, _) => await OpenAsync<OrderManagementForm>(navOrders);
        navProducts.Click += async (_, _) => await OpenAsync<ProductManagementForm>(navProducts);
        navCategories.Click += async (_, _) => await OpenAsync<CategoryManagementForm>(navCategories);
        navTables.Click += async (_, _) => await OpenAsync<TableManagementForm>(navTables);
        navEmployees.Click += async (_, _) => await OpenAsync<EmployeeManagementForm>(navEmployees);
        navReports.Click += async (_, _) => await OpenAsync<RevenueReportForm>(navReports);
        navLogout.Click += (_, _) => Logout();

        dgvActiveOrders.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0)
                await OpenSelectedOrderAsync();
        };
        dgvActiveOrders.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await OpenSelectedOrderAsync();
            }
        };
    }

    protected override bool HandleShortcut(Keys keyData)
    {
        if (keyData == Keys.F5)
        {
            btnRefresh.PerformClick();
            return true;
        }
        return false;
    }

    // ------------------------------------------------------------------ Dữ liệu

    private async Task LoadDashboardAsync()
    {
        var summary = await _dashboardService.GetSummaryAsync();
        var activeOrders = await _orderService.GetActiveOrdersAsync();
        var bestSellers = await _dashboardService.GetBestSellingProductsAsync(5, DateTime.Today.AddDays(-(BestSellerDays - 1)), DateTime.Today);

        string today = DateTime.Now.ToString("dddd, dd/MM/yyyy", Formatting.Vietnamese);
        header.SubtitleLabel.Text = $"{char.ToUpper(today[0])}{today[1..]}  ·  Xin chào, {AppSession.DisplayName}";

        cardPending.SetValue(summary.PendingOrders.ToString(), "Chờ xác nhận và đang pha chế");
        cardToday.SetValue(summary.TodayRevenue.ToVnd(), $"{summary.TodayPaidOrders} đơn đã thanh toán hôm nay");
        cardTables.SetValue($"{summary.AvailableTables}/{summary.TotalTables}", "Bàn đang trống, sẵn sàng đón khách");
        cardTotal.SetValue(summary.TotalPaidRevenue.ToVnd(), $"{summary.TotalProducts} món đang kinh doanh");

        dgvActiveOrders.Bind(activeOrders.Select(ToRow).ToList(), r => r.OrderId);
        dgvBestSellers.Bind(
            bestSellers.Select((b, i) => new BestSellerRow(i + 1, b.ProductName, b.TotalQuantity)).ToList(),
            r => r.Rank);

        NotifyNewOrders(activeOrders);
        lblLastUpdated.Text = $"Cập nhật lúc {DateTime.Now:HH:mm:ss}";
        pnlUser.Invalidate();
    }

    private static ActiveOrderRow ToRow(Order o) => new(
        o.OrderId,
        o.OrderCode,
        o.CustomerName,
        o.Table?.TableName ?? o.OrderType,
        FormatWaiting(DateTime.Now - o.OrderDate),
        o.TotalAmount,
        o.Status);

    private static string FormatWaiting(TimeSpan waited) => waited.TotalMinutes switch
    {
        < 1 => "Vừa đặt",
        < 60 => $"{(int)waited.TotalMinutes} phút",
        < 24 * 60 => $"{(int)waited.TotalHours} giờ {waited.Minutes} phút",
        _ => $"{(int)waited.TotalDays} ngày"
    };

    /// <summary>Báo cho thu ngân biết khi có đơn mới (thường là đơn khách đặt qua Web).</summary>
    private void NotifyNewOrders(List<Order> activeOrders)
    {
        var ids = activeOrders.Select(o => o.OrderId).ToHashSet();
        if (_knownActiveOrderIds != null)
        {
            int newCount = ids.Count(id => !_knownActiveOrderIds.Contains(id));
            if (newCount > 0)
            {
                SetStatus($"Có {newCount} đơn hàng mới vừa được đặt — nhấp đúp vào đơn để xử lý.", Theme.Warning);
                SystemSounds.Asterisk.Play();
            }
        }
        _knownActiveOrderIds = ids;
    }

    // ------------------------------------------------------------------ Điều hướng

    private async Task OpenSelectedOrderAsync()
    {
        if (dgvActiveOrders.SelectedItem<ActiveOrderRow>() is { } row)
            await OpenAsync<OrderManagementForm>(navOrders, form => form.InitialOrderId = row.OrderId);
    }

    /// <summary>
    /// Mở màn hình chức năng trong một DI scope riêng: mỗi cửa sổ có DbContext của riêng nó,
    /// đóng cửa sổ là giải phóng kết nối. Sau khi đóng sẽ làm mới số liệu tổng quan.
    /// </summary>
    private async Task OpenAsync<TForm>(NavButton nav, Action<TForm>? configure = null) where TForm : Form
    {
        if (_childOpen || IsBusy)
            return;

        _childOpen = true;
        SetActiveNav(nav);
        try
        {
            using var scope = _scopeFactory.CreateScope();
            using var form = scope.ServiceProvider.GetRequiredService<TForm>();
            configure?.Invoke(form);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            _childOpen = false;
            SetActiveNav(navHome);
        }

        await RunSilentlyAsync(LoadDashboardAsync);
    }

    private void SetActiveNav(NavButton active)
    {
        foreach (var nav in new[] { navHome, navOrders, navProducts, navCategories, navTables, navEmployees, navReports })
            nav.Active = nav == active;
    }

    private void Logout()
    {
        if (Confirm($"Đăng xuất khỏi tài khoản \"{AppSession.CurrentUser?.Username}\"?", "Đăng xuất"))
        {
            LogoutRequested = true;
            Close();
        }
    }

    // ------------------------------------------------------------------ Vẽ thanh bên

    private void PnlBrand_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int left = LogicalToDeviceUnits(24);
        int size = LogicalToDeviceUnits(40);
        var logo = new Rectangle(left, (pnlBrand.Height - size) / 2, size, size);
        using (var path = Theme.RoundedRect(logo, LogicalToDeviceUnits(10)))
        using (var brush = new SolidBrush(Theme.Caramel))
            g.FillPath(brush, path);
        TextRenderer.DrawText(g, Theme.Glyphs.Coffee, Theme.IconLarge, logo, Theme.Espresso,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int textLeft = logo.Right + LogicalToDeviceUnits(12);
        using var titleFont = new Font(Theme.FontName, 13f, FontStyle.Bold);
        int titleHeight = TextRenderer.MeasureText(g, "SGU Coffee", titleFont).Height;
        int smallHeight = TextRenderer.MeasureText(g, "Ág", Theme.Small).Height;
        int top = (pnlBrand.Height - titleHeight - smallHeight) / 2;
        TextRenderer.DrawText(g, "SGU Coffee", titleFont, new Point(textLeft - LogicalToDeviceUnits(3), top), Color.White);
        TextRenderer.DrawText(g, "Quản lý cửa hàng", Theme.Small, new Point(textLeft, top + titleHeight), Theme.Latte);

        using var pen = new Pen(Theme.EspressoLight);
        g.DrawLine(pen, LogicalToDeviceUnits(20), pnlBrand.Height - 1, pnlBrand.Width - LogicalToDeviceUnits(20), pnlBrand.Height - 1);
    }

    private void PnlUser_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int left = LogicalToDeviceUnits(24);
        int size = LogicalToDeviceUnits(40);
        var avatar = new Rectangle(left, (pnlUser.Height - size) / 2, size, size);
        using (var brush = new SolidBrush(Theme.Coffee))
            g.FillEllipse(brush, avatar);

        string name = AppSession.DisplayName;
        string initial = name.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?[..1].ToUpper() ?? "?";
        TextRenderer.DrawText(g, initial, Theme.SubHeading, avatar, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int textLeft = avatar.Right + LogicalToDeviceUnits(12);
        int width = pnlUser.Width - textLeft - LogicalToDeviceUnits(16);
        int nameHeight = TextRenderer.MeasureText(g, "Ág", Theme.BodyBold).Height;
        int roleHeight = TextRenderer.MeasureText(g, "Ág", Theme.Small).Height;
        int top = (pnlUser.Height - nameHeight - roleHeight) / 2;
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        TextRenderer.DrawText(g, name, Theme.BodyBold, new Rectangle(textLeft, top, width, nameHeight), Color.White, flags);
        TextRenderer.DrawText(g, $"{AppSession.RoleDisplay} · {AppSession.CurrentUser?.Username}", Theme.Small,
            new Rectangle(textLeft, top + nameHeight, width, roleHeight), Theme.Caramel, flags);

        using var pen = new Pen(Theme.EspressoLight);
        g.DrawLine(pen, LogicalToDeviceUnits(20), pnlUser.Height - 1, pnlUser.Width - LogicalToDeviceUnits(20), pnlUser.Height - 1);
    }
}
