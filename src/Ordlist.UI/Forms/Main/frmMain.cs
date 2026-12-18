using System;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.UI.Forms.Menu;
using Ordlist.UI.Forms.Orders;
using Ordlist.UI.Forms.Reports;
using Ordlist.UI.Forms.Settings;
using Ordlist.UI.Forms.Staff;

namespace Ordlist.UI.Forms.Main
{
    public partial class frmMain : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;
        private Form _activeChild;

        public frmMain()
        {
            InitializeComponent();
        }

        public frmMain(AppServices services, User currentUser) : this()
        {
            _services = services;
            _currentUser = currentUser;

            string roleName = currentUser.IsAdmin ? "Quản lý" : "Nhân viên";
            Text = $"Ordlist - Quản lý lên đơn món ăn theo mẫu [{roleName}: {currentUser.FullName}]";
            lblUserBadge.Text = $"{currentUser.FullName}\n({roleName})";

            btnCaiDat.Visible = currentUser.IsAdmin;
            btnNhanVien.Visible = currentUser.IsAdmin;
            btnThongKe.Visible = currentUser.IsAdmin;

            OpenChildForm(new frmLenDon(services, currentUser), "Lên Đơn Món Ăn Theo Mẫu & Xuất .docx");
        }

        private void btnLenDon_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmLenDon(_services, _currentUser), "Lên Đơn Món Ăn Theo Mẫu & Xuất .docx");
        }

        private void btnQuanLyMon_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmQuanLyMon(_services, _currentUser), "Quản Lý Danh Mục Món Ăn");
        }

        private void btnQuanLyCombo_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmQuanLyCombo(_services, _currentUser), "Quản Lý Combo & Thực Đơn Mẫu");
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmLichSuDon(_services, _currentUser, OpenOrderForEditOrClone), "Lịch Sử Đơn Hàng & Nhân Bản");
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            if (!_currentUser.IsAdmin)
            {
                MessageBox.Show("Chức năng này chỉ dành cho Quản lý (Admin)!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenChildForm(new frmCaiDat(_services, _currentUser), "Cài Đặt Quán, Biểu Mẫu .docx & Sao Lưu");
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            if (!_currentUser.IsAdmin)
            {
                MessageBox.Show("Chỉ Quản lý (Admin) mới được quản lý & cấp tài khoản nhân viên!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenChildForm(new frmQuanLyNhanVien(_services, _currentUser), "Quản Lý Nhân Viên & Cấp Lại Tài Khoản");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            if (!_currentUser.IsAdmin)
            {
                MessageBox.Show("Chỉ Quản lý (Admin) mới được xem báo cáo doanh thu!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenChildForm(new frmThongKe(_services, _currentUser), "Báo Cáo Thống Kê Doanh Thu & Món Bán Chạy");
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            using (var dlg = new frmDoiMatKhau(_services, _currentUser))
            {
                dlg.ShowDialog(this);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (_services == null) return;
            Hide();
            var login = new frmLogin(_services);
            login.FormClosed += (ls, le) => Close();
            login.Show();
        }

        private void OpenChildForm(Form child, string title)
        {
            if (_activeChild != null)
            {
                _activeChild.Close();
                _activeChild.Dispose();
            }

            _activeChild = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(child);
            lblPageTitle.Text = title;
            child.Show();
        }

        private void OpenOrderForEditOrClone(Order order, string title)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmLenDon(_services, _currentUser, order), title);
        }
    }
}
