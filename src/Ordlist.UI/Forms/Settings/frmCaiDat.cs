using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Ordlist.Core.Entities;

namespace Ordlist.UI.Forms.Settings
{
    /// <summary>
    /// Giao diện 7 (Chức năng 5): Cài đặt thông tin quán, file mẫu .docx & Sao lưu CSDL SQLite.
    /// </summary>
    public class frmCaiDat : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;

        private readonly TextBox txtStoreName = new();
        private readonly TextBox txtAddress = new();
        private readonly TextBox txtPhone = new();
        private readonly TextBox txtEmail = new();
        private readonly TextBox txtDocxTemplate = new();
        private readonly NumericUpDown nudDefaultVat = new();
        private readonly Label lblDbInfo = new();

        public frmCaiDat(AppServices services, User currentUser)
        {
            _services = services;
            _currentUser = currentUser;
            BuildUi();
            LoadSettings();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            var grpStore = new GroupBox
            {
                Text = "Thông tin quán & Biểu mẫu xuất .docx",
                Location = new Point(15, 15),
                Size = new Size(760, 320),
                BackColor = Color.White
            };

            int y = 38;
            grpStore.Controls.Add(new Label { Text = "Tên quán (*):", Location = new Point(22, y), AutoSize = true });
            txtStoreName.Location = new Point(185, y - 3);
            txtStoreName.Width = 530;

            y += 42;
            grpStore.Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(22, y), AutoSize = true });
            txtAddress.Location = new Point(185, y - 3);
            txtAddress.Width = 530;

            y += 42;
            grpStore.Controls.Add(new Label { Text = "Số điện thoại:", Location = new Point(22, y), AutoSize = true });
            txtPhone.Location = new Point(185, y - 3);
            txtPhone.Width = 220;

            grpStore.Controls.Add(new Label { Text = "Email:", Location = new Point(425, y), AutoSize = true });
            txtEmail.Location = new Point(480, y - 3);
            txtEmail.Width = 235;

            y += 42;
            grpStore.Controls.Add(new Label { Text = "VAT mặc định (%):", Location = new Point(22, y), AutoSize = true });
            nudDefaultVat.Location = new Point(185, y - 3);
            nudDefaultVat.Width = 100;
            nudDefaultVat.Maximum = 30;
            nudDefaultVat.DecimalPlaces = 1;

            y += 42;
            grpStore.Controls.Add(new Label { Text = "File mẫu .docx:", Location = new Point(22, y), AutoSize = true });
            txtDocxTemplate.Location = new Point(185, y - 3);
            txtDocxTemplate.Width = 420;
            txtDocxTemplate.PlaceholderText = "(Để trống để dùng biểu mẫu chuẩn tích hợp sẵn)";

            var btnBrowseTpl = new Button { Text = "Chọn file...", Location = new Point(615, y - 5), Size = new Size(100, 30), FlatStyle = FlatStyle.Flat };
            btnBrowseTpl.Click += (s, e) =>
            {
                using var ofd = new OpenFileDialog { Filter = "Word Document (*.docx)|*.docx" };
                if (ofd.ShowDialog() == DialogResult.OK) txtDocxTemplate.Text = ofd.FileName;
            };

            y += 50;
            var btnSave = new Button
            {
                Text = "Lưu cấu hình",
                Location = new Point(185, y),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(31, 78, 121),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = _currentUser.IsAdmin
            };
            btnSave.Click += BtnSave_Click;

            grpStore.Controls.AddRange(new Control[]
            {
                txtStoreName, txtAddress, txtPhone, txtEmail,
                nudDefaultVat, txtDocxTemplate, btnBrowseTpl, btnSave
            });

            var grpDb = new GroupBox
            {
                Text = "Cơ sở dữ liệu SQLite cục bộ & Sao lưu",
                Location = new Point(15, 350),
                Size = new Size(760, 140),
                BackColor = Color.White
            };

            lblDbInfo.Location = new Point(22, 34);
            lblDbInfo.Size = new Size(710, 42);
            lblDbInfo.Text = $"Đường dẫn CSDL: {_services.Db.DatabasePath}";

            var btnBackup = new Button
            {
                Text = "Sao lưu CSDL ngay (.db)",
                Location = new Point(22, 82),
                Size = new Size(210, 38),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBackup.Click += BtnBackup_Click;

            grpDb.Controls.AddRange(new Control[] { lblDbInfo, btnBackup });

            Controls.Add(grpStore);
            Controls.Add(grpDb);
        }

        private void LoadSettings()
        {
            var s = _services.Settings.GetSettings();
            txtStoreName.Text = s.StoreName;
            txtAddress.Text = s.Address;
            txtPhone.Text = s.Phone;
            txtEmail.Text = s.Email;
            txtDocxTemplate.Text = s.DocxTemplatePath;
            nudDefaultVat.Value = Math.Min(nudDefaultVat.Maximum, Math.Max(0, s.DefaultVatPercent));
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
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

        private void BtnBackup_Click(object? sender, EventArgs e)
        {
            string backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
            string file = _services.Settings.BackupDatabase(backupDir);
            MessageBox.Show($"Sao lưu CSDL thành công!\nFile backup: {file}", "Sao lưu hoàn tất",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
