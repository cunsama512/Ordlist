using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Forms.Shifts;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Các bước giao hàng có hộp thoại đi kèm. Mỗi hàm trả true khi đơn đã đổi bước; màn hình gọi tự tải lại đơn.</summary>
public sealed class ThaoTacGiaoHang(DonHangService service, CaLamService caLam, NguoiDung nguoiDung, PhienBanHang phien)
{
    private const string DonVuaDoi = "Đơn này vừa được thay đổi ở máy khác. Danh sách đã được tải lại, hãy xem lại đơn.";

    /// <summary>Chờ giao thì cho đi giao; đang giao thì xác nhận đã giao, và thu tiền nếu chưa thu.</summary>
    public async Task<bool> BuocTiepAsync(Control cha, DonHang don)
    {
        if (don is { DangGiao: true, TrangThai: TrangThaiDon.Nhap })
            return await ThuTienAsync(cha, don);
        // Đơn này đang mở và sửa dở ở màn hình lên đơn thì phần sửa sẽ mất.
        var dangMo = phien.Don is { MaDonHang: not 0 } mo && mo.MaDonHang == don.MaDonHang;
        if (dangMo && !phien.DongYBo(cha))
            return false;
        var xong = await DoiAsync(cha, () => _ = don.DangGiao ? service.DaGiao(don, nguoiDung.MaNguoiDung) : service.GiaoDi(don, nguoiDung.MaNguoiDung));
        if (xong && dangMo)
            phien.Mo(null);
        return xong;
    }

    public async Task<bool> KhongDuocAsync(Control cha, DonHang don)
    {
        using var form = new frmGiaoKhongDuoc(don);
        return form.ShowDialog(cha) == DialogResult.OK
               && await DoiAsync(cha, () => service.GiaoKhongDuoc(don, form.LyDo, nguoiDung.MaNguoiDung));
    }

    /// <summary>Người giao mang tiền về: thu đúng số tiền lúc hàng đi, vào ca đang mở của người bấm.</summary>
    private async Task<bool> ThuTienAsync(Control cha, DonHang don)
    {
        var chuaMoCa = false;
        do
        {
            // Hỏi tiền đầu ca trước khi cầm tiền của đơn này.
            if (chuaMoCa && !MoCa(cha))
                return false;
            chuaMoCa = false;
            if (!await DoiAsync(cha, () =>
                {
                    try
                    {
                        service.KiemTraTruocKhiThanhToan(don, nguoiDung.MaNguoiDung);
                    }
                    catch (ChuaMoCaException)
                    {
                        chuaMoCa = true;
                    }
                }))
                return false;
        } while (chuaMoCa);

        using var form = new frmThanhToan(service, don, nguoiDung.MaNguoiDung, MoCa);
        form.ShowDialog(cha);
        if (form.DonDaDoi)
            HopThoai.BaoLoi(cha, DonVuaDoi);
        return form.KetQua is not null;
    }

    /// <summary>Chạy nền, có lỗi thì báo. False khi có lỗi hoặc màn hình đã đóng.</summary>
    private static async Task<bool> DoiAsync(Control cha, Action thaoTac)
    {
        try
        {
            await Task.Run(thaoTac);
            return !cha.IsDisposed;
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            if (!cha.IsDisposed)
                HopThoai.BaoLoi(cha, ex is DonDaDoiException ? DonVuaDoi : ex.Message);
            return false;
        }
    }

    private bool MoCa(IWin32Window cha)
    {
        using var form = new frmMoCa(caLam, nguoiDung.MaNguoiDung);
        return form.ShowDialog(cha) == DialogResult.OK;
    }
}
