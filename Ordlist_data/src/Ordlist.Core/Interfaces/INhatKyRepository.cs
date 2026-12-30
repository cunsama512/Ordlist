using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Interfaces;

/// <summary>Chỉ đọc. Dòng nhật ký do chính repository đang đổi dữ liệu ghi, trong cùng giao dịch.</summary>
public interface INhatKyRepository
{
    /// <summary>Mới nhất trước. Ngày đầu và ngày cuối đều được tính; null là không lọc.</summary>
    IReadOnlyList<DongNhatKy> Tim(DateOnly tuNgay, DateOnly denNgay, int? maNguoi, LoaiNhatKy? loai, int toiDa);
}
