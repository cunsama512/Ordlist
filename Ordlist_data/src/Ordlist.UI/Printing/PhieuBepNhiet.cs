using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Printing;

/// <summary>Phiếu bếp: chữ to, không có giá. Từ lần gửi thứ hai chỉ in phần thay đổi.</summary>
public sealed class PhieuBepNhiet : PhieuNhiet
{
    private readonly Font _thuong = new("Arial", 10F);
    private readonly Font _dam = new("Arial", 11F, FontStyle.Bold);
    private readonly Font _nghieng = new("Arial", 12F, FontStyle.Italic);
    private readonly Font _mon = new("Arial", 14F, FontStyle.Bold);
    private readonly Font _soDon = new("Arial", 26F, FontStyle.Bold);

    public PhieuBepNhiet(PhieuBep phieu, bool inLai, Graphics doChu) : base(doChu)
    {
        var lanDau = phieu.LanGui == 1;
        ThemDong(phieu.LaHuyDon ? "HỦY CẢ ĐƠN" : lanDau ? "PHIẾU BẾP" : "THAY ĐỔI MÓN", _mon, _giua);
        if (inLai)
            ThemDong("(In lại, có thể trùng với phiếu trước)", _dam, _giua);
        ThemDong("Đơn " + phieu.SoThuTu, _soDon, _giua);
        ThemDong(phieu.LoaiDon.TenHienThi() + (phieu.Ban is null ? "" : $", bàn: {phieu.Ban}"), _dam, _giua);
        ThemDong($"{phieu.NgayGui.ToString("HH':'mm dd'/'MM'/'yyyy")}  {phieu.TenNguoiGui}", _thuong, _giua);
        ThemKe();
        foreach (var dong in phieu.Dong)
        {
            var so = Math.Abs(dong.SoLuong);
            ThemDong(dong.SoLuong < 0 ? $"HỦY {so} {dong.TenMonAn}" : lanDau ? $"{so} x {dong.TenMonAn}" : $"THÊM {so} {dong.TenMonAn}", _mon, _trai);
            if (dong.GhiChu is not null)
                ThemDong("/ " + dong.GhiChu, _nghieng, _trai);
            ThemTrong(1.5F);
        }
        if (phieu.Dong.Count == 0)
            ThemDong("Món giữ nguyên, chỉ đổi thông tin đơn.", _dam, _trai);
        if (phieu.GhiChu is not null)
        {
            ThemKe(gachDut: true);
            ThemDong("Ghi chú: " + phieu.GhiChu, _dam, _trai);
        }
        ThemKe();
    }

    public override void Dispose()
    {
        foreach (var font in new[] { _thuong, _dam, _nghieng, _mon, _soDon })
            font.Dispose();
        base.Dispose();
    }
}
