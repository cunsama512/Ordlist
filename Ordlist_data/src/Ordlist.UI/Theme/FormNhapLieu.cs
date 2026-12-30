using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;

namespace Ordlist.UI.Theme;

/// <summary>Hộp thoại thêm/sửa có các ô nhập xếp từ trên xuống và hai nút Lưu, Hủy. Trả về DialogResult.OK khi đã lưu.</summary>
public abstract class FormNhapLieu : FormCoSo
{
    private const int Le = 32;
    private const int RongO = 360;

    private readonly Dictionary<string, Control> _oTheoTruong = [];
    private readonly Label _lblThongBao = new();
    private readonly Button _btnLuu = new();
    private readonly Button _btnHuy = new();
    private const int KhoangGiua = 12;
    private int _y = 16;
    private bool _dangONuaPhai;

    protected FormNhapLieu(string tieuDe)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = tieuDe;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
    }

    /// <summary>Đọc các ô và lưu, chạy trên luồng giao diện; phần gọi CSDL nằm trong hàm trả về, chạy nền.</summary>
    protected abstract Func<LoiNhapLieu?> ChuanBiLuu();

    /// <param name="truong">Tên thuộc tính mà service báo lỗi, để đưa con trỏ về ô này.</param>
    /// <param name="nuaDong">True thì ô chỉ rộng nửa dòng; hai ô nửa dòng liền nhau nằm chung một dòng.</param>
    protected Label ThemO(string chu, Control o, string truong, bool nuaDong = false)
    {
        var rong = nuaDong ? (RongO - KhoangGiua) / 2 : RongO;
        var x = _dangONuaPhai ? Le + rong + KhoangGiua : Le;
        var nhan = new Label { Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Text = chu };
        nhan.SetBounds(x, _y, rong, 22);
        o.SetBounds(x, _y + 24, rong, 27);
        o.Font = new Font("Segoe UI", 10.5F);
        if (o is TextBox txt)
            txt.BorderStyle = BorderStyle.FixedSingle;
        _oTheoTruong[truong] = o;
        Controls.AddRange([nhan, o]);
        _dangONuaPhai = nuaDong && !_dangONuaPhai;
        if (!_dangONuaPhai)
            _y += 62;
        return nhan;
    }

    protected static ComboBox TaoOChon(params string[] giaTri)
    {
        var o = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        o.Items.AddRange(giaTri);
        o.SelectedIndex = 0;
        return o;
    }

    /// <summary>Gọi cuối constructor của form con, sau khi đã thêm hết các ô.</summary>
    protected void HoanTat()
    {
        _lblThongBao.SetBounds(Le, _y + 2, RongO, 42);
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.UseMnemonic = false;
        DatNut(_btnLuu, "Lưu", Le, 236);
        _btnLuu.Click += async (_, _) => await LuuAsync();
        DatNut(_btnHuy, "Hủy", Le + 248, 112);
        _btnHuy.DialogResult = DialogResult.Cancel;
        ClientSize = new Size(RongO + 2 * Le, _y + 112);

        Controls.AddRange([_lblThongBao, _btnLuu, _btnHuy]);
        AcceptButton = _btnLuu;
        CancelButton = _btnHuy;
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void ApDungMau(BangMau mau)
    {
        BackColor = mau.NenThe;
        foreach (var o in _oTheoTruong.Values)
            ToMau.ONhap(o, mau);
        _lblThongBao.ForeColor = mau.Loi;
        ToMau.NutChinh(_btnLuu, mau);
        ToMau.NutPhu(_btnHuy, mau);
    }

    private async Task LuuAsync()
    {
        _btnLuu.Enabled = false;
        _lblThongBao.Text = string.Empty;
        try
        {
            var loi = await Task.Run(ChuanBiLuu());
            if (IsDisposed)
                return;
            if (loi is null)
            {
                DialogResult = DialogResult.OK;
                return;
            }
            _lblThongBao.Text = loi.ThongBao;
            if (loi.Truong is not null && _oTheoTruong.TryGetValue(loi.Truong, out var o))
                o.Focus();
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            _lblThongBao.Text = ex.Message;
        }
        finally
        {
            _btnLuu.Enabled = true;
        }
    }

    private void DatNut(Button nut, string chu, int x, int rong)
    {
        nut.SetBounds(x, _y + 50, rong, 40);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        nut.Text = chu;
    }
}
