namespace Ordlist.UI.Forms.Menu;

/// <summary>Kiểu bảng dùng chung trong mục Thực đơn và Combo.</summary>
internal static class KieuBang
{
    public static void Dat(DataGridView bang)
    {
        bang.AllowUserToAddRows = bang.AllowUserToDeleteRows = bang.AllowUserToResizeRows = false;
        bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        bang.BorderStyle = BorderStyle.None;
        bang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
        bang.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        bang.EnableHeadersVisualStyles = false;
        bang.MultiSelect = false;
        bang.RowHeadersVisible = false;
        bang.RowTemplate.Height = bang.LogicalToDeviceUnits(36);
        bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }

    public static DataGridViewTextBoxColumn ThemCot(DataGridView bang, string ten, float tyLe, bool laSo = false)
    {
        var cot = new DataGridViewTextBoxColumn
        {
            HeaderText = ten,
            FillWeight = tyLe,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (laSo)
        {
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            cot.DefaultCellStyle.Padding = cot.HeaderCell.Style.Padding = new Padding(0, 0, 12, 0);
        }
        bang.Columns.Add(cot);
        return cot;
    }
}
