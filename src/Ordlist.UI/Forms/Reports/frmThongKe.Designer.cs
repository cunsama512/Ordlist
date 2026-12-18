namespace Ordlist.UI.Forms.Reports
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTop = new Guna.UI2.WinForms.Guna2Panel();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.cardAvg = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.lblAvgVal = new System.Windows.Forms.Label();
            this.lblAvgTitle = new System.Windows.Forms.Label();
            this.cardOrders = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.lblOrdersVal = new System.Windows.Forms.Label();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.cardRevenue = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.lblRevenueVal = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.splitGrids = new System.Windows.Forms.SplitContainer();
            this.grpDaily = new Guna.UI2.WinForms.Guna2GroupBox();
            this.dgvDaily = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderCnt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDayRev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpTop = new Guna.UI2.WinForms.Guna2GroupBox();
            this.dgvTop = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colTopName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopRev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTop.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.cardAvg.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitGrids)).BeginInit();
            this.splitGrids.Panel1.SuspendLayout();
            this.splitGrids.Panel2.SuspendLayout();
            this.splitGrids.SuspendLayout();
            this.grpDaily.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaily)).BeginInit();
            this.grpTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BorderColor = System.Drawing.Color.FromArgb(213, 220, 230);
            this.pnlTop.BorderRadius = 8;
            this.pnlTop.BorderThickness = 1;
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.dtpTo);
            this.pnlTop.Controls.Add(this.lblTo);
            this.pnlTop.Controls.Add(this.dtpFrom);
            this.pnlTop.Controls.Add(this.lblFrom);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.FillColor = System.Drawing.Color.White;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1020, 58);
            this.pnlTop.TabIndex = 0;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(16, 20);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(58, 17);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "Từ ngày:";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(82, 16);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 24);
            this.dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(230, 20);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(66, 17);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "Đến ngày:";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(304, 16);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(130, 24);
            this.dtpTo.TabIndex = 3;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BorderRadius = 6;
            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(455, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 32);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Xem thống kê";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlCards
            // 
            this.pnlCards.Controls.Add(this.cardAvg);
            this.pnlCards.Controls.Add(this.cardOrders);
            this.pnlCards.Controls.Add(this.cardRevenue);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 58);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Size = new System.Drawing.Size(1020, 114);
            this.pnlCards.TabIndex = 1;
            // 
            // cardRevenue
            // 
            this.cardRevenue.BackColor = System.Drawing.Color.Transparent;
            this.cardRevenue.Controls.Add(this.lblRevenueVal);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.FillColor = System.Drawing.Color.White;
            this.cardRevenue.Location = new System.Drawing.Point(4, 10);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Radius = 10;
            this.cardRevenue.ShadowDepth = 60;
            this.cardRevenue.ShadowShift = 3;
            this.cardRevenue.Size = new System.Drawing.Size(315, 92);
            this.cardRevenue.TabIndex = 0;
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.AutoSize = true;
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblRevenueTitle.Location = new System.Drawing.Point(18, 14);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(195, 17);
            this.lblRevenueTitle.TabIndex = 0;
            this.lblRevenueTitle.Text = "TỔNG DOANH THU (TRỪ ĐƠN HỦY)";
            // 
            // lblRevenueVal
            // 
            this.lblRevenueVal.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblRevenueVal.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblRevenueVal.Location = new System.Drawing.Point(16, 40);
            this.lblRevenueVal.Name = "lblRevenueVal";
            this.lblRevenueVal.Size = new System.Drawing.Size(280, 36);
            this.lblRevenueVal.TabIndex = 1;
            this.lblRevenueVal.Text = "0 đ";
            // 
            // cardOrders
            // 
            this.cardOrders.BackColor = System.Drawing.Color.Transparent;
            this.cardOrders.Controls.Add(this.lblOrdersVal);
            this.cardOrders.Controls.Add(this.lblOrdersTitle);
            this.cardOrders.FillColor = System.Drawing.Color.White;
            this.cardOrders.Location = new System.Drawing.Point(332, 10);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.Radius = 10;
            this.cardOrders.ShadowDepth = 60;
            this.cardOrders.ShadowShift = 3;
            this.cardOrders.Size = new System.Drawing.Size(270, 92);
            this.cardOrders.TabIndex = 1;
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblOrdersTitle.Location = new System.Drawing.Point(18, 14);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(145, 17);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "TỔNG SỐ ĐƠN HỢP LỆ";
            // 
            // lblOrdersVal
            // 
            this.lblOrdersVal.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblOrdersVal.ForeColor = System.Drawing.Color.FromArgb(22, 160, 133);
            this.lblOrdersVal.Location = new System.Drawing.Point(16, 40);
            this.lblOrdersVal.Name = "lblOrdersVal";
            this.lblOrdersVal.Size = new System.Drawing.Size(235, 36);
            this.lblOrdersVal.TabIndex = 1;
            this.lblOrdersVal.Text = "0";
            // 
            // cardAvg
            // 
            this.cardAvg.BackColor = System.Drawing.Color.Transparent;
            this.cardAvg.Controls.Add(this.lblAvgVal);
            this.cardAvg.Controls.Add(this.lblAvgTitle);
            this.cardAvg.FillColor = System.Drawing.Color.White;
            this.cardAvg.Location = new System.Drawing.Point(616, 10);
            this.cardAvg.Name = "cardAvg";
            this.cardAvg.Radius = 10;
            this.cardAvg.ShadowDepth = 60;
            this.cardAvg.ShadowShift = 3;
            this.cardAvg.Size = new System.Drawing.Size(310, 92);
            this.cardAvg.TabIndex = 2;
            // 
            // lblAvgTitle
            // 
            this.lblAvgTitle.AutoSize = true;
            this.lblAvgTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblAvgTitle.Location = new System.Drawing.Point(18, 14);
            this.lblAvgTitle.Name = "lblAvgTitle";
            this.lblAvgTitle.Size = new System.Drawing.Size(175, 17);
            this.lblAvgTitle.TabIndex = 0;
            this.lblAvgTitle.Text = "GIÁ TRỊ TRUNG BÌNH / ĐƠN";
            // 
            // lblAvgVal
            // 
            this.lblAvgVal.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblAvgVal.ForeColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.lblAvgVal.Location = new System.Drawing.Point(16, 40);
            this.lblAvgVal.Name = "lblAvgVal";
            this.lblAvgVal.Size = new System.Drawing.Size(275, 36);
            this.lblAvgVal.TabIndex = 1;
            this.lblAvgVal.Text = "0 đ";
            // 
            // splitGrids
            // 
            this.splitGrids.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitGrids.Location = new System.Drawing.Point(0, 172);
            this.splitGrids.Name = "splitGrids";
            this.splitGrids.Panel1.Controls.Add(this.grpDaily);
            this.splitGrids.Panel2.Controls.Add(this.grpTop);
            this.splitGrids.Size = new System.Drawing.Size(1020, 428);
            this.splitGrids.SplitterDistance = 480;
            this.splitGrids.TabIndex = 2;
            // 
            // grpDaily
            // 
            this.grpDaily.BorderColor = System.Drawing.Color.FromArgb(213, 220, 230);
            this.grpDaily.BorderRadius = 10;
            this.grpDaily.Controls.Add(this.dgvDaily);
            this.grpDaily.CustomBorderColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.grpDaily.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDaily.FillColor = System.Drawing.Color.White;
            this.grpDaily.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDaily.ForeColor = System.Drawing.Color.White;
            this.grpDaily.Location = new System.Drawing.Point(0, 0);
            this.grpDaily.Name = "grpDaily";
            this.grpDaily.Padding = new System.Windows.Forms.Padding(6, 44, 6, 6);
            this.grpDaily.Size = new System.Drawing.Size(480, 428);
            this.grpDaily.TabIndex = 0;
            this.grpDaily.Text = "Doanh thu theo ngày";
            // 
            // dgvDaily
            // 
            this.dgvDaily.AllowUserToAddRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(245, 249, 253);
            this.dgvDaily.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvDaily.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDaily.BackgroundColor = System.Drawing.Color.White;
            this.dgvDaily.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDaily.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDaily.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvDaily.ColumnHeadersHeight = 34;
            this.dgvDaily.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colDate, this.colOrderCnt, this.colDayRev });
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.dgvDaily.DefaultCellStyle = rowStyle;
            this.dgvDaily.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDaily.EnableHeadersVisualStyles = false;
            this.dgvDaily.Location = new System.Drawing.Point(6, 44);
            this.dgvDaily.Name = "dgvDaily";
            this.dgvDaily.ReadOnly = true;
            this.dgvDaily.RowHeadersVisible = false;
            this.dgvDaily.RowTemplate.Height = 28;
            this.dgvDaily.Size = new System.Drawing.Size(468, 378);
            this.dgvDaily.TabIndex = 0;
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Ngày";
            this.colDate.Name = "colDate";
            // 
            // colOrderCnt
            // 
            this.colOrderCnt.HeaderText = "Số đơn";
            this.colOrderCnt.Name = "colOrderCnt";
            // 
            // colDayRev
            // 
            this.colDayRev.HeaderText = "Doanh thu";
            this.colDayRev.Name = "colDayRev";
            // 
            // grpTop
            // 
            this.grpTop.BorderColor = System.Drawing.Color.FromArgb(213, 220, 230);
            this.grpTop.BorderRadius = 10;
            this.grpTop.Controls.Add(this.dgvTop);
            this.grpTop.CustomBorderColor = System.Drawing.Color.FromArgb(22, 160, 133);
            this.grpTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTop.FillColor = System.Drawing.Color.White;
            this.grpTop.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpTop.ForeColor = System.Drawing.Color.White;
            this.grpTop.Location = new System.Drawing.Point(0, 0);
            this.grpTop.Name = "grpTop";
            this.grpTop.Padding = new System.Windows.Forms.Padding(6, 44, 6, 6);
            this.grpTop.Size = new System.Drawing.Size(536, 428);
            this.grpTop.TabIndex = 0;
            this.grpTop.Text = "Top 10 món ăn được đặt nhiều nhất";
            // 
            // dgvTop
            // 
            this.dgvTop.AllowUserToAddRows = false;
            this.dgvTop.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvTop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTop.BackgroundColor = System.Drawing.Color.White;
            this.dgvTop.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTop.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTop.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvTop.ColumnHeadersHeight = 34;
            this.dgvTop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colTopName, this.colTopQty, this.colTopRev });
            this.dgvTop.DefaultCellStyle = rowStyle;
            this.dgvTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTop.EnableHeadersVisualStyles = false;
            this.dgvTop.Location = new System.Drawing.Point(6, 44);
            this.dgvTop.Name = "dgvTop";
            this.dgvTop.ReadOnly = true;
            this.dgvTop.RowHeadersVisible = false;
            this.dgvTop.RowTemplate.Height = 28;
            this.dgvTop.Size = new System.Drawing.Size(524, 378);
            this.dgvTop.TabIndex = 0;
            // 
            // colTopName
            // 
            this.colTopName.FillWeight = 160F;
            this.colTopName.HeaderText = "Tên món";
            this.colTopName.Name = "colTopName";
            // 
            // colTopQty
            // 
            this.colTopQty.FillWeight = 60F;
            this.colTopQty.HeaderText = "Tổng SL";
            this.colTopQty.Name = "colTopQty";
            // 
            // colTopRev
            // 
            this.colTopRev.HeaderText = "Doanh thu";
            this.colTopRev.Name = "colTopRev";
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            this.ClientSize = new System.Drawing.Size(1020, 600);
            this.Controls.Add(this.splitGrids);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmThongKe";
            this.Text = "Báo cáo Thống kê doanh thu";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.cardAvg.ResumeLayout(false);
            this.cardAvg.PerformLayout();
            this.cardOrders.ResumeLayout(false);
            this.cardOrders.PerformLayout();
            this.cardRevenue.ResumeLayout(false);
            this.cardRevenue.PerformLayout();
            this.splitGrids.Panel1.ResumeLayout(false);
            this.splitGrids.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitGrids)).EndInit();
            this.splitGrids.ResumeLayout(false);
            this.grpDaily.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaily)).EndInit();
            this.grpTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private System.Windows.Forms.Panel pnlCards;
        private Guna.UI2.WinForms.Guna2ShadowPanel cardRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRevenueVal;
        private Guna.UI2.WinForms.Guna2ShadowPanel cardOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblOrdersVal;
        private Guna.UI2.WinForms.Guna2ShadowPanel cardAvg;
        private System.Windows.Forms.Label lblAvgTitle;
        private System.Windows.Forms.Label lblAvgVal;
        private System.Windows.Forms.SplitContainer splitGrids;
        private Guna.UI2.WinForms.Guna2GroupBox grpDaily;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDaily;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderCnt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDayRev;
        private Guna.UI2.WinForms.Guna2GroupBox grpTop;
        private Guna.UI2.WinForms.Guna2DataGridView dgvTop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopRev;
    }
}
