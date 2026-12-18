using System;
using System.Collections.Generic;
using System.Linq;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Data.Repositories;

namespace Ordlist.Business.Services
{
    public class OrderService
    {
        private readonly OrderRepository _repo;

        public OrderService(OrderRepository repo)
        {
            _repo = repo;
        }

        public bool TryResolveDiscountCode(string? rawCode, bool isAdmin, out decimal discountPercent, out string error)
        {
            discountPercent = 0m;
            error = string.Empty;

            string code = (rawCode ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(code))
                return true;

            switch (code)
            {
                case "GIAM10":
                    discountPercent = 10m;
                    return true;
                case "GIAM20":
                    if (!isAdmin)
                    {
                        error = "Mã GIAM20 chỉ dành cho Quản lý!";
                        return false;
                    }
                    discountPercent = 20m;
                    return true;
                case "HETHAN":
                    error = "Mã giảm giá đã hết hạn!";
                    return false;
                default:
                    error = "Mã giảm giá không hợp lệ! (Hỗ trợ: GIAM10, GIAM20)";
                    return false;
            }
        }

        /// <summary>
        /// Công thức chuẩn theo tài liệu Mô Tả Dự Án Ordlist:
        /// - Thành tiền món = Số lượng x Đơn giá
        /// - Tạm tính = Tổng(Thành tiền món)
        /// - Tiền sau giảm giá = Tạm tính - Giảm giá/Chiết khấu + Phụ phí
        /// - Tổng thanh toán = Tiền sau giảm giá x (1 + % VAT)
        /// </summary>
        public void RecalculateTotals(Order order)
        {
            order.Subtotal = order.Items.Sum(i => i.LineTotal);
            order.DiscountAmount = Math.Round(order.Subtotal * (order.DiscountPercent / 100m), 0, MidpointRounding.AwayFromZero);

            decimal taxableBase = Math.Max(0m, order.Subtotal - order.DiscountAmount + order.Surcharge);
            order.VatAmount = Math.Round(taxableBase * (order.VatPercent / 100m), 0, MidpointRounding.AwayFromZero);
            order.GrandTotal = taxableBase + order.VatAmount;
        }

        public string GenerateOrderCode()
        {
            return $"ORD-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}";
        }

        public (bool Success, string Message) SaveOrder(Order order, bool isAdmin)
        {
            if (string.IsNullOrWhiteSpace(order.CustomerName))
                return (false, "Vui lòng nhập tên khách hàng hoặc đơn vị đặt!");
            if (order.Items.Count == 0)
                return (false, "Đơn hàng phải có ít nhất 1 món ăn!");

            if (!string.IsNullOrWhiteSpace(order.DiscountCode))
            {
                if (!TryResolveDiscountCode(order.DiscountCode, isAdmin, out var pct, out var err))
                    return (false, err);
                order.DiscountPercent = pct;
            }

            if (string.IsNullOrWhiteSpace(order.OrderCode))
                order.OrderCode = GenerateOrderCode();

            RecalculateTotals(order);
            _repo.SaveOrder(order);
            return (true, $"Đã lưu đơn hàng {order.OrderCode} (Tổng cộng: {order.GrandTotal:N0} đ).");
        }

        public List<Order> GetOrders(string? keyword = null, OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null)
            => _repo.GetOrders(keyword, status, fromDate, toDate);

        public Order? GetOrderWithItems(int orderId)
        {
            var order = _repo.GetOrders().FirstOrDefault(o => o.OrderId == orderId);
            if (order == null) return null;
            order.Items = _repo.GetOrderItems(orderId);
            return order;
        }

        public Order CloneOrder(Order source, int newUserId)
        {
            var cloned = new Order
            {
                OrderId = 0,
                OrderCode = GenerateOrderCode(),
                CustomerName = source.CustomerName,
                CustomerPhone = source.CustomerPhone,
                TableOrAddress = source.TableOrAddress,
                OrderDate = DateTime.Now,
                DeliveryDate = DateTime.Now.AddHours(2).ToString("yyyy-MM-dd HH:mm"),
                TemplateId = source.TemplateId,
                TemplateName = source.TemplateName,
                UserId = newUserId,
                DiscountCode = source.DiscountCode,
                DiscountPercent = source.DiscountPercent,
                Surcharge = source.Surcharge,
                VatPercent = source.VatPercent,
                Status = OrderStatus.Draft,
                Note = $"[Nhân bản từ {source.OrderCode}] {source.Note}".Trim(),
                Items = source.Items.Select(i => new OrderItem
                {
                    MenuItemId = i.MenuItemId,
                    ItemNameSnapshot = i.ItemNameSnapshot,
                    UnitSnapshot = i.UnitSnapshot,
                    UnitPriceSnapshot = i.UnitPriceSnapshot,
                    Quantity = i.Quantity,
                    ItemNote = i.ItemNote
                }).ToList()
            };
            RecalculateTotals(cloned);
            return cloned;
        }

        public void UpdateOrderStatus(int orderId, OrderStatus status) => _repo.UpdateOrderStatus(orderId, status);

        public (bool Success, string Message) CancelOrder(int orderId, bool isAdmin)
        {
            if (!isAdmin)
                return (false, "Chỉ Quản lý (Admin) mới có quyền hủy đơn hàng!");

            var order = GetOrderWithItems(orderId);
            if (order == null)
                return (false, "Không tìm thấy đơn hàng!");
            if (order.Status == OrderStatus.Cancelled)
                return (false, $"Đơn hàng {order.OrderCode} đã được hủy trước đó!");

            _repo.UpdateOrderStatus(orderId, OrderStatus.Cancelled);
            return (true, $"Đã hủy đơn hàng {order.OrderCode} thành công.");
        }
    }
}
