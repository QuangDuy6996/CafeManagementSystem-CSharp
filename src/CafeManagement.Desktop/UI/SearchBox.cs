using System.Diagnostics.CodeAnalysis;
using System.ComponentModel;

namespace CafeManagement.Desktop.UI;

/// <summary>
/// Ô tìm kiếm có biểu tượng kính lúp. Sự kiện <see cref="SearchChanged"/> chỉ phát sinh khi người dùng
/// ngừng gõ một chút (debounce) hoặc nhấn Enter, nên danh sách không bị tải lại sau từng phím.
/// </summary>
[DesignerCategory("Code")]
internal sealed class SearchBox : Panel
{
    private readonly System.Windows.Forms.Timer _debounce = new() { Interval = 350 };
    private readonly TextBox _input;

    public event EventHandler? SearchChanged;

    public SearchBox(string placeholder, int width = 300)
    {
        BackColor = Theme.Surface;
        Size = new Size(width, 36);
        Margin = new Padding(0, 0, 8, 8);
        Padding = new Padding(34, 0, 8, 0);
        Cursor = Cursors.IBeam;

        _input = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = Theme.Input,
            PlaceholderText = placeholder,
            MaxLength = 100,
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        Controls.Add(_input);
        LayoutInput();

        _input.TextChanged += (_, _) => { _debounce.Stop(); _debounce.Start(); };
        _input.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RaiseSearch();
            }
            else if (e.KeyCode == Keys.Escape && _input.TextLength > 0)
            {
                e.SuppressKeyPress = true;
                _input.Clear();
            }
        };
        _input.GotFocus += (_, _) => Invalidate();
        _input.LostFocus += (_, _) => Invalidate();
        _debounce.Tick += (_, _) => RaiseSearch();
        Click += (_, _) => _input.Focus();
    }

    [AllowNull]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string Text
    {
        get => _input.Text;
        set => _input.Text = value;
    }

    public string Keyword => _input.Text.Trim();

    public void FocusInput()
    {
        _input.Focus();
        _input.SelectAll();
    }

    private void RaiseSearch()
    {
        _debounce.Stop();
        SearchChanged?.Invoke(this, EventArgs.Empty);
    }

    private void LayoutInput()
    {
        if (_input == null) return; // OnLayout có thể chạy trước khi ô nhập được tạo (khi gán Size trong constructor)
        _input.SetBounds(Padding.Left, (Height - _input.Height) / 2, Width - Padding.Horizontal, _input.Height);
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        LayoutInput();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using (var pen = new Pen(_input.Focused ? Theme.Coffee : Theme.Border))
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

        var iconRect = new Rectangle(0, 0, Padding.Left, Height);
        TextRenderer.DrawText(e.Graphics, Theme.Glyphs.Search, Theme.Icon, iconRect, Theme.MutedText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _debounce.Dispose();
        base.Dispose(disposing);
    }
}
