using System.Drawing.Drawing2D;
using System.Globalization;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;

namespace CafeManagement.Desktop.UI;

public enum ButtonKind { Primary, Secondary, Success, Warning, Danger }

/// <summary>
/// Bảng màu, phông chữ và các hàm tạo control có phong cách thống nhất cho toàn bộ ứng dụng Desktop
/// (đồng bộ tông màu "cà phê" với giao diện Web).
/// </summary>
internal static class Theme
{
    public static readonly Color Espresso = Color.FromArgb(62, 39, 35);
    public static readonly Color EspressoLight = Color.FromArgb(84, 57, 50);
    public static readonly Color Coffee = Color.FromArgb(109, 76, 65);
    public static readonly Color CoffeeDark = Color.FromArgb(78, 52, 46);
    public static readonly Color Caramel = Color.FromArgb(212, 160, 86);
    public static readonly Color Latte = Color.FromArgb(215, 204, 200);
    public static readonly Color Cream = Color.FromArgb(250, 247, 242);
    public static readonly Color Cream2 = Color.FromArgb(243, 236, 227);
    public static readonly Color Surface = Color.White;
    public static readonly Color Border = Color.FromArgb(232, 224, 216);
    public static readonly Color Text = Color.FromArgb(44, 36, 32);
    public static readonly Color MutedText = Color.FromArgb(122, 110, 104);
    public static readonly Color SidebarText = Color.FromArgb(222, 210, 204);
    public static readonly Color Success = Color.FromArgb(46, 125, 50);
    public static readonly Color Warning = Color.FromArgb(214, 118, 0);
    public static readonly Color Danger = Color.FromArgb(198, 40, 40);
    public static readonly Color Info = Color.FromArgb(21, 101, 192);
    public static readonly Color RowAlt = Color.FromArgb(252, 250, 247);
    public static readonly Color RowSelected = Color.FromArgb(240, 228, 218);

    public const string FontName = "Segoe UI";
    public static readonly Font Body = new(FontName, 9.75f);
    public static readonly Font BodyBold = new(FontName, 9.75f, FontStyle.Bold);
    public static readonly Font Small = new(FontName, 8.75f);
    public static readonly Font SmallBold = new(FontName, 8.75f, FontStyle.Bold);
    public static readonly Font Input = new(FontName, 10.5f);
    public static readonly Font Heading = new(FontName, 16f, FontStyle.Bold);
    public static readonly Font SubHeading = new(FontName, 11.5f, FontStyle.Bold);
    public static readonly Font KpiValue = new(FontName, 17f, FontStyle.Bold);

    /// <summary>Phông biểu tượng có sẵn trên Windows 10/11.</summary>
    public static readonly Font Icon = new("Segoe MDL2 Assets", 12f);
    public static readonly Font IconLarge = new("Segoe MDL2 Assets", 15f);

    /// <summary>Mã ký tự biểu tượng trong phông Segoe MDL2 Assets.</summary>
    public static class Glyphs
    {
        public const string Home = "";
        public const string Orders = "";
        public const string Coffee = "";
        public const string Tag = "";
        public const string Tables = "";
        public const string People = "";
        public const string Chart = "";
        public const string Refresh = "";
        public const string Power = "";
        public const string Clock = "";
        public const string Payment = "";
        public const string Bank = "";
        public const string Contact = "";
        public const string Search = "";
        public const string Check = "";
        public const string Calendar = "";
        public const string Receipt = "";
    }

    // ------------------------------------------------------------------ Buttons

    public static Button Button(string text, ButtonKind kind = ButtonKind.Primary)
    {
        var (back, fore, hover, border) = kind switch
        {
            ButtonKind.Secondary => (Surface, Coffee, Cream2, Border),
            ButtonKind.Success => (Success, Color.White, Darken(Success, .15f), Success),
            ButtonKind.Warning => (Warning, Color.White, Darken(Warning, .15f), Warning),
            ButtonKind.Danger => (Surface, Danger, Color.FromArgb(253, 236, 234), Color.FromArgb(240, 196, 192)),
            _ => (Coffee, Color.White, CoffeeDark, Coffee)
        };

        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowOnly,
            MinimumSize = new Size(96, 36),
            Padding = new Padding(10, 0, 10, 0),
            Margin = new Padding(0, 0, 8, 8),
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = fore,
            Font = BodyBold,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = border;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = hover;
        button.FlatAppearance.MouseDownBackColor = hover;

        // Nút bị vô hiệu hóa (theo quyền hoặc khi đang xử lý) được làm mờ cho dễ nhận biết.
        button.EnabledChanged += (_, _) =>
        {
            button.BackColor = button.Enabled ? back : Blend(back, Cream, .6f);
            button.FlatAppearance.BorderColor = button.Enabled ? border : Blend(border, Cream, .6f);
        };
        return button;
    }

