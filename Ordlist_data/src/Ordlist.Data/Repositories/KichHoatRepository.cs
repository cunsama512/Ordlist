using Ordlist.Core.Interfaces;
using static Ordlist.Data.LenhSql;

namespace Ordlist.Data.Repositories;

public class KichHoatRepository(DbHelper dbHelper) : IKichHoatRepository
{
    public IReadOnlyList<MaKichHoatDaLuu> LayTatCa() => dbHelper.ThucThi(connection => Doc(connection, null,
        "SELECT MaMay, MaKichHoat FROM dbo.KichHoat", r => new MaKichHoatDaLuu(r.GetString(0), r.GetString(1))));

    // Không ghi nhật ký: lần kích hoạt đầu diễn ra trước khi có tài khoản nào. Ngày nhập nằm ở cột NgayKichHoat.
    public void Luu(MaKichHoatDaLuu kichHoat) => dbHelper.ThucThi(connection =>
    {
        using var giaoDich = connection.BeginTransaction();
        Chay(connection, giaoDich,
            """
            UPDATE dbo.KichHoat WITH (UPDLOCK, HOLDLOCK) SET MaKichHoat = @Ma, NgayKichHoat = GETDATE() WHERE MaMay = @MaMay;
            IF @@ROWCOUNT = 0 INSERT INTO dbo.KichHoat (MaMay, MaKichHoat) VALUES (@MaMay, @Ma);
            """, ("@MaMay", kichHoat.MaMay), ("@Ma", kichHoat.Ma));
        giaoDich.Commit();
        return true;
    });
}
