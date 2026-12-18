using System;
using System.Windows.Forms;
using Ordlist.Core.Entities;

namespace Ordlist.UI.Forms.Staff
{
    public partial class frmDoiMatKhau : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        public frmDoiMatKhau(AppServices services, User currentUser) : this()
        {
            _services = services;
            _currentUser = currentUser;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = _services.Auth.ChangeOwnPassword(_currentUser.UserId, txtOld.Text, txtNew.Text);
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) Close();
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
