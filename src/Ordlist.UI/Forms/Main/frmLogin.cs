using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ordlist.UI.Forms.Main
{
    public partial class frmLogin : Form
    {
        private readonly AppServices? _services;

        public frmLogin()
        {
            InitializeComponent();
        }

        public frmLogin(AppServices services) : this()
        {
            _services = services;
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnForgotPassword_Click(object? sender, EventArgs e)
        {
            if (_services == null) return;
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

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (_services == null) return;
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
