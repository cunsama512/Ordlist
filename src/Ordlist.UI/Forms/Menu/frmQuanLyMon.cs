using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Menu
{
    public partial class frmQuanLyMon : Form
    {
        private readonly AppServices? _services;
        private List<MenuItem> _items = new();
        private List<Category> _categories = new();
        private int _editingId = 0;

        public frmQuanLyMon()
        {
            InitializeComponent();
        }

        public frmQuanLyMon(AppServices services, User currentUser) : this()
        {
            _services = services;
            btnDelete.Enabled = currentUser.IsAdmin;
            cboFilterStatus.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            LoadCategories();
            LoadMenuGrid();
        }

        private void FilterChanged(object? sender, EventArgs e) => LoadMenuGrid();

        private void LoadCategories()
        {
            if (_services == null) return;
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
            if (_services == null) return;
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

        private void dgvMenu_SelectionChanged(object? sender, EventArgs e)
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

        private void btnNew_Click(object? sender, EventArgs e) => ClearEditor();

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

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (_services == null) return;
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

        private void btnToggle_Click(object? sender, EventArgs e)
        {
            if (_services == null || dgvMenu.CurrentRow == null) return;
            int idx = dgvMenu.CurrentRow.Index;
            if (idx < 0 || idx >= _items.Count) return;

            var item = _items[idx];
            _services.Menu.ToggleStatus(item.MenuItemId, item.Status);
            LoadMenuGrid();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_services == null || _editingId <= 0) return;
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
