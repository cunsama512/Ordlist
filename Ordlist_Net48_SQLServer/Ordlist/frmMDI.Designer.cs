namespace Ordlist
{
    partial class frmMDI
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
            this.mnuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCaiDat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMonAn = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhomMon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThucDonMau = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDonHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLenDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLichSuDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCaoDoanhThu = new System.Windows.Forms.ToolStripMenuItem();
            this.stsThanhTrangThai = new System.Windows.Forms.StatusStrip();
            this.tslNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this.mnuChinh.SuspendLayout();
            this.stsThanhTrangThai.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuChinh
            // 
            this.mnuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuDonHang,
            this.mnuThongKe});
            this.mnuChinh.Location = new System.Drawing.Point(0, 0);
            this.mnuChinh.Name = "mnuChinh";
            this.mnuChinh.Size = new System.Drawing.Size(1080, 24);
            this.mnuChinh.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDoiMatKhau,
            this.mnuCaiDat,
            this.mnuDangXuat,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(70, 20);
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDoiMatKhau
            // 
            this.mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            this.mnuDoiMatKhau.Size = new System.Drawing.Size(180, 22);
            this.mnuDoiMatKhau.Text = "Đổi mật khẩu";
            this.mnuDoiMatKhau.Click += new System.EventHandler(this.mnuDoiMatKhau_Click);
            // 
            // mnuCaiDat
            // 
            this.mnuCaiDat.Name = "mnuCaiDat";
            this.mnuCaiDat.Size = new System.Drawing.Size(180, 22);
            this.mnuCaiDat.Text = "Cài đặt quán";
            this.mnuCaiDat.Click += new System.EventHandler(this.mnuCaiDat_Click);
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(180, 22);
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(180, 22);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMonAn,
            this.mnuNhomMon,
            this.mnuThucDonMau,
            this.mnuNhanVien});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(76, 20);
            this.mnuDanhMuc.Text = "Danh mục";
            // 
            // mnuMonAn
            // 
            this.mnuMonAn.Name = "mnuMonAn";
            this.mnuMonAn.Size = new System.Drawing.Size(230, 22);
            this.mnuMonAn.Text = "Quản lý Món ăn";
            this.mnuMonAn.Click += new System.EventHandler(this.mnuMonAn_Click);
            // 
            // mnuNhomMon
            // 
            this.mnuNhomMon.Name = "mnuNhomMon";
            this.mnuNhomMon.Size = new System.Drawing.Size(230, 22);
            this.mnuNhomMon.Text = "Quản lý Nhóm món";
            this.mnuNhomMon.Click += new System.EventHandler(this.mnuNhomMon_Click);
            // 
            // mnuThucDonMau
            // 
            this.mnuThucDonMau.Name = "mnuThucDonMau";
            this.mnuThucDonMau.Size = new System.Drawing.Size(230, 22);
            this.mnuThucDonMau.Text = "Combo / Thực đơn mẫu";
            this.mnuThucDonMau.Click += new System.EventHandler(this.mnuThucDonMau_Click);
            // 
            // mnuNhanVien
            // 
            this.mnuNhanVien.Name = "mnuNhanVien";
            this.mnuNhanVien.Size = new System.Drawing.Size(230, 22);
            this.mnuNhanVien.Text = "Quản lý Nhân viên && Cấp lại TK";
            this.mnuNhanVien.Click += new System.EventHandler(this.mnuNhanVien_Click);
            // 
            // mnuDonHang
            // 
            this.mnuDonHang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLenDon,
            this.mnuLichSuDon});
            this.mnuDonHang.Name = "mnuDonHang";
            this.mnuDonHang.Size = new System.Drawing.Size(73, 20);
            this.mnuDonHang.Text = "Đơn hàng";
            // 
            // mnuLenDon
            // 
            this.mnuLenDon.Name = "mnuLenDon";
            this.mnuLenDon.Size = new System.Drawing.Size(220, 22);
            this.mnuLenDon.Text = "Lên đơn theo mẫu && Xuất .docx";
            this.mnuLenDon.Click += new System.EventHandler(this.mnuLenDon_Click);
            // 
            // mnuLichSuDon
            // 
            this.mnuLichSuDon.Name = "mnuLichSuDon";
            this.mnuLichSuDon.Size = new System.Drawing.Size(220, 22);
            this.mnuLichSuDon.Text = "Tra cứu && Lịch sử đơn hàng";
            this.mnuLichSuDon.Click += new System.EventHandler(this.mnuLichSuDon_Click);
            // 
            // mnuThongKe
            // 
            this.mnuThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBaoCaoDoanhThu});
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Size = new System.Drawing.Size(71, 20);
            this.mnuThongKe.Text = "Thống kê";
            // 
            // mnuBaoCaoDoanhThu
            // 
            this.mnuBaoCaoDoanhThu.Name = "mnuBaoCaoDoanhThu";
            this.mnuBaoCaoDoanhThu.Size = new System.Drawing.Size(185, 22);
            this.mnuBaoCaoDoanhThu.Text = "Báo cáo Doanh thu";
            this.mnuBaoCaoDoanhThu.Click += new System.EventHandler(this.mnuBaoCaoDoanhThu_Click);
            // 
            // stsThanhTrangThai
            // 
            this.stsThanhTrangThai.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslNguoiDung});
            this.stsThanhTrangThai.Location = new System.Drawing.Point(0, 658);
            this.stsThanhTrangThai.Name = "stsThanhTrangThai";
            this.stsThanhTrangThai.Size = new System.Drawing.Size(1080, 22);
            this.stsThanhTrangThai.TabIndex = 1;
            // 
            // tslNguoiDung
            // 
            this.tslNguoiDung.Name = "tslNguoiDung";
            this.tslNguoiDung.Size = new System.Drawing.Size(120, 17);
            this.tslNguoiDung.Text = "Người dùng: ...";
            // 
            // frmMDI
            // 
            this.ClientSize = new System.Drawing.Size(1080, 680);
            this.Controls.Add(this.stsThanhTrangThai);
            this.Controls.Add(this.mnuChinh);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mnuChinh;
            this.Name = "frmMDI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ORDLIST - Phần mềm Quản lý lên đơn món ăn theo mẫu & Xuất .docx";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMDI_Load);
            this.mnuChinh.ResumeLayout(false);
            this.mnuChinh.PerformLayout();
            this.stsThanhTrangThai.ResumeLayout(false);
            this.stsThanhTrangThai.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.MenuStrip mnuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem mnuCaiDat;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuMonAn;
        private System.Windows.Forms.ToolStripMenuItem mnuNhomMon;
        private System.Windows.Forms.ToolStripMenuItem mnuThucDonMau;
        private System.Windows.Forms.ToolStripMenuItem mnuNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuDonHang;
        private System.Windows.Forms.ToolStripMenuItem mnuLenDon;
        private System.Windows.Forms.ToolStripMenuItem mnuLichSuDon;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCaoDoanhThu;
        private System.Windows.Forms.StatusStrip stsThanhTrangThai;
        private System.Windows.Forms.ToolStripStatusLabel tslNguoiDung;
    }
}
