using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Đọc lại người thực hiện từ CSDL, nên người vừa bị khóa hoặc đổi vai trò không thao tác tiếp được.</summary>
public class KiemTraQuyen(INguoiDungRepository repository)
{
    public void YeuCau(int maNguoiThucHien, string tenMuc, params VaiTro[] duocPhep)
    {
        if (repository.LayTheoMa(maNguoiThucHien) is { TrangThai: true } nguoiDung && duocPhep.Contains(nguoiDung.VaiTro))
            return;
        var ten = string.Join(" hoặc ", duocPhep.Select(v => v.TenHienThi()));
        throw new KhongDuQuyenException($"Chỉ {ten} đang hoạt động mới dùng được {tenMuc}.");
    }
}
