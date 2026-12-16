using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmNhomMon : Form
    {
        private NhomMon nm = new NhomMon();
        private bool themmoi = false;

        public frmNhomMon()
        {
            InitializeComponent();
        }

        private void frmNhomMon_Load(object sender, EventArgs e)
        {
            setNull();
            setButton(true);
            HienthiNhomMon();
        }

        private void setNull()
        {
            txtMaCode.Text = "";
            txtTenNhom.Text = "";
            nudThuTu.Value = 1;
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
                MessageBox.Show("Mã nhóm không được để trống!", "Thông báo");
                txtMaCode.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenNhom.Text))
            {
                MessageBox.Show("Tên nhóm món không được để trống!", "Thông báo");
                txtTenNhom.Focus();
                return false;
            }
            return true;
        }

        private void HienthiNhomMon()
        {
            try
            {
                lsvNhomMon.Items.Clear();
                DataTable dt = nm.LayDSNhomMon();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ListViewItem lvi = lsvNhomMon.Items.Add(dt.Rows[i]["MaNhomMon"].ToString());
                    lvi.SubItems.Add(dt.Rows[i]["MaCodeNhom"].ToString());
                    lvi.SubItems.Add(dt.Rows[i]["TenNhomMon"].ToString());
                    lvi.SubItems.Add(dt.Rows[i]["ThuTu"].ToString());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp danh sách nhóm món:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void lsvNhomMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvNhomMon.SelectedItems.Count > 0)
            {
                ListViewItem it = lsvNhomMon.SelectedItems[0];
                txtMaCode.Text = it.SubItems[1].Text;
                txtTenNhom.Text = it.SubItems[2].Text;
                int tt;
                if (int.TryParse(it.SubItems[3].Text, out tt)) nudThuTu.Value = tt;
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
            if (lsvNhomMon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm món cần sửa!", "Thông báo");
                return;
            }
            themmoi = false;
            setButton(false);
            txtTenNhom.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;
            try
            {
                if (themmoi)
                {
                    nm.ThemNhomMon(txtMaCode.Text, txtTenNhom.Text, (int)nudThuTu.Value);
                    MessageBox.Show("Thêm mới nhóm món thành công!", "Thông báo");
                }
                else
                {
                    int ma = int.Parse(lsvNhomMon.SelectedItems[0].SubItems[0].Text);
                    nm.CapNhatNhomMon(ma, txtMaCode.Text, txtTenNhom.Text, (int)nudThuTu.Value);
                    MessageBox.Show("Cập nhật nhóm món thành công!", "Thông báo");
                }
                HienthiNhomMon();
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu nhóm món:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lsvNhomMon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm món cần xóa!", "Thông báo");
                return;
            }
            int ma = int.Parse(lsvNhomMon.SelectedItems[0].SubItems[0].Text);
            try
            {
                int soMon = nm.DemMonTrongNhom(ma);
                if (soMon > 0)
                {
                    MessageBox.Show("Không thể xóa! Nhóm này vẫn còn " + soMon + " món ăn đang hoạt động.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa nhóm món này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    nm.XoaNhomMon(ma);
                    HienthiNhomMon();
                    setNull();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi xóa nhóm món:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) { setNull(); setButton(true); }
        private void btnThoat_Click(object sender, EventArgs e) { Close(); }
    }
}
