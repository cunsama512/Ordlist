using System.Buffers.Binary;

namespace Ordlist.Business.Printing;

/// <summary>Đọc kiểu và kích thước ảnh PNG, JPEG, BMP, GIF từ phần đầu file, không cần thư viện đồ họa.</summary>
internal static class KichThuocAnh
{
    /// <summary>Trả về null nếu không nhận ra ảnh.</summary>
    public static (string KieuMime, int Rong, int Cao)? Doc(ReadOnlySpan<byte> b)
    {
        (string, int, int)? kq = b switch
        {
            [0x89, 0x50, 0x4E, 0x47, ..] when b.Length >= 24 =>
                ("image/png", BinaryPrimitives.ReadInt32BigEndian(b[16..]), BinaryPrimitives.ReadInt32BigEndian(b[20..])),
            [0x47, 0x49, 0x46, ..] when b.Length >= 10 =>
                ("image/gif", BinaryPrimitives.ReadUInt16LittleEndian(b[6..]), BinaryPrimitives.ReadUInt16LittleEndian(b[8..])),
            [0x42, 0x4D, ..] when b.Length >= 26 =>
                ("image/bmp", BinaryPrimitives.ReadInt32LittleEndian(b[18..]), Math.Abs(BinaryPrimitives.ReadInt32LittleEndian(b[22..]))),
            [0xFF, 0xD8, ..] => DocJpeg(b),
            _ => null
        };
        return kq is { Item2: > 0, Item3: > 0 } ? kq : null;
    }

    private static (string, int, int)? DocJpeg(ReadOnlySpan<byte> b)
    {
        // Nhảy qua từng khối tới khối SOF, nơi ghi chiều cao và chiều rộng.
        for (var i = 2; i + 9 < b.Length && b[i] == 0xFF;)
        {
            var ma = b[i + 1];
            if (ma is >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC))
                return ("image/jpeg", BinaryPrimitives.ReadUInt16BigEndian(b[(i + 7)..]), BinaryPrimitives.ReadUInt16BigEndian(b[(i + 5)..]));
            i += 2 + BinaryPrimitives.ReadUInt16BigEndian(b[(i + 2)..]);
        }
        return null;
    }
}
