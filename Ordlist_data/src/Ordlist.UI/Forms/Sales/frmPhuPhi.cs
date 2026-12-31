using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.UI.Controls;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Chọn nhiều phụ phí có sẵn và nhập tay thêm khoản khác kèm tên.</summary>
public sealed class frmPhuPhi : HopThoai
{
    private sealed record Muc(DongPhuPhi Phi)
    {
        public override string ToString() =>
            $"{Phi.Ten}  -  {(Phi.Cach == CachTinh.PhanTram ? TienTe.PhanTram(Phi.GiaTri) + "% tiền món" : TienTe.Tien(Phi.GiaTri))}";
    }

    private readonly DanhSachChon _danhSach = new() { CheckOnClick = true, Height = 224, IntegralHeight = false, BorderStyle = BorderStyle.FixedSingle };
    private readonly TextBox _ten = new() { MaxLength = 120, PlaceholderText = "Tên khoản phí", Dock = DockStyle.Fill };
    private readonly OTien _soTien = new() { PlaceholderText = "Số tiền", Dock = DockStyle.Fill };

    public List<DongPhuPhi> DaChon => _danhSach.CheckedItems.Cast<Muc>().Select(m => m.Phi).ToList();

    public frmPhuPhi(DonHang don, IReadOnlyList<KhoanPhi> coSan) : base("Ordlist - Phụ phí", "Xong", 440)
    {
        ThemNhan($"Phụ phí cho đơn {don.LoaiDon.TenHienThi().ToLowerInvariant()}", 6);
        Them(_danhSach, 12);
        var hopLoai = coSan.Where(p => p.ApDung.Gom(don.LoaiDon)).ToList();
        foreach (var phi in hopLoai)
        {
            var daCo = don.PhuPhi.FirstOrDefault(p => p.MaPhuPhi == phi.MaPhuPhi);
            _danhSach.Items.Add(new Muc(daCo ?? DonHangService.TaoPhuPhi(phi)), daCo is not null);
        }
        // Khoản nhập tay, và khoản chủ quán đã tắt hoặc đổi loại đơn nhưng đơn đang dùng.
        foreach (var phi in don.PhuPhiApDung.Where(p => p.MaPhuPhi is null || hopLoai.All(c => c.MaPhuPhi != p.MaPhuPhi)))
            _danhSach.Items.Add(new Muc(phi), true);

        // Mỗi đơn chỉ một phí giao hàng: chọn mức này thì tự bỏ mức kia.
        _danhSach.ItemCheck += (_, e) =>
        {
            if (e.NewValue != CheckState.Checked || !LaPhiGiao(e.Index))
                return;
            for (var i = 0; i < _danhSach.Items.Count; i++)
                if (i != e.Index && LaPhiGiao(i))
                    _danhSach.SetItemChecked(i, false);
        };

        ThemNhan("Khoản khác");
        var bang = Them(new TableLayoutPanel { AutoSize = true, ColumnCount = 3 }, 0);
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var nutThem = new Button { AutoSize = true, MinimumSize = new Size(80, 44), FlatStyle = FlatStyle.Flat, Text = "Thêm", Margin = new Padding(6, 0, 0, 0) };
        nutThem.Click += (_, _) => ThemKhoan();
        bang.Controls.AddRange([_ten, _soTien, nutThem]);

        ActiveControl = _danhSach;
        NutChinh.Click += (_, _) =>
        {
            // Gõ xong mà quên bấm Thêm thì vẫn tính khoản đó.
            if ((_ten.TextLength > 0 || _soTien.TextLength > 0) && !ThemKhoan())
                return;
            DialogResult = DialogResult.OK;
        };
    }

    private bool LaPhiGiao(int viTri) => ((Muc)_danhSach.Items[viTri]).Phi.Nhom == NhomPhi.GiaoHang;

    /// <summary>CheckedListBox tự tính chiều cao dòng theo cỡ chữ, nên phải ghi đè mới có dòng đủ cao cho ngón tay.</summary>
    private sealed class DanhSachChon : CheckedListBox
    {
        public override int ItemHeight
        {
            get => Math.Max(base.ItemHeight, LogicalToDeviceUnits(44));
            set { }
        }
    }

    private bool ThemKhoan()
    {
        if (string.IsNullOrWhiteSpace(_ten.Text) || _soTien.GiaTri is not > 0)
        {
            BaoLoi("Hãy nhập cả tên khoản phí và số tiền.");
            return false;
        }
        _danhSach.Items.Add(new Muc(new DongPhuPhi { Ten = _ten.Text.Trim(), GiaTri = _soTien.GiaTri.Value }), true);
        _ten.Clear();
        _soTien.Clear();
        _ten.Focus();
        return true;
    }
}
