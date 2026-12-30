using Ordlist.Business.Services;
using Ordlist.Core.BanHang;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Sửa số lượng và trạng thái món, ví dụ "Ướp đá". Gõ tay hoặc bấm các nút Chủ quán đặt cho danh mục.</summary>
public sealed class frmSuaMon : HopThoai
{
    private readonly NumericUpDown _soLuong = new() { Minimum = 1, Maximum = DonHangService.SoLuongToiDa, Font = new Font("Segoe UI", 12F) };
    private readonly TextBox _trangThai = new() { MaxLength = 250, PlaceholderText = "Ví dụ: Ướp đá" };

    public int SoLuong => (int)_soLuong.Value;
    public string TrangThai => _trangThai.Text;

    /// <param name="soLuong">null khi sửa món nằm trong combo: số lượng do combo quyết định.</param>
    public frmSuaMon(string tenMon, int? soLuong, string? trangThai, IReadOnlyList<string> goiY) : base("Ordlist - Trạng thái món", "Xong", 400)
    {
        ThemNhan(tenMon, 10).Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        if (soLuong is { } so)
        {
            ThemNhan("Số lượng");
            Them(_soLuong).Value = so;
        }
        ThemNhan("Trạng thái món");
        Them(_trangThai).Text = trangThai ?? string.Empty;

        var pnl = Them(new FlowLayoutPanel { AutoSize = true, MaximumSize = new Size(400, 0) }, 0);
        foreach (var chu in goiY)
        {
            var nut = new Button
            {
                AutoSize = true, MinimumSize = new Size(72, 44), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 8, 8), Text = chu, UseMnemonic = false
            };
            nut.Click += (_, _) => _trangThai.Text = TrangThaiMon.BatTat(_trangThai.Text, chu, goiY);
            pnl.Controls.Add(nut);
        }
        NutChinh.DialogResult = DialogResult.OK;
        Shown += (_, _) => _trangThai.Select(_trangThai.TextLength, 0);
        ActiveControl = _trangThai;
    }
}
