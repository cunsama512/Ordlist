using Ordlist.Core.Entities;

namespace Ordlist.Core.Interfaces;

public interface IOrderRepository
{
    Order? GetById(int id);
    IReadOnlyList<Order> GetAll();
    int Save(Order order);
}
