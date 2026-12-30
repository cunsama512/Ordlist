using Ordlist.Business.Services;

namespace Ordlist.UI.Forms.Main;

/// <summary>
/// Khóa cửa sổ chính khi không ai dùng chuột hay bàn phím trong Ordlist đủ lâu.
/// Các cửa sổ đang mở chỉ được làm trong suốt chứ không đóng, nên dữ liệu đang nhập còn nguyên
/// và Timer trong trang (làm mới, in phiếu bếp) vẫn chạy.
/// </summary>
public sealed class TuDongKhoa : IMessageFilter, IDisposable
{
    public static readonly TimeSpan ThoiGianCho = TimeSpan.FromMinutes(15);

    private const int WmPhimXuong = 0x0100;
    private const int WmPhimHeThongXuong = 0x0104;
    private const int WmChuotDiChuyen = 0x0200;
    private const int WmChuotCuoi = 0x020E;
    private const int WmChuotVungVien = 0x00A0;
    private const int WmChuotVungVienCuoi = 0x00AD;
    private const int WmChamDiChuyen = 0x0245;
    private const int WmChamCuoi = 0x0247;

    private readonly Form _cuaSoChinh;
    private readonly Func<DialogResult> _hoiMatKhau;
    private readonly Action _dangXuat;
    private readonly DongHoKhongDung _dongHo = new(ThoiGianCho);
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private Point _viTriChuot = Cursor.Position;

    /// <param name="hoiMatKhau">Hiện màn hình khóa. OK: mở khóa, Abort: đăng xuất, khác: ứng dụng đang đóng.</param>
    public TuDongKhoa(Form cuaSoChinh, Func<DialogResult> hoiMatKhau, Action dangXuat)
    {
        _cuaSoChinh = cuaSoChinh;
        _hoiMatKhau = hoiMatKhau;
        _dangXuat = dangXuat;
        _timer.Tick += (_, _) =>
        {
            if (_dongHo.DaQuaHan)
                Khoa();
        };
        Application.AddMessageFilter(this);
        _timer.Start();
    }

    public bool PreFilterMessage(ref Message m)
    {
        if (LaThaoTac(m.Msg))
            _dongHo.GhiNhanThaoTac();
        return false;
    }

    public void Dispose()
    {
        Application.RemoveMessageFilter(this);
        _timer.Dispose();
    }

    private bool LaThaoTac(int thongDiep)
    {
        if (thongDiep is WmChuotDiChuyen or WmChuotVungVien)
        {
            // Windows cũng gửi thông điệp này khi cửa sổ bên dưới thay đổi mà chuột đứng yên.
            var viTri = Cursor.Position;
            var daDiChuyen = viTri != _viTriChuot;
            _viTriChuot = viTri;
            return daDiChuyen;
        }
        return thongDiep is WmPhimXuong or WmPhimHeThongXuong
            or (> WmChuotDiChuyen and <= WmChuotCuoi)
            or (> WmChuotVungVien and <= WmChuotVungVienCuoi)
            or (>= WmChamDiChuyen and <= WmChamCuoi);
    }

    /// <summary>Khóa ngay, dùng cho cả nút Khóa lẫn khi hết thời gian chờ.</summary>
    public void Khoa()
    {
        _timer.Stop();
        var dangMo = Application.OpenForms.Cast<Form>()
            .Where(form => form.Visible)
            .Select(form => (Form: form, DoDuc: form.Opacity))
            .ToList();
        // Không dùng Hide(): ẩn một hộp thoại đang mở sẽ đóng nó và mất dữ liệu đang nhập.
        foreach (var (form, _) in dangMo)
            form.Opacity = 0;

        var ketQua = _hoiMatKhau();
        if (_cuaSoChinh.IsDisposed)
            return;

        if (ketQua == DialogResult.Abort)
        {
            foreach (var (form, _) in dangMo.Where(cuaSo => cuaSo.Form != _cuaSoChinh && !cuaSo.Form.IsDisposed))
                form.Close();
            // Đợi các hộp thoại vừa đóng kết thúc hẳn rồi mới đóng cửa sổ chính.
            _cuaSoChinh.BeginInvoke(_dangXuat);
            return;
        }
        if (ketQua != DialogResult.OK)
            return;

        foreach (var (form, doDuc) in dangMo.Where(cuaSo => !cuaSo.Form.IsDisposed))
            form.Opacity = doDuc;
        _dongHo.BatDauLai();
        _timer.Start();
    }
}
