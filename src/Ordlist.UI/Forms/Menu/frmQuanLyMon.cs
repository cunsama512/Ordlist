using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Menu
{
    /// <summary>
    /// Giao diện 4 (Chức năng 2): Quản lý danh mục món ăn (Thêm, Sửa, Xóa, Tìm kiếm, Lọc, Đổi trạng thái Còn/Hết).
    /// </summary>
    public class frmQuanLyMon : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;
        private List<MenuItem> _items = new();
        private List<Category> _categories = new();
        private int _editingId = 0;

        private readonly TextBox txtSearch = new();
        private readonly ComboBox cboFilterCat = new();
        private readonly ComboBox cboFilterStatus = new();
        private readonly DataGridView dgvMenu = new();

        private readonly TextBox txtCode = new();
        private readonly TextBox txtName = new();
        private readonly ComboBox cboCategory = new();
        private readonly NumericUpDown nudPrice = new();
        private readonly TextBox txtUnit = new();
        private readonly ComboBox cboStatus = new();

        public frmQuanLyMon(AppServices services, User currentUser)
        {
            _services = services;
            _currentUser = currentUser;
            BuildUi();
            LoadCategories();
            LoadMenuGrid();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            // Thanh tìm kiếm & lọc (Top)
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White, Padding = new Padding(10) };
            pnlTop.Controls.Add(new Label { Text = "Tìm kiếm:", Location = new Point(12, 18), AutoSize = true });
            txtSearch.Location = new Point(82, 15);
            txtSearch.Width = 220;
            txtSearch.PlaceholderText = "Nhập mã hoặc tên món...";
            txtSearch.TextChanged += (s, e) => LoadMenuGrid();

            pnlTop.Controls.Add(new Label { Text = "Nhóm món:", Location = new Point(318, 18), AutoSize = true });
            cboFilterCat.Location = new Point(395, 15);
            cboFilterCat.Width = 165;
            cboFilterCat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCat.SelectedIndexChanged += (s, e) => LoadMenuGrid();

            pnlTop.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(575, 18), AutoSize = true });
            cboFilterStatus.Location = new Point(650, 15);
            cboFilterStatus.Width = 130;
            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.Items.AddRange(new object[] { "Tất cả", "Còn hàng", "Hết hàng" });
            cboFilterStatus.SelectedIndex = 0;
            cboFilterStatus.SelectedIndexChanged += (s, e) => LoadMenuGrid();

            var btnToggle = new Button
            {
                Text = "Đổi nhanh Còn/Hết",
                Location = new Point(800, 13),
                Size = new Size(155, 30),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnToggle.Click += BtnToggle_Click;

            pnlTop.Controls.AddRange(new Control[] { txtSearch, cboFilterCat, cboFilterStatus, btnToggle });

            // Form nhập liệu bên phải (Right)
            var grpEdit = new GroupBox
            {
                Text = "Thông tin món ăn",
                Dock = DockStyle.Right,
                Width = 340,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            int y = 34;
            grpEdit.Controls.Add(new Label { Text = "Mã món (*):", Location = new Point(16, y), AutoSize = true });
            txtCode.Location = new Point(115, y - 3);
            txtCode.Width = 200;

            y += 42;
            grpEdit.Controls.Add(new Label { Text = "Tên món (*):", Location = new Point(16, y), AutoSize = true });
            txtName.Location = new Point(115, y - 3);
            txtName.Width = 200;

            y += 42;
            grpEdit.Controls.Add(new Label { Text = "Nhóm món:", Location = new Point(16, y), AutoSize = true });
            cboCategory.Location = new Point(115, y - 3);
            cboCategory.Width = 200;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            y += 42;
            grpEdit.Controls.Add(new Label { Text = "Đơn giá (đ):", Location = new Point(16, y), AutoSize = true });
            nudPrice.Location = new Point(115, y - 3);
            nudPrice.Width = 200;
            nudPrice.Maximum = 50_000_000;
            nudPrice.Increment = 5000;
            nudPrice.ThousandsSeparator = true;

            y += 42;
            grpEdit.Controls.Add(new Label { Text = "Đơn vị tính:", Location = new Point(16, y), AutoSize = true });
            txtUnit.Location = new Point(115, y - 3);
            txtUnit.Width = 200;
            txtUnit.Text = "Phần";

            y += 42;
            grpEdit.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(16, y), AutoSize = true });
            cboStatus.Location = new Point(115, y - 3);
            cboStatus.Width = 200;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Còn", "Hết" });
            cboStatus.SelectedIndex = 0;

            y += 52;
            var btnNew = new Button { Text = "Mới", Location = new Point(16, y), Size = new Size(88, 36), FlatStyle = FlatStyle.Flat };
            btnNew.Click += (s, e) => ClearEditor();

            var btnSave = new Button
            {
                Text = "Lưu món",
                Location = new Point(112, y),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(31, 78, 121),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            var btnDelete = new Button
            {
                Text = "Xóa",
                Location = new Point(220, y),
                Size = new Size(95, 36),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = _currentUser.IsAdmin
            };
            btnDelete.Click += BtnDelete_Click;

            grpEdit.Controls.AddRange(new Control[]
            {
                txtCode, txtName, cboCategory, nudPrice, txtUnit, cboStatus,
                btnNew, btnSave, btnDelete
            });

            // Grid danh sách món (Fill)
            dgvMenu.Dock = DockStyle.Fill;
            dgvMenu.BackgroundColor = Color.White;
            dgvMenu.ReadOnly = true;
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.RowHeadersVisible = false;
            dgvMenu.Columns.Add("colCode", "Mã món");
            dgvMenu.Columns.Add("colName", "Tên món");
            dgvMenu.Columns.Add("colCat", "Nhóm món");
            dgvMenu.Columns.Add("colUnit", "ĐVT");
            dgvMenu.Columns.Add("colPrice", "Đơn giá");
            dgvMenu.Columns.Add("colStatus", "Trạng thái");
            dgvMenu.SelectionChanged += DgvMenu_SelectionChanged;

            Controls.Add(dgvMenu);
            Controls.Add(grpEdit);
            Controls.Add(pnlTop);
        }

        private void LoadCategories()
        {
            _categories = _services.Menu.GetCategories();
            cboCategory.DataSource = null;
            cboCategory.DataSource = new List<Category>(_categories);

            var filterList = new List<Category> { new Category { CategoryId = 0, CategoryName = "Tất cả nhóm" } };
            filterList.AddRange(_categories);
            cboFilterCat.DataSource = null;
            cboFilterCat.DataSource = filterList;
        }

        private void LoadMenuGrid()
        {
            int? catId = (cboFilterCat.SelectedItem as Category)?.CategoryId;
            if (catId == 0) catId = null;

            MenuItemStatus? status = cboFilterStatus.SelectedIndex switch
            {
                1 => MenuItemStatus.Available,
                2 => MenuItemStatus.OutOfStock,
                _ => null
            };

            _items = _services.Menu.GetMenuItems(txtSearch.Text, catId, status);
            dgvMenu.Rows.Clear();
            foreach (var item in _items)
            {
                int rowIdx = dgvMenu.Rows.Add(
                    item.ItemCode, item.ItemName, item.CategoryName,
                    item.Unit, $"{item.UnitPrice:N0} đ", item.StatusDisplay);
                if (item.Status == MenuItemStatus.OutOfStock)
                    dgvMenu.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.Firebrick;
            }
        }

        private void DgvMenu_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) return;
            int idx = dgvMenu.CurrentRow.Index;
            if (idx < 0 || idx >= _items.Count) return;

            var item = _items[idx];
            _editingId = item.MenuItemId;
            txtCode.Text = item.ItemCode;
            txtName.Text = item.ItemName;
            cboCategory.SelectedItem = _categories.Find(c => c.CategoryId == item.CategoryId);
            nudPrice.Value = Math.Min(nudPrice.Maximum, Math.Max(0, item.UnitPrice));
            txtUnit.Text = item.Unit;
            cboStatus.SelectedIndex = item.Status == MenuItemStatus.Available ? 0 : 1;
        }

        private void ClearEditor()
        {
            _editingId = 0;
            txtCode.Clear();
            txtName.Clear();
            nudPrice.Value = 35000;
            txtUnit.Text = "Phần";
            cboStatus.SelectedIndex = 0;
            txtCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var cat = cboCategory.SelectedItem as Category;
            var model = new MenuItem
            {
                MenuItemId = _editingId,
                ItemCode = txtCode.Text,
                ItemName = txtName.Text,
                CategoryId = cat?.CategoryId ?? 0,
                UnitPrice = nudPrice.Value,
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Phần" : txtUnit.Text,
                Status = cboStatus.SelectedIndex == 0 ? MenuItemStatus.Available : MenuItemStatus.OutOfStock
            };

            var res = _services.Menu.SaveMenuItem(model);
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success)
            {
                LoadMenuGrid();
                ClearEditor();
            }
        }

        private void BtnToggle_Click(object? sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) return;
            int idx = dgvMenu.CurrentRow.Index;
            if (idx < 0 || idx >= _items.Count) return;

            var item = _items[idx];
            _services.Menu.ToggleStatus(item.MenuItemId, item.Status);
            LoadMenuGrid();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId <= 0) return;
            if (MessageBox.Show("Xác nhận xóa món đang chọn khỏi thực đơn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _services.Menu.DeleteMenuItem(_editingId);
                LoadMenuGrid();
                ClearEditor();
            }
        }
    }
}
