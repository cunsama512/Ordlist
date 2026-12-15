using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public int? TableId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Draft;
    public PaymentMethod? PaymentMethod { get; set; }
    public List<OrderItem> Items { get; set; } = [];

    public decimal TotalAmount => Items.Sum(item => item.LineTotal);
}