    // ------------------------------------------------------------------ Labels & inputs

    public static Label Title(string text) => new()
    {
        Text = text, AutoSize = true, Font = Heading, ForeColor = Espresso, Margin = new Padding(0), UseMnemonic = false
    };

    public static Label SectionTitle(string text) => new()
    {
        Text = text, AutoSize = true, Font = SubHeading, ForeColor = Espresso, Margin = new Padding(0, 0, 0, 4)
    };

    public static Label Muted(string text) => new()
    {
        Text = text, AutoSize = true, Font = Body, ForeColor = MutedText, Margin = new Padding(0, 2, 0, 0)
    };

    public static Label FieldLabel(string text) => new()
    {
        Text = text, AutoSize = true, Font = SmallBold, ForeColor = MutedText, Margin = new Padding(0, 10, 0, 4)
    };

    public static TextBox TextBox(string? placeholder = null, bool multiline = false, int maxLength = 32767) => new()
    {
        PlaceholderText = placeholder ?? string.Empty,
        BorderStyle = BorderStyle.FixedSingle,
        Font = Input,
        Multiline = multiline,
        ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None,
        MaxLength = maxLength,
        Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
        Margin = new Padding(0, 0, 0, 2),
        Height = multiline ? 78 : 27
    };

    /// <summary>ComboBox dạng danh sách chọn, tự vẽ để cao bằng nút bấm và có màu chọn đồng bộ.</summary>
    /// <summary>Chỉ cho gõ/dán chữ số (dùng cho số điện thoại).</summary>
    public static TextBox DigitsOnly(this TextBox box)
    {
        box.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        box.TextChanged += (_, _) => CleanText(box, c => char.IsDigit(c));
        return box;
    }

    /// <summary>Chỉ cho gõ/dán chữ cái (có dấu), khoảng trắng và dấu . ' - (dùng cho họ tên).</summary>
    public static TextBox NameOnly(this TextBox box)
    {
        static bool Allowed(char c) => char.IsLetter(c) || char.IsWhiteSpace(c) || c is '.' or '\'' or '-'
                                       || System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark;
        box.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !Allowed(e.KeyChar);
        box.TextChanged += (_, _) => CleanText(box, Allowed);
        return box;
    }

    private static void CleanText(TextBox box, Func<char, bool> allowed)
    {
        string cleaned = new(box.Text.Where(allowed).ToArray());
        if (cleaned == box.Text)
            return;
        int caret = Math.Max(0, box.SelectionStart - (box.Text.Length - cleaned.Length));
        box.Text = cleaned;
        box.SelectionStart = Math.Min(caret, cleaned.Length);
    }

