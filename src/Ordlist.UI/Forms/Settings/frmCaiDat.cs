using System;
using System.IO;
using System.Windows.Forms;
using Ordlist.Core.Entities;

namespace Ordlist.UI.Forms.Settings
{
    public partial class frmCaiDat : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;

        public frmCaiDat()
        {
            InitializeComponent();
        }

        public frmCaiDat(AppServices services, User currentUser) : this()
        {
            _services = services;
            _currentUser = currentUser;
            btnSave.Enabled = currentUser.IsAdmin;
            lblDbInfo.Text = $"Đường dẫn CSDL: {services.Db.DatabasePath}";
            LoadSettings();
        }

        private void LoadSettings()
        {
            if (_services == null) return;
            var s = _services.Settings.GetSettings();
            txtStoreName.Text = s.StoreName;
            txtAddress.Text = s.Address;
            txtPhone.Text = s.Phone;
            txtEmail.Text = s.Email;
            txtDocxTemplate.Text = s.DocxTemplatePath;
            nudDefaultVat.Value = Math.Min(nudDefaultVat.Maximum, Math.Max(0, s.DefaultVatPercent));
        }

        private void btnBrowseTpl_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Word Document (*.docx)|*.docx" };
            if (ofd.ShowDialog() == DialogResult.OK)
                txtDocxTemplate.Text = ofd.FileName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            if (!_currentUser.IsAdmin)
            {
                MessageBox.Show("Chỉ Quản lý (Admin) mới được thay đổi cài đặt!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var res = _services.Settings.SaveSettings(new StoreSettings
            {
                StoreName = txtStoreName.Text,
                Address = txtAddress.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                DocxTemplatePath = txtDocxTemplate.Text,
                DefaultVatPercent = nudDefaultVat.Value
            });
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            if (_services == null) return;
            string backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
            string file = _services.Settings.BackupDatabase(backupDir);
            MessageBox.Show($"Sao lưu CSDL thành công!\nFile backup: {file}", "Sao lưu hoàn tất",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
