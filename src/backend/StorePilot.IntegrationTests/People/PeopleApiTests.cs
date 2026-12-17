using StorePilot.IntegrationTests.Factory;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace StorePilot.IntegrationTests.People;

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


    [Fact]
    public async Task UpdatePerson_WhenValid_ReturnsUpdatedPerson()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var createResponse = await client.PostAsJsonAsync(
            "/api/people",
            new
            {
                name = "أحمد محمد",
                phone = "01000000000",
                address = "القاهرة",
                notes = "بيانات قديمة"
            });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPerson = await createResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        var id = createdPerson.GetProperty("id").GetInt32();

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/people/{id}",
            new
            {
                name = "أحمد علي",
                phone = "01111111111",
                address = "الجيزة",
                notes = "بيانات محدثة"
            });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updatedPerson = await updateResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "أحمد علي",
            updatedPerson.GetProperty("name").GetString());

        Assert.Equal(
            "01111111111",
            updatedPerson.GetProperty("phone").GetString());

        Assert.Equal(
            "الجيزة",
            updatedPerson.GetProperty("address").GetString());

        Assert.Equal(
            "بيانات محدثة",
            updatedPerson.GetProperty("notes").GetString());
    }

    [Fact]
    public async Task GetPeople_WithSearchAndPagination_ReturnsFilteredPage()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var names = new[]
        {
            "أحمد محمد",
            "محمد علي",
            "محمود حسن"
        };

        foreach (var name in names)
        {
            var createResponse = await client.PostAsJsonAsync(
                "/api/people",
                new
                {
                    name,
                    phone = (string?)null,
                    address = (string?)null,
                    notes = (string?)null
                });

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        }

        var response = await client.GetAsync("/api/people?search=محمد&pageNumber=1&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(1, result.GetProperty("pageNumber").GetInt32());
        Assert.Equal(1, result.GetProperty("pageSize").GetInt32());
        Assert.Equal(2, result.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, result.GetProperty("totalPages").GetInt32());

        var items = result.GetProperty("items");

        Assert.Equal(1, items.GetArrayLength());
        Assert.Contains("محمد", items[0].GetProperty("name").GetString());
    }

}
