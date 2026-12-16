namespace Ordlist
{
    partial class frmCaiDat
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpCaiDat = new System.Windows.Forms.GroupBox();
            this.lblTenQuan = new System.Windows.Forms.Label();
            this.txtTenQuan = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDienThoai = new System.Windows.Forms.Label();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblVAT = new System.Windows.Forms.Label();
            this.nudVAT = new System.Windows.Forms.NumericUpDown();
            this.lblMauDocx = new System.Windows.Forms.Label();
            this.txtMauDocx = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpCaiDat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVAT)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(740, 48);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "CÀI ĐẶT THÔNG TIN QUÁN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCaiDat
            // 
            this.grpCaiDat.Controls.Add(this.txtMauDocx);
            this.grpCaiDat.Controls.Add(this.lblMauDocx);
            this.grpCaiDat.Controls.Add(this.nudVAT);
            this.grpCaiDat.Controls.Add(this.lblVAT);
            this.grpCaiDat.Controls.Add(this.txtEmail);
            this.grpCaiDat.Controls.Add(this.lblEmail);
            this.grpCaiDat.Controls.Add(this.txtDienThoai);
            this.grpCaiDat.Controls.Add(this.lblDienThoai);
            this.grpCaiDat.Controls.Add(this.txtDiaChi);
            this.grpCaiDat.Controls.Add(this.lblDiaChi);
            this.grpCaiDat.Controls.Add(this.txtTenQuan);
            this.grpCaiDat.Controls.Add(this.lblTenQuan);
            this.grpCaiDat.Location = new System.Drawing.Point(24, 60);
            this.grpCaiDat.Name = "grpCaiDat";
            this.grpCaiDat.Size = new System.Drawing.Size(690, 235);
            this.grpCaiDat.TabIndex = 1;
            this.grpCaiDat.TabStop = false;
            this.grpCaiDat.Text = "Thông tin in trên phiếu .docx";
            // 
            // lblTenQuan
            // 
            this.lblTenQuan.AutoSize = true;
            this.lblTenQuan.Location = new System.Drawing.Point(20, 30);
            this.lblTenQuan.Name = "lblTenQuan";
            this.lblTenQuan.Size = new System.Drawing.Size(58, 13);
            this.lblTenQuan.TabIndex = 0;
            this.lblTenQuan.Text = "Tên quán:";
            // 
            // txtTenQuan
            // 
            this.txtTenQuan.Location = new System.Drawing.Point(145, 27);
            this.txtTenQuan.Name = "txtTenQuan";
            this.txtTenQuan.Size = new System.Drawing.Size(510, 20);
            this.txtTenQuan.TabIndex = 1;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new System.Drawing.Point(20, 64);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(43, 13);
            this.lblDiaChi.TabIndex = 2;
            this.lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(145, 61);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(510, 20);
            this.txtDiaChi.TabIndex = 3;
            // 
            // lblDienThoai
            // 
            this.lblDienThoai.AutoSize = true;
            this.lblDienThoai.Location = new System.Drawing.Point(20, 98);
            this.lblDienThoai.Name = "lblDienThoai";
            this.lblDienThoai.Size = new System.Drawing.Size(61, 13);
            this.lblDienThoai.TabIndex = 4;
            this.lblDienThoai.Text = "Điện thoại:";
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.Location = new System.Drawing.Point(145, 95);
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Size = new System.Drawing.Size(200, 20);
            this.txtDienThoai.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(365, 98);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(35, 13);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(415, 95);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(240, 20);
            this.txtEmail.TabIndex = 7;
            // 
            // lblVAT
            // 
            this.lblVAT.AutoSize = true;
            this.lblVAT.Location = new System.Drawing.Point(20, 132);
            this.lblVAT.Name = "lblVAT";
            this.lblVAT.Size = new System.Drawing.Size(96, 13);
            this.lblVAT.TabIndex = 8;
            this.lblVAT.Text = "VAT mặc định (%):";
            // 
            // nudVAT
            // 
            this.nudVAT.DecimalPlaces = 1;
            this.nudVAT.Location = new System.Drawing.Point(145, 130);
            this.nudVAT.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudVAT.Name = "nudVAT";
            this.nudVAT.Size = new System.Drawing.Size(100, 20);
            this.nudVAT.TabIndex = 9;
            // 
            // lblMauDocx
            // 
            this.lblMauDocx.AutoSize = true;
            this.lblMauDocx.Location = new System.Drawing.Point(20, 168);
            this.lblMauDocx.Name = "lblMauDocx";
            this.lblMauDocx.Size = new System.Drawing.Size(112, 13);
            this.lblMauDocx.TabIndex = 10;
            this.lblMauDocx.Text = "Đường dẫn mẫu .docx:";
            // 
            // txtMauDocx
            // 
            this.txtMauDocx.Location = new System.Drawing.Point(145, 165);
            this.txtMauDocx.Name = "txtMauDocx";
            this.txtMauDocx.Size = new System.Drawing.Size(510, 20);
            this.txtMauDocx.TabIndex = 11;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(500, 310);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 32);
            this.btnLuu.TabIndex = 2;
            this.btnLuu.Text = "Lưu cài đặt";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(614, 310);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 32);
            this.btnThoat.TabIndex = 3;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmCaiDat
            // 
            this.ClientSize = new System.Drawing.Size(740, 365);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpCaiDat);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmCaiDat";
            this.Text = "Cài đặt thông tin quán";
            this.Load += new System.EventHandler(this.frmCaiDat_Load);
            this.grpCaiDat.ResumeLayout(false);
            this.grpCaiDat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVAT)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpCaiDat;
        private System.Windows.Forms.Label lblTenQuan;
        private System.Windows.Forms.TextBox txtTenQuan;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblDienThoai;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblVAT;
        private System.Windows.Forms.NumericUpDown nudVAT;
        private System.Windows.Forms.Label lblMauDocx;
        private System.Windows.Forms.TextBox txtMauDocx;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnThoat;
    }
}
