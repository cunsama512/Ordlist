using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ordlist.UI.Forms.Main
{
    /// <summary>
    /// Giao diện 1: Form Đăng nhập (Kế thừa từ Demo_KiemThuWindows_FlaUI, nâng cấp xác thực qua SQLite).
    /// Tài khoản mẫu: admin / 123456 (Quản lý) | nhanvien / 123456 (Nhân viên).
    /// </summary>
    public class frmLogin : Form
    {
        private readonly AppServices _services;

        private readonly TextBox txtUsername = new();
        private readonly TextBox txtPassword = new();
        private readonly CheckBox chkShowPassword = new();
        private readonly Button btnLogin = new();
        private readonly Button btnForgotPassword = new();
        private readonly Label lblThongBao = new();

        public frmLogin(AppServices services)
        {
            _services = services;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Ordlist - Đăng Nhập Hệ Thống";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(560, 390);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.FromArgb(31, 78, 121)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "ORDLIST",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 14)
            });
            pnlHeader.Controls.Add(new Label
            {
                Text = "Quản lý lên đơn món ăn theo mẫu & Xuất phiếu .docx",
                ForeColor = Color.FromArgb(210, 228, 245),
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = true,
                Location = new Point(31, 52)
            });

            var lblUser = new Label { Text = "Tên đăng nhập", Location = new Point(65, 118), AutoSize = true };
            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(205, 114);
            txtUsername.Size = new Size(275, 30);
            txtUsername.Text = "admin";

            var lblPass = new Label { Text = "Mật khẩu", Location = new Point(65, 168), AutoSize = true };
            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(205, 164);
            txtPassword.Size = new Size(275, 30);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Text = "123456";

            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.Location = new Point(205, 202);
            chkShowPassword.AutoSize = true;
            chkShowPassword.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            lblThongBao.Name = "lblThongBao";
            lblThongBao.Location = new Point(65, 236);
            lblThongBao.Size = new Size(430, 24);
            lblThongBao.ForeColor = Color.Firebrick;
            lblThongBao.Text = "Gợi ý: admin / 123456 (Quản lý)  |  nhanvien / 123456 (Nhân viên)";
            lblThongBao.ForeColor = Color.DimGray;

            btnForgotPassword.Name = "btnForgotPassword";
            btnForgotPassword.Text = "Quên mật khẩu?";
            btnForgotPassword.Location = new Point(205, 278);
            btnForgotPassword.Size = new Size(135, 38);
            btnForgotPassword.FlatStyle = FlatStyle.Flat;
            btnForgotPassword.Click += BtnForgotPassword_Click;

            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Đăng Nhập";
            btnLogin.Location = new Point(350, 278);
            btnLogin.Size = new Size(130, 38);
            btnLogin.BackColor = Color.FromArgb(31, 78, 121);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;

            AcceptButton = btnLogin;

            Controls.AddRange(new Control[]
            {
                pnlHeader, lblUser, txtUsername, lblPass, txtPassword,
                chkShowPassword, lblThongBao, btnForgotPassword, btnLogin
            });
        }

        private void BtnForgotPassword_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn quên tài khoản hoặc mật khẩu?\nGửi yêu cầu liên hệ Quản lý để cấp lại tài khoản?",
                "Hỗ trợ cấp lại mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                var settings = _services.Settings.GetSettings();
                string hint = string.IsNullOrWhiteSpace(txtUsername.Text) ? "(chưa nhập)" : txtUsername.Text.Trim();
                MessageBox.Show(
                    $"Đã gửi yêu cầu cấp lại mật khẩu cho tài khoản: {hint}\n\n" +
                    $"Liên hệ Quản lý {settings.StoreName}:\n- Hotline: {settings.Phone}\n- Email: {settings.Email}",
                    "Đã gửi yêu cầu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                lblThongBao.ForeColor = Color.DarkGreen;
                lblThongBao.Text = "Đã gửi yêu cầu cấp lại mật khẩu!";
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            var result = _services.Auth.Login(txtUsername.Text, txtPassword.Text);
            if (!result.Success || result.User == null)
            {
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.Text = result.Message;
                return;
            }

            Hide();
            var mainForm = new frmMain(_services, result.User);
            mainForm.FormClosed += (s, args) => Close();
            mainForm.Show();
        }
    }
}
