using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class ThucDonRepository : IThucDonRepository
{
    private readonly DbHelper _dbHelper;

    public ThucDonRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public IReadOnlyList<DanhMuc> LayDanhMuc() => _dbHelper.ThucThi(connection => DocDanhSach(connection,
        "SELECT MaDanhMuc, KyHieu, TenDanhMuc, ThuTu, TrangThai, PhienBan, TrangThaiGoiY FROM dbo.DanhMuc ORDER BY ThuTu, TenDanhMuc",
        reader => new DanhMuc
        {
            MaDanhMuc = reader.GetInt32(0),
            KyHieu = reader.GetString(1),
            TenDanhMuc = reader.GetString(2),
            ThuTu = reader.GetInt32(3),
            TrangThai = reader.GetBoolean(4),
            PhienBan = reader.GetInt32(5),
            TrangThaiGoiY = reader.GetString(6)
        }));

    public IReadOnlyList<MonAn> LayMon() => _dbHelper.ThucThi(connection => DocDanhSach(connection,
        """
        SELECT m.MaMonAn, m.KyHieu, m.TenMonAn, m.MaDanhMuc, d.TenDanhMuc, m.DonViTinh, m.DonGia,
               CAST(IIF(m.AnhMon IS NULL, 0, 1) AS BIT), m.ConHang, m.TrangThai, m.PhienBan
        FROM dbo.MonAn m
        JOIN dbo.DanhMuc d ON d.MaDanhMuc = m.MaDanhMuc
        ORDER BY d.ThuTu, d.TenDanhMuc, m.KyHieu
        """,
        reader => new MonAn
        {
            MaMonAn = reader.GetInt32(0),
            KyHieu = reader.GetString(1),
            TenMonAn = reader.GetString(2),
            MaDanhMuc = reader.GetInt32(3),
            TenDanhMuc = reader.GetString(4),
            DonViTinh = reader.GetString(5),
            DonGia = reader.GetDecimal(6),
            CoAnh = reader.GetBoolean(7),
            ConHang = reader.GetBoolean(8),
            TrangThai = reader.GetBoolean(9),
            PhienBan = reader.GetInt32(10)
        }));

    public IReadOnlyList<Combo> LayCombo() => _dbHelper.ThucThi(connection =>
    {
        var danhSach = DocDanhSach(connection,
            """
            SELECT MaCombo, KyHieu, TenCombo, MoTa, GhiChuMacDinh, GiaCombo, TrangThai, PhienBan
            FROM dbo.Combo
            ORDER BY KyHieu
            """,
            reader => new Combo
            {
                MaCombo = reader.GetInt32(0),
                KyHieu = reader.GetString(1),
                TenCombo = reader.GetString(2),
                MoTa = DocChu(reader, 3),
                GhiChuMacDinh = DocChu(reader, 4),
                GiaCombo = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                TrangThai = reader.GetBoolean(6),
                PhienBan = reader.GetInt32(7)
            });

        var chiTiet = DocDanhSach(connection,
            """
            SELECT ct.MaCombo, m.MaMonAn, m.KyHieu, m.TenMonAn, m.DonViTinh, m.DonGia, m.ConHang,
                   CAST(m.TrangThai & d.TrangThai AS BIT), ct.SoLuongMacDinh, ct.GhiChuMacDinh
            FROM dbo.ChiTietCombo ct
            JOIN dbo.MonAn m ON m.MaMonAn = ct.MaMonAn
            JOIN dbo.DanhMuc d ON d.MaDanhMuc = m.MaDanhMuc
            ORDER BY d.ThuTu, m.KyHieu
            """,
            reader => (MaCombo: reader.GetInt32(0), Mon: new ChiTietCombo
            {
                MaMonAn = reader.GetInt32(1),
                KyHieu = reader.GetString(2),
                TenMonAn = reader.GetString(3),
                DonViTinh = reader.GetString(4),
                DonGia = reader.GetDecimal(5),
                ConHang = reader.GetBoolean(6),
                DangBan = reader.GetBoolean(7),
                SoLuong = reader.GetInt32(8),
                GhiChu = DocChu(reader, 9)
            })).ToLookup(dong => dong.MaCombo, dong => dong.Mon);

        foreach (var combo in danhSach)
            combo.ChiTiet = chiTiet[combo.MaCombo].ToList();
        return danhSach;
    });

    public IReadOnlyDictionary<int, byte[]> LayAnh(IReadOnlyCollection<int> maMonAn) => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            """
            SELECT MaMonAn, AnhMon FROM dbo.MonAn
            WHERE AnhMon IS NOT NULL AND MaMonAn IN (SELECT CAST(value AS INT) FROM STRING_SPLIT(@DanhSach, ','))
            """, connection);
        command.Parameters.Add("@DanhSach", SqlDbType.NVarChar, -1).Value = string.Join(',', maMonAn);
        using var reader = command.ExecuteReader();
        var anh = new Dictionary<int, byte[]>();
        while (reader.Read())
            anh[reader.GetInt32(0)] = reader.GetFieldValue<byte[]>(1);
        return anh;
    });

    public int LuuDanhMuc(DanhMuc danhMuc) => _dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(danhMuc.MaDanhMuc == 0
            ? """
              INSERT INTO dbo.DanhMuc (KyHieu, TenDanhMuc, ThuTu, TrangThai, TrangThaiGoiY)
              OUTPUT INSERTED.MaDanhMuc
              VALUES (@KyHieu, @Ten, @ThuTu, @TrangThai, @GoiY)
              """
            : """
              UPDATE dbo.DanhMuc SET KyHieu = @KyHieu, TenDanhMuc = @Ten, ThuTu = @ThuTu,
                  TrangThaiGoiY = @GoiY, PhienBan += 1
              OUTPUT INSERTED.MaDanhMuc
              WHERE MaDanhMuc = @Ma AND PhienBan = @PhienBan
              """, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = danhMuc.MaDanhMuc;
        command.Parameters.Add("@KyHieu", SqlDbType.VarChar, 30).Value = danhMuc.KyHieu;
        command.Parameters.Add("@Ten", SqlDbType.NVarChar, 100).Value = danhMuc.TenDanhMuc;
        command.Parameters.Add("@ThuTu", SqlDbType.Int).Value = danhMuc.ThuTu;
        command.Parameters.Add("@GoiY", SqlDbType.NVarChar, 500).Value = danhMuc.TrangThaiGoiY;
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = danhMuc.TrangThai;
        var ma = LayMaDaLuu(command, danhMuc.PhienBan, "danh mục");
        ThayDoiRepository.Ghi(connection, transaction, null, null);
        transaction.Commit();
        return ma;
    });

    public int LuuMon(MonAn mon, bool doiAnh, int maNguoi) => _dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        var giaCu = LayGiaCu(connection, transaction, "SELECT DonGia FROM dbo.MonAn WITH (UPDLOCK) WHERE MaMonAn = @Ma", mon.MaMonAn);
        using var command = new SqlCommand(mon.MaMonAn == 0
            ? """
              INSERT INTO dbo.MonAn (KyHieu, TenMonAn, MaDanhMuc, DonViTinh, DonGia, AnhMon, ConHang, TrangThai)
              OUTPUT INSERTED.MaMonAn
              VALUES (@KyHieu, @Ten, @MaDanhMuc, @DonViTinh, @DonGia, @AnhMon, @ConHang, @TrangThai)
              """
            : """
              UPDATE dbo.MonAn
              SET KyHieu = @KyHieu, TenMonAn = @Ten, MaDanhMuc = @MaDanhMuc, DonViTinh = @DonViTinh,
                  DonGia = @DonGia, AnhMon = IIF(@DoiAnh = 1, @AnhMon, AnhMon), PhienBan += 1
              OUTPUT INSERTED.MaMonAn
              WHERE MaMonAn = @Ma AND PhienBan = @PhienBan
              """, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = mon.MaMonAn;
        command.Parameters.Add("@KyHieu", SqlDbType.VarChar, 30).Value = mon.KyHieu;
        command.Parameters.Add("@Ten", SqlDbType.NVarChar, 150).Value = mon.TenMonAn;
        command.Parameters.Add("@MaDanhMuc", SqlDbType.Int).Value = mon.MaDanhMuc;
        command.Parameters.Add("@DonViTinh", SqlDbType.NVarChar, 30).Value = mon.DonViTinh;
        ThemTien(command, "@DonGia", mon.DonGia);
        command.Parameters.Add("@AnhMon", SqlDbType.VarBinary, -1).Value = (object?)mon.AnhMon ?? DBNull.Value;
        command.Parameters.Add("@DoiAnh", SqlDbType.Bit).Value = doiAnh;
        command.Parameters.Add("@ConHang", SqlDbType.Bit).Value = mon.ConHang;
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = mon.TrangThai;
        var maMon = LayMaDaLuu(command, mon.PhienBan, "món");
        if (mon.MaMonAn != 0 && giaCu != mon.DonGia)
            GhiSuaGia(connection, transaction, maNguoi, $"Món {mon.KyHieu} - {mon.TenMonAn}", giaCu, mon.DonGia);
        ThayDoiRepository.Ghi(connection, transaction, maNguoi, mon.MaMonAn == 0
            ? mon.TrangThai ? $"Món mới: {mon.TenMonAn}, {MoTaNhatKy.Tien(mon.DonGia)}" : null
            : DoiGia(mon.TenMonAn, giaCu, mon.DonGia));
        transaction.Commit();
        return maMon;
    });

    public int LuuCombo(Combo combo, int maNguoi) => _dbHelper.ThucThi(connection =>
    {
        // Combo và danh sách món phải cùng lưu được hoặc cùng không.
        using var transaction = connection.BeginTransaction();
        var giaCu = LayGiaCu(connection, transaction, "SELECT GiaCombo FROM dbo.Combo WITH (UPDLOCK) WHERE MaCombo = @Ma", combo.MaCombo);
        using var command = new SqlCommand(combo.MaCombo == 0
            ? """
              INSERT INTO dbo.Combo (KyHieu, TenCombo, MoTa, GhiChuMacDinh, GiaCombo, TrangThai)
              OUTPUT INSERTED.MaCombo
              VALUES (@KyHieu, @Ten, @MoTa, @GhiChu, @GiaCombo, @TrangThai)
              """
            : """
              UPDATE dbo.Combo
              SET KyHieu = @KyHieu, TenCombo = @Ten, MoTa = @MoTa, GhiChuMacDinh = @GhiChu, GiaCombo = @GiaCombo,
                  PhienBan += 1
              OUTPUT INSERTED.MaCombo
              WHERE MaCombo = @Ma AND PhienBan = @PhienBan
              """, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = combo.MaCombo;
        command.Parameters.Add("@KyHieu", SqlDbType.VarChar, 30).Value = combo.KyHieu;
        command.Parameters.Add("@Ten", SqlDbType.NVarChar, 150).Value = combo.TenCombo;
        ThemChu(command, "@MoTa", 300, combo.MoTa);
        ThemChu(command, "@GhiChu", 250, combo.GhiChuMacDinh);
        ThemTien(command, "@GiaCombo", combo.GiaCombo);
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = combo.TrangThai;
        var maCombo = LayMaDaLuu(command, combo.PhienBan, "combo");

        using var xoaChiTiet = new SqlCommand("DELETE dbo.ChiTietCombo WHERE MaCombo = @Ma", connection, transaction);
        xoaChiTiet.Parameters.Add("@Ma", SqlDbType.Int).Value = maCombo;
        xoaChiTiet.ExecuteNonQuery();

        foreach (var chiTiet in combo.ChiTiet)
        {
            using var themChiTiet = new SqlCommand(
                """
                INSERT INTO dbo.ChiTietCombo (MaCombo, MaMonAn, SoLuongMacDinh, GhiChuMacDinh)
                VALUES (@MaCombo, @MaMonAn, @SoLuong, @GhiChu)
                """, connection, transaction);
            themChiTiet.Parameters.Add("@MaCombo", SqlDbType.Int).Value = maCombo;
            themChiTiet.Parameters.Add("@MaMonAn", SqlDbType.Int).Value = chiTiet.MaMonAn;
            themChiTiet.Parameters.Add("@SoLuong", SqlDbType.Int).Value = chiTiet.SoLuong;
            ThemChu(themChiTiet, "@GhiChu", 200, chiTiet.GhiChu);
            themChiTiet.ExecuteNonQuery();
        }

        if (combo.MaCombo != 0 && giaCu != combo.GiaCombo)
            GhiSuaGia(connection, transaction, maNguoi, $"Combo {combo.KyHieu} - {combo.TenCombo}", giaCu, combo.GiaCombo);
        ThayDoiRepository.Ghi(connection, transaction, maNguoi, combo.MaCombo == 0
            ? combo.TrangThai ? $"Combo mới: {combo.TenCombo}" : null
            : DoiGia(combo.TenCombo, giaCu, combo.GiaCombo));
        transaction.Commit();
        return maCombo;
    });

    public void DatConHang(int maMonAn, bool conHang, int maNguoi) =>
        DatCo("UPDATE dbo.MonAn SET ConHang = @GiaTri OUTPUT INSERTED.TenMonAn, DELETED.ConHang WHERE MaMonAn = @Ma",
            maMonAn, conHang, maNguoi, "món", ten => $"{ten} {(conHang ? "đã có lại" : "đã hết")}");

    public void DatTrangThaiDanhMuc(int maDanhMuc, bool trangThai, int maNguoi) =>
        DatCo("UPDATE dbo.DanhMuc SET TrangThai = @GiaTri OUTPUT INSERTED.TenDanhMuc, DELETED.TrangThai WHERE MaDanhMuc = @Ma",
            maDanhMuc, trangThai, maNguoi, "danh mục", ten => $"Nhóm {ten} {BanHayNgung(trangThai)}");

    public void DatTrangThaiMon(int maMonAn, bool trangThai, int maNguoi) =>
        DatCo("UPDATE dbo.MonAn SET TrangThai = @GiaTri OUTPUT INSERTED.TenMonAn, DELETED.TrangThai WHERE MaMonAn = @Ma",
            maMonAn, trangThai, maNguoi, "món", ten => $"{ten} {BanHayNgung(trangThai)}");

    public void DatTrangThaiCombo(int maCombo, bool trangThai, int maNguoi) =>
        DatCo("UPDATE dbo.Combo SET TrangThai = @GiaTri OUTPUT INSERTED.TenCombo, DELETED.TrangThai WHERE MaCombo = @Ma",
            maCombo, trangThai, maNguoi, "combo", ten => $"{ten} {BanHayNgung(trangThai)}");

    private static string BanHayNgung(bool dangBan) => dangBan ? "đã bán lại" : "đã ngừng bán";

    /// <param name="sql">Trả về tên và giá trị cũ của dòng vừa sửa.</param>
    private void DatCo(string sql, int ma, bool giaTri, int maNguoi, string loai, Func<string, string> cauBao) => _dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        var dong = LenhSql.Doc(connection, transaction, sql, r => (Ten: r.GetString(0), Cu: r.GetBoolean(1)), ("@Ma", ma), ("@GiaTri", giaTri));
        if (dong.Count != 1)
            throw new InvalidOperationException($"Không tìm thấy {loai} cần sửa.");
        if (dong[0].Cu != giaTri)
            ThayDoiRepository.Ghi(connection, transaction, maNguoi, cauBao(dong[0].Ten));
        transaction.Commit();
        return true;
    });

    private static string? DoiGia(string ten, decimal? cu, decimal? moi) => cu == moi ? null
        : moi is { } gia ? $"{ten} đổi giá thành {MoTaNhatKy.Tien(gia)}" : $"{ten} tính theo tổng giá lẻ";

    /// <summary>Null khi thêm mới, hoặc combo chưa đặt giá riêng.</summary>
    private static decimal? LayGiaCu(SqlConnection connection, SqlTransaction transaction, string sql, int ma)
    {
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
        return command.ExecuteScalar() as decimal?;
    }

    private static void GhiSuaGia(SqlConnection connection, SqlTransaction transaction, int maNguoi, string doiTuong, decimal? cu, decimal? moi)
    {
        static string Viet(decimal? gia) => gia is { } so ? MoTaNhatKy.Tien(so) : "Theo tổng giá lẻ";
        NhatKyRepository.Ghi(connection, transaction, maNguoi, LoaiNhatKy.SuaGia, doiTuong, Viet(cu), Viet(moi));
    }

    private static List<T> DocDanhSach<T>(SqlConnection connection, string sql, Func<SqlDataReader, T> docDong)
    {
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var danhSach = new List<T>();
        while (reader.Read())
            danhSach.Add(docDong(reader));
        return danhSach;
    }

    /// <summary>Không có dòng nào được ghi nghĩa là phiên bản đang sửa đã cũ: máy khác vừa lưu trước.</summary>
    private static int LayMaDaLuu(SqlCommand command, int phienBan, string loai)
    {
        command.Parameters.Add("@PhienBan", SqlDbType.Int).Value = phienBan;
        return command.ExecuteScalar() is int ma ? ma : throw new XungDotDuLieuException(
            $"Máy khác vừa sửa {loai} này nên chưa lưu, để không ghi đè. Hãy đóng cửa sổ này rồi mở lại để xem bản mới.");
    }

    private static string? DocChu(SqlDataReader reader, int cot) => reader.IsDBNull(cot) ? null : reader.GetString(cot);

    private static void ThemChu(SqlCommand command, string ten, int doDai, string? giaTri) =>
        command.Parameters.Add(ten, SqlDbType.NVarChar, doDai).Value = (object?)giaTri ?? DBNull.Value;

    private static void ThemTien(SqlCommand command, string ten, decimal? giaTri) =>
        command.Parameters.Add(new SqlParameter(ten, SqlDbType.Decimal)
        {
            Precision = 18, Scale = 0, Value = (object?)giaTri ?? DBNull.Value
        });
}
