using Ordlist.Core.Entities;

namespace Ordlist.Core.Interfaces;

public interface IThucDonRepository
{
    /// <summary>Các hàm Lay... trả về cả mục đang ẩn.</summary>
    IReadOnlyList<DanhMuc> LayDanhMuc();
    IReadOnlyList<MonAn> LayMon();
    IReadOnlyList<Combo> LayCombo();

    /// <summary>Ảnh của các món có ảnh, theo mã món.</summary>
    IReadOnlyDictionary<int, byte[]> LayAnh(IReadOnlyCollection<int> maMonAn);

    /// <summary>
    /// Mã bằng 0 thì thêm mới. Trả về mã của dòng đã lưu. Không đổi trạng thái ẩn/hiện của dòng đã có.
    /// Ném XungDotDuLieuException nếu PhienBan đã cũ.
    /// </summary>
    int LuuDanhMuc(DanhMuc danhMuc);

    /// <summary>Như <see cref="LuuDanhMuc"/>; sửa món cũng không đổi Còn/Hết. <paramref name="doiAnh"/> = false thì giữ ảnh cũ. Đổi giá thì ghi nhật ký theo <paramref name="maNguoi"/>.</summary>
    int LuuMon(MonAn mon, bool doiAnh, int maNguoi);
    int LuuCombo(Combo combo, int maNguoi);

    /// <summary>Bốn hàm này báo cho các máy khác theo <paramref name="maNguoi"/> nếu giá trị thật sự đổi.</summary>
    void DatConHang(int maMonAn, bool conHang, int maNguoi);
    void DatTrangThaiDanhMuc(int maDanhMuc, bool trangThai, int maNguoi);
    void DatTrangThaiMon(int maMonAn, bool trangThai, int maNguoi);
    void DatTrangThaiCombo(int maCombo, bool trangThai, int maNguoi);
}
