using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Ordlist.Core.Entities;

namespace Ordlist.UI.Forms.Menu
{
    public partial class frmQuanLyCombo : Form
    {
        private readonly AppServices? _services;
        private List<MenuTemplate> _templates = new();
        private List<MenuItem> _menuItems = new();
        private MenuTemplate _editing = new();

        public frmQuanLyCombo()
        {
            InitializeComponent();
        }

        public frmQuanLyCombo(AppServices services, User currentUser) : this()
        {
            _services = services;
            btnDel.Enabled = currentUser.IsAdmin;
            LoadData();
        }

        private void LoadData()
        {
            if (_services == null) return;
            _menuItems = _services.Menu.GetMenuItems();
            cboDish.DataSource = null;
            cboDish.DisplayMember = nameof(MenuItem.DisplayWithPrice);
            cboDish.DataSource = _menuItems;

            _templates = _services.Templates.GetTemplates(activeOnly: false);
            lstTemplates.DataSource = null;
            lstTemplates.DataSource = _templates;
        }

        private void lstTemplates_SelectedIndexChanged(object? sender, EventArgs e)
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

        private void btnNew_Click(object? sender, EventArgs e) => StartNewTemplate();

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

        private void btnAddDish_Click(object? sender, EventArgs e)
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

        private void btnRemoveDish_Click(object? sender, EventArgs e)
        {
            if (dgvTplItems.CurrentRow == null) return;
            int idx = dgvTplItems.CurrentRow.Index;
            if (idx >= 0 && idx < _editing.Items.Count)
            {
                _editing.Items.RemoveAt(idx);
                RefreshItemsGrid();
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (_services == null) return;
            _editing.TemplateCode = txtCode.Text.Trim();
            _editing.TemplateName = txtName.Text.Trim();
            _editing.Description = txtDesc.Text.Trim();
            _editing.DefaultNote = txtDefaultNote.Text.Trim();

            var res = _services.Templates.SaveTemplate(_editing);
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) LoadData();
        }

        private void btnDel_Click(object? sender, EventArgs e)
        {
            if (_services == null || _editing.TemplateId <= 0) return;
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
