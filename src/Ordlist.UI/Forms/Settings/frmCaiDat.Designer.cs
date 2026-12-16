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
            this.grpStore = new System.Windows.Forms.GroupBox();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.txtStoreName = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblVat = new System.Windows.Forms.Label();
            this.nudDefaultVat = new System.Windows.Forms.NumericUpDown();
            this.lblDocxTemplate = new System.Windows.Forms.Label();
            this.txtDocxTemplate = new System.Windows.Forms.TextBox();
            this.btnBrowseTpl = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpDb = new System.Windows.Forms.GroupBox();
            this.lblDbInfo = new System.Windows.Forms.Label();
            this.btnBackup = new System.Windows.Forms.Button();
            this.grpStore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultVat)).BeginInit();
            this.grpDb.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpStore
            // 
            this.grpStore.BackColor = System.Drawing.Color.White;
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
            this.grpStore.Location = new System.Drawing.Point(15, 15);
            this.grpStore.Name = "grpStore";
            this.grpStore.Size = new System.Drawing.Size(760, 320);
            this.grpStore.TabIndex = 0;
            this.grpStore.TabStop = false;
            this.grpStore.Text = "Thông tin quán & Biểu mẫu xuất .docx";
            // 
            // lblStoreName
            // 
            this.lblStoreName.AutoSize = true;
            this.lblStoreName.Location = new System.Drawing.Point(22, 38);
            this.lblStoreName.Name = "lblStoreName";
            this.lblStoreName.Size = new System.Drawing.Size(87, 19);
            this.lblStoreName.TabIndex = 0;
            this.lblStoreName.Text = "Tên quán (*):";
            // 
            // txtStoreName
            // 
            this.txtStoreName.Location = new System.Drawing.Point(185, 35);
            this.txtStoreName.Name = "txtStoreName";
            this.txtStoreName.Size = new System.Drawing.Size(530, 25);
            this.txtStoreName.TabIndex = 1;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(22, 80);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(57, 19);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Địa chỉ:";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(185, 77);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(530, 25);
            this.txtAddress.TabIndex = 3;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(22, 122);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(96, 19);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "Số điện thoại:";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(185, 119);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(220, 25);
            this.txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(425, 122);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(45, 19);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(480, 119);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(235, 25);
            this.txtEmail.TabIndex = 7;
            // 
            // lblVat
            // 
            this.lblVat.AutoSize = true;
            this.lblVat.Location = new System.Drawing.Point(22, 164);
            this.lblVat.Name = "lblVat";
            this.lblVat.Size = new System.Drawing.Size(123, 19);
            this.lblVat.TabIndex = 8;
            this.lblVat.Text = "VAT mặc định (%):";
            // 
            // nudDefaultVat
            // 
            this.nudDefaultVat.DecimalPlaces = 1;
            this.nudDefaultVat.Location = new System.Drawing.Point(185, 161);
            this.nudDefaultVat.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudDefaultVat.Name = "nudDefaultVat";
            this.nudDefaultVat.Size = new System.Drawing.Size(100, 25);
            this.nudDefaultVat.TabIndex = 9;
            // 
            // lblDocxTemplate
            // 
            this.lblDocxTemplate.AutoSize = true;
            this.lblDocxTemplate.Location = new System.Drawing.Point(22, 206);
            this.lblDocxTemplate.Name = "lblDocxTemplate";
            this.lblDocxTemplate.Size = new System.Drawing.Size(104, 19);
            this.lblDocxTemplate.TabIndex = 10;
            this.lblDocxTemplate.Text = "File mẫu .docx:";
            // 
            // txtDocxTemplate
            // 
            this.txtDocxTemplate.Location = new System.Drawing.Point(185, 203);
            this.txtDocxTemplate.Name = "txtDocxTemplate";
            this.txtDocxTemplate.PlaceholderText = "(Để trống để dùng biểu mẫu chuẩn tích hợp sẵn)";
            this.txtDocxTemplate.Size = new System.Drawing.Size(420, 25);
            this.txtDocxTemplate.TabIndex = 11;
            // 
            // btnBrowseTpl
            // 
            this.btnBrowseTpl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseTpl.Location = new System.Drawing.Point(615, 201);
            this.btnBrowseTpl.Name = "btnBrowseTpl";
            this.btnBrowseTpl.Size = new System.Drawing.Size(100, 30);
            this.btnBrowseTpl.TabIndex = 12;
            this.btnBrowseTpl.Text = "Chọn file...";
            this.btnBrowseTpl.UseVisualStyleBackColor = true;
            this.btnBrowseTpl.Click += new System.EventHandler(this.btnBrowseTpl_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(185, 256);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(160, 38);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Lưu cấu hình";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpDb
            // 
            this.grpDb.BackColor = System.Drawing.Color.White;
            this.grpDb.Controls.Add(this.btnBackup);
            this.grpDb.Controls.Add(this.lblDbInfo);
            this.grpDb.Location = new System.Drawing.Point(15, 350);
            this.grpDb.Name = "grpDb";
            this.grpDb.Size = new System.Drawing.Size(760, 140);
            this.grpDb.TabIndex = 1;
            this.grpDb.TabStop = false;
            this.grpDb.Text = "Cơ sở dữ liệu SQLite cục bộ & Sao lưu";
            // 
            // lblDbInfo
            // 
            this.lblDbInfo.Location = new System.Drawing.Point(22, 34);
            this.lblDbInfo.Name = "lblDbInfo";
            this.lblDbInfo.Size = new System.Drawing.Size(710, 42);
            this.lblDbInfo.TabIndex = 0;
            this.lblDbInfo.Text = "Đường dẫn CSDL: Data\\ordlist.db";
            // 
            // btnBackup
            // 
            this.btnBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.Location = new System.Drawing.Point(22, 82);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(210, 38);
            this.btnBackup.TabIndex = 1;
            this.btnBackup.Text = "Sao lưu CSDL ngay (.db)";
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // frmCaiDat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(820, 520);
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

        private System.Windows.Forms.GroupBox grpStore;
        private System.Windows.Forms.Label lblStoreName;
        private System.Windows.Forms.TextBox txtStoreName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblVat;
        private System.Windows.Forms.NumericUpDown nudDefaultVat;
        private System.Windows.Forms.Label lblDocxTemplate;
        private System.Windows.Forms.TextBox txtDocxTemplate;
        private System.Windows.Forms.Button btnBrowseTpl;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox grpDb;
        private System.Windows.Forms.Label lblDbInfo;
        private System.Windows.Forms.Button btnBackup;
    }
}
