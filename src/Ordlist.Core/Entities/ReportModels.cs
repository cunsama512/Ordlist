using System;
using System.Collections.Generic;

namespace Ordlist.Core.Entities
{
    public class RevenueSummary
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageOrderValue => TotalOrders > 0
            ? Math.Round(TotalRevenue / TotalOrders, 0, MidpointRounding.AwayFromZero)
            : 0m;
        public List<DailyRevenueItem> DailyItems { get; set; } = new();
        public List<TopDishItem> TopDishes { get; set; } = new();
    }

    public class DailyRevenueItem
    {
        public string DateLabel { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class TopDishItem
    {
        public string ItemName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
