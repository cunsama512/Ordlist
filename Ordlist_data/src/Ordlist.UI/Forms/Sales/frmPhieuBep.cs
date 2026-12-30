using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.UI.Printing;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Phiếu bếp trong 24 giờ qua: xem đã in chưa, lỗi gì, và in lại.</summary>
public sealed class frmPhieuBep : HopThoai
{
    private readonly PhieuBepService _service;
    private readonly MayInBep _mayInBep;
    private readonly DataGridView _bang = new();
    private readonly Label _lblChiTiet;
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = 3000 };
    private IReadOnlyList<PhieuBep> _danhSach = [];

    public frmPhieuBep(PhieuBepService service, MayInBep mayInBep, VaiTro vaiTro) : base("Ordlist - Phiếu bếp", "In phiếu này", 700)
    {
        _service = service;
        _mayInBep = mayInBep;
        _bang.Height = 320;
        _bang.AllowUserToAddRows = _bang.AllowUserToDeleteRows = _bang.AllowUserToResizeRows = false;
        _bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _bang.BorderStyle = BorderStyle.None;
        _bang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _bang.EnableHeadersVisualStyles = _bang.MultiSelect = _bang.RowHeadersVisible = false;
        _bang.ReadOnly = true;
        _bang.RowTemplate.Height = LogicalToDeviceUnits(30);
        _bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        foreach (var (ten, rong) in new[] { ("Đơn", 50F), ("Lần", 40F), ("Giờ gửi", 60F), ("Người gửi", 130F), ("Nội dung", 250F), ("Tình trạng", 90F) })
            _bang.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = ten, FillWeight = rong, SortMode = DataGridViewColumnSortMode.NotSortable });
        _bang.SelectionChanged += (_, _) => HienChiTiet();
        Them(_bang);
        _lblChiTiet = ThemNhan(" ", 0);
        _lblChiTiet.MinimumSize = new Size(700, 60);
        _lblChiTiet.MaximumSize = new Size(700, 0);
        var chonMayIn = Them(new Button { AutoSize = true, FlatStyle = FlatStyle.Flat, Text = "Chọn máy in" }, 0);
        chonMayIn.Dock = DockStyle.None;
        chonMayIn.Click += (_, _) =>
        {
            using var form = new frmMayIn(vaiTro);
            form.ShowDialog(this);
        };
        NutChinh.Click += async (_, _) => await InAsync();
        _dongHo.Tick += async (_, _) => await TaiAsync();
    }

    private PhieuBep? DangChon => _bang.CurrentRow?.Tag as PhieuBep;

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _dongHo.Start();
        await TaiAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _dongHo.Dispose();
        base.Dispose(disposing);
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        ToMau.Bang(_bang, mau);
    }

    private async Task TaiAsync()
    {
        try
        {
            var moi = await Task.Run(_service.DanhSach);
            if (IsDisposed || moi.Select(p => (p.MaPhieuBep, p.TrangThai, p.LoiIn)).SequenceEqual(_danhSach.Select(p => (p.MaPhieuBep, p.TrangThai, p.LoiIn))))
                return;
            _danhSach = moi;
            var dangChon = DangChon?.MaPhieuBep;
            _bang.Rows.Clear();
            foreach (var phieu in moi)
            {
                var dong = _bang.Rows[_bang.Rows.Add(phieu.SoThuTu, phieu.LanGui, phieu.NgayGui.ToString("HH':'mm"), phieu.TenNguoiGui,
                    MoTa(phieu), phieu.TrangThai.TenHienThi())];
                dong.Tag = phieu;
                if (phieu.TrangThai is TrangThaiInBep.LoiIn or TrangThaiInBep.KhongRo)
                    dong.DefaultCellStyle.ForeColor = GiaoDien.Mau.Loi;
                if (phieu.MaPhieuBep == dangChon)
                    _bang.CurrentCell = dong.Cells[0];
            }
        }
        catch (Exception ex) when (LaLoiDaBiet(ex))
        {
            if (IsDisposed)
                return;
            _lblChiTiet.Text = ex.Message;
            return;
        }
        HienChiTiet();
    }

    private void HienChiTiet()
    {
        NutChinh.Enabled = DangChon is not null;
        _lblChiTiet.Text = DangChon switch
        {
            null => "Chưa có phiếu bếp nào trong 24 giờ qua.",
            { TrangThai: TrangThaiInBep.LoiIn } p => p.LoiIn + " Máy in phiếu bếp đang tự thử lại.",
            { TrangThai: TrangThaiInBep.KhongRo } => "Không chắc phiếu này đã ra giấy chưa nên ứng dụng không tự in lại. Hãy hỏi bếp, nếu chưa có thì bấm In phiếu này.",
            { } p => MoTa(p)
        };
    }

    private static string MoTa(PhieuBep phieu)
    {
        var mon = string.Join(", ", phieu.Dong.Select(d =>
            (phieu.LanGui == 1 ? "" : d.SoLuong > 0 ? "Thêm " : "Hủy ") + $"{Math.Abs(d.SoLuong)} {d.TenMonAn}" + (d.GhiChu is null ? "" : $" ({d.GhiChu})")));
        return phieu.LaHuyDon ? "Hủy cả đơn: " + mon : mon.Length == 0 ? "Đổi thông tin đơn" : mon;
    }

    private async Task InAsync()
    {
        if (DangChon is not { } phieu)
            return;
        NutChinh.Enabled = false;
        try
        {
            await _mayInBep.InLaiAsync(phieu);
        }
        catch (Exception ex) when (LaLoiDaBiet(ex))
        {
            BaoLoi(ex.Message);
        }
        await TaiAsync();
        if (!IsDisposed)
            NutChinh.Enabled = DangChon is not null;
    }
}