    public static ComboBox ComboBox(int width = 0)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            DrawMode = DrawMode.OwnerDrawFixed,
            Font = Input,
            BackColor = Surface,
            ForeColor = Text,
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            Margin = new Padding(0, 0, 0, 2),
            IntegralHeight = false,
            MaxDropDownItems = 12
        };
        combo.ItemHeight = combo.LogicalToDeviceUnits(28);
        if (width > 0)
            combo.Width = width;

        combo.DrawItem += (_, e) =>
        {
            bool isEditPortion = (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool selected = (e.State & DrawItemState.Selected) != 0 && !isEditPortion;
            Color back = !combo.Enabled ? Cream2 : selected ? RowSelected : Surface;
            using (var brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, e.Bounds);

            if (e.Index < 0)
                return;

            var bounds = Rectangle.Inflate(e.Bounds, -combo.LogicalToDeviceUnits(6), 0);
            TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font, bounds,
                combo.Enabled ? Text : MutedText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        };
        return combo;
    }

    public static NumericUpDown Number(decimal min, decimal max, decimal increment = 1, bool thousands = false) => new()
    {
        Minimum = min,
        Maximum = max,
        Increment = increment,
        ThousandsSeparator = thousands,
        BorderStyle = BorderStyle.FixedSingle,
        Font = Input,
        TextAlign = HorizontalAlignment.Right,
        Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
        Margin = new Padding(0, 0, 0, 2)
    };

    public static CheckBox CheckBox(string text, bool isChecked = true) => new()
    {
        Text = text, Checked = isChecked, AutoSize = true, Font = Body, ForeColor = Text,
        Margin = new Padding(0, 12, 0, 4), Cursor = Cursors.Hand
    };

    // ------------------------------------------------------------------ Containers

    /// <summary>Thẻ nền trắng có viền mảnh.</summary>
    public static Panel Card(Padding? padding = null)
    {
        var panel = new Panel { BackColor = Surface, Padding = padding ?? new Padding(20) };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        return panel;
    }

    /// <summary>Bố cục 1 cột, các control tự giãn theo chiều ngang (dùng cho form nhập liệu).</summary>
    public static TableLayoutPanel FieldStack() => new()
    {
        ColumnCount = 1,
        Dock = DockStyle.Top,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        GrowStyle = TableLayoutPanelGrowStyle.AddRows,
        ColumnStyles = { new ColumnStyle(SizeType.Percent, 100f) },
        Margin = new Padding(0),
        Padding = new Padding(0)
    };

    /// <summary>Thêm một nhãn + ô nhập vào bố cục 1 cột; trả về nhãn để có thể đổi chữ khi cần.</summary>
    public static Label AddField(this TableLayoutPanel stack, string label, Control input)
    {
        var caption = FieldLabel(label);
        stack.Controls.Add(caption);
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        stack.Controls.Add(input);
        return caption;
    }

    public static void AddRow(this TableLayoutPanel stack, Control control)
    {
        stack.Controls.Add(control);
    }

    /// <summary>
    /// Xếp các control từ trên xuống dưới theo đúng thứ tự truyền vào (Dock = Top).
    /// WinForms dock theo thứ tự ngược với thứ tự thêm, nên hàm này thêm ngược lại cho dễ đọc.
    /// </summary>
    public static void StackTop(this Control parent, params Control[] topToBottom)
    {
        for (int i = topToBottom.Length - 1; i >= 0; i--)
        {
            topToBottom[i].Dock = DockStyle.Top;
            parent.Controls.Add(topToBottom[i]);
        }
    }

    /// <summary>Xếp các control từ dưới lên (control đầu tiên nằm sát đáy nhất).</summary>
    public static void StackBottom(this Control parent, params Control[] bottomToTop)
    {
        for (int i = bottomToTop.Length - 1; i >= 0; i--)
        {
            bottomToTop[i].Dock = DockStyle.Bottom;
            parent.Controls.Add(bottomToTop[i]);
        }
    }

    public static FlowLayoutPanel ButtonRow(params Control[] buttons)
    {
        var row = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            Margin = new Padding(0, 16, 0, 0),
            Padding = new Padding(0)
        };
        row.Controls.AddRange(buttons);
        return row;
    }

    /// <summary>Thanh công cụ phía trên (các control xếp ngang, căn giữa theo chiều dọc).</summary>
    public static FlowLayoutPanel Toolbar() => new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        FlowDirection = FlowDirection.LeftToRight,
        WrapContents = true,
        Padding = new Padding(0, 0, 0, 8),
        Margin = new Padding(0)
    };

    public static Control Spacer(int height) => new Panel { Dock = DockStyle.Top, Height = height, BackColor = Color.Transparent };

    // ------------------------------------------------------------------ Status colors

    public static Color OrderStatusColor(string? status) => status switch
    {
        OrderStatuses.Pending => Warning,
        OrderStatuses.Preparing => Info,
        OrderStatuses.Paid => Success,
        OrderStatuses.Cancelled => Danger,
        _ => Text
    };

    public static Color TableStatusColor(string? status) => status switch
    {
        TableStatuses.Available => Success,
        TableStatuses.Occupied => Warning,
        TableStatuses.Reserved => Info,
        _ => Text
    };

    // ------------------------------------------------------------------ Helpers

    /// <summary>Rút gọn số tiền cho trục biểu đồ: 1.500.000 → "1,5 tr".</summary>
    public static string CompactMoney(decimal value)
    {
        CultureInfo vi = Formatting.Vietnamese;
        return value switch
        {
            >= 1_000_000_000m => (value / 1_000_000_000m).ToString("0.#", vi) + " tỷ",
            >= 1_000_000m => (value / 1_000_000m).ToString("0.#", vi) + " tr",
            >= 1_000m => (value / 1_000m).ToString("0.#", vi) + "k",
            _ => value.ToString("0", vi)
        };
    }

    public static Color Blend(Color from, Color to, float amount) => Color.FromArgb(
        (int)(from.R + (to.R - from.R) * amount),
        (int)(from.G + (to.G - from.G) * amount),
        (int)(from.B + (to.B - from.B) * amount));

    public static Color Darken(Color color, float amount) => Blend(color, Color.Black, amount);

    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Max(1, radius * 2);
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
