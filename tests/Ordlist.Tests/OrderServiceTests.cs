using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using Ordlist.Business.Printing;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Data;
using Ordlist.Data.Repositories;
using Xunit;

namespace Ordlist.Tests
{
    public class OrdlistBusinessTests : IDisposable
    {
        private readonly string _tempDbPath;
        private readonly DbHelper _db;

        public OrdlistBusinessTests()
        {
            _tempDbPath = Path.Combine(Path.GetTempPath(), $"ordlist_test_{Guid.NewGuid():N}.db");
            _db = new DbHelper(_tempDbPath);
            _db.InitializeDatabase();
        }

        public void Dispose()
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(_tempDbPath))
            {
                try { File.Delete(_tempDbPath); } catch { }
            }
        }

        [Fact]
        public void AuthService_Login_ValidAndInvalidAccounts()
        {
            var auth = new AuthService(new UserRepository(_db));

            var admin = auth.Login("admin", "123456");
            Assert.True(admin.Success);
            Assert.NotNull(admin.User);
            Assert.True(admin.User!.IsAdmin);

            var staff = auth.Login("nhanvien", "123456");
            Assert.True(staff.Success);
            Assert.False(staff.User!.IsAdmin);

            var wrong = auth.Login("admin", "sai");
            Assert.False(wrong.Success);
        }

        [Fact]
        public void OrderService_RecalculateTotals_MatchesDocumentedFormula()
        {
            var svc = new OrderService(new OrderRepository(_db));
            var order = new Order
            {
                DiscountPercent = 10m,
                Surcharge = 20000m,
                VatPercent = 8m,
                Items =
                {
                    new OrderItem { ItemNameSnapshot = "Phở Bò", UnitPriceSnapshot = 65000m, Quantity = 2 }, // 130,000
                    new OrderItem { ItemNameSnapshot = "Trà Đào", UnitPriceSnapshot = 35000m, Quantity = 2 }  //  70,000
                }
            };

            svc.RecalculateTotals(order);

            // Subtotal = 200,000 | Discount 10% = 20,000 | After = 200,000 - 20,000 + 20,000 = 200,000 | VAT 8% = 16,000 | GrandTotal = 216,000
            Assert.Equal(200000m, order.Subtotal);
            Assert.Equal(20000m, order.DiscountAmount);
            Assert.Equal(16000m, order.VatAmount);
            Assert.Equal(216000m, order.GrandTotal);
        }

        [Fact]
        public void OrderService_DiscountCode_BlocksStaffFromVipCode()
        {
            var svc = new OrderService(new OrderRepository(_db));

            Assert.False(svc.TryResolveDiscountCode("GIAM20", isAdmin: false, out _, out var err));
            Assert.Contains("Quản lý", err);

            Assert.True(svc.TryResolveDiscountCode("GIAM20", isAdmin: true, out var pct, out _));
            Assert.Equal(20m, pct);
        }

        [Fact]
        public void SeedData_And_DocxExport_WorkEndToEnd()
        {
            var menuSvc = new MenuService(new MenuRepository(_db));
            var tplSvc = new TemplateService(new TemplateRepository(_db));
            var orderSvc = new OrderService(new OrderRepository(_db));
            var settingsSvc = new SettingsService(new SettingsRepository(_db), _db);
            var exporter = new DocxExportService();

            Assert.Equal(12, menuSvc.GetMenuItems().Count);
            Assert.Equal(3, tplSvc.GetTemplates().Count);

            var order = orderSvc.GetOrderWithItems(1);
            Assert.NotNull(order);
            Assert.NotEmpty(order!.Items);

            string outDocx = Path.Combine(Path.GetTempPath(), $"ordlist_export_{Guid.NewGuid():N}.docx");
            try
            {
                exporter.ExportOrderToDocx(order, settingsSvc.GetSettings(), outDocx);
                Assert.True(File.Exists(outDocx));

                using var doc = WordprocessingDocument.Open(outDocx, false);
                string text = doc.MainDocumentPart!.Document.Body!.InnerText;
                Assert.Contains("ORD-20261215-001", text);
                Assert.Contains("Anh Hoàng Nam", text);
            }
            finally
            {
                if (File.Exists(outDocx)) File.Delete(outDocx);
            }
        }
    }
}
