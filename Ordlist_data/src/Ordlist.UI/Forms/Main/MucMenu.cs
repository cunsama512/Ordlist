using Ordlist.Core.Entities;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>Một mục trên menu chính. TaoTrang = null nghĩa là mục chưa làm, bấm vào sẽ hiện trang báo chưa có.</summary>
/// <param name="TenGon">Tên ngắn viết dưới hình khi Ten quá dài; tên đầy đủ hiện khi trỏ chuột.</param>
public sealed record MucMenu(string Ten, Func<TrangCoSo>? TaoTrang = null, Func<NguoiDung, bool>? DuocXem = null,
    BieuTuong Hinh = BieuTuong.TongQuan, string? TenGon = null);
