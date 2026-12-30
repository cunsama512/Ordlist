using System.Media;
using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;

namespace Ordlist.UI.Forms.Main;

/// <summary>
/// Ở máy Thu ngân: kêu một tiếng khi Phục vụ vừa lưu nháp hoặc gửi bếp một đơn mới.
/// Gắn vào cửa sổ chính nên vẫn kêu khi đang ở mục khác hoặc màn hình đang khóa.
/// </summary>
public sealed class ChuongDonMoi : IDisposable
{
    private readonly DonHangService _service;
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = 4000 };
    private readonly SoundPlayer _tieng = new(new MemoryStream(AmBaoDonMoi.TaoWav()));
    private int? _maDaBiet;
    private bool _dangHoi;
    private bool _daHuy;

    public ChuongDonMoi(DonHangService service)
    {
        _service = service;
        _dongHo.Tick += async (_, _) => await HoiAsync();
        _dongHo.Start();
    }

    public void Dispose()
    {
        _daHuy = true;
        _dongHo.Dispose();
        _tieng.Dispose();
    }

    private async Task HoiAsync()
    {
        if (_dangHoi)
            return;
        _dangHoi = true;
        try
        {
            var daBiet = _maDaBiet;
            var tin = await Task.Run(() => _service.HoiDonMoi(daBiet));
            if (_daHuy)
                return;
            _maDaBiet = tin.MaMoiNhat;
            if (tin.CanBao)
                _tieng.Play();
        }
        catch (LoiCsdlException)
        {
            // Mất kết nối: lần sau hỏi lại từ đơn đã biết, nên không bỏ sót đơn nào.
        }
        finally
        {
            _dangHoi = false;
        }
    }
}
