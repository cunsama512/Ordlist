namespace Ordlist
{
    partial class frmThongKe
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpBoLoc = new System.Windows.Forms.GroupBox();
            this.lblTBDon = new System.Windows.Forms.Label();
            this.lblSoDon = new System.Windows.Forms.Label();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.grpBieuDo = new System.Windows.Forms.GroupBox();
            this.chtDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.grpTopMon = new System.Windows.Forms.GroupBox();
            this.lsvTopMon = new System.Windows.Forms.ListView();
            this.colTopMa = new System.Windows.Forms.ColumnHeader();
            this.colTopTen = new System.Windows.Forms.ColumnHeader();
            this.colTopSL = new System.Windows.Forms.ColumnHeader();
            this.colTopTien = new System.Windows.Forms.ColumnHeader();
            this.grpMonHet = new System.Windows.Forms.GroupBox();
            this.lsvMonHet = new System.Windows.Forms.ListView();
            this.colHetMa = new System.Windows.Forms.ColumnHeader();
            this.colHetTen = new System.Windows.Forms.ColumnHeader();
            this.colHetNhom = new System.Windows.Forms.ColumnHeader();
            this.colHetGia = new System.Windows.Forms.ColumnHeader();
            this.grpBoLoc.SuspendLayout();
            this.grpBieuDo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtDoanhThu)).BeginInit();
            this.grpTopMon.SuspendLayout();
            this.grpMonHet.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(960, 44);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁO CÁO THỐNG KÊ DOANH THU (LOẠI TRỪ ĐƠN HỦY)";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpBoLoc
            // 
            this.grpBoLoc.Controls.Add(this.lblTBDon);
            this.grpBoLoc.Controls.Add(this.lblSoDon);
            this.grpBoLoc.Controls.Add(this.lblTongDoanhThu);
            this.grpBoLoc.Controls.Add(this.btnThongKe);
            this.grpBoLoc.Controls.Add(this.dtpDenNgay);
            this.grpBoLoc.Controls.Add(this.lblDenNgay);
            this.grpBoLoc.Controls.Add(this.dtpTuNgay);
            this.grpBoLoc.Controls.Add(this.lblTuNgay);
            this.grpBoLoc.Location = new System.Drawing.Point(14, 48);
            this.grpBoLoc.Name = "grpBoLoc";
            this.grpBoLoc.Size = new System.Drawing.Size(930, 82);
            this.grpBoLoc.TabIndex = 1;
            this.grpBoLoc.TabStop = false;
            this.grpBoLoc.Text = "Bộ lọc thời gian & Chỉ số tổng quan";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(14, 24);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(49, 13);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(70, 20);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(115, 20);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(200, 24);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(56, 13);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(262, 20);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(115, 20);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(392, 18);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(110, 25);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Xem thống kê";
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblTongDoanhThu.Location = new System.Drawing.Point(14, 52);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(310, 20);
            this.lblTongDoanhThu.TabIndex = 5;
            this.lblTongDoanhThu.Text = "Tổng doanh thu: 0 đ";
            // 
            // lblSoDon
            // 
            this.lblSoDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoDon.Location = new System.Drawing.Point(340, 52);
            this.lblSoDon.Name = "lblSoDon";
            this.lblSoDon.Size = new System.Drawing.Size(220, 20);
            this.lblSoDon.TabIndex = 6;
            this.lblSoDon.Text = "Tổng số đơn: 0";
            // 
            // lblTBDon
            // 
            this.lblTBDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTBDon.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTBDon.Location = new System.Drawing.Point(575, 52);
            this.lblTBDon.Name = "lblTBDon";
            this.lblTBDon.Size = new System.Drawing.Size(340, 20);
            this.lblTBDon.TabIndex = 7;
            this.lblTBDon.Text = "Trung bình / đơn: 0 đ";
            // 
            // grpBieuDo
            // 
            this.grpBieuDo.Controls.Add(this.chtDoanhThu);
            this.grpBieuDo.Location = new System.Drawing.Point(14, 136);
            this.grpBieuDo.Name = "grpBieuDo";
            this.grpBieuDo.Size = new System.Drawing.Size(930, 215);
            this.grpBieuDo.TabIndex = 2;
            this.grpBieuDo.TabStop = false;
            this.grpBieuDo.Text = "Biểu đồ doanh thu theo ngày";
            // 
            // chtDoanhThu
            // 
            chartArea1.Name = "ChartArea1";
            this.chtDoanhThu.ChartAreas.Add(chartArea1);
            this.chtDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chtDoanhThu.Location = new System.Drawing.Point(3, 16);
            this.chtDoanhThu.Name = "chtDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.Name = "DoanhThu";
            this.chtDoanhThu.Series.Add(series1);
            this.chtDoanhThu.Size = new System.Drawing.Size(924, 196);
            this.chtDoanhThu.TabIndex = 0;
            // 
            // grpTopMon
            // 
            this.grpTopMon.Controls.Add(this.lsvTopMon);
            this.grpTopMon.Location = new System.Drawing.Point(14, 358);
            this.grpTopMon.Name = "grpTopMon";
            this.grpTopMon.Size = new System.Drawing.Size(490, 210);
            this.grpTopMon.TabIndex = 3;
            this.grpTopMon.TabStop = false;
            this.grpTopMon.Text = "Top 10 món đặt nhiều nhất trong kỳ";
            // 
            // lsvTopMon
            // 
            this.lsvTopMon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colTopMa, this.colTopTen, this.colTopSL, this.colTopTien });
            this.lsvTopMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvTopMon.FullRowSelect = true;
            this.lsvTopMon.GridLines = true;
            this.lsvTopMon.Location = new System.Drawing.Point(3, 16);
            this.lsvTopMon.Name = "lsvTopMon";
            this.lsvTopMon.Size = new System.Drawing.Size(484, 191);
            this.lsvTopMon.TabIndex = 0;
            this.lsvTopMon.UseCompatibleStateImageBehavior = false;
            this.lsvTopMon.View = System.Windows.Forms.View.Details;
            // 
            // colTopMa
            // 
            this.colTopMa.Text = "Mã";
            this.colTopMa.Width = 45;
            // 
            // colTopTen
            // 
            this.colTopTen.Text = "Tên món";
            this.colTopTen.Width = 225;
            // 
            // colTopSL
            // 
            this.colTopSL.Text = "SL đặt";
            this.colTopSL.Width = 65;
            // 
            // colTopTien
            // 
            this.colTopTien.Text = "Doanh thu";
            this.colTopTien.Width = 125;
            // 
            // grpMonHet
            // 
            this.grpMonHet.Controls.Add(this.lsvMonHet);
            this.grpMonHet.Location = new System.Drawing.Point(514, 358);
            this.grpMonHet.Name = "grpMonHet";
            this.grpMonHet.Size = new System.Drawing.Size(430, 210);
            this.grpMonHet.TabIndex = 4;
            this.grpMonHet.TabStop = false;
            this.grpMonHet.Text = "Danh sách món đang HẾT HÀNG";
            // 
            // lsvMonHet
            // 
            this.lsvMonHet.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colHetMa, this.colHetTen, this.colHetNhom, this.colHetGia });
            this.lsvMonHet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvMonHet.FullRowSelect = true;
            this.lsvMonHet.GridLines = true;
            this.lsvMonHet.Location = new System.Drawing.Point(3, 16);
            this.lsvMonHet.Name = "lsvMonHet";
            this.lsvMonHet.Size = new System.Drawing.Size(424, 191);
            this.lsvMonHet.TabIndex = 0;
            this.lsvMonHet.UseCompatibleStateImageBehavior = false;
            this.lsvMonHet.View = System.Windows.Forms.View.Details;
            // 
            // colHetMa
            // 
            this.colHetMa.Text = "Mã";
            this.colHetMa.Width = 55;
            // 
            // colHetTen
            // 
            this.colHetTen.Text = "Tên món";
            this.colHetTen.Width = 175;
            // 
            // colHetNhom
            // 
            this.colHetNhom.Text = "Nhóm";
            this.colHetNhom.Width = 100;
            // 
            // colHetGia
            // 
            this.colHetGia.Text = "Đơn giá";
            this.colHetGia.Width = 85;
            // 
            // frmThongKe
            // 
            this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.grpMonHet);
            this.Controls.Add(this.grpTopMon);
            this.Controls.Add(this.grpBieuDo);
            this.Controls.Add(this.grpBoLoc);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmThongKe";
            this.Text = "Báo cáo Thống kê doanh thu";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            this.grpBoLoc.ResumeLayout(false);
            this.grpBoLoc.PerformLayout();
            this.grpBieuDo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chtDoanhThu)).EndInit();
            this.grpTopMon.ResumeLayout(false);
            this.grpMonHet.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpBoLoc;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label lblSoDon;
        private System.Windows.Forms.Label lblTBDon;
        private System.Windows.Forms.GroupBox grpBieuDo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtDoanhThu;
        private System.Windows.Forms.GroupBox grpTopMon;
        private System.Windows.Forms.ListView lsvTopMon;
        private System.Windows.Forms.ColumnHeader colTopMa;
        private System.Windows.Forms.ColumnHeader colTopTen;
        private System.Windows.Forms.ColumnHeader colTopSL;
        private System.Windows.Forms.ColumnHeader colTopTien;
        private System.Windows.Forms.GroupBox grpMonHet;
        private System.Windows.Forms.ListView lsvMonHet;
        private System.Windows.Forms.ColumnHeader colHetMa;
        private System.Windows.Forms.ColumnHeader colHetTen;
        private System.Windows.Forms.ColumnHeader colHetNhom;
        private System.Windows.Forms.ColumnHeader colHetGia;
    }
}
