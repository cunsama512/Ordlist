using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Setup;

/// <summary>Khung chung của các form thiết lập và gỡ cài đặt: cách đặt ô, nút, dòng thông báo và tô màu.</summary>
public class FormThietLap : FormCoSo
{
    protected const int Le = 32;
    protected const int RongNoiDung = 536;

    private readonly List<Label> _chuPhu = [];

    protected Label LblThongBao { get; } = new();
    /// <summary>Dòng chữ xanh nhỏ dưới cùng: đang làm gì, đã xong gì. Lỗi thì ghi ở <see cref="LblThongBao"/>.</summary>
    protected Label LblTinhTrang { get; } = new();
    protected Button BtnChinh { get; } = new();
    protected Button BtnPhu { get; } = new();

    protected FormThietLap(string tieuDe, int cao)
    {
        SuspendLayout(); // Mở lại ở CreateHandle, khi form con đã thêm đủ, để phóng theo màn hình một lần cho tất cả.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = tieuDe;
        ClientSize = new Size(RongNoiDung + 2 * Le, cao + 20);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        LblThongBao.SetBounds(Le, cao - 134, RongNoiDung, 70);
        LblThongBao.Font = new Font("Segoe UI", 9.5F);
        LblThongBao.UseMnemonic = false;
        LblTinhTrang.SetBounds(Le, cao - 12, RongNoiDung, 22);
        LblTinhTrang.Font = new Font("Segoe UI", 9F);
        LblTinhTrang.UseMnemonic = false;
        DatNut(BtnChinh, Le + RongNoiDung - 190, cao - 58, 190);
        DatNut(BtnPhu, Le + RongNoiDung - 320, cao - 58, 120);
        Controls.AddRange([LblThongBao, LblTinhTrang, BtnPhu, BtnChinh]);
        // Con trỏ vào ô nhập đầu tiên trước, hai nút này sau cùng.
        (BtnChinh.TabIndex, BtnPhu.TabIndex) = (1000, 1001);
        AcceptButton = BtnChinh;
    }

    protected override void CreateHandle()
    {
        ResumeLayout(false);
        PerformLayout();
        base.CreateHandle();
    }

    protected override void ApDungMau(BangMau mau)
    {
        BackColor = mau.NenThe;
        foreach (Control o in Controls)
        {
            if (o is TextBox or ComboBox or NumericUpDown)
                ToMau.ONhap(o, mau);
            else if (o is Button nut)
                ToMau.NutPhu(nut, mau);
        }
        foreach (var nhan in _chuPhu)
            nhan.ForeColor = mau.ChuPhu;
        LblThongBao.ForeColor = mau.Loi;
        LblTinhTrang.ForeColor = GiaoDien.LaToi ? Color.FromArgb(134, 239, 172) : Color.FromArgb(21, 128, 61);
        ToMau.NutChinh(BtnChinh, mau);
    }

    protected Label DatChu(string chu, int x, int y, int rong, int cao, bool dam = false, bool phu = false)
    {
        var nhan = new Label
        {
            Font = new Font("Segoe UI", dam ? 11F : 9.5F, dam ? FontStyle.Bold : FontStyle.Regular),
            Text = chu,
            UseMnemonic = false
        };
        nhan.SetBounds(x, y, rong, cao);
        Controls.Add(nhan);
        if (phu)
            _chuPhu.Add(nhan);
        return nhan;
    }

    protected Label DatO(string chu, Control o, int x, int y, int rong)
    {
        var nhan = new Label { Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Text = chu };
        nhan.SetBounds(x, y, rong, 22);
        o.SetBounds(x, y + 24, rong, 27);
        o.Font = new Font("Segoe UI", 10.5F);
        if (o is TextBox txt)
            txt.BorderStyle = BorderStyle.FixedSingle;
        Controls.AddRange([nhan, o]);
        return nhan;
    }

    protected static void DatNut(Button nut, int x, int y, int rong)
    {
        nut.SetBounds(x, y, rong, 40);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    }
}
