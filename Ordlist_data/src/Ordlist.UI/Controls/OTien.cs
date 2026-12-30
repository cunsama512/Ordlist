using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Ordlist.UI.Controls;

/// <summary>
/// Ô nhập tiền dùng chung cho mọi màn hình: chữ nằm bên trái, chỉ nhận chữ số và tự thêm dấu chấm hàng nghìn khi gõ.
/// Để trống thì GiaTri là null.
/// </summary>
public class OTien : TextBox
{
    private const int SoChuSoToiDa = 12;
    private const int EmSetMargins = 0xD3;
    private const int LeHaiBen = 0x3;
    private bool _dangDinhDang;
    private bool _laPhanTram;

    /// <summary>Đang nhập phần trăm, ví dụ 8,5: nhận dấu phẩy và không chia hàng nghìn. Đổi kiểu thì xóa số cũ vì đã sai nghĩa.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool LaPhanTram
    {
        get => _laPhanTram;
        set
        {
            if (_laPhanTram == value)
                return;
            _laPhanTram = value;
            Clear();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal? GiaTri
    {
        get => decimal.TryParse(ChuSo(Text), out var so) ? so : null;
        set => Text = value is { } so ? DinhDang.So(so) : string.Empty;
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar)
                    && !(LaPhanTram && e.KeyChar is (',' or '.'));
        base.OnKeyPress(e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        if (LaPhanTram)
            base.OnTextChanged(e);
        else if (!_dangDinhDang)
        {
            // Giữ con trỏ theo số chữ số nằm bên phải nó, vì dấu chấm có thể thêm hoặc mất.
            var chuSoBenPhai = ChuSo(Text[SelectionStart..]).Length;
            var chuSo = ChuSo(Text);
            chuSo = chuSo[..Math.Min(chuSo.Length, SoChuSoToiDa)];

            _dangDinhDang = true;
            Text = chuSo.Length == 0 ? string.Empty : DinhDang.So(decimal.Parse(chuSo));
            _dangDinhDang = false;

            var viTri = Text.Length;
            for (var dem = 0; viTri > 0 && dem < chuSoBenPhai; viTri--)
            {
                if (char.IsAsciiDigit(Text[viTri - 1]))
                    dem++;
            }
            SelectionStart = viTri;
            base.OnTextChanged(e);
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        DatLe();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        DatLe(); // Đổi phông chữ thì Windows tự đặt lại lề.
    }

    /// <summary>Chừa lề để số và con trỏ không dính sát viền ô.</summary>
    private void DatLe()
    {
        if (!IsHandleCreated)
            return;
        var le = LogicalToDeviceUnits(6);
        GuiThongDiep(Handle, EmSetMargins, LeHaiBen, le | le << 16);
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern nint GuiThongDiep(nint cuaSo, int thongDiep, nint w, nint l);

    private static string ChuSo(string chu) => string.Concat(chu.Where(char.IsAsciiDigit));
}
