using Ordlist.Core.Entities;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Một dòng trong ô chọn danh mục.</summary>
internal sealed record MucDanhMuc(DanhMuc DanhMuc)
{
    public override string ToString() => DanhMuc.TrangThai ? DanhMuc.TenDanhMuc : $"{DanhMuc.TenDanhMuc} (đang ẩn)";
}
