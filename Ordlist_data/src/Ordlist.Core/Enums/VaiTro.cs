namespace Ordlist.Core.Enums;

public enum VaiTro
{
    ChuQuan = 0,
    ThuNgan = 1,
    PhucVu = 2
}

public static class VaiTroExtensions
{
    /// <summary>Tên tiếng Việt, cũng là giá trị lưu ở cột NguoiDung.VaiTro.</summary>
    public static string TenHienThi(this VaiTro vaiTro) => vaiTro switch
    {
        VaiTro.ChuQuan => "Chủ quán",
        VaiTro.ThuNgan => "Thu ngân",
        VaiTro.PhucVu => "Phục vụ",
        _ => vaiTro.ToString()
    };
}
