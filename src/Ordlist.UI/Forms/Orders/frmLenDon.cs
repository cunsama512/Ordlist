using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Orders
{
    /// <summary>
    /// Giao diện 3 (Chức năng 1): Lên đơn món ăn theo mẫu & Xuất phiếu .docx.
    /// Kế thừa và nâng cấp từ Form2 trong Demo_KiemThuWindows_FlaUI.
    /// </summary>
    public class frmLenDon : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;
        private readonly Order _order;
        private List<MenuItem> _allMenuItems = new();
        private List<MenuTemplate> _templates = new();

        private readonly TextBox txtOrderCode = new();
        private readonly TextBox txtCustomerName = new();
        private readonly TextBox txtCustomerPhone = new();
        private readonly TextBox txtTableOrAddress = new();
        private readonly TextBox txtDeliveryDate = new();
        private readonly TextBox txtOrderNote = new();

        private readonly ComboBox cboTemplate = new();
        private readonly Button btnLoadTemplate = new();

        private readonly ComboBox cboMenuItem = new();
        private readonly NumericUpDown nudQty = new();
        private readonly TextBox txtItemNote = new();
        private readonly Button btnAddItem = new();
        private readonly Button btnRemoveItem = new();

        private readonly DataGridView dgvItems = new();

        private readonly TextBox txtDiscountCode = new();
        private readonly Button btnApplyDiscount = new();
        private readonly NumericUpDown nudSurcharge = new();
        private readonly NumericUpDown nudVat = new();

        private readonly Label lblSubtotal = new();
        private readonly Label lblDiscount = new();
        private readonly Label lblSurcharge = new();
        private readonly Label lblVat = new();
        private readonly Label lblGrandTotal = new();
        private readonly Label lblStatusMsg = new();

        private readonly Button btnReset = new();
        private readonly Button btnSaveOrder = new();
        private readonly Button btnExportDocx = new();

        public frmLenDon(AppServices services, User currentUser, Order? existingOrder = null)
        {
            _services = services;
            _currentUser = currentUser;
            var settings = _services.Settings.GetSettings();

            _order = existingOrder ?? new Order
            {
                OrderCode = _services.Orders.GenerateOrderCode(),
                UserId = currentUser.UserId,
                DeliveryDate = DateTime.Now.AddHours(1).ToString("yyyy-MM-dd HH:mm"),
                VatPercent = settings.DefaultVatPercent,
                Status = OrderStatus.Draft
            };

            BuildUi();
            LoadMasterData();
            BindOrderToUi();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            // 1. Nhóm thông tin đơn & nạp thực đơn mẫu (Top)
            var grpInfo = new GroupBox
            {
                Text = "Thông tin khách hàng & Nạp Thực đơn mẫu / Combo",
                Dock = DockStyle.Top,
                Height = 148,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            grpInfo.Controls.Add(new Label { Text = "Mã đơn:", Location = new Point(15, 28), AutoSize = true });
            txtOrderCode.Location = new Point(105, 25);
            txtOrderCode.Width = 175;
            txtOrderCode.ReadOnly = true;

            grpInfo.Controls.Add(new Label { Text = "Khách hàng (*):", Location = new Point(295, 28), AutoSize = true });
            txtCustomerName.Location = new Point(405, 25);
            txtCustomerName.Width = 220;

            grpInfo.Controls.Add(new Label { Text = "SĐT:", Location = new Point(640, 28), AutoSize = true });
            txtCustomerPhone.Location = new Point(685, 25);
            txtCustomerPhone.Width = 145;

            grpInfo.Controls.Add(new Label { Text = "Bàn / Địa chỉ:", Location = new Point(15, 62), AutoSize = true });
            txtTableOrAddress.Location = new Point(105, 59);
            txtTableOrAddress.Width = 250;

            grpInfo.Controls.Add(new Label { Text = "Giờ giao/ăn:", Location = new Point(370, 62), AutoSize = true });
            txtDeliveryDate.Location = new Point(455, 59);
            txtDeliveryDate.Width = 170;

            grpInfo.Controls.Add(new Label { Text = "Ghi chú đơn:", Location = new Point(640, 62), AutoSize = true });
            txtOrderNote.Location = new Point(730, 59);
            txtOrderNote.Width = 260;

            grpInfo.Controls.Add(new Label { Text = "Chọn Mẫu/Combo:", Location = new Point(15, 102), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
            cboTemplate.Location = new Point(145, 99);
            cboTemplate.Width = 370;
            cboTemplate.DropDownStyle = ComboBoxStyle.DropDownList;

            btnLoadTemplate.Text = "Nạp món từ mẫu";
            btnLoadTemplate.Location = new Point(525, 97);
            btnLoadTemplate.Size = new Size(145, 30);
            btnLoadTemplate.BackColor = Color.FromArgb(41, 128, 185);
            btnLoadTemplate.ForeColor = Color.White;
            btnLoadTemplate.FlatStyle = FlatStyle.Flat;
            btnLoadTemplate.Click += BtnLoadTemplate_Click;

            grpInfo.Controls.AddRange(new Control[]
            {
                txtOrderCode, txtCustomerName, txtCustomerPhone,
                txtTableOrAddress, txtDeliveryDate, txtOrderNote,
                cboTemplate, btnLoadTemplate
            });

            // 2. Thanh thêm món lẻ (Top 2)
            var grpAdd = new GroupBox
            {
                Text = "Thêm / Tùy chỉnh món ăn (có cảnh báo món Hết)",
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.White
            };

            grpAdd.Controls.Add(new Label { Text = "Món ăn:", Location = new Point(15, 30), AutoSize = true });
            cboMenuItem.Location = new Point(75, 27);
            cboMenuItem.Width = 320;
            cboMenuItem.DropDownStyle = ComboBoxStyle.DropDownList;

            grpAdd.Controls.Add(new Label { Text = "SL:", Location = new Point(405, 30), AutoSize = true });
            nudQty.Location = new Point(432, 27);
            nudQty.Width = 65;
            nudQty.Minimum = 1;
            nudQty.Maximum = 500;
            nudQty.Value = 1;

            grpAdd.Controls.Add(new Label { Text = "Ghi chú món:", Location = new Point(510, 30), AutoSize = true });
            txtItemNote.Location = new Point(600, 27);
            txtItemNote.Width = 195;
            txtItemNote.PlaceholderText = "Ít cay, không hành...";

            btnAddItem.Text = "+ Thêm món";
            btnAddItem.Location = new Point(805, 25);
            btnAddItem.Size = new Size(105, 30);
            btnAddItem.BackColor = Color.FromArgb(39, 174, 96);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Click += BtnAddItem_Click;

            btnRemoveItem.Text = "Xóa dòng chọn";
            btnRemoveItem.Location = new Point(918, 25);
            btnRemoveItem.Size = new Size(115, 30);
            btnRemoveItem.BackColor = Color.FromArgb(192, 57, 43);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Click += BtnRemoveItem_Click;

            grpAdd.Controls.AddRange(new Control[] { cboMenuItem, nudQty, txtItemNote, btnAddItem, btnRemoveItem });

            // 3. Footer tính tiền + Nút Lưu / Xuất .docx (Bottom)
            var pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 162,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            pnlFooter.Controls.Add(new Label { Text = "Mã giảm giá:", Location = new Point(15, 18), AutoSize = true });
            txtDiscountCode.Location = new Point(108, 15);
            txtDiscountCode.Width = 120;
            txtDiscountCode.PlaceholderText = "GIAM10 / GIAM20";

            btnApplyDiscount.Text = "Áp mã";
            btnApplyDiscount.Location = new Point(234, 14);
            btnApplyDiscount.Size = new Size(72, 28);
            btnApplyDiscount.FlatStyle = FlatStyle.Flat;
            btnApplyDiscount.Click += (s, e) => ApplyDiscountAndRecalc();

            pnlFooter.Controls.Add(new Label { Text = "Phụ phí (đ):", Location = new Point(15, 56), AutoSize = true });
            nudSurcharge.Location = new Point(108, 53);
            nudSurcharge.Width = 120;
            nudSurcharge.Maximum = 50_000_000;
            nudSurcharge.Increment = 5000;
            nudSurcharge.ThousandsSeparator = true;
            nudSurcharge.ValueChanged += (s, e) => RecalcAndDisplay();

            pnlFooter.Controls.Add(new Label { Text = "Thuế VAT (%):", Location = new Point(15, 92), AutoSize = true });
            nudVat.Location = new Point(108, 89);
            nudVat.Width = 80;
            nudVat.Minimum = 0;
            nudVat.Maximum = 30;
            nudVat.DecimalPlaces = 1;
            nudVat.ValueChanged += (s, e) => RecalcAndDisplay();

            lblStatusMsg.Location = new Point(15, 128);
            lblStatusMsg.Size = new Size(560, 24);
            lblStatusMsg.ForeColor = Color.DarkGreen;

            // Cột tổng kết bên phải
            lblSubtotal.Location = new Point(420, 14);
            lblSubtotal.Size = new Size(270, 22);
            lblDiscount.Location = new Point(420, 38);
            lblDiscount.Size = new Size(270, 22);
            lblSurcharge.Location = new Point(420, 62);
            lblSurcharge.Size = new Size(270, 22);
            lblVat.Location = new Point(420, 86);
            lblVat.Size = new Size(270, 22);
            lblGrandTotal.Location = new Point(420, 114);
            lblGrandTotal.Size = new Size(320, 32);
            lblGrandTotal.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblGrandTotal.ForeColor = Color.FromArgb(192, 57, 43);

            btnReset.Text = "Làm mới";
            btnReset.Location = new Point(755, 22);
            btnReset.Size = new Size(105, 42);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Enabled = _currentUser.IsAdmin; // Kế thừa phân quyền từ bản demo cũ
            btnReset.Click += BtnReset_Click;

            btnSaveOrder.Text = "Lưu đơn (SQLite)";
            btnSaveOrder.Location = new Point(870, 22);
            btnSaveOrder.Size = new Size(155, 42);
            btnSaveOrder.BackColor = Color.FromArgb(31, 78, 121);
            btnSaveOrder.ForeColor = Color.White;
            btnSaveOrder.FlatStyle = FlatStyle.Flat;
            btnSaveOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSaveOrder.Click += BtnSaveOrder_Click;

            btnExportDocx.Text = "Xuất Phiếu .docx";
            btnExportDocx.Location = new Point(755, 78);
            btnExportDocx.Size = new Size(270, 48);
            btnExportDocx.BackColor = Color.FromArgb(22, 160, 133);
            btnExportDocx.ForeColor = Color.White;
            btnExportDocx.FlatStyle = FlatStyle.Flat;
            btnExportDocx.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnExportDocx.Click += BtnExportDocx_Click;

            pnlFooter.Controls.AddRange(new Control[]
            {
                txtDiscountCode, btnApplyDiscount, nudSurcharge, nudVat, lblStatusMsg,
                lblSubtotal, lblDiscount, lblSurcharge, lblVat, lblGrandTotal,
                btnReset, btnSaveOrder, btnExportDocx
            });

            // 4. DataGridView danh sách món (Fill)
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.RowHeadersVisible = false;
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSTT", HeaderText = "STT", FillWeight = 35, ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTenMon", HeaderText = "Tên món", FillWeight = 180, ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDVT", HeaderText = "ĐVT", FillWeight = 55, ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSoLuong", HeaderText = "Số lượng", FillWeight = 65, ReadOnly = false });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDonGia", HeaderText = "Đơn giá", FillWeight = 90, ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colThanhTien", HeaderText = "Thành tiền", FillWeight = 100, ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGhiChu", HeaderText = "Ghi chú món", FillWeight = 150, ReadOnly = false });
            dgvItems.CellEndEdit += DgvItems_CellEndEdit;

            Controls.Add(dgvItems);
            Controls.Add(grpAdd);
            Controls.Add(grpInfo);
            Controls.Add(pnlFooter);
        }

        private void LoadMasterData()
        {
            _templates = _services.Templates.GetTemplates(activeOnly: true);
            cboTemplate.DataSource = null;
            cboTemplate.DataSource = _templates;

            _allMenuItems = _services.Menu.GetMenuItems();
            cboMenuItem.DataSource = null;
            cboMenuItem.DisplayMember = nameof(MenuItem.DisplayWithPrice);
            cboMenuItem.DataSource = _allMenuItems;
        }

        private void BindOrderToUi()
        {
            txtOrderCode.Text = _order.OrderCode;
            txtCustomerName.Text = _order.CustomerName;
            txtCustomerPhone.Text = _order.CustomerPhone;
            txtTableOrAddress.Text = _order.TableOrAddress;
            txtDeliveryDate.Text = _order.DeliveryDate;
            txtOrderNote.Text = _order.Note;
            txtDiscountCode.Text = _order.DiscountCode;
            nudSurcharge.Value = Math.Min(nudSurcharge.Maximum, Math.Max(0, _order.Surcharge));
            nudVat.Value = Math.Min(nudVat.Maximum, Math.Max(0, _order.VatPercent));

            RefreshGrid();
            RecalcAndDisplay();

            string permNote = _currentUser.IsAdmin
                ? "Quyền Quản lý: Toàn quyền (mã GIAM10, GIAM20 & Làm mới)."
                : "Quyền Nhân viên: Áp mã GIAM10, không dùng mã VIP GIAM20 hoặc Làm mới đơn.";
            ShowStatus(permNote, false);
        }

        private void BtnLoadTemplate_Click(object? sender, EventArgs e)
        {
            if (cboTemplate.SelectedItem is not MenuTemplate tpl) return;

            var outOfStockWarnings = new List<string>();
            foreach (var ti in tpl.Items)
            {
                if (ti.ItemStatus == MenuItemStatus.OutOfStock)
                {
                    outOfStockWarnings.Add(ti.ItemName);
                    continue;
                }

                var existing = _order.Items.FirstOrDefault(x => x.MenuItemId == ti.MenuItemId);
                if (existing != null)
                {
                    existing.Quantity += ti.DefaultQuantity;
                }
                else
                {
                    _order.Items.Add(new OrderItem
                    {
                        MenuItemId = ti.MenuItemId,
                        ItemNameSnapshot = ti.ItemName,
                        UnitSnapshot = ti.Unit,
                        UnitPriceSnapshot = ti.UnitPrice,
                        Quantity = ti.DefaultQuantity,
                        ItemNote = ti.DefaultNote
                    });
                }
            }

            _order.TemplateId = tpl.TemplateId;
            _order.TemplateName = tpl.TemplateName;
            if (string.IsNullOrWhiteSpace(txtOrderNote.Text) && !string.IsNullOrWhiteSpace(tpl.DefaultNote))
                txtOrderNote.Text = tpl.DefaultNote;

            RefreshGrid();
            RecalcAndDisplay();

            if (outOfStockWarnings.Count > 0)
            {
                MessageBox.Show($"Các món sau đang HẾT HÀNG và đã được bỏ qua:\n- {string.Join("\n- ", outOfStockWarnings)}",
                    "Cảnh báo món hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ShowStatus($"Đã nạp thực đơn mẫu: {tpl.TemplateName}.", false);
        }

        private void BtnAddItem_Click(object? sender, EventArgs e)
        {
            if (cboMenuItem.SelectedItem is not MenuItem item) return;

            if (item.Status == MenuItemStatus.OutOfStock)
            {
                MessageBox.Show($"Món '{item.ItemName}' hiện đang ở trạng thái HẾT HÀNG!\nKhông thể thêm vào đơn.",
                    "Cảnh báo món hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowStatus($"Đã chặn thêm món hết hàng: {item.ItemName}", true);
                return;
            }

            int qty = (int)nudQty.Value;
            string note = txtItemNote.Text.Trim();

            var existing = _order.Items.FirstOrDefault(x => x.MenuItemId == item.MenuItemId && x.ItemNote == note);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                _order.Items.Add(new OrderItem
                {
                    MenuItemId = item.MenuItemId,
                    ItemNameSnapshot = item.ItemName,
                    UnitSnapshot = item.Unit,
                    UnitPriceSnapshot = item.UnitPrice,
                    Quantity = qty,
                    ItemNote = note
                });
            }

            txtItemNote.Clear();
            nudQty.Value = 1;
            RefreshGrid();
            RecalcAndDisplay();
            ShowStatus($"Đã thêm {qty} {item.Unit} {item.ItemName}.", false);
        }

        private void BtnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;
            int idx = dgvItems.CurrentRow.Index;
            if (idx >= 0 && idx < _order.Items.Count)
            {
                string removed = _order.Items[idx].ItemNameSnapshot;
                _order.Items.RemoveAt(idx);
                RefreshGrid();
                RecalcAndDisplay();
                ShowStatus($"Đã xóa món: {removed}.", false);
            }
        }

        private void DgvItems_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _order.Items.Count) return;
            var item = _order.Items[e.RowIndex];

            if (e.ColumnIndex == 3) // Số lượng
            {
                var raw = dgvItems.Rows[e.RowIndex].Cells[3].Value?.ToString();
                if (int.TryParse(raw, out int newQty) && newQty > 0)
                {
                    item.Quantity = newQty;
                }
                else
                {
                    MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (e.ColumnIndex == 6) // Ghi chú
            {
                item.ItemNote = dgvItems.Rows[e.RowIndex].Cells[6].Value?.ToString()?.Trim() ?? "";
            }

            RefreshGrid();
            RecalcAndDisplay();
        }

        private void ApplyDiscountAndRecalc()
        {
            if (!_services.Orders.TryResolveDiscountCode(txtDiscountCode.Text, _currentUser.IsAdmin, out var pct, out var err))
            {
                ShowStatus(err, true);
                MessageBox.Show(err, "Mã giảm giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _order.DiscountCode = txtDiscountCode.Text.Trim().ToUpperInvariant();
            _order.DiscountPercent = pct;
            RecalcAndDisplay();
            ShowStatus(pct > 0 ? $"Đã áp dụng mã {_order.DiscountCode} (-{pct:0.##}%)." : "Đã bỏ mã giảm giá.", false);
        }

        private void RecalcAndDisplay()
        {
            _order.Surcharge = nudSurcharge.Value;
            _order.VatPercent = nudVat.Value;
            _services.Orders.RecalculateTotals(_order);

            lblSubtotal.Text = $"Tạm tính: {_order.Subtotal:N0} đ";
            lblDiscount.Text = _order.DiscountAmount > 0
                ? $"Giảm giá ({_order.DiscountPercent:0.##}%): -{_order.DiscountAmount:N0} đ"
                : "Giảm giá: 0 đ";
            lblSurcharge.Text = $"Phụ phí: {_order.Surcharge:N0} đ";
            lblVat.Text = $"Thuế VAT ({_order.VatPercent:0.##}%): {_order.VatAmount:N0} đ";
            lblGrandTotal.Text = $"TỔNG CỘNG: {_order.GrandTotal:N0} đ";
        }

        private void RefreshGrid()
        {
            dgvItems.Rows.Clear();
            int stt = 1;
            foreach (var item in _order.Items)
            {
                dgvItems.Rows.Add(
                    stt++,
                    item.ItemNameSnapshot,
                    item.UnitSnapshot,
                    item.Quantity,
                    $"{item.UnitPriceSnapshot:N0} đ",
                    $"{item.LineTotal:N0} đ",
                    item.ItemNote
                );
            }
        }

        private void SyncUiToOrder()
        {
            _order.CustomerName = txtCustomerName.Text.Trim();
            _order.CustomerPhone = txtCustomerPhone.Text.Trim();
            _order.TableOrAddress = txtTableOrAddress.Text.Trim();
            _order.DeliveryDate = txtDeliveryDate.Text.Trim();
            _order.Note = txtOrderNote.Text.Trim();
            _order.DiscountCode = txtDiscountCode.Text.Trim().ToUpperInvariant();
            _order.Surcharge = nudSurcharge.Value;
            _order.VatPercent = nudVat.Value;
        }

        private void BtnSaveOrder_Click(object? sender, EventArgs e)
        {
            SyncUiToOrder();
            if (_order.Status == OrderStatus.Draft)
                _order.Status = OrderStatus.Confirmed;

            var res = _services.Orders.SaveOrder(_order, _currentUser.IsAdmin);
            ShowStatus(res.Message, !res.Success);
            if (!res.Success)
                MessageBox.Show(res.Message, "Không thể lưu đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show(res.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnExportDocx_Click(object? sender, EventArgs e)
        {
            SyncUiToOrder();
            _order.Status = OrderStatus.Exported;
            var saveRes = _services.Orders.SaveOrder(_order, _currentUser.IsAdmin);
            if (!saveRes.Success)
            {
                ShowStatus(saveRes.Message, true);
                MessageBox.Show(saveRes.Message, "Không thể xuất phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Chọn nơi lưu phiếu đặt món (.docx)",
                Filter = "Word Document (*.docx)|*.docx",
                FileName = $"PhieuDatMon_{_order.OrderCode}.docx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var settings = _services.Settings.GetSettings();
                string outFile = _services.DocxExport.ExportOrderToDocx(_order, settings, sfd.FileName);
                ShowStatus($"Đã xuất phiếu .docx thành công: {Path.GetFileName(outFile)}", false);

                var openNow = MessageBox.Show($"Xuất file thành công!\nĐường dẫn: {outFile}\n\nBạn có muốn mở file ngay không?",
                    "Xuất .docx thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (openNow == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Lỗi xuất .docx: {ex.Message}", true);
                MessageBox.Show($"Lỗi xuất .docx:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            _order.OrderId = 0;
            _order.OrderCode = _services.Orders.GenerateOrderCode();
            _order.CustomerName = "";
            _order.CustomerPhone = "";
            _order.TableOrAddress = "";
            _order.Note = "";
            _order.DiscountCode = "";
            _order.DiscountPercent = 0;
            _order.Surcharge = 0;
            _order.TemplateId = null;
            _order.TemplateName = "";
            _order.Status = OrderStatus.Draft;
            _order.Items.Clear();
            BindOrderToUi();
            ShowStatus("Đã làm mới đơn hàng.", false);
        }

        private void ShowStatus(string message, bool isError)
        {
            lblStatusMsg.ForeColor = isError ? Color.Red : Color.DarkGreen;
            lblStatusMsg.Text = message;
        }
    }
}
