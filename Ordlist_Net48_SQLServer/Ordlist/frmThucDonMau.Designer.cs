namespace Ordlist
{
    partial class frmThucDonMau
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
            this.grpDanhSachMau = new System.Windows.Forms.GroupBox();
            this.lsvMau = new System.Windows.Forms.ListView();
            this.colMa = new System.Windows.Forms.ColumnHeader();
            this.colCode = new System.Windows.Forms.ColumnHeader();
            this.colTen = new System.Windows.Forms.ColumnHeader();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtTenMau = new System.Windows.Forms.TextBox();
            this.lblTenMau = new System.Windows.Forms.Label();
            this.txtMaCode = new System.Windows.Forms.TextBox();
            this.lblMaCode = new System.Windows.Forms.Label();
            this.grpMonTrongMau = new System.Windows.Forms.GroupBox();
            this.lsvChiTiet = new System.Windows.Forms.ListView();
            this.colMonId = new System.Windows.Forms.ColumnHeader();
            this.colMonTen = new System.Windows.Forms.ColumnHeader();
            this.colMonSL = new System.Windows.Forms.ColumnHeader();
            this.colMonGC = new System.Windows.Forms.ColumnHeader();
            this.btnBoMon = new System.Windows.Forms.Button();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.txtGhiChuMon = new System.Windows.Forms.TextBox();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.cboMonAn = new System.Windows.Forms.ComboBox();
            this.btnMoi = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpDanhSachMau.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            this.grpMonTrongMau.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(960, 48);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ COMBO / THỰC ĐƠN MẪU";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpDanhSachMau
            // 
            this.grpDanhSachMau.Controls.Add(this.lsvMau);
            this.grpDanhSachMau.Location = new System.Drawing.Point(14, 56);
            this.grpDanhSachMau.Name = "grpDanhSachMau";
            this.grpDanhSachMau.Size = new System.Drawing.Size(340, 470);
            this.grpDanhSachMau.TabIndex = 1;
            this.grpDanhSachMau.TabStop = false;
            this.grpDanhSachMau.Text = "Danh sách thực đơn mẫu";
            // 
            // lsvMau
            // 
            this.lsvMau.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colMa, this.colCode, this.colTen });
            this.lsvMau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvMau.FullRowSelect = true;
            this.lsvMau.GridLines = true;
            this.lsvMau.Location = new System.Drawing.Point(3, 16);
            this.lsvMau.MultiSelect = false;
            this.lsvMau.Name = "lsvMau";
            this.lsvMau.Size = new System.Drawing.Size(334, 451);
            this.lsvMau.TabIndex = 0;
            this.lsvMau.UseCompatibleStateImageBehavior = false;
            this.lsvMau.View = System.Windows.Forms.View.Details;
            this.lsvMau.SelectedIndexChanged += new System.EventHandler(this.lsvMau_SelectedIndexChanged);
            // 
            // colMa
            // 
            this.colMa.Text = "Mã";
            this.colMa.Width = 45;
            // 
            // colCode
            // 
            this.colCode.Text = "Mã code";
            this.colCode.Width = 95;
            // 
            // colTen
            // 
            this.colTen.Text = "Tên thực đơn mẫu";
            this.colTen.Width = 185;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.txtGhiChu);
            this.grpChiTiet.Controls.Add(this.lblGhiChu);
            this.grpChiTiet.Controls.Add(this.txtMoTa);
            this.grpChiTiet.Controls.Add(this.lblMoTa);
            this.grpChiTiet.Controls.Add(this.txtTenMau);
            this.grpChiTiet.Controls.Add(this.lblTenMau);
            this.grpChiTiet.Controls.Add(this.txtMaCode);
            this.grpChiTiet.Controls.Add(this.lblMaCode);
            this.grpChiTiet.Location = new System.Drawing.Point(364, 56);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(580, 128);
            this.grpChiTiet.TabIndex = 2;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblMaCode
            // 
            this.lblMaCode.AutoSize = true;
            this.lblMaCode.Location = new System.Drawing.Point(14, 24);
            this.lblMaCode.Name = "lblMaCode";
            this.lblMaCode.Size = new System.Drawing.Size(50, 13);
            this.lblMaCode.TabIndex = 0;
            this.lblMaCode.Text = "Mã mẫu:";
            // 
            // txtMaCode
            // 
            this.txtMaCode.Location = new System.Drawing.Point(100, 21);
            this.txtMaCode.Name = "txtMaCode";
            this.txtMaCode.Size = new System.Drawing.Size(150, 20);
            this.txtMaCode.TabIndex = 1;
            // 
            // lblTenMau
            // 
            this.lblTenMau.AutoSize = true;
            this.lblTenMau.Location = new System.Drawing.Point(265, 24);
            this.lblTenMau.Name = "lblTenMau";
            this.lblTenMau.Size = new System.Drawing.Size(54, 13);
            this.lblTenMau.TabIndex = 2;
            this.lblTenMau.Text = "Tên mẫu:";
            // 
            // txtTenMau
            // 
            this.txtTenMau.Location = new System.Drawing.Point(330, 21);
            this.txtTenMau.Name = "txtTenMau";
            this.txtTenMau.Size = new System.Drawing.Size(235, 20);
            this.txtTenMau.TabIndex = 3;
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Location = new System.Drawing.Point(14, 58);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(37, 13);
            this.lblMoTa.TabIndex = 4;
            this.lblMoTa.Text = "Mô tả:";
            // 
            // txtMoTa
            // 
            this.txtMoTa.Location = new System.Drawing.Point(100, 55);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(465, 20);
            this.txtMoTa.TabIndex = 5;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(14, 92);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(78, 13);
            this.lblGhiChu.TabIndex = 6;
            this.lblGhiChu.Text = "Ghi chú mẫu:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(100, 89);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(465, 20);
            this.txtGhiChu.TabIndex = 7;
            // 
            // grpMonTrongMau
            // 
            this.grpMonTrongMau.Controls.Add(this.lsvChiTiet);
            this.grpMonTrongMau.Controls.Add(this.btnBoMon);
            this.grpMonTrongMau.Controls.Add(this.btnThemMon);
            this.grpMonTrongMau.Controls.Add(this.txtGhiChuMon);
            this.grpMonTrongMau.Controls.Add(this.nudSoLuong);
            this.grpMonTrongMau.Controls.Add(this.cboMonAn);
            this.grpMonTrongMau.Location = new System.Drawing.Point(364, 192);
            this.grpMonTrongMau.Name = "grpMonTrongMau";
            this.grpMonTrongMau.Size = new System.Drawing.Size(580, 334);
            this.grpMonTrongMau.TabIndex = 3;
            this.grpMonTrongMau.TabStop = false;
            this.grpMonTrongMau.Text = "Danh sách món thành phần trong Combo";
            // 
            // cboMonAn
            // 
            this.cboMonAn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonAn.Location = new System.Drawing.Point(12, 24);
            this.cboMonAn.Name = "cboMonAn";
            this.cboMonAn.Size = new System.Drawing.Size(210, 21);
            this.cboMonAn.TabIndex = 0;
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Location = new System.Drawing.Point(228, 24);
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(52, 20);
            this.nudSoLuong.TabIndex = 1;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtGhiChuMon
            // 
            this.txtGhiChuMon.Location = new System.Drawing.Point(286, 24);
            this.txtGhiChuMon.Name = "txtGhiChuMon";
            this.txtGhiChuMon.Size = new System.Drawing.Size(130, 20);
            this.txtGhiChuMon.TabIndex = 2;
            // 
            // btnThemMon
            // 
            this.btnThemMon.Location = new System.Drawing.Point(422, 22);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(72, 24);
            this.btnThemMon.TabIndex = 3;
            this.btnThemMon.Text = "+ Thêm";
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            // 
            // btnBoMon
            // 
            this.btnBoMon.Location = new System.Drawing.Point(500, 22);
            this.btnBoMon.Name = "btnBoMon";
            this.btnBoMon.Size = new System.Drawing.Size(68, 24);
            this.btnBoMon.TabIndex = 4;
            this.btnBoMon.Text = "Bỏ món";
            this.btnBoMon.Click += new System.EventHandler(this.btnBoMon_Click);
            // 
            // lsvChiTiet
            // 
            this.lsvChiTiet.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colMonId, this.colMonTen, this.colMonSL, this.colMonGC });
            this.lsvChiTiet.FullRowSelect = true;
            this.lsvChiTiet.GridLines = true;
            this.lsvChiTiet.Location = new System.Drawing.Point(12, 54);
            this.lsvChiTiet.MultiSelect = false;
            this.lsvChiTiet.Name = "lsvChiTiet";
            this.lsvChiTiet.Size = new System.Drawing.Size(556, 268);
            this.lsvChiTiet.TabIndex = 5;
            this.lsvChiTiet.UseCompatibleStateImageBehavior = false;
            this.lsvChiTiet.View = System.Windows.Forms.View.Details;
            // 
            // colMonId
            // 
            this.colMonId.Text = "Mã";
            this.colMonId.Width = 50;
            // 
            // colMonTen
            // 
            this.colMonTen.Text = "Tên món";
            this.colMonTen.Width = 230;
            // 
            // colMonSL
            // 
            this.colMonSL.Text = "SL mặc định";
            this.colMonSL.Width = 85;
            // 
            // colMonGC
            // 
            this.colMonGC.Text = "Ghi chú mặc định";
            this.colMonGC.Width = 180;
            // 
            // btnMoi
            // 
            this.btnMoi.Location = new System.Drawing.Point(550, 536);
            this.btnMoi.Name = "btnMoi";
            this.btnMoi.Size = new System.Drawing.Size(92, 32);
            this.btnMoi.TabIndex = 4;
            this.btnMoi.Text = "Tạo mẫu mới";
            this.btnMoi.Click += new System.EventHandler(this.btnMoi_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(650, 536);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(92, 32);
            this.btnLuu.TabIndex = 5;
            this.btnLuu.Text = "Lưu mẫu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(750, 536);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(92, 32);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa mẫu";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(850, 536);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(92, 32);
            this.btnThoat.TabIndex = 7;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmThucDonMau
            // 
            this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnMoi);
            this.Controls.Add(this.grpMonTrongMau);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpDanhSachMau);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmThucDonMau";
            this.Text = "Quản lý Combo / Thực đơn mẫu";
            this.Load += new System.EventHandler(this.frmThucDonMau_Load);
            this.grpDanhSachMau.ResumeLayout(false);
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.grpMonTrongMau.ResumeLayout(false);
            this.grpMonTrongMau.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpDanhSachMau;
        private System.Windows.Forms.ListView lsvMau;
        private System.Windows.Forms.ColumnHeader colMa;
        private System.Windows.Forms.ColumnHeader colCode;
        private System.Windows.Forms.ColumnHeader colTen;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblMaCode;
        private System.Windows.Forms.TextBox txtMaCode;
        private System.Windows.Forms.Label lblTenMau;
        private System.Windows.Forms.TextBox txtTenMau;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.GroupBox grpMonTrongMau;
        private System.Windows.Forms.ComboBox cboMonAn;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.TextBox txtGhiChuMon;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.Button btnBoMon;
        private System.Windows.Forms.ListView lsvChiTiet;
        private System.Windows.Forms.ColumnHeader colMonId;
        private System.Windows.Forms.ColumnHeader colMonTen;
        private System.Windows.Forms.ColumnHeader colMonSL;
        private System.Windows.Forms.ColumnHeader colMonGC;
        private System.Windows.Forms.Button btnMoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
    }
}
