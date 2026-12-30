namespace Ordlist.Business;

/// <summary>Tiếng "ting ting" ngắn, tạo bằng mã nên không cần tệp âm thanh và không phụ thuộc bộ âm thanh của Windows.</summary>
public static class AmBaoDonMoi
{
    private const int TanSoMau = 22050;

    /// <summary>Nội dung một tệp WAV: PCM 16 bit, một kênh, khoảng nửa giây.</summary>
    public static byte[] TaoWav()
    {
        var mau = Not(880, 0.18).Concat(Not(1175, 0.34)).ToArray();
        var soByte = mau.Length * 2;
        using var luong = new MemoryStream();
        using var ghi = new BinaryWriter(luong);
        ghi.Write("RIFF"u8);
        ghi.Write(36 + soByte);
        ghi.Write("WAVEfmt "u8);
        ghi.Write(16);
        ghi.Write((short)1); // PCM
        ghi.Write((short)1); // một kênh
        ghi.Write(TanSoMau);
        ghi.Write(TanSoMau * 2);
        ghi.Write((short)2);
        ghi.Write((short)16);
        ghi.Write("data"u8);
        ghi.Write(soByte);
        foreach (var m in mau)
            ghi.Write(m);
        ghi.Flush();
        return luong.ToArray();
    }

    // Nhỏ dần về 0 ở cuối để không nghe tiếng "cạch".
    private static IEnumerable<short> Not(double tanSo, double giay)
    {
        var soMau = (int)(TanSoMau * giay);
        for (var i = 0; i < soMau; i++)
        {
            var lenDan = Math.Min(1, i / (TanSoMau * 0.005));
            yield return (short)(0.45 * short.MaxValue * lenDan * Math.Pow(1 - (double)i / soMau, 2)
                                 * Math.Sin(2 * Math.PI * tanSo * i / TanSoMau));
        }
    }
}
