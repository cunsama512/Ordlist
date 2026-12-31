using System.Text.RegularExpressions;
using Ordlist.Core.Enums;
using Ordlist.UI.Forms.Help;

namespace Ordlist.Tests;

/// <summary>Màn hình "Việc cần làm" và file hướng dẫn phải khớp nhau, để không có nút hay liên kết dẫn vào chỗ trống.</summary>
public class HuongDanTests
{
    private static readonly string ThuMuc = Path.Combine(AppContext.BaseDirectory, "HuongDan");

    [Theory]
    [InlineData(VaiTro.ChuQuan)]
    [InlineData(VaiTro.ThuNgan)]
    [InlineData(VaiTro.PhucVu)]
    public void MoiVaiTro_CoViecCanLamVaTrangRieng(VaiTro vaiTro)
    {
        var cacViec = NoiDungHuongDan.CacViec(vaiTro);

        Assert.InRange(cacViec.Count, 3, 6);
        Assert.NotNull(cacViec[0].Muc);
        Assert.All(cacViec.Where(v => v.Muc is not null), v => Assert.Contains(v.Muc!, NoiDungHuongDan.TheoMuc.Keys));
        Assert.True(File.Exists(Path.Combine(ThuMuc, NoiDungHuongDan.TrangCuaVaiTro(vaiTro))));
    }

    /// <summary>frmMain tìm nút menu theo tên, nên chỉ được dẫn tới mục mà vai trò đó thấy.</summary>
    [Fact]
    public void KhongDanToiMucVaiTroKhongThay()
    {
        string[] thuNgan = ["Thu ngân", "Thực đơn", "Combo", "Đơn hàng", "Khách hàng", "Ca làm"];
        string[] phucVu = ["Lên đơn", "Đơn hàng"];

        Assert.All(Muc(VaiTro.ThuNgan), muc => Assert.Contains(muc, thuNgan));
        Assert.All(Muc(VaiTro.PhucVu), muc => Assert.Contains(muc, phucVu));
        Assert.DoesNotContain("Ca làm", Muc(VaiTro.ChuQuan));
        Assert.DoesNotContain("Lên đơn", Muc(VaiTro.ChuQuan));

        static IEnumerable<string> Muc(VaiTro vaiTro) => NoiDungHuongDan.CacViec(vaiTro).Select(v => v.Muc).OfType<string>();
    }

    [Fact]
    public void TrangMoBangF1_DeuCoTrongFileHuongDan()
    {
        Assert.Equal(NoiDungHuongDan.TrangDau, NoiDungHuongDan.TrangCuaMuc(null));
        Assert.Equal(NoiDungHuongDan.TrangDau, NoiDungHuongDan.TrangCuaMuc("Mục chưa có"));
        Assert.All(NoiDungHuongDan.TheoMuc.Values.Append(NoiDungHuongDan.TrangDau),
            trang => Assert.True(File.Exists(Path.Combine(ThuMuc, trang)), trang));
    }

    [Fact]
    public void LienKetVaDanhSachFile_DeuDungToiFileCoThat()
    {
        var hhp = File.ReadAllText(Path.Combine(ThuMuc, "Ordlist.hhp"));
        var hhc = File.ReadAllText(Path.Combine(ThuMuc, "Ordlist.hhc"));
        var cacTrang = Directory.GetFiles(ThuMuc, "*.htm");
        Assert.NotEmpty(cacTrang);

        foreach (var trang in cacTrang)
        {
            var ten = Path.GetFileName(trang);
            Assert.Contains("\n" + ten, hhp);
            Assert.Contains($"value=\"{ten}\"", hhc);
            foreach (Match m in Regex.Matches(File.ReadAllText(trang), "(?:href|src)=\"([^\"]+)\""))
                Assert.True(File.Exists(Path.Combine(ThuMuc, m.Groups[1].Value)), $"{ten} -> {m.Groups[1].Value}");
        }
    }
}
