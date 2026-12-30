using Microsoft.Data.SqlClient;

namespace Ordlist.Data;

/// <summary>Tạo chuỗi kết nối cho hai kiểu máy trong quán.</summary>
public static class ChuoiKetNoi
{
    public const string TaiKhoanMang = "ordlist_app";
    public const int CongMacDinh = 1433;

    /// <summary>Máy giữ dữ liệu: đăng nhập bằng tài khoản Windows, không cần mật khẩu.</summary>
    public static string TaiCho(string server, string csdl) => new SqlConnectionStringBuilder
    {
        DataSource = server.Trim(),
        InitialCatalog = csdl,
        IntegratedSecurity = true,
        TrustServerCertificate = true,
        ConnectTimeout = 5
    }.ConnectionString;

    /// <summary>
    /// Máy khác trong mạng nội bộ. <paramref name="diaChi"/> là tên máy hoặc địa chỉ IP, có thể kèm ",cổng".
    /// Đường truyền luôn được mã hóa; chứng chỉ của SQL Server Express là tự ký nên không kiểm tra được tên máy.
    /// </summary>
    public static string QuaMang(string diaChi, string csdl, string matKhau) => new SqlConnectionStringBuilder
    {
        DataSource = "tcp:" + (diaChi.Contains(',') ? diaChi.Trim() : $"{diaChi.Trim()},{CongMacDinh}"),
        InitialCatalog = csdl,
        UserID = TaiKhoanMang,
        Password = matKhau,
        Encrypt = SqlConnectionEncryptOption.Mandatory,
        TrustServerCertificate = true,
        ConnectTimeout = 5
    }.ConnectionString;
}
