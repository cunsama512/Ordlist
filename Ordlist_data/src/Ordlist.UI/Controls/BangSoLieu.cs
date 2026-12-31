using Ordlist.Business.Reports;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>Bảng chỉ đọc hiện một <see cref="BangBaoCao"/>, dòng tổng in đậm ở cuối.</summary>
public class BangSoLieu : DataGridView
{
    private BangBaoCao? _bang;

    public BangSoLieu()
    {
        Dock = DockStyle.Fill;
        AllowUserToAddRows = AllowUserToDeleteRows = AllowUserToResizeRows = false;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        RowTemplate.Height = LogicalToDeviceUnits(36);
        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
        DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        EnableHeadersVisualStyles = false;
        MultiSelect = false;
        ReadOnly = true;
        RowHeadersVisible = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        DoubleBuffered = true;
    }

    public void Dat(BangBaoCao bang)
    {
        _bang = bang;
        Columns.Clear();
        foreach (var cot in bang.Cot)
        {
            var canh = cot.Kieu is KieuCot.So or KieuCot.Tien
                ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
            Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = cot.Ten,
                FillWeight = cot.Rong,
                MinimumWidth = LogicalToDeviceUnits(cot.Kieu == KieuCot.NgayGio ? 125 : Math.Min(cot.Rong, 14) * 6),
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = { Alignment = canh },
                HeaderCell = { Style = { Alignment = canh } }
            });
        }
        var cacDong = bang.Tong is null ? bang.Dong : bang.Dong.Append(bang.Tong);
        this.ThayCacDong(cacDong.Select(dong => this.TaoDong(dong.Select(Viet).ToArray<object>())));
        ApDungMau(GiaoDien.Mau);
        ClearSelection();
    }

    public void ApDungMau(BangMau mau)
    {
        ToMau.Bang(this, mau);
        if (_bang?.Tong is null || Rows.Count == 0)
            return;
        var kieu = Rows[^1].DefaultCellStyle;
        kieu.Font = new Font(DefaultCellStyle.Font ?? Font, FontStyle.Bold);
        kieu.BackColor = mau.Nen;
    }

    private static string Viet(object? giaTri) => giaTri switch
    {
        null => string.Empty,
        int so => DinhDang.So(so),
        decimal tien => DinhDang.So(tien),
        DateOnly ngay => ngay.ToString("dd'/'MM'/'yyyy"),
        DateTime luc => luc.ToString("HH':'mm dd'/'MM'/'yyyy"),
        _ => giaTri.ToString()!
    };
}
