using System;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.UI.Forms.Menu;
using Ordlist.UI.Forms.Orders;
using Ordlist.UI.Forms.Settings;

namespace Ordlist.UI.Forms.Main
{
    public partial class frmMain : Form
    {
        private readonly AppServices? _services;
        private readonly User? _currentUser;
        private Form? _activeChild;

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

            OpenChildForm(new frmLenDon(services, currentUser), "Lên Đơn Món Ăn Theo Mẫu & Xuất .docx");
        }

        private void btnLenDon_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmLenDon(_services, _currentUser), "Lên Đơn Món Ăn Theo Mẫu & Xuất .docx");
        }

        private void btnQuanLyMon_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmQuanLyMon(_services, _currentUser), "Quản Lý Danh Mục Món Ăn");
        }

        private void btnQuanLyCombo_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmQuanLyCombo(_services, _currentUser), "Quản Lý Combo & Thực Đơn Mẫu");
        }

        private void btnLichSu_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmLichSuDon(_services, _currentUser, OpenOrderForEditOrClone), "Lịch Sử Đơn Hàng & Nhân Bản");
        }

        private void btnCaiDat_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            OpenChildForm(new frmCaiDat(_services, _currentUser), "Cài Đặt Quán, Biểu Mẫu .docx & Sao Lưu");
        }

        private void btnLogout_Click(object? sender, EventArgs e)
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
