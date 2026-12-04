using System.ComponentModel;
using CafeManagement.Core.Common;

namespace CafeManagement.Desktop.UI;

/// <summary>
/// DataGridView đã được định dạng sẵn theo giao diện chung:
/// chỉ đọc, chọn cả dòng, cột trạng thái hiển thị dạng "nhãn màu", và khi nạp lại dữ liệu
/// vẫn giữ nguyên dòng đang chọn + vị trí cuộn (không bị nhảy về đầu danh sách).
/// </summary>
[DesignerCategory("Code")]
internal sealed class CafeGrid : DataGridView
{
    private readonly Dictionary<string, Func<string, Color>> _badgeColumns = new();
    private bool _binding;

    /// <summary>Phát sinh khi người dùng chọn dòng khác (không phát sinh trong lúc nạp lại dữ liệu).</summary>
    public event EventHandler? SelectedItemChanged;

    public CafeGrid()
    {
        DoubleBuffered = true;
        AutoGenerateColumns = false;
        BackgroundColor = Theme.Surface;
        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        GridColor = Theme.Border;
        RowHeadersVisible = false;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        AllowUserToOrderColumns = false;
        ReadOnly = true;
        MultiSelect = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        StandardTab = true;
        EnableHeadersVisualStyles = false;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = LogicalToDeviceUnits(40);
        RowTemplate.Height = LogicalToDeviceUnits(36);

        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.Cream2,
            ForeColor = Theme.CoffeeDark,
            SelectionBackColor = Theme.Cream2,
            SelectionForeColor = Theme.CoffeeDark,
            Font = Theme.SmallBold,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(8), 0),
            WrapMode = DataGridViewTriState.False
        };
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            SelectionBackColor = Theme.RowSelected,
            SelectionForeColor = Theme.Text,
            Font = Theme.Body,
            Padding = new Padding(LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(8), 0),
            WrapMode = DataGridViewTriState.False,
            FormatProvider = Formatting.Vietnamese
        };
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Theme.RowAlt };
    }

    /// <summary>Văn bản hiển thị giữa lưới khi không có dòng nào.</summary>
    [DefaultValue("")]
    public string EmptyText { get; set; } = string.Empty;

    // ------------------------------------------------------------------ Cột

    public DataGridViewTextBoxColumn AddText(string property, string header, float fillWeight = 100, string? format = null,
        bool alignRight = false, int minWidth = 60)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = property,
            DataPropertyName = property,
            HeaderText = header,
            FillWeight = fillWeight,
            MinimumWidth = LogicalToDeviceUnits(minWidth),
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format != null)
            column.DefaultCellStyle.Format = format;
        if (alignRight)
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        Columns.Add(column);
        return column;
    }

    /// <summary>Cột tiền tệ: 45.000 đ (căn phải).</summary>
    public DataGridViewTextBoxColumn AddMoney(string property, string header, float fillWeight = 70)
        => AddText(property, header, fillWeight, "#,##0' đ'", alignRight: true, minWidth: 100);

    /// <summary>Cột hiển thị giá trị dạng nhãn màu bo tròn (VD: trạng thái đơn hàng).</summary>
    public DataGridViewTextBoxColumn AddBadge(string property, string header, Func<string, Color> colorOf, float fillWeight = 80)
    {
        var column = AddText(property, header, fillWeight, minWidth: 110);
        _badgeColumns[property] = colorOf;
        return column;
    }

    // ------------------------------------------------------------------ Dữ liệu

    public T? SelectedItem<T>() where T : class
        => SelectedRows.Count > 0 ? SelectedRows[0].DataBoundItem as T : null;

    /// <summary>
    /// Gán dữ liệu mới nhưng giữ dòng đang chọn (hoặc chọn dòng có khóa <paramref name="selectKey"/>)
    /// và giữ vị trí cuộn. Nếu không tìm thấy dòng cần chọn thì bỏ chọn (trừ khi <paramref name="selectFirst"/>).
    /// </summary>
    public void Bind<T>(List<T> rows, Func<T, int> keyOf, int? selectKey = null, bool selectFirst = false) where T : class
    {
        int? key = selectKey ?? (SelectedItem<T>() is { } current ? keyOf(current) : null);
        int firstDisplayed = FirstDisplayedScrollingRowIndex;

        _binding = true;
        try
        {
            DataSource = rows;
            ClearSelection();

            if (rows.Count > 0)
            {
                if (firstDisplayed > 0)
                {
                    try { FirstDisplayedScrollingRowIndex = Math.Min(firstDisplayed, rows.Count - 1); }
                    catch (InvalidOperationException) { /* lưới chưa hiển thị: bỏ qua việc khôi phục vị trí cuộn */ }
                }

                int index = key is int k ? rows.FindIndex(r => keyOf(r) == k) : -1;
                if (index < 0 && selectFirst)
                    index = 0;

                if (index >= 0 && FirstVisibleColumn() is { } column)
                {
                    CurrentCell = Rows[index].Cells[column.Index];
                    Rows[index].Selected = true;
                }
                else
                {
                    CurrentCell = null;
                }
            }
        }
        finally
        {
            _binding = false;
        }

        Invalidate();
        SelectedItemChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ClearSelectionAndCurrent()
    {
        _binding = true;
        try
        {
            ClearSelection();
            CurrentCell = null;
        }
        finally
        {
            _binding = false;
        }
        SelectedItemChanged?.Invoke(this, EventArgs.Empty);
    }

    private DataGridViewColumn? FirstVisibleColumn()
        => Columns.GetFirstColumn(DataGridViewElementStates.Visible);

    protected override void OnSelectionChanged(EventArgs e)
    {
        base.OnSelectionChanged(e);
        if (!_binding)
            SelectedItemChanged?.Invoke(this, EventArgs.Empty);
    }

    // ------------------------------------------------------------------ Vẽ

    protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
    {
        base.OnCellPainting(e);
        if (e.Handled || e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null)
            return;

        if (!_badgeColumns.TryGetValue(Columns[e.ColumnIndex].Name, out var colorOf))
            return;

        string text = e.FormattedValue?.ToString() ?? string.Empty;
        e.PaintBackground(e.CellBounds, true);
        if (text.Length > 0)
        {
            Color color = colorOf(text);
            var font = Theme.SmallBold;
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Size textSize = TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding);
            int padX = LogicalToDeviceUnits(10);
            int height = textSize.Height + LogicalToDeviceUnits(8);
            int width = Math.Min(textSize.Width + padX * 2, e.CellBounds.Width - LogicalToDeviceUnits(12));
            var badge = new Rectangle(
                e.CellBounds.X + LogicalToDeviceUnits(8),
                e.CellBounds.Y + (e.CellBounds.Height - height) / 2,
                Math.Max(width, 1), height);

            using (var path = Theme.RoundedRect(badge, height / 2))
            using (var brush = new SolidBrush(Theme.Blend(color, Color.White, .87f)))
                g.FillPath(brush, path);

            TextRenderer.DrawText(g, text, font, badge, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
        e.Handled = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Rows.Count == 0 && EmptyText.Length > 0)
        {
            var area = new Rectangle(0, ColumnHeadersVisible ? ColumnHeadersHeight : 0, Width,
                Height - (ColumnHeadersVisible ? ColumnHeadersHeight : 0));
            TextRenderer.DrawText(e.Graphics, EmptyText, Theme.Body, area, Theme.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Rows.Count == 0)
            Invalidate();
    }
}
