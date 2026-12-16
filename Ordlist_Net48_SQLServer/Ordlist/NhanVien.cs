using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Ordlist
{
    public class NhanVien
    {
        private Database db;

        public NhanVien()
        {
            db = new Database();
        }

        public bool KiemTraCoNhanVien()
        {
            object obj = db.ExecuteScalar("SELECT COUNT(*) FROM NHANVIEN WHERE TrangThai = 1");
            return obj != null && Convert.ToInt32(obj) > 0;
        }

        public static void TaoHashMatKhau(string matKhau, out string hashBase64, out string saltBase64)
        {
            byte[] saltBytes = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(matKhau, saltBytes, 100000, HashAlgorithmName.SHA256))
            {
                byte[] hashBytes = pbkdf2.GetBytes(32);
                saltBase64 = Convert.ToBase64String(saltBytes);
                hashBase64 = Convert.ToBase64String(hashBytes);
            }
        }

        public static bool KiemTraMatKhau(string matKhau, string hashBase64, string saltBase64)
        {
            byte[] saltBytes = Convert.FromBase64String(saltBase64);
            byte[] storedHash = Convert.FromBase64String(hashBase64);
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(matKhau, saltBytes, 100000, HashAlgorithmName.SHA256))
            {
                byte[] testHash = pbkdf2.GetBytes(32);
                if (testHash.Length != storedHash.Length) return false;
                int diff = 0;
                for (int i = 0; i < testHash.Length; i++)
                {
                    diff |= testHash[i] ^ storedHash[i];
                }
                return diff == 0;
            }
        }

        public void ThemNhanVien(string hoTen, DateTime ngaySinh, string diaChi, string dienThoai, string tenDangNhap, string matKhau, string vaiTro)
        {
            string hash, salt;
            TaoHashMatKhau(matKhau, out hash, out salt);

            string sql = @"INSERT INTO NHANVIEN (HoTenNhanVien, NgaySinh, DiaChi, DienThoai, TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro, TrangThai)
                           VALUES (@ten, @ns, @dc, @dt, @tdn, @hash, @salt, @vt, 1)";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@ten", hoTen.Trim()),
                new SqlParameter("@ns", ngaySinh),
                new SqlParameter("@dc", diaChi == null ? "" : diaChi.Trim()),
                new SqlParameter("@dt", dienThoai == null ? "" : dienThoai.Trim()),
                new SqlParameter("@tdn", tenDangNhap.Trim()),
                new SqlParameter("@hash", hash),
                new SqlParameter("@salt", salt),
                new SqlParameter("@vt", vaiTro)
            };
            db.ExecuteNonQuery(sql, p);
        }

        public DataRow DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT MaNhanVien, HoTenNhanVien, TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro
                           FROM NHANVIEN
                           WHERE TenDangNhap = @tdn AND TrangThai = 1";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@tdn", tenDangNhap.Trim()) };
            DataTable dt = db.Execute(sql, p);
            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            string hash = row["MatKhauHash"].ToString();
            string salt = row["MatKhauSalt"].ToString();
            if (!KiemTraMatKhau(matKhau, hash, salt)) return null;

            return row;
        }

        public DataTable LayDSNhanVien()
        {
            string sql = @"SELECT MaNhanVien, HoTenNhanVien, NgaySinh, DiaChi, DienThoai, TenDangNhap, VaiTro
                           FROM NHANVIEN
                           WHERE TrangThai = 1
                           ORDER BY VaiTro, HoTenNhanVien";
            return db.Execute(sql);
        }

        public void CapNhatNhanVien(int index_nv, string hoTen, DateTime ngaySinh, string diaChi, string dienThoai, string vaiTro, bool isAdmin)
        {
            if (!isAdmin)
                throw new UnauthorizedAccessException("Chỉ tài khoản Admin mới được cập nhật thông tin nhân viên!");

            string sql = @"UPDATE NHANVIEN
                           SET HoTenNhanVien = @ten, NgaySinh = @ns, DiaChi = @dc, DienThoai = @dt, VaiTro = @vt
                           WHERE MaNhanVien = @ma AND TrangThai = 1";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@ma", index_nv),
                new SqlParameter("@ten", hoTen.Trim()),
                new SqlParameter("@ns", ngaySinh),
                new SqlParameter("@dc", diaChi == null ? "" : diaChi.Trim()),
                new SqlParameter("@dt", dienThoai == null ? "" : dienThoai.Trim()),
                new SqlParameter("@vt", vaiTro)
            };
            db.ExecuteNonQuery(sql, p);
        }

        public void DatLaiMatKhau(int index_nv, string matKhauMoi, bool isAdmin)
        {
            if (!isAdmin)
                throw new UnauthorizedAccessException("Chỉ tài khoản Admin mới có quyền cấp lại mật khẩu!");

            string hash, salt;
            TaoHashMatKhau(matKhauMoi, out hash, out salt);

            string sql = "UPDATE NHANVIEN SET MatKhauHash = @hash, MatKhauSalt = @salt WHERE MaNhanVien = @ma AND TrangThai = 1";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@ma", index_nv),
                new SqlParameter("@hash", hash),
                new SqlParameter("@salt", salt)
            };
            db.ExecuteNonQuery(sql, p);
        }

        public bool DoiMatKhauCaNhan(int index_nv, string matKhauCu, string matKhauMoi)
        {
            string sqlCheck = "SELECT MatKhauHash, MatKhauSalt FROM NHANVIEN WHERE MaNhanVien = @ma AND TrangThai = 1";
            SqlParameter[] pCheck = new SqlParameter[] { new SqlParameter("@ma", index_nv) };
            DataTable dt = db.Execute(sqlCheck, pCheck);
            if (dt.Rows.Count == 0) return false;

            string hashCu = dt.Rows[0]["MatKhauHash"].ToString();
            string saltCu = dt.Rows[0]["MatKhauSalt"].ToString();
            if (!KiemTraMatKhau(matKhauCu, hashCu, saltCu)) return false;

            string hashMoi, saltMoi;
            TaoHashMatKhau(matKhauMoi, out hashMoi, out saltMoi);
            string sqlUpd = "UPDATE NHANVIEN SET MatKhauHash = @hash, MatKhauSalt = @salt WHERE MaNhanVien = @ma";
            SqlParameter[] pUpd = new SqlParameter[]
            {
                new SqlParameter("@ma", index_nv),
                new SqlParameter("@hash", hashMoi),
                new SqlParameter("@salt", saltMoi)
            };
            db.ExecuteNonQuery(sqlUpd, pUpd);
            return true;
        }

        public void XoaNhanVien(int index_nv, int maAdminDangNhap, bool isAdmin)
        {
            if (!isAdmin)
                throw new UnauthorizedAccessException("Chỉ tài khoản Admin mới có quyền xóa nhân viên!");
            if (index_nv == maAdminDangNhap)
                throw new InvalidOperationException("Không được phép tự xóa tài khoản Admin đang đăng nhập!");

            string sql = "UPDATE NHANVIEN SET TrangThai = 0 WHERE MaNhanVien = @ma";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_nv) };
            db.ExecuteNonQuery(sql, p);
        }
    }
}
