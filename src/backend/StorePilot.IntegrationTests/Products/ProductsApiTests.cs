using Microsoft.Extensions.DependencyInjection;
using StorePilot.Domain.Entities;
using StorePilot.Infrastructure.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace StorePilot.IntegrationTests.Factory;

public sealed class ProductsApiTests
{
    [Fact]
    public async Task CreateProduct_WhenValid_ReturnsCreatedAndCanBeRetrieved()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        await SeedProductReferencesAsync(factory);

        var (unitId, groupId) =
            await factory.GetProductReferenceIdsAsync();

        var response = await client.PostAsJsonAsync(
            "/api/products",
            new
            {
                name = "مفتاح إنجليزي",
                code = "KEY-001",
                salePrice = 100,
                purchasePrice = 70,
                unitId,
                groupId,
                notes = "منتج تجريبي"
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var product = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        var productId = product.GetProperty("id").GetInt32();

        Assert.True(productId > 0);

        Assert.Equal(
            "مفتاح إنجليزي",
            product.GetProperty("name").GetString());

        Assert.Equal(
            unitId,
            product.GetProperty("unitId").GetInt32());

        Assert.Equal(
            groupId,
            product.GetProperty("groupId").GetInt32());

        Assert.Contains(
            $"/api/products/{productId}",
            response.Headers.Location!.ToString());

        var getResponse = await client.GetAsync(
            $"/api/products/{productId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var retrievedProduct = await getResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            productId,
            retrievedProduct.GetProperty("id").GetInt32());

        // Verify query parameter binding and the list response contract.
        var listResponse = await client.GetAsync(
            $"/api/products?search=مفتاح&groupId={groupId}&isActive=true&pageNumber=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var result = await listResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(1, result.GetProperty("totalCount").GetInt32());

        Assert.Single(result.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task CreateProduct_WhenDataIsInvalid_ReturnsBadRequest()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        await SeedProductReferencesAsync(factory);

        var (unitId, groupId) =
            await factory.GetProductReferenceIdsAsync();

        var response = await client.PostAsJsonAsync(
            "/api/products",
            new
            {
                name = " ",
                code = (string?)null,
                salePrice = -10,
                purchasePrice = 70,
                unitId,
                groupId,
                notes = (string?)null
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WhenNameAlreadyExists_ReturnsConflict()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        await SeedProductReferencesAsync(factory);

        var (unitId, groupId) =
            await factory.GetProductReferenceIdsAsync();

        var request = new
        {
            name = "مفتاح",
            code = (string?)null,
            salePrice = 100,
            purchasePrice = 70,
            unitId,
            groupId,
            notes = (string?)null
        };

        var firstResponse = await client.PostAsJsonAsync(
            "/api/products",
            request);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondResponse = await client.PostAsJsonAsync(
            "/api/products",
            request);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateProductAndSetStatus_WhenValid_ReturnsUpdatedProduct()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        await SeedProductReferencesAsync(factory);

        var (unitId, groupId) =
            await factory.GetProductReferenceIdsAsync();

        var productId = await CreateProductAsync(
            client,
            unitId,
            groupId);

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/products/{productId}",
            new
            {
                name = "مفتاح معدل",
                code = "KEY-002",
                salePrice = 120,
                purchasePrice = 80,
                groupId,
                notes = "تم التعديل"
            });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updatedProduct = await updateResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "مفتاح معدل",
            updatedProduct.GetProperty("name").GetString());

        Assert.Equal(
            120,
            updatedProduct.GetProperty("salePrice").GetDecimal());

        Assert.Equal(
            unitId,
            updatedProduct.GetProperty("unitId").GetInt32());

        var statusResponse = await client.PutAsJsonAsync(
            $"/api/products/{productId}/status",
            new
            {
                isActive = false
            });

        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        var deactivatedProduct = await statusResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.False(
            deactivatedProduct.GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task GetProduct_WhenProductDoesNotExist_ReturnsNotFound()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.GetAsync("/api/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<int> CreateProductAsync(
        HttpClient client,
        int unitId,
        int groupId)
    {
        var response = await client.PostAsJsonAsync(
            "/api/products",
            new
            {
                name = "منتج للاختبار",
                code = "TEST-001",
                salePrice = 100,
                purchasePrice = 70,
                unitId,
                groupId,
                notes = (string?)null
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        return product.GetProperty("id").GetInt32();
    }

    private async Task<(int UnitId, int GroupId)> SeedProductReferencesAsync(StorePilotApiFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<StorePilotDbContext>();

        var unit = new Unit { Name = "قطعة" };
        var group = new ProductGroup { Name = "عام" };

        db.Units.Add(unit);
        db.ProductGroups.Add(group);

        await db.SaveChangesAsync();

        return (unit.Id, group.Id);
    }
}
