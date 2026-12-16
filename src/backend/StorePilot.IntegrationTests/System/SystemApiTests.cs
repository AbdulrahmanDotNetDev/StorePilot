using StorePilot.IntegrationTests.Factory;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace StorePilot.IntegrationTests.System;

public sealed class SystemApiTests
{
    [Fact]
    public async Task GetHealth_WhenDatabaseIsAvailable_ReturnsReady()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.GetAsync("/api/system/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "Ready",
            content.GetProperty("status").GetString());
    }

    [Fact]
    public async Task GetSetupStatus_WhenSettingsAreNotConfigured_ReturnsFalse()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.GetAsync("/api/system/setup-status");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.False(
            content.GetProperty("isSetupCompleted").GetBoolean());
    }
}
