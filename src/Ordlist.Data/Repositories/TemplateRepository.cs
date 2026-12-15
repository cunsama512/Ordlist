using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Data.Repositories
{
    public class TemplateRepository
    {
        private readonly DbHelper _db;

        public TemplateRepository(DbHelper db)
        {
            _db = db;
        }

        public List<MenuTemplate> GetTemplates(bool activeOnly = true)
        {
            var list = new List<MenuTemplate>();
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = activeOnly
                ? "SELECT TemplateId, TemplateCode, TemplateName, Description, DefaultNote, IsActive, CreatedAt FROM MenuTemplates WHERE IsActive = 1 ORDER BY TemplateName;"
                : "SELECT TemplateId, TemplateCode, TemplateName, Description, DefaultNote, IsActive, CreatedAt FROM MenuTemplates ORDER BY TemplateName;";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MenuTemplate
                {
                    TemplateId = r.GetInt32(0),
                    TemplateCode = r.GetString(1),
                    TemplateName = r.GetString(2),
                    Description = r.IsDBNull(3) ? "" : r.GetString(3),
                    DefaultNote = r.IsDBNull(4) ? "" : r.GetString(4),
                    IsActive = r.GetInt32(5) == 1,
                    CreatedAt = DateTime.TryParse(r.GetString(6), out var dt) ? dt : DateTime.Now
                });
            }

            foreach (var tpl in list)
            {
                tpl.Items = GetTemplateItems(tpl.TemplateId);
            }
            return list;
        }

        public List<MenuTemplateItem> GetTemplateItems(int templateId)
        {
            var items = new List<MenuTemplateItem>();
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT ti.TemplateItemId, ti.TemplateId, ti.MenuItemId, m.ItemCode, m.ItemName,
                       m.Unit, m.UnitPrice, m.Status, ti.DefaultQuantity, ti.DefaultNote
                FROM MenuTemplateItems ti
                INNER JOIN MenuItems m ON m.MenuItemId = ti.MenuItemId
                WHERE ti.TemplateId = @tid AND m.IsDeleted = 0
                ORDER BY ti.TemplateItemId;";
            cmd.Parameters.AddWithValue("@tid", templateId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                items.Add(new MenuTemplateItem
                {
                    TemplateItemId = r.GetInt32(0),
                    TemplateId = r.GetInt32(1),
                    MenuItemId = r.GetInt32(2),
                    ItemCode = r.GetString(3),
                    ItemName = r.GetString(4),
                    Unit = r.GetString(5),
                    UnitPrice = Convert.ToDecimal(r.GetDouble(6)),
                    ItemStatus = Enum.TryParse<MenuItemStatus>(r.GetString(7), true, out var st) ? st : MenuItemStatus.Available,
                    DefaultQuantity = r.GetInt32(8),
                    DefaultNote = r.IsDBNull(9) ? "" : r.GetString(9)
                });
            }
            return items;
        }

        public int SaveTemplate(MenuTemplate template)
        {
            using var conn = _db.CreateConnection();
            using var tx = conn.BeginTransaction();

            int templateId = template.TemplateId;
            if (templateId <= 0)
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO MenuTemplates (TemplateCode, TemplateName, Description, DefaultNote, IsActive)
                    VALUES (@code, @name, @desc, @note, 1);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@code", template.TemplateCode.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@name", template.TemplateName.Trim());
                cmd.Parameters.AddWithValue("@desc", template.Description ?? "");
                cmd.Parameters.AddWithValue("@note", template.DefaultNote ?? "");
                templateId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            else
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    UPDATE MenuTemplates
                    SET TemplateCode = @code, TemplateName = @name, Description = @desc, DefaultNote = @note
                    WHERE TemplateId = @id;";
                cmd.Parameters.AddWithValue("@id", templateId);
                cmd.Parameters.AddWithValue("@code", template.TemplateCode.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@name", template.TemplateName.Trim());
                cmd.Parameters.AddWithValue("@desc", template.Description ?? "");
                cmd.Parameters.AddWithValue("@note", template.DefaultNote ?? "");
                cmd.ExecuteNonQuery();

                using var del = conn.CreateCommand();
                del.Transaction = tx;
                del.CommandText = "DELETE FROM MenuTemplateItems WHERE TemplateId = @id;";
                del.Parameters.AddWithValue("@id", templateId);
                del.ExecuteNonQuery();
            }

            foreach (var item in template.Items)
            {
                using var ins = conn.CreateCommand();
                ins.Transaction = tx;
                ins.CommandText = @"
                    INSERT INTO MenuTemplateItems (TemplateId, MenuItemId, DefaultQuantity, DefaultNote)
                    VALUES (@tid, @mid, @qty, @note);";
                ins.Parameters.AddWithValue("@tid", templateId);
                ins.Parameters.AddWithValue("@mid", item.MenuItemId);
                ins.Parameters.AddWithValue("@qty", Math.Max(1, item.DefaultQuantity));
                ins.Parameters.AddWithValue("@note", item.DefaultNote ?? "");
                ins.ExecuteNonQuery();
            }

            tx.Commit();
            return templateId;
        }

        public void DeleteTemplate(int templateId)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM MenuTemplates WHERE TemplateId = @id;";
            cmd.Parameters.AddWithValue("@id", templateId);
            cmd.ExecuteNonQuery();
        }
    }
}
