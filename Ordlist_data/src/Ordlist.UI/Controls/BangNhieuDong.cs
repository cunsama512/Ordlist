namespace Ordlist.UI.Controls;

/// <summary>
/// Đưa dữ liệu vào bảng có thể dài vài trăm tới vài nghìn dòng. Thêm từng dòng thì bảng tính lại thanh cuộn
/// sau mỗi dòng và cả cửa sổ bị đứng vài giây, nên tạo đủ dòng rồi mới thêm một lần.
/// </summary>
public static class BangNhieuDong
{
    public static DataGridViewRow TaoDong(this DataGridView bang, params object?[] giaTri)
    {
        var dong = (DataGridViewRow)bang.RowTemplate.Clone();
        dong.CreateCells(bang, giaTri!);
        return dong;
    }

    public static void ThayCacDong(this DataGridView bang, IEnumerable<DataGridViewRow> cacDong)
    {
        bang.Rows.Clear();
        bang.Rows.AddRange(cacDong.ToArray());
    }
}
