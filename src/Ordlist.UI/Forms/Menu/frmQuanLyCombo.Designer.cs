namespace Ordlist.UI.Forms.Menu
{
    partial class frmQuanLyCombo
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
            this.grpList = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lstTemplates = new System.Windows.Forms.ListBox();
            this.pnlLeftBtns = new System.Windows.Forms.Panel();
            this.btnDel = new Guna.UI2.WinForms.Guna2Button();
            this.btnNew = new Guna.UI2.WinForms.Guna2Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvTplItems = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpAddDish = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnRemoveDish = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddDish = new Guna.UI2.WinForms.Guna2Button();
            this.txtDishNote = new Guna.UI2.WinForms.Guna2TextBox();
            this.nudDefaultQty = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.cboDish = new Guna.UI2.WinForms.Guna2ComboBox();
            this.grpInfo = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.txtDefaultNote = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDefaultNote = new System.Windows.Forms.Label();
            this.txtDesc = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.grpList.SuspendLayout();
            this.pnlLeftBtns.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTplItems)).BeginInit();
            this.grpAddDish.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultQty)).BeginInit();
            this.grpInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpList
            // 
            this.grpList.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.grpList.BorderRadius = 10;
            this.grpList.Controls.Add(this.lstTemplates);
            this.grpList.Controls.Add(this.pnlLeftBtns);
            this.grpList.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.grpList.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpList.FillColor = System.Drawing.Color.White;
            this.grpList.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpList.ForeColor = System.Drawing.Color.White;
            this.grpList.Location = new System.Drawing.Point(0, 0);
            this.grpList.Name = "grpList";
            this.grpList.Padding = new System.Windows.Forms.Padding(10, 46, 10, 10);
            this.grpList.Size = new System.Drawing.Size(315, 620);
            this.grpList.TabIndex = 0;
            this.grpList.Text = "Danh sách Combo / Thực đơn mẫu";
            // 
            // lstTemplates
            // 
            this.lstTemplates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstTemplates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstTemplates.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstTemplates.FormattingEnabled = true;
            this.lstTemplates.ItemHeight = 22;
            this.lstTemplates.Location = new System.Drawing.Point(10, 46);
            this.lstTemplates.Name = "lstTemplates";
            this.lstTemplates.Size = new System.Drawing.Size(295, 514);
            this.lstTemplates.TabIndex = 0;
            this.lstTemplates.SelectedIndexChanged += new System.EventHandler(this.lstTemplates_SelectedIndexChanged);
            // 
            // pnlLeftBtns
            // 
            this.pnlLeftBtns.Controls.Add(this.btnDel);
            this.pnlLeftBtns.Controls.Add(this.btnNew);
            this.pnlLeftBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLeftBtns.Location = new System.Drawing.Point(10, 560);
            this.pnlLeftBtns.Name = "pnlLeftBtns";
            this.pnlLeftBtns.Size = new System.Drawing.Size(295, 50);
            this.pnlLeftBtns.TabIndex = 1;
            // 
            // btnNew
            // 
            this.btnNew.BorderRadius = 6;
            this.btnNew.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(0, 8);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(142, 36);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "+ Tạo mẫu mới";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnDel
            // 
            this.btnDel.BorderRadius = 6;
            this.btnDel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnDel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDel.ForeColor = System.Drawing.Color.White;
            this.btnDel.Location = new System.Drawing.Point(150, 8);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(142, 36);
            this.btnDel.TabIndex = 1;
            this.btnDel.Text = "Xóa mẫu";
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.dgvTplItems);
            this.pnlRight.Controls.Add(this.grpAddDish);
            this.pnlRight.Controls.Add(this.grpInfo);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(315, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.pnlRight.Size = new System.Drawing.Size(745, 620);
            this.pnlRight.TabIndex = 1;
            // 
            // grpInfo
            // 
            this.grpInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.grpInfo.BorderRadius = 10;
            this.grpInfo.Controls.Add(this.btnSave);
            this.grpInfo.Controls.Add(this.txtDefaultNote);
            this.grpInfo.Controls.Add(this.lblDefaultNote);
            this.grpInfo.Controls.Add(this.txtDesc);
            this.grpInfo.Controls.Add(this.lblDesc);
            this.grpInfo.Controls.Add(this.txtName);
            this.grpInfo.Controls.Add(this.lblName);
            this.grpInfo.Controls.Add(this.txtCode);
            this.grpInfo.Controls.Add(this.lblCode);
            this.grpInfo.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.grpInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInfo.FillColor = System.Drawing.Color.White;
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpInfo.ForeColor = System.Drawing.Color.White;
            this.grpInfo.Location = new System.Drawing.Point(12, 0);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(733, 178);
            this.grpInfo.TabIndex = 0;
            this.grpInfo.Text = "Thông tin Thực đơn mẫu";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCode.Location = new System.Drawing.Point(15, 58);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(71, 15);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "Mã mẫu (*):";
            // 
            // txtCode
            // 
            this.txtCode.BorderRadius = 6;
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCode.Location = new System.Drawing.Point(115, 51);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(190, 30);
            this.txtCode.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblName.Location = new System.Drawing.Point(322, 58);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(74, 15);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Tên mẫu (*):";
            // 
            // txtName
            // 
            this.txtName.BorderRadius = 6;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtName.Location = new System.Drawing.Point(412, 51);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 30);
            this.txtName.TabIndex = 3;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDesc.Location = new System.Drawing.Point(15, 96);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(42, 15);
            this.lblDesc.TabIndex = 4;
            this.lblDesc.Text = "Mô tả:";
            // 
            // txtDesc
            // 
            this.txtDesc.BorderRadius = 6;
            this.txtDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDesc.Location = new System.Drawing.Point(115, 89);
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(597, 30);
            this.txtDesc.TabIndex = 5;
            // 
            // lblDefaultNote
            // 
            this.lblDefaultNote.AutoSize = true;
            this.lblDefaultNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDefaultNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDefaultNote.Location = new System.Drawing.Point(15, 134);
            this.lblDefaultNote.Name = "lblDefaultNote";
            this.lblDefaultNote.Size = new System.Drawing.Size(108, 15);
            this.lblDefaultNote.TabIndex = 6;
            this.lblDefaultNote.Text = "Ghi chú mặc định:";
            // 
            // txtDefaultNote
            // 
            this.txtDefaultNote.BorderRadius = 6;
            this.txtDefaultNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDefaultNote.Location = new System.Drawing.Point(132, 127);
            this.txtDefaultNote.Name = "txtDefaultNote";
            this.txtDefaultNote.Size = new System.Drawing.Size(422, 30);
            this.txtDefaultNote.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 6;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(564, 127);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(148, 32);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Lưu Thực Đơn Mẫu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpAddDish
            // 
            this.grpAddDish.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.grpAddDish.BorderRadius = 10;
            this.grpAddDish.Controls.Add(this.btnRemoveDish);
            this.grpAddDish.Controls.Add(this.btnAddDish);
            this.grpAddDish.Controls.Add(this.txtDishNote);
            this.grpAddDish.Controls.Add(this.nudDefaultQty);
            this.grpAddDish.Controls.Add(this.cboDish);
            this.grpAddDish.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.grpAddDish.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAddDish.FillColor = System.Drawing.Color.White;
            this.grpAddDish.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAddDish.ForeColor = System.Drawing.Color.White;
            this.grpAddDish.Location = new System.Drawing.Point(12, 178);
            this.grpAddDish.Name = "grpAddDish";
            this.grpAddDish.Size = new System.Drawing.Size(733, 92);
            this.grpAddDish.TabIndex = 1;
            this.grpAddDish.Text = "Thêm món vào Combo";
            // 
            // cboDish
            // 
            this.cboDish.BorderRadius = 6;
            this.cboDish.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboDish.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDish.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboDish.ItemHeight = 26;
            this.cboDish.Location = new System.Drawing.Point(15, 48);
            this.cboDish.Name = "cboDish";
            this.cboDish.Size = new System.Drawing.Size(280, 32);
            this.cboDish.TabIndex = 0;
            // 
            // nudDefaultQty
            // 
            this.nudDefaultQty.BorderRadius = 6;
            this.nudDefaultQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudDefaultQty.Location = new System.Drawing.Point(304, 48);
            this.nudDefaultQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudDefaultQty.Name = "nudDefaultQty";
            this.nudDefaultQty.Size = new System.Drawing.Size(66, 32);
            this.nudDefaultQty.TabIndex = 1;
            this.nudDefaultQty.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.nudDefaultQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtDishNote
            // 
            this.txtDishNote.BorderRadius = 6;
            this.txtDishNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDishNote.Location = new System.Drawing.Point(378, 48);
            this.txtDishNote.Name = "txtDishNote";
            this.txtDishNote.PlaceholderText = "Ghi chú mặc định...";
            this.txtDishNote.Size = new System.Drawing.Size(172, 32);
            this.txtDishNote.TabIndex = 2;
            // 
            // btnAddDish
            // 
            this.btnAddDish.BorderRadius = 6;
            this.btnAddDish.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnAddDish.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddDish.ForeColor = System.Drawing.Color.White;
            this.btnAddDish.Location = new System.Drawing.Point(558, 48);
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.Size = new System.Drawing.Size(76, 32);
            this.btnAddDish.TabIndex = 3;
            this.btnAddDish.Text = "+ Thêm";
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            // 
            // btnRemoveDish
            // 
            this.btnRemoveDish.BorderRadius = 6;
            this.btnRemoveDish.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnRemoveDish.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveDish.ForeColor = System.Drawing.Color.White;
            this.btnRemoveDish.Location = new System.Drawing.Point(640, 48);
            this.btnRemoveDish.Name = "btnRemoveDish";
            this.btnRemoveDish.Size = new System.Drawing.Size(76, 32);
            this.btnRemoveDish.TabIndex = 4;
            this.btnRemoveDish.Text = "Bỏ món";
            this.btnRemoveDish.Click += new System.EventHandler(this.btnRemoveDish_Click);
            // 
            // dgvTplItems
            // 
            this.dgvTplItems.AllowUserToAddRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.dgvTplItems.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvTplItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTplItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvTplItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTplItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvTplItems.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvTplItems.ColumnHeadersHeight = 36;
            this.dgvTplItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colQty,
            this.colPrice,
            this.colNote});
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(234)))), ((int)(((byte)(248)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(54)))), ((int)(((byte)(86)))));
            this.dgvTplItems.DefaultCellStyle = rowStyle;
            this.dgvTplItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTplItems.EnableHeadersVisualStyles = false;
            this.dgvTplItems.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            this.dgvTplItems.Location = new System.Drawing.Point(12, 270);
            this.dgvTplItems.Name = "dgvTplItems";
            this.dgvTplItems.ReadOnly = true;
            this.dgvTplItems.RowHeadersVisible = false;
            this.dgvTplItems.RowTemplate.Height = 30;
            this.dgvTplItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTplItems.Size = new System.Drawing.Size(733, 350);
            this.dgvTplItems.TabIndex = 2;
            // 
            // colCode
            // 
            this.colCode.HeaderText = "Mã món";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            // 
            // colName
            // 
            this.colName.HeaderText = "Tên món";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.HeaderText = "SL mặc định";
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colPrice
            // 
            this.colPrice.HeaderText = "Đơn giá";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            // 
            // colNote
            // 
            this.colNote.HeaderText = "Ghi chú mặc định";
            this.colNote.Name = "colNote";
            this.colNote.ReadOnly = true;
            // 
            // frmQuanLyCombo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1060, 620);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.grpList);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmQuanLyCombo";
            this.Text = "Quản lý Combo / Thực đơn mẫu";
            this.grpList.ResumeLayout(false);
            this.pnlLeftBtns.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTplItems)).EndInit();
            this.grpAddDish.ResumeLayout(false);
            this.grpAddDish.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultQty)).EndInit();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox grpList;
        private System.Windows.Forms.ListBox lstTemplates;
        private System.Windows.Forms.Panel pnlLeftBtns;
        private Guna.UI2.WinForms.Guna2Button btnNew;
        private Guna.UI2.WinForms.Guna2Button btnDel;
        private System.Windows.Forms.Panel pnlRight;
        private Guna.UI2.WinForms.Guna2GroupBox grpInfo;
        private System.Windows.Forms.Label lblCode;
        private Guna.UI2.WinForms.Guna2TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private System.Windows.Forms.Label lblDesc;
        private Guna.UI2.WinForms.Guna2TextBox txtDesc;
        private System.Windows.Forms.Label lblDefaultNote;
        private Guna.UI2.WinForms.Guna2TextBox txtDefaultNote;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2GroupBox grpAddDish;
        private Guna.UI2.WinForms.Guna2ComboBox cboDish;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudDefaultQty;
        private Guna.UI2.WinForms.Guna2TextBox txtDishNote;
        private Guna.UI2.WinForms.Guna2Button btnAddDish;
        private Guna.UI2.WinForms.Guna2Button btnRemoveDish;
        private Guna.UI2.WinForms.Guna2DataGridView dgvTplItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
    }
}
