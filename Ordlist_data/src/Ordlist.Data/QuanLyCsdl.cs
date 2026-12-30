using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;
using Ordlist.Data.Repositories;

namespace Ordlist.Data;

/// <summary>Các việc quản trị CSDL. Chỉ chạy được trên máy giữ dữ liệu.</summary>
public sealed class QuanLyCsdl : IQuanLyCsdl
{
    private const int GiayChoLenh = 1800;

    private readonly DbHelper _master;
    private readonly string _ten;

    public QuanLyCsdl(string chuoiKetNoi)
    {
        var ketNoi = new SqlConnectionStringBuilder(chuoiKetNoi);
        _ten = ketNoi.InitialCatalog;
        ketNoi.InitialCatalog = "master";
        ketNoi.Pooling = false;
        _master = new DbHelper(ketNoi.ConnectionString);
    }

    /// <summary>Địa chỉ dùng để tự kiểm tra; chỉ đổi khi test với cổng khác.</summary>
    public string DiaChiTaiCho { get; init; } = "127.0.0.1";

    public string KiemTraBanSao(string thuMuc, string tenTep) => ChayLenh("Bản sao lưu không đọc lại được, nên chưa xóa gì", connection =>
    {
        var duongDan = SaoLuuRepository.GhepDuongDan(thuMuc, tenTep);
        using var lenh = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @File WITH CHECKSUM", connection) { CommandTimeout = GiayChoLenh };
        lenh.Parameters.Add("@File", SqlDbType.NVarChar, 4000).Value = duongDan;
        lenh.ExecuteNonQuery();
        return duongDan;
    });

    public void XoaCsdl()
    {
        // Ứng dụng giữ sẵn kết nối trong pool; không bỏ đi thì chính nó làm CSDL "đang được dùng".
        SqlConnection.ClearAllPools();
        ChayLenh("Không xóa được dữ liệu", connection =>
        {
            Chay(connection, $"DROP DATABASE {KhoiTaoCsdl.TenTrongNgoac(_ten)}");
            return true;
        });
    }

    public void DatTaiKhoanMang(string matKhau) => ChayLenh("Không tạo được tài khoản kết nối", connection =>
    {
        // CREATE LOGIN không nhận tham số nên phải ghép chuỗi; QUOTENAME lo phần dấu nháy.
        using (var lenh = new SqlCommand(
            """
            DECLARE @Lenh NVARCHAR(MAX) =
                CASE WHEN SUSER_ID(@TaiKhoan) IS NULL THEN N'CREATE LOGIN ' ELSE N'ALTER LOGIN ' END
                + QUOTENAME(@TaiKhoan) + N' WITH PASSWORD = N' + QUOTENAME(@MatKhau, N'''');
            EXEC (@Lenh);
            """, connection))
        {
            lenh.Parameters.Add("@TaiKhoan", SqlDbType.NVarChar, 128).Value = ChuoiKetNoi.TaiKhoanMang;
            lenh.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 100).Value = matKhau;
            lenh.ExecuteNonQuery();
        }

        connection.ChangeDatabase(_ten);
        var taiKhoan = KhoiTaoCsdl.TenTrongNgoac(ChuoiKetNoi.TaiKhoanMang);
        // ALTER USER nối lại user với login khi CSDL được khôi phục từ máy khác.
        Chay(connection,
            $"""
            IF USER_ID(N'{ChuoiKetNoi.TaiKhoanMang}') IS NULL CREATE USER {taiKhoan} FOR LOGIN {taiKhoan};
            ELSE ALTER USER {taiKhoan} WITH LOGIN = {taiKhoan};
            ALTER ROLE db_datareader ADD MEMBER {taiKhoan};
            ALTER ROLE db_datawriter ADD MEMBER {taiKhoan};
            ALTER ROLE db_backupoperator ADD MEMBER {taiKhoan};
            """);
        return true;
    });

    public string? KiemTraKetNoiMang(string matKhau)
    {
        var chiWindows = _master.ThucThi(connection =>
        {
            using var lenh = new SqlCommand("SELECT CONVERT(INT, SERVERPROPERTY('IsIntegratedSecurityOnly'))", connection);
            return (int)lenh.ExecuteScalar() == 1;
        });
        if (chiWindows)
            return "SQL Server chưa cho đăng nhập bằng mật khẩu. Hãy làm bước 1, rồi bước 3.";

        try
        {
            var chuoi = new SqlConnectionStringBuilder(ChuoiKetNoi.QuaMang(DiaChiTaiCho, _ten, matKhau)) { Pooling = false };
            using var ketNoi = new SqlConnection(chuoi.ConnectionString);
            ketNoi.Open();
            return null;
        }
        catch (SqlException ex) when (ex.Class >= 20 || ex.Number == -2)
        {
            return $"Cổng mạng {ChuoiKetNoi.CongMacDinh} chưa mở. Hãy làm bước 2, rồi bước 3.";
        }
        catch (SqlException ex)
        {
            // Cổng có thể thuộc một SQL Server khác cũng cài trên máy này.
            return "Cổng mạng đã mở nhưng không nhận mật khẩu này. Hãy tạo mật khẩu mới; nếu vẫn lỗi thì " +
                   $"máy này có nhiều SQL Server và cổng {ChuoiKetNoi.CongMacDinh} đang thuộc bản khác.\nLỗi {ex.Number}: {ex.Message}";
        }
    }

    private static void Chay(SqlConnection connection, string sql)
    {
        using var lenh = new SqlCommand(sql, connection) { CommandTimeout = GiayChoLenh };
        lenh.ExecuteNonQuery();
    }

    private T ChayLenh<T>(string loiChung, Func<SqlConnection, T> viec) => _master.ThucThi(connection =>
    {
        try
        {
            return viec(connection);
        }
        catch (SqlException ex) when (ex.Class < 20)
        {
            throw new LoiCsdlException(ex.Number == 3702
                ? "Ordlist đang mở ở cửa sổ hoặc máy khác. Hãy đóng hết rồi thử lại. Chưa có gì bị xóa."
                : $"{loiChung}.\nLỗi {ex.Number}: {ex.Message}", ex);
        }
    });
}
