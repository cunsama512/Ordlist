using System;
using System.Data;
using System.Data.SqlClient;

namespace Ordlist
{
    public class CaiDatQuan
    {
        private Database db;

        public CaiDatQuan()
        {
            db = new Database();
        }

        public DataRow LayCaiDat()
        {
            DataTable dt = db.Execute("SELECT TOP 1 MaCaiDat, TenQuan, DiaChi, DienThoai, Email, DuongDanLogo, DuongDanMauDocx, VATMacDinh FROM CAIDATQUAN WHERE MaCaiDat = 1");
            if (dt.Rows.Count > 0) return dt.Rows[0];
            return null;
        }

        public void CapNhatCaiDat(string tenQuan, string diaChi, string dienThoai, string email, string duongDanMauDocx, decimal vatMacDinh)
        {
            string sql = @"UPDATE CAIDATQUAN
                           SET TenQuan = @ten, DiaChi = @dc, DienThoai = @dt, Email = @em,
                               DuongDanMauDocx = @mau, VATMacDinh = @vat
                           WHERE MaCaiDat = 1";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@ten", tenQuan.Trim()),
                new SqlParameter("@dc", diaChi.Trim()),
                new SqlParameter("@dt", dienThoai.Trim()),
                new SqlParameter("@em", email == null ? "" : email.Trim()),
                new SqlParameter("@mau", duongDanMauDocx == null ? "" : duongDanMauDocx.Trim()),
                new SqlParameter("@vat", vatMacDinh)
            };
            db.ExecuteNonQuery(sql, p);
        }
    }
}
