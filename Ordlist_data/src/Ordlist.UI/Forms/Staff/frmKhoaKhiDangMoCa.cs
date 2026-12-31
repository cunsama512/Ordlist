using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.UI.Controls;
using Ordlist.UI.Forms.Sales;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Staff;

/// <summary>
/// Hiện khi Chủ quán khóa tài khoản của người đang mở ca. Mặc định là đợi chốt ca;
/// khẩn cấp thì Chủ quán đếm két, ghi lý do rồi khóa ngay. Trả DialogResult.OK khi đã khóa.
/// </summary>
public sealed class frmKhoaKhiDangMoCa : HopThoai
{
    private readonly NhanVienService _service;
    private readonly int _maChuQuan;
    private CaLam _ca;
    private readonly Label _lblPhaiCo;
    private readonly Label _lblLech;
    private readonly OTien _txtTien = new() { BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 14F) };
    private readonly TextBox _txtLyDo = new()
    {
        BorderStyle = BorderStyle.FixedSingle, MaxLength = CaLamService.DoDaiLyDo,
        PlaceholderText = "Ví dụ: bỏ về giữa ca lúc 15 giờ"
    };
    private bool _dangXuLy;

    public frmKhoaKhiDangMoCa(NhanVienService service, int maChuQuan, CaLam ca)
        : base("Ordlist - Nhân viên đang mở ca", "Khóa ngay và chốt ca thay", 440)
    {
        _service = service;
        _maChuQuan = maChuQuan;
        _ca = ca;
        NutHuy.Text = "Đợi chốt ca";

        ThemDoan($"{ca.TenThuNgan} đang mở ca từ {ca.MoLuc:HH':'mm dd'/'MM'/'yyyy}. Bình thường hãy đợi nhân viên tự chốt ca rồi mới khóa tài khoản.", 10);
        ThemDoan("Chỉ khi khẩn cấp, như nhân viên bỏ về giữa ca, bạn mới tự đếm két và chốt thay. Tiền lệch vẫn tính vào ca của người này, nhật ký ghi rõ bạn là người chốt.", 14);
        _lblPhaiCo = ThemNhan(string.Empty, 10);
        _lblPhaiCo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        ThemNhan("Tiền mặt đếm được trong két");
        Them(_txtTien, 4);
        _lblLech = ThemNhan(" ", 10);
        ThemNhan("Lý do chốt ca thay");
        Them(_txtLyDo, 4);

        _txtTien.TextChanged += (_, _) => CapNhat();
        _txtLyDo.TextChanged += (_, _) => CapNhat();
        NutChinh.Click += async (_, _) => await KhoaAsync();
        ActiveControl = NutHuy;
        CapNhat();
    }

    private decimal? Lech => _txtTien.GiaTri - _ca.TienDuKien;

    private string MoTaLech => Lech switch
    {
        null => " ",
        0 => "Khớp",
        > 0 => $"Thừa {DinhDang.Tien(Lech.Value)}",
        _ => $"Thiếu {DinhDang.Tien(-Lech.Value)}"
    };

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        _lblLech.ForeColor = Lech is null or 0 ? mau.Chu : mau.Loi;
    }

    private void ThemDoan(string chu, int leDuoi) => ThemNhan(chu, leDuoi).MaximumSize = new Size(440, 0);

    private void CapNhat()
    {
        _lblPhaiCo.Text = $"Tiền mặt phải có trong két: {DinhDang.Tien(_ca.TienDuKien)}";
        _lblLech.Text = MoTaLech;
        _lblLech.ForeColor = Lech is null or 0 ? GiaoDien.Mau.Chu : GiaoDien.Mau.Loi;
        NutChinh.Enabled = !_dangXuLy && _txtTien.GiaTri is not null && !string.IsNullOrWhiteSpace(_txtLyDo.Text);
    }

    private async Task KhoaAsync()
    {
        if (_dangXuLy || _txtTien.GiaTri is not { } tien)
            return;
        if (MessageBox.Show(this, $"Chốt ca của {_ca.TenThuNgan} với {DinhDang.Tien(tien)} trong két ({MoTaLech.ToLowerInvariant()}) và khóa tài khoản này ngay?\n\nChốt rồi thì không sửa được.",
                "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        var (ca, lyDo) = (_ca, _txtLyDo.Text);
        DatXuLy(true);
        KetQuaChot ketQua;
        try
        {
            ketQua = await Task.Run(() => _service.KhoaVaChotCaThay(_maChuQuan, ca, tien, lyDo));
        }
        catch (Exception ex) when (LaLoiDaBiet(ex))
        {
            ketQua = new KetQuaChot(ex.Message, ca.TienDuKien);
        }
        if (IsDisposed)
            return;
        _ca = ca with { TienDuKien = ketQua.TienDuKien };
        DatXuLy(false);
        if (ketQua.ThongBao is null)
            DialogResult = DialogResult.OK;
        else
            BaoLoi(ketQua.ThongBao);
    }

    private void DatXuLy(bool dangXuLy)
    {
        _dangXuLy = dangXuLy;
        NoiDung.Enabled = NutHuy.Enabled = !dangXuLy;
        CapNhat();
    }
}
