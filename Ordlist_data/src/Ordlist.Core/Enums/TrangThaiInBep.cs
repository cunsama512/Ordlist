namespace Ordlist.Core.Enums;

/// <summary>Tình trạng phiếu bếp, của một phiếu hoặc của cả đơn (lấy phiếu đáng chú ý nhất).</summary>
public enum TrangThaiInBep
{
    ChuaGui,
    ChoIn,
    DaIn,
    /// <summary>Lần in gần nhất bị lỗi, máy ở quầy đang tự thử lại.</summary>
    LoiIn,
    /// <summary>Máy ở quầy đã nhận phiếu rồi tắt giữa chừng, nên không biết giấy đã ra chưa. Không tự in lại để bếp khỏi làm trùng.</summary>
    KhongRo
}

public static class TenHienThiPhieuBep
{
    public static string TenHienThi(this TrangThaiInBep trangThai) => trangThai switch
    {
        TrangThaiInBep.ChuaGui => "Chưa gửi",
        TrangThaiInBep.ChoIn => "Chờ in",
        TrangThaiInBep.DaIn => "Đã in",
        TrangThaiInBep.LoiIn => "Lỗi in",
        _ => "Cần xem lại"
    };
}
