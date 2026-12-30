using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using A = DocumentFormat.OpenXml.Drawing;
using WP = DocumentFormat.OpenXml.Drawing.Wordprocessing;

namespace Ordlist.Business.Printing;

/// <summary>
/// Điền đơn hàng vào file mẫu Word của quán. Danh sách ô điền: mau-phieu/danh-sach-o-dien.md.
/// File mẫu không bao giờ bị ghi vào; quán sửa mẫu thoải mái miễn giữ các ô {...}.
/// </summary>
public static partial class PhieuDatMonExporter
{
    private const int EmuMoiMm = 36_000;
    private const double DonViMoiMm = 56.7;
    private const int LogoCaoMm = 14;
    private const int LogoRongToiDaMm = 68;

    /// <summary>Ô rỗng thì xóa cả dòng bảng, hoặc cả đoạn văn nếu ô nằm ngoài bảng.</summary>
    private static readonly HashSet<string> BoKhiTrong =
        ["Ban", "TenKhach", "SdtKhach", "DiaChiGiao", "GhiChu", "MaGiamGia", "TienGiam", "TongTien", "TienLamTron", "TienKhachDua", "TienThua", "GhiChuCuoi"];

    /// <param name="logo">Null hoặc không đọc được thì phiếu không có logo.</param>
    /// <param name="mau">Nội dung file .docx mẫu.</param>
    public static void Xuat(NoiDungPhieu phieu, byte[]? logo, byte[] mau, string fileDich)
    {
        // Điền trong bộ nhớ rồi mới ghi ra, nên lỗi giữa chừng không để lại phiếu dở dang.
        using var boNho = new MemoryStream();
        boNho.Write(mau);
        using (var word = WordprocessingDocument.Open(boNho, true))
        {
            var phanChinh = word.MainDocumentPart!;
            var than = phanChinh.Document!.Body!;
            var coLogo = DatLogo(phanChinh, than, logo);

            // Điền ô chung trước rồi mới nhân dòng, để chữ do người dùng gõ không bị hiểu nhầm là ô điền.
            DienOChung(than, phieu.Chung);
            foreach (var phan in phanChinh.HeaderParts)
                DienOChung(phan.Header!, phieu.Chung);
            foreach (var phan in phanChinh.FooterParts)
                DienOChung(phan.Footer!, phieu.Chung);
            NhanDong(than, "TenMon", phieu.Mon);
            NhanDong(than, "TenPhuPhi", phieu.PhuPhi);
            DatChieuCaoTrang(than, phieu, coLogo);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(fileDich))!);
        File.WriteAllBytes(fileDich, boNho.ToArray());
    }

    private static void DienOChung(OpenXmlElement goc, IReadOnlyDictionary<string, string?> giaTri)
    {
        foreach (var doan in goc.Descendants<Paragraph>().ToList())
        {
            if (doan.Parent is null)
                continue; // Đoạn thuộc dòng bảng vừa bị xóa.
            var oTrong = MauO().Matches(ChuCua(doan)).Select(m => m.Groups[1].Value)
                .Any(ten => BoKhiTrong.Contains(ten) && giaTri.TryGetValue(ten, out var gt) && string.IsNullOrEmpty(gt));
            if (!oTrong)
            {
                if (!TachNhieuDong(doan, giaTri))
                    Dien(doan, giaTri);
            }
            else if (doan.Ancestors<TableRow>().FirstOrDefault() is { Parent: not null } dong)
                dong.Remove();
            else if (doan.Ancestors<TableRow>().FirstOrDefault() is null)
                doan.Remove();
        }
    }

    /// <summary>Ghi chú và lời nhắn cuối có nhiều dòng thì mỗi dòng thành một đoạn, dòng cuối điền vào đoạn gốc.</summary>
    private static bool TachNhieuDong(Paragraph doan, IReadOnlyDictionary<string, string?> giaTri)
    {
        if (new[] { "GhiChu", "GhiChuCuoi" }.FirstOrDefault(o => ChuCua(doan).Contains($"{{{o}}}")) is not { } ten
            || !giaTri.TryGetValue(ten, out var chuDay))
            return false;
        var dong = chuDay!.Split('\n');
        foreach (var chu in dong.SkipLast(1))
        {
            var them = (Paragraph)doan.CloneNode(true);
            Dien(them, new Dictionary<string, string?> { [ten] = chu.TrimEnd('\r') });
            doan.InsertBeforeSelf(them);
        }
        Dien(doan, new Dictionary<string, string?> { [ten] = dong[^1] });
        return true;
    }

    private static void NhanDong(Body than, string oNhanBiet, IReadOnlyList<IReadOnlyDictionary<string, string?>> duLieu)
    {
        var dongMau = than.Descendants<TableRow>().FirstOrDefault(d => ChuCua(d).Contains($"{{{oNhanBiet}}}"));
        if (dongMau is null)
            return;
        foreach (var giaTri in duLieu)
        {
            var dong = (TableRow)dongMau.CloneNode(true);
            foreach (var doan in dong.Descendants<Paragraph>().ToList())
            {
                // Không có trạng thái món thì bỏ đoạn của nó. Ô bảng luôn phải còn ít nhất một đoạn.
                if (string.IsNullOrEmpty(giaTri.GetValueOrDefault("GhiChuMon")) && ChuCua(doan).Contains("{GhiChuMon}")
                    && doan.Parent!.Elements<Paragraph>().Count() > 1)
                    doan.Remove();
                else
                    Dien(doan, giaTri);
            }
            dongMau.InsertBeforeSelf(dong);
        }
        dongMau.Remove();
    }

    /// <summary>Thay các ô trong một đoạn, kể cả khi Word đã tách ô thành nhiều mảnh chữ.</summary>
    private static void Dien(Paragraph doan, IReadOnlyDictionary<string, string?> giaTri)
    {
        var manh = doan.Descendants<Text>().ToList();
        // Đi từ cuối về đầu để vị trí của các ô phía trước không đổi.
        foreach (var o in MauO().Matches(string.Concat(manh.Select(m => m.Text))).Reverse())
        {
            if (!giaTri.TryGetValue(o.Groups[1].Value, out var gt))
                continue;
            var viTri = 0;
            var daChen = false;
            foreach (var chu in manh)
            {
                int dau = Math.Max(o.Index - viTri, 0), cuoi = Math.Min(o.Index + o.Length - viTri, chu.Text.Length);
                viTri += chu.Text.Length;
                if (dau >= cuoi)
                    continue;
                chu.Text = chu.Text[..dau] + (daChen ? "" : LamSach(gt)) + chu.Text[cuoi..];
                chu.Space = SpaceProcessingModeValues.Preserve;
                daChen = true;
            }
        }
    }

    /// <summary>Ký tự điều khiển (dán từ nơi khác) làm hỏng file Word nên đổi thành khoảng trắng.</summary>
    private static string LamSach(string? chu) =>
        string.Concat((chu ?? string.Empty).Select(c => char.IsControl(c) ? ' ' : c));

    private static string ChuCua(OpenXmlElement e) => string.Concat(e.Descendants<Text>().Select(t => t.Text));

    private static bool DatLogo(MainDocumentPart phanChinh, Body than, byte[]? logo)
    {
        if (than.Descendants<Drawing>().FirstOrDefault(d =>
                d.Descendants<WP.DocProperties>().Any(p => p.Name == "LogoQuan")) is not { } hinh)
            return false;

        if (KichThuocAnh.Doc(logo) is not { } anh || hinh.Descendants<A.Blip>().FirstOrDefault() is not { } khung)
        {
            hinh.Ancestors<Paragraph>().First().Remove();
            return false;
        }

        var phanAnh = phanChinh.AddImagePart(new PartTypeInfo(anh.KieuMime, "." + anh.KieuMime[6..]));
        using (var dong = new MemoryStream(logo!))
            phanAnh.FeedData(dong);
        khung.Embed = phanChinh.GetIdOfPart(phanAnh);

        // Giữ tỉ lệ: cao 14 mm, trừ khi logo quá dài thì giới hạn theo bề ngang giấy.
        var tiLe = Math.Min((double)LogoCaoMm / anh.Cao, (double)LogoRongToiDaMm / anh.Rong);
        long rong = (long)(anh.Rong * tiLe * EmuMoiMm), cao = (long)(anh.Cao * tiLe * EmuMoiMm);
        foreach (var kichThuoc in hinh.Descendants<WP.Extent>())
            (kichThuoc.Cx, kichThuoc.Cy) = (rong, cao);
        foreach (var kichThuoc in hinh.Descendants<A.Extents>())
            (kichThuoc.Cx, kichThuoc.Cy) = (rong, cao);
        return true;
    }

    /// <summary>Giấy nhiệt là giấy cuộn nhưng Word cần chiều cao cố định, nên ước lượng theo độ dài hóa đơn.</summary>
    private static void DatChieuCaoTrang(Body than, NoiDungPhieu phieu, bool coLogo)
    {
        // Chỉ áp dụng cho mẫu khổ giấy cuộn; quán thay bằng mẫu A5, A4 thì giữ nguyên khổ giấy của mẫu.
        if (than.Descendants<PageSize>().LastOrDefault() is not { Width.Value: < 5700 } trang)
            return;

        static int SoDong(string? chu, int kyTuMoiDong) => (int)Math.Ceiling((chu?.Length ?? 0) / (double)kyTuMoiDong);
        bool Co(string o) => !string.IsNullOrEmpty(phieu.Chung[o]);
        var mm = 92 + (coLogo ? 15 : 0);
        // Cộng 3 ký tự cho số thứ tự và 2 cho dấu "/".
        mm += phieu.Mon.Sum(d => 2 + 4 * (SoDong(d["TenMon"] + "1) ", 16) + (d["GhiChuMon"] is { } gc ? SoDong(gc + "/ ", 16) : 0)));
        mm += 5 * phieu.PhuPhi.Count;
        mm += 5 * new[] { "Ban", "TenKhach", "SdtKhach", "TienGiam", "TongTien", "TienLamTron", "TienKhachDua", "TienThua" }.Count(Co);
        mm += 5 * SoDong(phieu.Chung["DiaChiGiao"], 28);
        if (phieu.Chung["GhiChu"] is { Length: > 0 } ghiChu)
            mm += 6 + 4 * ghiChu.Split('\n').Sum(d => SoDong(d, 34));
        mm += 4 * (phieu.Chung["GhiChuCuoi"]?.Split('\n').Sum(d => Math.Max(1, SoDong(d, 42))) ?? 0);
        trang.Height = (uint)(Math.Min(mm, 550) * DonViMoiMm);
    }

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex MauO();
}
