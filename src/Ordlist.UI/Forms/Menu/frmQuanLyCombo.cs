using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ordlist.Core.Entities;

namespace Ordlist.UI.Forms.Menu
{
    /// <summary>
    /// Giao diện 5 (Chức năng 3): Quản lý Combo / Thực đơn mẫu (Set tiệc, Combo trưa, Thực đơn tuần).
    /// </summary>
    public class frmQuanLyCombo : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;
        private List<MenuTemplate> _templates = new();
        private List<MenuItem> _menuItems = new();
        private MenuTemplate _editing = new();

        private readonly ListBox lstTemplates = new();
        private readonly TextBox txtCode = new();
        private readonly TextBox txtName = new();
        private readonly TextBox txtDesc = new();
        private readonly TextBox txtDefaultNote = new();

        private readonly ComboBox cboDish = new();
        private readonly NumericUpDown nudDefaultQty = new();
        private readonly TextBox txtDishNote = new();
        private readonly DataGridView dgvTplItems = new();

        public frmQuanLyCombo(AppServices services, User currentUser)
        {
            _services = services;
            _currentUser = currentUser;
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            // Danh sách Combo bên trái
            var grpList = new GroupBox
            {
                Text = "Danh sách Combo / Thực đơn mẫu",
                Dock = DockStyle.Left,
                Width = 310,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            lstTemplates.Dock = DockStyle.Fill;
            lstTemplates.SelectedIndexChanged += LstTemplates_SelectedIndexChanged;

            var pnlLeftBtns = new Panel { Dock = DockStyle.Bottom, Height = 44 };
            var btnNew = new Button { Text = "+ Tạo mẫu mới", Location = new Point(0, 6), Size = new Size(140, 32), FlatStyle = FlatStyle.Flat };
            btnNew.Click += (s, e) => StartNewTemplate();

            var btnDel = new Button
            {
                Text = "Xóa mẫu",
                Location = new Point(150, 6),
                Size = new Size(135, 32),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = _currentUser.IsAdmin
            };
            btnDel.Click += BtnDel_Click;

            pnlLeftBtns.Controls.AddRange(new Control[] { btnNew, btnDel });
            grpList.Controls.Add(lstTemplates);
            grpList.Controls.Add(pnlLeftBtns);

            // Chi tiết bên phải
            var pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };

            var grpInfo = new GroupBox { Text = "Thông tin Thực đơn mẫu", Dock = DockStyle.Top, Height = 152, BackColor = Color.White };
            grpInfo.Controls.Add(new Label { Text = "Mã mẫu (*):", Location = new Point(15, 28), AutoSize = true });
            txtCode.Location = new Point(115, 25);
            txtCode.Width = 190;

            grpInfo.Controls.Add(new Label { Text = "Tên mẫu (*):", Location = new Point(325, 28), AutoSize = true });
            txtName.Location = new Point(420, 25);
            txtName.Width = 280;

            grpInfo.Controls.Add(new Label { Text = "Mô tả:", Location = new Point(15, 64), AutoSize = true });
            txtDesc.Location = new Point(115, 61);
            txtDesc.Width = 585;

            grpInfo.Controls.Add(new Label { Text = "Ghi chú mặc định:", Location = new Point(15, 100), AutoSize = true });
            txtDefaultNote.Location = new Point(135, 97);
            txtDefaultNote.Width = 420;

            var btnSave = new Button
            {
                Text = "Lưu Thực Đơn Mẫu",
                Location = new Point(565, 95),
                Size = new Size(135, 32),
                BackColor = Color.FromArgb(31, 78, 121),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            grpInfo.Controls.AddRange(new Control[] { txtCode, txtName, txtDesc, txtDefaultNote, btnSave });

            var grpAddDish = new GroupBox { Text = "Thêm món vào Combo", Dock = DockStyle.Top, Height = 68, BackColor = Color.White };
            cboDish.Location = new Point(15, 26);
            cboDish.Width = 280;
            cboDish.DropDownStyle = ComboBoxStyle.DropDownList;

            nudDefaultQty.Location = new Point(305, 26);
            nudDefaultQty.Width = 60;
            nudDefaultQty.Minimum = 1;
            nudDefaultQty.Maximum = 100;
            nudDefaultQty.Value = 1;

            txtDishNote.Location = new Point(375, 26);
            txtDishNote.Width = 170;
            txtDishNote.PlaceholderText = "Ghi chú mặc định...";

            var btnAddDish = new Button
            {
                Text = "+ Thêm",
                Location = new Point(553, 24),
                Size = new Size(72, 30),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddDish.Click += BtnAddDish_Click;

            var btnRemoveDish = new Button
            {
                Text = "Bỏ món",
                Location = new Point(632, 24),
                Size = new Size(72, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnRemoveDish.Click += BtnRemoveDish_Click;

            grpAddDish.Controls.AddRange(new Control[] { cboDish, nudDefaultQty, txtDishNote, btnAddDish, btnRemoveDish });

            dgvTplItems.Dock = DockStyle.Fill;
            dgvTplItems.BackgroundColor = Color.White;
            dgvTplItems.ReadOnly = true;
            dgvTplItems.AllowUserToAddRows = false;
            dgvTplItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTplItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTplItems.RowHeadersVisible = false;
            dgvTplItems.Columns.Add("colCode", "Mã món");
            dgvTplItems.Columns.Add("colName", "Tên món");
            dgvTplItems.Columns.Add("colQty", "SL mặc định");
            dgvTplItems.Columns.Add("colPrice", "Đơn giá");
            dgvTplItems.Columns.Add("colNote", "Ghi chú mặc định");

            pnlRight.Controls.Add(dgvTplItems);
            pnlRight.Controls.Add(grpAddDish);
            pnlRight.Controls.Add(grpInfo);

            Controls.Add(pnlRight);
            Controls.Add(grpList);
        }

        private void LoadData()
        {
            _menuItems = _services.Menu.GetMenuItems();
            cboDish.DataSource = null;
            cboDish.DisplayMember = nameof(MenuItem.DisplayWithPrice);
            cboDish.DataSource = _menuItems;

            _templates = _services.Templates.GetTemplates(activeOnly: false);
            lstTemplates.DataSource = null;
            lstTemplates.DataSource = _templates;
        }

        private void LstTemplates_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstTemplates.SelectedItem is not MenuTemplate tpl) return;
            _editing = new MenuTemplate
            {
                TemplateId = tpl.TemplateId,
                TemplateCode = tpl.TemplateCode,
                TemplateName = tpl.TemplateName,
                Description = tpl.Description,
                DefaultNote = tpl.DefaultNote,
                Items = tpl.Items.Select(x => new MenuTemplateItem
                {
                    MenuItemId = x.MenuItemId,
                    ItemCode = x.ItemCode,
                    ItemName = x.ItemName,
                    Unit = x.Unit,
                    UnitPrice = x.UnitPrice,
                    DefaultQuantity = x.DefaultQuantity,
                    DefaultNote = x.DefaultNote
                }).ToList()
            };
            BindEditor();
        }

        private void StartNewTemplate()
        {
            _editing = new MenuTemplate();
            BindEditor();
            txtCode.Focus();
        }

        private void BindEditor()
        {
            txtCode.Text = _editing.TemplateCode;
            txtName.Text = _editing.TemplateName;
            txtDesc.Text = _editing.Description;
            txtDefaultNote.Text = _editing.DefaultNote;
            RefreshItemsGrid();
        }

        private void RefreshItemsGrid()
        {
            dgvTplItems.Rows.Clear();
            foreach (var it in _editing.Items)
            {
                dgvTplItems.Rows.Add(it.ItemCode, it.ItemName, it.DefaultQuantity, $"{it.UnitPrice:N0} đ", it.DefaultNote);
            }
        }

        private void BtnAddDish_Click(object? sender, EventArgs e)
        {
            if (cboDish.SelectedItem is not MenuItem dish) return;
            var existing = _editing.Items.FirstOrDefault(x => x.MenuItemId == dish.MenuItemId);
            if (existing != null)
            {
                existing.DefaultQuantity += (int)nudDefaultQty.Value;
                if (!string.IsNullOrWhiteSpace(txtDishNote.Text))
                    existing.DefaultNote = txtDishNote.Text.Trim();
            }
            else
            {
                _editing.Items.Add(new MenuTemplateItem
                {
                    MenuItemId = dish.MenuItemId,
                    ItemCode = dish.ItemCode,
                    ItemName = dish.ItemName,
                    Unit = dish.Unit,
                    UnitPrice = dish.UnitPrice,
                    DefaultQuantity = (int)nudDefaultQty.Value,
                    DefaultNote = txtDishNote.Text.Trim()
                });
            }
            txtDishNote.Clear();
            RefreshItemsGrid();
        }

        private void BtnRemoveDish_Click(object? sender, EventArgs e)
        {
            if (dgvTplItems.CurrentRow == null) return;
            int idx = dgvTplItems.CurrentRow.Index;
            if (idx >= 0 && idx < _editing.Items.Count)
            {
                _editing.Items.RemoveAt(idx);
                RefreshItemsGrid();
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            _editing.TemplateCode = txtCode.Text.Trim();
            _editing.TemplateName = txtName.Text.Trim();
            _editing.Description = txtDesc.Text.Trim();
            _editing.DefaultNote = txtDefaultNote.Text.Trim();

            var res = _services.Templates.SaveTemplate(_editing);
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) LoadData();
        }

        private void BtnDel_Click(object? sender, EventArgs e)
        {
            if (_editing.TemplateId <= 0) return;
            if (MessageBox.Show($"Xác nhận xóa thực đơn mẫu '{_editing.TemplateName}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _services.Templates.DeleteTemplate(_editing.TemplateId);
                LoadData();
                StartNewTemplate();
            }
        }
    }
}
