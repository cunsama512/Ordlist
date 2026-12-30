namespace Ordlist.UI.Theme;

/// <summary>Cách tô màu các control dùng chung cho form và trang.</summary>
public static class ToMau
{
    public static void NutChinh(Button nut, BangMau mau)
    {
        NutBo.Gan(nut);
        nut.BackColor = nut.FlatAppearance.BorderColor = mau.NhanManh;
        nut.ForeColor = mau.ChuTrenNhanManh;
    }

    /// <summary>Nút chính có lúc không bấm được: khi đó tô như nút phụ để khỏi nhầm. Tự đổi màu theo Enabled.</summary>
    public static void NutChinhCoKhoa(Button nut)
    {
        nut.EnabledChanged -= ToLai;
        nut.EnabledChanged += ToLai;
        ToLai(nut, EventArgs.Empty);

        static void ToLai(object? nguon, EventArgs e)
        {
            var nut = (Button)nguon!;
            if (nut.Enabled)
                NutChinh(nut, GiaoDien.Mau);
            else
                NutPhu(nut, GiaoDien.Mau);
        }
    }

    public static void NutPhu(Button nut, BangMau mau)
    {
        NutBo.Gan(nut);
        nut.BackColor = mau.NenThe;
        nut.ForeColor = mau.Chu;
        nut.FlatAppearance.BorderColor = mau.VienO;
    }

    /// <summary>Nút không viền, chìm vào nền: các nút hình ở đầu cửa sổ.</summary>
    public static void NutChim(Button nut, Color nen, BangMau mau)
    {
        NutBo.Gan(nut);
        nut.BackColor = nen;
        nut.ForeColor = mau.ChuMenu;
        nut.FlatAppearance.BorderSize = 0;
    }

    /// <summary>Một nhóm nút chọn một: nút đang chọn tô đậm, nút còn lại tô như nút phụ.</summary>
    public static void NutChon(RadioButton nut, BangMau mau)
    {
        NutBo.Gan(nut);
        nut.BackColor = nut.FlatAppearance.CheckedBackColor = nut.Checked ? mau.NhanManh : mau.NenThe;
        nut.ForeColor = nut.Checked ? mau.ChuTrenNhanManh : mau.Chu;
        nut.FlatAppearance.BorderColor = nut.Checked ? mau.NhanManh : mau.VienO;
    }

    public static void ONhap(Control o, BangMau mau)
    {
        o.BackColor = mau.OChu;
        o.ForeColor = mau.Chu;
        // Kiểu Flat không có viền nên chìm vào nền trắng; kiểu Standard thì không nhận màu tối.
        if (o is ComboBox cbo)
            cbo.FlatStyle = GiaoDien.LaToi ? FlatStyle.Flat : FlatStyle.Standard;
        else if (o is TextBoxBase txt)
            VienONhap.Gan(txt);
    }

    public static void Bang(DataGridView bang, BangMau mau)
    {
        bang.BackgroundColor = mau.NenThe;
        bang.GridColor = mau.Vien;
        // Mọi bảng giữ nguyên thứ tự và bề rộng cột. Chữ bị cắt thì trỏ chuột vào ô để xem đủ.
        bang.AllowUserToOrderColumns = bang.AllowUserToResizeColumns = false;

        var dong = bang.DefaultCellStyle;
        dong.BackColor = mau.NenThe;
        dong.ForeColor = mau.Chu;
        dong.SelectionBackColor = mau.NenNhat;
        dong.SelectionForeColor = mau.Chu;

        var tieuDe = bang.ColumnHeadersDefaultCellStyle;
        tieuDe.BackColor = tieuDe.SelectionBackColor = mau.NenThe;
        tieuDe.ForeColor = tieuDe.SelectionForeColor = mau.ChuPhu;
    }
}
