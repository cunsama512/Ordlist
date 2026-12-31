using Ordlist.Business.KichHoat;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Kích hoạt bản nhà hàng. Mỗi máy giữ dữ liệu một mã, nhập một lần, kiểm tra không cần Internet.</summary>
/// <param name="khoaCongKhai">Chỉ đổi khi test.</param>
public class KichHoatService(IKichHoatRepository repository, string khoaCongKhai = KhoaCongKhai.GiaTri)
{
    /// <summary>Dùng ở máy giữ dữ liệu: đã có mã đúng cho chính máy này chưa.</summary>
    public bool DaKichHoat(string maMay) => repository.LayTatCa().Any(k => k.MaMay == maMay && HopLe(k.Ma, maMay));

    /// <summary>Dùng ở máy nối qua mạng, vì máy này không đọc được mã máy của máy giữ dữ liệu.</summary>
    public bool QuanDaKichHoat() => repository.LayTatCa().Any(k => HopLe(k.Ma, k.MaMay));

    /// <summary>Kiểm tra rồi lưu mã. Trả về null nếu thành công, ngược lại là lý do.</summary>
    public string? KichHoat(string maMay, string maDaNhap)
    {
        if (khoaCongKhai.Length == 0)
            return "Bản Ordlist này chưa gắn khóa kiểm tra mã nên chưa kích hoạt được. Hãy báo cho nơi bán.";
        var ma = MaKichHoat.ChuanHoa(maDaNhap);
        if (ma.Length == 0)
            return "Vui lòng nhập mã kích hoạt.";
        if (ma.Length != MaKichHoat.DoDai)
            return $"Mã kích hoạt có {MaKichHoat.DoDai} chữ và số, bạn đã nhập {ma.Length}. Hãy chép lại cả mã, không kèm chữ nào khác.";
        if (!HopLe(ma, maMay))
            return "Mã này không đúng cho máy này. Hãy kiểm tra lại từng nhóm, hoặc gửi mã máy ở trên cho nơi bán để nhận mã mới.";
        repository.Luu(new(maMay, ma));
        return null;
    }

    private bool HopLe(string ma, string maMay) => khoaCongKhai.Length > 0 && MaKichHoat.HopLe(ma, maMay, khoaCongKhai);
}
