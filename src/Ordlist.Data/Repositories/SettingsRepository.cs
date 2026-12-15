using System;
using Ordlist.Core.Entities;

namespace Ordlist.Data.Repositories
{
    public class SettingsRepository
    {
        private readonly DbHelper _db;

        public SettingsRepository(DbHelper db)
        {
            _db = db;
        }

        public StoreSettings GetSettings()
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT SettingId, StoreName, Address, Phone, Email, LogoPath, DocxTemplatePath, DefaultVatPercent FROM StoreSettings WHERE SettingId = 1;";
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                return new StoreSettings
                {
                    SettingId = r.GetInt32(0),
                    StoreName = r.GetString(1),
                    Address = r.GetString(2),
                    Phone = r.GetString(3),
                    Email = r.IsDBNull(4) ? "" : r.GetString(4),
                    LogoPath = r.IsDBNull(5) ? "" : r.GetString(5),
                    DocxTemplatePath = r.IsDBNull(6) ? "" : r.GetString(6),
                    DefaultVatPercent = Convert.ToDecimal(r.GetDouble(7))
                };
            }
            return new StoreSettings();
        }

        public void SaveSettings(StoreSettings s)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO StoreSettings (SettingId, StoreName, Address, Phone, Email, LogoPath, DocxTemplatePath, DefaultVatPercent)
                VALUES (1, @name, @addr, @phone, @email, @logo, @tpl, @vat)
                ON CONFLICT(SettingId) DO UPDATE SET
                    StoreName = excluded.StoreName,
                    Address = excluded.Address,
                    Phone = excluded.Phone,
                    Email = excluded.Email,
                    LogoPath = excluded.LogoPath,
                    DocxTemplatePath = excluded.DocxTemplatePath,
                    DefaultVatPercent = excluded.DefaultVatPercent;";
            cmd.Parameters.AddWithValue("@name", s.StoreName.Trim());
            cmd.Parameters.AddWithValue("@addr", s.Address.Trim());
            cmd.Parameters.AddWithValue("@phone", s.Phone.Trim());
            cmd.Parameters.AddWithValue("@email", s.Email?.Trim() ?? "");
            cmd.Parameters.AddWithValue("@logo", s.LogoPath ?? "");
            cmd.Parameters.AddWithValue("@tpl", s.DocxTemplatePath ?? "");
            cmd.Parameters.AddWithValue("@vat", (double)s.DefaultVatPercent);
            cmd.ExecuteNonQuery();
        }
    }
}
