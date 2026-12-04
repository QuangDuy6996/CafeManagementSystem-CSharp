using System.Drawing.Printing;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;

namespace CafeManagement.Desktop.UI;

/// <summary>
/// In hóa đơn khổ giấy in nhiệt 80 mm bằng <see cref="PrintDocument"/> (xem trước trước khi in).
/// </summary>
public static class InvoicePrinter
{
    private const int PaperWidth = 315; // 80 mm tính theo đơn vị 1/100 inch
    private const int Margin = 12;

    public static void ShowPreview(IWin32Window owner, Order order)
    {
        using var document = new PrintDocument { DocumentName = $"Hoa don {order.OrderCode}" };
        document.DefaultPageSettings.PaperSize = new PaperSize("Receipt80", PaperWidth, EstimateHeight(order));
        document.DefaultPageSettings.Margins = new Margins(Margin, Margin, Margin, Margin);
        document.PrintPage += (_, e) => Draw(e.Graphics!, order);

        using var preview = new PrintPreviewDialog
        {
            Document = document,
            Width = 520,
            Height = 760,
            StartPosition = FormStartPosition.CenterParent,
            Text = $"Xem trước hóa đơn {order.OrderCode}",
            ShowIcon = false
        };
        preview.PrintPreviewControl.Zoom = 1.25;
        preview.ShowDialog(owner);
    }

    private static int EstimateHeight(Order order) => 420 + order.OrderDetails.Count * 34 + (string.IsNullOrWhiteSpace(order.Note) ? 0 : 40);

    private static void Draw(Graphics g, Order order)
    {
        using var brand = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var title = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var body = new Font("Segoe UI", 7.5f);
        using var bold = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        using var small = new Font("Segoe UI", 6.5f);
        using var total = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var dash = new Pen(Color.Gray) { DashPattern = new[] { 3f, 3f } };

        float left = Margin, right = PaperWidth - Margin, width = right - left, y = Margin;
        var center = new StringFormat { Alignment = StringAlignment.Center };
        var alignRight = new StringFormat { Alignment = StringAlignment.Far };

        void Center(string text, Font font) { g.DrawString(text, font, Brushes.Black, new RectangleF(left, y, width, 40), center); y += font.GetHeight(g) + 2; }
        void Row(string label, string value, Font font) { g.DrawString(label, font, Brushes.Black, left, y); g.DrawString(value, font, Brushes.Black, new RectangleF(left, y, width, 30), alignRight); y += font.GetHeight(g) + 2; }
        void Line() { y += 3; g.DrawLine(dash, left, y, right, y); y += 5; }

        bool isPaid = order.Status == OrderStatuses.Paid;
        Center("SGU COFFEE HOUSE", brand);
        Center("273 An Dương Vương, Quận 5, TP.HCM", small);
        y += 4;
        Center(isPaid ? "HÓA ĐƠN THANH TOÁN" : "PHIẾU ĐẶT MÓN", title);
        Center($"Số: {order.OrderCode}", body);
        Line();

        Row("Thời gian", order.OrderDate.ToVnDateTime(), body);
        Row("Khách hàng", order.CustomerName, body);
        if (!string.IsNullOrEmpty(order.CustomerPhone)) Row("Điện thoại", order.CustomerPhone, body);
        Row("Hình thức", order.OrderType + (order.Table != null ? " · " + order.Table.TableName : ""), body);
        if (order.User != null) Row("Thu ngân", order.User.FullName, body);
        Row("Trạng thái", order.Status, bold);
        Line();

        Row("Món", "Thành tiền", bold);
        foreach (var d in order.OrderDetails)
        {
            string name = d.Product?.ProductName ?? $"Món #{d.ProductId}";
            Row(name, (d.Quantity * d.UnitPrice).ToVnd(), body);
            g.DrawString($"   {d.Quantity} × {d.UnitPrice.ToVnd()}", small, Brushes.DimGray, left, y);
            y += small.GetHeight(g) + 3;
        }
        Line();

        Row("Số lượng món", order.OrderDetails.Sum(d => d.Quantity).ToString(), body);
        Row("TỔNG CỘNG", order.TotalAmount.ToVnd(), total);
        if (!string.IsNullOrWhiteSpace(order.Note))
        {
            Line();
            g.DrawString("Ghi chú: " + order.Note, small, Brushes.Black, new RectangleF(left, y, width, 40));
            y += 32;
        }
        Line();
        Center(isPaid ? "Cảm ơn quý khách và hẹn gặp lại!" : "Phiếu này chưa phải hóa đơn thanh toán.", small);
        Center($"In lúc {DateTime.Now.ToVnDateTime()}", small);

        if (order.Status == OrderStatuses.Cancelled)
        {
            using var stamp = new Font("Segoe UI", 20f, FontStyle.Bold);
            using var red = new SolidBrush(Color.FromArgb(90, Color.Firebrick));
            var state = g.Save();
            g.TranslateTransform(PaperWidth / 2f, 170);
            g.RotateTransform(-18);
            g.DrawString("ĐÃ HỦY", stamp, red, 0, 0, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            g.Restore(state);
        }
    }
}
