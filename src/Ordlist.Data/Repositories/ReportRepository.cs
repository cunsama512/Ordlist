using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;

namespace Ordlist.Data.Repositories
{
    public class ReportRepository
    {
        private readonly DbHelper _db;

        public ReportRepository(DbHelper db)
        {
            _db = db;
        }

        public RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate)
        {
            var summary = new RevenueSummary();
            string fromStr = fromDate.ToString("yyyy-MM-dd");
            string toStr = toDate.ToString("yyyy-MM-dd");

            using var conn = _db.CreateConnection();

            // 1. Tổng doanh thu & số đơn (loại trừ đơn đã hủy Status = 'Cancelled')
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT COUNT(*), COALESCE(SUM(GrandTotal), 0)
                    FROM Orders
                    WHERE Status <> 'Cancelled'
                      AND date(OrderDate) >= date(@from)
                      AND date(OrderDate) <= date(@to);";
                cmd.Parameters.AddWithValue("@from", fromStr);
                cmd.Parameters.AddWithValue("@to", toStr);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    summary.TotalOrders = r.GetInt32(0);
                    summary.TotalRevenue = Convert.ToDecimal(r.GetDouble(1));
                }
            }

            // 2. Doanh thu theo ngày
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT date(OrderDate) AS Ngay, COUNT(*) AS SoDon, COALESCE(SUM(GrandTotal), 0) AS DoanhThu
                    FROM Orders
                    WHERE Status <> 'Cancelled'
                      AND date(OrderDate) >= date(@from)
                      AND date(OrderDate) <= date(@to)
                    GROUP BY date(OrderDate)
                    ORDER BY Ngay DESC;";
                cmd.Parameters.AddWithValue("@from", fromStr);
                cmd.Parameters.AddWithValue("@to", toStr);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    summary.DailyItems.Add(new DailyRevenueItem
                    {
                        DateLabel = r.GetString(0),
                        OrderCount = r.GetInt32(1),
                        Revenue = Convert.ToDecimal(r.GetDouble(2))
                    });
                }
            }

            // 3. Top 10 món bán chạy nhất
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT oi.ItemNameSnapshot, SUM(oi.Quantity) AS TongSL, COALESCE(SUM(oi.LineTotal), 0) AS TongTien
                    FROM OrderItems oi
                    INNER JOIN Orders o ON o.OrderId = oi.OrderId
                    WHERE o.Status <> 'Cancelled'
                      AND date(o.OrderDate) >= date(@from)
                      AND date(o.OrderDate) <= date(@to)
                    GROUP BY oi.ItemNameSnapshot
                    ORDER BY TongSL DESC, TongTien DESC
                    LIMIT 10;";
                cmd.Parameters.AddWithValue("@from", fromStr);
                cmd.Parameters.AddWithValue("@to", toStr);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    summary.TopDishes.Add(new TopDishItem
                    {
                        ItemName = r.GetString(0),
                        TotalQuantity = r.GetInt32(1),
                        TotalRevenue = Convert.ToDecimal(r.GetDouble(2))
                    });
                }
            }

            return summary;
        }
    }
}
