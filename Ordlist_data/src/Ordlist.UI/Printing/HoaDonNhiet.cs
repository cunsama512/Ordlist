using Ordlist.Business.Printing;
using Ordlist.UI.Controls;

namespace Ordlist.UI.Printing;

/// <summary>Hóa đơn giấy nhiệt, bố cục theo mẫu Word.</summary>
public sealed class HoaDonNhiet : PhieuNhiet
{
    private const float LogoCaoMm = 14;
    private const float CotSl = 34, CotDonGia = 42, RongSl = 8, RongDonGia = 14;

    private readonly Font _thuong = new("Arial", 9F);
    private readonly Font _dam = new("Arial", 9F, FontStyle.Bold);
    private readonly Font _nghieng = new("Arial", 9F, FontStyle.Italic);
    private readonly Font _nho = new("Arial", 8F);
    private readonly Font _nhoDam = new("Arial", 8F, FontStyle.Bold);
    private readonly Font _tieuDe = new("Arial", 12F, FontStyle.Bold);
    private readonly Font _tenQuan = new("Arial", 15F, FontStyle.Bold);
    private readonly Font _soDon = new("Arial", 22F, FontStyle.Bold);
    private readonly Image? _logo;

    public HoaDonNhiet(NoiDungPhieu phieu, byte[]? logo, Graphics doChu) : base(doChu)
    {
        _logo = AnhTuDuLieu.Doc(logo);
        var chung = phieu.Chung;
        ThemLogo();
        ThemDong(chung["TenQuan"], _tenQuan, _giua);
        ThemDong(chung["DiaChiQuan"], _dam, _giua);
        ThemDong($"ĐT: {chung["SdtQuan"]}", _dam, _giua);
        ThemKe(gachDut: true);
        ThemDong(chung["TieuDe"], _tieuDe, _giua);
        ThemDong("Đơn " + chung["SoThuTu"], _soDon, _giua);
        ThemThongTin("Số HĐ:", chung["MaDon"]);
        ThemThongTin("Ngày in:", $"{chung["NgayIn"]}   Giờ in: {chung["GioIn"]}");
        if (!string.IsNullOrEmpty(chung["Ban"]))
            ThemHaiCot("Bàn:", chung["Ban"]!, _dam);
        ThemThongTin("Loại đơn:", chung["LoaiDon"]);
        ThemThongTin("Thu ngân:", chung["ThuNgan"]);
        ThemThongTin("Khách hàng:", chung["TenKhach"]);
        ThemThongTin("Điện thoại:", chung["SdtKhach"]);
        ThemThongTin("Địa chỉ:", chung["DiaChiGiao"]);

        ThemKe();
        ThemDongMon("TÊN HÀNG", null, "SL", "Đơn giá", "T.TIỀN", _dam);
        ThemKe();
        foreach (var mon in phieu.Mon)
            ThemDongMon($"{mon["STT"]}) {mon["TenMon"]}", mon["GhiChuMon"], mon["SL"]!, mon["DonGia"]!, mon["ThanhTien"]!, _thuong);
        ThemKe();
        ThemDongMon("T.Cộng", null, chung["TongSL"]!, "", chung["TamTinh"]!, _dam);

        foreach (var phi in phieu.PhuPhi)
            ThemHaiCot(phi["TenPhuPhi"]!, phi["TienPhuPhi"]!, _thuong);
        if (chung["GhiChu"] is { Length: > 0 } ghiChu)
        {
            ThemTrong(1);
            ThemDong("Ghi chú:", _dam, _trai);
            foreach (var dong in ghiChu.Split('\n'))
                ThemDong(dong, _nghieng, _trai);
        }
        ThemKe();
        ThemHaiCot(chung["HinhThuc"]!, chung["CanThu"]!, _tenQuan);
        ThemDong(chung["TienBangChu"], _nghieng, _trai);
        foreach (var (nhan, o) in new[]
                 {
                     ("Tổng chưa làm tròn", "TongTien"), ("Làm tròn", "TienLamTron"),
                     ("Tiền khách đưa", "TienKhachDua"), ("Tiền thừa", "TienThua")
                 })
            if (chung[o] is { } soTien)
                ThemCot(_thuong, (nhan, 0, 34, _trai), ("VND", 34, 10, _trai), (soTien, 44, 28, _phai));

        ThemTrong(2);
        ThemDong("Thuế đã cộng vào số tiền phải trả:", _thuong, _trai);
        ThemCot(_nhoDam, ("Thuế suất", 0, 22, _trai), ("Tiền tính thuế", 22, 26, _phai), ("Tiền thuế", 48, 24, _phai));
        ThemCot(_thuong, (chung["TyLeVAT"] + "%", 0, 22, _trai), (chung["TienTruocThue"]!, 22, 26, _phai), (chung["TienVAT"]!, 48, 24, _phai));
        if (chung["TienGiam"] is { } giam)
        {
            ThemTrong(1);
            ThemCot(_thuong, ("Mã giảm giá", 0, 22, _trai), (chung["MaGiamGia"]!, 20, 28, _phai), ("-" + giam, 48, 24, _phai));
        }

        if (chung["GhiChuCuoi"] is { Length: > 0 } loiNhan)
        {
            ThemTrong(2);
            foreach (var dong in loiNhan.Split('\n'))
                ThemDong(dong.Trim(), _nho, _trai);
        }
        ThemTrong(3);
        ThemDong("Cảm Ơn Quý Khách - Hẹn Gặp Lại", _dam, _giua);
    }

