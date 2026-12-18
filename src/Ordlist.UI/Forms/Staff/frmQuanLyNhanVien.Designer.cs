namespace Ordlist.UI.Forms.Staff
{
    partial class frmQuanLyNhanVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpEdit = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnDeactivate = new Guna.UI2.WinForms.Guna2Button();
            this.btnResetPass = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnNew = new Guna.UI2.WinForms.Guna2Button();
            this.chkActive = new Guna.UI2.WinForms.Guna2CheckBox();
            this.cboRole = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.dgvUsers = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // grpEdit
            // 
            this.grpEdit.BorderColor = System.Drawing.Color.FromArgb(213, 220, 230);
            this.grpEdit.BorderRadius = 10;
            this.grpEdit.Controls.Add(this.btnDeactivate);
            this.grpEdit.Controls.Add(this.btnResetPass);
            this.grpEdit.Controls.Add(this.btnSave);
            this.grpEdit.Controls.Add(this.btnNew);
            this.grpEdit.Controls.Add(this.chkActive);
            this.grpEdit.Controls.Add(this.cboRole);
            this.grpEdit.Controls.Add(this.lblRole);
            this.grpEdit.Controls.Add(this.txtPassword);
            this.grpEdit.Controls.Add(this.lblPassword);
            this.grpEdit.Controls.Add(this.txtFullName);
            this.grpEdit.Controls.Add(this.lblFullName);
            this.grpEdit.Controls.Add(this.txtUsername);
            this.grpEdit.Controls.Add(this.lblUsername);
            this.grpEdit.CustomBorderColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.grpEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpEdit.FillColor = System.Drawing.Color.White;
            this.grpEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpEdit.ForeColor = System.Drawing.Color.White;
            this.grpEdit.Location = new System.Drawing.Point(680, 0);
            this.grpEdit.Name = "grpEdit";
            this.grpEdit.Size = new System.Drawing.Size(360, 600);
            this.grpEdit.TabIndex = 0;
            this.grpEdit.Text = "Thông tin tài khoản & Cấp lại mật khẩu";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblUsername.Location = new System.Drawing.Point(18, 60);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(96, 15);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Tên đăng nhập (*):";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderRadius = 6;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUsername.Location = new System.Drawing.Point(18, 80);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "vd: nv_phucvu01";
            this.txtUsername.Size = new System.Drawing.Size(322, 34);
            this.txtUsername.TabIndex = 1;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblFullName.Location = new System.Drawing.Point(18, 126);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(92, 15);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Họ tên nhân viên:";
            // 
            // txtFullName
            // 
            this.txtFullName.BorderRadius = 6;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFullName.Location = new System.Drawing.Point(18, 146);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Nhập họ tên đầy đủ...";
            this.txtFullName.Size = new System.Drawing.Size(322, 34);
            this.txtFullName.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblRole.Location = new System.Drawing.Point(18, 192);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(55, 15);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "Vai trò:";
            // 
            // cboRole
            // 
            this.cboRole.BorderRadius = 6;
            this.cboRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboRole.ItemHeight = 26;
            this.cboRole.Items.AddRange(new object[] { "Nhân viên (Staff)", "Quản lý (Admin)" });
            this.cboRole.Location = new System.Drawing.Point(18, 212);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(322, 32);
            this.cboRole.TabIndex = 5;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckedState.BorderRadius = 4;
            this.chkActive.CheckedState.FillColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.chkActive.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkActive.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.chkActive.Location = new System.Drawing.Point(18, 256);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(145, 19);
            this.chkActive.TabIndex = 6;
            this.chkActive.Text = "Tài khoản đang hoạt động";
            this.chkActive.UncheckedState.BorderRadius = 4;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblPassword.Location = new System.Drawing.Point(18, 290);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(185, 15);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Mật khẩu mới (tạo mới / cấp lại):";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderRadius = 6;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(18, 310);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Tối thiểu 6 ký tự...";
            this.txtPassword.Size = new System.Drawing.Size(322, 34);
            this.txtPassword.TabIndex = 8;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnNew
            // 
            this.btnNew.BorderColor = System.Drawing.Color.FromArgb(206, 214, 224);
            this.btnNew.BorderRadius = 8;
            this.btnNew.BorderThickness = 1;
            this.btnNew.FillColor = System.Drawing.Color.White;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnNew.Location = new System.Drawing.Point(18, 366);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 38);
            this.btnNew.TabIndex = 9;
            this.btnNew.Text = "+ Tạo mới";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 8;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(128, 366);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(212, 38);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Lưu thông tin tài khoản";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnResetPass
            // 
            this.btnResetPass.BorderRadius = 8;
            this.btnResetPass.FillColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.btnResetPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetPass.ForeColor = System.Drawing.Color.White;
            this.btnResetPass.Location = new System.Drawing.Point(18, 416);
            this.btnResetPass.Name = "btnResetPass";
            this.btnResetPass.Size = new System.Drawing.Size(322, 40);
            this.btnResetPass.TabIndex = 11;
            this.btnResetPass.Text = "Cấp lại mật khẩu cho TK đang chọn";
            this.btnResetPass.Click += new System.EventHandler(this.btnResetPass_Click);
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.BorderRadius = 8;
            this.btnDeactivate.FillColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDeactivate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeactivate.ForeColor = System.Drawing.Color.White;
            this.btnDeactivate.Location = new System.Drawing.Point(18, 468);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(322, 38);
            this.btnDeactivate.TabIndex = 12;
            this.btnDeactivate.Text = "Khóa / Vô hiệu hóa tài khoản";
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(245, 249, 253);
            this.dgvUsers.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUsers.ColumnHeadersHeight = 36;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId, this.colUsername, this.colFullName, this.colRole, this.colActive, this.colCreated});
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(214, 234, 248);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 54, 86);
            this.dgvUsers.DefaultCellStyle = rowStyle;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(231, 236, 242);
            this.dgvUsers.Location = new System.Drawing.Point(0, 0);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 30;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(680, 600);
            this.dgvUsers.TabIndex = 1;
            this.dgvUsers.SelectionChanged += new System.EventHandler(this.dgvUsers_SelectionChanged);
            // 
            // colId
            // 
            this.colId.FillWeight = 35F;
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            // 
            // colUsername
            // 
            this.colUsername.HeaderText = "Tên đăng nhập";
            this.colUsername.Name = "colUsername";
            // 
            // colFullName
            // 
            this.colFullName.FillWeight = 140F;
            this.colFullName.HeaderText = "Họ tên";
            this.colFullName.Name = "colFullName";
            // 
            // colRole
            // 
            this.colRole.HeaderText = "Vai trò";
            this.colRole.Name = "colRole";
            // 
            // colActive
            // 
            this.colActive.HeaderText = "Trạng thái";
            this.colActive.Name = "colActive";
            // 
            // colCreated
            // 
            this.colCreated.HeaderText = "Ngày tạo";
            this.colCreated.Name = "colCreated";
            // 
            // frmQuanLyNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            this.ClientSize = new System.Drawing.Size(1040, 600);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.grpEdit);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmQuanLyNhanVien";
            this.Text = "Quản lý Nhân viên & Cấp lại tài khoản";
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox grpEdit;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private System.Windows.Forms.Label lblRole;
        private Guna.UI2.WinForms.Guna2ComboBox cboRole;
        private Guna.UI2.WinForms.Guna2CheckBox chkActive;
        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2Button btnNew;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnResetPass;
        private Guna.UI2.WinForms.Guna2Button btnDeactivate;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreated;
    }
}
