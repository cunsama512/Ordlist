using System;
using System.Data;
using System.Data.SqlClient;

namespace Ordlist
{
    public class MonAn
    {
        private Database db;

        public MonAn()
        {
            db = new Database();
        }

        public DataTable LayDSMonAn()
        {
            string sql = @"SELECT m.MaMonAn, m.MaCodeMon, m.TenMonAn, n.TenNhomMon, m.DonViTinh, m.DonGia, m.TinhTrangMon, m.MaNhomMon
                           FROM MONAN m
                           INNER JOIN NHOMMON n ON m.MaNhomMon = n.MaNhomMon
                           WHERE m.TrangThai = 1
                           ORDER BY n.ThuTu, m.MaCodeMon";
            return db.Execute(sql);
        }

        public DataTable TimMonAn(string tukhoa, int index_nhom)
        {
            string sql = @"SELECT m.MaMonAn, m.MaCodeMon, m.TenMonAn, n.TenNhomMon, m.DonViTinh, m.DonGia, m.TinhTrangMon, m.MaNhomMon
                           FROM MONAN m
                           INNER JOIN NHOMMON n ON m.MaNhomMon = n.MaNhomMon
                           WHERE m.TrangThai = 1
                             AND (@kw = N'' OR m.MaCodeMon LIKE N'%' + @kw + N'%' OR m.TenMonAn LIKE N'%' + @kw + N'%')
                             AND (@nhom = 0 OR m.MaNhomMon = @nhom)
                           ORDER BY n.ThuTu, m.MaCodeMon";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@kw", tukhoa == null ? "" : tukhoa.Trim()),
                new SqlParameter("@nhom", index_nhom)
            };
            return db.Execute(sql, p);
        }

        public DataTable LayDSNhomMon()
        {
            string sql = "SELECT MaNhomMon, TenNhomMon FROM NHOMMON WHERE TrangThai = 1 ORDER BY ThuTu, TenNhomMon";
            return db.Execute(sql);
        }

        public void ThemMonAn(string maCode, string tenMon, int index_nhom, string dvt, decimal donGia, string tinhTrang)
        {
            string sql = @"INSERT INTO MONAN (MaCodeMon, TenMonAn, MaNhomMon, DonViTinh, DonGia, TinhTrangMon, TrangThai)
                           VALUES (@code, @ten, @nhom, @dvt, @gia, @tt, 1)";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@code", maCode.Trim().ToUpper()),
                new SqlParameter("@ten", tenMon.Trim()),
                new SqlParameter("@nhom", index_nhom),
                new SqlParameter("@dvt", dvt.Trim()),
                new SqlParameter("@gia", donGia),
                new SqlParameter("@tt", tinhTrang)
            };
            db.ExecuteNonQuery(sql, p);
        }

        public void CapNhatMonAn(int index_mon, string maCode, string tenMon, int index_nhom, string dvt, decimal donGia, string tinhTrang)
        {
            string sql = @"UPDATE MONAN
                           SET MaCodeMon = @code, TenMonAn = @ten, MaNhomMon = @nhom,
                               DonViTinh = @dvt, DonGia = @gia, TinhTrangMon = @tt
                           WHERE MaMonAn = @ma";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@ma", index_mon),
                new SqlParameter("@code", maCode.Trim().ToUpper()),
                new SqlParameter("@ten", tenMon.Trim()),
                new SqlParameter("@nhom", index_nhom),
                new SqlParameter("@dvt", dvt.Trim()),
                new SqlParameter("@gia", donGia),
                new SqlParameter("@tt", tinhTrang)
            };
            db.ExecuteNonQuery(sql, p);
        }

        public void XoaMonAn(int index_mon)
        {
            string sql = "UPDATE MONAN SET TrangThai = 0 WHERE MaMonAn = @ma";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_mon) };
            db.ExecuteNonQuery(sql, p);
        }
    }
}
