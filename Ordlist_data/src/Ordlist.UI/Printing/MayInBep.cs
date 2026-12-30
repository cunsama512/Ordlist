using System.Collections.Concurrent;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Settings;

namespace Ordlist.UI.Printing;

/// <summary>
/// Chạy nền trong cửa sổ chính ở máy quầy: lấy từng phiếu bếp trong hàng chờ ra in. Một phiếu không bao giờ tự in hai lần:
/// nhận phiếu trong CSDL trước rồi mới in, và nếu máy tắt giữa chừng thì để người dùng tự bấm in lại.
/// </summary>
public sealed class MayInBep : IDisposable
{
    private const int GiayHoiPhieu = 3, GiayNghiSauLoi = 15;

    private readonly PhieuBepService _service;
    private readonly NguoiDung _nguoiDung;
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = GiayHoiPhieu * 1000 };
    // Đã in nhưng chưa ghi được vào CSDL (mất mạng). Phải ghi xong mới nhận phiếu tiếp.
    private readonly ConcurrentQueue<int> _choBao = new();
    private bool _dangChay;
    private bool _daHuy;
    private DateTime _nghiToi;

    /// <summary>Số phiếu chưa ra giấy vừa đổi, kèm cờ cần người xem.</summary>
    public event Action<int, bool>? TinhTrangDoi;

    public MayInBep(PhieuBepService service, NguoiDung nguoiDung)
    {
        _service = service;
        _nguoiDung = nguoiDung;
        _dongHo.Tick += async (_, _) => await ChayAsync();
        _dongHo.Start();
    }

    /// <summary>Máy này có nhiệm vụ in phiếu bếp không. Chưa chọn thì máy Thu ngân in, máy Chủ quán không. Bản demo thì cả hai.</summary>
    public static bool DuocBat(VaiTro vaiTro) => CaiDatNguoiDung.HienTai.InPhieuBep ?? (PhieuNhiet.BanDemo || vaiTro == VaiTro.ThuNgan);

    /// <summary>Máy in phiếu bếp riêng, chưa chọn riêng thì dùng máy in hóa đơn.</summary>
    public static string? TenMayIn => PhieuNhiet.BanDemo ? "Demo" : CaiDatNguoiDung.HienTai.MayInPhieuBep ?? CaiDatNguoiDung.HienTai.MayInHoaDon;

    public void Dispose()
    {
        _daHuy = true;
        _dongHo.Dispose();
    }

    /// <summary>In một phiếu do người dùng chọn. Lỗi thì ném ra để hộp thoại báo.</summary>
    public async Task InLaiAsync(PhieuBep phieu)
    {
        var mayIn = TenMayIn ?? throw new LoiNghiepVuException("Chưa chọn máy in. Hãy bấm Chọn máy in trước.");
        await Task.Run(() =>
        {
            var daNhan = _service.NhanDeInLai(phieu.MaPhieuBep, Environment.MachineName, _nguoiDung.MaNguoiDung);
            // Phiếu còn nằm chờ thì chắc chắn chưa ra giấy, nên không ghi chữ "In lại".
            if (In(daNhan, mayIn, inLai: phieu.TrangThai is TrangThaiInBep.DaIn or TrangThaiInBep.KhongRo) is { } loi)
                throw new LoiNghiepVuException(loi);
        });
    }

    private async Task ChayAsync()
    {
        if (_dangChay)
            return;
        _dangChay = true;
        try
        {
            var mayIn = DuocBat(_nguoiDung.VaiTro) && DateTime.Now >= _nghiToi ? TenMayIn : null;
            var danhSach = await Task.Run(() =>
            {
                if (mayIn is not null && !InHetHangCho(mayIn))
                    _nghiToi = DateTime.Now.AddSeconds(GiayNghiSauLoi);
                return _service.DanhSach();
            });
            if (!_daHuy)
                TinhTrangDoi?.Invoke(danhSach.Count(p => p.TrangThai != TrangThaiInBep.DaIn),
                    danhSach.Any(p => p.TrangThai is TrangThaiInBep.LoiIn or TrangThaiInBep.KhongRo)
                    || danhSach.Any(p => p.TrangThai == TrangThaiInBep.ChoIn) && DuocBat(_nguoiDung.VaiTro) && TenMayIn is null);
        }
        catch (LoiCsdlException)
        {
            // Mất kết nối: phiếu vẫn nằm trong hàng chờ, lần sau thử lại.
        }
        finally
        {
            _dangChay = false;
        }
    }

    /// <summary>False nếu gặp lỗi in, để nghỉ một lúc rồi mới thử lại.</summary>
    private bool InHetHangCho(string mayIn)
    {
        while (_choBao.TryPeek(out var ma))
        {
            _service.BaoDaIn(ma);
            _choBao.TryDequeue(out _);
        }
        while (!_daHuy && _service.NhanPhieuCho(Environment.MachineName) is { } phieu)
            if (In(phieu, mayIn, inLai: false) is not null)
                return false;
        return true;
    }

    /// <summary>Trả về câu báo lỗi, null nếu đã gửi được sang máy in.</summary>
    private string? In(PhieuBep phieu, string mayIn, bool inLai)
    {
        try
        {
            PhieuNhiet.In(mayIn, $"Phieu bep {phieu.SoDon} lan {phieu.LanGui}", doChu => new PhieuBepNhiet(phieu, inLai, doChu));
        }
        catch (Exception ex) when (ex is InvalidPrinterException or ExternalException) // Câu gốc là tiếng Anh, không giúp gì cho thu ngân.
        {
            var loi = $"Không in được ra \"{mayIn}\". Hãy kiểm tra máy in đang bật, còn giấy, hoặc bấm Chọn máy in.";
            _service.BaoLoi(phieu.MaPhieuBep, loi);
            return loi;
        }
        try
        {
            _service.BaoDaIn(phieu.MaPhieuBep);
        }
        catch (LoiCsdlException)
        {
            _choBao.Enqueue(phieu.MaPhieuBep);
        }
        return null;
    }
}
