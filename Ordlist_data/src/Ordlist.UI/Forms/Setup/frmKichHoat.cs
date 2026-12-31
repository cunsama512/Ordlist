using System.Runtime.InteropServices;
using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;

namespace Ordlist.UI.Forms.Setup;

/// <summary>Nhập mã kích hoạt ở máy giữ dữ liệu của bản nhà hàng. Trả về DialogResult.OK khi mã đúng và đã lưu.</summary>
public class frmKichHoat : FormThietLap
{
    private const int DungLuongTepToiDa = 4096;

    private readonly KichHoatService _service;
    private readonly string _maMay;
    private readonly TextBox _txtMaMay = new() { ReadOnly = true, TextAlign = HorizontalAlignment.Center };
    private readonly TextBox _txtMa = new() { MaxLength = 1000 };
    private readonly Button _btnChep = new();
    private readonly Button _btnTep = new();

    public frmKichHoat(KichHoatService service, string maMay) : base("Ordlist - Kích hoạt", 456)
    {
        _service = service;
        _maMay = maMay;

        DatChu("Nhập mã kích hoạt cho quán", Le, 20, RongNoiDung, 26, dam: true);
        DatChu("Gửi mã máy bên dưới cho nơi bán Ordlist để nhận mã kích hoạt. Chỉ nhập một lần ở máy này, không cần Internet. " +
               "Các máy khác trong quán không phải nhập.", Le, 48, RongNoiDung, 44, phu: true);
        DatO("Mã máy", _txtMaMay, Le, 100, RongNoiDung - 130);
        _txtMaMay.Font = new Font("Consolas", 14F, FontStyle.Bold);
        _txtMaMay.Text = maMay;
        DatNut(_btnChep, Le + RongNoiDung - 120, 121, 120);
        _btnChep.Height = 32;
        _btnChep.Text = "Chép mã";
        _btnChep.Click += (_, _) => ChepMaMay();

        DatO("Mã kích hoạt", _txtMa, Le, 168, RongNoiDung);
        _txtMa.Multiline = true;
        _txtMa.Height = 84;
        _txtMa.Font = new Font("Consolas", 11F);
        DatNut(_btnTep, Le, 284, 150);
        _btnTep.Height = 32;
        _btnTep.Text = "Lấy từ tệp...";
        _btnTep.Click += (_, _) => LayTuTep();
        Controls.AddRange([_btnChep, _btnTep]);

        BtnChinh.Text = "Kích hoạt";
        BtnChinh.Click += async (_, _) => await KichHoatAsync();
        BtnPhu.Text = "Thoát";
        BtnPhu.DialogResult = DialogResult.Cancel;
        CancelButton = BtnPhu;
        ActiveControl = _txtMa;
    }

    private void ChepMaMay()
    {
        try
        {
            Clipboard.SetText(_maMay);
            LblTinhTrang.Text = "Đã chép mã máy.";
        }
        catch (ExternalException)
        {
            LblThongBao.Text = "Chưa chép được vì app khác đang giữ bộ nhớ tạm. Hãy bấm lại.";
        }
    }

    private void LayTuTep()
    {
        using var hopThoai = new OpenFileDialog { Title = "Chọn tệp mã kích hoạt", Filter = "Tệp văn bản (*.txt)|*.txt" };
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
            return;
        LblThongBao.Text = string.Empty;
        try
        {
            if (new FileInfo(hopThoai.FileName).Length > DungLuongTepToiDa)
                LblThongBao.Text = "Tệp này không phải tệp mã kích hoạt.";
            else
                _txtMa.Text = File.ReadAllText(hopThoai.FileName).Trim();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LblThongBao.Text = "Không đọc được tệp. Hãy chép tệp vào máy này rồi chọn lại.";
        }
    }

    private async Task KichHoatAsync()
    {
        LblThongBao.Text = string.Empty;
        LblTinhTrang.Text = "Đang kiểm tra mã...";
        BtnChinh.Enabled = false;
        var ma = _txtMa.Text;
        try
        {
            var loi = await Task.Run(() => _service.KichHoat(_maMay, ma));
            if (IsDisposed)
                return;
            if (loi is null)
            {
                DialogResult = DialogResult.OK;
                return;
            }
            LblThongBao.Text = loi;
            _txtMa.Focus();
        }
        catch (LoiCsdlException ex)
        {
            if (!IsDisposed)
                LblThongBao.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed)
            {
                LblTinhTrang.Text = string.Empty;
                BtnChinh.Enabled = true;
            }
        }
    }
}
