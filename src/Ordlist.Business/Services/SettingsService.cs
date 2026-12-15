using Ordlist.Core.Entities;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Business.Services
{
    public class SettingsService
    {
        private readonly SettingsRepository _repo;
        private readonly DbHelper _db;

        public SettingsService(SettingsRepository repo, DbHelper db)
        {
            _repo = repo;
            _db = db;
        }

        public StoreSettings GetSettings() => _repo.GetSettings();

        public (bool Success, string Message) SaveSettings(StoreSettings settings)
        {
            if (string.IsNullOrWhiteSpace(settings.StoreName))
                return (false, "Tên quán không được để trống!");
            if (settings.DefaultVatPercent < 0 || settings.DefaultVatPercent > 50)
                return (false, "Thuế VAT mặc định phải trong khoảng 0% - 50%!");

            _repo.SaveSettings(settings);
            return (true, "Đã lưu cấu hình hệ thống thành công.");
        }

        public string BackupDatabase(string backupDir) => _db.BackupDatabase(backupDir);
    }
}
