using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Tests;

/// <summary>Kho tài khoản trong bộ nhớ, giữ cùng quy tắc với câu SQL thật.</summary>
internal sealed class KhoNguoiDungGia : INguoiDungRepository
{
    public List<NguoiDung> DanhSach { get; } = [];

    public NguoiDung? LayTheoTenDangNhap(string ten) => DanhSach.SingleOrDefault(n => n.TenDangNhap == ten);

    public NguoiDung? LayTheoMa(int ma) => DanhSach.SingleOrDefault(n => n.MaNguoiDung == ma);

    public IReadOnlyList<NguoiDung> LayTatCa() => DanhSach;

    public void CapNhatMatKhau(int ma, string hash, string salt, bool phaiDoiMatKhau, int? maNguoiDatLai)
    {
        var nguoiDung = LayTheoMa(ma)!;
        (nguoiDung.MatKhauHash, nguoiDung.MatKhauSalt, nguoiDung.PhaiDoiMatKhau) = (hash, salt, phaiDoiMatKhau);
    }

    public KetQuaLuu Them(NguoiDung moi, int maNguoiThucHien)
    {
        if (LayTheoTenDangNhap(moi.TenDangNhap) is not null)
            return KetQuaLuu.TrungTenDangNhap;
        moi.MaNguoiDung = DanhSach.Count + 1;
        DanhSach.Add(moi);
        return KetQuaLuu.ThanhCong;
    }

    public KetQuaLuu CapNhatThongTin(NguoiDung moi, NguoiDung cu, int maNguoiThucHien)
    {
        var viTri = DanhSach.FindIndex(n => n.MaNguoiDung == moi.MaNguoiDung);
        DanhSach[viTri] = moi;
        return KetQuaLuu.ThanhCong;
    }

    public KetQuaLuu DatTrangThai(int ma, bool hoatDong, int maNguoiThucHien)
    {
        LayTheoMa(ma)!.TrangThai = hoatDong;
        return KetQuaLuu.ThanhCong;
    }
}
