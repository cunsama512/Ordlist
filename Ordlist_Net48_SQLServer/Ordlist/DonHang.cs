using System;
using System.Data;
using System.Data.SqlClient;

namespace Ordlist
{
    public class DonHang
    {
        private Database db;

        public DonHang()
        {
            db = new Database();
        }

        public bool KiemTraMaGiamGia(string maCode, bool isAdmin, out decimal phanTram, out string loi)
        {
            phanTram = 0m;
            loi = "";
            string code = (maCode == null ? "" : maCode.Trim().ToUpper());
            if (code == "") return true;

            if (code == "GIAM10")
            {
                phanTram = 10m;
                return true;
            }
            if (code == "GIAM20")
            {
                if (!isAdmin)
                {
                    loi = "Mã GIAM20 chỉ dành cho tài khoản Admin!";
                    return false;
                }
                phanTram = 20m;
                return true;
            }
            if (code == "HETHAN")
            {
                loi = "Mã giảm giá đã hết hạn!";
                return false;
            }
            loi = "Mã giảm giá không hợp lệ (hỗ trợ: GIAM10, GIAM20).";
            return false;
        }

        public int LuuDonHang(
            string maCodeDon, string tenKhach, string sdtKhach, string banDiaChi,
            DateTime ngayGiao, int? maThucDonMau, int maNhanVien,
            decimal tamTinh, string maGiamGia, decimal phanTramGiam, decimal tienGiamGia,
            decimal phuPhi, decimal phanTramVAT, decimal tienVAT, decimal tongThanhToan,
            string tinhTrangDon, string ghiChu, DataTable dtChiTiet)
        {
            try
            {
                db.BeginTran();

                string sqlDh = @"INSERT INTO DONHANG (
                                    MaCodeDon, TenKhachHang, DienThoaiKhach, BanHoacDiaChi, NgayLap, NgayGiao,
                                    MaThucDonMau, MaNhanVien, TamTinh, MaGiamGia, PhanTramGiam, TienGiamGia,
                                    PhuPhi, PhanTramVAT, TienVAT, TongThanhToan, TinhTrangDon, GhiChu, TrangThai
                                 ) VALUES (
                                    @code, @kh, @sdt, @ban, GETDATE(), @ngaygiao,
                                    @mau, @nv, @tamtinh, @magg, @ptgg, @tiengg,
                                    @phuphi, @ptvat, @tienvat, @tong, @ttdon, @gc, 1
                                 );
                                 SELECT SCOPE_IDENTITY();";

                SqlParameter[] pDh = new SqlParameter[]
                {
                    new SqlParameter("@code", maCodeDon),
                    new SqlParameter("@kh", tenKhach.Trim()),
                    new SqlParameter("@sdt", sdtKhach == null ? "" : sdtKhach.Trim()),
                    new SqlParameter("@ban", banDiaChi == null ? "" : banDiaChi.Trim()),
                    new SqlParameter("@ngaygiao", ngayGiao),
                    new SqlParameter("@mau", maThucDonMau.HasValue ? (object)maThucDonMau.Value : DBNull.Value),
                    new SqlParameter("@nv", maNhanVien),
                    new SqlParameter("@tamtinh", tamTinh),
                    new SqlParameter("@magg", maGiamGia == null ? "" : maGiamGia.Trim().ToUpper()),
                    new SqlParameter("@ptgg", phanTramGiam),
                    new SqlParameter("@tiengg", tienGiamGia),
                    new SqlParameter("@phuphi", phuPhi),
                    new SqlParameter("@ptvat", phanTramVAT),
                    new SqlParameter("@tienvat", tienVAT),
                    new SqlParameter("@tong", tongThanhToan),
                    new SqlParameter("@ttdon", tinhTrangDon),
                    new SqlParameter("@gc", ghiChu == null ? "" : ghiChu.Trim())
                };

                int maDon = Convert.ToInt32(db.ExecuteScalar(sqlDh, pDh));

                for (int i = 0; i < dtChiTiet.Rows.Count; i++)
                {
                    DataRow r = dtChiTiet.Rows[i];
                    string sqlCt = @"INSERT INTO CHITIETDONHANG (
                                        MaDonHang, MaMonAn, TenMonLuu, DonViTinhLuu, DonGiaLuu, SoLuong, ThanhTien, GhiChuMon
                                     ) VALUES (
                                        @madon, @mamon, @ten, @dvt, @gia, @sl, @tt, @gc
                                     )";
                    SqlParameter[] pCt = new SqlParameter[]
                    {
                        new SqlParameter("@madon", maDon),
                        new SqlParameter("@mamon", Convert.ToInt32(r["MaMonAn"])),
                        new SqlParameter("@ten", r["TenMonLuu"].ToString()),
                        new SqlParameter("@dvt", r["DonViTinhLuu"].ToString()),
                        new SqlParameter("@gia", Convert.ToDecimal(r["DonGiaLuu"])),
                        new SqlParameter("@sl", Convert.ToInt32(r["SoLuong"])),
                        new SqlParameter("@tt", Convert.ToDecimal(r["ThanhTien"])),
                        new SqlParameter("@gc", r["GhiChuMon"].ToString())
                    };
                    db.ExecuteNonQuery(sqlCt, pCt);
                }

                db.Commit();
                return maDon;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public DataTable TimDonHang(DateTime tuNgay, DateTime denNgay, string tuKhoa)
        {
            string sql = @"SELECT d.MaDonHang, d.MaCodeDon, d.TenKhachHang, d.BanHoacDiaChi, d.NgayLap,
                                  d.TamTinh, d.TienGiamGia, d.PhuPhi, d.TienVAT, d.TongThanhToan,
                                  d.TinhTrangDon, d.TrangThai, nv.HoTenNhanVien, d.DienThoaiKhach, d.GhiChu, d.PhanTramVAT, d.MaGiamGia, d.PhanTramGiam
                           FROM DONHANG d
                           INNER JOIN NHANVIEN nv ON d.MaNhanVien = nv.MaNhanVien
                           WHERE d.NgayLap >= @tu AND d.NgayLap < @den
                             AND (@kw = N'' OR d.MaCodeDon LIKE N'%' + @kw + N'%' OR d.TenKhachHang LIKE N'%' + @kw + N'%')
                           ORDER BY d.NgayLap DESC";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@tu", tuNgay.Date),
                new SqlParameter("@den", denNgay.Date.AddDays(1)),
                new SqlParameter("@kw", tuKhoa == null ? "" : tuKhoa.Trim())
            };
            return db.Execute(sql, p);
        }

        public DataTable LayChiTietDon(int index_dh)
        {
            string sql = @"SELECT MaMonAn, TenMonLuu, DonViTinhLuu, DonGiaLuu, SoLuong, ThanhTien, GhiChuMon
                           FROM CHITIETDONHANG
                           WHERE MaDonHang = @ma";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_dh) };
            return db.Execute(sql, p);
        }

        public bool HuyDonHang(int index_dh, bool isAdmin)
        {
            if (!isAdmin)
                throw new UnauthorizedAccessException("Chỉ tài khoản Admin mới có quyền hủy đơn hàng!");

            try
            {
                db.BeginTran();
                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@ma", index_dh) };
                int affected = db.ExecuteNonQuery("UPDATE DONHANG SET TrangThai = 0, TinhTrangDon = N'DaHuy' WHERE MaDonHang = @ma AND TrangThai = 1", p);
                db.Commit();
                return affected > 0;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }
    }
}
