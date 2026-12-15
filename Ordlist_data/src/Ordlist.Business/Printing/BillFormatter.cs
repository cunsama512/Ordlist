using System.Text;
using Ordlist.Core.Entities;

namespace Ordlist.Business.Printing;

public static class BillFormatter
{
    public static string Format(Order order)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"=== HOA DON #{order.Id} ===");
        foreach (var item in order.Items)
        {
            sb.AppendLine($"{item.ProductName} x{item.Quantity} = {item.LineTotal:N0}");
        }
        sb.AppendLine($"TONG CONG: {order.TotalAmount:N0}");
        return sb.ToString();
    }
}
