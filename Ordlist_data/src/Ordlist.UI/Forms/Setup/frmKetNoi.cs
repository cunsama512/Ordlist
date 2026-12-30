using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.UI.Settings;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Setup;

/// <summary>
/// Chọn máy này giữ dữ liệu hay nối tới máy khác. Chỉ lưu lựa chọn khi đã kết nối được.
/// Trả về DialogResult.OK khi xong.
/// </summary>
public class frmKetNoi : FormThietLap
{
    private readonly RadioButton _radGiuDuLieu = new();
    private readonly RadioButton _radMayKhac = new();
    private readonly ComboBox _cboServer = new() { DropDownStyle = ComboBoxStyle.DropDown };
    private readonly TextBox _txtDiaChi = new() { MaxLength = 100, PlaceholderText = "MAY-THU-NGAN hoặc 192.168.1.10" };
    private readonly TextBox _txtMatKhau = new() { MaxLength = 100, PlaceholderText = "XXXX-XXXX-XXXX-XXXX" };

    public frmKetNoi(KetNoiMay? hienTai) : base("Ordlist - Chọn nơi lưu dữ liệu", 568)
    {
        DatChu("Dữ liệu của quán nằm ở máy nào?", Le, 20, RongNoiDung, 26, dam: true);
        DatChu("Cả quán chỉ có một máy giữ dữ liệu. Các máy còn lại nối tới máy đó.", Le, 48, RongNoiDung, 22, phu: true);

        DatLuaChon(_radGiuDuLieu, "Máy này giữ dữ liệu", 82);
        DatChu("Chọn cho máy đầu tiên của quán, máy phải mở suốt giờ bán. Dữ liệu đã có sẽ được dùng tiếp, không bị xóa.",
            Le + 22, 110, RongNoiDung - 22, 40, phu: true);
        DatO("SQL Server trên máy này", _cboServer, Le + 22, 154, 320);

        DatLuaChon(_radMayKhac, "Nối tới máy khác trong quán", 224);
        DatChu("Chọn cho máy của Phục vụ, Thu ngân hoặc Chủ quán khi máy giữ dữ liệu đã cài xong. Địa chỉ và mật khẩu " +
               "lấy ở màn hình \"Cho máy khác kết nối\" của máy đó.", Le + 22, 252, RongNoiDung - 22, 40, phu: true);
        DatO("Tên hoặc địa chỉ IP của máy đó", _txtDiaChi, Le + 22, 296, RongNoiDung - 22);
        DatO("Mật khẩu kết nối", _txtMatKhau, Le + 22, 358, RongNoiDung - 22);

        BtnChinh.Text = "Tiếp tục";
        BtnChinh.Click += async (_, _) => await TiepTucAsync();
        BtnPhu.Text = "Thoát";
        BtnPhu.DialogResult = DialogResult.Cancel;
        CancelButton = BtnPhu;

        var coSan = SqlServerTrenMay.LayDanhSach();
        _cboServer.Items.AddRange(coSan.ToArray<object>());
        _cboServer.Text = hienTai is { GiuDuLieu: true } ? hienTai.DiaChi : coSan.FirstOrDefault() ?? @".\SQLEXPRESS";
        if (hienTai is { GiuDuLieu: false })
            _txtDiaChi.Text = hienTai.DiaChi;
        _radGiuDuLieu.CheckedChanged += (_, _) => BatTatO();
        (hienTai is { GiuDuLieu: false } ? _radMayKhac : _radGiuDuLieu).Checked = true;
        BatTatO();
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        _radGiuDuLieu.ForeColor = _radMayKhac.ForeColor = mau.Chu;
    }

    private async Task TiepTucAsync()
    {
        LblThongBao.Text = string.Empty;
        var giuDuLieu = _radGiuDuLieu.Checked;
        var diaChi = (giuDuLieu ? _cboServer.Text : _txtDiaChi.Text).Trim();
        // Người dùng hay gõ chữ thường khi chép mật khẩu; mật khẩu do Ordlist tạo chỉ có chữ hoa.
        var matKhau = _txtMatKhau.Text.Trim().ToUpperInvariant();
        if (diaChi.Length == 0 || (!giuDuLieu && matKhau.Length == 0))
        {
            LblThongBao.Text = giuDuLieu ? "Vui lòng chọn SQL Server." : "Vui lòng nhập địa chỉ máy và mật khẩu kết nối.";
            return;
        }

        Enabled = false;
        BtnChinh.Text = "Đang kết nối...";
        try
        {
            await Task.Run(() =>
            {
                var ketNoi = giuDuLieu ? KetNoiMay.TaiCho(diaChi) : KetNoiMay.ToiMayKhac(diaChi, matKhau);
                var csdl = new KhoiTaoCsdl(ketNoi.TaoChuoiKetNoi());
                if (giuDuLieu)
                    csdl.ChuanBi(BanCaiDat.NhaHang);
                else
                    csdl.KiemTra();
                ketNoi.Luu();
            });
            DialogResult = DialogResult.OK;
        }
        catch (LoiCsdlException ex)
        {
            LblThongBao.Text = ex.Message;
        }
        finally
        {
            Enabled = true;
            BtnChinh.Text = "Tiếp tục";
        }
    }

    private void BatTatO()
    {
        _cboServer.Enabled = _radGiuDuLieu.Checked;
        _txtDiaChi.Enabled = _txtMatKhau.Enabled = !_radGiuDuLieu.Checked;
        LblThongBao.Text = string.Empty;
    }

    private void DatLuaChon(RadioButton rad, string chu, int y)
    {
        rad.SetBounds(Le, y, RongNoiDung, 26);
        rad.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        rad.Text = chu;
        Controls.Add(rad);
    }
}
