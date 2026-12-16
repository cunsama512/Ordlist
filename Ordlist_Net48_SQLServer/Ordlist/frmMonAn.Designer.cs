namespace Ordlist
{
    partial class frmMonAn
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
            this.cboTinhTrang = new System.Windows.Forms.ComboBox();
            this.lblTinhTrang = new System.Windows.Forms.Label();
            this.nudDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.txtDVT = new System.Windows.Forms.TextBox();
            this.lblDVT = new System.Windows.Forms.Label();
            this.cboNhomMon = new System.Windows.Forms.ComboBox();
            this.lblNhomMon = new System.Windows.Forms.Label();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.lblTenMon = new System.Windows.Forms.Label();
            this.txtMaCode = new System.Windows.Forms.TextBox();
            this.lblMaCode = new System.Windows.Forms.Label();
            this.grpChucNang = new System.Windows.Forms.GroupBox();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.grpThongTinChung = new System.Windows.Forms.GroupBox();
            this.lsvMonAn = new System.Windows.Forms.ListView();
            this.colMa = new System.Windows.Forms.ColumnHeader();
            this.colMaCode = new System.Windows.Forms.ColumnHeader();
            this.colTenMon = new System.Windows.Forms.ColumnHeader();
            this.colNhom = new System.Windows.Forms.ColumnHeader();
            this.colDVT = new System.Windows.Forms.ColumnHeader();
            this.colDonGia = new System.Windows.Forms.ColumnHeader();
            this.colTinhTrang = new System.Windows.Forms.ColumnHeader();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.cboLocNhom = new System.Windows.Forms.ComboBox();
            this.lblLocNhom = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).BeginInit();
            this.grpChucNang.SuspendLayout();
            this.grpThongTinChung.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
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
            this.lblTieuDe.Text = "QUẢN LÝ DANH MỤC MÓN ĂN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.cboTinhTrang);
            this.grpChiTiet.Controls.Add(this.lblTinhTrang);
            this.grpChiTiet.Controls.Add(this.nudDonGia);
            this.grpChiTiet.Controls.Add(this.lblDonGia);
            this.grpChiTiet.Controls.Add(this.txtDVT);
            this.grpChiTiet.Controls.Add(this.lblDVT);
            this.grpChiTiet.Controls.Add(this.cboNhomMon);
            this.grpChiTiet.Controls.Add(this.lblNhomMon);
            this.grpChiTiet.Controls.Add(this.txtTenMon);
            this.grpChiTiet.Controls.Add(this.lblTenMon);
            this.grpChiTiet.Controls.Add(this.txtMaCode);
            this.grpChiTiet.Controls.Add(this.lblMaCode);
            this.grpChiTiet.Location = new System.Drawing.Point(16, 54);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(928, 122);
            this.grpChiTiet.TabIndex = 1;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblMaCode
            // 
            this.lblMaCode.AutoSize = true;
            this.lblMaCode.Location = new System.Drawing.Point(20, 26);
            this.lblMaCode.Name = "lblMaCode";
            this.lblMaCode.Size = new System.Drawing.Size(55, 13);
            this.lblMaCode.TabIndex = 0;
            this.lblMaCode.Text = "Mã món:";
            // 
            // txtMaCode
            // 
            this.txtMaCode.Location = new System.Drawing.Point(110, 23);
            this.txtMaCode.Name = "txtMaCode";
            this.txtMaCode.Size = new System.Drawing.Size(310, 20);
            this.txtMaCode.TabIndex = 1;
            // 
            // lblTenMon
            // 
            this.lblTenMon.AutoSize = true;
            this.lblTenMon.Location = new System.Drawing.Point(465, 26);
            this.lblTenMon.Name = "lblTenMon";
            this.lblTenMon.Size = new System.Drawing.Size(58, 13);
            this.lblTenMon.TabIndex = 2;
            this.lblTenMon.Text = "Tên món:";
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(555, 23);
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.Size = new System.Drawing.Size(345, 20);
            this.txtTenMon.TabIndex = 3;
            // 
            // lblNhomMon
            // 
            this.lblNhomMon.AutoSize = true;
            this.lblNhomMon.Location = new System.Drawing.Point(20, 58);
            this.lblNhomMon.Name = "lblNhomMon";
            this.lblNhomMon.Size = new System.Drawing.Size(61, 13);
            this.lblNhomMon.TabIndex = 4;
            this.lblNhomMon.Text = "Nhóm món:";
            // 
            // cboNhomMon
            // 
            this.cboNhomMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhomMon.Location = new System.Drawing.Point(110, 55);
            this.cboNhomMon.Name = "cboNhomMon";
            this.cboNhomMon.Size = new System.Drawing.Size(310, 21);
            this.cboNhomMon.TabIndex = 5;
            // 
            // lblDVT
            // 
            this.lblDVT.AutoSize = true;
            this.lblDVT.Location = new System.Drawing.Point(465, 58);
            this.lblDVT.Name = "lblDVT";
            this.lblDVT.Size = new System.Drawing.Size(62, 13);
            this.lblDVT.TabIndex = 6;
            this.lblDVT.Text = "Đơn vị tính:";
            // 
            // txtDVT
            // 
            this.txtDVT.Location = new System.Drawing.Point(555, 55);
            this.txtDVT.Name = "txtDVT";
            this.txtDVT.Size = new System.Drawing.Size(345, 20);
            this.txtDVT.TabIndex = 7;
            // 
            // lblDonGia
            // 
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Location = new System.Drawing.Point(20, 90);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(62, 13);
            this.lblDonGia.TabIndex = 8;
            this.lblDonGia.Text = "Đơn giá (đ):";
            // 
            // nudDonGia
            // 
            this.nudDonGia.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            this.nudDonGia.Location = new System.Drawing.Point(110, 88);
            this.nudDonGia.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudDonGia.Name = "nudDonGia";
            this.nudDonGia.Size = new System.Drawing.Size(310, 20);
            this.nudDonGia.TabIndex = 9;
            this.nudDonGia.ThousandsSeparator = true;
            // 
            // lblTinhTrang
            // 
            this.lblTinhTrang.AutoSize = true;
            this.lblTinhTrang.Location = new System.Drawing.Point(465, 90);
            this.lblTinhTrang.Name = "lblTinhTrang";
            this.lblTinhTrang.Size = new System.Drawing.Size(61, 13);
            this.lblTinhTrang.TabIndex = 10;
            this.lblTinhTrang.Text = "Tình trạng:";
            // 
            // cboTinhTrang
            // 
            this.cboTinhTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTinhTrang.Items.AddRange(new object[] { "Con", "Het" });
            this.cboTinhTrang.Location = new System.Drawing.Point(555, 88);
            this.cboTinhTrang.Name = "cboTinhTrang";
            this.cboTinhTrang.Size = new System.Drawing.Size(345, 21);
            this.cboTinhTrang.TabIndex = 11;
            // 
            // grpChucNang
            // 
            this.grpChucNang.Controls.Add(this.btnThoat);
            this.grpChucNang.Controls.Add(this.btnHuy);
            this.grpChucNang.Controls.Add(this.btnLuu);
            this.grpChucNang.Controls.Add(this.btnSua);
            this.grpChucNang.Controls.Add(this.btnXoa);
            this.grpChucNang.Controls.Add(this.btnThem);
            this.grpChucNang.Location = new System.Drawing.Point(444, 182);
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
            this.grpThongTinChung.Controls.Add(this.lsvMonAn);
            this.grpThongTinChung.Controls.Add(this.pnlTimKiem);
            this.grpThongTinChung.Location = new System.Drawing.Point(16, 240);
            this.grpThongTinChung.Name = "grpThongTinChung";
            this.grpThongTinChung.Size = new System.Drawing.Size(928, 330);
            this.grpThongTinChung.TabIndex = 3;
            this.grpThongTinChung.TabStop = false;
            this.grpThongTinChung.Text = "Thông tin chung (dòng nền đỏ nhạt là món Hết)";
            // 
            // pnlTimKiem
            // 
            this.pnlTimKiem.Controls.Add(this.cboLocNhom);
            this.pnlTimKiem.Controls.Add(this.lblLocNhom);
            this.pnlTimKiem.Controls.Add(this.txtTimKiem);
            this.pnlTimKiem.Controls.Add(this.lblTimKiem);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(3, 16);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(922, 34);
            this.pnlTimKiem.TabIndex = 0;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(10, 10);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(55, 13);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(75, 7);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(260, 20);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.BoLoc_Changed);
            // 
            // lblLocNhom
            // 
            this.lblLocNhom.AutoSize = true;
            this.lblLocNhom.Location = new System.Drawing.Point(360, 10);
            this.lblLocNhom.Name = "lblLocNhom";
            this.lblLocNhom.Size = new System.Drawing.Size(61, 13);
            this.lblLocNhom.TabIndex = 2;
            this.lblLocNhom.Text = "Lọc nhóm:";
            // 
            // cboLocNhom
            // 
            this.cboLocNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocNhom.Location = new System.Drawing.Point(430, 7);
            this.cboLocNhom.Name = "cboLocNhom";
            this.cboLocNhom.Size = new System.Drawing.Size(220, 21);
            this.cboLocNhom.TabIndex = 3;
            this.cboLocNhom.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            // 
            // lsvMonAn
            // 
            this.lsvMonAn.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMa,
            this.colMaCode,
            this.colTenMon,
            this.colNhom,
            this.colDVT,
            this.colDonGia,
            this.colTinhTrang});
            this.lsvMonAn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvMonAn.FullRowSelect = true;
            this.lsvMonAn.GridLines = true;
            this.lsvMonAn.Location = new System.Drawing.Point(3, 50);
            this.lsvMonAn.MultiSelect = false;
            this.lsvMonAn.Name = "lsvMonAn";
            this.lsvMonAn.Size = new System.Drawing.Size(922, 277);
            this.lsvMonAn.TabIndex = 1;
            this.lsvMonAn.UseCompatibleStateImageBehavior = false;
            this.lsvMonAn.View = System.Windows.Forms.View.Details;
            this.lsvMonAn.SelectedIndexChanged += new System.EventHandler(this.lsvMonAn_SelectedIndexChanged);
            // 
            // colMa
            // 
            this.colMa.Text = "Mã";
            this.colMa.Width = 55;
            // 
            // colMaCode
            // 
            this.colMaCode.Text = "Mã món";
            this.colMaCode.Width = 90;
            // 
            // colTenMon
            // 
            this.colTenMon.Text = "Tên món ăn";
            this.colTenMon.Width = 260;
            // 
            // colNhom
            // 
            this.colNhom.Text = "Nhóm món";
            this.colNhom.Width = 140;
            // 
            // colDVT
            // 
            this.colDVT.Text = "ĐVT";
            this.colDVT.Width = 75;
            // 
            // colDonGia
            // 
            this.colDonGia.Text = "Đơn giá";
            this.colDonGia.Width = 120;
            // 
            // colTinhTrang
            // 
            this.colTinhTrang.Text = "Tình trạng";
            this.colTinhTrang.Width = 95;
            // 
            // frmMonAn
            // 
            this.ClientSize = new System.Drawing.Size(960, 585);
            this.Controls.Add(this.grpThongTinChung);
            this.Controls.Add(this.grpChucNang);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmMonAn";
            this.Text = "Quản lý Danh mục Món ăn";
            this.Load += new System.EventHandler(this.frmMonAn_Load);
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).EndInit();
            this.grpChucNang.ResumeLayout(false);
            this.grpThongTinChung.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblMaCode;
        private System.Windows.Forms.TextBox txtMaCode;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.Label lblNhomMon;
        private System.Windows.Forms.ComboBox cboNhomMon;
        private System.Windows.Forms.Label lblDVT;
        private System.Windows.Forms.TextBox txtDVT;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown nudDonGia;
        private System.Windows.Forms.Label lblTinhTrang;
        private System.Windows.Forms.ComboBox cboTinhTrang;
        private System.Windows.Forms.GroupBox grpChucNang;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.GroupBox grpThongTinChung;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocNhom;
        private System.Windows.Forms.ComboBox cboLocNhom;
        private System.Windows.Forms.ListView lsvMonAn;
        private System.Windows.Forms.ColumnHeader colMa;
        private System.Windows.Forms.ColumnHeader colMaCode;
        private System.Windows.Forms.ColumnHeader colTenMon;
        private System.Windows.Forms.ColumnHeader colNhom;
        private System.Windows.Forms.ColumnHeader colDVT;
        private System.Windows.Forms.ColumnHeader colDonGia;
        private System.Windows.Forms.ColumnHeader colTinhTrang;
    }
}
