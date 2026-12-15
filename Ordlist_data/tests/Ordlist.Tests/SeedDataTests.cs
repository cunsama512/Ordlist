using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class SeedDataTests
{
    [Fact]
    public void TeamDatabaseScripts_ExistAndContainSeedData()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", ".."));
        var createTablesPath = Path.Combine(repoRoot, "database", "01_create_tables.sql");
        var seedDataPath = Path.Combine(repoRoot, "database", "02_seed_data.sql");

        Assert.True(File.Exists(createTablesPath), $"Missing schema script: {createTablesPath}");
        Assert.True(File.Exists(seedDataPath), $"Missing seed script: {seedDataPath}");

        var seedSql = File.ReadAllText(seedDataPath);
        Assert.Contains("INSERT INTO Categories", seedSql);
        Assert.Contains("INSERT INTO Products", seedSql);
        Assert.Contains("INSERT INTO Orders", seedSql);
    }

    [Fact]
    public void ReportService_WithSeededPaidOrder_ReturnsExpectedDailyRevenue()
    {
        var orderRepo = new OrderRepository(new DbHelper());
        var reportService = new ReportService(orderRepo);

        var testDate = new DateTime(2026, 12, 15, 9, 30, 0, DateTimeKind.Utc);
        orderRepo.Save(new Order
        {
            TableId = 2,
            CreatedAt = testDate.AddMinutes(-30),
            PaidAt = testDate,
            Status = OrderStatus.Paid,
            PaymentMethod = PaymentMethod.Cash,
            Items =
            [
                new OrderItem { ProductId = 2, ProductName = "Cà phê sữa đá", Quantity = 2, UnitPrice = 29000m, Note = "Ít đá" },
                new OrderItem { ProductId = 5, ProductName = "Khoai tây chiên", Quantity = 1, UnitPrice = 30000m }
            ]
        });

        var revenue = reportService.GetDailyRevenue(DateOnly.FromDateTime(testDate));

        Assert.Equal(88000m, revenue);
    }
}
