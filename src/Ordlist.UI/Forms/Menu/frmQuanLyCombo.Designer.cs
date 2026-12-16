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
            this.grpList = new System.Windows.Forms.GroupBox();
            this.lstTemplates = new System.Windows.Forms.ListBox();
            this.pnlLeftBtns = new System.Windows.Forms.Panel();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvTplItems = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpAddDish = new System.Windows.Forms.GroupBox();
            this.btnRemoveDish = new System.Windows.Forms.Button();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.txtDishNote = new System.Windows.Forms.TextBox();
            this.nudDefaultQty = new System.Windows.Forms.NumericUpDown();
            this.cboDish = new System.Windows.Forms.ComboBox();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtDefaultNote = new System.Windows.Forms.TextBox();
            this.lblDefaultNote = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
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
            this.grpList.BackColor = System.Drawing.Color.White;
            this.grpList.Controls.Add(this.lstTemplates);
            this.grpList.Controls.Add(this.pnlLeftBtns);
            this.grpList.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpList.Location = new System.Drawing.Point(0, 0);
            this.grpList.Name = "grpList";
            this.grpList.Padding = new System.Windows.Forms.Padding(10);
            this.grpList.Size = new System.Drawing.Size(310, 600);
            this.grpList.TabIndex = 0;
            this.grpList.TabStop = false;
            this.grpList.Text = "Danh sách Combo / Thực đơn mẫu";
            // 
            // lstTemplates
            // 
            this.lstTemplates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstTemplates.FormattingEnabled = true;
            this.lstTemplates.ItemHeight = 17;
            this.lstTemplates.Location = new System.Drawing.Point(10, 27);
            this.lstTemplates.Name = "lstTemplates";
            this.lstTemplates.Size = new System.Drawing.Size(290, 519);
            this.lstTemplates.TabIndex = 0;
            this.lstTemplates.SelectedIndexChanged += new System.EventHandler(this.lstTemplates_SelectedIndexChanged);
            // 
            // pnlLeftBtns
            // 
            this.pnlLeftBtns.Controls.Add(this.btnDel);
            this.pnlLeftBtns.Controls.Add(this.btnNew);
            this.pnlLeftBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLeftBtns.Location = new System.Drawing.Point(10, 546);
            this.pnlLeftBtns.Name = "pnlLeftBtns";
            this.pnlLeftBtns.Size = new System.Drawing.Size(290, 44);
            this.pnlLeftBtns.TabIndex = 1;
            // 
            // btnNew
            // 
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Location = new System.Drawing.Point(0, 6);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(140, 32);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "+ Tạo mẫu mới";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnDel
            // 
            this.btnDel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.ForeColor = System.Drawing.Color.White;
            this.btnDel.Location = new System.Drawing.Point(150, 6);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(135, 32);
            this.btnDel.TabIndex = 1;
            this.btnDel.Text = "Xóa mẫu";
            this.btnDel.UseVisualStyleBackColor = false;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.dgvTplItems);
            this.pnlRight.Controls.Add(this.grpAddDish);
            this.pnlRight.Controls.Add(this.grpInfo);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(310, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlRight.Size = new System.Drawing.Size(730, 600);
            this.pnlRight.TabIndex = 1;
            // 
            // grpInfo
            // 
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Controls.Add(this.btnSave);
            this.grpInfo.Controls.Add(this.txtDefaultNote);
            this.grpInfo.Controls.Add(this.lblDefaultNote);
            this.grpInfo.Controls.Add(this.txtDesc);
            this.grpInfo.Controls.Add(this.lblDesc);
            this.grpInfo.Controls.Add(this.txtName);
            this.grpInfo.Controls.Add(this.lblName);
            this.grpInfo.Controls.Add(this.txtCode);
            this.grpInfo.Controls.Add(this.lblCode);
            this.grpInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInfo.Location = new System.Drawing.Point(10, 0);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(720, 152);
            this.grpInfo.TabIndex = 0;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin Thực đơn mẫu";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(15, 28);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(74, 17);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "Mã mẫu (*):";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(115, 25);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(190, 24);
            this.txtCode.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(325, 28);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(77, 17);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Tên mẫu (*):";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(420, 25);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(280, 24);
            this.txtName.TabIndex = 3;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(15, 64);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(44, 17);
            this.lblDesc.TabIndex = 4;
            this.lblDesc.Text = "Mô tả:";
            // 
            // txtDesc
            // 
            this.txtDesc.Location = new System.Drawing.Point(115, 61);
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(585, 24);
            this.txtDesc.TabIndex = 5;
            // 
            // lblDefaultNote
            // 
            this.lblDefaultNote.AutoSize = true;
            this.lblDefaultNote.Location = new System.Drawing.Point(15, 100);
            this.lblDefaultNote.Name = "lblDefaultNote";
            this.lblDefaultNote.Size = new System.Drawing.Size(113, 17);
            this.lblDefaultNote.TabIndex = 6;
            this.lblDefaultNote.Text = "Ghi chú mặc định:";
            // 
            // txtDefaultNote
            // 
            this.txtDefaultNote.Location = new System.Drawing.Point(135, 97);
            this.txtDefaultNote.Name = "txtDefaultNote";
            this.txtDefaultNote.Size = new System.Drawing.Size(420, 24);
            this.txtDefaultNote.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(565, 95);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(135, 32);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Lưu Thực Đơn Mẫu";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpAddDish
            // 
            this.grpAddDish.BackColor = System.Drawing.Color.White;
            this.grpAddDish.Controls.Add(this.btnRemoveDish);
            this.grpAddDish.Controls.Add(this.btnAddDish);
            this.grpAddDish.Controls.Add(this.txtDishNote);
            this.grpAddDish.Controls.Add(this.nudDefaultQty);
            this.grpAddDish.Controls.Add(this.cboDish);
            this.grpAddDish.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAddDish.Location = new System.Drawing.Point(10, 152);
            this.grpAddDish.Name = "grpAddDish";
            this.grpAddDish.Size = new System.Drawing.Size(720, 68);
            this.grpAddDish.TabIndex = 1;
            this.grpAddDish.TabStop = false;
            this.grpAddDish.Text = "Thêm món vào Combo";
            // 
            // cboDish
            // 
            this.cboDish.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDish.FormattingEnabled = true;
            this.cboDish.Location = new System.Drawing.Point(15, 26);
            this.cboDish.Name = "cboDish";
            this.cboDish.Size = new System.Drawing.Size(280, 25);
            this.cboDish.TabIndex = 0;
            // 
            // nudDefaultQty
            // 
            this.nudDefaultQty.Location = new System.Drawing.Point(305, 26);
            this.nudDefaultQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudDefaultQty.Name = "nudDefaultQty";
            this.nudDefaultQty.Size = new System.Drawing.Size(60, 24);
            this.nudDefaultQty.TabIndex = 1;
            this.nudDefaultQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtDishNote
            // 
            this.txtDishNote.Location = new System.Drawing.Point(375, 26);
            this.txtDishNote.Name = "txtDishNote";
            this.txtDishNote.PlaceholderText = "Ghi chú mặc định...";
            this.txtDishNote.Size = new System.Drawing.Size(170, 24);
            this.txtDishNote.TabIndex = 2;
            // 
            // btnAddDish
            // 
            this.btnAddDish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnAddDish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDish.ForeColor = System.Drawing.Color.White;
            this.btnAddDish.Location = new System.Drawing.Point(553, 24);
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.Size = new System.Drawing.Size(72, 30);
            this.btnAddDish.TabIndex = 3;
            this.btnAddDish.Text = "+ Thêm";
            this.btnAddDish.UseVisualStyleBackColor = false;
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            // 
            // btnRemoveDish
            // 
            this.btnRemoveDish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveDish.Location = new System.Drawing.Point(632, 24);
            this.btnRemoveDish.Name = "btnRemoveDish";
            this.btnRemoveDish.Size = new System.Drawing.Size(72, 30);
            this.btnRemoveDish.TabIndex = 4;
            this.btnRemoveDish.Text = "Bỏ món";
            this.btnRemoveDish.UseVisualStyleBackColor = true;
            this.btnRemoveDish.Click += new System.EventHandler(this.btnRemoveDish_Click);
            // 
            // dgvTplItems
            // 
            this.dgvTplItems.AllowUserToAddRows = false;
            this.dgvTplItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTplItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvTplItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colQty,
            this.colPrice,
            this.colNote});
            this.dgvTplItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTplItems.Location = new System.Drawing.Point(10, 220);
            this.dgvTplItems.Name = "dgvTplItems";
            this.dgvTplItems.ReadOnly = true;
            this.dgvTplItems.RowHeadersVisible = false;
            this.dgvTplItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTplItems.Size = new System.Drawing.Size(720, 380);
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
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1040, 600);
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

        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.ListBox lstTemplates;
        private System.Windows.Forms.Panel pnlLeftBtns;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lblDefaultNote;
        private System.Windows.Forms.TextBox txtDefaultNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox grpAddDish;
        private System.Windows.Forms.ComboBox cboDish;
        private System.Windows.Forms.NumericUpDown nudDefaultQty;
        private System.Windows.Forms.TextBox txtDishNote;
        private System.Windows.Forms.Button btnAddDish;
        private System.Windows.Forms.Button btnRemoveDish;
        private System.Windows.Forms.DataGridView dgvTplItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
    }
}
