using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace StorePilot.IntegrationTests.Api;

public sealed class PeopleApiTests
{
    [Fact]
    public async Task CreatePerson_WhenValid_ReturnsCreatedWithLocation()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.PostAsJsonAsync(
            "/api/people",
            new
            {
                name = "أحمد محمد",
                phone = "01000000000",
                address = "القاهرة",
                notes = "عميل جديد"
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var content = await response.Content.ReadFromJsonAsync<JsonElement>();

        var id = content.GetProperty("id").GetInt32();

        Assert.True(id > 0);
        Assert.Contains($"/api/people/{id}", response.Headers.Location!.ToString());

        var getResponse = await client.GetAsync($"/api/people/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task CreatePerson_WhenNameIsInvalid_ReturnsBadRequest()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.PostAsJsonAsync(
            "/api/people",
            new
            {
                name = "   ",
                phone = (string?)null,
                address = (string?)null,
                notes = (string?)null
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreatePerson_WhenNameAlreadyExists_ReturnsConflict()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var request = new
        {
            name = "أحمد محمد",
            phone = (string?)null,
            address = (string?)null,
            notes = (string?)null
        };

        var firstResponse = await client.PostAsJsonAsync(
            "/api/people",
            request);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondResponse = await client.PostAsJsonAsync(
            "/api/people",
            request);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task SetRoles_WhenPersonExists_ReturnsUpdatedPerson()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var createResponse = await client.PostAsJsonAsync(
            "/api/people",
            new
            {
                name = "أحمد محمد",
                phone = (string?)null,
                address = (string?)null,
                notes = (string?)null
            });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var content = await createResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        var id = content.GetProperty("id").GetInt32();

        var rolesResponse = await client.PutAsJsonAsync(
            $"/api/people/{id}/roles",
            new
            {
                isCustomer = true,
                isSupplier = true
            });

        Assert.Equal(HttpStatusCode.OK, rolesResponse.StatusCode);

        var updatedPerson = await rolesResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.True(
            updatedPerson.GetProperty("customer")
                .GetProperty("isActive").GetBoolean());

        Assert.True(
            updatedPerson.GetProperty("supplier")
                .GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task GetPerson_WhenPersonDoesNotExist_ReturnsNotFound()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.GetAsync("/api/people/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
