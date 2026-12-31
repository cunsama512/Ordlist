using System.Net;
using System.Net.Sockets;
using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Setup;

/// <summary>Mở trên máy giữ dữ liệu để các máy khác trong quán nối vào. Chỉ Chủ quán dùng được.</summary>
public class frmChoMayKhac : FormThietLap
{
    private const string HuongDan =
        """
        Đã chọn "Cho các máy khác trong quán nối vào máy này" khi cài bằng Setup.exe thì bỏ qua bốn bước này. Chưa chọn thì chạy lại Setup.exe và chọn, hoặc tự làm một lần:

        1. Mở SQL Server Management Studio, bấm chuột phải vào tên server, chọn Properties, mục Security, chọn "SQL Server and Windows Authentication mode", bấm OK.
        2. Mở SQL Server Configuration Manager, vào SQL Server Network Configuration, Protocols for SQLEXPRESS. Bật TCP/IP (Enabled). Mở TCP/IP, thẻ IP Addresses, phần IPAll: xóa trống TCP Dynamic Ports, gõ 1433 vào TCP Port.
        3. Vẫn ở đó, vào SQL Server Services, bấm chuột phải vào SQL Server (SQLEXPRESS), chọn Restart.
        4. Mở Windows Defender Firewall with Advanced Security, Inbound Rules, New Rule: Port, TCP, 1433, Allow, chỉ chọn Private.
        """;

    private readonly KetNoiMangService _service;
    private readonly int _maChuQuan;
    private readonly TextBox _txtDiaChi = new() { ReadOnly = true };
    private readonly TextBox _txtMatKhau = new() { ReadOnly = true };
    private readonly Button _btnTao = new();
    private Color _mauThanhCong;
    private Color _mauLoi;

    public frmChoMayKhac(KetNoiMangService service, int maChuQuan) : base("Ordlist - Cho máy khác kết nối", 644)
    {
        _service = service;
        _maChuQuan = maChuQuan;

        DatChu("Chuẩn bị máy này", Le, 18, RongNoiDung, 26, dam: true);
        DatChu(HuongDan, Le, 48, RongNoiDung, 260);

        DatChu("Nhập hai dòng này ở máy khác", Le, 316, RongNoiDung, 26, dam: true);
        DatO("Địa chỉ máy này (dùng tên hoặc một địa chỉ IP)", _txtDiaChi, Le, 344, RongNoiDung);
        DatO("Mật khẩu kết nối", _txtMatKhau, Le, 406, RongNoiDung - 200);
        DatNut(_btnTao, Le + RongNoiDung - 190, 426, 190);
        _btnTao.Text = "Tạo mật khẩu mới";
        _btnTao.Click += async (_, _) => await TaoMatKhauAsync();
        Controls.Add(_btnTao);
        DatChu("Mật khẩu chỉ hiện một lần. Tạo mật khẩu mới thì mọi máy đã nối phải nhập lại.",
            Le, 470, RongNoiDung, 22, phu: true);

        _txtDiaChi.Text = string.Join("   hoặc   ", LayDiaChi());
        BtnChinh.Text = "Kiểm tra máy này";
        BtnChinh.Enabled = false;
        BtnChinh.Click += async (_, _) => await KiemTraAsync();
        BtnPhu.Text = "Đóng";
        BtnPhu.DialogResult = DialogResult.Cancel;
        CancelButton = BtnPhu;
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        (_mauThanhCong, _mauLoi) = (mau.Chu, mau.Loi);
    }

    private async Task TaoMatKhauAsync()
    {
        if (await ChayAsync(() => _service.TaoMatKhau(_maChuQuan)) is { } matKhau)
        {
            _txtMatKhau.Text = matKhau;
            BaoTin("Đã tạo. Hãy ghi lại mật khẩu, rồi bấm Kiểm tra máy này.", loi: false);
        }
        BtnChinh.Enabled = _txtMatKhau.TextLength > 0;
    }

    private async Task KiemTraAsync()
    {
        var matKhau = _txtMatKhau.Text;
        var ketQua = await ChayAsync(() => _service.KiemTra(matKhau) ?? string.Empty);
        if (ketQua is null)
            return;
        if (ketQua.Length > 0)
            BaoTin(ketQua, loi: true);
        else
            BaoTin("Máy này đã nhận kết nối qua mạng. Nếu máy khác vẫn không nối được thì xem lại bước 4 (tường lửa) " +
                   "và kiểm tra hai máy cùng một mạng.", loi: false);
    }

    /// <summary>Chạy nền và hiện lỗi. Trả về null khi có lỗi.</summary>
    private async Task<string?> ChayAsync(Func<string> viec)
    {
        BaoTin("Đang xử lý...", loi: false);
        _btnTao.Enabled = BtnChinh.Enabled = false;
        try
        {
            return await Task.Run(viec);
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            BaoTin(ex.Message, loi: true);
            return null;
        }
        finally
        {
            _btnTao.Enabled = BtnChinh.Enabled = true;
        }
    }

    private void BaoTin(string chu, bool loi)
    {
        LblThongBao.ForeColor = loi ? _mauLoi : _mauThanhCong;
        LblThongBao.Text = chu;
    }

    private static IEnumerable<string> LayDiaChi()
    {
        var ten = Dns.GetHostName();
        yield return ten;
        IPAddress[] diaChi;
        try
        {
            diaChi = Dns.GetHostAddresses(ten, AddressFamily.InterNetwork);
        }
        catch (SocketException)
        {
            yield break; // Không có mạng thì chỉ hiện tên máy.
        }
        foreach (var ip in diaChi.Where(ip => !IPAddress.IsLoopback(ip)))
            yield return ip.ToString();
    }
}
