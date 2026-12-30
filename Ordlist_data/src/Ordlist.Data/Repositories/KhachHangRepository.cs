using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class KhachHangRepository(DbHelper dbHelper) : IKhachHangRepository
{
    private const string CauChon = "SELECT MaKhachHang, HoTenKhachHang, DienThoai, DiaChi, TrangThai, PhienBan FROM dbo.KhachHang";

    // Bảng không có ràng buộc duy nhất cho số điện thoại, nên kiểm tra ngay trong câu ghi và giữ khóa
    // để hai máy cùng thêm một số không tạo ra hai khách.
    private const string SoChuCo =
        """
        NOT EXISTS (SELECT 1 FROM dbo.KhachHang AS k WITH (UPDLOCK, HOLDLOCK)
                    WHERE k.DienThoai = @DienThoai AND k.MaKhachHang <> @Ma)
        """;

    public IReadOnlyList<KhachHang> LayTatCa() => dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(CauChon + " ORDER BY HoTenKhachHang, MaKhachHang", connection);
        return DocDanhSach(command);
    });

    public KhachHang? LayTheoDienThoai(string dienThoai) => dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            CauChon + " WHERE DienThoai = @DienThoai ORDER BY TrangThai DESC, MaKhachHang DESC", connection);
        command.Parameters.Add("@DienThoai", SqlDbType.VarChar, 15).Value = dienThoai;
        return DocDanhSach(command).FirstOrDefault();
    });

    public KetQuaGhi Them(KhachHang khachHang) => dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            $"""
            INSERT INTO dbo.KhachHang (HoTenKhachHang, DienThoai, DiaChi, TrangThai)
            OUTPUT inserted.MaKhachHang
            SELECT @HoTen, @DienThoai, @DiaChi, @TrangThai WHERE {SoChuCo}
            """, connection);
        ThemThamSo(command, khachHang);
        if (command.ExecuteScalar() is not int ma)
            return KetQuaGhi.BiTrung;
        khachHang.MaKhachHang = ma;
        return KetQuaGhi.ThanhCong;
    });

    public KetQuaGhi Sua(KhachHang khachHang) => dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            $"""
            UPDATE dbo.KhachHang
            SET HoTenKhachHang = @HoTen, DienThoai = @DienThoai, DiaChi = @DiaChi, TrangThai = @TrangThai
            WHERE MaKhachHang = @Ma AND PhienBan = @PhienBan AND {SoChuCo};
            SELECT @@ROWCOUNT, (SELECT COUNT(*) FROM dbo.KhachHang WHERE MaKhachHang = @Ma AND PhienBan = @PhienBan);
            """, connection);
        ThemThamSo(command, khachHang);
        command.Parameters.Add("@PhienBan", SqlDbType.Binary, 8).Value = khachHang.PhienBan;

        using var reader = command.ExecuteReader();
        reader.Read();
        if (reader.GetInt32(0) == 1)
            return KetQuaGhi.ThanhCong;
        // Không sửa được mà phiên bản vẫn đúng thì lý do còn lại là trùng số điện thoại.
        return reader.GetInt32(1) == 1 ? KetQuaGhi.BiTrung : KetQuaGhi.NguoiKhacDaSua;
    });

    public LichSuMua LayLichSuMua(KhachHang khachHang, int soDonToiDa) => dbHelper.ThucThi(connection =>
    {
        // TrangThai = 2 là đã thanh toán, nên bỏ đơn nháp và đơn hủy. Lấy số tiền thật sự đã thu, gồm cả làm tròn tiền mặt.
        const string cuaKhach =
            "d.TrangThai = 2 AND (d.MaKhachHang = @Ma OR (d.MaKhachHang IS NULL AND d.SoDienThoai = @DienThoai))";
        using var command = new SqlCommand(
            $"""
            SELECT COUNT(*), COALESCE(SUM(t.SoTienCanThu), 0) FROM dbo.DonHang AS d
            JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang WHERE {cuaKhach};

            SELECT TOP (@ToiDa) d.MaDonHang, d.SoDon, d.NgayDat, d.LoaiDon, t.SoTienCanThu
            FROM dbo.DonHang AS d JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang WHERE {cuaKhach}
            ORDER BY d.NgayDat DESC, d.MaDonHang DESC;

            SELECT c.MaDonHang, c.TenMonAn, c.DonViTinh, c.SoLuong, c.ThanhTien
            FROM dbo.ChiTietDonHang AS c
            WHERE c.MaDonHang IN (SELECT TOP (@ToiDa) d.MaDonHang FROM dbo.DonHang AS d WHERE {cuaKhach}
                                  ORDER BY d.NgayDat DESC, d.MaDonHang DESC)
            ORDER BY c.MaChiTiet;
            """, connection);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = khachHang.MaKhachHang;
        command.Parameters.Add("@DienThoai", SqlDbType.VarChar, 15).Value = khachHang.DienThoai;
        command.Parameters.Add("@ToiDa", SqlDbType.Int).Value = soDonToiDa;

        using var reader = command.ExecuteReader();
        reader.Read();
        var (soDon, tongChi) = (reader.GetInt32(0), reader.GetDecimal(1));

        reader.NextResult();
        var don = new List<DonDaMua>();
        var monTheoDon = new Dictionary<int, List<MonDaMua>>();
        while (reader.Read())
        {
            var mon = monTheoDon[reader.GetInt32(0)] = [];
            don.Add(new DonDaMua(reader.GetString(1), reader.GetDateTime(2), reader.GetString(3), reader.GetDecimal(4), mon));
        }

        reader.NextResult();
        while (reader.Read())
        {
            if (monTheoDon.TryGetValue(reader.GetInt32(0), out var mon))
                mon.Add(new MonDaMua(reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetDecimal(4)));
        }
        return new LichSuMua(soDon, tongChi, don);
    });

    public void DatTrangThai(int maKhachHang, bool dangHien) => dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            "UPDATE dbo.KhachHang SET TrangThai = @TrangThai WHERE MaKhachHang = @Ma", connection);
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = dangHien;
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = maKhachHang;
        return command.ExecuteNonQuery();
    });

    private static void ThemThamSo(SqlCommand command, KhachHang k)
    {
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = k.MaKhachHang;
        command.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = k.HoTen;
        command.Parameters.Add("@DienThoai", SqlDbType.VarChar, 15).Value = k.DienThoai;
        command.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 250).Value = k.DiaChi.Length == 0 ? DBNull.Value : k.DiaChi;
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = k.TrangThai;
    }

    private static List<KhachHang> DocDanhSach(SqlCommand command)
    {
        using var reader = command.ExecuteReader();
        var danhSach = new List<KhachHang>();
        while (reader.Read())
        {
            danhSach.Add(new KhachHang
            {
                MaKhachHang = reader.GetInt32(0),
                HoTen = reader.GetString(1),
                DienThoai = reader.GetString(2),
                DiaChi = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                TrangThai = reader.GetBoolean(4),
                PhienBan = reader.GetSqlBinary(5).Value
            });
        }
        return danhSach;
    }
}
