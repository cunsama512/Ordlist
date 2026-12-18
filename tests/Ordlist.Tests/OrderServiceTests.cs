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

        [Fact]
        public void AuthService_StaffManagement_RbacResetAndChangePassword()
        {
            var auth = new AuthService(new UserRepository(_db));
            var admin = auth.Login("admin", "123456").User!;

            // Non-admin blocked from creating user
            var blocked = auth.CreateUser("nv_hack", "123456", "Hacker", UserRole.Staff, isAdmin: false);
            Assert.False(blocked.Success);

            // Admin creates new staff
            var created = auth.CreateUser("nv_moi", "123456", "Nguyễn Văn Mới", UserRole.Staff, isAdmin: true);
            Assert.True(created.Success);

            var loginNew = auth.Login("nv_moi", "123456");
            Assert.True(loginNew.Success);
            Assert.NotNull(loginNew.User);
            int newUserId = loginNew.User!.UserId;

            // Duplicate username rejected
            var dup = auth.CreateUser("nv_moi", "123456", "Trùng tên", UserRole.Staff, isAdmin: true);
            Assert.False(dup.Success);

            // Admin resets password
            var resetFail = auth.ResetPassword(newUserId, "newpass99", isAdmin: false);
            Assert.False(resetFail.Success);

            var resetOk = auth.ResetPassword(newUserId, "newpass99", isAdmin: true);
            Assert.True(resetOk.Success);
            Assert.False(auth.Login("nv_moi", "123456").Success);
            Assert.True(auth.Login("nv_moi", "newpass99").Success);

            // Staff changes own password
            Assert.False(auth.ChangeOwnPassword(newUserId, "sai_cu", "selfpass1").Success);
            Assert.True(auth.ChangeOwnPassword(newUserId, "newpass99", "selfpass1").Success);
            Assert.True(auth.Login("nv_moi", "selfpass1").Success);

            // Admin blocked from deactivating self
            Assert.False(auth.DeactivateUser(admin.UserId, admin.UserId, isAdmin: true).Success);

            // Admin deactivates staff -> cannot login anymore
            Assert.True(auth.DeactivateUser(newUserId, admin.UserId, isAdmin: true).Success);
            Assert.False(auth.Login("nv_moi", "selfpass1").Success);
        }

        [Fact]
        public void OrderService_CancelOrder_EnforcesAdminAndPreventsDoubleCancel()
        {
            var orderSvc = new OrderService(new OrderRepository(_db));

            // Staff blocked from cancelling
            var staffTry = orderSvc.CancelOrder(1, isAdmin: false);
            Assert.False(staffTry.Success);

            // Admin cancels order #1
            var firstCancel = orderSvc.CancelOrder(1, isAdmin: true);
            Assert.True(firstCancel.Success);

            var reloaded = orderSvc.GetOrderWithItems(1);
            Assert.NotNull(reloaded);
            Assert.Equal(OrderStatus.Cancelled, reloaded!.Status);

            // Double cancel blocked
            var secondCancel = orderSvc.CancelOrder(1, isAdmin: true);
            Assert.False(secondCancel.Success);
        }

        [Fact]
        public void ReportService_GetRevenueSummary_ExcludesCancelledOrders()
        {
            var orderSvc = new OrderService(new OrderRepository(_db));
            var reportSvc = new ReportService(new ReportRepository(_db));

            var o1 = new Order
            {
                OrderCode = "ORD-RPT-001",
                CustomerName = "Khách Thống Kê 1",
                OrderDate = DateTime.Today.AddHours(10),
                UserId = 1,
                VatPercent = 0m,
                Status = OrderStatus.Completed,
                Items = { new OrderItem { MenuItemId = 1, ItemNameSnapshot = "Gỏi Cuốn Tôm Thịt", UnitSnapshot = "Phần", UnitPriceSnapshot = 50000m, Quantity = 2 } }
            };
            var o2 = new Order
            {
                OrderCode = "ORD-RPT-002",
                CustomerName = "Khách Bị Hủy",
                OrderDate = DateTime.Today.AddHours(11),
                UserId = 1,
                VatPercent = 0m,
                Status = OrderStatus.Confirmed,
                Items = { new OrderItem { MenuItemId = 2, ItemNameSnapshot = "Chả Giò Hải Sản", UnitSnapshot = "Phần", UnitPriceSnapshot = 80000m, Quantity = 5 } }
            };

            Assert.True(orderSvc.SaveOrder(o1, isAdmin: true).Success);
            Assert.True(orderSvc.SaveOrder(o2, isAdmin: true).Success);
            Assert.True(orderSvc.CancelOrder(o2.OrderId, isAdmin: true).Success);

            var summary = reportSvc.GetRevenueSummary(DateTime.Today, DateTime.Today);
            Assert.Equal(1, summary.TotalOrders);
            Assert.Equal(100000m, summary.TotalRevenue);
            Assert.Equal(100000m, summary.AverageOrderValue);
            Assert.Contains(summary.TopDishes, d => d.ItemName == "Gỏi Cuốn Tôm Thịt" && d.TotalQuantity == 2);
            Assert.DoesNotContain(summary.TopDishes, d => d.ItemName == "Chả Giò Hải Sản");
        }
    }
}
