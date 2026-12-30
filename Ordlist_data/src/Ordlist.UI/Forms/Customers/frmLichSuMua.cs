using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Customers;

/// <summary>Các đơn một khách đã thanh toán, tổng tiền đã chi và món trong đơn đang chọn.</summary>
public class frmLichSuMua : FormCoSo
{
    private readonly KhachHangService _service;
    private readonly int _maNguoiDung;
    private readonly KhachHang _khach;

    private readonly Label _lblTong = new();
    private readonly KhungDanhSach<DonDaMua> _khungDon = new("Đơn đã mua", _ => true,
        new("Số đơn", 130, d => d.SoDon),
        new("Ngày", 130, d => d.NgayDat.ToString("dd/MM/yyyy HH:mm")),
        new("Loại đơn", 100, d => TenLoai(d.LoaiDon)),
        new("Tổng tiền", 100, d => DinhDangSo.Tien(d.TongTien) + " đ"));
    private readonly KhungDanhSach<MonDaMua> _khungMon = new("Món trong đơn", _ => true,
        new("Tên món", 260, m => m.TenMon),
        new("Số lượng", 100, m => $"{m.SoLuong} {m.DonViTinh}"),
        new("Thành tiền", 100, m => DinhDangSo.Tien(m.ThanhTien) + " đ"));

    public frmLichSuMua(KhachHangService service, int maNguoiDung, KhachHang khach)
    {
        _service = service;
        _maNguoiDung = maNguoiDung;
        _khach = khach;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Lịch sử mua hàng";
        ClientSize = new Size(760, 580);
        MinimumSize = new Size(600, 480);
        MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(20, 12, 20, 8);

        _lblTong.Dock = DockStyle.Top;
        _lblTong.Height = 56;
        _lblTong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTong.UseMnemonic = false;
        _lblTong.Text = $"{khach.HoTen}  •  {khach.DienThoai}";

        var haiNua = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        haiNua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // Không có dòng này thì bảng rộng hơn cửa sổ, mất cột cuối.
        haiNua.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        haiNua.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        foreach (var khung in new Control[] { _khungDon, _khungMon })
        {
            khung.Dock = DockStyle.Fill;
            khung.Margin = Padding.Empty;
            haiNua.Controls.Add(khung);
        }
        _khungDon.DoiDongChon += () => _khungMon.Hien(_khungDon.DangChon?.CacMon ?? []);
        Controls.AddRange([haiNua, _lblTong]);
        ResumeLayout(false);
        PerformLayout();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (await _khungDon.ChayAsync(() => _service.LayLichSuMua(_maNguoiDung, _khach)) is not { } lichSu)
            return;
        _lblTong.Text += $"\nĐã mua {lichSu.SoDon} đơn, tổng cộng {DinhDangSo.Tien(lichSu.TongChi)} đ";
        _khungDon.Hien(lichSu.DonGanDay);
        _khungDon.Bao(lichSu.SoDon > lichSu.DonGanDay.Count
            ? $"Đang hiện {lichSu.DonGanDay.Count} đơn mới nhất. Tổng tiền tính trên cả {lichSu.SoDon} đơn."
            : "Chỉ tính đơn đã thanh toán, không tính đơn hủy.");
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.Escape)
            return base.ProcessCmdKey(ref msg, keyData);
        Close();
        return true;
    }

    protected override void ApDungMau(BangMau mau)
    {
        _khungDon.ApDungMau(mau);
        _khungMon.ApDungMau(mau);
    }

    private static string TenLoai(string loai) => loai switch
    {
        "TaiCho" => "Tại chỗ",
        "MangDi" => "Mang đi",
        "GiaoHang" => "Giao hàng",
        _ => loai
    };
}
