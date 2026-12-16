using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmDangNhap : Form
    {
        private NhanVien nv = new NhanVien();
        private bool cheDoKhoiTaoAdmin = false;

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            try
            {
                if (!nv.KiemTraCoNhanVien())
                {
                    cheDoKhoiTaoAdmin = true;
                    lblTieuDe.Text = "KHỞI TẠO TÀI KHOẢN ADMIN";
                    lblHoTen.Visible = true;
                    txtHoTen.Visible = true;
                    btnDangNhap.Text = "Tạo Admin";
                    lblThongBao.ForeColor = System.Drawing.Color.DarkBlue;
                    lblThongBao.Text = "CSDL chưa có nhân viên. Vui lòng tạo tài khoản Admin đầu tiên (mật khẩu >= 6 ký tự).";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thể kết nối CSDL OrdlistDB:\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tdn = txtTenDangNhap.Text.Trim();
            string mk = txtMatKhau.Text;

            if (string.IsNullOrEmpty(tdn) || string.IsNullOrEmpty(mk))
            {
                lblThongBao.ForeColor = System.Drawing.Color.Red;
                lblThongBao.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!";
                return;
            }

            try
            {
                if (cheDoKhoiTaoAdmin)
                {
                    if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                    {
                        lblThongBao.ForeColor = System.Drawing.Color.Red;
                        lblThongBao.Text = "Vui lòng nhập họ tên Admin!";
                        return;
                    }
                    if (mk.Length < 6)
                    {
                        lblThongBao.ForeColor = System.Drawing.Color.Red;
                        lblThongBao.Text = "Mật khẩu tối thiểu 6 ký tự!";
                        return;
                    }
                    nv.ThemNhanVien(txtHoTen.Text, new DateTime(1995, 1, 1), "TP.HCM", "0909123456", tdn, mk, "Admin");
                    MessageBox.Show("Khởi tạo tài khoản Admin thành công! Đang đăng nhập...", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cheDoKhoiTaoAdmin = false;
                }

                DataRow row = nv.DangNhap(tdn, mk);
                if (row == null)
                {
                    lblThongBao.ForeColor = System.Drawing.Color.Red;
                    lblThongBao.Text = "Sai tên đăng nhập hoặc mật khẩu!";
                    return;
                }

                frmMDI.MaNhanVien = Convert.ToInt32(row["MaNhanVien"]);
                frmMDI.HoTenNhanVien = row["HoTenNhanVien"].ToString();
                frmMDI.VaiTro = row["VaiTro"].ToString();

                this.Hide();
                frmMDI fMain = new frmMDI();
                fMain.FormClosed += new FormClosedEventHandler(fMain_FormClosed);
                fMain.Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi truy vấn CSDL:\n" + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void fMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
