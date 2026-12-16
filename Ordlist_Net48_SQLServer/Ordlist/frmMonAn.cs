using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmMonAn : Form
    {
        private MonAn ma = new MonAn();
        private bool themmoi = false;
        private bool dangNapLoc = false;

        public frmMonAn()
        {
            InitializeComponent();
        }

        private void frmMonAn_Load(object sender, EventArgs e)
        {
            setNull();
            setButton(true);
            HienthiNhomMon();
            HienthiMonAn();
        }

        private void setNull()
        {
            txtMaCode.Text = "";
            txtTenMon.Text = "";
            txtDVT.Text = "Phần";
            nudDonGia.Value = 35000;
            if (cboTinhTrang.Items.Count > 0) cboTinhTrang.SelectedIndex = 0;
        }

        private void setButton(bool val)
        {
            btnThem.Enabled = val;
            btnXoa.Enabled = val;
            btnSua.Enabled = val;
            btnThoat.Enabled = val;
            btnLuu.Enabled = !val;
            btnHuy.Enabled = !val;
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaCode.Text))
            {
                MessageBox.Show("Mã món không được để trống!", "Thông báo");
                txtMaCode.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Tên món ăn không được để trống!", "Thông báo");
                txtTenMon.Focus();
                return false;
            }
            if (nudDonGia.Value < 0)
            {
                MessageBox.Show("Đơn giá không được âm!", "Thông báo");
                return false;
            }
            return true;
        }

        private void HienthiNhomMon()
        {
            try
            {
                dangNapLoc = true;
                DataTable dt = ma.LayDSNhomMon();
                cboNhomMon.DataSource = dt;
                cboNhomMon.DisplayMember = "TenNhomMon";
                cboNhomMon.ValueMember = "MaNhomMon";

                DataTable dtLoc = dt.Copy();
                DataRow allRow = dtLoc.NewRow();
                allRow["MaNhomMon"] = 0;
                allRow["TenNhomMon"] = "Tất cả nhóm món";
                dtLoc.Rows.InsertAt(allRow, 0);
                cboLocNhom.DataSource = dtLoc;
                cboLocNhom.DisplayMember = "TenNhomMon";
                cboLocNhom.ValueMember = "MaNhomMon";
                cboLocNhom.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp nhóm món:\n" + ex.Message, "Lỗi SQL");
            }
            finally
            {
                dangNapLoc = false;
            }
        }

        private void HienthiMonAn()
        {
            try
            {
                lsvMonAn.Items.Clear();
                int maNhomLoc = 0;
                if (cboLocNhom.SelectedValue != null)
                    int.TryParse(cboLocNhom.SelectedValue.ToString(), out maNhomLoc);

                DataTable dt = ma.TimMonAn(txtTimKiem.Text, maNhomLoc);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    ListViewItem lvi = lsvMonAn.Items.Add(r["MaMonAn"].ToString());
                    lvi.SubItems.Add(r["MaCodeMon"].ToString());
                    lvi.SubItems.Add(r["TenMonAn"].ToString());
                    lvi.SubItems.Add(r["TenNhomMon"].ToString());
                    lvi.SubItems.Add(r["DonViTinh"].ToString());
                    lvi.SubItems.Add(string.Format("{0:N0}", Convert.ToDecimal(r["DonGia"])));
                    string tt = r["TinhTrangMon"].ToString();
                    lvi.SubItems.Add(tt);
                    if (tt == "Het")
                    {
                        lvi.BackColor = Color.MistyRose;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp danh sách món ăn:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (!dangNapLoc) HienthiMonAn();
        }

        private void lsvMonAn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvMonAn.SelectedItems.Count > 0)
            {
                ListViewItem it = lsvMonAn.SelectedItems[0];
                txtMaCode.Text = it.SubItems[1].Text;
                txtTenMon.Text = it.SubItems[2].Text;
                cboNhomMon.SelectedIndex = cboNhomMon.FindStringExact(it.SubItems[3].Text);
                txtDVT.Text = it.SubItems[4].Text;
                decimal gia;
                if (decimal.TryParse(it.SubItems[5].Text.Replace(",", "").Replace(".", ""), out gia))
                    nudDonGia.Value = gia;
                cboTinhTrang.SelectedIndex = cboTinhTrang.FindStringExact(it.SubItems[6].Text);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themmoi = true;
            setNull();
            setButton(false);
            txtMaCode.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lsvMonAn.SelectedItems.Count == 0)
            {
                MessageBox.Show("Bạn phải chọn món cần cập nhật!", "Thông báo");
                return;
            }
            themmoi = false;
            setButton(false);
            txtTenMon.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;
            try
            {
                int maNhom = Convert.ToInt32(cboNhomMon.SelectedValue);
                string tinhTrang = cboTinhTrang.Text;
                if (themmoi)
                {
                    ma.ThemMonAn(txtMaCode.Text, txtTenMon.Text, maNhom, txtDVT.Text, nudDonGia.Value, tinhTrang);
                    MessageBox.Show("Thêm mới món ăn thành công!", "Thông báo");
                }
                else
                {
                    int maMon = int.Parse(lsvMonAn.SelectedItems[0].SubItems[0].Text);
                    ma.CapNhatMonAn(maMon, txtMaCode.Text, txtTenMon.Text, maNhom, txtDVT.Text, nudDonGia.Value, tinhTrang);
                    MessageBox.Show("Cập nhật món ăn thành công!", "Thông báo");
                }
                HienthiMonAn();
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu món ăn:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lsvMonAn.SelectedItems.Count == 0)
            {
                MessageBox.Show("Bạn phải chọn món cần xóa!", "Thông báo");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa món ăn này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maMon = int.Parse(lsvMonAn.SelectedItems[0].SubItems[0].Text);
                    ma.XoaMonAn(maMon);
                    HienthiMonAn();
                    setNull();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi xóa món ăn:\n" + ex.Message, "Lỗi SQL");
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) { setNull(); setButton(true); }
        private void btnThoat_Click(object sender, EventArgs e) { Close(); }
    }
}
