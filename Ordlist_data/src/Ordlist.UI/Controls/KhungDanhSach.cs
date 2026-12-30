using Ordlist.Core.Exceptions;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>Một cột của <see cref="KhungDanhSach{T}"/>: tiêu đề, độ rộng tương đối và cách lấy chữ hiển thị.</summary>
public sealed record CotDanhSach<T>(string Ten, float TyLe, Func<T, string> GiaTri);

/// <summary>Tiêu đề, hàng nút, bảng và dòng thông báo dùng chung cho các trang danh sách. Trang chứa nó gọi ApDungMau khi đổi màu.</summary>
public class KhungDanhSach<T> : UserControl where T : class
{
    private readonly CotDanhSach<T>[] _cot;
    private readonly Func<T, bool> _dangDung;
    private readonly Label _lblTieuDe = new();
    private readonly FlowLayoutPanel _pnlNut = new();
    private readonly DataGridView _bang = new();
    private readonly Label _lblThongBao = new();
    private readonly List<(Button Nut, bool LaChinh)> _nut = [];
    private bool _laLoi;

    /// <summary>Gọi khi dòng đang chọn đổi, để trang bật tắt nút.</summary>
    public event Action? DoiDongChon;

    /// <summary>Gọi khi bấm đúp vào một dòng.</summary>
    public event Action? BamDup;

    /// <param name="dangDung">Dòng nào trả về false thì hiện chữ mờ.</param>
    public KhungDanhSach(string tieuDe, Func<T, bool> dangDung, params CotDanhSach<T>[] cot)
    {
        _cot = cot;
        _dangDung = dangDung;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1000, 300);

        _lblTieuDe.Dock = DockStyle.Top;
        _lblTieuDe.Height = 36;
        _lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTieuDe.Text = tieuDe;

        _pnlNut.Dock = DockStyle.Top;
        _pnlNut.AutoSize = true; // Cửa sổ hẹp thì xuống dòng, không cắt mất nút.
        _pnlNut.Visible = false; // Hiện khi có nút hoặc ô lọc.

        _lblThongBao.Dock = DockStyle.Bottom;
        _lblThongBao.Height = 28;
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.TextAlign = ContentAlignment.MiddleLeft;
        _lblThongBao.AutoEllipsis = true;
        _lblThongBao.UseMnemonic = false;

        TaoBang();
        Controls.AddRange([_bang, _pnlNut, _lblTieuDe, _lblThongBao]);
        ResumeLayout(false);
        PerformLayout();
    }

    public T? DangChon => _bang.CurrentRow?.Tag as T;

    public Button ThemNut(string chu, int rong, Func<Task> thaoTac, bool laChinh = false)
    {
        var nut = new Button
        {
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Margin = new Padding(0, 4, 10, 4),
            Size = LogicalToDeviceUnits(new Size(rong, 38)), // Thêm sau khi khung đã phóng theo màn hình nên phải tự nhân.
            Text = chu
        };
        nut.Click += async (_, _) => await thaoTac();
        _nut.Add((nut, laChinh));
        _pnlNut.Controls.Add(nut);
        _pnlNut.Visible = true;
        return nut;
    }

    /// <summary>Đặt ô tìm hoặc ô lọc vào đầu hàng nút.</summary>
    public void ThemOLoc(Control o)
    {
        o.Font = new Font("Segoe UI", 10F);
        o.Margin = new Padding(0, 8, 10, 4);
        _pnlNut.Controls.Add(o);
        _pnlNut.Visible = true;
    }

    public void Hien(IEnumerable<T> danhSach, Func<T, bool>? canChon = null)
    {
        var cacDong = new List<DataGridViewRow>();
        DataGridViewRow? dongChon = null;
        foreach (var muc in danhSach)
        {
            var dong = _bang.TaoDong(_cot.Select(c => (object)c.GiaTri(muc)).ToArray());
            dong.Tag = muc;
            if (!_dangDung(muc))
                dong.DefaultCellStyle.ForeColor = GiaoDien.Mau.ChuPhu;
            if (canChon?.Invoke(muc) == true)
                dongChon = dong;
            cacDong.Add(dong);
        }
        _bang.ThayCacDong(cacDong);
        if (dongChon is not null)
            _bang.CurrentCell = dongChon.Cells[0];
        DoiDongChon?.Invoke();
    }

    public void Bao(string thongBao, bool laLoi = false)
    {
        _laLoi = laLoi;
        _lblThongBao.ForeColor = laLoi ? GiaoDien.Mau.Loi : GiaoDien.Mau.ChuPhu;
        _lblThongBao.Text = thongBao;
    }

    /// <summary>Chạy nền để cửa sổ không đơ. Có lỗi thì hiện câu báo và trả về null.</summary>
    public async Task<TKetQua?> ChayAsync<TKetQua>(Func<TKetQua> thaoTac) where TKetQua : class
    {
        _pnlNut.Enabled = false;
        try
        {
            var ketQua = await Task.Run(thaoTac);
            return IsDisposed ? null : ketQua;
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
            return null;
        }
        finally
        {
            if (!IsDisposed)
                _pnlNut.Enabled = true;
        }
    }

    public void ApDungMau(BangMau mau)
    {
        BackColor = mau.Nen;
        ForeColor = mau.Chu;
        foreach (var (nut, laChinh) in _nut)
        {
            if (laChinh)
                ToMau.NutChinh(nut, mau);
            else
                ToMau.NutPhu(nut, mau);
        }
        foreach (Control o in _pnlNut.Controls)
        {
            if (o is TextBox or ComboBox)
                ToMau.ONhap(o, mau);
        }
        ToMau.Bang(_bang, mau);
        foreach (DataGridViewRow dong in _bang.Rows)
        {
            if (dong.Tag is T muc && !_dangDung(muc))
                dong.DefaultCellStyle.ForeColor = mau.ChuPhu;
        }
        Bao(_lblThongBao.Text, _laLoi);
    }

    private void TaoBang()
    {
        _bang.Dock = DockStyle.Fill;
        _bang.AllowUserToAddRows = _bang.AllowUserToDeleteRows = _bang.AllowUserToResizeRows = false;
        _bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _bang.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        _bang.BorderStyle = BorderStyle.None;
        _bang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 7, 0, 7);
        _bang.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        _bang.DefaultCellStyle.Padding = new Padding(0, 9, 0, 9);
        _bang.EnableHeadersVisualStyles = false;
        _bang.MultiSelect = false;
        _bang.ReadOnly = true;
        _bang.RowHeadersVisible = false;
        _bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        foreach (var cot in _cot)
        {
            _bang.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = cot.Ten,
                FillWeight = cot.TyLe,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
        _bang.SelectionChanged += (_, _) => DoiDongChon?.Invoke();
        _bang.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                BamDup?.Invoke();
        };
    }
}
