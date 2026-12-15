using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Orders
{
    /// <summary>
    /// Giao diện 6 (Chức năng 4): Quản lý lịch sử đơn hàng, lọc, xem chi tiết, sửa/nhân bản và xuất lại .docx.
    /// </summary>
    public class frmLichSuDon : Form
    {
        private readonly AppServices _services;
        private readonly User _currentUser;
        private readonly Action<Order, string> _onOpenOrder;
        private List<Order> _orders = new();

        private readonly TextBox txtSearch = new();
        private readonly ComboBox cboStatus = new();
        private readonly DataGridView dgvOrders = new();
        private readonly DataGridView dgvDetails = new();

        public frmLichSuDon(AppServices services, User currentUser, Action<Order, string> onOpenOrder)
        {
            _services = services;
            _currentUser = currentUser;
            _onOpenOrder = onOpenOrder;
            BuildUi();
            LoadOrders();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(10) };
            pnlTop.Controls.Add(new Label { Text = "Tìm đơn:", Location = new Point(12, 18), AutoSize = true });
            txtSearch.Location = new Point(78, 15);
            txtSearch.Width = 220;
            txtSearch.PlaceholderText = "Mã đơn, tên khách, bàn...";
            txtSearch.TextChanged += (s, e) => LoadOrders();

            pnlTop.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(312, 18), AutoSize = true });
            cboStatus.Location = new Point(386, 15);
            cboStatus.Width = 140;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Tất cả", "Nháp", "Đã xác nhận", "Đã xuất .docx", "Hoàn thành", "Đã hủy" });
            cboStatus.SelectedIndex = 0;
            cboStatus.SelectedIndexChanged += (s, e) => LoadOrders();

            var btnEdit = new Button { Text = "Mở sửa đơn", Location = new Point(545, 13), Size = new Size(110, 30), FlatStyle = FlatStyle.Flat };
            btnEdit.Click += BtnEdit_Click;

            var btnClone = new Button
            {
                Text = "Nhân bản đơn cũ",
                Location = new Point(665, 13),
                Size = new Size(135, 30),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClone.Click += BtnClone_Click;

            var btnReExport = new Button
            {
                Text = "Xuất lại .docx",
                Location = new Point(810, 13),
                Size = new Size(125, 30),
                BackColor = Color.FromArgb(22, 160, 133),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReExport.Click += BtnReExport_Click;

            pnlTop.Controls.AddRange(new Control[] { txtSearch, cboStatus, btnEdit, btnClone, btnReExport });

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 320
            };

            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.Columns.Add("colCode", "Mã đơn");
            dgvOrders.Columns.Add("colCustomer", "Khách hàng");
            dgvOrders.Columns.Add("colTable", "Bàn / Địa chỉ");
            dgvOrders.Columns.Add("colDate", "Ngày lập");
            dgvOrders.Columns.Add("colTemplate", "Thực đơn mẫu");
            dgvOrders.Columns.Add("colTotal", "Tổng thanh toán");
            dgvOrders.Columns.Add("colStatus", "Trạng thái");
            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

            dgvDetails.Dock = DockStyle.Fill;
            dgvDetails.BackgroundColor = Color.White;
            dgvDetails.ReadOnly = true;
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetails.RowHeadersVisible = false;
            dgvDetails.Columns.Add("colMon", "Tên món");
            dgvDetails.Columns.Add("colDvt", "ĐVT");
            dgvDetails.Columns.Add("colSl", "SL");
            dgvDetails.Columns.Add("colGia", "Đơn giá");
            dgvDetails.Columns.Add("colTT", "Thành tiền");
            dgvDetails.Columns.Add("colNote", "Ghi chú");

            split.Panel1.Controls.Add(dgvOrders);
            split.Panel2.Controls.Add(dgvDetails);

            Controls.Add(split);
            Controls.Add(pnlTop);
        }

        private void LoadOrders()
        {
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
            if (dgvOrders.CurrentRow == null) return null;
            int idx = dgvOrders.CurrentRow.Index;
            if (idx < 0 || idx >= _orders.Count) return null;
            return _services.Orders.GetOrderWithItems(_orders[idx].OrderId);
        }

        private void DgvOrders_SelectionChanged(object? sender, EventArgs e)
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

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            var full = GetSelectedFullOrder();
            if (full == null) return;
            _onOpenOrder(full, $"Chỉnh Sửa Đơn Hàng [{full.OrderCode}]");
        }

        private void BtnClone_Click(object? sender, EventArgs e)
        {
            var full = GetSelectedFullOrder();
            if (full == null) return;
            var cloned = _services.Orders.CloneOrder(full, _currentUser.UserId);
            _onOpenOrder(cloned, $"Nhân Bản Đơn Mới (từ {full.OrderCode})");
        }

        private void BtnReExport_Click(object? sender, EventArgs e)
        {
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
