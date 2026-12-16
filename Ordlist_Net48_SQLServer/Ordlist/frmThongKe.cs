using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmThongKe : Form
    {
        private ThongKe tk = new ThongKe();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            if (frmMDI.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng Báo cáo Thống kê chỉ dành cho Admin!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;
            HienthiThongKe();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            HienthiThongKe();
        }

        private void HienthiThongKe()
        {
            try
            {
                // 1. Tổng quan doanh thu (chỉ tính TrangThai = 1)
                DataTable dtTq = tk.LayTongQuanDoanhThu(dtpTuNgay.Value, dtpDenNgay.Value);
                int soDon = 0;
                decimal tongDT = 0m;
                if (dtTq.Rows.Count > 0)
                {
                    soDon = dtTq.Rows[0]["SoDon"] == DBNull.Value ? 0 : Convert.ToInt32(dtTq.Rows[0]["SoDon"]);
                    tongDT = dtTq.Rows[0]["TongDoanhThu"] == DBNull.Value ? 0m : Convert.ToDecimal(dtTq.Rows[0]["TongDoanhThu"]);
                }
                decimal tbDon = soDon > 0 ? Math.Round(tongDT / soDon, 0, MidpointRounding.AwayFromZero) : 0m;

                lblTongDoanhThu.Text = "Tổng doanh thu: " + string.Format("{0:N0} đ", tongDT);
                lblSoDon.Text = "Tổng số đơn: " + soDon.ToString();
                lblTBDon.Text = "Trung bình / đơn: " + string.Format("{0:N0} đ", tbDon);

                // 2. Biểu đồ doanh thu theo ngày
                chtDoanhThu.Series["DoanhThu"].Points.Clear();
                DataTable dtNgay = tk.LayDoanhThuTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
                for (int i = 0; i < dtNgay.Rows.Count; i++)
                {
                    string ngay = Convert.ToDateTime(dtNgay.Rows[i]["Ngay"]).ToString("dd/MM");
                    decimal dt = Convert.ToDecimal(dtNgay.Rows[i]["DoanhThu"]);
                    chtDoanhThu.Series["DoanhThu"].Points.AddXY(ngay, dt);
                }

                // 3. Top 10 món bán chạy
                lsvTopMon.Items.Clear();
                DataTable dtTop = tk.LayTop10MonBanChay(dtpTuNgay.Value, dtpDenNgay.Value);
                for (int i = 0; i < dtTop.Rows.Count; i++)
                {
                    DataRow r = dtTop.Rows[i];
                    ListViewItem it = lsvTopMon.Items.Add(r["MaMonAn"].ToString());
                    it.SubItems.Add(r["TenMonLuu"].ToString());
                    it.SubItems.Add(r["TongSoLuong"].ToString());
                    it.SubItems.Add(string.Format("{0:N0} đ", Convert.ToDecimal(r["TongTien"])));
                }

                // 4. Danh sách món đang Hết
                lsvMonHet.Items.Clear();
                DataTable dtHet = tk.LayDSMonHetHang();
                for (int i = 0; i < dtHet.Rows.Count; i++)
                {
                    DataRow r = dtHet.Rows[i];
                    ListViewItem it = lsvMonHet.Items.Add(r["MaCodeMon"].ToString());
                    it.SubItems.Add(r["TenMonAn"].ToString());
                    it.SubItems.Add(r["TenNhomMon"].ToString());
                    it.SubItems.Add(string.Format("{0:N0}", Convert.ToDecimal(r["DonGia"])));
                    it.BackColor = Color.MistyRose;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi thống kê doanh thu:\n" + ex.Message, "Lỗi SQL");
            }
        }
    }
}
