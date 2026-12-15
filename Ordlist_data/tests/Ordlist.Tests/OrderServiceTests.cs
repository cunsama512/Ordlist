using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class OrderServiceTests
{
    [Fact]
    public void AddItem_And_PayOrder_CalculatesTotalAndMarksPaid()
    {
        var repository = new OrderRepository(new DbHelper());
        var service = new OrderService(repository);

        var order = service.CreateOrder(tableId: 1);
        service.AddItem(order, new Product { Id = 10, Name = "Cà phê sữa", Price = 29000m }, 2);
        service.PayOrder(order, PaymentMethod.Cash);

        Assert.Equal(58000m, order.TotalAmount);
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(PaymentMethod.Cash, order.PaymentMethod);
        Assert.NotNull(order.PaidAt);
    }
}
