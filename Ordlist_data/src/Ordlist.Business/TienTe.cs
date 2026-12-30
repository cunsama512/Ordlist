using System.Globalization;

namespace Ordlist.Business;

/// <summary>Cách viết số tiền thống nhất cho màn hình và phiếu in.</summary>
public static class TienTe
{
    private static readonly CultureInfo Viet = CultureInfo.GetCultureInfo("vi-VN");

    private static readonly string[] ChuSo = ["không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"];
    private static readonly string[] Hang = ["", " ngàn", " triệu", " tỷ"];

    /// <summary>307.800</summary>
    public static string So(decimal so) => so.ToString("N0", Viet);

    /// <summary>307.800 đ</summary>
    public static string Tien(decimal soTien) => So(soTien) + " đ";

    /// <summary>8 hoặc 8,5 (không kèm dấu %)</summary>
    public static string PhanTram(decimal tyLe) => tyLe.ToString("0.##", Viet);

    /// <summary>Hai trăm hai mươi lăm ngàn đồng./. Dùng cho số không âm, dưới một nghìn tỷ.</summary>
    public static string BangChu(decimal soTien)
    {
        var so = (long)soTien;
        if (so < 0 || so >= 1_000_000_000_000)
            throw new ArgumentOutOfRangeException(nameof(soTien));
        if (so == 0)
            return "Không đồng./.";

        var phan = new List<string>();
        for (var i = Hang.Length - 1; i >= 0; i--)
        {
            var nhom = (int)(so / (long)Math.Pow(1000, i) % 1000);
            if (nhom > 0)
                phan.Add(DocBaChuSo(nhom, dayDu: phan.Count > 0) + Hang[i]);
        }
        var chu = string.Join(" ", phan) + " đồng./.";
        return char.ToUpper(chu[0], Viet) + chu[1..];
    }

    private static string DocBaChuSo(int so, bool dayDu)
    {
        int tram = so / 100, chuc = so / 10 % 10, donVi = so % 10;
        var tu = new List<string>();
        if (tram > 0 || dayDu)
            tu.Add($"{ChuSo[tram]} trăm");
        if (chuc == 0 && donVi > 0 && tu.Count > 0)
            tu.Add("lẻ");
        else if (chuc == 1)
            tu.Add("mười");
        else if (chuc > 1)
            tu.Add($"{ChuSo[chuc]} mươi");

        if (donVi > 0)
            tu.Add(donVi switch
            {
                1 when chuc > 1 => "mốt",
                5 when chuc > 0 => "lăm",
                _ => ChuSo[donVi]
            });
        return string.Join(" ", tu);
    }
}
