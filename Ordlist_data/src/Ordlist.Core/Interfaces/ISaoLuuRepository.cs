using Ordlist.Core.Entities;

namespace Ordlist.Core.Interfaces;

/// <summary>Sao lưu do SQL Server thực hiện, nên thư mục và tệp nằm trên máy chạy SQL Server.</summary>
public interface ISaoLuuRepository
{
    /// <summary>Tên máy chạy SQL Server và thư mục sao lưu trên máy đó.</summary>
    (string May, string ThuMuc) LayNoiLuu();

    /// <summary>Tên các máy khác đang (hoặc vừa) nối vào cơ sở dữ liệu.</summary>
    IReadOnlyList<string> LayMayDangNoi();

    /// <summary>Máy nối qua mạng thường chỉ có quyền sao lưu; xem danh sách và phục hồi cần quyền quản trị SQL Server.</summary>
    bool CoQuyenPhucHoi();

    /// <summary>Cần <see cref="CoQuyenPhucHoi"/>.</summary>
    IReadOnlyList<BanSaoLuu> LayDanhSach();

    /// <summary>Trả về tên tệp vừa tạo.</summary>
    string SaoLuu(string hauTo = "");

    /// <summary>Mỗi ngày một bản, giữ <paramref name="soBan"/> bản gần nhất bằng cách ghi đè bản cũ nhất. Trả về tên tệp.</summary>
    string SaoLuuTuDong(int soBan);

    /// <summary>Lần tự sao lưu thành công gần nhất, null nếu chưa có.</summary>
    DateTime? LayLanTuDongGanNhat();

    /// <summary>Thay toàn bộ dữ liệu hiện tại bằng dữ liệu trong tệp. Trả về tên bản sao lưu dữ liệu ngay trước đó. Ghi nhật ký vào dữ liệu vừa phục hồi.</summary>
    string PhucHoi(string tenTep, int maNguoi);
}
