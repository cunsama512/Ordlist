using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public Order CreateOrder(int? tableId = null)
    {
        var order = new Order
        {
            TableId = tableId,
            Status = OrderStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };
        _orderRepository.Save(order);
        return order;
    }

    public void AddItem(Order order, Product product, int quantity, string? note = null)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

        var existing = order.Items.FirstOrDefault(i => i.ProductId == product.Id && i.Note == note);
        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            order.Items.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPrice = product.Price,
                Note = note
            });
        }
        _orderRepository.Save(order);
    }

    public void PayOrder(Order order, PaymentMethod paymentMethod)
    {
        if (order.Items.Count == 0)
            throw new InvalidOperationException("Cannot pay an empty order.");

        order.PaymentMethod = paymentMethod;
        order.Status = OrderStatus.Paid;
        order.PaidAt = DateTime.UtcNow;
        _orderRepository.Save(order);
    }
}
