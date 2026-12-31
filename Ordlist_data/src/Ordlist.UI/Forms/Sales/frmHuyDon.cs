using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Forms.Shifts;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

/// <summary>
/// Hủy đơn. Thu ngân và Chủ quán phải ghi lý do; Phục vụ hủy đơn chưa gửi bếp thì không cần.
/// Đơn đã thanh toán thì phải chọn cách trả lại tiền, vì chỉ tiền mặt mới trừ vào két.
/// </summary>
public sealed class frmHuyDon : HopThoai
{
    private readonly DonHangService _service;
    private readonly CaLamService _caLam;
    private readonly DonHang _don;
    private readonly NguoiDung _nguoi;
    private readonly bool _canLyDo;
    private readonly TextBox _lyDo;
    private readonly RadioButton[] _nutCach = [];
    private readonly Label? _lblTraLai;

    public frmHuyDon(DonHangService service, CaLamService caLam, DonHang don, NguoiDung nguoi) : base("Ordlist - Hủy đơn", "Hủy đơn này", 420)
    {
        (_service, _caLam, _don, _nguoi) = (service, caLam, don, nguoi);
        ThemNhan($"Hủy đơn {don.SoThuTu}, tổng {TienTe.Tien(don.TongTien)}?", 4).Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        ThemNhan(don.DangGiao
                ? "Hàng đang trên đường: hãy gọi người giao quay về. Đơn đã hủy không khôi phục được."
                : don.DaGuiBep && don.TrangThai == TrangThaiDon.Nhap
                ? "Bếp sẽ nhận phiếu báo hủy. Đơn đã hủy không khôi phục được."
                : "Đơn đã hủy không khôi phục được.", 10)
            .MaximumSize = new Size(420, 0);

        if (don.TrangThai == TrangThaiDon.DaThanhToan)
        {
            ThemNhan("Trả lại tiền cho khách bằng (bắt buộc)");
            var pnlCach = Them(new TableLayoutPanel { ColumnCount = 2, Height = 50 }, 4);
            _nutCach = [TaoNutCach(HinhThucThanhToan.TienMat), TaoNutCach(HinhThucThanhToan.ChuyenKhoan)];
            foreach (var nut in _nutCach)
            {
                pnlCach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                pnlCach.Controls.Add(nut);
            }
            // Giữ sẵn chỗ hai dòng để hộp thoại không nhảy khi chọn.
            _lblTraLai = Them(new Label { AutoSize = false, Height = 44 }, 10);
        }

        _canLyDo = DonHangService.CanLyDoHuy(nguoi);
        ThemNhan(_canLyDo ? "Lý do hủy (bắt buộc)" : "Lý do hủy (không bắt buộc)");
        _lyDo = Them(new TextBox { MaxLength = 300, Multiline = true, Height = 70 }, 0);
        _lyDo.TextChanged += (_, _) => CapNhat();
        NutChinh.Click += async (_, _) => await HuyAsync();
        ActiveControl = _lyDo;
        CapNhat();
    }

    private HinhThucThanhToan? CachHoan => _nutCach.FirstOrDefault(n => n.Checked)?.Tag as HinhThucThanhToan?;

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        CapNhat();
    }

    private RadioButton TaoNutCach(HinhThucThanhToan cach)
    {
        var nut = new RadioButton
        {
            Appearance = Appearance.Button, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, Tag = cach, TabStop = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 0, 8, 0),
            Text = cach.TenHienThi(), TextAlign = ContentAlignment.MiddleCenter
        };
        nut.CheckedChanged += (_, _) => CapNhat();
        return nut;
    }

    private void CapNhat()
    {
        var mau = GiaoDien.Mau;
        foreach (var nut in _nutCach)
        {
            nut.BackColor = nut.Checked ? mau.NhanManh : mau.NenThe;
            nut.ForeColor = nut.Checked ? mau.ChuTrenNhanManh : mau.Chu;
            nut.FlatAppearance.BorderColor = nut.Checked ? mau.NhanManh : mau.Vien;
            nut.FlatAppearance.CheckedBackColor = mau.NhanManh;
        }
        if (_lblTraLai is not null)
        {
            _lblTraLai.ForeColor = mau.ChuPhu;
            _lblTraLai.Text = CachHoan switch
            {
                { } cach => $"Trả lại khách {TienTe.Tien(DonHangService.TinhTienHoan(_don, cach))}.\n"
                            + (cach == HinhThucThanhToan.TienMat ? "Số tiền này trừ vào két của ca đang mở." : "Tiền trong két không đổi."),
                _ => $"Khách đã trả {TienTe.Tien(_don.ThanhToan!.Thu.CanThu)} bằng {_don.ThanhToan.Thu.HinhThuc.TenHienThi().ToLower()}."
            };
        }
        NutChinh.Enabled = (_nutCach.Length == 0 || CachHoan is not null) && (!_canLyDo || !string.IsNullOrWhiteSpace(_lyDo.Text));
    }

    private async Task HuyAsync()
    {
        var (lyDo, cach) = (_lyDo.Text, CachHoan);
        Enabled = false;
        try
        {
            await Task.Run(() => _service.Huy(_don, lyDo, _nguoi.MaNguoiDung, cach));
            DialogResult = DialogResult.OK;
        }
        catch (ChuaMoCaException)
        {
            // Chưa hủy gì. Mở ca xong thì hủy tiếp với đúng lý do và cách trả đang chọn.
            Enabled = true;
            using var form = new frmMoCa(_caLam, _nguoi.MaNguoiDung, traTien: true);
            if (form.ShowDialog(this) == DialogResult.OK)
                await HuyAsync();
        }
        catch (Exception ex) when (LaLoiDaBiet(ex))
        {
            Enabled = true;
            BaoLoi(ex.Message);
        }
    }
}
