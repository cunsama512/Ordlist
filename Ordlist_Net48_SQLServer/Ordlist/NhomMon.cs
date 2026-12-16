using System;
using System.Data;
using System.Data.SqlClient;

namespace Ordlist
{
    public class NhomMon
    {
        private Database db;

        public NhomMon()
        {
            db = new Database();
        }

        public DataTable LayDSNhomMon()
        {
            string sql = "SELECT MaNhomMon, MaCodeNhom, TenNhomMon, ThuTu FROM NHOMMON WHERE TrangThai = 1 ORDER BY ThuTu, TenNhomMon";
            return db.Execute(sql);
        }

        public void ThemNhomMon(string maCode, string tenNhom, int thuTu)
        {
            string sql = "INSERT INTO NHOMMON (MaCodeNhom, TenNhomMon, ThuTu, TrangThai) VALUES (@code, @ten, @thutu, 1)";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@code", maCode.Trim().ToUpper()),
                new SqlParameter("@ten", tenNhom.Trim()),
                new SqlParameter("@thutu", thuTu)
            };
            db.ExecuteNonQuery(sql, p);
        }

        public void CapNhatNhomMon(int index_nhom, string maCode, string tenNhom, int thuTu)
        {
            string sql = "UPDATE NHOMMON SET MaCodeNhom = @code, TenNhomMon = @ten, ThuTu = @thutu WHERE MaNhomMon = @ma";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@ma", index_nhom),
                new SqlParameter("@code", maCode.Trim().ToUpper()),
                new SqlParameter("@ten", tenNhom.Trim()),
                new SqlParameter("@thutu", thuTu)
            };
            db.ExecuteNonQuery(sql, p);
        }

        public int DemMonTrongNhom(int index_nhom)
        {
            string sql = "SELECT COUNT(*) FROM MONAN WHERE MaNhomMon = @ma AND TrangThai = 1";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_nhom) };
            object obj = db.ExecuteScalar(sql, p);
            return obj == null ? 0 : Convert.ToInt32(obj);
        }

        public void XoaNhomMon(int index_nhom)
        {
            string sql = "UPDATE NHOMMON SET TrangThai = 0 WHERE MaNhomMon = @ma";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_nhom) };
            db.ExecuteNonQuery(sql, p);
        }
    }
}
