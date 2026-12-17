using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StorePilot.Application.Dtos.ReferenceData;
using StorePilot.Domain.Entities;
using StorePilot.Infrastructure.Data;
using StorePilot.IntegrationTests.Factory;

namespace StorePilot.IntegrationTests.ReferenceData;

public sealed class ReferenceDataApiTests
{
    [Fact]
    public async Task UnitsEndpoints_ReturnOrderedItemsAndHandleMissingId()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        int unitId;

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<StorePilotDbContext>();

            var unit = new Unit { Name = "متر" };

            dbContext.Units.AddRange(
                unit,
                new Unit { Name = "قطعة" });

            await dbContext.SaveChangesAsync();

            unitId = unit.Id;
        }

        var listResponse = await client.GetAsync("/api/units");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var items = await listResponse.Content
            .ReadFromJsonAsync<List<ReferenceDataItemDto>>();

        Assert.NotNull(items);
        Assert.Equal(2, items.Count);

        Assert.Equal(
            items.Select(item => item.Name).OrderBy(name => name),
            items.Select(item => item.Name));

        var getResponse = await client.GetAsync($"/api/units/{unitId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var item = await getResponse.Content
            .ReadFromJsonAsync<ReferenceDataItemDto>();

        Assert.NotNull(item);
        Assert.Equal(unitId, item.Id);
        Assert.Equal("متر", item.Name);

        var missingResponse = await client.GetAsync("/api/units/999");

        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Fact]
    public async Task GroupsEndpoints_ReturnOrderedItemsAndHandleMissingId()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        int groupId;

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<StorePilotDbContext>();

            var group = new ProductGroup { Name = "نواكل" };

            dbContext.ProductGroups.AddRange(
                group,
                new ProductGroup { Name = "قطع بولي" });

            await dbContext.SaveChangesAsync();

            groupId = group.Id;
        }

        var listResponse = await client.GetAsync("/api/groups");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var items = await listResponse.Content
            .ReadFromJsonAsync<List<ReferenceDataItemDto>>();

        Assert.NotNull(items);
        Assert.Equal(2, items.Count);

        Assert.Equal(
            items.Select(item => item.Name).OrderBy(name => name),
            items.Select(item => item.Name));

        var getResponse = await client.GetAsync($"/api/groups/{groupId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var item = await getResponse.Content
            .ReadFromJsonAsync<ReferenceDataItemDto>();

        Assert.NotNull(item);
        Assert.Equal(groupId, item.Id);
        Assert.Equal("نواكل", item.Name);

        var missingResponse = await client.GetAsync("/api/groups/999");

        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }
}
