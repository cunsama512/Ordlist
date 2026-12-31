using System.Security.Cryptography;
using System.Text;

namespace Ordlist.Business.KichHoat;

/// <summary>
/// Dạng của mã máy và mã kích hoạt. Mã kích hoạt là chữ ký ECDSA P-256 trên mã máy, viết bằng chữ và số,
/// nên chỉ người giữ khóa bí mật tạo được, còn app chỉ cần khóa công khai để kiểm tra và không cần Internet.
/// Công cụ tạo mã chép nguyên file này: đổi cách viết mã ở đây thì phải đổi cả bên đó, và mã đã cấp sẽ hết dùng được.
/// </summary>
public static class MaKichHoat
{
    // Bảng chữ Crockford: không có I, L, O, U. Khi đọc, O được hiểu là 0, I và L là 1.
    private const string KyTu = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
    private const int DoDaiMaMay = 16;
    private const int DoDaiChuKy = 64;

    /// <summary>Số chữ và số của một mã kích hoạt, không tính dấu gạch.</summary>
    public const int DoDai = (DoDaiChuKy * 8 + 4) / 5;

    /// <summary>Mã ngắn của một máy, dạng XXXX-XXXX-XXXX-XXXX. Không suy ngược ra định danh Windows được.</summary>
    public static string TaoMaMay(string dinhDanhWindows)
    {
        var bam = SHA256.HashData(Encoding.UTF8.GetBytes("ORDLIST-MAY|" + dinhDanhWindows.Trim().ToUpperInvariant()));
        var than = VietChu(bam)[..(DoDaiMaMay - 1)];
        return ChiaNhom(than + ChuKiemTra(than), 4);
    }

    /// <summary>Đọc mã máy do người gõ. Trả về dạng chuẩn, hoặc null nếu gõ thiếu hay sai chữ.</summary>
    public static string? DocMaMay(string chu)
    {
        var ma = ChuanHoa(chu);
        return ma.Length == DoDaiMaMay && ma.All(KyTu.Contains) && ma[^1] == ChuKiemTra(ma[..^1]) ? ChiaNhom(ma, 4) : null;
    }

    /// <summary>Phần được ký. Có tên bản và số phiên bản để chữ ký không dùng lẫn sang việc khác.</summary>
    public static byte[] NoiDungKy(string maMay) => Encoding.UTF8.GetBytes("ORDLIST-NHAHANG-1|" + ChuanHoa(maMay));

    public static string TuChuKy(byte[] chuKy) => ChiaNhom(VietChu(chuKy), 5);

    /// <summary>Bỏ dấu gạch, dấu cách, xuống dòng; đổi các chữ dễ nhầm.</summary>
    public static string ChuanHoa(string ma) =>
        string.Concat(ma.Where(char.IsLetterOrDigit)).ToUpperInvariant().Replace('O', '0').Replace('I', '1').Replace('L', '1');

    /// <param name="khoaCongKhai">Khóa công khai dạng SubjectPublicKeyInfo, viết Base64.</param>
    public static bool HopLe(string maKichHoat, string maMay, string khoaCongKhai)
    {
        if (DocChu(ChuanHoa(maKichHoat)) is not { } chuKy)
            return false;
        using var khoa = ECDsa.Create();
        khoa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(khoaCongKhai), out _);
        return khoa.VerifyData(NoiDungKy(maMay), chuKy, HashAlgorithmName.SHA256);
    }

    private static char ChuKiemTra(string than) => KyTu[SHA256.HashData(Encoding.UTF8.GetBytes(than))[0] % KyTu.Length];

    private static string ChiaNhom(string chu, int moiNhom) => string.Join('-', chu.Chunk(moiNhom).Select(nhom => new string(nhom)));

    private static string VietChu(byte[] duLieu)
    {
        var chu = new StringBuilder();
        var (dem, soBit) = (0, 0);
        foreach (var b in duLieu)
        {
            dem = (dem << 8 | b) & 0xFFFF;
            for (soBit += 8; soBit >= 5; soBit -= 5)
                chu.Append(KyTu[dem >> (soBit - 5) & 31]);
        }
        if (soBit > 0)
            chu.Append(KyTu[dem << (5 - soBit) & 31]);
        return chu.ToString();
    }

    private static byte[]? DocChu(string ma)
    {
        if (ma.Length != DoDai)
            return null;
        var duLieu = new List<byte>(DoDaiChuKy);
        var (dem, soBit) = (0, 0);
        foreach (var c in ma)
        {
            var giaTri = KyTu.IndexOf(c);
            if (giaTri < 0)
                return null;
            dem = (dem << 5 | giaTri) & 0xFFFF;
            soBit += 5;
            if (soBit >= 8)
            {
                soBit -= 8;
                duLieu.Add((byte)(dem >> soBit));
            }
        }
        return [.. duLieu];
    }
}
