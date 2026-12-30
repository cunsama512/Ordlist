using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Phần chung của các hộp thoại trong mục Thực đơn và Combo.</summary>
public abstract class FormNhap : FormCoSo
{
    protected Label LblThongBao { get; } = new();

    protected FormNhap(string tieuDe, int rong, int cao)
    {
        SuspendLayout(); // Mở lại ở CreateHandle, khi form con đã thêm đủ, để phóng theo màn hình một lần cho tất cả.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = tieuDe;
        ClientSize = new Size(rong, cao);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        LblThongBao.Font = new Font("Segoe UI", 9.5F);
        LblThongBao.UseMnemonic = false;
        Controls.Add(LblThongBao);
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
        LblThongBao.ForeColor = mau.Loi;
        foreach (Control o in Controls)
        {
            if (o is TextBox or ComboBox or ListBox)
                ToMau.ONhap(o, mau);
            else if (o is DataGridView bang)
                ToMau.Bang(bang, mau);
            else if (o is Button nut)
                ToMau.NutPhu(nut, mau);
        }
        if (AcceptButton is Button chinh)
            ToMau.NutChinh(chinh, mau);
    }

    protected void DatO(string chu, Control o, int x, int y, int rong)
    {
        var nhan = new Label { Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Text = chu };
        nhan.SetBounds(x, y, rong, 22);
        o.SetBounds(x, y + 24, rong, 27);
        o.Font = new Font("Segoe UI", 10.5F);
        if (o is TextBox txt)
            txt.BorderStyle = BorderStyle.FixedSingle;
        Controls.AddRange([nhan, o]);
    }

    protected Button ThemNut(string chu, int x, int y, int rong, int cao = 40)
    {
        var nut = new Button
        {
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = chu
        };
        nut.SetBounds(x, y, rong, cao);
        Controls.Add(nut);
        return nut;
    }

    /// <summary>Chạy nền rồi hiện lỗi nếu có. Trả về true khi thao tác thành công.</summary>
    protected async Task<bool> ChayAsync(Func<LoiThucDon?> thaoTac, Func<string?, Control?>? oCuaTruong = null)
    {
        LblThongBao.Text = string.Empty;
        UseWaitCursor = true;
        // Tắt cả form để không bấm lưu hai lần hoặc sửa dữ liệu đang được lưu.
        var dangGo = ActiveControl;
        Enabled = false;
        LoiThucDon? loi;
        try
        {
            loi = await Task.Run(thaoTac);
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            loi = new LoiThucDon(ex.Message);
        }
        if (IsDisposed)
            return false;
        Enabled = true;
        // Form bị tắt thì mất bàn phím; trả lại để phím Enter và Esc vẫn dùng được.
        Activate();
        dangGo?.Focus();
        UseWaitCursor = false;
        LblThongBao.Text = loi?.ThongBao;
        if (loi is not null)
            oCuaTruong?.Invoke(loi.Truong)?.Focus();
        return loi is null;
    }
}
