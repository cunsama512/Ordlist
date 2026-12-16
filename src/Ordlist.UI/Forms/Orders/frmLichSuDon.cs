using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Orders
{
    public partial class frmLichSuDon : Form
    {
        private readonly AppServices? _services;
        private readonly User? _currentUser;
        private readonly Action<Order, string>? _onOpenOrder;
        private List<Order> _orders = new();

        public frmLichSuDon()
        {
            InitializeComponent();
        }

        public frmLichSuDon(AppServices services, User currentUser, Action<Order, string> onOpenOrder) : this()
        {
            _services = services;
            _currentUser = currentUser;
            _onOpenOrder = onOpenOrder;
            cboStatus.SelectedIndex = 0;
            LoadOrders();
        }

        private void FilterChanged(object? sender, EventArgs e) => LoadOrders();

        private void LoadOrders()
        {
            if (_services == null) return;
            OrderStatus? st = cboStatus.SelectedIndex switch
            {
                1 => OrderStatus.Draft,
                2 => OrderStatus.Confirmed,
                3 => OrderStatus.Exported,
                4 => OrderStatus.Completed,
                5 => OrderStatus.Cancelled,
                _ => null
            };

            _orders = _services.Orders.GetOrders(txtSearch.Text, st);
            dgvOrders.Rows.Clear();
            foreach (var o in _orders)
            {
                dgvOrders.Rows.Add(
                    o.OrderCode, o.CustomerName, o.TableOrAddress,
                    o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                    string.IsNullOrEmpty(o.TemplateName) ? "(Tự chọn)" : o.TemplateName,
                    $"{o.GrandTotal:N0} đ", o.StatusDisplay);
            }
        }

        private Order? GetSelectedFullOrder()
        {
            if (_services == null || dgvOrders.CurrentRow == null) return null;
            int idx = dgvOrders.CurrentRow.Index;
            if (idx < 0 || idx >= _orders.Count) return null;
            return _services.Orders.GetOrderWithItems(_orders[idx].OrderId);
        }

        private void dgvOrders_SelectionChanged(object? sender, EventArgs e)
        {
            var full = GetSelectedFullOrder();
            dgvDetails.Rows.Clear();
            if (full == null) return;
            foreach (var it in full.Items)
            {
                dgvDetails.Rows.Add(
                    it.ItemNameSnapshot, it.UnitSnapshot, it.Quantity,
                    $"{it.UnitPriceSnapshot:N0} đ", $"{it.LineTotal:N0} đ", it.ItemNote);
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            var full = GetSelectedFullOrder();
            if (full == null || _onOpenOrder == null) return;
            _onOpenOrder(full, $"Chỉnh Sửa Đơn Hàng [{full.OrderCode}]");
        }

        private void btnClone_Click(object? sender, EventArgs e)
        {
            if (_services == null || _currentUser == null || _onOpenOrder == null) return;
            var full = GetSelectedFullOrder();
            if (full == null) return;
            var cloned = _services.Orders.CloneOrder(full, _currentUser.UserId);
            _onOpenOrder(cloned, $"Nhân Bản Đơn Mới (từ {full.OrderCode})");
        }

        private void btnReExport_Click(object? sender, EventArgs e)
        {
            if (_services == null) return;
            var full = GetSelectedFullOrder();
            if (full == null) return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Word Document (*.docx)|*.docx",
                FileName = $"PhieuDatMon_{full.OrderCode}.docx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var settings = _services.Settings.GetSettings();
            string outFile = _services.DocxExport.ExportOrderToDocx(full, settings, sfd.FileName);
            _services.Orders.UpdateOrderStatus(full.OrderId, OrderStatus.Exported);
            LoadOrders();

            if (MessageBox.Show($"Đã xuất lại phiếu:\n{outFile}\n\nMở file ngay?", "Thành công",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
            }
        }
    }
}
