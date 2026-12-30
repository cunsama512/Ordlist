using System.Drawing.Printing;
using Ordlist.Core.Enums;
using Ordlist.UI.Printing;
using Ordlist.UI.Settings;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Chọn máy in hóa đơn và phiếu bếp cho riêng máy tính này.</summary>
public sealed class frmMayIn : HopThoai
{
    private const string GiongHoaDon = "Giống máy in hóa đơn";

    public frmMayIn(VaiTro vaiTro) : base("Ordlist - Máy in", "Lưu", 400)
    {
        var caiDat = CaiDatNguoiDung.HienTai;
        var mayIn = PrinterSettings.InstalledPrinters.Cast<string>().ToArray();

        ThemNhan("Máy in hóa đơn");
        var hoaDon = Them(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Máy in hóa đơn" }, 12);
        hoaDon.Items.AddRange(mayIn);
        hoaDon.SelectedItem = caiDat.MayInHoaDon ?? new PrinterSettings().PrinterName;

        ThemNhan("Máy in phiếu bếp");
        var bep = Them(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Máy in phiếu bếp" }, 12);
        bep.Items.AddRange([GiongHoaDon, .. mayIn]);
        bep.SelectedItem = caiDat.MayInPhieuBep ?? GiongHoaDon;
        if (bep.SelectedIndex < 0)
            bep.SelectedIndex = 0;

        var inBep = Them(new CheckBox
        {
            AutoSize = true, Text = "Máy tính này in phiếu bếp cho cả quán", Checked = MayInBep.DuocBat(vaiTro)
        }, 4);
        ThemNhan("Thường chỉ bật ở máy quầy. Ordlist phải đang mở và đã đăng nhập thì phiếu mới tự in.", 0).MaximumSize = new Size(400, 0);
        if (mayIn.Length == 0)
            ThemNhan("Windows chưa có máy in nào. Hãy cài máy in rồi mở lại hộp thoại này.", 0).MaximumSize = new Size(400, 0);

        NutChinh.Enabled = hoaDon.SelectedIndex >= 0;
        hoaDon.SelectedIndexChanged += (_, _) => NutChinh.Enabled = hoaDon.SelectedIndex >= 0;
        NutChinh.Click += (_, _) =>
        {
            caiDat.MayInHoaDon = (string)hoaDon.SelectedItem!;
            caiDat.MayInPhieuBep = bep.SelectedIndex <= 0 ? null : (string)bep.SelectedItem!;
            caiDat.InPhieuBep = inBep.Checked;
            caiDat.Luu();
            DialogResult = DialogResult.OK;
        };
    }
}
