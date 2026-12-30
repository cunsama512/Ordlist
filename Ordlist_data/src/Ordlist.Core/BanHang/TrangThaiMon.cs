namespace Ordlist.Core.BanHang;

/// <summary>Trạng thái món là một chuỗi, các ý cách nhau bằng dấu phẩy, ví dụ "Ướp đá, Ít ngọt".</summary>
public static class TrangThaiMon
{
    /// <summary>Tách thành từng ý, bỏ ý trống và ý trùng (không phân biệt hoa thường).</summary>
    public static IReadOnlyList<string> Tach(string? chu) =>
        (chu ?? string.Empty).Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.CurrentCultureIgnoreCase).ToList();

    public static string Ghep(IEnumerable<string> cacY) => string.Join(", ", cacY);

    public static bool Co(string? trangThai, string y) => Tach(trangThai).Contains(y, StringComparer.CurrentCultureIgnoreCase);

    /// <summary>
    /// Bấm lần đầu thì thêm vào, bấm lại thì bỏ ra. Các ý có nút luôn theo thứ tự nút, để hai người bấm khác thứ tự
    /// vẫn ra cùng một trạng thái và món được cộng dồn. Chữ gõ tay nằm sau.
    /// </summary>
    public static string BatTat(string? trangThai, string y, IReadOnlyList<string> goiY)
    {
        var cacY = Tach(trangThai).ToList();
        if (cacY.RemoveAll(c => c.Equals(y, StringComparison.CurrentCultureIgnoreCase)) == 0)
            cacY.Add(y);
        return Ghep(cacY.OrderBy(c =>
        {
            var viTri = goiY.ToList().FindIndex(g => g.Equals(c, StringComparison.CurrentCultureIgnoreCase));
            return viTri < 0 ? int.MaxValue : viTri;
        }));
    }
}
