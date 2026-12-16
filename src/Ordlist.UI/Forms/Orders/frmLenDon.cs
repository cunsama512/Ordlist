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
    public partial class frmLenDon : Form
    {
        private readonly AppServices? _services;
        private readonly User? _currentUser;
        private readonly Order _order = new();
        private List<MenuItem> _allMenuItems = new();
        private List<MenuTemplate> _templates = new();

        public frmLenDon()
        {
            InitializeComponent();
        }

        public frmLenDon(AppServices services, User currentUser, Order? existingOrder = null) : this()
        {
            _services = services;
            _currentUser = currentUser;
            var settings = services.Settings.GetSettings();

            _order = existingOrder ?? new Order
            {
                OrderCode = services.Orders.GenerateOrderCode(),
                UserId = currentUser.UserId,
                DeliveryDate = DateTime.Now.AddHours(1).ToString("yyyy-MM-dd HH:mm"),
                VatPercent = settings.DefaultVatPercent,
                Status = OrderStatus.Draft
            };

            btnReset.Enabled = currentUser.IsAdmin;
            LoadMasterData();
            BindOrderToUi();
        }

        private void LoadMasterData()
        {
            if (_services == null) return;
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

            bool isAdmin = _currentUser?.IsAdmin ?? false;
            string permNote = isAdmin
                ? "Quyền Quản lý: Toàn quyền (mã GIAM10, GIAM20 & Làm mới)."
                : "Quyền Nhân viên: Áp mã GIAM10, không dùng mã VIP GIAM20 hoặc Làm mới đơn.";
            ShowStatus(permNote, false);
        }

        private void btnLoadTemplate_Click(object? sender, EventArgs e)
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

        private void btnAddItem_Click(object? sender, EventArgs e)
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

        private void btnRemoveItem_Click(object? sender, EventArgs e)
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

        private void dgvItems_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _order.Items.Count) return;
            var item = _order.Items[e.RowIndex];

            if (e.ColumnIndex == 3)
            {
                var raw = dgvItems.Rows[e.RowIndex].Cells[3].Value?.ToString();
                if (int.TryParse(raw, out int newQty) && newQty > 0)
                    item.Quantity = newQty;
                else
                    MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (e.ColumnIndex == 6)
            {
                item.ItemNote = dgvItems.Rows[e.RowIndex].Cells[6].Value?.ToString()?.Trim() ?? "";
            }

            RefreshGrid();
            RecalcAndDisplay();
        }

        private void btnApplyDiscount_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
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

        private void TotalsInput_Changed(object? sender, EventArgs e) => RecalcAndDisplay();

        private void RecalcAndDisplay()
        {
            if (_services == null) return;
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

        private void btnSaveOrder_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
            SyncUiToOrder();
            if (_order.Status == OrderStatus.Draft)
                _order.Status = OrderStatus.Confirmed;

            var res = _services.Orders.SaveOrder(_order, _currentUser.IsAdmin);
            ShowStatus(res.Message, !res.Success);
            MessageBox.Show(res.Message, res.Success ? "Thành công" : "Không thể lưu đơn",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void btnExportDocx_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null) return;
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
                    Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ShowStatus($"Lỗi xuất .docx: {ex.Message}", true);
                MessageBox.Show($"Lỗi xuất .docx:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            if (_services == null) return;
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
