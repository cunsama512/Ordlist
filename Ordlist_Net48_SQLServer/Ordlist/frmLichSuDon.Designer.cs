namespace Ordlist
{
    partial class frmLichSuDon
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
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.btnHuyDon = new System.Windows.Forms.Button();
            this.btnXuatLai = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.lblTuKhoa = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.grpDonHang = new System.Windows.Forms.GroupBox();
            this.lsvDonHang = new System.Windows.Forms.ListView();
            this.colMa = new System.Windows.Forms.ColumnHeader();
            this.colCode = new System.Windows.Forms.ColumnHeader();
            this.colKhach = new System.Windows.Forms.ColumnHeader();
            this.colBan = new System.Windows.Forms.ColumnHeader();
            this.colNgay = new System.Windows.Forms.ColumnHeader();
            this.colTong = new System.Windows.Forms.ColumnHeader();
            this.colTrangThai = new System.Windows.Forms.ColumnHeader();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lsvChiTiet = new System.Windows.Forms.ListView();
            this.colTenMon = new System.Windows.Forms.ColumnHeader();
            this.colDVT = new System.Windows.Forms.ColumnHeader();
            this.colSL = new System.Windows.Forms.ColumnHeader();
            this.colGia = new System.Windows.Forms.ColumnHeader();
            this.colTT = new System.Windows.Forms.ColumnHeader();
            this.colGC = new System.Windows.Forms.ColumnHeader();
            this.grpTimKiem.SuspendLayout();
            this.grpDonHang.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(960, 46);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "TRA CỨU VÀ LỊCH SỬ ĐƠN HÀNG";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.btnHuyDon);
            this.grpTimKiem.Controls.Add(this.btnXuatLai);
            this.grpTimKiem.Controls.Add(this.btnTim);
            this.grpTimKiem.Controls.Add(this.txtTuKhoa);
            this.grpTimKiem.Controls.Add(this.lblTuKhoa);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.lblDenNgay);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.lblTuNgay);
            this.grpTimKiem.Location = new System.Drawing.Point(14, 50);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(930, 62);
            this.grpTimKiem.TabIndex = 1;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Điều kiện tìm kiếm";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(12, 28);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(49, 13);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(68, 24);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(110, 20);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(188, 28);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(56, 13);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(250, 24);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(110, 20);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // lblTuKhoa
            // 
            this.lblTuKhoa.AutoSize = true;
            this.lblTuKhoa.Location = new System.Drawing.Point(372, 28);
            this.lblTuKhoa.Name = "lblTuKhoa";
            this.lblTuKhoa.Size = new System.Drawing.Size(50, 13);
            this.lblTuKhoa.TabIndex = 4;
            this.lblTuKhoa.Text = "Từ khóa:";
            // 
            // txtTuKhoa
            // 
            this.txtTuKhoa.Location = new System.Drawing.Point(428, 24);
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.Size = new System.Drawing.Size(165, 20);
            this.txtTuKhoa.TabIndex = 5;
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(602, 22);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(85, 25);
            this.btnTim.TabIndex = 6;
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // btnXuatLai
            // 
            this.btnXuatLai.Location = new System.Drawing.Point(696, 22);
            this.btnXuatLai.Name = "btnXuatLai";
            this.btnXuatLai.Size = new System.Drawing.Size(112, 25);
            this.btnXuatLai.TabIndex = 7;
            this.btnXuatLai.Text = "Xuất lại .docx";
            this.btnXuatLai.Click += new System.EventHandler(this.btnXuatLai_Click);
            // 
            // btnHuyDon
            // 
            this.btnHuyDon.Location = new System.Drawing.Point(816, 22);
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Size = new System.Drawing.Size(102, 25);
            this.btnHuyDon.TabIndex = 8;
            this.btnHuyDon.Text = "Hủy đơn (Admin)";
            this.btnHuyDon.Click += new System.EventHandler(this.btnHuyDon_Click);
            // 
            // grpDonHang
            // 
            this.grpDonHang.Controls.Add(this.lsvDonHang);
            this.grpDonHang.Location = new System.Drawing.Point(14, 118);
            this.grpDonHang.Name = "grpDonHang";
            this.grpDonHang.Size = new System.Drawing.Size(930, 225);
            this.grpDonHang.TabIndex = 2;
            this.grpDonHang.TabStop = false;
            this.grpDonHang.Text = "Danh sách đơn hàng";
            // 
            // lsvDonHang
            // 
            this.lsvDonHang.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMa, this.colCode, this.colKhach, this.colBan, this.colNgay, this.colTong, this.colTrangThai});
            this.lsvDonHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvDonHang.FullRowSelect = true;
            this.lsvDonHang.GridLines = true;
            this.lsvDonHang.Location = new System.Drawing.Point(3, 16);
            this.lsvDonHang.MultiSelect = false;
            this.lsvDonHang.Name = "lsvDonHang";
            this.lsvDonHang.Size = new System.Drawing.Size(924, 206);
            this.lsvDonHang.TabIndex = 0;
            this.lsvDonHang.UseCompatibleStateImageBehavior = false;
            this.lsvDonHang.View = System.Windows.Forms.View.Details;
            this.lsvDonHang.SelectedIndexChanged += new System.EventHandler(this.lsvDonHang_SelectedIndexChanged);
            // 
            // colMa
            // 
            this.colMa.Text = "Mã";
            this.colMa.Width = 50;
            // 
            // colCode
            // 
            this.colCode.Text = "Mã đơn";
            this.colCode.Width = 145;
            // 
            // colKhach
            // 
            this.colKhach.Text = "Khách hàng";
            this.colKhach.Width = 175;
            // 
            // colBan
            // 
            this.colBan.Text = "Bàn / Địa chỉ";
            this.colBan.Width = 165;
            // 
            // colNgay
            // 
            this.colNgay.Text = "Ngày lập";
            this.colNgay.Width = 125;
            // 
            // colTong
            // 
            this.colTong.Text = "Tổng thanh toán";
            this.colTong.Width = 125;
            // 
            // colTrangThai
            // 
            this.colTrangThai.Text = "Trạng thái";
            this.colTrangThai.Width = 115;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpChiTiet.Controls.Add(this.lsvChiTiet);
            this.grpChiTiet.Location = new System.Drawing.Point(14, 349);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(930, 220);
            this.grpChiTiet.TabIndex = 3;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết món trong đơn đang chọn";
            // 
            // lsvChiTiet
            // 
            this.lsvChiTiet.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTenMon, this.colDVT, this.colSL, this.colGia, this.colTT, this.colGC});
            this.lsvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvChiTiet.FullRowSelect = true;
            this.lsvChiTiet.GridLines = true;
            this.lsvChiTiet.Location = new System.Drawing.Point(3, 16);
            this.lsvChiTiet.MultiSelect = false;
            this.lsvChiTiet.Name = "lsvChiTiet";
            this.lsvChiTiet.Size = new System.Drawing.Size(924, 201);
            this.lsvChiTiet.TabIndex = 0;
            this.lsvChiTiet.UseCompatibleStateImageBehavior = false;
            this.lsvChiTiet.View = System.Windows.Forms.View.Details;
            // 
            // colTenMon
            // 
            this.colTenMon.Text = "Tên món";
            this.colTenMon.Width = 250;
            // 
            // colDVT
            // 
            this.colDVT.Text = "ĐVT";
            this.colDVT.Width = 70;
            // 
            // colSL
            // 
            this.colSL.Text = "SL";
            this.colSL.Width = 60;
            // 
            // colGia
            // 
            this.colGia.Text = "Đơn giá";
            this.colGia.Width = 120;
            // 
            // colTT
            // 
            this.colTT.Text = "Thành tiền";
            this.colTT.Width = 130;
            // 
            // colGC
            // 
            this.colGC.Text = "Ghi chú";
            this.colGC.Width = 250;
            // 
            // frmLichSuDon
            // 
            this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpDonHang);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmLichSuDon";
            this.Text = "Tra cứu & Lịch sử đơn hàng";
            this.Load += new System.EventHandler(this.frmLichSuDon_Load);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpDonHang.ResumeLayout(false);
            this.grpChiTiet.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnXuatLai;
        private System.Windows.Forms.Button btnHuyDon;
        private System.Windows.Forms.GroupBox grpDonHang;
        private System.Windows.Forms.ListView lsvDonHang;
        private System.Windows.Forms.ColumnHeader colMa;
        private System.Windows.Forms.ColumnHeader colCode;
        private System.Windows.Forms.ColumnHeader colKhach;
        private System.Windows.Forms.ColumnHeader colBan;
        private System.Windows.Forms.ColumnHeader colNgay;
        private System.Windows.Forms.ColumnHeader colTong;
        private System.Windows.Forms.ColumnHeader colTrangThai;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.ListView lsvChiTiet;
        private System.Windows.Forms.ColumnHeader colTenMon;
        private System.Windows.Forms.ColumnHeader colDVT;
        private System.Windows.Forms.ColumnHeader colSL;
        private System.Windows.Forms.ColumnHeader colGia;
        private System.Windows.Forms.ColumnHeader colTT;
        private System.Windows.Forms.ColumnHeader colGC;
    }
}
