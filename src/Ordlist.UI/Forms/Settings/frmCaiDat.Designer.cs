namespace Ordlist.UI.Forms.Settings
{
    partial class frmCaiDat
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpStore = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.txtStoreName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblVat = new System.Windows.Forms.Label();
            this.nudDefaultVat = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblDocxTemplate = new System.Windows.Forms.Label();
            this.txtDocxTemplate = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnBrowseTpl = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.grpDb = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblDbInfo = new System.Windows.Forms.Label();
            this.btnBackup = new Guna.UI2.WinForms.Guna2Button();
            this.grpStore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultVat)).BeginInit();
            this.grpDb.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpStore
            // 
            this.grpStore.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.grpStore.BorderRadius = 10;
            this.grpStore.Controls.Add(this.btnSave);
            this.grpStore.Controls.Add(this.btnBrowseTpl);
            this.grpStore.Controls.Add(this.txtDocxTemplate);
            this.grpStore.Controls.Add(this.lblDocxTemplate);
            this.grpStore.Controls.Add(this.nudDefaultVat);
            this.grpStore.Controls.Add(this.lblVat);
            this.grpStore.Controls.Add(this.txtEmail);
            this.grpStore.Controls.Add(this.lblEmail);
            this.grpStore.Controls.Add(this.txtPhone);
            this.grpStore.Controls.Add(this.lblPhone);
            this.grpStore.Controls.Add(this.txtAddress);
            this.grpStore.Controls.Add(this.lblAddress);
            this.grpStore.Controls.Add(this.txtStoreName);
            this.grpStore.Controls.Add(this.lblStoreName);
            this.grpStore.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.grpStore.FillColor = System.Drawing.Color.White;
            this.grpStore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpStore.ForeColor = System.Drawing.Color.White;
            this.grpStore.Location = new System.Drawing.Point(15, 15);
            this.grpStore.Name = "grpStore";
            this.grpStore.Size = new System.Drawing.Size(780, 360);
            this.grpStore.TabIndex = 0;
            this.grpStore.Text = "Thông tin quán & Biểu mẫu xuất .docx";
            // 
            // lblStoreName
            // 
            this.lblStoreName.AutoSize = true;
            this.lblStoreName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStoreName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblStoreName.Location = new System.Drawing.Point(22, 62);
            this.lblStoreName.Name = "lblStoreName";
            this.lblStoreName.Size = new System.Drawing.Size(87, 17);
            this.lblStoreName.TabIndex = 0;
            this.lblStoreName.Text = "Tên quán (*):";
            // 
            // txtStoreName
            // 
            this.txtStoreName.BorderRadius = 6;
            this.txtStoreName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtStoreName.Location = new System.Drawing.Point(185, 56);
            this.txtStoreName.Name = "txtStoreName";
            this.txtStoreName.Size = new System.Drawing.Size(555, 32);
            this.txtStoreName.TabIndex = 1;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblAddress.Location = new System.Drawing.Point(22, 108);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(57, 17);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Địa chỉ:";
            // 
            // txtAddress
            // 
            this.txtAddress.BorderRadius = 6;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAddress.Location = new System.Drawing.Point(185, 102);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(555, 32);
            this.txtAddress.TabIndex = 3;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPhone.Location = new System.Drawing.Point(22, 154);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(96, 17);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "Số điện thoại:";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderRadius = 6;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhone.Location = new System.Drawing.Point(185, 148);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(220, 32);
            this.txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblEmail.Location = new System.Drawing.Point(425, 154);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(45, 17);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderRadius = 6;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(480, 148);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(260, 32);
            this.txtEmail.TabIndex = 7;
            // 
            // lblVat
            // 
            this.lblVat.AutoSize = true;
            this.lblVat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblVat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblVat.Location = new System.Drawing.Point(22, 200);
            this.lblVat.Name = "lblVat";
            this.lblVat.Size = new System.Drawing.Size(123, 17);
            this.lblVat.TabIndex = 8;
            this.lblVat.Text = "VAT mặc định (%):";
            // 
            // nudDefaultVat
            // 
            this.nudDefaultVat.BorderRadius = 6;
            this.nudDefaultVat.DecimalPlaces = 1;
            this.nudDefaultVat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudDefaultVat.Location = new System.Drawing.Point(185, 194);
            this.nudDefaultVat.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudDefaultVat.Name = "nudDefaultVat";
            this.nudDefaultVat.Size = new System.Drawing.Size(115, 32);
            this.nudDefaultVat.TabIndex = 9;
            this.nudDefaultVat.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            // 
            // lblDocxTemplate
            // 
            this.lblDocxTemplate.AutoSize = true;
            this.lblDocxTemplate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDocxTemplate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDocxTemplate.Location = new System.Drawing.Point(22, 246);
            this.lblDocxTemplate.Name = "lblDocxTemplate";
            this.lblDocxTemplate.Size = new System.Drawing.Size(104, 17);
            this.lblDocxTemplate.TabIndex = 10;
            this.lblDocxTemplate.Text = "File mẫu .docx:";
            // 
            // txtDocxTemplate
            // 
            this.txtDocxTemplate.BorderRadius = 6;
            this.txtDocxTemplate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDocxTemplate.Location = new System.Drawing.Point(185, 240);
            this.txtDocxTemplate.Name = "txtDocxTemplate";
            this.txtDocxTemplate.PlaceholderText = "(Để trống để dùng biểu mẫu chuẩn tích hợp sẵn)";
            this.txtDocxTemplate.Size = new System.Drawing.Size(440, 32);
            this.txtDocxTemplate.TabIndex = 11;
            // 
            // btnBrowseTpl
            // 
            this.btnBrowseTpl.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
            this.btnBrowseTpl.BorderRadius = 6;
            this.btnBrowseTpl.BorderThickness = 1;
            this.btnBrowseTpl.FillColor = System.Drawing.Color.White;
            this.btnBrowseTpl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseTpl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnBrowseTpl.Location = new System.Drawing.Point(635, 240);
            this.btnBrowseTpl.Name = "btnBrowseTpl";
            this.btnBrowseTpl.Size = new System.Drawing.Size(105, 32);
            this.btnBrowseTpl.TabIndex = 12;
            this.btnBrowseTpl.Text = "Chọn file...";
            this.btnBrowseTpl.Click += new System.EventHandler(this.btnBrowseTpl_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 8;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSave.Location = new System.Drawing.Point(185, 294);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(175, 40);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Lưu cấu hình";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpDb
            // 
            this.grpDb.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.grpDb.BorderRadius = 10;
            this.grpDb.Controls.Add(this.btnBackup);
            this.grpDb.Controls.Add(this.lblDbInfo);
            this.grpDb.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.grpDb.FillColor = System.Drawing.Color.White;
            this.grpDb.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpDb.ForeColor = System.Drawing.Color.White;
            this.grpDb.Location = new System.Drawing.Point(15, 390);
            this.grpDb.Name = "grpDb";
            this.grpDb.Size = new System.Drawing.Size(780, 155);
            this.grpDb.TabIndex = 1;
            this.grpDb.Text = "Cơ sở dữ liệu SQLite cục bộ & Sao lưu";
            // 
            // lblDbInfo
            // 
            this.lblDbInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDbInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDbInfo.Location = new System.Drawing.Point(22, 56);
            this.lblDbInfo.Name = "lblDbInfo";
            this.lblDbInfo.Size = new System.Drawing.Size(730, 32);
            this.lblDbInfo.TabIndex = 0;
            this.lblDbInfo.Text = "Đường dẫn CSDL: Data\\ordlist.db";
            // 
            // btnBackup
            // 
            this.btnBackup.BorderRadius = 8;
            this.btnBackup.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnBackup.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnBackup.Location = new System.Drawing.Point(22, 96);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(225, 40);
            this.btnBackup.TabIndex = 1;
            this.btnBackup.Text = "Sao lưu CSDL ngay (.db)";
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // frmCaiDat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(830, 565);
            this.Controls.Add(this.grpDb);
            this.Controls.Add(this.grpStore);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmCaiDat";
            this.Text = "Cài đặt hệ thống & Sao lưu";
            this.grpStore.ResumeLayout(false);
            this.grpStore.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultVat)).EndInit();
            this.grpDb.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox grpStore;
        private System.Windows.Forms.Label lblStoreName;
        private Guna.UI2.WinForms.Guna2TextBox txtStoreName;
        private System.Windows.Forms.Label lblAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblVat;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudDefaultVat;
        private System.Windows.Forms.Label lblDocxTemplate;
        private Guna.UI2.WinForms.Guna2TextBox txtDocxTemplate;
        private Guna.UI2.WinForms.Guna2Button btnBrowseTpl;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2GroupBox grpDb;
        private System.Windows.Forms.Label lblDbInfo;
        private Guna.UI2.WinForms.Guna2Button btnBackup;
    }
}