    public override void Dispose()
    {
        foreach (var o in new IDisposable?[] { _thuong, _dam, _nghieng, _nho, _nhoDam, _tieuDe, _tenQuan, _soDon, _logo })
            o?.Dispose();
        base.Dispose();
    }

    private void ThemLogo()
    {
        if (_logo is null)
            return;
        var tiLe = Math.Min(LogoCaoMm / _logo.Height, (RongMm - 4) / _logo.Width);
        float rong = _logo.Width * tiLe, cao = _logo.Height * tiLe;
        ThemKhoi(cao + 1, (g, y) => g.DrawImage(_logo, (RongMm - rong) / 2, y, rong, cao));
    }

    private void ThemThongTin(string nhan, string? giaTri)
    {
        if (string.IsNullOrEmpty(giaTri))
            return;
        const float rongNhan = 21;
        var cao = DoCao(giaTri, _thuong, RongMm - rongNhan);
        ThemKhoi(cao + 0.3F, (g, y) =>
        {
            g.DrawString(nhan, _thuong, Brushes.Black, 0, y);
            g.DrawString(giaTri, _thuong, Brushes.Black, new RectangleF(rongNhan, y, RongMm - rongNhan, cao + 1));
        });
    }

    private void ThemDongMon(string ten, string? trangThai, string sl, string donGia, string thanhTien, Font font)
    {
        // Không có đơn giá (dòng T.Cộng) thì tiền được dùng cả cột đơn giá.
        var cotTien = donGia.Length == 0 ? CotDonGia : CotDonGia + RongDonGia;
        var caoTen = DoCao(ten, font, CotSl);
        var chuTrangThai = "/ " + trangThai;
        var caoTrangThai = string.IsNullOrEmpty(trangThai) ? 0 : DoCao(chuTrangThai, _nghieng, CotSl);
        ThemKhoi(caoTen + caoTrangThai + 0.6F, (g, y) =>
        {
            g.DrawString(ten, font, Brushes.Black, new RectangleF(0, y, CotSl, caoTen + 1));
            if (caoTrangThai > 0)
                g.DrawString(chuTrangThai, _nghieng, Brushes.Black, new RectangleF(0, y + caoTen, CotSl, caoTrangThai + 1));
            VeSo(g, sl, font, CotSl, RongSl, y);
            VeSo(g, donGia, font, CotDonGia, RongDonGia, y);
            VeSo(g, thanhTien, font, cotTien, RongMm - cotTien, y);
        });
    }
}
