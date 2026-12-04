using System.ComponentModel;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Desktop.UI;

/// <summary>
/// Lớp cơ sở cho mọi cửa sổ (thể hiện tính Kế thừa): áp dụng giao diện chung, chống thao tác chồng chéo
/// (bấm liên tục / làm mới tự động trùng lúc người dùng thao tác) và xử lý lỗi tập trung để ứng dụng không bị tắt đột ngột.
/// </summary>
[DesignerCategory("Code")]
public class BaseForm : Form
{
    private readonly System.Windows.Forms.Timer _statusTimer = new() { Interval = 4500 };
    private Label? _statusLabel;
    private string _defaultStatus = string.Empty;
    private bool _busy;
    private bool _refreshing;

    public BaseForm()
    {
        BackColor = Theme.Cream;
        ForeColor = Theme.Text;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        KeyPreview = true;
        DoubleBuffered = true;
        _statusTimer.Tick += (_, _) => ResetStatus();
    }

    /// <summary>Các vùng (thường là khu vực nút bấm) sẽ bị khóa tạm thời khi đang xử lý.</summary>
    protected Control[] BusyTargets { get; set; } = Array.Empty<Control>();

    protected bool IsBusy => _busy;

    /// <summary>Esc đóng cửa sổ con.</summary>
    protected virtual bool CloseOnEscape => true;

    /// <summary>
    /// Chạy một thao tác của người dùng: khóa nút, hiện con trỏ chờ, bắt mọi lỗi và hiển thị thông báo phù hợp.
    /// Trả về true nếu thao tác hoàn tất thành công.
    /// </summary>
    protected async Task<bool> RunAsync(Func<Task> action, string? successMessage = null)
    {
        if (_busy || IsDisposed)
            return false;

        _busy = true;
        SetBusyUi(true);
        try
        {
            // Đợi lượt làm mới nền (nếu có) kết thúc để không dùng chung DbContext cùng lúc.
            while (_refreshing)
                await Task.Delay(30);

            await action();
            if (successMessage != null)
                ShowSuccess(successMessage);
            return true;
        }
        catch (CafeAppException ex)
        {
            ShowWarning(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            _busy = false;
            if (!IsDisposed)
                SetBusyUi(false);
        }
        return false;
    }

    /// <summary>Làm mới dữ liệu chạy nền (không hiện hộp thoại; lỗi chỉ báo ở thanh trạng thái).</summary>
    protected async Task RunSilentlyAsync(Func<Task> action)
    {
        if (_busy || _refreshing || IsDisposed)
            return;

        _refreshing = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            SetStatus("Không thể làm mới dữ liệu: " + ex.GetBaseException().Message, Theme.Danger);
        }
        finally
        {
            _refreshing = false;
        }
    }

    protected void SetBusyUi(bool busy)
    {
        UseWaitCursor = busy;
        foreach (var control in BusyTargets)
            control.Enabled = !busy;
    }

    // ------------------------------------------------------------------ Thông báo

    protected void ShowInfo(string message, string title = "Thông báo")
        => MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected void ShowWarning(string message, string title = "Không thể thực hiện")
        => MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    protected void ShowError(Exception ex)
        => MessageBox.Show(this,
            "Đã xảy ra lỗi khi xử lý yêu cầu. Vui lòng kiểm tra kết nối tới SQL Server rồi thử lại.\n\n" +
            $"Chi tiết: {ex.GetBaseException().Message}",
            "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);

    protected bool Confirm(string message, string title = "Xác nhận")
        => MessageBox.Show(this, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    // ------------------------------------------------------------------ Kiểm tra nhập liệu

    private ErrorProvider? _errors;

    /// <summary>
    /// Kiểm tra nhanh một ô nhập: nếu sai thì hiện biểu tượng cảnh báo cạnh ô, đưa con trỏ vào ô đó và trả về false.
    /// </summary>
    protected bool Require(Control input, bool isValid, string message)
    {
        _errors ??= new ErrorProvider(this) { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        if (isValid)
        {
            _errors.SetError(input, string.Empty);
            return true;
        }

        _errors.SetIconPadding(input, -LogicalToDeviceUnits(20));
        _errors.SetError(input, message);
        input.Focus();
        SetStatus(message, Theme.Danger, autoReset: true);
        return false;
    }

    protected void ClearInputErrors() => _errors?.Clear();

    // ------------------------------------------------------------------ Thanh trạng thái

    /// <summary>Tạo thanh trạng thái ở đáy cửa sổ, dùng để hiện thông báo thành công không làm gián đoạn thao tác.</summary>
    protected Label CreateStatusBar(string defaultText)
    {
        _defaultStatus = defaultText;
        _statusLabel = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            Padding = new Padding(20, 0, 20, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Theme.Surface,
            ForeColor = Theme.MutedText,
            Font = Theme.Body,
            AutoEllipsis = true,
            Text = defaultText
        };
        _statusLabel.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, 0, _statusLabel.Width, 0);
        };
        return _statusLabel;
    }

    protected void ShowSuccess(string message) => SetStatus("✓  " + message, Theme.Success, autoReset: true);

    protected void SetStatus(string text, Color? color = null, bool autoReset = false)
    {
        if (_statusLabel == null || _statusLabel.IsDisposed)
            return;

        _statusTimer.Stop();
        _statusLabel.Text = text;
        _statusLabel.ForeColor = color ?? Theme.MutedText;
        if (autoReset)
            _statusTimer.Start();
    }

    protected void SetDefaultStatus(string text)
    {
        _defaultStatus = text;
        if (!_statusTimer.Enabled)
            ResetStatus();
    }

    private void ResetStatus()
    {
        _statusTimer.Stop();
        if (_statusLabel is { IsDisposed: false })
        {
            _statusLabel.Text = _defaultStatus;
            _statusLabel.ForeColor = Theme.MutedText;
        }
    }

    /// <summary>Phím tắt riêng của từng màn hình (F5, Ctrl+N, Ctrl+S...). Trả về true nếu đã xử lý.</summary>
    protected virtual bool HandleShortcut(Keys keyData) => false;

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!_busy && HandleShortcut(keyData))
            return true;

        bool dropDownOpen = ActiveControl is ComboBox { DroppedDown: true };
        if (keyData == Keys.Escape && Modal && CloseOnEscape && !dropDownOpen)
        {
            Close();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _statusTimer.Dispose();
            _errors?.Dispose();
        }
        base.Dispose(disposing);
    }
}
