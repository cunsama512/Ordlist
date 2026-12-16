namespace Ordlist.UI.Forms.Orders
{
    partial class frmLenDon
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpInfo = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnLoadTemplate = new Guna.UI2.WinForms.Guna2Button();
            this.cboTemplate = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.txtOrderNote = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblOrderNote = new System.Windows.Forms.Label();
            this.txtDeliveryDate = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.txtTableOrAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTable = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCustomerName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtOrderCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblOrderCode = new System.Windows.Forms.Label();
            this.grpAdd = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnRemoveItem = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddItem = new Guna.UI2.WinForms.Guna2Button();
            this.txtItemNote = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblItemNote = new System.Windows.Forms.Label();
            this.nudQty = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.cboMenuItem = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblMenuItem = new System.Windows.Forms.Label();
            this.pnlFooter = new Guna.UI2.WinForms.Guna2Panel();
            this.btnExportDocx = new Guna.UI2.WinForms.Guna2Button();
            this.btnSaveOrder = new Guna.UI2.WinForms.Guna2Button();
            this.btnReset = new Guna.UI2.WinForms.Guna2Button();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.lblVat = new System.Windows.Forms.Label();
            this.lblSurcharge = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblStatusMsg = new System.Windows.Forms.Label();
            this.nudVat = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblVatInput = new System.Windows.Forms.Label();
            this.nudSurcharge = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblSurchargeInput = new System.Windows.Forms.Label();
            this.btnApplyDiscount = new Guna.UI2.WinForms.Guna2Button();
            this.txtDiscountCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDiscountCode = new System.Windows.Forms.Label();
            this.dgvItems = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpInfo.SuspendLayout();
            this.grpAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSurcharge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            // 
            // grpInfo
            // 
            this.grpInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.grpInfo.BorderRadius = 10;
            this.grpInfo.Controls.Add(this.btnLoadTemplate);
            this.grpInfo.Controls.Add(this.cboTemplate);
            this.grpInfo.Controls.Add(this.lblTemplate);
            this.grpInfo.Controls.Add(this.txtOrderNote);
            this.grpInfo.Controls.Add(this.lblOrderNote);
            this.grpInfo.Controls.Add(this.txtDeliveryDate);
            this.grpInfo.Controls.Add(this.lblDeliveryDate);
            this.grpInfo.Controls.Add(this.txtTableOrAddress);
            this.grpInfo.Controls.Add(this.lblTable);
            this.grpInfo.Controls.Add(this.txtCustomerPhone);
            this.grpInfo.Controls.Add(this.lblPhone);
            this.grpInfo.Controls.Add(this.txtCustomerName);
            this.grpInfo.Controls.Add(this.lblCustomer);
            this.grpInfo.Controls.Add(this.txtOrderCode);
            this.grpInfo.Controls.Add(this.lblOrderCode);
            this.grpInfo.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.grpInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInfo.FillColor = System.Drawing.Color.White;
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpInfo.ForeColor = System.Drawing.Color.White;
            this.grpInfo.Location = new System.Drawing.Point(0, 0);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(1080, 174);
            this.grpInfo.TabIndex = 0;
            this.grpInfo.Text = "Thông tin khách hàng & Nạp Thực đơn mẫu / Combo";
            // 
            // lblOrderCode
            // 
            this.lblOrderCode.AutoSize = true;
            this.lblOrderCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrderCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblOrderCode.Location = new System.Drawing.Point(16, 56);
            this.lblOrderCode.Name = "lblOrderCode";
            this.lblOrderCode.Size = new System.Drawing.Size(55, 15);
            this.lblOrderCode.TabIndex = 0;
            this.lblOrderCode.Text = "Mã đơn:";
            // 
            // txtOrderCode
            // 
            this.txtOrderCode.BorderRadius = 6;
            this.txtOrderCode.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtOrderCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOrderCode.Location = new System.Drawing.Point(105, 49);
            this.txtOrderCode.Name = "txtOrderCode";
            this.txtOrderCode.ReadOnly = true;
            this.txtOrderCode.Size = new System.Drawing.Size(175, 30);
            this.txtOrderCode.TabIndex = 1;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCustomer.Location = new System.Drawing.Point(295, 56);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(92, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Khách hàng (*):";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BorderRadius = 6;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustomerName.Location = new System.Drawing.Point(400, 49);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.PlaceholderText = "Nhập tên khách / đơn vị...";
            this.txtCustomerName.Size = new System.Drawing.Size(225, 30);
            this.txtCustomerName.TabIndex = 3;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPhone.Location = new System.Drawing.Point(640, 56);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(34, 15);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "SĐT:";
            // 
            // txtCustomerPhone
            // 
            this.txtCustomerPhone.BorderRadius = 6;
            this.txtCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustomerPhone.Location = new System.Drawing.Point(685, 49);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.Size = new System.Drawing.Size(160, 30);
            this.txtCustomerPhone.TabIndex = 5;
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTable.Location = new System.Drawing.Point(16, 94);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(81, 15);
            this.lblTable.TabIndex = 6;
            this.lblTable.Text = "Bàn / Địa chỉ:";
            // 
            // txtTableOrAddress
            // 
            this.txtTableOrAddress.BorderRadius = 6;
            this.txtTableOrAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTableOrAddress.Location = new System.Drawing.Point(105, 87);
            this.txtTableOrAddress.Name = "txtTableOrAddress";
            this.txtTableOrAddress.Size = new System.Drawing.Size(250, 30);
            this.txtTableOrAddress.TabIndex = 7;
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.AutoSize = true;
            this.lblDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeliveryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDeliveryDate.Location = new System.Drawing.Point(370, 94);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(75, 15);
            this.lblDeliveryDate.TabIndex = 8;
            this.lblDeliveryDate.Text = "Giờ giao/ăn:";
            // 
            // txtDeliveryDate
            // 
            this.txtDeliveryDate.BorderRadius = 6;
            this.txtDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDeliveryDate.Location = new System.Drawing.Point(455, 87);
            this.txtDeliveryDate.Name = "txtDeliveryDate";
            this.txtDeliveryDate.Size = new System.Drawing.Size(170, 30);
            this.txtDeliveryDate.TabIndex = 9;
            // 
            // lblOrderNote
            // 
            this.lblOrderNote.AutoSize = true;
            this.lblOrderNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrderNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblOrderNote.Location = new System.Drawing.Point(640, 94);
            this.lblOrderNote.Name = "lblOrderNote";
            this.lblOrderNote.Size = new System.Drawing.Size(79, 15);
            this.lblOrderNote.TabIndex = 10;
            this.lblOrderNote.Text = "Ghi chú đơn:";
            // 
            // txtOrderNote
            // 
            this.txtOrderNote.BorderRadius = 6;
            this.txtOrderNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOrderNote.Location = new System.Drawing.Point(715, 87);
            this.txtOrderNote.Name = "txtOrderNote";
            this.txtOrderNote.Size = new System.Drawing.Size(210, 30);
            this.txtOrderNote.TabIndex = 11;
            // 
            // lblTemplate
            // 
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTemplate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblTemplate.Location = new System.Drawing.Point(16, 134);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(123, 17);
            this.lblTemplate.TabIndex = 12;
            this.lblTemplate.Text = "Chọn Mẫu/Combo:";
            // 
            // cboTemplate
            // 
            this.cboTemplate.BorderRadius = 6;
            this.cboTemplate.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTemplate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTemplate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(47)))), ((int)(((byte)(61)))));
            this.cboTemplate.ItemHeight = 26;
            this.cboTemplate.Location = new System.Drawing.Point(148, 127);
            this.cboTemplate.Name = "cboTemplate";
            this.cboTemplate.Size = new System.Drawing.Size(380, 32);
            this.cboTemplate.TabIndex = 13;
            // 
            // btnLoadTemplate
            // 
            this.btnLoadTemplate.BorderRadius = 6;
            this.btnLoadTemplate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnLoadTemplate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadTemplate.ForeColor = System.Drawing.Color.White;
            this.btnLoadTemplate.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLoadTemplate.Location = new System.Drawing.Point(538, 127);
            this.btnLoadTemplate.Name = "btnLoadTemplate";
            this.btnLoadTemplate.Size = new System.Drawing.Size(155, 32);
            this.btnLoadTemplate.TabIndex = 14;
            this.btnLoadTemplate.Text = "Nạp món từ mẫu";
            this.btnLoadTemplate.Click += new System.EventHandler(this.btnLoadTemplate_Click);
            // 
            // grpAdd
            // 
            this.grpAdd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.grpAdd.BorderRadius = 10;
            this.grpAdd.Controls.Add(this.btnRemoveItem);
            this.grpAdd.Controls.Add(this.btnAddItem);
            this.grpAdd.Controls.Add(this.txtItemNote);
            this.grpAdd.Controls.Add(this.lblItemNote);
            this.grpAdd.Controls.Add(this.nudQty);
            this.grpAdd.Controls.Add(this.lblQty);
            this.grpAdd.Controls.Add(this.cboMenuItem);
            this.grpAdd.Controls.Add(this.lblMenuItem);
            this.grpAdd.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.grpAdd.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAdd.FillColor = System.Drawing.Color.White;
            this.grpAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAdd.ForeColor = System.Drawing.Color.White;
            this.grpAdd.Location = new System.Drawing.Point(0, 174);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(1080, 92);
            this.grpAdd.TabIndex = 1;
            this.grpAdd.Text = "Thêm / Tùy chỉnh món ăn (có cảnh báo món Hết)";
            // 
            // lblMenuItem
            // 
            this.lblMenuItem.AutoSize = true;
            this.lblMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMenuItem.Location = new System.Drawing.Point(16, 56);
            this.lblMenuItem.Name = "lblMenuItem";
            this.lblMenuItem.Size = new System.Drawing.Size(53, 15);
            this.lblMenuItem.TabIndex = 0;
            this.lblMenuItem.Text = "Món ăn:";
            // 
            // cboMenuItem
            // 
            this.cboMenuItem.BorderRadius = 6;
            this.cboMenuItem.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboMenuItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(47)))), ((int)(((byte)(61)))));
            this.cboMenuItem.ItemHeight = 26;
            this.cboMenuItem.Location = new System.Drawing.Point(72, 48);
            this.cboMenuItem.Name = "cboMenuItem";
            this.cboMenuItem.Size = new System.Drawing.Size(245, 32);
            this.cboMenuItem.TabIndex = 1;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblQty.Location = new System.Drawing.Point(325, 56);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(23, 15);
            this.lblQty.TabIndex = 2;
            this.lblQty.Text = "SL:";
            // 
            // nudQty
            // 
            this.nudQty.BorderRadius = 6;
            this.nudQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudQty.Location = new System.Drawing.Point(350, 48);
            this.nudQty.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(64, 32);
            this.nudQty.TabIndex = 3;
            this.nudQty.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblItemNote
            // 
            this.lblItemNote.AutoSize = true;
            this.lblItemNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblItemNote.Location = new System.Drawing.Point(422, 56);
            this.lblItemNote.Name = "lblItemNote";
            this.lblItemNote.Size = new System.Drawing.Size(81, 15);
            this.lblItemNote.TabIndex = 4;
            this.lblItemNote.Text = "Ghi chú món:";
            // 
            // txtItemNote
            // 
            this.txtItemNote.BorderRadius = 6;
            this.txtItemNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtItemNote.Location = new System.Drawing.Point(506, 48);
            this.txtItemNote.Name = "txtItemNote";
            this.txtItemNote.PlaceholderText = "Ít cay, không hành...";
            this.txtItemNote.Size = new System.Drawing.Size(165, 32);
            this.txtItemNote.TabIndex = 5;
            // 
            // btnAddItem
            // 
            this.btnAddItem.BorderRadius = 6;
            this.btnAddItem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnAddItem.Location = new System.Drawing.Point(680, 48);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(112, 32);
            this.btnAddItem.TabIndex = 6;
            this.btnAddItem.Text = "+ Thêm món";
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BorderRadius = 6;
            this.btnRemoveItem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnRemoveItem.Location = new System.Drawing.Point(800, 48);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(122, 32);
            this.btnRemoveItem.TabIndex = 7;
            this.btnRemoveItem.Text = "Xóa dòng chọn";
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.pnlFooter.BorderRadius = 10;
            this.pnlFooter.BorderThickness = 1;
            this.pnlFooter.Controls.Add(this.btnExportDocx);
            this.pnlFooter.Controls.Add(this.btnSaveOrder);
            this.pnlFooter.Controls.Add(this.btnReset);
            this.pnlFooter.Controls.Add(this.lblGrandTotal);
            this.pnlFooter.Controls.Add(this.lblVat);
            this.pnlFooter.Controls.Add(this.lblSurcharge);
            this.pnlFooter.Controls.Add(this.lblDiscount);
            this.pnlFooter.Controls.Add(this.lblSubtotal);
            this.pnlFooter.Controls.Add(this.lblStatusMsg);
            this.pnlFooter.Controls.Add(this.nudVat);
            this.pnlFooter.Controls.Add(this.lblVatInput);
            this.pnlFooter.Controls.Add(this.nudSurcharge);
            this.pnlFooter.Controls.Add(this.lblSurchargeInput);
            this.pnlFooter.Controls.Add(this.btnApplyDiscount);
            this.pnlFooter.Controls.Add(this.txtDiscountCode);
            this.pnlFooter.Controls.Add(this.lblDiscountCode);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.FillColor = System.Drawing.Color.White;
            this.pnlFooter.Location = new System.Drawing.Point(0, 486);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1080, 174);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblDiscountCode
            // 
            this.lblDiscountCode.AutoSize = true;
            this.lblDiscountCode.Location = new System.Drawing.Point(16, 22);
            this.lblDiscountCode.Name = "lblDiscountCode";
            this.lblDiscountCode.Size = new System.Drawing.Size(85, 17);
            this.lblDiscountCode.TabIndex = 0;
            this.lblDiscountCode.Text = "Mã giảm giá:";
            // 
            // txtDiscountCode
            // 
            this.txtDiscountCode.BorderRadius = 6;
            this.txtDiscountCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDiscountCode.Location = new System.Drawing.Point(110, 15);
            this.txtDiscountCode.Name = "txtDiscountCode";
            this.txtDiscountCode.PlaceholderText = "GIAM10 / GIAM20";
            this.txtDiscountCode.Size = new System.Drawing.Size(130, 30);
            this.txtDiscountCode.TabIndex = 1;
            // 
            // btnApplyDiscount
            // 
            this.btnApplyDiscount.BorderRadius = 6;
            this.btnApplyDiscount.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnApplyDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApplyDiscount.ForeColor = System.Drawing.Color.White;
            this.btnApplyDiscount.Location = new System.Drawing.Point(248, 15);
            this.btnApplyDiscount.Name = "btnApplyDiscount";
            this.btnApplyDiscount.Size = new System.Drawing.Size(78, 30);
            this.btnApplyDiscount.TabIndex = 2;
            this.btnApplyDiscount.Text = "Áp mã";
            this.btnApplyDiscount.Click += new System.EventHandler(this.btnApplyDiscount_Click);
            // 
            // lblSurchargeInput
            // 
            this.lblSurchargeInput.AutoSize = true;
            this.lblSurchargeInput.Location = new System.Drawing.Point(16, 62);
            this.lblSurchargeInput.Name = "lblSurchargeInput";
            this.lblSurchargeInput.Size = new System.Drawing.Size(75, 17);
            this.lblSurchargeInput.TabIndex = 3;
            this.lblSurchargeInput.Text = "Phụ phí (đ):";
            // 
            // nudSurcharge
            // 
            this.nudSurcharge.BorderRadius = 6;
            this.nudSurcharge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudSurcharge.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            this.nudSurcharge.Location = new System.Drawing.Point(110, 54);
            this.nudSurcharge.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudSurcharge.Name = "nudSurcharge";
            this.nudSurcharge.Size = new System.Drawing.Size(130, 30);
            this.nudSurcharge.TabIndex = 4;
            this.nudSurcharge.ThousandsSeparator = true;
            this.nudSurcharge.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.nudSurcharge.ValueChanged += new System.EventHandler(this.TotalsInput_Changed);
            // 
            // lblVatInput
            // 
            this.lblVatInput.AutoSize = true;
            this.lblVatInput.Location = new System.Drawing.Point(16, 100);
            this.lblVatInput.Name = "lblVatInput";
            this.lblVatInput.Size = new System.Drawing.Size(89, 17);
            this.lblVatInput.TabIndex = 5;
            this.lblVatInput.Text = "Thuế VAT (%):";
            // 
            // nudVat
            // 
            this.nudVat.BorderRadius = 6;
            this.nudVat.DecimalPlaces = 1;
            this.nudVat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudVat.Location = new System.Drawing.Point(110, 92);
            this.nudVat.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudVat.Name = "nudVat";
            this.nudVat.Size = new System.Drawing.Size(95, 30);
            this.nudVat.TabIndex = 6;
            this.nudVat.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.nudVat.ValueChanged += new System.EventHandler(this.TotalsInput_Changed);
            // 
            // lblStatusMsg
            // 
            this.lblStatusMsg.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatusMsg.Location = new System.Drawing.Point(16, 138);
            this.lblStatusMsg.Name = "lblStatusMsg";
            this.lblStatusMsg.Size = new System.Drawing.Size(580, 24);
            this.lblStatusMsg.TabIndex = 7;
            this.lblStatusMsg.Text = "Sẵn sàng.";
            this.lblStatusMsg.UseMnemonic = false;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Location = new System.Drawing.Point(345, 16);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(270, 22);
            this.lblSubtotal.TabIndex = 8;
            this.lblSubtotal.Text = "Tạm tính: 0 đ";
            // 
            // lblDiscount
            // 
            this.lblDiscount.Location = new System.Drawing.Point(345, 40);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(270, 22);
            this.lblDiscount.TabIndex = 9;
            this.lblDiscount.Text = "Giảm giá: 0 đ";
            // 
            // lblSurcharge
            // 
            this.lblSurcharge.Location = new System.Drawing.Point(345, 64);
            this.lblSurcharge.Name = "lblSurcharge";
            this.lblSurcharge.Size = new System.Drawing.Size(270, 22);
            this.lblSurcharge.TabIndex = 10;
            this.lblSurcharge.Text = "Phụ phí: 0 đ";
            // 
            // lblVat
            // 
            this.lblVat.Location = new System.Drawing.Point(345, 88);
            this.lblVat.Name = "lblVat";
            this.lblVat.Size = new System.Drawing.Size(270, 22);
            this.lblVat.TabIndex = 11;
            this.lblVat.Text = "Thuế VAT (8%): 0 đ";
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblGrandTotal.Location = new System.Drawing.Point(345, 114);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(280, 30);
            this.lblGrandTotal.TabIndex = 12;
            this.lblGrandTotal.Text = "TỔNG CỘNG: 0 đ";
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(214)))), ((int)(((byte)(224)))));
            this.btnReset.BorderRadius = 8;
            this.btnReset.BorderThickness = 1;
            this.btnReset.FillColor = System.Drawing.Color.White;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnReset.Location = new System.Drawing.Point(778, 22);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(105, 44);
            this.btnReset.TabIndex = 13;
            this.btnReset.Text = "Làm mới";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSaveOrder
            // 
            this.btnSaveOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveOrder.BorderRadius = 8;
            this.btnSaveOrder.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnSaveOrder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveOrder.ForeColor = System.Drawing.Color.White;
            this.btnSaveOrder.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSaveOrder.Location = new System.Drawing.Point(892, 22);
            this.btnSaveOrder.Name = "btnSaveOrder";
            this.btnSaveOrder.Size = new System.Drawing.Size(172, 44);
            this.btnSaveOrder.TabIndex = 14;
            this.btnSaveOrder.Text = "Lưu đơn (SQLite)";
            this.btnSaveOrder.Click += new System.EventHandler(this.btnSaveOrder_Click);
            // 
            // btnExportDocx
            // 
            this.btnExportDocx.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportDocx.BorderRadius = 8;
            this.btnExportDocx.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.btnExportDocx.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportDocx.ForeColor = System.Drawing.Color.White;
            this.btnExportDocx.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnExportDocx.Location = new System.Drawing.Point(778, 78);
            this.btnExportDocx.Name = "btnExportDocx";
            this.btnExportDocx.Size = new System.Drawing.Size(286, 50);
            this.btnExportDocx.TabIndex = 15;
            this.btnExportDocx.Text = "XUẤT PHIẾU ĐẶT MÓN (.DOCX)";
            this.btnExportDocx.Click += new System.EventHandler(this.btnExportDocx_Click);
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.dgvItems.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvItems.ColumnHeadersHeight = 36;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colTenMon,
            this.colDVT,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien,
            this.colGhiChu});
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(248)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(54)))), ((int)(((byte)(86)))));
            this.dgvItems.DefaultCellStyle = rowStyle;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            this.dgvItems.Location = new System.Drawing.Point(0, 266);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowTemplate.Height = 30;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(1080, 220);
            this.dgvItems.TabIndex = 3;
            this.dgvItems.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellEndEdit);
            // 
            // colSTT
            // 
            this.colSTT.FillWeight = 35F;
            this.colSTT.HeaderText = "STT";
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            // 
            // colTenMon
            // 
            this.colTenMon.FillWeight = 180F;
            this.colTenMon.HeaderText = "Tên món";
            this.colTenMon.Name = "colTenMon";
            this.colTenMon.ReadOnly = true;
            // 
            // colDVT
            // 
            this.colDVT.FillWeight = 55F;
            this.colDVT.HeaderText = "ĐVT";
            this.colDVT.Name = "colDVT";
            this.colDVT.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.FillWeight = 65F;
            this.colSoLuong.HeaderText = "Số lượng";
            this.colSoLuong.Name = "colSoLuong";
            // 
            // colDonGia
            // 
            this.colDonGia.FillWeight = 90F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            this.colThanhTien.FillWeight = 100F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // 
            // colGhiChu
            // 
            this.colGhiChu.FillWeight = 150F;
            this.colGhiChu.HeaderText = "Ghi chú món";
            this.colGhiChu.Name = "colGhiChu";
            // 
            // frmLenDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1080, 660);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmLenDon";
            this.Text = "Lên đơn món ăn theo mẫu & Xuất .docx";
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSurcharge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox grpInfo;
        private System.Windows.Forms.Label lblOrderCode;
        private Guna.UI2.WinForms.Guna2TextBox txtOrderCode;
        private System.Windows.Forms.Label lblCustomer;
        private Guna.UI2.WinForms.Guna2TextBox txtCustomerName;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtCustomerPhone;
        private System.Windows.Forms.Label lblTable;
        private Guna.UI2.WinForms.Guna2TextBox txtTableOrAddress;
        private System.Windows.Forms.Label lblDeliveryDate;
        private Guna.UI2.WinForms.Guna2TextBox txtDeliveryDate;
        private System.Windows.Forms.Label lblOrderNote;
        private Guna.UI2.WinForms.Guna2TextBox txtOrderNote;
        private System.Windows.Forms.Label lblTemplate;
        private Guna.UI2.WinForms.Guna2ComboBox cboTemplate;
        private Guna.UI2.WinForms.Guna2Button btnLoadTemplate;
        private Guna.UI2.WinForms.Guna2GroupBox grpAdd;
        private System.Windows.Forms.Label lblMenuItem;
        private Guna.UI2.WinForms.Guna2ComboBox cboMenuItem;
        private System.Windows.Forms.Label lblQty;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudQty;
        private System.Windows.Forms.Label lblItemNote;
        private Guna.UI2.WinForms.Guna2TextBox txtItemNote;
        private Guna.UI2.WinForms.Guna2Button btnAddItem;
        private Guna.UI2.WinForms.Guna2Button btnRemoveItem;
        private Guna.UI2.WinForms.Guna2Panel pnlFooter;
        private System.Windows.Forms.Label lblDiscountCode;
        private Guna.UI2.WinForms.Guna2TextBox txtDiscountCode;
        private Guna.UI2.WinForms.Guna2Button btnApplyDiscount;
        private System.Windows.Forms.Label lblSurchargeInput;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudSurcharge;
        private System.Windows.Forms.Label lblVatInput;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudVat;
        private System.Windows.Forms.Label lblStatusMsg;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblSurcharge;
        private System.Windows.Forms.Label lblVat;
        private System.Windows.Forms.Label lblGrandTotal;
        private Guna.UI2.WinForms.Guna2Button btnReset;
        private Guna.UI2.WinForms.Guna2Button btnSaveOrder;
        private Guna.UI2.WinForms.Guna2Button btnExportDocx;
        private Guna.UI2.WinForms.Guna2DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDVT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
    }
}
