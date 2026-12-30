using Microsoft.Data.SqlClient;

namespace Ordlist.Data;

/// <summary>Các hàm ngắn để chạy câu SQL có tham số và đọc kết quả.</summary>
internal static class LenhSql
{
    internal static byte[]? DuLieu(SqlDataReader reader, int cot) =>
        reader.IsDBNull(cot) || reader.GetValue(cot) is not byte[] { Length: > 0 } duLieu ? null : duLieu;

    internal static string? Chu(SqlDataReader reader, int cot) => reader.IsDBNull(cot) ? null : reader.GetString(cot);

    internal static List<T> Doc<T>(SqlConnection connection, SqlTransaction? tran, string sql, Func<SqlDataReader, T> doc,
        params (string Ten, object? GiaTri)[] thamSo)
    {
        using var command = TaoLenh(connection, tran, sql, thamSo);
        using var reader = command.ExecuteReader();
        var ketQua = new List<T>();
        while (reader.Read())
            ketQua.Add(doc(reader));
        return ketQua;
    }

    internal static int Chay(SqlConnection connection, SqlTransaction? tran, string sql, params (string Ten, object? GiaTri)[] thamSo)
    {
        using var command = TaoLenh(connection, tran, sql, thamSo);
        return command.ExecuteNonQuery();
    }

    private static SqlCommand TaoLenh(SqlConnection connection, SqlTransaction? tran, string sql, (string Ten, object? GiaTri)[] thamSo)
    {
        var command = new SqlCommand(sql, connection, tran);
        foreach (var (ten, giaTri) in thamSo)
            command.Parameters.AddWithValue(ten, giaTri ?? DBNull.Value);
        return command;
    }
}
