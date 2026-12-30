namespace Ordlist.UI.Forms.Main
{
    partial class frmLogin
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
            this.pnlLeftBanner = new Ordlist.UI.Forms.Main.KhungGioiThieu();
            this.pnlRightLogin = new System.Windows.Forms.Panel();
            this.lblFooterInfo = new System.Windows.Forms.Label();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.btnSangToi = new System.Windows.Forms.Button();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.lnkQuenMatKhau = new System.Windows.Forms.LinkLabel();
            this.chkGhiNho = new System.Windows.Forms.CheckBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.lblLoginSub = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.pnlLeftBanner.SuspendLayout();
            this.pnlRightLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeftBanner
            // 
            this.pnlLeftBanner.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftBanner.Name = "pnlLeftBanner";
            this.pnlLeftBanner.Size = new System.Drawing.Size(410, 540);
            this.pnlLeftBanner.TabIndex = 0;
            // 
            // pnlRightLogin
            // 
            this.pnlRightLogin.Controls.Add(this.lblFooterInfo);
            this.pnlRightLogin.Controls.Add(this.lblThongBao);
            this.pnlRightLogin.Controls.Add(this.btnSangToi);
            this.pnlRightLogin.Controls.Add(this.btnDangNhap);
            this.pnlRightLogin.Controls.Add(this.lnkQuenMatKhau);
            this.pnlRightLogin.Controls.Add(this.chkGhiNho);
            this.pnlRightLogin.Controls.Add(this.txtMatKhau);
            this.pnlRightLogin.Controls.Add(this.lblMatKhau);
            this.pnlRightLogin.Controls.Add(this.txtTaiKhoan);
            this.pnlRightLogin.Controls.Add(this.lblTaiKhoan);
            this.pnlRightLogin.Controls.Add(this.lblLoginSub);
            this.pnlRightLogin.Controls.Add(this.lblBrandName);
            this.pnlRightLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightLogin.Location = new System.Drawing.Point(410, 0);
            this.pnlRightLogin.Name = "pnlRightLogin";
            this.pnlRightLogin.Size = new System.Drawing.Size(470, 540);
            this.pnlRightLogin.TabIndex = 1;
            // 
            // lblFooterInfo
            // 
            this.lblFooterInfo.AutoSize = true;
            this.lblFooterInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooterInfo.Location = new System.Drawing.Point(48, 498);
            this.lblFooterInfo.Name = "lblFooterInfo";
            this.lblFooterInfo.Size = new System.Drawing.Size(256, 15);
            this.lblFooterInfo.TabIndex = 12;
            this.lblFooterInfo.Text = "Chưa có tài khoản? Liên hệ chủ quán để được cấp.";
            // 
            // lblThongBao
            // 
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongBao.Location = new System.Drawing.Point(48, 408);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(344, 72);
            this.lblThongBao.TabIndex = 11;
            // 
            // btnSangToi
            // 
            this.btnSangToi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSangToi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSangToi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSangToi.Location = new System.Drawing.Point(296, 16);
            this.btnSangToi.Name = "btnSangToi";
            this.btnSangToi.Size = new System.Drawing.Size(128, 28);
            this.btnSangToi.TabIndex = 13;
            this.btnSangToi.UseVisualStyleBackColor = false;
            this.btnSangToi.Click += new System.EventHandler(this.btnSangToi_Click);
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.Location = new System.Drawing.Point(48, 354);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(344, 44);
            this.btnDangNhap.TabIndex = 10;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // lnkQuenMatKhau
            // 
            this.lnkQuenMatKhau.AutoSize = true;
            this.lnkQuenMatKhau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkQuenMatKhau.Location = new System.Drawing.Point(295, 308);
            this.lnkQuenMatKhau.Name = "lnkQuenMatKhau";
            this.lnkQuenMatKhau.Size = new System.Drawing.Size(97, 15);
            this.lnkQuenMatKhau.TabIndex = 9;
            this.lnkQuenMatKhau.TabStop = true;
            this.lnkQuenMatKhau.Text = "Quên mật khẩu?";
            this.lnkQuenMatKhau.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkQuenMatKhau_LinkClicked);
            // 
            // chkGhiNho
            // 
            this.chkGhiNho.AutoSize = true;
            this.chkGhiNho.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkGhiNho.Location = new System.Drawing.Point(48, 307);
            this.chkGhiNho.Name = "chkGhiNho";
            this.chkGhiNho.Size = new System.Drawing.Size(134, 19);
            this.chkGhiNho.TabIndex = 7;
            this.chkGhiNho.Text = "Ghi nhớ tên đăng nhập";
            this.chkGhiNho.UseVisualStyleBackColor = true;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhau.Location = new System.Drawing.Point(48, 260);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(344, 27);
            this.txtMatKhau.TabIndex = 6;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMatKhau.Location = new System.Drawing.Point(48, 236);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(68, 17);
            this.lblMatKhau.TabIndex = 5;
            this.lblMatKhau.Text = "Mật khẩu";
            // 
            // txtTaiKhoan
            // 
            this.txtTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTaiKhoan.Location = new System.Drawing.Point(48, 186);
            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.Size = new System.Drawing.Size(344, 27);
            this.txtTaiKhoan.TabIndex = 4;
            // 
            // lblTaiKhoan
            // 
            this.lblTaiKhoan.AutoSize = true;
            this.lblTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTaiKhoan.Location = new System.Drawing.Point(48, 162);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Size = new System.Drawing.Size(172, 17);
            this.lblTaiKhoan.TabIndex = 3;
            this.lblTaiKhoan.Text = "Tên đăng nhập";
            // 
            // lblLoginSub
            // 
            this.lblLoginSub.AutoSize = true;
            this.lblLoginSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoginSub.Location = new System.Drawing.Point(48, 114);
            this.lblLoginSub.Name = "lblLoginSub";
            this.lblLoginSub.Size = new System.Drawing.Size(262, 17);
            this.lblLoginSub.TabIndex = 2;
            this.lblLoginSub.Text = "Đăng nhập bằng tài khoản chủ quán cấp";
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.Location = new System.Drawing.Point(104, 62);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(113, 40);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Text = "Đăng nhập";
            // 
            // frmLogin
            // 
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(880, 540);
            this.Controls.Add(this.pnlRightLogin);
            this.Controls.Add(this.pnlLeftBanner);
            this.MinimumSize = new System.Drawing.Size(420, 440);
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ordlist - Đăng nhập";
            this.pnlLeftBanner.ResumeLayout(false);
            this.pnlLeftBanner.PerformLayout();
            this.pnlRightLogin.ResumeLayout(false);
            this.pnlRightLogin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Ordlist.UI.Forms.Main.KhungGioiThieu pnlLeftBanner;
        private System.Windows.Forms.Panel pnlRightLogin;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblLoginSub;
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkGhiNho;
        private System.Windows.Forms.LinkLabel lnkQuenMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Button btnSangToi;
        private System.Windows.Forms.Label lblFooterInfo;
    }
}
