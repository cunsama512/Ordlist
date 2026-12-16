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
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.btnLoadTemplate = new System.Windows.Forms.Button();
            this.cboTemplate = new System.Windows.Forms.ComboBox();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.txtOrderNote = new System.Windows.Forms.TextBox();
            this.lblOrderNote = new System.Windows.Forms.Label();
            this.txtDeliveryDate = new System.Windows.Forms.TextBox();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.txtTableOrAddress = new System.Windows.Forms.TextBox();
            this.lblTable = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtOrderCode = new System.Windows.Forms.TextBox();
            this.lblOrderCode = new System.Windows.Forms.Label();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.txtItemNote = new System.Windows.Forms.TextBox();
            this.lblItemNote = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.cboMenuItem = new System.Windows.Forms.ComboBox();
            this.lblMenuItem = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnExportDocx = new System.Windows.Forms.Button();
            this.btnSaveOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.lblVat = new System.Windows.Forms.Label();
            this.lblSurcharge = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblStatusMsg = new System.Windows.Forms.Label();
            this.nudVat = new System.Windows.Forms.NumericUpDown();
            this.lblVatInput = new System.Windows.Forms.Label();
            this.nudSurcharge = new System.Windows.Forms.NumericUpDown();
            this.lblSurchargeInput = new System.Windows.Forms.Label();
            this.btnApplyDiscount = new System.Windows.Forms.Button();
            this.txtDiscountCode = new System.Windows.Forms.TextBox();
            this.lblDiscountCode = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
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
            this.grpInfo.BackColor = System.Drawing.Color.White;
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
            this.grpInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInfo.Location = new System.Drawing.Point(0, 0);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(1060, 148);
            this.grpInfo.TabIndex = 0;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin khách hàng & Nạp Thực đơn mẫu / Combo";
            // 
            // lblOrderCode
            // 
            this.lblOrderCode.AutoSize = true;
            this.lblOrderCode.Location = new System.Drawing.Point(15, 28);
            this.lblOrderCode.Name = "lblOrderCode";
            this.lblOrderCode.Size = new System.Drawing.Size(58, 17);
            this.lblOrderCode.TabIndex = 0;
            this.lblOrderCode.Text = "Mã đơn:";
            // 
            // txtOrderCode
            // 
            this.txtOrderCode.Location = new System.Drawing.Point(105, 25);
            this.txtOrderCode.Name = "txtOrderCode";
            this.txtOrderCode.ReadOnly = true;
            this.txtOrderCode.Size = new System.Drawing.Size(175, 24);
            this.txtOrderCode.TabIndex = 1;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(295, 28);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(96, 17);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Khách hàng (*):";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(405, 25);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(220, 24);
            this.txtCustomerName.TabIndex = 3;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(640, 28);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(34, 17);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "SĐT:";
            // 
            // txtCustomerPhone
            // 
            this.txtCustomerPhone.Location = new System.Drawing.Point(685, 25);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.Size = new System.Drawing.Size(145, 24);
            this.txtCustomerPhone.TabIndex = 5;
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Location = new System.Drawing.Point(15, 62);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(85, 17);
            this.lblTable.TabIndex = 6;
            this.lblTable.Text = "Bàn / Địa chỉ:";
            // 
            // txtTableOrAddress
            // 
            this.txtTableOrAddress.Location = new System.Drawing.Point(105, 59);
            this.txtTableOrAddress.Name = "txtTableOrAddress";
            this.txtTableOrAddress.Size = new System.Drawing.Size(250, 24);
            this.txtTableOrAddress.TabIndex = 7;
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.AutoSize = true;
            this.lblDeliveryDate.Location = new System.Drawing.Point(370, 62);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(78, 17);
            this.lblDeliveryDate.TabIndex = 8;
            this.lblDeliveryDate.Text = "Giờ giao/ăn:";
            // 
            // txtDeliveryDate
            // 
            this.txtDeliveryDate.Location = new System.Drawing.Point(455, 59);
            this.txtDeliveryDate.Name = "txtDeliveryDate";
            this.txtDeliveryDate.Size = new System.Drawing.Size(170, 24);
            this.txtDeliveryDate.TabIndex = 9;
            // 
            // lblOrderNote
            // 
            this.lblOrderNote.AutoSize = true;
            this.lblOrderNote.Location = new System.Drawing.Point(640, 62);
            this.lblOrderNote.Name = "lblOrderNote";
            this.lblOrderNote.Size = new System.Drawing.Size(82, 17);
            this.lblOrderNote.TabIndex = 10;
            this.lblOrderNote.Text = "Ghi chú đơn:";
            // 
            // txtOrderNote
            // 
            this.txtOrderNote.Location = new System.Drawing.Point(730, 59);
            this.txtOrderNote.Name = "txtOrderNote";
            this.txtOrderNote.Size = new System.Drawing.Size(260, 24);
            this.txtOrderNote.TabIndex = 11;
            // 
            // lblTemplate
            // 
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTemplate.Location = new System.Drawing.Point(15, 102);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(123, 17);
            this.lblTemplate.TabIndex = 12;
            this.lblTemplate.Text = "Chọn Mẫu/Combo:";
            // 
            // cboTemplate
            // 
            this.cboTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTemplate.FormattingEnabled = true;
            this.cboTemplate.Location = new System.Drawing.Point(145, 99);
            this.cboTemplate.Name = "cboTemplate";
            this.cboTemplate.Size = new System.Drawing.Size(370, 25);
            this.cboTemplate.TabIndex = 13;
            // 
            // btnLoadTemplate
            // 
            this.btnLoadTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnLoadTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadTemplate.ForeColor = System.Drawing.Color.White;
            this.btnLoadTemplate.Location = new System.Drawing.Point(525, 97);
            this.btnLoadTemplate.Name = "btnLoadTemplate";
            this.btnLoadTemplate.Size = new System.Drawing.Size(145, 30);
            this.btnLoadTemplate.TabIndex = 14;
            this.btnLoadTemplate.Text = "Nạp món từ mẫu";
            this.btnLoadTemplate.UseVisualStyleBackColor = false;
            this.btnLoadTemplate.Click += new System.EventHandler(this.btnLoadTemplate_Click);
            // 
            // grpAdd
            // 
            this.grpAdd.BackColor = System.Drawing.Color.White;
            this.grpAdd.Controls.Add(this.btnRemoveItem);
            this.grpAdd.Controls.Add(this.btnAddItem);
            this.grpAdd.Controls.Add(this.txtItemNote);
            this.grpAdd.Controls.Add(this.lblItemNote);
            this.grpAdd.Controls.Add(this.nudQty);
            this.grpAdd.Controls.Add(this.lblQty);
            this.grpAdd.Controls.Add(this.cboMenuItem);
            this.grpAdd.Controls.Add(this.lblMenuItem);
            this.grpAdd.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAdd.Location = new System.Drawing.Point(0, 148);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(1060, 72);
            this.grpAdd.TabIndex = 1;
            this.grpAdd.TabStop = false;
            this.grpAdd.Text = "Thêm / Tùy chỉnh món ăn (có cảnh báo món Hết)";
            // 
            // lblMenuItem
            // 
            this.lblMenuItem.AutoSize = true;
            this.lblMenuItem.Location = new System.Drawing.Point(15, 30);
            this.lblMenuItem.Name = "lblMenuItem";
            this.lblMenuItem.Size = new System.Drawing.Size(56, 17);
            this.lblMenuItem.TabIndex = 0;
            this.lblMenuItem.Text = "Món ăn:";
            // 
            // cboMenuItem
            // 
            this.cboMenuItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMenuItem.FormattingEnabled = true;
            this.cboMenuItem.Location = new System.Drawing.Point(75, 27);
            this.cboMenuItem.Name = "cboMenuItem";
            this.cboMenuItem.Size = new System.Drawing.Size(320, 25);
            this.cboMenuItem.TabIndex = 1;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(405, 30);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(24, 17);
            this.lblQty.TabIndex = 2;
            this.lblQty.Text = "SL:";
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(432, 27);
            this.nudQty.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(65, 24);
            this.nudQty.TabIndex = 3;
            this.nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblItemNote
            // 
            this.lblItemNote.AutoSize = true;
            this.lblItemNote.Location = new System.Drawing.Point(510, 30);
            this.lblItemNote.Name = "lblItemNote";
            this.lblItemNote.Size = new System.Drawing.Size(84, 17);
            this.lblItemNote.TabIndex = 4;
            this.lblItemNote.Text = "Ghi chú món:";
            // 
            // txtItemNote
            // 
            this.txtItemNote.Location = new System.Drawing.Point(600, 27);
            this.txtItemNote.Name = "txtItemNote";
            this.txtItemNote.PlaceholderText = "Ít cay, không hành...";
            this.txtItemNote.Size = new System.Drawing.Size(195, 24);
            this.txtItemNote.TabIndex = 5;
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(805, 25);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(105, 30);
            this.btnAddItem.TabIndex = 6;
            this.btnAddItem.Text = "+ Thêm món";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(918, 25);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(115, 30);
            this.btnRemoveItem.TabIndex = 7;
            this.btnRemoveItem.Text = "Xóa dòng chọn";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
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
            this.pnlFooter.Location = new System.Drawing.Point(0, 488);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1060, 162);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblDiscountCode
            // 
            this.lblDiscountCode.AutoSize = true;
            this.lblDiscountCode.Location = new System.Drawing.Point(15, 18);
            this.lblDiscountCode.Name = "lblDiscountCode";
            this.lblDiscountCode.Size = new System.Drawing.Size(85, 17);
            this.lblDiscountCode.TabIndex = 0;
            this.lblDiscountCode.Text = "Mã giảm giá:";
            // 
            // txtDiscountCode
            // 
            this.txtDiscountCode.Location = new System.Drawing.Point(108, 15);
            this.txtDiscountCode.Name = "txtDiscountCode";
            this.txtDiscountCode.PlaceholderText = "GIAM10 / GIAM20";
            this.txtDiscountCode.Size = new System.Drawing.Size(120, 24);
            this.txtDiscountCode.TabIndex = 1;
            // 
            // btnApplyDiscount
            // 
            this.btnApplyDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyDiscount.Location = new System.Drawing.Point(234, 14);
            this.btnApplyDiscount.Name = "btnApplyDiscount";
            this.btnApplyDiscount.Size = new System.Drawing.Size(72, 28);
            this.btnApplyDiscount.TabIndex = 2;
            this.btnApplyDiscount.Text = "Áp mã";
            this.btnApplyDiscount.UseVisualStyleBackColor = true;
            this.btnApplyDiscount.Click += new System.EventHandler(this.btnApplyDiscount_Click);
            // 
            // lblSurchargeInput
            // 
            this.lblSurchargeInput.AutoSize = true;
            this.lblSurchargeInput.Location = new System.Drawing.Point(15, 56);
            this.lblSurchargeInput.Name = "lblSurchargeInput";
            this.lblSurchargeInput.Size = new System.Drawing.Size(75, 17);
            this.lblSurchargeInput.TabIndex = 3;
            this.lblSurchargeInput.Text = "Phụ phí (đ):";
            // 
            // nudSurcharge
            // 
            this.nudSurcharge.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            this.nudSurcharge.Location = new System.Drawing.Point(108, 53);
            this.nudSurcharge.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudSurcharge.Name = "nudSurcharge";
            this.nudSurcharge.Size = new System.Drawing.Size(120, 24);
            this.nudSurcharge.TabIndex = 4;
            this.nudSurcharge.ThousandsSeparator = true;
            this.nudSurcharge.ValueChanged += new System.EventHandler(this.TotalsInput_Changed);
            // 
            // lblVatInput
            // 
            this.lblVatInput.AutoSize = true;
            this.lblVatInput.Location = new System.Drawing.Point(15, 92);
            this.lblVatInput.Name = "lblVatInput";
            this.lblVatInput.Size = new System.Drawing.Size(89, 17);
            this.lblVatInput.TabIndex = 5;
            this.lblVatInput.Text = "Thuế VAT (%):";
            // 
            // nudVat
            // 
            this.nudVat.DecimalPlaces = 1;
            this.nudVat.Location = new System.Drawing.Point(108, 89);
            this.nudVat.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudVat.Name = "nudVat";
            this.nudVat.Size = new System.Drawing.Size(80, 24);
            this.nudVat.TabIndex = 6;
            this.nudVat.ValueChanged += new System.EventHandler(this.TotalsInput_Changed);
            // 
            // lblStatusMsg
            // 
            this.lblStatusMsg.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatusMsg.Location = new System.Drawing.Point(15, 128);
            this.lblStatusMsg.Name = "lblStatusMsg";
            this.lblStatusMsg.Size = new System.Drawing.Size(560, 24);
            this.lblStatusMsg.TabIndex = 7;
            this.lblStatusMsg.Text = "Sẵn sàng.";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Location = new System.Drawing.Point(420, 14);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(270, 22);
            this.lblSubtotal.TabIndex = 8;
            this.lblSubtotal.Text = "Tạm tính: 0 đ";
            // 
            // lblDiscount
            // 
            this.lblDiscount.Location = new System.Drawing.Point(420, 38);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(270, 22);
            this.lblDiscount.TabIndex = 9;
            this.lblDiscount.Text = "Giảm giá: 0 đ";
            // 
            // lblSurcharge
            // 
            this.lblSurcharge.Location = new System.Drawing.Point(420, 62);
            this.lblSurcharge.Name = "lblSurcharge";
            this.lblSurcharge.Size = new System.Drawing.Size(270, 22);
            this.lblSurcharge.TabIndex = 10;
            this.lblSurcharge.Text = "Phụ phí: 0 đ";
            // 
            // lblVat
            // 
            this.lblVat.Location = new System.Drawing.Point(420, 86);
            this.lblVat.Name = "lblVat";
            this.lblVat.Size = new System.Drawing.Size(270, 22);
            this.lblVat.TabIndex = 11;
            this.lblVat.Text = "Thuế VAT (8%): 0 đ";
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblGrandTotal.Location = new System.Drawing.Point(420, 114);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(320, 32);
            this.lblGrandTotal.TabIndex = 12;
            this.lblGrandTotal.Text = "TỔNG CỘNG: 0 đ";
            // 
            // btnReset
            // 
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Location = new System.Drawing.Point(755, 22);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(105, 42);
            this.btnReset.TabIndex = 13;
            this.btnReset.Text = "Làm mới";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSaveOrder
            // 
            this.btnSaveOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnSaveOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveOrder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveOrder.ForeColor = System.Drawing.Color.White;
            this.btnSaveOrder.Location = new System.Drawing.Point(870, 22);
            this.btnSaveOrder.Name = "btnSaveOrder";
            this.btnSaveOrder.Size = new System.Drawing.Size(155, 42);
            this.btnSaveOrder.TabIndex = 14;
            this.btnSaveOrder.Text = "Lưu đơn (SQLite)";
            this.btnSaveOrder.UseVisualStyleBackColor = false;
            this.btnSaveOrder.Click += new System.EventHandler(this.btnSaveOrder_Click);
            // 
            // btnExportDocx
            // 
            this.btnExportDocx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.btnExportDocx.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportDocx.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnExportDocx.ForeColor = System.Drawing.Color.White;
            this.btnExportDocx.Location = new System.Drawing.Point(755, 78);
            this.btnExportDocx.Name = "btnExportDocx";
            this.btnExportDocx.Size = new System.Drawing.Size(270, 48);
            this.btnExportDocx.TabIndex = 15;
            this.btnExportDocx.Text = "Xuất Phiếu .docx";
            this.btnExportDocx.UseVisualStyleBackColor = false;
            this.btnExportDocx.Click += new System.EventHandler(this.btnExportDocx_Click);
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colTenMon,
            this.colDVT,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien,
            this.colGhiChu});
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.Location = new System.Drawing.Point(0, 220);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(1060, 268);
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
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1060, 650);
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

        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblOrderCode;
        private System.Windows.Forms.TextBox txtOrderCode;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.TextBox txtTableOrAddress;
        private System.Windows.Forms.Label lblDeliveryDate;
        private System.Windows.Forms.TextBox txtDeliveryDate;
        private System.Windows.Forms.Label lblOrderNote;
        private System.Windows.Forms.TextBox txtOrderNote;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.ComboBox cboTemplate;
        private System.Windows.Forms.Button btnLoadTemplate;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblMenuItem;
        private System.Windows.Forms.ComboBox cboMenuItem;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Label lblItemNote;
        private System.Windows.Forms.TextBox txtItemNote;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblDiscountCode;
        private System.Windows.Forms.TextBox txtDiscountCode;
        private System.Windows.Forms.Button btnApplyDiscount;
        private System.Windows.Forms.Label lblSurchargeInput;
        private System.Windows.Forms.NumericUpDown nudSurcharge;
        private System.Windows.Forms.Label lblVatInput;
        private System.Windows.Forms.NumericUpDown nudVat;
        private System.Windows.Forms.Label lblStatusMsg;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblSurcharge;
        private System.Windows.Forms.Label lblVat;
        private System.Windows.Forms.Label lblGrandTotal;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSaveOrder;
        private System.Windows.Forms.Button btnExportDocx;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDVT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
    }
}
