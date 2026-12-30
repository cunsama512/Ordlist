using Ordlist.Business.Services;
using Ordlist.UI.Controls;
using Ordlist.UI.Forms.Sales;

namespace Ordlist.UI.Forms.Shifts;

/// <summary>Hỏi tiền đầu ca ngay lúc Thu ngân sắp thu tiền mà chưa mở ca. Trả DialogResult.OK khi ca đã mở.</summary>
public sealed class frmMoCa : HopThoai
{
    private readonly CaLamService _service;
    private readonly int _maThuNgan;
    private readonly OTien _txtTien = new() { BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 14F) };
    private bool _dangXuLy;

    /// <param name="traTien">Mở ca để lấy tiền mặt trả lại khách, thay vì để thu tiền.</param>
    public frmMoCa(CaLamService service, int maThuNgan, bool traTien = false)
        : base("Ordlist - Mở ca", traTien ? "Mở ca và hủy đơn tiếp" : "Mở ca và thu tiền tiếp", 380)
    {
        _service = service;
        _maThuNgan = maThuNgan;
        ThemNhan(traTien
                ? "Bạn chưa mở ca. Hãy đếm tiền trong két trước khi lấy ra trả khách. Két trống thì nhập 0."
                : "Bạn chưa mở ca. Hãy đếm tiền có sẵn trong két, chưa tính tiền của đơn này. Két trống thì nhập 0.", 12)
            .MaximumSize = new Size(380, 0);
        ThemNhan("Tiền đầu ca");
        Them(_txtTien, 4);
        _txtTien.TextChanged += (_, _) => CapNhat();
        NutChinh.Click += async (_, _) => await MoCaAsync();
        ActiveControl = _txtTien;
        CapNhat();
    }

    private void CapNhat() => NutChinh.Enabled = !_dangXuLy && _txtTien.GiaTri is not null;

    private async Task MoCaAsync()
    {
        if (_dangXuLy)
            return;
        var tien = _txtTien.GiaTri;
        DatXuLy(true);
        string? loi;
        try
        {
            loi = await Task.Run(() =>
            {
                var thongBao = _service.MoCa(_maThuNgan, tien);
                // Vừa mở ca ở máy khác thì cũng thu tiền tiếp được.
                return thongBao is null || _service.LayCaCuaToi(_maThuNgan).DangMo is not null ? null : thongBao;
            });
        }
        catch (Exception ex) when (LaLoiDaBiet(ex))
        {
            loi = ex.Message;
        }
        if (IsDisposed)
            return;
        DatXuLy(false);
        if (loi is null)
            DialogResult = DialogResult.OK;
        else
            BaoLoi(loi);
    }

    private void DatXuLy(bool dangXuLy)
    {
        _dangXuLy = dangXuLy;
        NoiDung.Enabled = NutHuy.Enabled = !dangXuLy;
        CapNhat();
    }
}
