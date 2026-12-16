using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmNhanVien : Form
    {
        private NhanVien nv = new NhanVien();
        private bool themmoi = false;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            if (frmMDI.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng Quản lý Nhân viên chỉ dành cho Admin!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            setNull();
            setButton(true);
            HienthiNhanVien();
        }

        private void setNull()
        {
            txtHoTen.Text = "";
            dtpNgaySinh.Value = new DateTime(1998, 1, 1);
            txtDienThoai.Text = "";
            txtDiaChi.Text = "";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;
        }

        private void setButton(bool val)
        {
            btnThem.Enabled = val;
            btnXoa.Enabled = val;
            btnSua.Enabled = val;
            btnCapLaiMK.Enabled = val;
            btnThoat.Enabled = val;
            btnLuu.Enabled = !val;
            btnHuy.Enabled = !val;
            txtTenDangNhap.ReadOnly = (!val && !themmoi);
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ tên nhân viên không được để trống!", "Thông báo");
                txtHoTen.Focus();
                return false;
            }
            if (themmoi)
            {
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Tên đăng nhập không được để trống!", "Thông báo");
                    txtTenDangNhap.Focus();
                    return false;
                }
                if (txtMatKhau.Text.Length < 6)
                {
                    MessageBox.Show("Mật khẩu tạo mới tối thiểu 6 ký tự!", "Thông báo");
                    txtMatKhau.Focus();
                    return false;
                }
            }
            return true;
        }

        private void HienthiNhanVien()
        {
            try
            {
                lsvNhanVien.Items.Clear();
                DataTable dt = nv.LayDSNhanVien();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    ListViewItem it = lsvNhanVien.Items.Add(r["MaNhanVien"].ToString());
                    it.SubItems.Add(r["HoTenNhanVien"].ToString());
                    string ns = r["NgaySinh"] == DBNull.Value ? "" : Convert.ToDateTime(r["NgaySinh"]).ToString("dd/MM/yyyy");
                    it.SubItems.Add(ns);
                    it.SubItems.Add(r["DienThoai"].ToString());
                    it.SubItems.Add(r["DiaChi"].ToString());
                    it.SubItems.Add(r["TenDangNhap"].ToString());
                    it.SubItems.Add(r["VaiTro"].ToString());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp danh sách nhân viên:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void lsvNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvNhanVien.SelectedItems.Count > 0)
            {
                ListViewItem it = lsvNhanVien.SelectedItems[0];
                txtHoTen.Text = it.SubItems[1].Text;
                DateTime dtNs;
                if (DateTime.TryParseExact(it.SubItems[2].Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtNs))
                    dtpNgaySinh.Value = dtNs;
                txtDienThoai.Text = it.SubItems[3].Text;
                txtDiaChi.Text = it.SubItems[4].Text;
                txtTenDangNhap.Text = it.SubItems[5].Text;
                cboVaiTro.SelectedIndex = cboVaiTro.FindStringExact(it.SubItems[6].Text);
                txtMatKhau.Text = "";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themmoi = true;
            setNull();
            setButton(false);
            txtHoTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lsvNhanVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo");
                return;
            }
            themmoi = false;
            setButton(false);
            txtHoTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;
            try
            {
                if (themmoi)
                {
                    nv.ThemNhanVien(txtHoTen.Text, dtpNgaySinh.Value, txtDiaChi.Text, txtDienThoai.Text, txtTenDangNhap.Text, txtMatKhau.Text, cboVaiTro.Text);
                    MessageBox.Show("Tạo tài khoản nhân viên mới thành công!", "Thành công");
                }
                else
                {
                    int ma = int.Parse(lsvNhanVien.SelectedItems[0].SubItems[0].Text);
                    nv.CapNhatNhanVien(ma, txtHoTen.Text, dtpNgaySinh.Value, txtDiaChi.Text, txtDienThoai.Text, cboVaiTro.Text, frmMDI.VaiTro == "Admin");
                    MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thành công");
                }
                HienthiNhanVien();
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu nhân viên (có thể trùng tên đăng nhập):\n" + ex.Message, "Lỗi SQL");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnCapLaiMK_Click(object sender, EventArgs e)
        {
            if (lsvNhanVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần cấp lại mật khẩu!", "Thông báo");
                return;
            }
            if (txtMatKhau.Text.Length < 6)
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới (tối thiểu 6 ký tự) vào ô 'Mật khẩu mới' rồi bấm 'Cấp lại mật khẩu'!", "Thông báo");
                txtMatKhau.Focus();
                return;
            }
            string tenDN = lsvNhanVien.SelectedItems[0].SubItems[5].Text;
            if (MessageBox.Show("Xác nhận cấp lại mật khẩu mới cho tài khoản [" + tenDN + "]?", "Xác nhận cấp lại", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int ma = int.Parse(lsvNhanVien.SelectedItems[0].SubItems[0].Text);
                    nv.DatLaiMatKhau(ma, txtMatKhau.Text, frmMDI.VaiTro == "Admin");
                    txtMatKhau.Text = "";
                    MessageBox.Show("Đã cấp lại mật khẩu mới (băm PBKDF2 + Salt mới) thành công cho [" + tenDN + "]!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cấp lại mật khẩu:\n" + ex.Message, "Lỗi");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lsvNhanVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo");
                return;
            }
            int ma = int.Parse(lsvNhanVien.SelectedItems[0].SubItems[0].Text);
            if (MessageBox.Show("Bạn có chắc muốn khóa/xóa tài khoản nhân viên này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    nv.XoaNhanVien(ma, frmMDI.MaNhanVien, frmMDI.VaiTro == "Admin");
                    HienthiNhanVien();
                    setNull();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) { setNull(); setButton(true); }
        private void btnThoat_Click(object sender, EventArgs e) { Close(); }
    }
}
