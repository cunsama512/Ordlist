using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using DocumentFormat.OpenXml.Wordprocessing;
using Ordlist.Business.Printing;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;

namespace Ordlist.Tests;

public class PhieuDatMonExporterTests
{
    private static readonly byte[] Mau = File.ReadAllBytes(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
        "..", "..", "..", "..", "..", "src", "Ordlist.UI", "Templates", "PhieuDatMon_Mau.docx")));

    // PNG 1x1
    private static readonly byte[] Logo = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==");

    private static DonHang TaoDon(LoaiDon loai)
    {
        var don = new DonHang
        {
            SoDon = "20261229-001", LoaiDon = loai, TyLeVat = 8, TenNguoiLap = "Thu Ngân", BanHoacDiaChi = "45 Hoàng Diệu 2",
            Mon =
            [
                new DongMon { TenMonAn = "Pepsi", DonViTinh = "Lon", DonGia = 15_000, SoLuong = 2, GhiChu = "Ướp đá {TongTien}\u0001" },
                new DongMon { TenMonAn = "Phở", DonViTinh = "Tô", DonGia = 50_000 }
            ]
        };
        TinhTienService.Tinh(don);
        return don;
    }

    private static string XuatRoiDoc(DonHang don, byte[]? logo = null, byte[]? mau = null)
    {
        var file = Path.Combine(Path.GetTempPath(), $"ordlist-{Guid.NewGuid():N}.docx");
        try
        {
            PhieuDatMonExporter.Xuat(NoiDungPhieu.Tao(don, new QuanTrenPhieu("Quán Thử", "Thủ Đức", "028", 8, "Dòng một\r\nDòng hai"), new DateTime(2026, 12, 29, 9, 5, 7)), logo, mau ?? Mau, file);
            using var word = WordprocessingDocument.Open(file, false);
            // Mẫu gốc có vài lỗi thứ tự thẻ mà Word bỏ qua, nên chỉ so phần app thêm vào.
            Assert.DoesNotContain(new OpenXmlValidator().Validate(word), l => l.Id.Contains("Relationship"));
            Assert.Equal(logo is null ? 0 : 1, word.MainDocumentPart!.Document!.Descendants<Drawing>().Count());
            return string.Join("\n", word.MainDocumentPart.Document.Descendants<Paragraph>().Select(p => p.InnerText));
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void DonTaiQuan_BoDongTrong_GiuChuNguoiDungGo()
    {
        var chu = XuatRoiDoc(TaoDon(LoaiDon.TaiCho));
        Assert.Contains("1) Pepsi\n/ Ướp đá {TongTien} \n2\n15.000\n30.000", chu);
        Assert.Contains("2) Phở\n1\n50.000", chu);
        Assert.Equal(2, chu.Split("20261229-001").Length); // Số hóa đơn chỉ in một lần cho đỡ tốn giấy.
        Assert.Contains("29/12/2026", chu);
        Assert.Contains("PHIẾU TẠM TÍNH\nĐơn 001\n", chu);
        Assert.Contains("09:05:07", chu);
        Assert.Contains("TỔNG TIỀN\n86.400", chu);
        Assert.Contains("Tám mươi sáu ngàn bốn trăm đồng./.", chu);
        foreach (var khongCo in new[] { "Giảm giá", "Khách hàng", "Tiền khách đưa", "Làm tròn", "Địa chỉ:", "{TenPhuPhi}", "{GhiChuMon}" })
            Assert.DoesNotContain(khongCo, chu);
    }

    [Fact]
    public void Combo_ChiGhiMonBenTrong_GhiChuXuongMucRieng()
    {
        var don = TaoDon(LoaiDon.TaiCho);
        don.GhiChu = "Khách ngồi\r\nngoài sân";
        DongCombo Combo(string ten, string? ghiChu, string? ghiChuMon) => new()
        {
            TenCombo = ten, GhiChu = ghiChu, DonGia = 89_000,
            Mon = [new DongMon { TenMonAn = "Cà phê sữa đá", DonViTinh = "Ly", GhiChu = ghiChuMon }, new DongMon { TenMonAn = "Cơm tấm", DonViTinh = "Phần" }]
        };
        don.Combo.Add(Combo("Combo Trưa", "Giao trước 11h45 {TongTien}", "Ít đá"));
        TinhTienService.Tinh(don);
        var chu = XuatRoiDoc(don);
        Assert.Contains("1) Combo Trưa\n/ 1 Cà phê sữa đá, 1 Cơm tấm\n1\n89.000", chu);
        Assert.Contains("Ghi chú:\nKhách ngồi ngoài sân\nCombo Trưa: Giao trước 11h45 {TongTien}\nCà phê sữa đá: Ít đá\n", chu);
        Assert.True(chu.IndexOf("Ghi chú:") > chu.IndexOf("T.Cộng"));
        Assert.Contains("/ Ướp đá", chu); // Món lẻ giữ ghi chú dưới tên món.

        don.Combo.Add(Combo("Combo Trưa", null, "Không đá"));
        TinhTienService.Tinh(don);
        chu = XuatRoiDoc(don);
        Assert.Contains("1) Cà phê sữa đá: Ít đá\n2) Cà phê sữa đá: Không đá\n", chu);
        Assert.DoesNotContain("Ghi chú:", XuatRoiDoc(TaoDon(LoaiDon.TaiCho)));
    }

    [Fact]
    public void DonGiaoHang_TienMat_CoLogo()
    {
        var don = TaoDon(LoaiDon.GiaoHang);
        don.TenKhach = "Minh Anh";
        don.PhuPhi.Add(new DongPhuPhi { Ten = "Phí giao", GiaTri = 15_000, Nhom = NhomPhi.GiaoHang });
        don.PhuPhi.Add(new DongPhuPhi { Ten = "Hộp", GiaTri = 5_000 });
        don.MaGiam = new MaGiam(1, "GIAM10", "", false, CachTinh.PhanTram, 10, null);
        TinhTienService.Tinh(don);
        don.ThanhToan = new ThongTinThanhToan(new KhoanThu(HinhThucThanhToan.TienMat, 99_000, -360, 200_000, 101_000), DateTime.Now, "Người Thu");
        var chu = XuatRoiDoc(don, Logo);
        foreach (var phaiCo in new[] { "HÓA ĐƠN THANH TOÁN\nĐơn 001", "Minh Anh", "45 Hoàng Diệu 2", "Phí giao\n15.000", "Hộp\n5.000", "GIAM10", "-8.000", "TIỀN MẶT", "99.000", "99.360", "-360", "200.000", "101.000", "Chín mươi chín ngàn", "92.000", "7.360", "Người Thu", "Dòng một\nDòng hai" })
            Assert.Contains(phaiCo, chu);
        Assert.DoesNotContain("Bàn:", chu);
    }

    [Fact]
    public void OBiWordTachManh_VanDienDuoc()
    {
        using var boNho = new MemoryStream();
        boNho.Write(Mau);
        using (var word = WordprocessingDocument.Open(boNho, true))
        {
            var chu = word.MainDocumentPart!.Document!.Descendants<Text>().First(t => t.Text == "{TenQuan}");
            var run = chu.Ancestors<Run>().First();
            chu.Text = "{Ten";
            run.InsertAfterSelf(new Run(new Text("Quan} - CN1")));
        }
        Assert.Contains("Quán Thử - CN1", XuatRoiDoc(TaoDon(LoaiDon.TaiCho), mau: boNho.ToArray()));
    }
}
