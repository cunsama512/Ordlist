namespace Ordlist.Core.Enums;

/// <summary>Chỉ quyết định dữ liệu ban đầu khi CSDL chưa có. CSDL đã có thì hai bản chạy như nhau.</summary>
public enum BanCaiDat
{
    /// <summary>Có sẵn món, khách, đơn và tài khoản mẫu.</summary>
    Demo,

    /// <summary>Chỉ có bảng trống; quán tự nhập thông tin ở form thiết lập.</summary>
    NhaHang
}
