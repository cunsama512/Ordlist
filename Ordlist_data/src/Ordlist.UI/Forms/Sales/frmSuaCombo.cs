using Ordlist.Business;
using Ordlist.Core.BanHang;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Xem món trong combo, ghi trạng thái từng món, hoặc bỏ chọn món để tách combo thành món lẻ.</summary>
public sealed class frmSuaCombo : HopThoai
{
    private readonly List<(DongMon Mon, CheckBox Chon, TextBox TrangThai)> _dong = [];

    public IReadOnlyList<DongMon> GiuLai => _dong.Where(d => d.Chon.Checked).Select(d => d.Mon).ToList();
    public bool CoBotMon => _dong.Any(d => !d.Chon.Checked);

    /// <param name="goiY">Các trạng thái bấm nhanh của một món, theo mã món.</param>
    public frmSuaCombo(DongCombo combo, Func<int, IReadOnlyList<string>> goiY) : base("Ordlist - Món trong combo", "Xong", 540)
    {
        ThemNhan(combo.TenCombo, 4).Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        ThemNhan("Bỏ chọn món khách không lấy. Khi đó combo được tách ra và các món còn lại tính giá lẻ.", 10)
            .MaximumSize = new Size(540, 0);

        var bang = Them(new TableLayoutPanel { AutoSize = true, ColumnCount = 3 }, 4);
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        foreach (var mon in combo.Mon)
        {
            var chon = new CheckBox
            {
                AutoSize = true, MinimumSize = new Size(0, 44), Checked = true, Dock = DockStyle.Fill, UseMnemonic = false,
                Text = $"{mon.SoLuong} × {mon.TenMonAn}\n({TienTe.Tien(mon.DonGia)})"
            };
            var trangThai = new TextBox { Dock = DockStyle.Fill, MaxLength = 250, PlaceholderText = "Trạng thái món", Text = mon.GhiChu ?? "" };
            bang.Controls.Add(chon);
            bang.Controls.Add(trangThai);
            _dong.Add((mon, chon, trangThai));

            if (goiY(mon.MaMonAn) is not { Count: > 0 } cacNut)
            {
                bang.SetColumnSpan(trangThai, 2);
                continue;
            }
            var nut = new Button
            {
                AutoSize = true, MinimumSize = new Size(64, 44), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F), Text = "Chọn"
            };
            nut.Click += (_, _) =>
            {
                using var form = new frmSuaMon(mon.TenMonAn, null, trangThai.Text, cacNut);
                if (form.ShowDialog(this) == DialogResult.OK)
                    trangThai.Text = form.TrangThai;
            };
            bang.Controls.Add(nut);
        }

        NutChinh.Click += (_, _) =>
        {
            if (GiuLai.Count == 0)
            {
                BaoLoi("Hãy giữ lại ít nhất một món. Muốn bỏ cả combo thì dùng nút × ở đơn.");
                return;
            }
            foreach (var (mon, _, trangThai) in _dong)
                mon.GhiChu = string.IsNullOrWhiteSpace(trangThai.Text) ? null : trangThai.Text.Trim();
            DialogResult = DialogResult.OK;
        };
    }
}
