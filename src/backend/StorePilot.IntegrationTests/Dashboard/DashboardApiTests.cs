using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StorePilot.Application.Dtos.Dashboard;
using StorePilot.Domain.Entities;
using StorePilot.Infrastructure.Data;
using StorePilot.IntegrationTests.Factory;

namespace StorePilot.IntegrationTests.Dashboard;

public sealed class DashboardApiTests
{
    [Fact]
    public async Task GetSummary_WhenDatabaseIsEmpty_ReturnsZeroActiveProducts()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.GetAsync("/api/dashboard/summary");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<DashboardSummaryDto>();

        Assert.NotNull(result);
        Assert.Equal(0, result.ActiveProductsCount);
    }

    [Fact]
    public async Task GetSummary_WhenActiveAndInactiveProductsExist_ReturnsOnlyActiveCount()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<StorePilotDbContext>();

            var unit = new Unit { Name = "متر" };
            var group = new ProductGroup { Name = "اختبار" };

            dbContext.Units.Add(unit);
            dbContext.ProductGroups.Add(group);

            await dbContext.SaveChangesAsync();

            dbContext.Products.AddRange(
                new Product
                {
                    Name = "منتج نشط",
                    UnitId = unit.Id,
                    GroupId = group.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Name = "منتج غير نشط",
                    UnitId = unit.Id,
                    GroupId = group.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = false
                });

            await dbContext.SaveChangesAsync();
        }

        var response = await client.GetAsync("/api/dashboard/summary");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<DashboardSummaryDto>();

        Assert.NotNull(result);
        Assert.Equal(1, result.ActiveProductsCount);
    }
}
