using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class CaLamRepository : ICaLamRepository
{
    private const int TrungKhoa = 2601;

    private readonly DbHelper _dbHelper;

    public CaLamRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public IReadOnlyList<CaLam> LayCaCuaNguoi(int maThuNgan, int soCa) => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            "SELECT TOP (@SoCa) * FROM dbo.vw_CaLam WHERE MaThuNgan = @MaThuNgan ORDER BY MoLuc DESC, MaCa DESC", connection);
        command.Parameters.Add("@SoCa", SqlDbType.Int).Value = soCa;
        command.Parameters.Add("@MaThuNgan", SqlDbType.Int).Value = maThuNgan;
        return DocCa(command);
    });

    public IReadOnlyList<CaLam> LayTheoNgay(DateOnly tuNgay, DateOnly denNgay) => _dbHelper.ThucThi(connection =>
    {
        using var command = BaoCaoRepository.TaoLenh(connection, "dbo.BaoCaoCaLam", tuNgay, denNgay);
        return DocCa(command);
    });

    public ThuNgoaiCa LayThuNgoaiCa(DateOnly tuNgay, DateOnly denNgay, int? maNguoiThu = null) =>
        _dbHelper.ThucThi(connection => DocNgoaiCa(connection, tuNgay, denNgay, maNguoiThu));

    public ThuNgoaiCa LayThuNgoaiCaHomNay(int maNguoiThu) => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand("SELECT CAST(GETDATE() AS DATE)", connection);
        var homNay = DateOnly.FromDateTime((DateTime)command.ExecuteScalar());
        return DocNgoaiCa(connection, homNay, homNay, maNguoiThu);
    });

    public DonChuaThu LayDonChuaThu(int toiDa) => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            """
            SELECT TOP (@ToiDa) SoDon, NgayDat, LoaiDon, BanHoacDiaChi, TongTien,
                   COUNT(*) OVER () AS TongSo, SUM(TongTien) OVER () AS TongCong
            FROM dbo.DonHang WHERE TrangThai = 1
            ORDER BY CASE WHEN NgayDat < CAST(GETDATE() AS DATE) THEN 0 ELSE 1 END, NgayDat DESC, MaDonHang DESC
            """, connection);
        command.Parameters.Add("@ToiDa", SqlDbType.Int).Value = toiDa;
        using var reader = command.ExecuteReader();
        var (soDon, tong) = (0, 0m);
        var ds = BaoCaoRepository.DocHet(reader, r =>
        {
            (soDon, tong) = (r.GetInt32(5), r.GetDecimal(6));
            return new DonNhapGon(r.GetString(0), r.GetDateTime(1), Enum.Parse<LoaiDon>(r.GetString(2)),
                r.IsDBNull(3) ? null : r.GetString(3), r.GetDecimal(4));
        });
        return new DonChuaThu(soDon, tong, ds);
    });

    public bool MoCa(int maThuNgan, decimal tienDauCa) => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(
            "INSERT INTO dbo.CaLam (MaThuNgan, TienDauCa) VALUES (@MaThuNgan, @TienDauCa)", connection);
        command.Parameters.Add("@MaThuNgan", SqlDbType.Int).Value = maThuNgan;
        ThemTien(command, "@TienDauCa", tienDauCa);
        try
        {
            return command.ExecuteNonQuery() == 1;
        }
        catch (SqlException ex) when (ex.Number == TrungKhoa)
        {
            return false; // Chỉ mục UQ_CaLam_DangMo: người này đã có ca đang mở, có thể từ máy khác.
        }
    });

    public (KetQuaChotCa KetQua, decimal TienDuKien) ChotCa(int maCa, int maThuNgan, decimal tienDem, string lyDoLech) =>
        _dbHelper.ThucThi(connection =>
        {
            // Thủ tục có giao dịch riêng; đặt trong giao dịch này để ca và dòng nhật ký cùng được lưu.
            using var transaction = connection.BeginTransaction();
            using var command = BaoCaoRepository.TaoLenh(connection, "dbo.ChotCa");
            command.Transaction = transaction;
            command.Parameters.Add("@MaCa", SqlDbType.Int).Value = maCa;
            command.Parameters.Add("@MaThuNgan", SqlDbType.Int).Value = maThuNgan;
            ThemTien(command, "@TienDem", tienDem);
            command.Parameters.Add("@LyDoLech", SqlDbType.NVarChar, 300).Value = lyDoLech;
            KetQuaChotCa ketQua;
            decimal duKien;
            using (var reader = command.ExecuteReader())
            {
                reader.Read();
                (ketQua, duKien) = ((KetQuaChotCa)reader.GetInt32(0), reader.GetDecimal(1));
            }
            if (ketQua == KetQuaChotCa.ThanhCong && tienDem != duKien)
                NhatKyRepository.Ghi(connection, transaction, maThuNgan, LoaiNhatKy.LechTienCa,
                    $"Két {(tienDem > duKien ? "thừa" : "thiếu")} {MoTaNhatKy.Tien(Math.Abs(tienDem - duKien))}",
                    $"Phải có {MoTaNhatKy.Tien(duKien)}", $"Đếm được {MoTaNhatKy.Tien(tienDem)}", lyDoLech);
            transaction.Commit();
            return (ketQua, duKien);
        });

    private static void ThemTien(SqlCommand command, string ten, decimal giaTri) =>
        command.Parameters.Add(new SqlParameter(ten, SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = giaTri });

    private static ThuNgoaiCa DocNgoaiCa(SqlConnection connection, DateOnly tuNgay, DateOnly denNgay, int? maNguoiThu)
    {
        using var command = BaoCaoRepository.TaoLenh(connection, "dbo.BaoCaoThuNgoaiCa", tuNgay, denNgay);
        command.Parameters.Add("@MaNguoiThu", SqlDbType.Int).Value = (object?)maNguoiThu ?? DBNull.Value;
        using var reader = command.ExecuteReader();
        reader.Read();
        return new ThuNgoaiCa(reader.GetInt32(0), reader.GetDecimal(1), reader.GetDecimal(2));
    }

    private static List<CaLam> DocCa(SqlCommand command)
    {
        using var reader = command.ExecuteReader();
        int Cot(string ten) => reader.GetOrdinal(ten);
        decimal Tien(string ten) => reader.GetDecimal(Cot(ten));
        decimal? TienHoacNull(string ten) => reader.IsDBNull(Cot(ten)) ? null : Tien(ten);
        return BaoCaoRepository.DocHet(reader, r => new CaLam(
            r.GetInt32(Cot("MaCa")), r.GetInt32(Cot("MaThuNgan")), r.GetString(Cot("TenThuNgan")),
            r.GetDateTime(Cot("MoLuc")), r.IsDBNull(Cot("DongLuc")) ? null : r.GetDateTime(Cot("DongLuc")),
            Tien("TienDauCa"), r.GetInt32(Cot("SoDon")), Tien("DoanhThu"), Tien("ChuyenKhoan"), Tien("The"),
            Tien("TienMatThu"), Tien("TienMatHoan"), Tien("TienDuKien"), TienHoacNull("TienDem"), TienHoacNull("ChenhLech"),
            r.GetString(Cot("LyDoLech"))));
    }
}
