namespace Ordlist
{
    partial class frmNhomMon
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
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lblMaCode = new System.Windows.Forms.Label();
            this.txtMaCode = new System.Windows.Forms.TextBox();
            this.lblTenNhom = new System.Windows.Forms.Label();
            this.txtTenNhom = new System.Windows.Forms.TextBox();
            this.lblThuTu = new System.Windows.Forms.Label();
            this.nudThuTu = new System.Windows.Forms.NumericUpDown();
            this.grpChucNang = new System.Windows.Forms.GroupBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpThongTinChung = new System.Windows.Forms.GroupBox();
            this.lsvNhomMon = new System.Windows.Forms.ListView();
            this.colMa = new System.Windows.Forms.ColumnHeader();
            this.colMaCode = new System.Windows.Forms.ColumnHeader();
            this.colTenNhom = new System.Windows.Forms.ColumnHeader();
            this.colThuTu = new System.Windows.Forms.ColumnHeader();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThuTu)).BeginInit();
            this.grpChucNang.SuspendLayout();
            this.grpThongTinChung.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(860, 48);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ NHÓM MÓN ĂN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.nudThuTu);
            this.grpChiTiet.Controls.Add(this.lblThuTu);
            this.grpChiTiet.Controls.Add(this.txtTenNhom);
            this.grpChiTiet.Controls.Add(this.lblTenNhom);
            this.grpChiTiet.Controls.Add(this.txtMaCode);
            this.grpChiTiet.Controls.Add(this.lblMaCode);
            this.grpChiTiet.Location = new System.Drawing.Point(16, 56);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(828, 92);
            this.grpChiTiet.TabIndex = 1;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblMaCode
            // 
            this.lblMaCode.AutoSize = true;
            this.lblMaCode.Location = new System.Drawing.Point(20, 28);
            this.lblMaCode.Name = "lblMaCode";
            this.lblMaCode.Size = new System.Drawing.Size(60, 13);
            this.lblMaCode.TabIndex = 0;
            this.lblMaCode.Text = "Mã nhóm:";
            // 
            // txtMaCode
            // 
            this.txtMaCode.Location = new System.Drawing.Point(105, 25);
            this.txtMaCode.Name = "txtMaCode";
            this.txtMaCode.Size = new System.Drawing.Size(260, 20);
            this.txtMaCode.TabIndex = 1;
            // 
            // lblTenNhom
            // 
            this.lblTenNhom.AutoSize = true;
            this.lblTenNhom.Location = new System.Drawing.Point(410, 28);
            this.lblTenNhom.Name = "lblTenNhom";
            this.lblTenNhom.Size = new System.Drawing.Size(63, 13);
            this.lblTenNhom.TabIndex = 2;
            this.lblTenNhom.Text = "Tên nhóm:";
            // 
            // txtTenNhom
            // 
            this.txtTenNhom.Location = new System.Drawing.Point(495, 25);
            this.txtTenNhom.Name = "txtTenNhom";
            this.txtTenNhom.Size = new System.Drawing.Size(305, 20);
            this.txtTenNhom.TabIndex = 3;
            // 
            // lblThuTu
            // 
            this.lblThuTu.AutoSize = true;
            this.lblThuTu.Location = new System.Drawing.Point(20, 60);
            this.lblThuTu.Name = "lblThuTu";
            this.lblThuTu.Size = new System.Drawing.Size(44, 13);
            this.lblThuTu.TabIndex = 4;
            this.lblThuTu.Text = "Thứ tự:";
            // 
            // nudThuTu
            // 
            this.nudThuTu.Location = new System.Drawing.Point(105, 58);
            this.nudThuTu.Name = "nudThuTu";
            this.nudThuTu.Size = new System.Drawing.Size(120, 20);
            this.nudThuTu.TabIndex = 5;
            // 
            // grpChucNang
            // 
            this.grpChucNang.Controls.Add(this.btnThoat);
            this.grpChucNang.Controls.Add(this.btnHuy);
            this.grpChucNang.Controls.Add(this.btnLuu);
            this.grpChucNang.Controls.Add(this.btnSua);
            this.grpChucNang.Controls.Add(this.btnXoa);
            this.grpChucNang.Controls.Add(this.btnThem);
            this.grpChucNang.Location = new System.Drawing.Point(344, 154);
            this.grpChucNang.Name = "grpChucNang";
            this.grpChucNang.Size = new System.Drawing.Size(500, 52);
            this.grpChucNang.TabIndex = 2;
            this.grpChucNang.TabStop = false;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(10, 15);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 28);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(91, 15);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 28);
            this.btnXoa.TabIndex = 1;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(172, 15);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 28);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(253, 15);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(75, 28);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(334, 15);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(75, 28);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(415, 15);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 28);
            this.btnThoat.TabIndex = 5;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // grpThongTinChung
            // 
            this.grpThongTinChung.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTinChung.Controls.Add(this.lsvNhomMon);
            this.grpThongTinChung.Location = new System.Drawing.Point(16, 214);
            this.grpThongTinChung.Name = "grpThongTinChung";
            this.grpThongTinChung.Size = new System.Drawing.Size(828, 300);
            this.grpThongTinChung.TabIndex = 3;
            this.grpThongTinChung.TabStop = false;
            this.grpThongTinChung.Text = "Thông tin chung";
            // 
            // lsvNhomMon
            // 
            this.lsvNhomMon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMa,
            this.colMaCode,
            this.colTenNhom,
            this.colThuTu});
            this.lsvNhomMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvNhomMon.FullRowSelect = true;
            this.lsvNhomMon.GridLines = true;
            this.lsvNhomMon.Location = new System.Drawing.Point(3, 16);
            this.lsvNhomMon.MultiSelect = false;
            this.lsvNhomMon.Name = "lsvNhomMon";
            this.lsvNhomMon.Size = new System.Drawing.Size(822, 281);
            this.lsvNhomMon.TabIndex = 0;
            this.lsvNhomMon.UseCompatibleStateImageBehavior = false;
            this.lsvNhomMon.View = System.Windows.Forms.View.Details;
            this.lsvNhomMon.SelectedIndexChanged += new System.EventHandler(this.lsvNhomMon_SelectedIndexChanged);
            // 
            // colMa
            // 
            this.colMa.Text = "Mã";
            this.colMa.Width = 70;
            // 
            // colMaCode
            // 
            this.colMaCode.Text = "Mã code";
            this.colMaCode.Width = 160;
            // 
            // colTenNhom
            // 
            this.colTenNhom.Text = "Tên nhóm món";
            this.colTenNhom.Width = 380;
            // 
            // colThuTu
            // 
            this.colThuTu.Text = "Thứ tự";
            this.colThuTu.Width = 90;
            // 
            // frmNhomMon
            // 
            this.ClientSize = new System.Drawing.Size(860, 530);
            this.Controls.Add(this.grpThongTinChung);
            this.Controls.Add(this.grpChucNang);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmNhomMon";
            this.Text = "Quản lý Nhóm món ăn";
            this.Load += new System.EventHandler(this.frmNhomMon_Load);
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThuTu)).EndInit();
            this.grpChucNang.ResumeLayout(false);
            this.grpThongTinChung.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblMaCode;
        private System.Windows.Forms.TextBox txtMaCode;
        private System.Windows.Forms.Label lblTenNhom;
        private System.Windows.Forms.TextBox txtTenNhom;
        private System.Windows.Forms.Label lblThuTu;
        private System.Windows.Forms.NumericUpDown nudThuTu;
        private System.Windows.Forms.GroupBox grpChucNang;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.GroupBox grpThongTinChung;
        private System.Windows.Forms.ListView lsvNhomMon;
        private System.Windows.Forms.ColumnHeader colMa;
        private System.Windows.Forms.ColumnHeader colMaCode;
        private System.Windows.Forms.ColumnHeader colTenNhom;
        private System.Windows.Forms.ColumnHeader colThuTu;
    }
}
