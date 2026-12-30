using System.Buffers.Binary;

namespace Ordlist.UI.Controls;

/// <summary>
/// Điện thoại thường lưu ảnh nằm ngang kèm một thẻ EXIF ghi hướng cầm máy. Windows Forms bỏ qua thẻ này nên ảnh bị nằm nghiêng.
/// </summary>
public static class HuongAnh
{
    private const ushort TheHuong = 0x0112;

    /// <summary>Hướng từ 1 tới 8 theo chuẩn EXIF. 1 là đã đứng sẵn; file không phải JPEG hoặc không có thẻ cũng trả 1.</summary>
    public static int Doc(Stream anh)
    {
        try
        {
            Span<byte> dau = stackalloc byte[4];
            anh.ReadExactly(dau[..2]);
            if (dau[0] != 0xFF || dau[1] != 0xD8)
                return 1;
            while (true)
            {
                anh.ReadExactly(dau);
                var dai = BinaryPrimitives.ReadUInt16BigEndian(dau[2..]) - 2;
                // DA là bắt đầu phần điểm ảnh: sau đó không còn thẻ nào.
                if (dau[0] != 0xFF || dau[1] == 0xDA || dai < 0)
                    return 1;
                if (dau[1] != 0xE1)
                {
                    anh.Seek(dai, SeekOrigin.Current);
                    continue;
                }
                var doan = new byte[dai];
                anh.ReadExactly(doan);
                // Ảnh có thể có nhiều đoạn E1, ví dụ XMP; chỉ đoạn bắt đầu bằng "Exif" mới có hướng.
                if (doan.AsSpan().StartsWith("Exif\0\0"u8))
                    return DocExif(doan.AsSpan(6));
            }
        }
        catch (Exception ex) when (ex is EndOfStreamException or ArgumentException or IndexOutOfRangeException or OverflowException)
        {
            return 1; // Thẻ hỏng thì giữ nguyên hướng, ảnh vẫn dùng được.
        }
    }

    private static int DocExif(ReadOnlySpan<byte> tiff)
    {
        var xuoi = tiff[0] == 'I'; // "II" là byte thấp trước, "MM" là byte cao trước.
        var bang = checked((int)So32(tiff[4..], xuoi));
        var soMuc = So16(tiff[bang..], xuoi);
        for (var i = 0; i < soMuc; i++)
        {
            var muc = tiff.Slice(bang + 2 + i * 12, 12);
            if (So16(muc, xuoi) == TheHuong)
                return So16(muc[8..], xuoi) is >= 1 and <= 8 and var huong ? huong : 1;
        }
        return 1;
    }

    private static ushort So16(ReadOnlySpan<byte> b, bool xuoi) =>
        xuoi ? BinaryPrimitives.ReadUInt16LittleEndian(b) : BinaryPrimitives.ReadUInt16BigEndian(b);

    private static uint So32(ReadOnlySpan<byte> b, bool xuoi) =>
        xuoi ? BinaryPrimitives.ReadUInt32LittleEndian(b) : BinaryPrimitives.ReadUInt32BigEndian(b);
}
