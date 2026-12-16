using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmDoiMatKhau : Form
    {
        private NhanVien nv = new NhanVien();

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMatKhauCu.Text) || string.IsNullOrEmpty(txtMatKhauMoi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới!", "Thông báo");
                return;
            }
            if (txtMatKhauMoi.Text.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự!", "Thông báo");
                return;
            }
            if (txtMatKhauMoi.Text != txtXacNhan.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Thông báo");
                return;
            }

            try
            {
                bool ok = nv.DoiMatKhauCaNhan(frmMDI.MaNhanVien, txtMatKhauCu.Text, txtMatKhauMoi.Text);
                if (!ok)
                {
                    MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi đổi mật khẩu:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) { Close(); }
    }
}
