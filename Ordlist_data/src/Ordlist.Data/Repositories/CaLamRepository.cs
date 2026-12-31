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
                   COUNT(*) OVER () AS TongSo, SUM(TongTien) OVER () AS TongCong,
                   TrangThaiGiao, SUM(CASE WHEN TrangThaiGiao = 1 THEN 1 ELSE 0 END) OVER () AS SoDangGiao
            FROM dbo.DonHang WHERE TrangThai = 1
            ORDER BY CASE WHEN NgayDat < CAST(GETDATE() AS DATE) THEN 0 ELSE 1 END, NgayDat DESC, MaDonHang DESC
            """, connection);
        command.Parameters.Add("@ToiDa", SqlDbType.Int).Value = toiDa;
        using var reader = command.ExecuteReader();
        var (soDon, tong, dangGiao) = (0, 0m, 0);
        var ds = BaoCaoRepository.DocHet(reader, r =>
        {
            (soDon, tong, dangGiao) = (r.GetInt32(5), r.GetDecimal(6), r.GetInt32(8));
            return new DonNhapGon(r.GetString(0), r.GetDateTime(1), Enum.Parse<LoaiDon>(r.GetString(2)),
                r.IsDBNull(3) ? null : r.GetString(3), r.GetDecimal(4), r.GetInt32(7) == (int)TrangThaiGiao.DangGiao);
        });
        return new DonChuaThu(soDon, tong, ds, dangGiao);
    });

    public bool MoCa(int maThuNgan, decimal tienDauCa) => _dbHelper.ThucThi(connection =>
    {
        // Thêm ca trước rồi mới xem tài khoản, để Chủ quán khóa đúng lúc này thì một trong hai bên phải chờ bên kia.
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(
            """
            INSERT INTO dbo.CaLam (MaThuNgan, TienDauCa) VALUES (@MaThuNgan, @TienDauCa);
            SELECT COUNT(*) FROM dbo.NguoiDung WHERE MaNguoiDung = @MaThuNgan AND TrangThai = 1 AND VaiTro = N'Thu ngân';
            """, connection, transaction);
        command.Parameters.Add("@MaThuNgan", SqlDbType.Int).Value = maThuNgan;
        ThemTien(command, "@TienDauCa", tienDauCa);
        try
        {
            if ((int)command.ExecuteScalar() != 1)
                return false; // Vừa bị khóa hoặc đổi vai trò: ca vừa thêm được hoàn tác.
            transaction.Commit();
            return true;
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
            var (ketQua, duKien) = GoiChotCa(connection, transaction, maCa, maThuNgan, tienDem, lyDoLech);
            if (ketQua == KetQuaChotCa.ThanhCong && tienDem != duKien)
                NhatKyRepository.Ghi(connection, transaction, maThuNgan, LoaiNhatKy.LechTienCa,
                    MoTaLech(tienDem, duKien),
                    $"Phải có {MoTaNhatKy.Tien(duKien)}", $"Đếm được {MoTaNhatKy.Tien(tienDem)}", lyDoLech);
            transaction.Commit();
            return (ketQua, duKien);
        });

    public (KetQuaChotCa KetQua, decimal TienDuKien) ChotCaThayVaKhoa(CaLam ca, decimal tienDem, decimal tienDuKienDaXem, string lyDo, int maChuQuan) =>
        _dbHelper.ThucThi(connection =>
        {
            // Thoát ra mà chưa Commit thì cả việc chốt ca lẫn khóa tài khoản đều được hoàn tác.
            using var transaction = connection.BeginTransaction();
            var (ketQua, duKien) = GoiChotCa(connection, transaction, ca.MaCa, ca.MaThuNgan, tienDem, lyDo);
            if (ketQua != KetQuaChotCa.ThanhCong)
                return (ketQua, duKien);
            if (duKien != tienDuKienDaXem)
                return (KetQuaChotCa.SoLieuDaDoi, duKien);
            NhatKyRepository.Ghi(connection, transaction, maChuQuan, LoaiNhatKy.ChotCaThay,
                $"Ca của {ca.TenThuNgan} mở lúc {ca.MoLuc:HH':'mm dd'/'MM'/'yyyy}. {(tienDem == duKien ? "Két khớp" : MoTaLech(tienDem, duKien))}",
                $"Phải có {MoTaNhatKy.Tien(duKien)}", $"Đếm được {MoTaNhatKy.Tien(tienDem)}", lyDo);
            if (NguoiDungRepository.DatTrangThai(connection, transaction, ca.MaThuNgan, false, maChuQuan) != KetQuaLuu.ThanhCong)
                return (KetQuaChotCa.CaDaDong, duKien);
            transaction.Commit();
            return (ketQua, duKien);
        });

    private static (KetQuaChotCa KetQua, decimal TienDuKien) GoiChotCa(
        SqlConnection connection, SqlTransaction transaction, int maCa, int maThuNgan, decimal tienDem, string lyDoLech)
    {
        using var command = BaoCaoRepository.TaoLenh(connection, "dbo.ChotCa");
        command.Transaction = transaction;
        command.Parameters.Add("@MaCa", SqlDbType.Int).Value = maCa;
        command.Parameters.Add("@MaThuNgan", SqlDbType.Int).Value = maThuNgan;
        ThemTien(command, "@TienDem", tienDem);
        command.Parameters.Add("@LyDoLech", SqlDbType.NVarChar, 300).Value = lyDoLech;
        using var reader = command.ExecuteReader();
        reader.Read();
        return ((KetQuaChotCa)reader.GetInt32(0), reader.GetDecimal(1));
    }

    private static string MoTaLech(decimal tienDem, decimal duKien) =>
        $"Két {(tienDem > duKien ? "thừa" : "thiếu")} {MoTaNhatKy.Tien(Math.Abs(tienDem - duKien))}";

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
