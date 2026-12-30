namespace Ordlist.Core.Enums;

public enum TinhTrangMon
{
    Con,
    Het,
    DangAn
}

public static class TinhTrangMonMoRong
{
    public static string TenHienThi(this TinhTrangMon tinhTrang) => tinhTrang switch
    {
        TinhTrangMon.Con => "Còn",
        TinhTrangMon.Het => "Hết",
        TinhTrangMon.DangAn => "Ngừng bán",
        _ => tinhTrang.ToString()
    };
}
