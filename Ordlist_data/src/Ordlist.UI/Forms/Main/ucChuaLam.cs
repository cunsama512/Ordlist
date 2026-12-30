using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>Trang thay chỗ cho mục chưa làm.</summary>
public class ucChuaLam : TrangCoSo
{
    private readonly Label _lbl = new();

    public ucChuaLam(string tenMuc)
    {
        _lbl.Dock = DockStyle.Fill;
        _lbl.Font = new Font("Segoe UI", 14F);
        _lbl.TextAlign = ContentAlignment.MiddleCenter;
        _lbl.Text = $"{tenMuc}\n\nMục này chưa làm, sẽ có ở phiên bản sau.";
        Controls.Add(_lbl);
    }

    protected override void ApDungMau(BangMau mau) => _lbl.ForeColor = mau.ChuPhu;
}
