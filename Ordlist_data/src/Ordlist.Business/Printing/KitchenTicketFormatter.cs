using System.Text;
using Ordlist.Core.Entities;

namespace Ordlist.Business.Printing;

public static class KitchenTicketFormatter
{
    public static string Format(Order order)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"=== PHIEU BEP #{order.Id} ===");
        foreach (var item in order.Items)
        {
            var note = string.IsNullOrWhiteSpace(item.Note) ? string.Empty : $" ({item.Note})";
            sb.AppendLine($"- {item.ProductName} x{item.Quantity}{note}");
        }
        return sb.ToString();
    }
}
