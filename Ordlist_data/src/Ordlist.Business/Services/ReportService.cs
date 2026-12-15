using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

public class ReportService
{
    private readonly IOrderRepository _orderRepository;

    public ReportService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public decimal GetDailyRevenue(DateOnly date)
    {
        return _orderRepository.GetAll()
            .Where(o => o.Status == OrderStatus.Paid
                        && o.PaidAt.HasValue
                        && DateOnly.FromDateTime(o.PaidAt.Value) == date)
            .Sum(o => o.TotalAmount);
    }
}
