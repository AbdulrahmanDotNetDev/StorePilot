using StorePilot.IntegrationTests.Factory;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace StorePilot.IntegrationTests.Settings;

public sealed class StoreSettingsApiTests
{
    [Fact]
    public async Task GetSettings_WhenSettingsDoNotExist_ReturnsDefaultSettings()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.GetAsync("/api/system/settings");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            string.Empty,
            content.GetProperty("shopName").GetString());

        Assert.Equal(
            string.Empty,
            content.GetProperty("ownerName").GetString());

        Assert.False(
            content.GetProperty("isSetupCompleted").GetBoolean());

        Assert.Equal(
            JsonValueKind.Null,
            content.GetProperty("logoUrl").ValueKind);
    }

    [Fact]
    public async Task SaveSettings_WhenValid_ReturnsSavedSettings()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.PutAsJsonAsync(
            "/api/system/settings",
            new
            {
                shopName = "  StorePilot Shop  ",
                ownerName = "  Store Owner  "
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "StorePilot Shop",
            content.GetProperty("shopName").GetString());

        Assert.Equal(
            "Store Owner",
            content.GetProperty("ownerName").GetString());

        Assert.True(
            content.GetProperty("isSetupCompleted").GetBoolean());
    }

    [Fact]
    public async Task SaveSettings_WhenShopNameIsMissing_ReturnsBadRequest()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.PutAsJsonAsync(
            "/api/system/settings",
            new
            {
                shopName = " ",
                ownerName = "Store Owner"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadLogo_WhenFileIsMissing_ReturnsBadRequest()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        using var content = new MultipartFormDataContent();

        var response = await client.PostAsync(
            "/api/system/settings/logo",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadLogo_WhenExtensionIsNotSupported_ReturnsBadRequest()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        using var content = new MultipartFormDataContent();

        var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue("application/octet-stream");

        content.Add(fileContent, "file", "logo.txt");

        var response = await client.PostAsync(
            "/api/system/settings/logo",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadLogo_WhenImageSignatureIsInvalid_ReturnsBadRequest()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        using var content = new MultipartFormDataContent();

        var fileContent = new ByteArrayContent([1, 2, 3, 4, 5, 6, 7, 8]);
        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue("image/png");

        content.Add(fileContent, "file", "logo.png");

        var response = await client.PostAsync(
            "/api/system/settings/logo",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadGetAndDeleteLogo_WhenPngIsValid_HandlesLogoLifecycle()
    {
        using var factory = new StorePilotApiFactory();
        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        byte[] pngSignature =
        [
            0x89, 0x50, 0x4E, 0x47,
            0x0D, 0x0A, 0x1A, 0x0A
        ];

        using var uploadContent = new MultipartFormDataContent();

        var fileContent = new ByteArrayContent(pngSignature);
        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue("image/png");

        uploadContent.Add(fileContent, "file", "logo.png");

        var uploadResponse = await client.PostAsync(
            "/api/system/settings/logo",
            uploadContent);

        Assert.Equal(HttpStatusCode.OK, uploadResponse.StatusCode);

        var settings = await uploadResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "/api/system/settings/logo",
            settings.GetProperty("logoUrl").GetString());

        var getResponse = await client.GetAsync(
            "/api/system/settings/logo");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        Assert.Equal(
            "image/png",
            getResponse.Content.Headers.ContentType?.MediaType);

        var downloadedContent = await getResponse.Content.ReadAsByteArrayAsync();

        Assert.Equal(pngSignature, downloadedContent);

        var deleteResponse = await client.DeleteAsync(
            "/api/system/settings/logo");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var missingResponse = await client.GetAsync(
            "/api/system/settings/logo");

        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }
}
