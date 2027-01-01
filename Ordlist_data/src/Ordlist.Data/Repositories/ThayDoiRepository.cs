using Microsoft.Data.SqlClient;
using Ordlist.Core.Interfaces;
using static Ordlist.Data.LenhSql;

namespace Ordlist.Data.Repositories;

public class ThayDoiRepository(DbHelper dbHelper) : IThayDoiRepository
{
    public TinThayDoi Hoi(int maNguoi, int? daBiet) => dbHelper.ThucThi(connection =>
    {
        var (so, hoatDong) = Doc(connection, null,
            """
            SELECT ISNULL((SELECT MAX(So) FROM dbo.ThayDoi), 0),
                   ISNULL((SELECT TrangThai FROM dbo.NguoiDung WHERE MaNguoiDung = @Nguoi), CAST(0 AS BIT))
            """,
            r => (r.GetInt32(0), r.GetBoolean(1)), ("@Nguoi", maNguoi)).Single();
        IReadOnlyList<DongThayDoi> moi = daBiet is not { } cu || so <= cu ? [] : Doc(connection, null,
            "SELECT MaNguoi, NoiDung FROM dbo.ThayDoi WHERE So > @Cu AND So <= @So AND NoiDung IS NOT NULL ORDER BY So",
            r => new DongThayDoi(r.IsDBNull(0) ? null : r.GetInt32(0), r.GetString(1)), ("@Cu", cu), ("@So", so));
        return new TinThayDoi(so, hoatDong, moi);
    });

    /// <summary>
    /// Gọi trong giao dịch đang đổi dữ liệu, ở bước cuối. Hai máy ghi cùng lúc thì máy sau chờ máy trước xong,
    /// nên số lớn hơn không bao giờ hiện ra trước số nhỏ hơn và không máy nào bỏ sót thay đổi.
    /// </summary>
    /// <param name="noiDung">Null thì các máy tải lại mà không hiện popup.</param>
    internal static void Ghi(SqlConnection connection, SqlTransaction tran, int? maNguoi, string? noiDung) =>
        Chay(connection, tran,
            """
            INSERT INTO dbo.ThayDoi (So, MaNguoi, NoiDung)
            SELECT ISNULL(MAX(So), 0) + 1, @Nguoi, @NoiDung FROM dbo.ThayDoi WITH (UPDLOCK, HOLDLOCK)
            """,
            ("@Nguoi", maNguoi), ("@NoiDung", noiDung));
}
