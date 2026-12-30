namespace Ordlist.Business.Services;

/// <summary>
/// Đếm thời gian không có thao tác. Đã quá hạn thì thao tác mới không tính lại từ đầu,
/// để máy vừa mở sau khi ngủ không thoát được màn hình khóa bằng cách nhích chuột.
/// </summary>
public sealed class DongHoKhongDung
{
    private readonly long _gioiHan;
    private readonly Func<long> _bayGio;
    private long _lanCuoi;

    /// <param name="bayGio">Số mili giây tăng dần, tính cả lúc máy ngủ. Bỏ trống thì dùng đồng hồ hệ thống.</param>
    public DongHoKhongDung(TimeSpan gioiHan, Func<long>? bayGio = null)
    {
        _gioiHan = (long)gioiHan.TotalMilliseconds;
        _bayGio = bayGio ?? (() => Environment.TickCount64);
        BatDauLai();
    }

    public bool DaQuaHan => _bayGio() - _lanCuoi >= _gioiHan;

    public void GhiNhanThaoTac()
    {
        if (!DaQuaHan)
            BatDauLai();
    }

    public void BatDauLai() => _lanCuoi = _bayGio();
}
