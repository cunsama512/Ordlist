using Ordlist.Core.Entities;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DbHelper _dbHelper;
    private readonly List<Order> _orders = [];
    private int _nextId = 1;

    public OrderRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public IReadOnlyList<Order> GetAll() => _orders.AsReadOnly();

    public int Save(Order order)
    {
        if (order.Id == 0)
        {
            order.Id = _nextId++;
            _orders.Add(order);
        }
        return order.Id;
    }
}
