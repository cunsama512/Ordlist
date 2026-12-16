using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmLenDon : Form
    {
        private MonAn ma = new MonAn();
        private ThucDonMau tdm = new ThucDonMau();
        private DonHang dh = new DonHang();
        private CaiDatQuan cd = new CaiDatQuan();

        private DataTable dtGioHang;
        private DataTable dtMonAn;
        private int? maMauDaChon = null;
        private decimal phanTramGiam = 0m;
        private decimal tamTinh = 0m;
        private decimal tienGiam = 0m;
        private decimal tienVAT = 0m;
        private decimal tongCong = 0m;

        public frmLenDon()
        {
            InitializeComponent();
            KhoiTaoGioHang();
        }

        private void KhoiTaoGioHang()
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaMonAn", typeof(int));
            dtGioHang.Columns.Add("TenMonLuu", typeof(string));
            dtGioHang.Columns.Add("DonViTinhLuu", typeof(string));
            dtGioHang.Columns.Add("DonGiaLuu", typeof(decimal));
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
            dtGioHang.Columns.Add("GhiChuMon", typeof(string));
        }

        private void frmLenDon_Load(object sender, EventArgs e)
        {
            btnLamMoi.Enabled = (frmMDI.VaiTro == "Admin");
            try
            {
                DataRow rCd = cd.LayCaiDat();
                if (rCd != null) nudVAT.Value = Convert.ToDecimal(rCd["VATMacDinh"]);

                DataTable dtMau = tdm.LayDSThucDonMau();
                cboThucDonMau.DataSource = dtMau;
                cboThucDonMau.DisplayMember = "TenThucDonMau";
                cboThucDonMau.ValueMember = "MaThucDonMau";

                dtMonAn = ma.LayDSMonAn();
                cboMonAn.DataSource = dtMonAn;
                cboMonAn.DisplayMember = "TenMonAn";
                cboMonAn.ValueMember = "MaMonAn";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu:\n" + ex.Message, "Lỗi SQL");
            }
            TinhLaiTongTien();
        }

        private void ThemVaoGio(int maMon, string tenMon, string dvt, decimal donGia, int soLuong, string ghiChu)
        {
            for (int i = 0; i < dtGioHang.Rows.Count; i++)
            {
                if (Convert.ToInt32(dtGioHang.Rows[i]["MaMonAn"]) == maMon)
                {
                    int slMoi = Convert.ToInt32(dtGioHang.Rows[i]["SoLuong"]) + soLuong;
                    dtGioHang.Rows[i]["SoLuong"] = slMoi;
                    dtGioHang.Rows[i]["ThanhTien"] = slMoi * donGia;
                    if (!string.IsNullOrEmpty(ghiChu)) dtGioHang.Rows[i]["GhiChuMon"] = ghiChu;
                    HienthiGioHang();
                    return;
                }
            }
            dtGioHang.Rows.Add(maMon, tenMon, dvt, donGia, soLuong, soLuong * donGia, ghiChu);
            HienthiGioHang();
        }

        private void HienthiGioHang()
        {
            lsvChiTiet.Items.Clear();
            for (int i = 0; i < dtGioHang.Rows.Count; i++)
            {
                DataRow r = dtGioHang.Rows[i];
                ListViewItem it = lsvChiTiet.Items.Add(r["MaMonAn"].ToString());
                it.SubItems.Add(r["TenMonLuu"].ToString());
                it.SubItems.Add(r["DonViTinhLuu"].ToString());
                it.SubItems.Add(r["SoLuong"].ToString());
                it.SubItems.Add(string.Format("{0:N0}", Convert.ToDecimal(r["DonGiaLuu"])));
                it.SubItems.Add(string.Format("{0:N0}", Convert.ToDecimal(r["ThanhTien"])));
                it.SubItems.Add(r["GhiChuMon"].ToString());
            }
            TinhLaiTongTien();
        }

        private void TinhLaiTongTien()
        {
            tamTinh = 0m;
            for (int i = 0; i < dtGioHang.Rows.Count; i++)
            {
                tamTinh += Convert.ToDecimal(dtGioHang.Rows[i]["ThanhTien"]);
            }
            tienGiam = Math.Round(tamTinh * (phanTramGiam / 100m), 0, MidpointRounding.AwayFromZero);
            decimal sauGiam = tamTinh - tienGiam + nudPhuPhi.Value;
            if (sauGiam < 0) sauGiam = 0;
            tienVAT = Math.Round(sauGiam * (nudVAT.Value / 100m), 0, MidpointRounding.AwayFromZero);
            tongCong = sauGiam + tienVAT;

            lblTamTinh.Text = "Tạm tính: " + string.Format("{0:N0} đ", tamTinh);
            lblTienGiam.Text = "Giảm giá (" + phanTramGiam.ToString("0.##") + "%): -" + string.Format("{0:N0} đ", tienGiam);
            lblTienVAT.Text = "Thuế VAT (" + nudVAT.Value.ToString("0.##") + "%): " + string.Format("{0:N0} đ", tienVAT);
            lblTongCong.Text = "TỔNG CỘNG: " + string.Format("{0:N0} đ", tongCong);
        }

        private void btnNapMau_Click(object sender, EventArgs e)
        {
            if (cboThucDonMau.SelectedValue == null) return;
            try
            {
                int idMau = Convert.ToInt32(cboThucDonMau.SelectedValue);
                maMauDaChon = idMau;
                DataTable dtCt = tdm.LayChiTietMau(idMau);
                string canhBaoHet = "";

                for (int i = 0; i < dtCt.Rows.Count; i++)
                {
                    DataRow r = dtCt.Rows[i];
                    if (r["TinhTrangMon"].ToString() == "Het")
                    {
                        canhBaoHet += "- " + r["TenMonAn"].ToString() + "\n";
                        continue;
                    }
                    ThemVaoGio(
                        Convert.ToInt32(r["MaMonAn"]),
                        r["TenMonAn"].ToString(),
                        r["DonViTinh"].ToString(),
                        Convert.ToDecimal(r["DonGia"]),
                        Convert.ToInt32(r["SoLuongMacDinh"]),
                        r["GhiChuMacDinh"].ToString()
                    );
                }
                if (canhBaoHet != "")
                {
                    MessageBox.Show("Các món sau đang HẾT HÀNG và đã bỏ qua:\n" + canhBaoHet, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp thực đơn mẫu:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (cboMonAn.SelectedIndex < 0 || dtMonAn == null) return;
            DataRow r = dtMonAn.Rows[cboMonAn.SelectedIndex];
            if (r["TinhTrangMon"].ToString() == "Het")
            {
                MessageBox.Show("Món '" + r["TenMonAn"].ToString() + "' hiện đang HẾT HÀNG! Không thể chọn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ThemVaoGio(
                Convert.ToInt32(r["MaMonAn"]),
                r["TenMonAn"].ToString(),
                r["DonViTinh"].ToString(),
                Convert.ToDecimal(r["DonGia"]),
                (int)nudSoLuong.Value,
                txtGhiChuMon.Text.Trim()
            );
            txtGhiChuMon.Text = "";
            nudSoLuong.Value = 1;
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (lsvChiTiet.SelectedIndices.Count == 0) return;
            dtGioHang.Rows.RemoveAt(lsvChiTiet.SelectedIndices[0]);
            HienthiGioHang();
        }

        private void btnApMa_Click(object sender, EventArgs e)
        {
            decimal pt;
            string loi;
            if (!dh.KiemTraMaGiamGia(txtMaGiamGia.Text, frmMDI.VaiTro == "Admin", out pt, out loi))
            {
                MessageBox.Show(loi, "Mã giảm giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            phanTramGiam = pt;
            TinhLaiTongTien();
        }

        private void TinhTien_Changed(object sender, EventArgs e) { TinhLaiTongTien(); }

        private string LuuDonVaoDB(string tinhTrangDon)
        {
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Thông báo");
                txtKhachHang.Focus();
                return null;
            }
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Đơn hàng chưa có món ăn nào!", "Thông báo");
                return null;
            }
            decimal pt;
            string loi;
            if (!dh.KiemTraMaGiamGia(txtMaGiamGia.Text, frmMDI.VaiTro == "Admin", out pt, out loi))
            {
                MessageBox.Show(loi, "Mã giảm giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            phanTramGiam = pt;
            TinhLaiTongTien();

            string maCodeDon = "ORD-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            dh.LuuDonHang(
                maCodeDon, txtKhachHang.Text, txtSDT.Text, txtBanDiaChi.Text,
                dtpNgayGiao.Value, maMauDaChon, frmMDI.MaNhanVien,
                tamTinh, txtMaGiamGia.Text, phanTramGiam, tienGiam,
                nudPhuPhi.Value, nudVAT.Value, tienVAT, tongCong,
                tinhTrangDon, txtGhiChuDon.Text, dtGioHang
            );
            return maCodeDon;
        }

        private void btnLuuDon_Click(object sender, EventArgs e)
        {
            try
            {
                string maDon = LuuDonVaoDB("DaXacNhan");
                if (maDon != null)
                {
                    MessageBox.Show("Lưu đơn hàng " + maDon + " thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu đơn hàng:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnXuatDocx_Click(object sender, EventArgs e)
        {
            try
            {
                string maDon = LuuDonVaoDB("DaXuatDocx");
                if (maDon == null) return;

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Word Document (*.docx)|*.docx";
                sfd.FileName = "PhieuDatMon_" + maDon + ".docx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                DataRow rCd = cd.LayCaiDat();
                string tenQuan = rCd != null ? rCd["TenQuan"].ToString() : "QUÁN ĂN ORDLIST";
                string diaChi = rCd != null ? rCd["DiaChi"].ToString() : "";
                string sdt = rCd != null ? rCd["DienThoai"].ToString() : "";

                XuatDocx.XuatPhieuDatMon(
                    sfd.FileName, tenQuan, diaChi, sdt,
                    maDon, txtKhachHang.Text, txtSDT.Text, txtBanDiaChi.Text, DateTime.Now,
                    tamTinh, tienGiam, nudPhuPhi.Value, nudVAT.Value, tienVAT, tongCong,
                    txtGhiChuDon.Text, dtGioHang
                );

                if (MessageBox.Show("Xuất file .docx thành công!\nBạn có muốn mở file ngay không?", "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file .docx:\n" + ex.Message, "Lỗi");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtKhachHang.Text = "";
            txtSDT.Text = "";
            txtBanDiaChi.Text = "";
            txtGhiChuDon.Text = "";
            txtMaGiamGia.Text = "";
            nudPhuPhi.Value = 0;
            phanTramGiam = 0;
            maMauDaChon = null;
            dtGioHang.Rows.Clear();
            HienthiGioHang();
        }
    }
}
