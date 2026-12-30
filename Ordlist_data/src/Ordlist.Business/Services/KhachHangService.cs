using System.Text.RegularExpressions;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Khách hàng, dùng được bởi Chủ quán và Thu ngân. Các hàm ghi trả về null nếu thành công.</summary>
public partial class KhachHangService(IKhachHangRepository repository, KiemTraQuyen quyen)
{
    public const int SoDonHienToiDa = 200;
    private const string TenMuc = "mục Khách hàng";

    public IReadOnlyList<KhachHang> LayDanhSach(int maNguoiThucHien)
    {
        YeuCauQuyen(maNguoiThucHien);
        return repository.LayTatCa();
    }

    /// <summary>
    /// Tra khách cho màn hình lên đơn: gõ đủ số thì trả về khách, gõ dở, không có hoặc khách đã ẩn thì null.
    /// Phục vụ cũng tra được vì có thể lập đơn nháp, nhưng chỉ khi biết đúng cả số.
    /// </summary>
    public KhachHang? TimTheoDienThoai(int maNguoiThucHien, string soDienThoai)
    {
        quyen.YeuCau(maNguoiThucHien, "tra cứu khách hàng", VaiTro.ChuQuan, VaiTro.ThuNgan, VaiTro.PhucVu);
        var so = ChuanHoaDienThoai(soDienThoai);
        return MauDienThoai().IsMatch(so) && repository.LayTheoDienThoai(so) is { TrangThai: true } khach ? khach : null;
    }

    public LoiNhapLieu? Them(int maNguoiThucHien, KhachHang khach)
    {
        YeuCauQuyen(maNguoiThucHien);
        khach.TrangThai = true;
        return ChuanHoaVaKiemTra(khach) ?? DoiThanhLoi(repository.Them(khach), khach);
    }

    public LoiNhapLieu? Sua(int maNguoiThucHien, KhachHang khach)
    {
        YeuCauQuyen(maNguoiThucHien);
        return ChuanHoaVaKiemTra(khach) ?? DoiThanhLoi(repository.Sua(khach), khach);
    }

    public LichSuMua LayLichSuMua(int maNguoiThucHien, KhachHang khach)
    {
        YeuCauQuyen(maNguoiThucHien);
        return repository.LayLichSuMua(khach, SoDonHienToiDa);
    }

    /// <summary>Ẩn hoặc hiện lại. Không xóa, vì đơn cũ còn dùng.</summary>
    public void DatTrangThai(int maNguoiThucHien, int maKhachHang, bool dangHien)
    {
        YeuCauQuyen(maNguoiThucHien);
        repository.DatTrangThai(maKhachHang, dangHien);
    }

    private void YeuCauQuyen(int ma) => quyen.YeuCau(ma, TenMuc, VaiTro.ChuQuan, VaiTro.ThuNgan);

    private LoiNhapLieu? DoiThanhLoi(KetQuaGhi ketQua, KhachHang khach) => ketQua switch
    {
        KetQuaGhi.BiTrung => LoiTrungSo(khach),
        KetQuaGhi.NguoiKhacDaSua => LoiNhapLieu.NguoiKhacDaSua,
        _ => null
    };

    private LoiNhapLieu LoiTrungSo(KhachHang khach) =>
        new(repository.LayTheoDienThoai(khach.DienThoai) is { TrangThai: false } cu
                ? $"Số này là của khách đang ẩn: {cu.HoTen}. Hãy chọn xem khách đã ẩn rồi bấm Hiện lại."
                : "Số điện thoại này đã có trong danh sách khách.",
            nameof(khach.DienThoai));

    private static LoiNhapLieu? ChuanHoaVaKiemTra(KhachHang k)
    {
        k.HoTen = k.HoTen.Trim();
        k.DiaChi = k.DiaChi.Trim();
        k.DienThoai = ChuanHoaDienThoai(k.DienThoai);
        if (k.HoTen.Length is 0 or > 100)
            return new("Vui lòng nhập tên khách (tối đa 100 ký tự).", nameof(k.HoTen));
        if (!MauDienThoai().IsMatch(k.DienThoai))
            return new("Số điện thoại phải có 10 hoặc 11 chữ số và bắt đầu bằng 0.", nameof(k.DienThoai));
        if (k.DiaChi.Length > 250)
            return new("Địa chỉ tối đa 250 ký tự.", nameof(k.DiaChi));
        return null;
    }

    private static string ChuanHoaDienThoai(string so)
    {
        so = DauTrongSo().Replace(so, string.Empty);
        return so.StartsWith("+84") ? "0" + so[3..] : so;
    }

    [GeneratedRegex(@"[\s.\-]")]
    private static partial Regex DauTrongSo();

    [GeneratedRegex(@"\A0[0-9]{9,10}\z")]
    private static partial Regex MauDienThoai();
}
