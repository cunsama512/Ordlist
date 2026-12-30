using Microsoft.Data.SqlClient;
using Ordlist.Core.Exceptions;

namespace Ordlist.Data;

public sealed class DbHelper
{
    public const string ChuoiKetNoiMacDinh =
        "Server=.;Database=ORDLIST;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;";

    public string ConnectionString { get; }

    public DbHelper(string connectionString = ChuoiKetNoiMacDinh)
    {
        ConnectionString = connectionString;
    }

    /// <summary>Mở kết nối, chạy <paramref name="thaoTac"/> rồi đóng. Lỗi SQL được đổi thành câu tiếng Việt.</summary>
    public T ThucThi<T>(Func<SqlConnection, T> thaoTac)
    {
        try
        {
            using var connection = new SqlConnection(ConnectionString);
            try
            {
                connection.Open();
            }
            catch (InvalidOperationException ex)
            {
                // Mạng đứt mà không báo lỗi ngay: các lần mở trước còn treo nên lần này hết giờ chờ, không phải SqlException.
                throw new LoiCsdlException(MatKetNoi(new SqlConnectionStringBuilder(ConnectionString).DataSource), ex);
            }
            return thaoTac(connection);
        }
        catch (SqlException ex)
        {
            throw new LoiCsdlException(MoTaLoi(ex, ConnectionString), ex);
        }
        catch (ArgumentException ex)
        {
            throw new LoiCsdlException("Chuỗi kết nối trong appsettings.json không hợp lệ.", ex);
        }
    }

    // Không bao giờ khuyên chạy lại script gốc ở đây: script đó xóa hết dữ liệu.
    internal static string MoTaLoi(SqlException ex, string chuoiKetNoi)
    {
        var ketNoi = new SqlConnectionStringBuilder(chuoiKetNoi);
        return ex.Number switch
        {
            4060 => $"Không mở được cơ sở dữ liệu {ketNoi.InitialCatalog}. Nếu Chủ quán đang phục hồi dữ liệu, hãy đợi rồi thử lại. " +
                    "Nếu không, hãy đóng Ordlist rồi mở lại để kiểm tra.",
            18456 => "SQL Server từ chối tài khoản kết nối. Hãy kiểm tra chuỗi kết nối trong appsettings.json.",
            207 or 208 or 2812 => "Cơ sở dữ liệu chưa được cập nhật. Hãy đóng Ordlist rồi mở lại để tự cập nhật.",
            2601 or 2627 => "Mã này vừa có người khác dùng. Hãy chọn mã khác.",
            1205 => "Có người khác vừa sửa cùng lúc. Vui lòng thử lại.",
            _ => MatKetNoi(ketNoi.DataSource)
        };
    }

    private static string MatKetNoi(string mayChu) =>
        $"Không làm việc được với SQL Server \"{mayChu}\". Hãy kiểm tra dịch vụ SQL Server đang chạy và tên Server trong appsettings.json.";
}
