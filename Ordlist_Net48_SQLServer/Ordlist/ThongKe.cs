using System;
using System.Data;
using System.Data.SqlClient;

namespace Ordlist
{
    /// <summary>
    /// Lớp nghiệp vụ Báo cáo Thống kê doanh thu (chỉ tính các đơn TrangThai = 1).
    /// </summary>
    public class ThongKe
    {
        private Database db;

        public ThongKe()
        {
            db = new Database();
        }

        public DataTable LayTongQuanDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT COUNT(*) AS SoDon,
                                  ISNULL(SUM(TongThanhToan), 0) AS TongDoanhThu
                           FROM DONHANG
                           WHERE TrangThai = 1
                             AND NgayLap >= @tu AND NgayLap < @den";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@tu", tuNgay.Date),
                new SqlParameter("@den", denNgay.Date.AddDays(1))
            };
            return db.Execute(sql, p);
        }

        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT CAST(NgayLap AS DATE) AS Ngay,
                                  SUM(TongThanhToan) AS DoanhThu
                           FROM DONHANG
                           WHERE TrangThai = 1
                             AND NgayLap >= @tu AND NgayLap < @den
                           GROUP BY CAST(NgayLap AS DATE)
                           ORDER BY Ngay";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@tu", tuNgay.Date),
                new SqlParameter("@den", denNgay.Date.AddDays(1))
            };
            return db.Execute(sql, p);
        }

        public DataTable LayTop10MonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT TOP 10 ct.MaMonAn, ct.TenMonLuu,
                                  SUM(ct.SoLuong) AS TongSoLuong,
                                  SUM(ct.ThanhTien) AS TongTien
                           FROM CHITIETDONHANG ct
                           INNER JOIN DONHANG d ON ct.MaDonHang = d.MaDonHang
                           WHERE d.TrangThai = 1
                             AND d.NgayLap >= @tu AND d.NgayLap < @den
                           GROUP BY ct.MaMonAn, ct.TenMonLuu
                           ORDER BY TongSoLuong DESC, TongTien DESC";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@tu", tuNgay.Date),
                new SqlParameter("@den", denNgay.Date.AddDays(1))
            };
            return db.Execute(sql, p);
        }

        public DataTable LayDSMonHetHang()
        {
            string sql = @"SELECT m.MaCodeMon, m.TenMonAn, n.TenNhomMon, m.DonGia
                           FROM MONAN m
                           INNER JOIN NHOMMON n ON m.MaNhomMon = n.MaNhomMon
                           WHERE m.TrangThai = 1 AND m.TinhTrangMon = N'Het'
                           ORDER BY m.MaCodeMon";
            return db.Execute(sql);
        }
    }
}
