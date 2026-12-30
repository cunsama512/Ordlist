using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

/// <summary>Chỉ gọi thủ tục trong 05_bao_cao_ca.sql rồi đọc kết quả, không tính toán ở đây.</summary>
public class BaoCaoRepository : IBaoCaoRepository
{
    private static readonly string[] TenThu = ["Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "CN"];

    private readonly DbHelper _dbHelper;

    public BaoCaoRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public string LayTenQuan() => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand("SELECT TenQuan FROM dbo.CauHinh", connection);
        return command.ExecuteScalar() as string ?? string.Empty;
    });

    public HomNay LayHomNay() => _dbHelper.ThucThi(connection =>
    {
        using var command = TaoLenh(connection, "dbo.TongQuanHomNay");
        using var reader = command.ExecuteReader();
        var ngay = DocHet(reader, r => new TongNgay(
            DateOnly.FromDateTime(r.GetDateTime(0)), r.GetInt32(1), r.GetDecimal(2), r.GetInt32(3), r.GetDecimal(4), r.GetDecimal(5)));
        return new HomNay(ngay[0], ngay[1]);
    });

    public SoLieuTongQuan LayTongQuan(DateOnly tuNgay, DateOnly denNgay, int soMonBanChay)
    {
        var (gio, thu, loaiDon, nhomMon) = _dbHelper.ThucThi(connection =>
        {
            using var command = TaoLenh(connection, "dbo.TongQuanBieuDo", tuNgay, denNgay);
            using var reader = command.ExecuteReader();
            var theoGio = DocHet(reader, DocMucTheoSo).ToDictionary(m => m.So);
            reader.NextResult();
            var theoThu = DocHet(reader, DocMucTheoSo).ToDictionary(m => m.So);
            reader.NextResult();
            var theoLoai = DocHet(reader, DocMucTheoTen).ToDictionary(m => m.Ten);
            reader.NextResult();
            var theoNhom = DocHet(reader, DocMucTheoTen);

            // Giờ, thứ và loại đơn không bán được gì vẫn phải có mặt trên biểu đồ.
            return (
                Enumerable.Range(0, 24).Select(so => TaoMuc($"{so}h", theoGio.GetValueOrDefault(so))).ToList(),
                TenThu.Select((ten, so) => TaoMuc(ten, theoThu.GetValueOrDefault(so))).ToList(),
                new[] { "TaiCho", "MangDi", "GiaoHang" }
                    .Select(ma => theoLoai.GetValueOrDefault(ma) ?? new MucDoanhThu(ma, 0, 0)).ToList(),
                theoNhom);
        });
        return new SoLieuTongQuan(gio, LayDoanhThuNgay(tuNgay, denNgay), thu, loaiDon, nhomMon,
            LayMonBanChay(tuNgay, denNgay, soMonBanChay));
    }

    public IReadOnlyList<DoanhThuNgay> LayDoanhThuNgay(DateOnly tuNgay, DateOnly denNgay) =>
        Lay("dbo.BaoCaoDoanhThuNgay", tuNgay, denNgay, r => new DoanhThuNgay(
            DateOnly.FromDateTime(r.GetDateTime(0)), r.GetInt32(1), r.GetDecimal(2), r.GetDecimal(3),
            r.GetDecimal(4), r.GetDecimal(5), r.GetDecimal(6), r.GetDecimal(7), r.GetDecimal(8)));

    public IReadOnlyList<MonBanChay> LayMonBanChay(DateOnly tuNgay, DateOnly denNgay, int? soDong = null) =>
        _dbHelper.ThucThi(connection =>
        {
            using var command = TaoLenh(connection, "dbo.BaoCaoMonBanChay", tuNgay, denNgay);
            command.Parameters.Add("@SoDong", SqlDbType.Int).Value = (object?)soDong ?? DBNull.Value;
            using var reader = command.ExecuteReader();
            return DocHet(reader, r => new MonBanChay(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3),
                r.GetInt32(4), r.GetInt32(5), r.GetDecimal(6)));
        });

    public IReadOnlyList<DoanhThuNhanVien> LayDoanhThuNhanVien(DateOnly tuNgay, DateOnly denNgay) =>
        Lay("dbo.BaoCaoDoanhThuNhanVien", tuNgay, denNgay, r => new DoanhThuNhanVien(
            r.GetString(0), r.GetString(1), r.GetInt32(2), r.GetDecimal(3), r.GetInt32(4), r.GetDecimal(5),
            r.GetDecimal(6), r.GetDecimal(7), r.GetDecimal(8), r.GetInt32(9)));

    public IReadOnlyList<DonHuy> LayDonHuy(DateOnly tuNgay, DateOnly denNgay) =>
        Lay("dbo.BaoCaoDonHuy", tuNgay, denNgay, r => new DonHuy(
            r.GetString(0), r.GetString(1), r.GetDateTime(2), r.GetDateTime(3), r.GetString(4), r.GetString(5),
            r.GetString(6), r.GetDecimal(7), r.GetString(8), r.GetDecimal(9), r.GetString(10)));

    private List<T> Lay<T>(string thuTuc, DateOnly tuNgay, DateOnly denNgay, Func<SqlDataReader, T> doc) =>
        _dbHelper.ThucThi(connection =>
        {
            using var command = TaoLenh(connection, thuTuc, tuNgay, denNgay);
            using var reader = command.ExecuteReader();
            return DocHet(reader, doc);
        });

    internal static SqlCommand TaoLenh(SqlConnection connection, string thuTuc, DateOnly? tuNgay = null, DateOnly? denNgay = null)
    {
        var command = new SqlCommand(thuTuc, connection) { CommandType = CommandType.StoredProcedure };
        if (tuNgay is { } tu && denNgay is { } den)
        {
            command.Parameters.Add("@TuNgay", SqlDbType.Date).Value = tu;
            command.Parameters.Add("@DenNgay", SqlDbType.Date).Value = den;
        }
        return command;
    }

    internal static List<T> DocHet<T>(SqlDataReader reader, Func<SqlDataReader, T> doc)
    {
        var danhSach = new List<T>();
        while (reader.Read())
            danhSach.Add(doc(reader));
        return danhSach;
    }

    private static (int So, int SoDon, decimal Tien) DocMucTheoSo(SqlDataReader r) =>
        (r.GetInt32(0), r.GetInt32(1), r.GetDecimal(2));

    private static MucDoanhThu DocMucTheoTen(SqlDataReader r) => new(r.GetString(0), r.GetInt32(1), r.GetDecimal(2));

    private static MucDoanhThu TaoMuc(string ten, (int So, int SoDon, decimal Tien) muc) => new(ten, muc.SoDon, muc.Tien);
}
