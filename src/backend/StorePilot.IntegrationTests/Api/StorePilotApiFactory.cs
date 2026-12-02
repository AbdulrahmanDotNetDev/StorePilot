using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StorePilot.Application.Interfaces;
using StorePilot.Infrastructure.Data;
using StorePilot.Infrastructure.Settings;
using StorePilot.Infrastructure.Storage;

namespace StorePilot.IntegrationTests.Api;

public sealed class StorePilotApiFactory : WebApplicationFactory<Program>
{
    private readonly string _testRootPath = Path.Combine(
        Path.GetTempPath(),
        "StorePilot.ApiTests",
        Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();

            services.AddSingleton(connection);

            services.RemoveAll<DbContextOptions<StorePilotDbContext>>();
            services.RemoveAll<StorePilotDbContext>();

            services.AddDbContext<StorePilotDbContext>(
                (serviceProvider, options) =>
                {
                    options.UseSqlite(
                        serviceProvider.GetRequiredService<SqliteConnection>());
                });

            var paths = new AppDataPaths(
                _testRootPath,
                Path.Combine(_testRootPath, "Backups"));

            services.RemoveAll<AppDataPaths>();
            services.AddSingleton(paths);

            services.RemoveAll<IStoreSettingsService>();
            services.AddSingleton<IStoreSettingsService, JsonStoreSettingsService>();
        });
    }

    public async Task InitializeDatabaseAsync()
    {
        await using var scope = Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<StorePilotDbContext>();

        await dbContext.Database.EnsureCreatedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && Directory.Exists(_testRootPath))
            Directory.Delete(_testRootPath, recursive: true);
    }
}
