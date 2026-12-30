using System.Text.RegularExpressions;
using Ordlist.Data;

namespace Ordlist.Tests;

public class KichBanSqlTests
{
    // Các câu có thể làm mất dữ liệu hoặc trỏ sang CSDL khác.
    private const string CauCam = @"\b(DROP\s+(TABLE|DATABASE|COLUMN)|TRUNCATE|DELETE\s+(FROM\s+)?(dbo|\[)|USE\s+\w)";

    [Fact]
    public void ScriptUngDungTuChay_KhongCoCauLamMatDuLieu()
    {
        var cacLo = KichBanSql.CauTruc().Concat(KichBanSql.DuLieuMau()).Concat(KichBanSql.CapNhat().SelectMany(c => c.CacLo));
        foreach (var lo in cacLo)
        {
            var boGhiChu = Regex.Replace(lo, @"--.*|/\*[\s\S]*?\*/", string.Empty);
            Assert.DoesNotMatch(new Regex(CauCam, RegexOptions.IgnoreCase), boGhiChu);
        }
    }

    [Fact]
    public void CauTruc_KhongLanDuLieuMau()
    {
        Assert.DoesNotContain(KichBanSql.CauTruc(), lo => lo.Contains("INSERT INTO", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(KichBanSql.DuLieuMau(), lo => lo.Contains("INSERT INTO dbo.MonAn"));
    }

    /// <summary>CSDL tạo từ script chính phải có đúng view và thủ tục như CSDL được nâng cấp qua các file cap_nhat.</summary>
    [Fact]
    public void CauTruc_CoDuViewVaThuTuc_GiongBanCapNhatCuoi()
    {
        static Dictionary<string, string> Lay(IEnumerable<string> cacLo)
        {
            var ketQua = new Dictionary<string, string>();
            foreach (var lo in cacLo)
            {
                if (Regex.Match(lo, @"CREATE OR ALTER (?:VIEW|PROCEDURE|FUNCTION|TRIGGER) (\S+)") is { Success: true } khop)
                    ketQua[khop.Groups[1].Value] = Regex.Replace(lo[khop.Index..], @"\s+", " ").Trim();
            }
            return ketQua;
        }

        var capNhat = Lay(KichBanSql.CapNhat().SelectMany(c => c.CacLo));
        Assert.NotEmpty(capNhat);
        Assert.Equal(capNhat.OrderBy(m => m.Key), Lay(KichBanSql.CauTruc()).OrderBy(m => m.Key));
        Assert.Contains(KichBanSql.CauTruc(), lo => lo.Contains("UQ_CaLam_DangMo"));
    }

    [Fact]
    public void CauTruc_CoDuChiMuc_CuaCacBanCapNhat()
    {
        static List<string> Lay(IEnumerable<string> cacLo) => cacLo
            .SelectMany(lo => Regex.Matches(lo, @"CREATE (?:UNIQUE )?INDEX [^;]+;"), (_, m) => Regex.Replace(m.Value, @"\s+", " ")).ToList();

        var capNhat = Lay(KichBanSql.CapNhat().SelectMany(c => c.CacLo));
        Assert.True(capNhat.Count >= 9);
        Assert.Empty(capNhat.Except(Lay(KichBanSql.CauTruc())));
    }

    [Fact]
    public void TachLo_TheoDongGo_BoDongUseOrdlist()
    {
        var cacLo = KichBanSql.TachLo("USE ORDLIST;\r\nGO\r\nSELECT 'GO';\r\ngo\r\nUSE [ORDLIST]\r\nSELECT 2;\r\n");
        Assert.Equal(["SELECT 'GO';", "SELECT 2;"], cacLo);
    }
}
