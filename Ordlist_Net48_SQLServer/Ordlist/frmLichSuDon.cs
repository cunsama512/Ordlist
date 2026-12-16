using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmLichSuDon : Form
    {
        private DonHang dh = new DonHang();
        private CaiDatQuan cd = new CaiDatQuan();
        private DataTable dtDonHang;

        public frmLichSuDon()
        {
            InitializeComponent();
        }

        private void frmLichSuDon_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;
            btnHuyDon.Visible = (frmMDI.VaiTro == "Admin");
            HienthiDonHang();
        }

        private void HienthiDonHang()
        {
            try
            {
                lsvDonHang.Items.Clear();
                lsvChiTiet.Items.Clear();
                dtDonHang = dh.TimDonHang(dtpTuNgay.Value, dtpDenNgay.Value, txtTuKhoa.Text);
                for (int i = 0; i < dtDonHang.Rows.Count; i++)
                {
                    DataRow r = dtDonHang.Rows[i];
                    bool conHieuLuc = Convert.ToBoolean(r["TrangThai"]);
                    ListViewItem it = lsvDonHang.Items.Add(r["MaDonHang"].ToString());
                    it.SubItems.Add(r["MaCodeDon"].ToString());
                    it.SubItems.Add(r["TenKhachHang"].ToString());
                    it.SubItems.Add(r["BanHoacDiaChi"].ToString());
                    it.SubItems.Add(Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy HH:mm"));
                    it.SubItems.Add(string.Format("{0:N0} đ", Convert.ToDecimal(r["TongThanhToan"])));
                    it.SubItems.Add(conHieuLuc ? r["TinhTrangDon"].ToString() : "Đã hủy");
                    it.Tag = r;
                    if (!conHieuLuc) it.BackColor = Color.MistyRose;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tra cứu đơn hàng:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnTim_Click(object sender, EventArgs e) { HienthiDonHang(); }

        private void lsvDonHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDonHang.SelectedItems.Count == 0) return;
            int maDon = int.Parse(lsvDonHang.SelectedItems[0].SubItems[0].Text);
            try
            {
                lsvChiTiet.Items.Clear();
                DataTable dtCt = dh.LayChiTietDon(maDon);
                for (int i = 0; i < dtCt.Rows.Count; i++)
                {
                    DataRow r = dtCt.Rows[i];
                    ListViewItem it = lsvChiTiet.Items.Add(r["TenMonLuu"].ToString());
                    it.SubItems.Add(r["DonViTinhLuu"].ToString());
                    it.SubItems.Add(r["SoLuong"].ToString());
                    it.SubItems.Add(string.Format("{0:N0}", Convert.ToDecimal(r["DonGiaLuu"])));
                    it.SubItems.Add(string.Format("{0:N0}", Convert.ToDecimal(r["ThanhTien"])));
                    it.SubItems.Add(r["GhiChuMon"].ToString());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp chi tiết đơn:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnXuatLai_Click(object sender, EventArgs e)
        {
            if (lsvDonHang.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xuất!", "Thông báo");
                return;
            }
            DataRow r = (DataRow)lsvDonHang.SelectedItems[0].Tag;
            int maDon = Convert.ToInt32(r["MaDonHang"]);
            try
            {
                DataTable dtCt = dh.LayChiTietDon(maDon);
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Word Document (*.docx)|*.docx";
                sfd.FileName = "PhieuDatMon_" + r["MaCodeDon"].ToString() + ".docx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                DataRow rCd = cd.LayCaiDat();
                string tenQuan = rCd != null ? rCd["TenQuan"].ToString() : "QUÁN ĂN ORDLIST";
                string diaChi = rCd != null ? rCd["DiaChi"].ToString() : "";
                string sdt = rCd != null ? rCd["DienThoai"].ToString() : "";

                XuatDocx.XuatPhieuDatMon(
                    sfd.FileName, tenQuan, diaChi, sdt,
                    r["MaCodeDon"].ToString(), r["TenKhachHang"].ToString(), r["DienThoaiKhach"].ToString(),
                    r["BanHoacDiaChi"].ToString(), Convert.ToDateTime(r["NgayLap"]),
                    Convert.ToDecimal(r["TamTinh"]), Convert.ToDecimal(r["TienGiamGia"]),
                    Convert.ToDecimal(r["PhuPhi"]), Convert.ToDecimal(r["PhanTramVAT"]),
                    Convert.ToDecimal(r["TienVAT"]), Convert.ToDecimal(r["TongThanhToan"]),
                    r["GhiChu"].ToString(), dtCt
                );

                if (MessageBox.Show("Xuất lại file .docx thành công! Mở file ngay?", "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất .docx:\n" + ex.Message, "Lỗi");
            }
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (frmMDI.VaiTro != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền hủy đơn hàng!", "Phân quyền");
                return;
            }
            if (lsvDonHang.SelectedItems.Count == 0) return;
            if (MessageBox.Show("Bạn có chắc muốn hủy đơn hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maDon = int.Parse(lsvDonHang.SelectedItems[0].SubItems[0].Text);
                    bool ok = dh.HuyDonHang(maDon, frmMDI.VaiTro == "Admin");
                    if (!ok)
                    {
                        MessageBox.Show("Đơn hàng này đã được hủy trước đó!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MessageBox.Show("Đã hủy đơn hàng!", "Thông báo");
                    HienthiDonHang();
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show(ex.Message, "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi hủy đơn:\n" + ex.Message, "Lỗi SQL");
                }
            }
        }
    }
}
