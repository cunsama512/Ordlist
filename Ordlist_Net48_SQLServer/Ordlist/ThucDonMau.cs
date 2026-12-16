using System;
using System.Data;
using System.Data.SqlClient;

namespace Ordlist
{
    public class ThucDonMau
    {
        private Database db;

        public ThucDonMau()
        {
            db = new Database();
        }

        public DataTable LayDSThucDonMau()
        {
            string sql = "SELECT MaThucDonMau, MaCodeMau, TenThucDonMau, MoTa, GhiChuMacDinh FROM THUCDONMAU WHERE TrangThai = 1 ORDER BY TenThucDonMau";
            return db.Execute(sql);
        }

        public DataTable LayChiTietMau(int index_mau)
        {
            string sql = @"SELECT ct.MaMonAn, m.MaCodeMon, m.TenMonAn, m.DonViTinh, m.DonGia, m.TinhTrangMon, ct.SoLuongMacDinh, ct.GhiChuMacDinh
                           FROM CHITIETTHUCDONMAU ct
                           INNER JOIN MONAN m ON ct.MaMonAn = m.MaMonAn
                           WHERE ct.MaThucDonMau = @ma AND m.TrangThai = 1
                           ORDER BY m.MaCodeMon";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_mau) };
            return db.Execute(sql, p);
        }

        public int LuuThucDonMau(int index_mau, string maCode, string tenMau, string moTa, string ghiChu, DataTable dtChiTiet)
        {
            try
            {
                db.BeginTran();
                int maMau = index_mau;

                if (maMau <= 0)
                {
                    string sqlIns = @"INSERT INTO THUCDONMAU (MaCodeMau, TenThucDonMau, MoTa, GhiChuMacDinh, TrangThai)
                                      VALUES (@code, @ten, @mota, @gc, 1);
                                      SELECT SCOPE_IDENTITY();";
                    SqlParameter[] pIns = new SqlParameter[]
                    {
                        new SqlParameter("@code", maCode.Trim().ToUpper()),
                        new SqlParameter("@ten", tenMau.Trim()),
                        new SqlParameter("@mota", moTa == null ? "" : moTa.Trim()),
                        new SqlParameter("@gc", ghiChu == null ? "" : ghiChu.Trim())
                    };
                    maMau = Convert.ToInt32(db.ExecuteScalar(sqlIns, pIns));
                }
                else
                {
                    string sqlUpd = @"UPDATE THUCDONMAU
                                      SET MaCodeMau = @code, TenThucDonMau = @ten, MoTa = @mota, GhiChuMacDinh = @gc
                                      WHERE MaThucDonMau = @ma";
                    SqlParameter[] pUpd = new SqlParameter[]
                    {
                        new SqlParameter("@ma", maMau),
                        new SqlParameter("@code", maCode.Trim().ToUpper()),
                        new SqlParameter("@ten", tenMau.Trim()),
                        new SqlParameter("@mota", moTa == null ? "" : moTa.Trim()),
                        new SqlParameter("@gc", ghiChu == null ? "" : ghiChu.Trim())
                    };
                    db.ExecuteNonQuery(sqlUpd, pUpd);

                    SqlParameter[] pDel = new SqlParameter[] { new SqlParameter("@ma", maMau) };
                    db.ExecuteNonQuery("DELETE FROM CHITIETTHUCDONMAU WHERE MaThucDonMau = @ma", pDel);
                }

                for (int i = 0; i < dtChiTiet.Rows.Count; i++)
                {
                    DataRow r = dtChiTiet.Rows[i];
                    string sqlCt = @"INSERT INTO CHITIETTHUCDONMAU (MaThucDonMau, MaMonAn, SoLuongMacDinh, GhiChuMacDinh)
                                     VALUES (@mau, @mon, @sl, @gc)";
                    SqlParameter[] pCt = new SqlParameter[]
                    {
                        new SqlParameter("@mau", maMau),
                        new SqlParameter("@mon", Convert.ToInt32(r["MaMonAn"])),
                        new SqlParameter("@sl", Convert.ToInt32(r["SoLuongMacDinh"])),
                        new SqlParameter("@gc", r["GhiChuMacDinh"].ToString())
                    };
                    db.ExecuteNonQuery(sqlCt, pCt);
                }

                db.Commit();
                return maMau;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void XoaThucDonMau(int index_mau)
        {
            string sql = "UPDATE THUCDONMAU SET TrangThai = 0 WHERE MaThucDonMau = @ma";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_mau) };
            db.ExecuteNonQuery(sql, p);
        }
    }
}
