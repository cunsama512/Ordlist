using Ordlist.Core.Exceptions;
using Ordlist.UI.Forms.Main;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Phần chung của trang Thực đơn và trang Combo: tiêu đề, hàng lọc, hàng nút, bảng và dòng thông báo.</summary>
public abstract class TrangDanhSach : TrangCoSo, INhanThayDoi
{
    private readonly Label _lblTieuDe = new();
    private readonly Label _lblThongBao = new();
    private readonly FlowLayoutPanel _pnlLoc = new();
    private readonly FlowLayoutPanel _pnlNut = new();

    private bool _canLamMoi;
    private int _luotDoc;
    private bool _dangLamMoi;
    private bool _dangMatKetNoi;

    protected TextBox TxtTim { get; } = new();
    protected DataGridView Bang { get; } = new();

    protected TrangDanhSach(string tieuDe, string goiYTim)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(20, 12, 20, 12);

        _lblTieuDe.Dock = DockStyle.Top;
        _lblTieuDe.Height = 40;
        _lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTieuDe.Text = tieuDe;

        _pnlLoc.Dock = DockStyle.Top;
        _pnlLoc.AutoSize = true; // Cửa sổ hẹp thì xuống dòng, không cắt mất ô lọc hay nút.
        TxtTim.Width = 300;
        TxtTim.BorderStyle = BorderStyle.FixedSingle;
        TxtTim.Font = new Font("Segoe UI", 10F);
        TxtTim.Margin = new Padding(0, 4, 10, 4);
        TxtTim.PlaceholderText = goiYTim;
        TxtTim.TextChanged += (_, _) => HienDanhSach();
        _pnlLoc.Controls.Add(TxtTim);

        _pnlNut.Dock = DockStyle.Top;
        _pnlNut.AutoSize = true;

        KieuBang.Dat(Bang);
        Bang.Dock = DockStyle.Fill;
        Bang.ReadOnly = true;
        Bang.SelectionChanged += (_, _) => CapNhatNut();

        _lblThongBao.Dock = DockStyle.Bottom;
        _lblThongBao.Height = 30;
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.TextAlign = ContentAlignment.MiddleLeft;
        _lblThongBao.UseMnemonic = false;

        Controls.AddRange([Bang, _pnlNut, _pnlLoc, _lblTieuDe, _lblThongBao]);
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Đọc dữ liệu từ CSDL. Chạy ở luồng nền nên không được đụng vào control; trả về việc cập nhật màn hình, hoặc null nếu không có gì đổi.</summary>
    protected abstract Action? DocDuLieu();

    /// <summary>Vẽ lại bảng theo bộ lọc, giữ nguyên dòng đang chọn.</summary>
    protected abstract void HienDanhSach();

    /// <summary>Bật tắt các nút theo dòng đang chọn.</summary>
    protected abstract void CapNhatNut();

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await TaiLaiAsync();
    }

    public async void DaHoi(bool coDoi)
    {
        _canLamMoi |= coDoi;
        if (_canLamMoi || _dangMatKetNoi)
            await LamMoiNgamAsync();
    }

    public void MatKetNoi(string thongBao)
    {
        _dangMatKetNoi = true;
        Bao("Đang hiện dữ liệu cũ. " + thongBao, laLoi: true);
    }

    protected async Task TaiLaiAsync(string? thongBao = null)
    {
        _luotDoc++;
        Action? capNhat = null;
        if (!await ChayAsync(() => capNhat = DocDuLieu()))
        {
            _canLamMoi = true;
            return;
        }
        _dangMatKetNoi = false;
        if (capNhat is null)
            HienDanhSach();
        else
            capNhat();
        if (thongBao is not null)
            Bao(thongBao);
    }

    /// <summary>Lấy thay đổi từ các máy khác khi số phiên bản đổi, chỉ vẽ lại khi dữ liệu thật sự khác.</summary>
    private async Task LamMoiNgamAsync()
    {
        // Đang mở hộp thoại thì cửa sổ chính bị khóa: để yên cho tới khi đóng.
        if (_dangLamMoi || !_pnlNut.Enabled || FindForm() is not { CanFocus: true })
            return;
        _dangLamMoi = true;
        _canLamMoi = false;
        var luot = ++_luotDoc;
        try
        {
            var capNhat = await Task.Run(DocDuLieu);
            // Trong lúc đọc mà người dùng vừa lưu thì bỏ kết quả cũ này.
            if (IsDisposed || luot != _luotDoc)
            {
                _canLamMoi = true;
                return;
            }
            capNhat?.Invoke();
            if (_dangMatKetNoi && capNhat is null)
                HienDanhSach();
            _dangMatKetNoi = false;
        }
        catch (LoiCsdlException ex)
        {
            if (IsDisposed || luot != _luotDoc)
                return;
            MatKetNoi(ex.Message);
        }
        finally
        {
            _dangLamMoi = false;
        }
    }

    /// <summary>Vẽ lại các dòng mà không làm bảng nhảy về đầu.</summary>
    protected void GiuViTriCuon(Action ve)
    {
        var dongDau = Bang.FirstDisplayedScrollingRowIndex;
        ve();
        if (dongDau >= 0 && dongDau < Bang.Rows.Count)
            Bang.FirstDisplayedScrollingRowIndex = dongDau;
    }

    protected override void ApDungMau(BangMau mau)
    {
        foreach (Control o in _pnlLoc.Controls)
            ToMau.ONhap(o, mau);
        foreach (Button nut in _pnlNut.Controls)
            ToMau.NutPhu(nut, mau);
        ToMau.Bang(Bang, mau);
        HienDanhSach();
    }

    protected ComboBox ThemOLoc(int rong, params string[] giaTri)
    {
        var o = new ComboBox
        {
            Width = LogicalToDeviceUnits(rong), // Thêm sau khi trang đã phóng theo màn hình nên phải tự nhân.
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 4, 10, 4)
        };
        o.Items.AddRange(giaTri);
        o.SelectedIndex = 0;
        o.SelectedIndexChanged += (_, _) => HienDanhSach();
        _pnlLoc.Controls.Add(o);
        return o;
    }

    protected Button ThemNut(string chu, int rong, Func<Task> thaoTac)
    {
        var nut = new Button
        {
            Size = LogicalToDeviceUnits(new Size(rong, 38)),
            Margin = new Padding(0, 4, 10, 4),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = chu
        };
        nut.Click += async (_, _) => await thaoTac();
        _pnlNut.Controls.Add(nut);
        return nut;
    }

    /// <summary>Chạy nền để cửa sổ không đơ. Trả về false và hiện câu báo nếu có lỗi.</summary>
    protected async Task<bool> ChayAsync(Action thaoTac)
    {
        _luotDoc++; // Kết quả làm mới ngầm đang chờ, nếu có, coi như đã cũ.
        _pnlNut.Enabled = false;
        try
        {
            await Task.Run(thaoTac);
            return !IsDisposed;
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
            return false;
        }
        finally
        {
            if (!IsDisposed)
                _pnlNut.Enabled = true;
        }
    }

    protected bool Hoi(string cauHoi) =>
        MessageBox.Show(this, cauHoi, "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    protected void Bao(string thongBao, bool laLoi = false)
    {
        _lblThongBao.ForeColor = laLoi ? GiaoDien.Mau.Loi : GiaoDien.Mau.ChuPhu;
        _lblThongBao.Text = thongBao;
    }
}
