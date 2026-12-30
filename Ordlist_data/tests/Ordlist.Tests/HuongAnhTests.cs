using Ordlist.UI.Controls;
using Xunit;

namespace Ordlist.Tests;

public class HuongAnhTests
{
    /// <summary>Phần đầu của một file JPEG: đoạn JFIF, đoạn XMP cũng mang mã E1, rồi đoạn EXIF có thẻ hướng.</summary>
    private static byte[] Jpeg(byte huong, bool xuoi)
    {
        byte[] exif = xuoi
            ? [.. "Exif\0\0II"u8, 0x2A, 0, 8, 0, 0, 0, 1, 0, 0x12, 0x01, 3, 0, 1, 0, 0, 0, huong, 0, 0, 0]
            : [.. "Exif\0\0MM"u8, 0, 0x2A, 0, 0, 0, 8, 0, 1, 0x01, 0x12, 0, 3, 0, 0, 0, 1, 0, huong, 0, 0];
        return [0xFF, 0xD8, 0xFF, 0xE0, 0, 4, 1, 1, 0xFF, 0xE1, 0, 6, .. "http"u8, 0xFF, 0xE1, 0, (byte)(exif.Length + 2), .. exif, 0xFF, 0xDA, 0, 2];
    }

    [Theory]
    [InlineData(6, true, 6)]
    [InlineData(8, false, 8)]
    [InlineData(1, true, 1)]
    [InlineData(9, true, 1)]
    public void DocHuong_CaHaiThuTuByte(byte ghi, bool xuoi, int mong) =>
        Assert.Equal(mong, HuongAnh.Doc(new MemoryStream(Jpeg(ghi, xuoi))));

    [Fact]
    public void FileHongHoacKhongCoThe_CoiNhuDungSan()
    {
        var du = Jpeg(6, true);
        for (var dai = 0; dai < du.Length - 8; dai++)
            Assert.Equal(1, HuongAnh.Doc(new MemoryStream(du[..dai])));
        Assert.Equal(1, HuongAnh.Doc(new MemoryStream("PNG không có thẻ"u8.ToArray())));
        Assert.Equal(1, HuongAnh.Doc(new MemoryStream([0xFF, 0xD8, 0xFF, 0xDA, 0, 2])));
    }
}
