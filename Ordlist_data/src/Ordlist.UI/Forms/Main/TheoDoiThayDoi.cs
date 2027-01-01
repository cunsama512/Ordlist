using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.UI.Forms.Main;

/// <summary>Trang hiện dữ liệu dùng chung như thực đơn, khuyến mãi. frmMain chuyển kết quả mỗi lần hỏi cho trang đang mở.</summary>
public interface INhanThayDoi
{
    /// <param name="coDoi">False thì không cần tải lại, trừ khi lần tải trước chưa xong.</param>
    void DaHoi(bool coDoi);
    void MatKetNoi(string thongBao);
}

/// <summary>
/// Hỏi CSDL số phiên bản vài giây một lần, thay cho việc từng trang tải lại toàn bộ dữ liệu. Số không đổi thì máy không phải làm gì thêm.
/// Câu hỏi này cũng cho biết tài khoản đang dùng có vừa bị khóa không.
/// </summary>
public sealed class TheoDoiThayDoi : IDisposable
{
    private const int GiayHoi = 5;

    private readonly ThayDoiService _service;
    private readonly int _maNguoi;
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = GiayHoi * 1000 };
    private int? _soDaBiet;
    private DateTime _ngay = DateTime.Today;
    private bool _matKetNoi;
    private bool _dangHoi;
    private bool _daHuy;

    public event Action<bool>? DaHoi;
    public event Action<string>? MatKetNoi;
    public event Action<IReadOnlyList<DongThayDoi>>? CoTin;
    public event Action? BiKhoa;

    public TheoDoiThayDoi(ThayDoiService service, int maNguoi)
    {
        _service = service;
        _maNguoi = maNguoi;
        _dongHo.Tick += async (_, _) => await HoiAsync();
    }

    public void BatDau()
    {
        _dongHo.Start();
        _ = HoiAsync(); // Lấy mốc ngay, để không sót thay đổi trong 5 giây đầu.
    }

    public void Dispose()
    {
        _daHuy = true;
        _dongHo.Dispose();
    }

    private async Task HoiAsync()
    {
        if (_dangHoi || _daHuy)
            return;
        _dangHoi = true;
        try
        {
            var daBiet = _soDaBiet;
            var tin = await Task.Run(() => _service.Hoi(_maNguoi, daBiet));
            if (_daHuy)
                return;
            if (!tin.TaiKhoanHoatDong)
            {
                _daHuy = true;
                _dongHo.Stop();
                BiKhoa?.Invoke();
                return;
            }
            // Qua ngày mới thì mã giảm giá có thể hết hạn dù không ai sửa gì.
            var coDoi = _matKetNoi || _ngay != DateTime.Today || daBiet is not null && tin.So != daBiet;
            (_soDaBiet, _ngay, _matKetNoi) = (tin.So, DateTime.Today, false);
            DaHoi?.Invoke(coDoi);
            if (tin.Moi.Count > 0)
                CoTin?.Invoke(tin.Moi);
        }
        catch (LoiCsdlException ex)
        {
            if (_daHuy)
                return;
            _matKetNoi = true;
            MatKetNoi?.Invoke(ex.Message);
        }
        finally
        {
            _dangHoi = false;
        }
    }
}
