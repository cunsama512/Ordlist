using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Data.Repositories
{
    public class MenuRepository
    {
        private readonly DbHelper _db;

        public MenuRepository(DbHelper db)
        {
            _db = db;
        }

        public List<Category> GetCategories()
        {
            var list = new List<Category>();
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT CategoryId, CategoryCode, CategoryName, Description, SortOrder FROM Categories ORDER BY SortOrder, CategoryName;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Category
                {
                    CategoryId = r.GetInt32(0),
                    CategoryCode = r.GetString(1),
                    CategoryName = r.GetString(2),
                    Description = r.IsDBNull(3) ? "" : r.GetString(3),
                    SortOrder = r.GetInt32(4)
                });
            }
            return list;
        }

        public List<MenuItem> GetMenuItems(string? keyword = null, int? categoryId = null, MenuItemStatus? status = null)
        {
            var list = new List<MenuItem>();
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();

            var sql = @"
                SELECT m.MenuItemId, m.ItemCode, m.ItemName, m.CategoryId, c.CategoryName,
                       m.UnitPrice, m.Unit, m.ImagePath, m.Status, m.IsDeleted
                FROM MenuItems m
                INNER JOIN Categories c ON c.CategoryId = m.CategoryId
                WHERE m.IsDeleted = 0 ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (m.ItemCode LIKE @kw OR m.ItemName LIKE @kw) ";
                cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                sql += " AND m.CategoryId = @catId ";
                cmd.Parameters.AddWithValue("@catId", categoryId.Value);
            }
            if (status.HasValue)
            {
                sql += " AND m.Status = @status ";
                cmd.Parameters.AddWithValue("@status", status.Value.ToString());
            }

            sql += " ORDER BY c.SortOrder, m.ItemCode;";
            cmd.CommandText = sql;

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MenuItem
                {
                    MenuItemId = r.GetInt32(0),
                    ItemCode = r.GetString(1),
                    ItemName = r.GetString(2),
                    CategoryId = r.GetInt32(3),
                    CategoryName = r.GetString(4),
                    UnitPrice = Convert.ToDecimal(r.GetDouble(5)),
                    Unit = r.GetString(6),
                    ImagePath = r.IsDBNull(7) ? "" : r.GetString(7),
                    Status = Enum.TryParse<MenuItemStatus>(r.GetString(8), true, out var st) ? st : MenuItemStatus.Available,
                    IsDeleted = r.GetInt32(9) == 1
                });
            }
            return list;
        }

        public int AddMenuItem(MenuItem item)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO MenuItems (ItemCode, ItemName, CategoryId, UnitPrice, Unit, ImagePath, Status, IsDeleted)
                VALUES (@code, @name, @catId, @price, @unit, @img, @status, 0);
                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@code", item.ItemCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@name", item.ItemName.Trim());
            cmd.Parameters.AddWithValue("@catId", item.CategoryId);
            cmd.Parameters.AddWithValue("@price", (double)item.UnitPrice);
            cmd.Parameters.AddWithValue("@unit", item.Unit.Trim());
            cmd.Parameters.AddWithValue("@img", item.ImagePath ?? "");
            cmd.Parameters.AddWithValue("@status", item.Status.ToString());
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateMenuItem(MenuItem item)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE MenuItems
                SET ItemCode = @code, ItemName = @name, CategoryId = @catId,
                    UnitPrice = @price, Unit = @unit, ImagePath = @img, Status = @status
                WHERE MenuItemId = @id;";
            cmd.Parameters.AddWithValue("@id", item.MenuItemId);
            cmd.Parameters.AddWithValue("@code", item.ItemCode.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@name", item.ItemName.Trim());
            cmd.Parameters.AddWithValue("@catId", item.CategoryId);
            cmd.Parameters.AddWithValue("@price", (double)item.UnitPrice);
            cmd.Parameters.AddWithValue("@unit", item.Unit.Trim());
            cmd.Parameters.AddWithValue("@img", item.ImagePath ?? "");
            cmd.Parameters.AddWithValue("@status", item.Status.ToString());
            cmd.ExecuteNonQuery();
        }

        public void ToggleStatus(int menuItemId, MenuItemStatus newStatus)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE MenuItems SET Status = @status WHERE MenuItemId = @id;";
            cmd.Parameters.AddWithValue("@id", menuItemId);
            cmd.Parameters.AddWithValue("@status", newStatus.ToString());
            cmd.ExecuteNonQuery();
        }

        public void SoftDeleteMenuItem(int menuItemId)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE MenuItems SET IsDeleted = 1 WHERE MenuItemId = @id;";
            cmd.Parameters.AddWithValue("@id", menuItemId);
            cmd.ExecuteNonQuery();
        }
    }
}
