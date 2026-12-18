using Ordlist.Business.Printing;
using Ordlist.Business.Services;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.UI
{
    public class AppServices
    {
        public DbHelper Db { get; }
        public AuthService Auth { get; }
        public MenuService Menu { get; }
        public TemplateService Templates { get; }
        public OrderService Orders { get; }
        public SettingsService Settings { get; }
        public ReportService Reports { get; }
        public DocxExportService DocxExport { get; }

        public AppServices()
        {
            Db = new DbHelper();
            Db.InitializeDatabase();

            Auth = new AuthService(new UserRepository(Db));
            Menu = new MenuService(new MenuRepository(Db));
            Templates = new TemplateService(new TemplateRepository(Db));
            Orders = new OrderService(new OrderRepository(Db));
            Settings = new SettingsService(new SettingsRepository(Db), Db);
            Reports = new ReportService(new ReportRepository(Db));
            DocxExport = new DocxExportService();
        }
    }
}
