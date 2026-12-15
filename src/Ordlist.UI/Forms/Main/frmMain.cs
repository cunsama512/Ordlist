using System;
using System.Drawing;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.UI.Forms.Menu;
using Ordlist.UI.Forms.Orders;
using Ordlist.UI.Forms.Settings;

namespace Ordlist.UI.Forms.Main
{
    /// <summary>
    /// Giao diện 2: Form Chính (Sidebar điều hướng các module chức năng + nhúng form con).
    /// </summary>
    public class frmMain : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;

        private readonly Panel pnlSidebar = new();
        private readonly Panel pnlTopBar = new();
        private readonly Panel pnlContent = new();
        private readonly Label lblPageTitle = new();
        private Form? _activeChild;

        public frmMain(AppServices services, User currentUser)
        {
            _services = services;
            _currentUser = currentUser;
            BuildUi();
            OpenChildForm(new frmLenDon(_services, _currentUser), "Lên Đơn Món Ăn Theo Mẫu & Xuất .docx");
        }

        private void BuildUi()
        {
            string roleName = _currentUser.IsAdmin ? "Quản lý" : "Nhân viên";
            Text = $"Ordlist - Quản lý lên đơn món ăn theo mẫu [{roleName}: {_currentUser.FullName}]";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1180, 720);
            Font = new Font("Segoe UI", 10F);

            // Sidebar trái
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 235;
            pnlSidebar.BackColor = Color.FromArgb(24, 54, 86);

            var lblBrand = new Label
            {
                Text = "ORDLIST",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 62,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(18, 42, 68)
            };

            var lblUserBadge = new Label
            {
                Text = $"{_currentUser.FullName}\n({roleName})",
                ForeColor = Color.FromArgb(190, 215, 240),
                Font = new Font("Segoe UI", 9.5F),
                Dock = DockStyle.Top,
                Height = 52,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnLenDon = CreateNavButton("1. Lên đơn theo mẫu", 125);
            btnLenDon.Click += (s, e) => OpenChildForm(new frmLenDon(_services, _currentUser), "Lên Đơn Món Ăn Theo Mẫu & Xuất .docx");

            var btnQuanLyMon = CreateNavButton("2. Danh mục món ăn", 178);
            btnQuanLyMon.Click += (s, e) => OpenChildForm(new frmQuanLyMon(_services, _currentUser), "Quản Lý Danh Mục Món Ăn");

            var btnQuanLyCombo = CreateNavButton("3. Combo / Thực đơn mẫu", 231);
            btnQuanLyCombo.Click += (s, e) => OpenChildForm(new frmQuanLyCombo(_services, _currentUser), "Quản Lý Combo & Thực Đơn Mẫu");

            var btnLichSu = CreateNavButton("4. Lịch sử đơn hàng", 284);
            btnLichSu.Click += (s, e) => OpenChildForm(new frmLichSuDon(_services, _currentUser, OpenOrderForEditOrClone), "Lịch Sử Đơn Hàng & Nhân Bản");

            var btnCaiDat = CreateNavButton("5. Cài đặt & Sao lưu", 337);
            btnCaiDat.Click += (s, e) => OpenChildForm(new frmCaiDat(_services, _currentUser), "Cài Đặt Quán, Biểu Mẫu .docx & Sao Lưu");

            var btnLogout = new Button
            {
                Text = "Đăng xuất",
                Dock = DockStyle.Bottom,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(160, 45, 45),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                Hide();
                var login = new frmLogin(_services);
                login.FormClosed += (ls, le) => Close();
                login.Show();
            };

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnLenDon, btnQuanLyMon, btnQuanLyCombo, btnLichSu, btnCaiDat,
                btnLogout, lblUserBadge, lblBrand
            });

            // Top bar
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Height = 56;
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Padding = new Padding(18, 0, 18, 0);

            lblPageTitle.Dock = DockStyle.Fill;
            lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(31, 78, 121);
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            pnlTopBar.Controls.Add(lblPageTitle);

            // Content panel
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.FromArgb(245, 247, 250);
            pnlContent.Padding = new Padding(12);

            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
        }

        private static Button CreateNavButton(string text, int top)
        {
            var btn = new Button
            {
                Text = "  " + text,
                Location = new Point(10, top),
                Size = new Size(215, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 74, 114),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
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
            OpenChildForm(new frmLenDon(_services, _currentUser, order), title);
        }
    }
}
