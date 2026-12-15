using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Data.Repositories
{
    public class OrderRepository
    {
        private readonly DbHelper _db;

        public OrderRepository(DbHelper db)
        {
            _db = db;
        }

        public List<Order> GetOrders(string? keyword = null, OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var list = new List<Order>();
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();

            var sql = @"
                SELECT o.OrderId, o.OrderCode, o.CustomerName, o.CustomerPhone, o.TableOrAddress,
                       o.OrderDate, o.DeliveryDate, o.TemplateId, COALESCE(t.TemplateName, ''),
                       o.UserId, u.FullName, o.Subtotal, o.DiscountCode, o.DiscountPercent,
                       o.DiscountAmount, o.Surcharge, o.VatPercent, o.VatAmount, o.GrandTotal,
                       o.Status, o.Note
                FROM Orders o
                INNER JOIN Users u ON u.UserId = o.UserId
                LEFT JOIN MenuTemplates t ON t.TemplateId = o.TemplateId
                WHERE 1=1 ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (o.OrderCode LIKE @kw OR o.CustomerName LIKE @kw OR o.TableOrAddress LIKE @kw) ";
                cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
            }
            if (status.HasValue)
            {
                sql += " AND o.Status = @status ";
                cmd.Parameters.AddWithValue("@status", status.Value.ToString());
            }
            if (fromDate.HasValue)
            {
                sql += " AND date(o.OrderDate) >= date(@from) ";
                cmd.Parameters.AddWithValue("@from", fromDate.Value.ToString("yyyy-MM-dd"));
            }
            if (toDate.HasValue)
            {
                sql += " AND date(o.OrderDate) <= date(@to) ";
                cmd.Parameters.AddWithValue("@to", toDate.Value.ToString("yyyy-MM-dd"));
            }

            sql += " ORDER BY o.OrderDate DESC, o.OrderId DESC;";
            cmd.CommandText = sql;

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Order
                {
                    OrderId = r.GetInt32(0),
                    OrderCode = r.GetString(1),
                    CustomerName = r.GetString(2),
                    CustomerPhone = r.IsDBNull(3) ? "" : r.GetString(3),
                    TableOrAddress = r.IsDBNull(4) ? "" : r.GetString(4),
                    OrderDate = DateTime.TryParse(r.GetString(5), out var dt) ? dt : DateTime.Now,
                    DeliveryDate = r.IsDBNull(6) ? "" : r.GetString(6),
                    TemplateId = r.IsDBNull(7) ? null : r.GetInt32(7),
                    TemplateName = r.GetString(8),
                    UserId = r.GetInt32(9),
                    CreatedByName = r.GetString(10),
                    Subtotal = Convert.ToDecimal(r.GetDouble(11)),
                    DiscountCode = r.IsDBNull(12) ? "" : r.GetString(12),
                    DiscountPercent = Convert.ToDecimal(r.GetDouble(13)),
                    DiscountAmount = Convert.ToDecimal(r.GetDouble(14)),
                    Surcharge = Convert.ToDecimal(r.GetDouble(15)),
                    VatPercent = Convert.ToDecimal(r.GetDouble(16)),
                    VatAmount = Convert.ToDecimal(r.GetDouble(17)),
                    GrandTotal = Convert.ToDecimal(r.GetDouble(18)),
                    Status = Enum.TryParse<OrderStatus>(r.GetString(19), true, out var st) ? st : OrderStatus.Draft,
                    Note = r.IsDBNull(20) ? "" : r.GetString(20)
                });
            }
            return list;
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            var items = new List<OrderItem>();
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT OrderItemId, OrderId, MenuItemId, ItemNameSnapshot, UnitSnapshot,
                       UnitPriceSnapshot, Quantity, ItemNote
                FROM OrderItems
                WHERE OrderId = @oid
                ORDER BY OrderItemId;";
            cmd.Parameters.AddWithValue("@oid", orderId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                items.Add(new OrderItem
                {
                    OrderItemId = r.GetInt32(0),
                    OrderId = r.GetInt32(1),
                    MenuItemId = r.IsDBNull(2) ? null : r.GetInt32(2),
                    ItemNameSnapshot = r.GetString(3),
                    UnitSnapshot = r.GetString(4),
                    UnitPriceSnapshot = Convert.ToDecimal(r.GetDouble(5)),
                    Quantity = r.GetInt32(6),
                    ItemNote = r.IsDBNull(7) ? "" : r.GetString(7)
                });
            }
            return items;
        }

        public int SaveOrder(Order order)
        {
            using var conn = _db.CreateConnection();
            using var tx = conn.BeginTransaction();

            int orderId = order.OrderId;
            if (orderId <= 0)
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO Orders (
                        OrderCode, CustomerName, CustomerPhone, TableOrAddress, OrderDate, DeliveryDate,
                        TemplateId, UserId, Subtotal, DiscountCode, DiscountPercent, DiscountAmount,
                        Surcharge, VatPercent, VatAmount, GrandTotal, Status, Note
                    ) VALUES (
                        @code, @cname, @cphone, @table, @odate, @ddate,
                        @tid, @uid, @sub, @dcode, @dpct, @damt,
                        @sur, @vpct, @vamt, @grand, @status, @note
                    );
                    SELECT last_insert_rowid();";
                BindOrderParams(cmd, order);
                orderId = Convert.ToInt32(cmd.ExecuteScalar());
                order.OrderId = orderId;
            }
            else
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    UPDATE Orders SET
                        CustomerName = @cname, CustomerPhone = @cphone, TableOrAddress = @table,
                        DeliveryDate = @ddate, TemplateId = @tid, Subtotal = @sub,
                        DiscountCode = @dcode, DiscountPercent = @dpct, DiscountAmount = @damt,
                        Surcharge = @sur, VatPercent = @vpct, VatAmount = @vamt,
                        GrandTotal = @grand, Status = @status, Note = @note
                    WHERE OrderId = @id;";
                cmd.Parameters.AddWithValue("@id", orderId);
                BindOrderParams(cmd, order);
                cmd.ExecuteNonQuery();

                using var del = conn.CreateCommand();
                del.Transaction = tx;
                del.CommandText = "DELETE FROM OrderItems WHERE OrderId = @id;";
                del.Parameters.AddWithValue("@id", orderId);
                del.ExecuteNonQuery();
            }

            foreach (var item in order.Items)
            {
                using var ins = conn.CreateCommand();
                ins.Transaction = tx;
                ins.CommandText = @"
                    INSERT INTO OrderItems (OrderId, MenuItemId, ItemNameSnapshot, UnitSnapshot, UnitPriceSnapshot, Quantity, LineTotal, ItemNote)
                    VALUES (@oid, @mid, @name, @unit, @price, @qty, @total, @note);";
                ins.Parameters.AddWithValue("@oid", orderId);
                ins.Parameters.AddWithValue("@mid", item.MenuItemId.HasValue ? item.MenuItemId.Value : DBNull.Value);
                ins.Parameters.AddWithValue("@name", item.ItemNameSnapshot);
                ins.Parameters.AddWithValue("@unit", item.UnitSnapshot);
                ins.Parameters.AddWithValue("@price", (double)item.UnitPriceSnapshot);
                ins.Parameters.AddWithValue("@qty", item.Quantity);
                ins.Parameters.AddWithValue("@total", (double)item.LineTotal);
                ins.Parameters.AddWithValue("@note", item.ItemNote ?? "");
                ins.ExecuteNonQuery();
            }

            tx.Commit();
            return orderId;
        }

        public void UpdateOrderStatus(int orderId, OrderStatus status)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Orders SET Status = @st WHERE OrderId = @id;";
            cmd.Parameters.AddWithValue("@id", orderId);
            cmd.Parameters.AddWithValue("@st", status.ToString());
            cmd.ExecuteNonQuery();
        }

        private static void BindOrderParams(Microsoft.Data.Sqlite.SqliteCommand cmd, Order order)
        {
            cmd.Parameters.AddWithValue("@code", order.OrderCode);
            cmd.Parameters.AddWithValue("@cname", order.CustomerName);
            cmd.Parameters.AddWithValue("@cphone", order.CustomerPhone ?? "");
            cmd.Parameters.AddWithValue("@table", order.TableOrAddress ?? "");
            cmd.Parameters.AddWithValue("@odate", order.OrderDate.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@ddate", order.DeliveryDate ?? "");
            cmd.Parameters.AddWithValue("@tid", order.TemplateId.HasValue ? order.TemplateId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@uid", order.UserId);
            cmd.Parameters.AddWithValue("@sub", (double)order.Subtotal);
            cmd.Parameters.AddWithValue("@dcode", order.DiscountCode ?? "");
            cmd.Parameters.AddWithValue("@dpct", (double)order.DiscountPercent);
            cmd.Parameters.AddWithValue("@damt", (double)order.DiscountAmount);
            cmd.Parameters.AddWithValue("@sur", (double)order.Surcharge);
            cmd.Parameters.AddWithValue("@vpct", (double)order.VatPercent);
            cmd.Parameters.AddWithValue("@vamt", (double)order.VatAmount);
            cmd.Parameters.AddWithValue("@grand", (double)order.GrandTotal);
            cmd.Parameters.AddWithValue("@status", order.Status.ToString());
            cmd.Parameters.AddWithValue("@note", order.Note ?? "");
        }
    }
}
