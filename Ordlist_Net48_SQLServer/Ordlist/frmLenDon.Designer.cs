namespace Ordlist
{
    partial class frmLenDon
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
            this.grpThongTinDon = new System.Windows.Forms.GroupBox();
            this.btnNapMau = new System.Windows.Forms.Button();
            this.cboThucDonMau = new System.Windows.Forms.ComboBox();
            this.lblMau = new System.Windows.Forms.Label();
            this.txtGhiChuDon = new System.Windows.Forms.TextBox();
            this.lblGhiChuDon = new System.Windows.Forms.Label();
            this.dtpNgayGiao = new System.Windows.Forms.DateTimePicker();
            this.lblNgayGiao = new System.Windows.Forms.Label();
            this.txtBanDiaChi = new System.Windows.Forms.TextBox();
            this.lblBanDiaChi = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.grpChonMon = new System.Windows.Forms.GroupBox();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.txtGhiChuMon = new System.Windows.Forms.TextBox();
            this.lblGhiChuMon = new System.Windows.Forms.Label();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.cboMonAn = new System.Windows.Forms.ComboBox();
            this.lblMonAn = new System.Windows.Forms.Label();
            this.grpChiTietDon = new System.Windows.Forms.GroupBox();
            this.lsvChiTiet = new System.Windows.Forms.ListView();
            this.colMa = new System.Windows.Forms.ColumnHeader();
            this.colTen = new System.Windows.Forms.ColumnHeader();
            this.colDVT = new System.Windows.Forms.ColumnHeader();
            this.colSL = new System.Windows.Forms.ColumnHeader();
            this.colGia = new System.Windows.Forms.ColumnHeader();
            this.colTT = new System.Windows.Forms.ColumnHeader();
            this.colGC = new System.Windows.Forms.ColumnHeader();
            this.grpThanhToan = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnLuuDon = new System.Windows.Forms.Button();
            this.btnXuatDocx = new System.Windows.Forms.Button();
            this.lblTongCong = new System.Windows.Forms.Label();
            this.lblTienVAT = new System.Windows.Forms.Label();
            this.lblTienGiam = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.nudVAT = new System.Windows.Forms.NumericUpDown();
            this.lblVAT = new System.Windows.Forms.Label();
            this.nudPhuPhi = new System.Windows.Forms.NumericUpDown();
            this.lblPhuPhi = new System.Windows.Forms.Label();
            this.btnApMa = new System.Windows.Forms.Button();
            this.txtMaGiamGia = new System.Windows.Forms.TextBox();
            this.lblMaGiamGia = new System.Windows.Forms.Label();
            this.grpThongTinDon.SuspendLayout();
            this.grpChonMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.grpChiTietDon.SuspendLayout();
            this.grpThanhToan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVAT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhuPhi)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(980, 44);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "LÊN ĐƠN MÓN ĂN THEO MẪU && XUẤT FILE .DOCX";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpThongTinDon
            // 
            this.grpThongTinDon.Controls.Add(this.btnNapMau);
            this.grpThongTinDon.Controls.Add(this.cboThucDonMau);
            this.grpThongTinDon.Controls.Add(this.lblMau);
            this.grpThongTinDon.Controls.Add(this.txtGhiChuDon);
            this.grpThongTinDon.Controls.Add(this.lblGhiChuDon);
            this.grpThongTinDon.Controls.Add(this.dtpNgayGiao);
            this.grpThongTinDon.Controls.Add(this.lblNgayGiao);
            this.grpThongTinDon.Controls.Add(this.txtBanDiaChi);
            this.grpThongTinDon.Controls.Add(this.lblBanDiaChi);
            this.grpThongTinDon.Controls.Add(this.txtSDT);
            this.grpThongTinDon.Controls.Add(this.lblSDT);
            this.grpThongTinDon.Controls.Add(this.txtKhachHang);
            this.grpThongTinDon.Controls.Add(this.lblKhachHang);
            this.grpThongTinDon.Location = new System.Drawing.Point(14, 48);
            this.grpThongTinDon.Name = "grpThongTinDon";
            this.grpThongTinDon.Size = new System.Drawing.Size(950, 118);
            this.grpThongTinDon.TabIndex = 1;
            this.grpThongTinDon.TabStop = false;
            this.grpThongTinDon.Text = "Thông tin khách hàng & Nạp Thực đơn mẫu";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(14, 24);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(78, 13);
            this.lblKhachHang.TabIndex = 0;
            this.lblKhachHang.Text = "Khách hàng (*):";
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.Location = new System.Drawing.Point(100, 21);
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.Size = new System.Drawing.Size(210, 20);
            this.txtKhachHang.TabIndex = 1;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(325, 24);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(32, 13);
            this.lblSDT.TabIndex = 2;
            this.lblSDT.Text = "SĐT:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(365, 21);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(140, 20);
            this.txtSDT.TabIndex = 3;
            // 
            // lblBanDiaChi
            // 
            this.lblBanDiaChi.AutoSize = true;
            this.lblBanDiaChi.Location = new System.Drawing.Point(520, 24);
            this.lblBanDiaChi.Name = "lblBanDiaChi";
            this.lblBanDiaChi.Size = new System.Drawing.Size(70, 13);
            this.lblBanDiaChi.TabIndex = 4;
            this.lblBanDiaChi.Text = "Bàn / Địa chỉ:";
            // 
            // txtBanDiaChi
            // 
            this.txtBanDiaChi.Location = new System.Drawing.Point(600, 21);
            this.txtBanDiaChi.Name = "txtBanDiaChi";
            this.txtBanDiaChi.Size = new System.Drawing.Size(330, 20);
            this.txtBanDiaChi.TabIndex = 5;
            // 
            // lblNgayGiao
            // 
            this.lblNgayGiao.AutoSize = true;
            this.lblNgayGiao.Location = new System.Drawing.Point(14, 56);
            this.lblNgayGiao.Name = "lblNgayGiao";
            this.lblNgayGiao.Size = new System.Drawing.Size(58, 13);
            this.lblNgayGiao.TabIndex = 6;
            this.lblNgayGiao.Text = "Ngày giao:";
            // 
            // dtpNgayGiao
            // 
            this.dtpNgayGiao.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayGiao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayGiao.Location = new System.Drawing.Point(100, 52);
            this.dtpNgayGiao.Name = "dtpNgayGiao";
            this.dtpNgayGiao.Size = new System.Drawing.Size(210, 20);
            this.dtpNgayGiao.TabIndex = 7;
            // 
            // lblGhiChuDon
            // 
            this.lblGhiChuDon.AutoSize = true;
            this.lblGhiChuDon.Location = new System.Drawing.Point(325, 56);
            this.lblGhiChuDon.Name = "lblGhiChuDon";
            this.lblGhiChuDon.Size = new System.Drawing.Size(68, 13);
            this.lblGhiChuDon.TabIndex = 8;
            this.lblGhiChuDon.Text = "Ghi chú đơn:";
            // 
            // txtGhiChuDon
            // 
            this.txtGhiChuDon.Location = new System.Drawing.Point(400, 52);
            this.txtGhiChuDon.Name = "txtGhiChuDon";
            this.txtGhiChuDon.Size = new System.Drawing.Size(530, 20);
            this.txtGhiChuDon.TabIndex = 9;
            // 
            // lblMau
            // 
            this.lblMau.AutoSize = true;
            this.lblMau.Location = new System.Drawing.Point(14, 88);
            this.lblMau.Name = "lblMau";
            this.lblMau.Size = new System.Drawing.Size(80, 13);
            this.lblMau.TabIndex = 10;
            this.lblMau.Text = "Thực đơn mẫu:";
            // 
            // cboThucDonMau
            // 
            this.cboThucDonMau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThucDonMau.Location = new System.Drawing.Point(100, 84);
            this.cboThucDonMau.Name = "cboThucDonMau";
            this.cboThucDonMau.Size = new System.Drawing.Size(380, 21);
            this.cboThucDonMau.TabIndex = 11;
            // 
            // btnNapMau
            // 
            this.btnNapMau.Location = new System.Drawing.Point(492, 82);
            this.btnNapMau.Name = "btnNapMau";
            this.btnNapMau.Size = new System.Drawing.Size(140, 25);
            this.btnNapMau.TabIndex = 12;
            this.btnNapMau.Text = "Nạp món từ mẫu";
            this.btnNapMau.Click += new System.EventHandler(this.btnNapMau_Click);
            // 
            // grpChonMon
            // 
            this.grpChonMon.Controls.Add(this.btnXoaMon);
            this.grpChonMon.Controls.Add(this.btnThemMon);
            this.grpChonMon.Controls.Add(this.txtGhiChuMon);
            this.grpChonMon.Controls.Add(this.lblGhiChuMon);
            this.grpChonMon.Controls.Add(this.nudSoLuong);
            this.grpChonMon.Controls.Add(this.lblSoLuong);
            this.grpChonMon.Controls.Add(this.cboMonAn);
            this.grpChonMon.Controls.Add(this.lblMonAn);
            this.grpChonMon.Location = new System.Drawing.Point(14, 172);
            this.grpChonMon.Name = "grpChonMon";
            this.grpChonMon.Size = new System.Drawing.Size(950, 58);
            this.grpChonMon.TabIndex = 2;
            this.grpChonMon.TabStop = false;
            this.grpChonMon.Text = "Thêm / Tùy chỉnh món lẻ (tự chặn món Hết)";
            // 
            // lblMonAn
            // 
            this.lblMonAn.AutoSize = true;
            this.lblMonAn.Location = new System.Drawing.Point(14, 26);
            this.lblMonAn.Name = "lblMonAn";
            this.lblMonAn.Size = new System.Drawing.Size(46, 13);
            this.lblMonAn.TabIndex = 0;
            this.lblMonAn.Text = "Món ăn:";
            // 
            // cboMonAn
            // 
            this.cboMonAn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonAn.Location = new System.Drawing.Point(68, 22);
            this.cboMonAn.Name = "cboMonAn";
            this.cboMonAn.Size = new System.Drawing.Size(270, 21);
            this.cboMonAn.TabIndex = 1;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(348, 26);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(23, 13);
            this.lblSoLuong.TabIndex = 2;
            this.lblSoLuong.Text = "SL:";
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Location = new System.Drawing.Point(375, 22);
            this.nudSoLuong.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(55, 20);
            this.nudSoLuong.TabIndex = 3;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblGhiChuMon
            // 
            this.lblGhiChuMon.AutoSize = true;
            this.lblGhiChuMon.Location = new System.Drawing.Point(440, 26);
            this.lblGhiChuMon.Name = "lblGhiChuMon";
            this.lblGhiChuMon.Size = new System.Drawing.Size(70, 13);
            this.lblGhiChuMon.TabIndex = 4;
            this.lblGhiChuMon.Text = "Ghi chú món:";
            // 
            // txtGhiChuMon
            // 
            this.txtGhiChuMon.Location = new System.Drawing.Point(516, 22);
            this.txtGhiChuMon.Name = "txtGhiChuMon";
            this.txtGhiChuMon.Size = new System.Drawing.Size(195, 20);
            this.txtGhiChuMon.TabIndex = 5;
            // 
            // btnThemMon
            // 
            this.btnThemMon.Location = new System.Drawing.Point(722, 20);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(100, 25);
            this.btnThemMon.TabIndex = 6;
            this.btnThemMon.Text = "+ Thêm món";
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.Location = new System.Drawing.Point(830, 20);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(105, 25);
            this.btnXoaMon.TabIndex = 7;
            this.btnXoaMon.Text = "Xóa dòng chọn";
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            // 
            // grpChiTietDon
            // 
            this.grpChiTietDon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpChiTietDon.Controls.Add(this.lsvChiTiet);
            this.grpChiTietDon.Location = new System.Drawing.Point(14, 236);
            this.grpChiTietDon.Name = "grpChiTietDon";
            this.grpChiTietDon.Size = new System.Drawing.Size(950, 210);
            this.grpChiTietDon.TabIndex = 3;
            this.grpChiTietDon.TabStop = false;
            this.grpChiTietDon.Text = "Chi tiết đơn hàng";
            // 
            // lsvChiTiet
            // 
            this.lsvChiTiet.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMa, this.colTen, this.colDVT, this.colSL, this.colGia, this.colTT, this.colGC});
            this.lsvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvChiTiet.FullRowSelect = true;
            this.lsvChiTiet.GridLines = true;
            this.lsvChiTiet.Location = new System.Drawing.Point(3, 16);
            this.lsvChiTiet.MultiSelect = false;
            this.lsvChiTiet.Name = "lsvChiTiet";
            this.lsvChiTiet.Size = new System.Drawing.Size(944, 191);
            this.lsvChiTiet.TabIndex = 0;
            this.lsvChiTiet.UseCompatibleStateImageBehavior = false;
            this.lsvChiTiet.View = System.Windows.Forms.View.Details;
            // 
            // colMa
            // 
            this.colMa.Text = "Mã";
            this.colMa.Width = 50;
            // 
            // colTen
            // 
            this.colTen.Text = "Tên món";
            this.colTen.Width = 240;
            // 
            // colDVT
            // 
            this.colDVT.Text = "ĐVT";
            this.colDVT.Width = 65;
            // 
            // colSL
            // 
            this.colSL.Text = "SL";
            this.colSL.Width = 55;
            // 
            // colGia
            // 
            this.colGia.Text = "Đơn giá";
            this.colGia.Width = 105;
            // 
            // colTT
            // 
            this.colTT.Text = "Thành tiền";
            this.colTT.Width = 115;
            // 
            // colGC
            // 
            this.colGC.Text = "Ghi chú món";
            this.colGC.Width = 220;
            // 
            // grpThanhToan
            // 
            this.grpThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThanhToan.Controls.Add(this.btnXuatDocx);
            this.grpThanhToan.Controls.Add(this.btnLuuDon);
            this.grpThanhToan.Controls.Add(this.btnLamMoi);
            this.grpThanhToan.Controls.Add(this.lblTongCong);
            this.grpThanhToan.Controls.Add(this.lblTienVAT);
            this.grpThanhToan.Controls.Add(this.lblTienGiam);
            this.grpThanhToan.Controls.Add(this.lblTamTinh);
            this.grpThanhToan.Controls.Add(this.nudVAT);
            this.grpThanhToan.Controls.Add(this.lblVAT);
            this.grpThanhToan.Controls.Add(this.nudPhuPhi);
            this.grpThanhToan.Controls.Add(this.lblPhuPhi);
            this.grpThanhToan.Controls.Add(this.btnApMa);
            this.grpThanhToan.Controls.Add(this.txtMaGiamGia);
            this.grpThanhToan.Controls.Add(this.lblMaGiamGia);
            this.grpThanhToan.Location = new System.Drawing.Point(14, 452);
            this.grpThanhToan.Name = "grpThanhToan";
            this.grpThanhToan.Size = new System.Drawing.Size(950, 126);
            this.grpThanhToan.TabIndex = 4;
            this.grpThanhToan.TabStop = false;
            this.grpThanhToan.Text = "Thanh toán & Xuất phiếu .docx";
            // 
            // lblMaGiamGia
            // 
            this.lblMaGiamGia.AutoSize = true;
            this.lblMaGiamGia.Location = new System.Drawing.Point(14, 26);
            this.lblMaGiamGia.Name = "lblMaGiamGia";
            this.lblMaGiamGia.Size = new System.Drawing.Size(70, 13);
            this.lblMaGiamGia.TabIndex = 0;
            this.lblMaGiamGia.Text = "Mã giảm giá:";
            // 
            // txtMaGiamGia
            // 
            this.txtMaGiamGia.Location = new System.Drawing.Point(95, 22);
            this.txtMaGiamGia.Name = "txtMaGiamGia";
            this.txtMaGiamGia.Size = new System.Drawing.Size(110, 20);
            this.txtMaGiamGia.TabIndex = 1;
            // 
            // btnApMa
            // 
            this.btnApMa.Location = new System.Drawing.Point(212, 20);
            this.btnApMa.Name = "btnApMa";
            this.btnApMa.Size = new System.Drawing.Size(65, 24);
            this.btnApMa.TabIndex = 2;
            this.btnApMa.Text = "Áp mã";
            this.btnApMa.Click += new System.EventHandler(this.btnApMa_Click);
            // 
            // lblPhuPhi
            // 
            this.lblPhuPhi.AutoSize = true;
            this.lblPhuPhi.Location = new System.Drawing.Point(14, 58);
            this.lblPhuPhi.Name = "lblPhuPhi";
            this.lblPhuPhi.Size = new System.Drawing.Size(62, 13);
            this.lblPhuPhi.TabIndex = 3;
            this.lblPhuPhi.Text = "Phụ phí (đ):";
            // 
            // nudPhuPhi
            // 
            this.nudPhuPhi.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            this.nudPhuPhi.Location = new System.Drawing.Point(95, 55);
            this.nudPhuPhi.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudPhuPhi.Name = "nudPhuPhi";
            this.nudPhuPhi.Size = new System.Drawing.Size(110, 20);
            this.nudPhuPhi.TabIndex = 4;
            this.nudPhuPhi.ThousandsSeparator = true;
            this.nudPhuPhi.ValueChanged += new System.EventHandler(this.TinhTien_Changed);
            // 
            // lblVAT
            // 
            this.lblVAT.AutoSize = true;
            this.lblVAT.Location = new System.Drawing.Point(14, 90);
            this.lblVAT.Name = "lblVAT";
            this.lblVAT.Size = new System.Drawing.Size(52, 13);
            this.lblVAT.TabIndex = 5;
            this.lblVAT.Text = "VAT (%):";
            // 
            // nudVAT
            // 
            this.nudVAT.DecimalPlaces = 1;
            this.nudVAT.Location = new System.Drawing.Point(95, 87);
            this.nudVAT.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudVAT.Name = "nudVAT";
            this.nudVAT.Size = new System.Drawing.Size(75, 20);
            this.nudVAT.TabIndex = 6;
            this.nudVAT.Value = new decimal(new int[] { 8, 0, 0, 0 });
            this.nudVAT.ValueChanged += new System.EventHandler(this.TinhTien_Changed);
            // 
            // lblTamTinh
            // 
            this.lblTamTinh.Location = new System.Drawing.Point(320, 22);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Size = new System.Drawing.Size(260, 18);
            this.lblTamTinh.TabIndex = 7;
            this.lblTamTinh.Text = "Tạm tính: 0 đ";
            // 
            // lblTienGiam
            // 
            this.lblTienGiam.Location = new System.Drawing.Point(320, 44);
            this.lblTienGiam.Name = "lblTienGiam";
            this.lblTienGiam.Size = new System.Drawing.Size(260, 18);
            this.lblTienGiam.TabIndex = 8;
            this.lblTienGiam.Text = "Giảm giá: 0 đ";
            // 
            // lblTienVAT
            // 
            this.lblTienVAT.Location = new System.Drawing.Point(320, 66);
            this.lblTienVAT.Name = "lblTienVAT";
            this.lblTienVAT.Size = new System.Drawing.Size(260, 18);
            this.lblTienVAT.TabIndex = 9;
            this.lblTienVAT.Text = "Thuế VAT: 0 đ";
            // 
            // lblTongCong
            // 
            this.lblTongCong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongCong.ForeColor = System.Drawing.Color.Red;
            this.lblTongCong.Location = new System.Drawing.Point(320, 90);
            this.lblTongCong.Name = "lblTongCong";
            this.lblTongCong.Size = new System.Drawing.Size(300, 24);
            this.lblTongCong.TabIndex = 10;
            this.lblTongCong.Text = "TỔNG CỘNG: 0 đ";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(650, 22);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(110, 36);
            this.btnLamMoi.TabIndex = 11;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnLuuDon
            // 
            this.btnLuuDon.Location = new System.Drawing.Point(770, 22);
            this.btnLuuDon.Name = "btnLuuDon";
            this.btnLuuDon.Size = new System.Drawing.Size(165, 36);
            this.btnLuuDon.TabIndex = 12;
            this.btnLuuDon.Text = "Lưu đơn (SQL Server)";
            this.btnLuuDon.Click += new System.EventHandler(this.btnLuuDon_Click);
            // 
            // btnXuatDocx
            // 
            this.btnXuatDocx.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXuatDocx.Location = new System.Drawing.Point(650, 68);
            this.btnXuatDocx.Name = "btnXuatDocx";
            this.btnXuatDocx.Size = new System.Drawing.Size(285, 42);
            this.btnXuatDocx.TabIndex = 13;
            this.btnXuatDocx.Text = "LƯU ĐƠN && XUẤT PHIẾU .DOCX";
            this.btnXuatDocx.Click += new System.EventHandler(this.btnXuatDocx_Click);
            // 
            // frmLenDon
            // 
            this.ClientSize = new System.Drawing.Size(980, 590);
            this.Controls.Add(this.grpThanhToan);
            this.Controls.Add(this.grpChiTietDon);
            this.Controls.Add(this.grpChonMon);
            this.Controls.Add(this.grpThongTinDon);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmLenDon";
            this.Text = "Lên đơn món ăn theo mẫu & Xuất .docx";
            this.Load += new System.EventHandler(this.frmLenDon_Load);
            this.grpThongTinDon.ResumeLayout(false);
            this.grpThongTinDon.PerformLayout();
            this.grpChonMon.ResumeLayout(false);
            this.grpChonMon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.grpChiTietDon.ResumeLayout(false);
            this.grpThanhToan.ResumeLayout(false);
            this.grpThanhToan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVAT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhuPhi)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpThongTinDon;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblBanDiaChi;
        private System.Windows.Forms.TextBox txtBanDiaChi;
        private System.Windows.Forms.Label lblNgayGiao;
        private System.Windows.Forms.DateTimePicker dtpNgayGiao;
        private System.Windows.Forms.Label lblGhiChuDon;
        private System.Windows.Forms.TextBox txtGhiChuDon;
        private System.Windows.Forms.Label lblMau;
        private System.Windows.Forms.ComboBox cboThucDonMau;
        private System.Windows.Forms.Button btnNapMau;
        private System.Windows.Forms.GroupBox grpChonMon;
        private System.Windows.Forms.Label lblMonAn;
        private System.Windows.Forms.ComboBox cboMonAn;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblGhiChuMon;
        private System.Windows.Forms.TextBox txtGhiChuMon;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.GroupBox grpChiTietDon;
        private System.Windows.Forms.ListView lsvChiTiet;
        private System.Windows.Forms.ColumnHeader colMa;
        private System.Windows.Forms.ColumnHeader colTen;
        private System.Windows.Forms.ColumnHeader colDVT;
        private System.Windows.Forms.ColumnHeader colSL;
        private System.Windows.Forms.ColumnHeader colGia;
        private System.Windows.Forms.ColumnHeader colTT;
        private System.Windows.Forms.ColumnHeader colGC;
        private System.Windows.Forms.GroupBox grpThanhToan;
        private System.Windows.Forms.Label lblMaGiamGia;
        private System.Windows.Forms.TextBox txtMaGiamGia;
        private System.Windows.Forms.Button btnApMa;
        private System.Windows.Forms.Label lblPhuPhi;
        private System.Windows.Forms.NumericUpDown nudPhuPhi;
        private System.Windows.Forms.Label lblVAT;
        private System.Windows.Forms.NumericUpDown nudVAT;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblTienGiam;
        private System.Windows.Forms.Label lblTienVAT;
        private System.Windows.Forms.Label lblTongCong;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnLuuDon;
        private System.Windows.Forms.Button btnXuatDocx;
    }
}
