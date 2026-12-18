using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Staff
{
    public partial class frmQuanLyNhanVien : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;
        private List<User> _users = new List<User>();
        private int _selectedUserId = 0;

        public frmQuanLyNhanVien()
        {
            InitializeComponent();
        }

        public frmQuanLyNhanVien(AppServices services, User currentUser) : this()
        {
            _services = services;
            _currentUser = currentUser;
            cboRole.SelectedIndex = 0;
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (_services == null) return;
            _users = _services.Auth.GetUsers(includeInactive: true);
            dgvUsers.Rows.Clear();
            foreach (var u in _users)
            {
                int idx = dgvUsers.Rows.Add(
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.IsAdmin ? "Quản lý (Admin)" : "Nhân viên",
                    u.IsActive ? "Hoạt động" : "Đã khóa",
                    u.CreatedAt.ToString("dd/MM/yyyy")
                );
                if (!u.IsActive)
                    dgvUsers.Rows[idx].DefaultCellStyle.ForeColor = Color.Firebrick;
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int idx = dgvUsers.CurrentRow.Index;
            if (idx < 0 || idx >= _users.Count) return;

            var u = _users[idx];
            _selectedUserId = u.UserId;
            txtUsername.Text = u.Username;
            txtUsername.ReadOnly = true;
            txtFullName.Text = u.FullName;
            cboRole.SelectedIndex = u.IsAdmin ? 1 : 0;
            chkActive.Checked = u.IsActive;
            txtPassword.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            _selectedUserId = 0;
            txtUsername.ReadOnly = false;
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cboRole.SelectedIndex = 0;
            chkActive.Checked = true;
            txtUsername.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            var role = cboRole.SelectedIndex == 1 ? UserRole.Admin : UserRole.Staff;

            var res = _selectedUserId <= 0
                ? _services.Auth.CreateUser(txtUsername.Text, txtPassword.Text, txtFullName.Text, role, _currentUser.IsAdmin)
                : _services.Auth.UpdateUser(_selectedUserId, txtFullName.Text, role, chkActive.Checked, _currentUser.UserId, _currentUser.IsAdmin);

            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success)
            {
                LoadUsers();
                if (_selectedUserId <= 0) btnNew_Click(sender, e);
            }
        }

        private void btnResetPass_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null || _selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn 1 tài khoản cần cấp lại mật khẩu!", "Thông báo");
                return;
            }
            if (MessageBox.Show($"Xác nhận cấp lại mật khẩu mới cho tài khoản [{txtUsername.Text}]?",
                "Cấp lại mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = _services.Auth.ResetPassword(_selectedUserId, txtPassword.Text, _currentUser.IsAdmin);
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) txtPassword.Clear();
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null || _selectedUserId <= 0) return;
            if (MessageBox.Show($"Khóa tài khoản [{txtUsername.Text}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var res = _services.Auth.DeactivateUser(_selectedUserId, _currentUser.UserId, _currentUser.IsAdmin);
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Cảnh báo",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) LoadUsers();
        }
    }
}
