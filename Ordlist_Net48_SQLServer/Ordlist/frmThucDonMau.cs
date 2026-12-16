using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmThucDonMau : Form
    {
        private ThucDonMau tdm = new ThucDonMau();
        private MonAn ma = new MonAn();
        private int maMauDangChon = 0;

        public frmThucDonMau()
        {
            InitializeComponent();
        }

        private void frmThucDonMau_Load(object sender, EventArgs e)
        {
            HienthiComboMon();
            HienthiThucDonMau();
        }

        private void HienthiComboMon()
        {
            try
            {
                DataTable dt = ma.LayDSMonAn();
                cboMonAn.DataSource = dt;
                cboMonAn.DisplayMember = "TenMonAn";
                cboMonAn.ValueMember = "MaMonAn";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp món ăn:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void HienthiThucDonMau()
        {
            try
            {
                lsvMau.Items.Clear();
                DataTable dt = tdm.LayDSThucDonMau();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    ListViewItem it = lsvMau.Items.Add(r["MaThucDonMau"].ToString());
                    it.SubItems.Add(r["MaCodeMau"].ToString());
                    it.SubItems.Add(r["TenThucDonMau"].ToString());
                    it.Tag = r;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp thực đơn mẫu:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void lsvMau_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvMau.SelectedItems.Count == 0) return;
            DataRow r = (DataRow)lsvMau.SelectedItems[0].Tag;
            maMauDangChon = Convert.ToInt32(r["MaThucDonMau"]);
            txtMaCode.Text = r["MaCodeMau"].ToString();
            txtTenMau.Text = r["TenThucDonMau"].ToString();
            txtMoTa.Text = r["MoTa"].ToString();
            txtGhiChu.Text = r["GhiChuMacDinh"].ToString();

            try
            {
                lsvChiTiet.Items.Clear();
                DataTable dtCt = tdm.LayChiTietMau(maMauDangChon);
                for (int i = 0; i < dtCt.Rows.Count; i++)
                {
                    DataRow ct = dtCt.Rows[i];
                    ListViewItem lvi = lsvChiTiet.Items.Add(ct["MaMonAn"].ToString());
                    lvi.SubItems.Add(ct["TenMonAn"].ToString());
                    lvi.SubItems.Add(ct["SoLuongMacDinh"].ToString());
                    lvi.SubItems.Add(ct["GhiChuMacDinh"].ToString());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp chi tiết mẫu:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            maMauDangChon = 0;
            txtMaCode.Text = "";
            txtTenMau.Text = "";
            txtMoTa.Text = "";
            txtGhiChu.Text = "";
            lsvChiTiet.Items.Clear();
            txtMaCode.Focus();
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (cboMonAn.SelectedValue == null) return;
            string idMon = cboMonAn.SelectedValue.ToString();
            string tenMon = cboMonAn.Text;
            int sl = (int)nudSoLuong.Value;

            for (int i = 0; i < lsvChiTiet.Items.Count; i++)
            {
                if (lsvChiTiet.Items[i].SubItems[0].Text == idMon)
                {
                    int cu = int.Parse(lsvChiTiet.Items[i].SubItems[2].Text);
                    lsvChiTiet.Items[i].SubItems[2].Text = (cu + sl).ToString();
                    return;
                }
            }
            ListViewItem lvi = lsvChiTiet.Items.Add(idMon);
            lvi.SubItems.Add(tenMon);
            lvi.SubItems.Add(sl.ToString());
            lvi.SubItems.Add(txtGhiChuMon.Text.Trim());
            txtGhiChuMon.Text = "";
        }

        private void btnBoMon_Click(object sender, EventArgs e)
        {
            if (lsvChiTiet.SelectedItems.Count > 0)
                lsvChiTiet.Items.Remove(lsvChiTiet.SelectedItems[0]);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCode.Text) || string.IsNullOrWhiteSpace(txtTenMau.Text))
            {
                MessageBox.Show("Vui lòng nhập mã và tên thực đơn mẫu!", "Thông báo");
                return;
            }
            if (lsvChiTiet.Items.Count == 0)
            {
                MessageBox.Show("Thực đơn mẫu phải có ít nhất 1 món!", "Thông báo");
                return;
            }

            DataTable dtCt = new DataTable();
            dtCt.Columns.Add("MaMonAn", typeof(int));
            dtCt.Columns.Add("SoLuongMacDinh", typeof(int));
            dtCt.Columns.Add("GhiChuMacDinh", typeof(string));
            for (int i = 0; i < lsvChiTiet.Items.Count; i++)
            {
                ListViewItem it = lsvChiTiet.Items[i];
                dtCt.Rows.Add(int.Parse(it.SubItems[0].Text), int.Parse(it.SubItems[2].Text), it.SubItems[3].Text);
            }

            try
            {
                maMauDangChon = tdm.LuuThucDonMau(maMauDangChon, txtMaCode.Text, txtTenMau.Text, txtMoTa.Text, txtGhiChu.Text, dtCt);
                MessageBox.Show("Đã lưu thực đơn mẫu thành công!", "Thông báo");
                HienthiThucDonMau();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu thực đơn mẫu:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maMauDangChon <= 0) return;
            if (MessageBox.Show("Xác nhận xóa thực đơn mẫu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    tdm.XoaThucDonMau(maMauDangChon);
                    btnMoi_Click(sender, e);
                    HienthiThucDonMau();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi xóa:\n" + ex.Message, "Lỗi SQL");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) { Close(); }
    }
}
